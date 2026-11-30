using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using NEXTEP.Gateway.Common.Utilities;
using System.Linq;
using System.Xml;


namespace NEXTEP.Gateway.Common.API.ReportClasses
{
	public class RegisteredCustomerOrdersReport : ReportClass
    {
        public override ReportResults Init(System.Data.SqlClient.SqlConnection sqlConnection, string[] prms)
        {
            try
            {
				ReportResults rs = new ReportResults();
				rs.DataSetName = "OtherReports_OnlineOrderInformation";

				//customer identifier is the second prm, loation identifier is the first
				DataSet ds = new DataSet();
				DataTable dt = new DataTable();

				dt.Columns.Add("name");
				dt.Columns.Add("email");
				dt.Columns.Add("phone");
				dt.Columns.Add("street");
				dt.Columns.Add("city");
				dt.Columns.Add("state");
				dt.Columns.Add("zip");
				dt.Columns.Add("specialinstructions");
				dt.Columns.Add("servicetype");

				dt.Columns.Add("OrderNumber");
				dt.Columns.Add("OrderDateTime");
				dt.Columns.Add("OrderPickupTime");
				dt.Columns.Add("Items");
				dt.Columns.Add("CC");
				dt.Columns.Add("Total");

				DataTable completeDT = OrderManagement.GetCompleteOrdersByOrigin(HttpContext.Current.Session["CompanyId"].ToString(), prms[2], 3, DateTime.Parse(prms[0]), DateTime.Parse(prms[1]));

				foreach(DataRow crow in completeDT.Rows){
					try
					{
						DataRow newRow = dt.NewRow();
						XmlDocument doc = new XmlDocument();
						doc.LoadXml(crow["CompleteOrder"].ToString());

						if (doc.DocumentElement != null)
						{

							XmlElement customer = (XmlElement)doc.DocumentElement.SelectSingleNode("CUSTOMER");
							newRow["name"] = customer.GetAttribute("name");
							newRow["email"] = customer.GetAttribute("email");
							newRow["phone"] = customer.GetAttribute("phone");
							newRow["street"] = customer.GetAttribute("street1") + " " + customer.GetAttribute("street2");
							newRow["city"] = customer.GetAttribute("city");
							newRow["state"] = customer.GetAttribute("state");
							newRow["zip"] = customer.GetAttribute("zip");

							XmlElement cc = (XmlElement)doc.DocumentElement.SelectSingleNode("TENDER/CREDITCARD");
							if (cc != null)
							{
								newRow["CC"] = cc.GetAttribute("maskedcardnumber");
							}


							newRow["specialinstructions"] = customer.GetAttribute("specialinstructions");
							newRow["servicetype"] = customer.GetAttribute("servicetype");
							newRow["Total"] = string.Format("{0:C}", crow["Total"]);
							newRow["OrderNumber"] = crow["OrderNumber"];
							DateTime odt;
							if(DateTime.TryParse(crow["OrderDateTime"].ToString(), out odt)){
								newRow["OrderDateTime"] = string.Format("{0: MM/dd/yyyy hh:mm tt}", odt);
							}

							DateTime opt;
							if (DateTime.TryParse(crow["EstimatedTime"].ToString(), out opt))
							{
								newRow["OrderPickupTime"] = string.Format("{0: MM/dd/yyyy hh:mm tt}", opt);
							}

							string items = "";

							foreach (XmlElement item in doc.DocumentElement.SelectNodes("ORDER/ITEM"))
							{
								items += item.GetAttribute("quantity") + " × ";
								XmlElement details = (XmlElement)item.SelectSingleNode("DETAIL");
								XmlElement receipttext =  (XmlElement)item.SelectSingleNode("TEXT/RECEIPTTEXT");
								items += receipttext.GetAttribute("receipttext") + "\n";

								foreach (XmlElement subitem in item.SelectNodes("ITEM"))
								{
									if (subitem.GetAttribute("quantity") != item.GetAttribute("quantity"))
									{
										items += "    • " + subitem.GetAttribute("quantity") + " × ";
									}
									else
									{
										items += "    • ";
									}
									XmlElement subreceipttext = (XmlElement)subitem.SelectSingleNode("TEXT/RECEIPTTEXT");
									items += subreceipttext.GetAttribute("receipttext") + "\n";
								}
							}

							newRow["Items"] = items;

							dt.Rows.Add(newRow);
						}
					}
                    //TODO: BFM this means we eat this exception?  We mean to do this?
                    catch
                    {

					}
				}
				

				ds.Tables.Add(dt);
				rs.DataResults = ds;

				return rs;
            }
            catch (Exception ex)
            {
				Logger.Publish(ex);
                throw ex;
            }
        }
    }
}
