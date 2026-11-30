using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.ThirdPartyMenuSync;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Gateway.OrderProcess.Item;
using NEXTEP.Gateway.Synchronization.Business;
using NEXTEP.Gateway.Synchronization.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace NEXTEP.Gateway.Sync.Business
{
    /// <summary>
    /// Base class for synchronization
    /// </summary>
    public abstract class BaseSync
    {
        /// <summary>
        /// reference to Company of the sync instance
        /// </summary>
        public Company Company { get; set; }

        /// <summary>
        /// reference to Location of the sync instance
        /// </summary>
        public Locations Location { get; set; }

        /// <summary>
        /// Returns the requested configuration settings from the server config
        /// </summary>
        public XmlElement GetServerConfigXml
        {
            get
            {
                XmlElement popServerConfig = null;

                Configuration primaryTMProfile = new Configuration(NEXTEP.Common.Enumerations.ConfigurationFileType.TMProfile, Location);
                string tmProfileXml = primaryTMProfile.GetConfiguration();

                XmlDocument tmProfileXmlDoc = new XmlDocument();
                if (!string.IsNullOrEmpty(tmProfileXml))
                {
                    tmProfileXmlDoc.LoadXml(tmProfileXml);
                    // try the server manager config
                    popServerConfig = tmProfileXmlDoc.DocumentElement.SelectSingleNode("./FILE[@name='NEXTEP.POP.Server.Manager.v452.exe.config']") as XmlElement;
                    // if not found, try the server service config
                    if (popServerConfig == null)
                    {
                        popServerConfig = tmProfileXmlDoc.DocumentElement.SelectSingleNode("./FILE[@name='NEXTEP.POP.Server.Service.v452.exe.config']") as XmlElement;
                    }
                }

                return popServerConfig;
            }
        }

        /// <summary>
        /// Holds Third Party Settings particular to that sync
        /// </summary>
        public ThirdPartyMenuSyncSettings SyncSettings { get; set; }

        /// <summary>
        /// Id of the individual sync run
        /// </summary>
        public int ThirdPartyMenuSyncRunId { get; set; }

        /// <summary>
        /// Id of the user running synchronization
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// Optional data that can be passed to the synchronization.
        /// </summary>
        public string OptionalData { get; set; }

        /// <summary>
        /// Helper method to synchronize.
        /// </summary>
        public async virtual Task SynchronizeAsync()
        {
            ThirdPartyMenuSyncRun thirdPartyMenuSyncRun = new ThirdPartyMenuSyncRun(Company.CompanyId);
            HttpClient httpClient = new HttpClient();
            
            try
            {
                //Get order process, this will allow using the order process to access its items.
                string locationMenuId = MenuManagement.FindActiveLocationMenuId(Company, Location.LocationId);
                OrderProcess.OrderProcess op = new OrderProcess.OrderProcess(Company, new Guid(Location.LocationId), locationMenuId, false, true);

                //get list of items to be processed
                List<SynchronizationItem> synchronizationItems = GetItemsToProcess();
                List<SynchronizationImage> synchronizationMenuImages = GetSynchronizationImagesNotLinkedToItems();

                httpClient = new HttpClient();
                //Instantiate image synchronizer once. The HttpClient will not be instantiated for each image.
                ImageSynchronization imageSynchronization = new ImageSynchronization()
                {
                    Client = httpClient
                };

                if (synchronizationItems == null)
                {
                    Logger.Publish(Log.LogLevel.Informational, $"BaseSync.Synchronize: Failed to retrieve menu items for location {Location.LocationId}");
                    thirdPartyMenuSyncRun.SaveResult(ThirdPartyMenuSyncRunId, (int)SynchronizationResult.SynchronizationCompletedWithErrors);
                }
                else
                {
                    if (ShouldDisableItemsNotProvidedBySync())
                    {
                        ItemsNotReturnedBuilder itemsNotReturnedBuilder = new ItemsNotReturnedBuilder();

                        //We will only look for Items that are type of Item and that are currently enabled. If they are currently
                        //disabled, we do not need to worry about them.
                        List<Item> currentlyEnabledItems = op.Items.Values.Where(x => x.IsEnabled == true && x.Type == Item.ItemType.Item).ToList();

                        List<SynchronizationItem> itemsToDisable = itemsNotReturnedBuilder.Build(currentlyEnabledItems, synchronizationItems);
                        synchronizationItems.AddRange(itemsToDisable);
                    }

                    ItemsBeforeSynchronization itemsBeforeSynchronization = new ItemsBeforeSynchronization();
                    List<OriginalItem> originalItemsCopy = itemsBeforeSynchronization.Build(op, synchronizationItems);

                    SynchronizationLogger synchronizationLogger = new SynchronizationLogger();
                    synchronizationLogger.LogItemsToProcess(ThirdPartyMenuSyncRunId, synchronizationItems);

                    //Process the items
                    List<Item> synchronizedItems = await SynchronizeItemsAsync(op, locationMenuId, synchronizationItems, Company, imageSynchronization);

                    if (synchronizedItems.Count > 0)
                    {
                        List<SynchronizationItem> synchronizationItemsDisabledDueToSync = synchronizationItems.Where(x => x.DisabledDueToSync == true).ToList();
                        synchronizationLogger.LogSynchronizedItems(synchronizedItems, originalItemsCopy, thirdPartyMenuSyncRun, ThirdPartyMenuSyncRunId, synchronizationItemsDisabledDueToSync);
                    }
                }

                if (SyncSettings.SyncImage && synchronizationMenuImages != null && synchronizationMenuImages.Any())
                {
                    SynchronizationImageInput synchronizationImageInput = new SynchronizationImageInput
                    {
                        OrderProcess = op,
                        SynchronizationImages = synchronizationMenuImages
                    };
                    await imageSynchronization.ProcessImagesAsync(synchronizationImageInput);
                }

                if (SyncSettings.EnableMenuIntegration)
                {
                    SaveMenuData(Location.LocationId, locationMenuId);
                }
                
                if (ShouldPublish(synchronizationItems, synchronizationMenuImages))
                {
                    //use base class method to publish the changes
                    PublishSynchronizationItems(op, locationMenuId, Location);
                }

                thirdPartyMenuSyncRun.SaveResult(ThirdPartyMenuSyncRunId, (int)SynchronizationResult.SynchronizationCompleted);

                MenuManagement.UpdateWaitingFlag(Location.LocationId, Company.CompanyId, false, MenuManagement.WaitingFlagSetReasons.Synchronization, DateTime.Now);
            }
            catch (Exception ex)
            {
                thirdPartyMenuSyncRun.SaveResult(ThirdPartyMenuSyncRunId, (int)SynchronizationResult.SynchronizationCompletedWithErrors);
                MenuManagement.UpdateWaitingFlag(Location.LocationId, Company.CompanyId, false, MenuManagement.WaitingFlagSetReasons.Synchronization, DateTime.Now);
                Logger.Publish(ex);
            }
            finally
            {
                httpClient.Dispose();
            }
        }

        private bool ShouldPublish(List<SynchronizationItem> synchronizationItems, List<SynchronizationImage> synchronizationMenuImages)
        {
            return SyncSettings.AutoPublish && SynchronizationOccurred(synchronizationItems, synchronizationMenuImages);
        }

        private bool SynchronizationOccurred(List<SynchronizationItem> synchronizationItems, List<SynchronizationImage> synchronizationImages)
        { 
            return (synchronizationItems != null && synchronizationItems.Any()) || (synchronizationImages != null && synchronizationImages.Any());
        }

        /// <summary>
        /// Retrieve list of items to process. Made method abstract because it is likely this will be done
        /// differently for each type of synchronization.
        /// </summary>
        /// <returns></returns>
        protected abstract List<SynchronizationItem> GetItemsToProcess();

        /// <summary>
        /// Retrieve list of images not linked to item to synchronize.
        /// </summary>
        /// <returns></returns>
        protected virtual List<SynchronizationImage> GetSynchronizationImagesNotLinkedToItems()
        {
            return new List<SynchronizationImage>();
        }

        /// <summary>
        /// Should we disable items that are in the existing menu, but not in the list
        /// of items returned to sync?
        /// </summary>
        /// <returns></returns>
        protected virtual bool ShouldDisableItemsNotProvidedBySync()
        {
            return false;
        }

        /// <summary>
        /// When publishing the menu, should we call MenuManagement.FormatMenusXml?
        /// </summary>
        /// <returns></returns>
        protected virtual bool ShouldFormatMenusXml()
        {
            return true;
        }

        /// <summary>
        /// No implementation in base class, this is implementation specific. Called before publish
        /// for situation specific save.
        /// </summary>
        protected virtual void SaveMenuData(string locationId, string locationMenuId)
        {
        }

        /// <summary>
        /// Synchronize the items - update or insert. Return a list of the items that were synchronized.
        /// </summary>
        /// <param name="orderProcess"></param>
        /// <param name="locationMenuId"></param>
        /// <param name="synchronizationItems"></param>
        /// <param name="company"></param>
        protected virtual async Task<List<Item>> SynchronizeItemsAsync(
            OrderProcess.OrderProcess orderProcess, string locationMenuId, List<SynchronizationItem> synchronizationItems, Company company, ImageSynchronization imageSynchronization)
        {
            List<Item> synchronizedItems = new List<Item>();

            try
            {
                synchronizedItems = await ProcessItemsToSynchronizeAsync(synchronizationItems, orderProcess, imageSynchronization);
                SaveSynchronizedItems(synchronizedItems, orderProcess, company, locationMenuId);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return synchronizedItems;
        }

        /// <summary>
        /// Publish the changed items.
        /// </summary>
        /// <param name="orderProcess"></param>
        /// <param name="locationMenuId"></param>
        /// <param name="location"></param>
        protected void PublishSynchronizationItems(OrderProcess.OrderProcess orderProcess, string locationMenuId, Locations location)
        {
            try
            {
                MenuManagement mm = new MenuManagement(location.Company, location.LocationId, locationMenuId, MenuManagement.MenuManagementSource.LastPublished);
                string itemXmlString = orderProcess.Items.Serialize();
                string menuBoards = MenuManagement.FormatMenuBoardXML(location.LocationId.ToString(), mm.MenuBoardsXml, itemXmlString, locationMenuId);
                
                string menus = string.Empty;
                
                if (ShouldFormatMenusXml())
                {
                    menus = MenuManagement.FormatMenusXml(location.LocationId.ToString(), mm.MenusXml, itemXmlString, locationMenuId);
                }
                else
                {
                    menus = mm.MenusXml;
                }

                string eosMenus = MenuManagement.FormatMenusXml(location.LocationId.ToString(), mm.EOSMenusXml, itemXmlString, locationMenuId);
                string itemClasses = ItemClass.GetItemClassesXml(location.CompanyId, location.LocationIdentifier);
                SaveAdminMessageParameters saveAdminMessageParameters = new SaveAdminMessageParameters
                {
                    Items = itemXmlString,
                    MenuBoards = menuBoards,
                    Menus = menus,
                    EosMenus = eosMenus,
                    ItemClasses = itemClasses,
                    LocationIdentifier = location.LocationIdentifier,
                    LocationMenuId = locationMenuId,
                    Source = "1",
                    SourceText = "Item synchronization"
                };

                SaveAdminMessage saveAdminMessage = new SaveAdminMessage();
                string saveAdminMessageContents = saveAdminMessage.Build(saveAdminMessageParameters);

                //send back to the location via the command processor
                LicensingUtility.SendCommand(location, "SAVEADMIN", saveAdminMessageContents);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

        private void SaveSynchronizedItems(List<Item> synchronizedItems, OrderProcess.OrderProcess orderProcess, Company company, string locationMenuId)
        {
            //If we synchronized items, save changes
            if (synchronizedItems.Count > 0)
            {
                orderProcess.SaveTrackedItems();

                string itemXmlString = orderProcess.Items.Serialize();
                string auditText = "Item synchronization";

                Audit audit = new Audit(company.CompanyId, Audit.AuditAction.Informational, "LocationMenus", new Guid(Location.LocationId), auditText);
                audit.AddDetail(Audit.AuditAction.Publish, "ItemsXml", null);
                audit.Save();

                MenuManagement.SaveLocationItemXmlToLive(company, Location.LocationId, itemXmlString, audit.AuditId, locationMenuId);
            }
        }

        private async Task<List<Item>> ProcessItemsToSynchronizeAsync(List<SynchronizationItem> synchronizationItems, OrderProcess.OrderProcess orderProcess, ImageSynchronization imageSynchronization)
        {
            ItemSynchronization itemSynchronization = new ItemSynchronization();
            
            List<Item> synchronizedItems = new List<Item>();
            foreach (SynchronizationItem synchronizationItem in synchronizationItems)
            {
                Item item = orderProcess.Items.FindItemRecursive(synchronizationItem.POSID);
                if (item != null)
                {
                    await ProcessExistingItemAsync(item, orderProcess, itemSynchronization, synchronizationItem, imageSynchronization, synchronizedItems);
                }
                else
                {
                    if (SyncSettings.AllowNewItemsInMyNextep)
                    {
                        await ProcessNewItemAsync(orderProcess, itemSynchronization, synchronizationItem, imageSynchronization, synchronizedItems);
                    }
                }
            }
            return synchronizedItems;
        }

        private async Task ProcessNewItemAsync(OrderProcess.OrderProcess orderProcess, ItemSynchronization itemSynchronization, 
            SynchronizationItem synchronizationItem, ImageSynchronization imageSynchronization, List<Item> synchronizedItems)
        {
            Item item = itemSynchronization.BuildNewItem(synchronizationItem, orderProcess);

            if (item == null)
            {
                Logger.Publish(Log.LogLevel.Informational, NewItemFailedToCreateLog(synchronizationItem));
            }
            else
            {
                SynchronizationImageInput synchronizationImageInput = new SynchronizationImageInput
                {
                    SynchronizationImages = new List<SynchronizationImage> { synchronizationItem.SynchronizationItemImage },
                    OrderProcess = orderProcess,
                    Item = item
                };

                orderProcess.Items.Add(item.POSId, item);
                orderProcess.TrackChangedItem(item);

                if (SyncSettings.SyncImage && synchronizationItem.SynchronizationItemImage != null)
                {
                    await imageSynchronization.ProcessImagesAsync(synchronizationImageInput);
                }

                synchronizedItems.Add(item);
            }
        }

        private async Task ProcessExistingItemAsync(Item item, OrderProcess.OrderProcess orderProcess, ItemSynchronization itemSynchronization, 
            SynchronizationItem synchronizationItem, ImageSynchronization imageSynchronization, List<Item> synchronizedItems)
        {
            SynchronizationImageInput synchronizationImageInput = new SynchronizationImageInput
            {
                SynchronizationImages = new List<SynchronizationImage> { synchronizationItem.SynchronizationItemImage },
                OrderProcess = orderProcess,
                Item = item
            };

            //if this is not a local item then make it local
            if (item.ContainingOrderProcess.OrderProcessId != orderProcess.OrderProcessId)
            {
                //item is not saved locally, clone it so it is. if it ends up matching the corp item the clone will be deleted anyways
                item = item.Clone(orderProcess);
            }
            item.IsSuppressed = false; //ensure that the item is not deleted locally if doing a local update on the item
            orderProcess.TrackChangedItem(item);

            itemSynchronization.UpdateItem(synchronizationItem, item, SyncSettings);

            if (SyncSettings.SyncImage && synchronizationItem.SynchronizationItemImage != null)
            {
                await imageSynchronization.ProcessImagesAsync(synchronizationImageInput);
            }
            
            synchronizedItems.Add(item);
        }

        private string NewItemFailedToCreateLog(SynchronizationItem synchronizationItem)
        {
            StringBuilder builder = new StringBuilder();
            builder.Append("Synchronization item failed to created. Synchronization item contents:");
            builder.Append($"POSID: {synchronizationItem.POSID}");
            builder.Append($"Price: {synchronizationItem.Price}");
            builder.Append($"Text: {synchronizationItem.Text}");
            builder.Append($"IsEnabled: {synchronizationItem.IsEnabled}");
            builder.Append($"UPC: {synchronizationItem.UPC}");
            return builder.ToString();
        }
    }
}