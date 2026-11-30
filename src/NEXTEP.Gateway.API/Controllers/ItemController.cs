using NEXTEP.Gateway.API.Models.Items;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.Enumerations;
using System;
using System.Collections.Generic;
using System.Data;
using System.Web.Http;
using System.Xml;

namespace NEXTEP.Gateway.API.Controllers
{
    /// <summary>
    /// Controller to get items for location
    /// </summary>
    public class ItemController : BaseController
    {

        /// <summary>
        /// Returns all items associated with the company and location identifier used
        /// </summary>
        /// <param name="companyIdentifier">Company Identifier</param>
        /// <param name="locationIdentifier">Location Identifier</param>
        [Route("api/Items/{companyIdentifier}/{locationIdentifier}")]
        public IHttpActionResult GetItems(string companyIdentifier, string locationIdentifier)
        {
            try
            {
                if (IsAuthorized(companyIdentifier, locationIdentifier, Permissions.MenuManagement_Access, false))
                {
                    List<Item> itemList = new List<Item>();
                    Company comp = Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
                    Common.API.Locations loc = Common.API.Locations.GetLocation(comp.CompanyId, locationIdentifier);

                    //get the orderprocess for this location and loop through all the items to generate the returned xml...
                    string locationMenuId = MenuManagement.FindActiveLocationMenuId(comp, loc.LocationId);
                    OrderProcess.OrderProcess op = new OrderProcess.OrderProcess(comp, new Guid(loc.LocationId), locationMenuId, false, true);

                    DataTable dt = op.GetItemsDataTable();
                    DataView dv = dt.DefaultView;
                    dv.Sort = "ButtonText ASC";

                    foreach (DataRowView dr in dv)
                    {
                        Item item = new Item();

                        string name = dr["ButtonText"].ToString() ?? string.Empty;
                        string posid = dr["POSId"].ToString();
                        string type = dr["ItemOrModifier"].ToString();
                        decimal priceValue = 0;
                        decimal.TryParse(dr["Price"].ToString(), out priceValue);
                        //Duplicating logic in Items.SaveDetails, where if Enabled is not defined then
                        //it should be enabled.
                        if (!bool.TryParse(dr["Enabled"].ToString(), out bool enabled))
                        {
                            enabled = true;
                        }

                        //only send down items with button text
                        if (name.Trim().Length > 0)
                        {
                            item.Name = name;
                            item.Price = priceValue;
                            item.Enabled = enabled;
                            item.POSID = posid;
                            item.Type = type;

                            itemList.Add(item);
                        }
                    }

                    return Ok(itemList);
                }
                else
                {
                    return Unauthorized();
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return InternalServerError();
            }
        }

        /// <summary>
        /// Edits an individual item identified by its POSID
        /// </summary>
        /// <param name="companyIdentifier">Company Identifier</param>
        /// <param name="locationIdentifier">Location Identifier</param>
        /// <param name="posid">Item POSID</param>
        /// <param name="price">Item Price</param>
        /// <param name="enabled">Item Enabled flag</param> 
        [Route("api/Items/{companyIdentifier}/{locationIdentifier}/{posid}/{price}/{enabled}")]
        public IHttpActionResult PostItemEdit(string companyIdentifier, string locationIdentifier, string posid, string price, string enabled)
        {
            try
            {
                if (!IsAuthorized(companyIdentifier, locationIdentifier, Permissions.MenuManagement_Access, false))
                {
                    return Unauthorized();
                }

                Company comp = Company.GetCompanyFromCompanyIdentifier(companyIdentifier);
                Common.API.Locations loc = Common.API.Locations.GetLocation(comp.CompanyId, locationIdentifier);
                    
                // edit item 
                bool enabledValue = false;
                bool.TryParse(enabled, out enabledValue);

                decimal priceValue = 0m;
                if (decimal.TryParse(price, out priceValue))
                {
                    //update the price in the database and the stored xml file. Need to do pain in the butt logic
                    //for ensuring if item is overriding a order process that it inserts properly into the db.
                    string locationMenuId = MenuManagement.FindActiveLocationMenuId(comp, loc.LocationId);

                    //update the database's version of the item
                    OrderProcess.OrderProcess op = new OrderProcess.OrderProcess(comp, new Guid(loc.LocationId), locationMenuId, false, true);

                    if (Authorized(posid, priceValue, enabledValue, op))
                    {
                        op.Items.UpdateItemByPOSID(posid, priceValue, enabledValue);

                        //call a command to update the item in the local server's items.xml
                        XmlDocument doc = new XmlDocument();
                        doc.LoadXml("<UPDATEITEM posid='" + posid + "' price='" + priceValue.ToString("0.00") + "' enabled='" + enabledValue.ToString().ToLower() + "' locationid='" + locationIdentifier + "' />");
                        Common.Utilities.LicensingUtility.SendCommand(companyIdentifier, locationIdentifier, doc.DocumentElement);
                    }
                    else
                    {
                        return Unauthorized();
                    }
                }
                else
                {
                    //bad price!
                    return BadRequest($"ItemController.PostItemEdit error: invalid item price");
                }

                return Ok($"Item Edit OK - POSID: {posid} - Price: {price} - Enabled: {enabledValue} ");
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return InternalServerError();
            }
        }

        /// <summary>
        /// If the price is being changed on an item, check if the user has full rights to Permissions.MenuManagement_EditPrice.
        /// If the item's enabled status is being changed, check if the user has full rights to MenuManagement_EnableDisableItems
        /// </summary>
        /// <param name="posId"></param>
        /// <param name="priceValue"></param>
        /// <param name="enabledValue"></param>
        /// <param name="orderProcess"></param>
        /// <returns>Boolean indicating whether the user is authorized.</returns>
        private bool Authorized(string posId, decimal priceValue, bool enabledValue, OrderProcess.OrderProcess orderProcess)
        {
            try
            {
                PermissionRights editPricePermission = GetPermission(Permissions.MenuManagement_EditPrice);
                PermissionRights enableDisablePermission = GetPermission(Permissions.MenuManagement_EnableDisableItems);

                OrderProcess.Item.Item itemBeingUpdated = orderProcess.Items.FindByPOSIDRecursive(posId, null);

                if (itemBeingUpdated?.IsEnabled != enabledValue && enableDisablePermission != PermissionRights.Full)
                {
                    return false;
                }

                OrderProcess.Item.Price price = itemBeingUpdated.GetFirstPrice();

                //If there was no price before, or there was no item price before, or the ItemPrice is changing, check edit price permission.
                if ((price == null || !price.ItemPrice.HasValue || decimal.Compare(price.ItemPrice.Value, priceValue) != 0) && editPricePermission != PermissionRights.Full)
                {
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return false;
            }            
        }
    }
}