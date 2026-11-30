using System;
using System.Web;
using System.Collections.Generic;
using System.Text;
using System.Data.SqlClient;
using System.Data;
using NEXTEP.Gateway.OrderProcess.Item;
using System.Web.UI.WebControls;
using NEXTEP.Gateway.Common.Utilities;
using System.Threading.Tasks;
using System.Xml;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Common.Enumerations;
using System.Linq;

namespace NEXTEP.Gateway.OrderProcess
{

    public class OrderProcess : IDisposable
    {
        public Common.API.Company CurrentCompany { get; set; }

        #region members, stucts, and enums

        public struct LocationPublishStatusEventArgs
        {
            public Guid LocationId;
            public bool Error;
            public string StatusMessage;
        }

        public delegate void LocationPublishStatusDelegate(LocationPublishStatusEventArgs args);

        public event LocationPublishStatusDelegate LocationPublishStatus;

        public enum LocationPendingStatus
        {
            Add_RemoveAllExistingItems = 1,
            Add_RemoveAllItemsWherePOSIDExists = 2,
            Add_MoveAllItemsToCorporateLevel = 3,

            NoChanges = 0,

            Remove_DisconnectAndRemoveCorporateItems = -1,
            Remove_CopyAllCorporateItemsToLocationLevel = -2
        }


		private Guid _orderProcessId = Guid.Empty;
		private bool _isAbstract;
		private string _locationMenuId = string.Empty;
		private Guid _locationId = Guid.Empty;
		private string _locationIdentifier = "NOTSET";
		private bool _isSavedCopy;
		private bool _isNew = false;
		private NEXTEP.Gateway.OrderProcess.Item.ItemCollection _items;
        private string _combosXml = string.Empty;
        private string _priorCombosXml = string.Empty;
		private string _locationMasterId = string.Empty;

        private Guid _themeId = Guid.Empty;
        private string _name;
        public List<string> _orderProcessIdsForLocation = new List<string>();

        private string _connectionString;
        private Guid _parentOrderProcessId = Guid.Empty;
        private SqlConnection _connection;

        private OrderProcess _parentOrderProcess = null;
        private OrderProcess _nonSavedCopyOrderProcess = null;

        private List<BaseObject> _pendingDeletion = new List<BaseObject>(1);
        private List<Item.Item> _changedItems = null;
        #endregion

        #region Properties

		public OrderProcess ParentOrderProcess
        {
            get
            {
                if (_parentOrderProcess == null && _parentOrderProcessId != Guid.Empty)
                {
                    Common.API.Logger.Publish(Log.LogLevel.Informational, $"ParentOrderProcess not loaded but id is set. OP:{_orderProcessId}, parent: {_parentOrderProcessId}. Loading now");
                    _parentOrderProcess = new OrderProcess(this.CurrentCompany, _parentOrderProcessId, true);
                }
                else if (_parentOrderProcess == null && NonSavedCopyOrderProcess != null && NonSavedCopyOrderProcess.ParentOrderProcessId != Guid.Empty)
                {
                    _parentOrderProcessId = NonSavedCopyOrderProcess.ParentOrderProcessId;
                    Common.API.Logger.Publish(Log.LogLevel.Informational, $"ParentOrderProcess not loaded but NonSavedCopyOrderPRocess has one. Use it!. OP:{_orderProcessId}, parent: {_parentOrderProcessId}. Loading now");
                    _parentOrderProcess = new OrderProcess(this.CurrentCompany, _parentOrderProcessId, true);
                }

                return _parentOrderProcess;
            }
            set { _parentOrderProcess = value; }
        }

		public List<Item.Item> ChangedItems
		{
			get
			{
				return _changedItems;
			}
			set
			{
				_changedItems = value;
			}
		}

        /// <summary>
        /// If this Order Process is a saved copy, then this property will return the non-saved copy order process.
        /// If this Order Process is not a saved copy, then this property will return null
        /// </summary>
        public OrderProcess NonSavedCopyOrderProcess
        {
            get
            {
                if (_isSavedCopy)
                {
                    if (_nonSavedCopyOrderProcess == null)
                    {
                        //get the non saved copy for this order process. This will be based on either the location or company depending on the use
                        if (_isAbstract)
                        {
                            //this code will most likely never be called.
                            try
                            {
                                //first pull the OP data from the database
                                SqlCommand cmd = new SqlCommand("OrderProcess_GetNonSavedCopyForOrderProcess", _connection);
                                cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcessId;
                                DataTable dt = SQLUtility.ExecuteDataTable(_connection, cmd);

                                if (dt.Rows.Count > 0)
                                {
                                    Guid orderProcessId = new Guid(dt.Rows[0]["OrderProcessId"].ToString());
                                    _nonSavedCopyOrderProcess = new OrderProcess(CurrentCompany, _locationMenuId);
                                    _nonSavedCopyOrderProcess.OrderProcessId = orderProcessId;
                                    _nonSavedCopyOrderProcess.ParentOrderProcess = ParentOrderProcess;
                                    _nonSavedCopyOrderProcess.ParentOrderProcessId = ParentOrderProcessId;
                                    LoadAbstractOrderProcess(false, false);
                                }
                            }
                            finally
                            {
                                if (_connection != null)
                                {
                                    _connection.Close();
                                }
                            }
                        }
                        else
                        {
                            _nonSavedCopyOrderProcess = new OrderProcess(CurrentCompany, _locationMenuId); //, _locationId, false, false);
                            _nonSavedCopyOrderProcess.IsSavedCopy = false;
                            _nonSavedCopyOrderProcess.LocationId = _locationId;
                            _nonSavedCopyOrderProcess.ParentOrderProcess = ParentOrderProcess;
                            _nonSavedCopyOrderProcess.ParentOrderProcessId = ParentOrderProcessId;
                            _nonSavedCopyOrderProcess.LoadLocationOrderProcess(false, false);
                        }
                    }

                    return _nonSavedCopyOrderProcess;
                }
                else
                {
                    return null;
                }
            }
            set
            {
                _nonSavedCopyOrderProcess = value;
            }
        }



        public Guid ParentOrderProcessId
        {
            get { return _parentOrderProcessId; }
            set { _parentOrderProcessId = value; }
        }


        PriceLevels.PriceLevelCollection _priceLevels = null;
        public PriceLevels.PriceLevelCollection PriceLevels
        {
            get
            {
                if (_priceLevels == null)
                {
                    _priceLevels = new NEXTEP.Gateway.OrderProcess.PriceLevels.PriceLevelCollection();
                }

                return _priceLevels;
            }
            set
            {
                _priceLevels = value;
            }
        }

        Combos.ComboCollection _combos = null;
        public Combos.ComboCollection Combos
        {
            get
            {
                if (_combos == null)
                {
                    _combos = new NEXTEP.Gateway.OrderProcess.Combos.ComboCollection();
                }

                return _combos;
            }
            set
            {
                _combos = value;
            }
        }

        public Guid ThemeId
        {
            get { return _themeId; }
            set { _themeId = value; }
        }


        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public bool IsSavedCopy
        {
            get
            {
                return _isSavedCopy;
            }
            set
            {
                _isSavedCopy = value;
            }
        }


        public string LocationMenuId
        {
            get
            {
                return _locationMenuId;
            }
            set
            {
                _locationMenuId = value;
            }
        }

        public Guid LocationId
        {
            get
            {
                return _locationId;
            }
            set
            {
                _locationId = value;
            }
        }

        public string LocationIdentifier
        {
            get
            {
                return _locationIdentifier;
            }
            set
            {
                _locationIdentifier = value;
            }
        }

        public bool IsAbstract
        {
            get
            {
                return _isAbstract;
            }
            set
            {
                _isAbstract = value;
            }
        }

        public bool IsNew
        {
            get
            {
                return _isNew;
            }
            set
            {
                _isNew = value;
            }
        }

        public Guid OrderProcessId
        {
            get
            {
                return _orderProcessId;
            }
            set
            {
                if (_orderProcessId == Guid.Empty)
                {
                    _orderProcessId = value;
                }
            }
        }

        private Guid? _transLock = null;
        private Guid GetTransLock()
        {
            if (_orderProcessId != Guid.Empty)
            {
                return _orderProcessId;
            }
            else if (_transLock == null)
            {
                _transLock = Guid.NewGuid();
            }

            return _transLock.Value;
            
        }

		public bool WeAreNotForcingAFullPublish { get; set; }
		public NEXTEP.Gateway.OrderProcess.Item.ItemCollection Items
		{
			get
			{
				return _items;
			}
			set
			{
				_items = value;
			}
		}

        internal string ConnectionString
        {
            get
            {
                return _connectionString;
            }
        }

        public string CombosXml
        {
            get
            {
                return _combosXml;
            }
            set
            {
                _combosXml = value;
            }
        }

		public bool WillOverrideLocalPrices { get; set; }

		#endregion

		#region Constructors



        /// <summary>
        /// loads orderprocess for passedin locationMenuId.
        /// </summary>
        public OrderProcess(Common.API.Company company, Guid locationId, string locationMenuId, bool savedCopy, bool loadCollections)
        {
            CurrentCompany = company;
            _connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);
			_connection = new SqlConnection(_connectionString);
			_locationId = locationId;
			_isSavedCopy = savedCopy;
			_locationMenuId = locationMenuId;
			WeAreNotForcingAFullPublish = true;
			NEXTEP.Gateway.Common.API.Locations locations = NEXTEP.Gateway.Common.API.Locations.GetLocation(locationId.ToString());
            if (locations != null)
            {
                _locationIdentifier = locations.LocationIdentifier;
            }
			_items = new NEXTEP.Gateway.OrderProcess.Item.ItemCollection(this);
			//loadup the object structure from the db for this location.
			LoadLocationOrderProcess(loadCollections, true);
		}
	   
		// Same constructor as above, but when companyId is required such as to facilitate loading of Category / Subcategory
		public OrderProcess(Common.API.Company company, Guid locationId, string locationMenuId, bool savedCopy, bool loadCollections, 
            Guid companyId)
        {
            CurrentCompany = company;
            _connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);
			_connection = new SqlConnection(_connectionString);
			_locationId = locationId;
			_isSavedCopy = savedCopy;
			_locationMenuId = locationMenuId;
			WeAreNotForcingAFullPublish = true;
			NEXTEP.Gateway.Common.API.Locations locations = NEXTEP.Gateway.Common.API.Locations.GetLocation(locationId.ToString());
            if (locations != null)
            {
                _locationIdentifier = locations.LocationIdentifier;
            }
			_items = new NEXTEP.Gateway.OrderProcess.Item.ItemCollection(this);
			//loadup the object structure from the db for this location.
			LoadLocationOrderProcess(loadCollections, true);
		}

        /// <summary>
        /// loads up an empty order process object. useful for serializing/deserializing data
        /// </summary>
        public OrderProcess(Common.API.Company company, string locationMenuId)
        {
            CurrentCompany = company;
            _connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId); 
			_connection = new SqlConnection(_connectionString);
			_items = new NEXTEP.Gateway.OrderProcess.Item.ItemCollection(this);
			_locationMenuId = locationMenuId;
			WeAreNotForcingAFullPublish = true;

		}


        public OrderProcess(Common.API.Company company, Guid orderProcessId, bool loadCollections, Guid locationId, string locationIdentifier)
        {
            CurrentCompany = company;
            _locationId = locationId;
			_locationIdentifier = locationIdentifier;
			WeAreNotForcingAFullPublish = true;

            LoadOrderProcessById(company, orderProcessId, loadCollections);
        }

        /// <summary>
        /// Opens up a specific order process from the database. use this for loading up abstract order process records
        /// </summary>
        public OrderProcess(Common.API.Company company, Guid orderProcessId, bool loadCollections)
        {
            CurrentCompany = company;
			WeAreNotForcingAFullPublish = true;
			LoadOrderProcessById(company, orderProcessId, loadCollections);
		}

		public OrderProcess(Common.API.Company company, Guid orderProcessId, bool loadCollections, bool isCorpComboUI)
		{
			CurrentCompany = company;
			WeAreNotForcingAFullPublish = true;
			LoadOrderProcessById(company, orderProcessId, loadCollections, isCorpComboUI);
		}

		public OrderProcess() { WeAreNotForcingAFullPublish = true; }

		protected void LoadOrderProcessById(Common.API.Company company, Guid orderProcessId, bool loadCollections, bool isCorpComboUI = false)
		{
			try
			{
                _connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);
                _connection = new SqlConnection(_connectionString);
                _orderProcessId = orderProcessId;
                _items = new NEXTEP.Gateway.OrderProcess.Item.ItemCollection(this);

				LoadAbstractOrderProcess(loadCollections, true, isCorpComboUI);
			}
			finally
			{
				if (_connection != null)
				{
					_connection.Close();
				}
			}
		}



		public void LoadAbstractOrderProcess(bool loadCollections, bool loadParents, bool isCorpComboUI = false)
		{
			SqlCommand cmd = new SqlCommand("OrderProcess_GetOrderProcessByOrderProcessId", _connection);
			cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcessId;
			DataTable dt = SQLUtility.ExecuteDataTable(_connection, cmd);

            //go through the data in the first row to popuplate this object
            _isAbstract = bool.Parse(dt.Rows[0]["IsAbstract"].ToString());
            _isSavedCopy = bool.Parse(dt.Rows[0]["IsSavedCopy"].ToString());
            //*****
            //           _locationMenuId = (dt.Rows[0]["LocationMenuId"].ToString());

            if (dt.Rows[0]["ThemeId"] != DBNull.Value)
            {
                _themeId = new Guid(dt.Rows[0]["ThemeId"].ToString());
            }
            if (dt.Rows[0]["Name"] != DBNull.Value)
            {
                _name = dt.Rows[0]["Name"].ToString();
            }

            if (dt.Rows[0]["LocationId"] != DBNull.Value)
            {
                _locationId = new Guid(dt.Rows[0]["LocationId"].ToString());
            }

            if (dt.Rows[0]["LocationMenuId"] != DBNull.Value)
            {
                _locationMenuId = dt.Rows[0]["LocationMenuId"].ToString();
            }

			if (dt.Rows[0]["ParentOrderProcessId"] != DBNull.Value)
			{
				_parentOrderProcessId = new Guid(dt.Rows[0]["ParentOrderProcessId"].ToString());
                if (loadParents)
                {
                    ParentOrderProcess = new OrderProcess(CurrentCompany, _parentOrderProcessId, loadCollections, _locationId, _locationIdentifier);
                }
			}

			if(dt.Rows[0]["CombosXml"] != DBNull.Value)
			{
				_combosXml = dt.Rows[0]["CombosXml"].ToString();
				_priorCombosXml = _combosXml;
			}	

			//loadup the object structure from the db for this location.
			if (loadCollections)
			{
				_items.Load(loadParents);
			}
			else if(isCorpComboUI)
			{
				_items.Load(loadParents);

				CacheCorporateItems();
			}
		}

		private void CacheCorporateItems()
		{
			StringBuilder builder = new StringBuilder();

			XmlWriterSettings settings = new XmlWriterSettings
			{
				OmitXmlDeclaration = true
			};

			XmlWriter writer = XmlWriter.Create(builder, settings);

			writer.WriteStartElement("ITEMS");

			foreach (Item.Item x in _items.Values)
			{
				x.Serialize(writer);
			}

			writer.WriteEndElement();
			writer.Close();
			HttpContext.Current.Session["LoadedItemsXml"] = builder.ToString();
		}

		#endregion


        SqlTransaction _transaction = null;
        private SqlTransaction Transaction
        {
            get
            {
                return _transaction;
            }
        }

        private void StartTransaction()
        {
            if (_transaction == null && _connection != null && OrderProcessId != Guid.Empty)
            {
                _transaction = _connection.BeginTransaction();

                //call sp the lock the op record...
                SqlCommand cmd = new SqlCommand("OrderProcess_LockOrderProcess", _connection,_transaction);
				cmd.CommandType = CommandType.StoredProcedure;
                Guid lockId = OrderProcessId;
                if (OrderProcessId == Guid.Empty)
                {
                    lockId = GetTransLock();
                }
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = lockId;
				int ret = SQLUtility.ExecuteNonQuery(cmd);
			}
		}

		private void CommitTransaction()
		{
            try
            {
                if (_transaction != null)
                {
                    _transaction.Commit();
                    _transaction.Dispose();
                    _transaction = null;

                    _connection.Close();
                }
            }
            catch (Exception ex)
            {
                NEXTEP.Gateway.Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"OrderProcess.CommitTransaction commit failed for op {OrderProcessId.ToString()}. message: { ex.Message}");
            }

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("OrderProcess_EndSave", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = OrderProcessId;
                int ret = SQLUtility.ExecuteNonQuery(cmd);
            }
		}

		/// <summary>
		/// Saves the entire order process
		/// </summary>
		/// <returns></returns>
		public bool SaveOrderProcessRecord(bool fromComboUI = false)
		{
			try
			{
				//create a new SaveId to tag records with
				DateTime timeStamp = DateTime.Now;

				//first save the op header
				SaveInternal(fromComboUI);
			}
			catch (Exception ex)
			{
                Common.API.Logger.Publish(ex);

				//rethrow for now
				throw;
			}
			
			return true;
		}
        

		private void DeletePending(bool deleteParentPending, string connectionString)
		{
            Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, string.Format("OrderProcess.Save Removing deleted objects. OrderProcessId: {0}, Delete Count: {1}", OrderProcessId.ToString(), _pendingDeletion.Count.ToString()));

			if (NonSavedCopyOrderProcess != null)
			{
				NonSavedCopyOrderProcess.DeletePending(false, connectionString);
			}

			if (_pendingDeletion != null)
			{
				//update the deleted items collection
				foreach (BaseObject bo in _pendingDeletion)
				{
                    try
                    {
                        bo.Delete(connectionString);
                    }
                    catch (Exception ex)
                    {
                        Common.API.Logger.Publish(Log.LogLevel.Informational, $"Error deleting object: {bo.ToString()}. Error: {ex.Message}");
                    }
				}
			}

			if (ParentOrderProcess != null)
			{
				ParentOrderProcess.DeletePending(true, connectionString);
			}

			if (_pendingDeletion != null)
			{
				_pendingDeletion.Clear();
			}
		}

        /// <summary>
        /// Tags an item to saved saved when SaveTrackedItems() is called
        /// </summary>
        public void TrackChangedItem(Item.Item item)
        {
            if (_changedItems == null)
            {
                _changedItems = new System.Collections.Generic.List<NEXTEP.Gateway.OrderProcess.Item.Item>();
            }


            if (!_changedItems.Contains(item))
            {
                _changedItems.Add(item);
            }
        }

        /// <summary>
        /// Tags an item to be deleted (item will be supressed) when SaveTrackedItems() is called
        /// </summary>
        public void TrackDeletedItem(Item.Item item)
        {
            item.IsSuppressed = true;
            TrackChangedItem(item);
            //  UnTrackItem(item);
        }

        public void UnTrackItem(Item.Item item)
        {
            if (_changedItems != null && _changedItems.Contains(item))
            {
                _changedItems.Remove(item);
            }
        }

		/// <summary>
		/// Old version being called by existing code
		/// </summary>
		public void SaveTrackedItems(string companyId = null, string locationNumber = null)
		{
			SaveTrackedItems(false, companyId, locationNumber);
		}
		/// <summary>
		/// Saves all items that were tracked via calling TrackChangedItem(...) or TrackDeletedItem(...)
		/// </summary>
		public void SaveTrackedItems(bool saveToAllLocations, string companyId = null, string locationNumber = null)
		{
			try
			{
                Common.API.Logger.Publish(Log.LogLevel.Informational, string.Format("OrderProcess.SaveTrackedItems Begin Saving tracked items. OrderProcessId: {0}", OrderProcessId.ToString()));
                _connection.Open();
				StartTransaction();

                if (companyId != null && locationNumber != null && CanPublishDeltas(companyId, locationNumber) && !HasDeletedItems(_changedItems))
                {
                    DeltaItemsXmlStrings = new List<string>();
                }
                else
                {
                    DeltaItemsXmlStrings = null;
                }
                

                try
                {
                    SaveOrderProcessRecord();

                    DeletePending(true, _connectionString);
                    
                    //need to loop through the changed items and save them.
                    DateTime timeStamp = DateTime.Now;

                    if (_changedItems != null)
                    {
                        Item.Item liveItem = null;
                        OrderProcess liveOp = NonSavedCopyOrderProcess;

                        Common.API.Logger.Publish(Log.LogLevel.Informational, $"OrderProcess.SaveTrackedItems saving item add/updates. count: {_changedItems.Count.ToString()}");
                        int count = 0;
                        //only the saved copies were being edited. loop through the changes that happened and take action
                        Parallel.ForEach<Item.Item>(_changedItems, item =>
                        //foreach (Item.Item item in _changedItems)
                        {
                            bool save = true;
                            if (liveOp != null)
                            {
                                liveItem = liveOp.Items.FindItemRecursive(item.Identifier);
                                if (liveItem != null)
                                {
                                    //only do a new save if the saved copy is different than the live item. else just remove the saved item
                                    save = !liveItem.Equals(item);
                                }
                            }

                            try
                            {
                                if (save)
                                {
                                    Items.SaveItem(_connectionString, timeStamp, item);

                                    if (DeltaItemsXmlStrings != null)
                                    {
                                        DeltaItemsXmlStrings.Add(GetDeltaItemXml(item));
                                    }
                                }
                                else
                                {
                                    //this item matches the item that is already live... just remove it
                                    item.Delete(_connectionString);
                                }
                            }
                            catch (Exception exItem)
                            {
                                Common.API.Logger.Publish(Log.LogLevel.Informational, $"Error saving item {item.ToString()}. Error: {exItem.Message}");
                            }

                            count++;
                            if (count % 100 == 0)
                            {
                                Common.API.Logger.Publish(Log.LogLevel.Informational, $"OrderProcess.SaveTrackedItems - saved so far: {count}");
                            }
                        }
                        );

                        _changedItems.Clear();
                    }
                }
                catch (Exception ex)
                {
                    Common.API.Logger.Publish(ex);
                }
				
                NEXTEP.Gateway.Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, string.Format("OrderProcess.SaveTrackedItems Done Saving tracked items.  OrderProcessId: {0}", OrderProcessId.ToString()));

                try
                {
                    CommitTransaction();
                }
                catch (Exception ex)
                {
                    NEXTEP.Gateway.Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, $"OrderProcess.SaveTrackedItems commit failed for op {OrderProcessId.ToString()}. message: { ex.Message}");
                }
            }
			finally
			{
                try
                {
                    if (_connection != null && _connection.State != ConnectionState.Closed)
                    {
                        _connection.Close();
                    }
                }
                catch (Exception ex)
                {
                    NEXTEP.Gateway.Common.API.Logger.Publish(ex);
                }
                
			}
		}

        private bool HasDeletedItems(List<Item.Item> _changedItems)
        {
            return _changedItems != null && _changedItems.Where(x => x.IsSuppressed).ToList().Count() > 0;
        }

        public List<string> DeltaItemsXmlStrings { get; set; }

        private string GetDeltaItemXml(Item.Item item)
        {
            StringBuilder itemBuilder = new StringBuilder();
            XmlWriterSettings settings = new XmlWriterSettings();
            settings.OmitXmlDeclaration = true;
            XmlWriter writer = XmlWriter.Create(itemBuilder, settings);
            item.Serialize(writer);
            writer.Close();
            return itemBuilder.ToString();
        }

        public bool CanPublishDeltas(string companyId, string locationNumber)
        {
            SoftwareVersionNumber softwareVersion = new SoftwareVersionNumber();
            string FeatureVersion = softwareVersion.GetSoftwareFeatureVersionNumber(SoftwareFeatures.ItemDeltaPublishing, companyId);
            string TMVersion = softwareVersion.GetTMSoftwareVersion(companyId, locationNumber);
            if (WeAreNotForcingAFullPublish && softwareVersion.CompareFeatureAndTMVersion(FeatureVersion, TMVersion) && !IsDeli(companyId))
            {
                return true;
            }
            return false;
        }

        private static bool IsDeli(string companyId)
        {
            Modules.DataBaseType dbType = NEXTEP.Gateway.Common.API.Modules.GetDataBaseType(companyId);
            if (dbType == Modules.DataBaseType.Deli)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Adds an base object to the list of object that will be deleted on Save(...)
        /// Object will not be deleted from database until Save() is called.
        /// </summary>
        /// <param name="bo"></param>
        public void DeleteObject(BaseObject bo)
		{
			_pendingDeletion.Add(bo);
		}


        /// <summary>
        /// Deletes this order process from the database
        /// </summary>
        public void Delete()
        {
            OrderProcess.DeleteOrderProces(_connection, _orderProcessId);
        }

		/// <summary>
		/// Deletes this order process from the database
		/// </summary>
		public static void DeleteOrderProces(SqlConnection con, Guid orderProcessId)
		{
			try
			{
				con.Open();
				//first pull the OP data from the database
				SqlCommand cmd = new SqlCommand("OrderProcess_RemoveOrderProcess", con);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = orderProcessId;
				SQLUtility.ExecuteNonQuery(cmd);
			}
			//TODO: BFM do we even need this?
			catch
			{
				//rethrow for now
				throw;
			}
			finally
			{
				con.Close();
			}
		}



        public static void DeleteSavedCopies(Common.API.Company company, string orderProcessId)
        {
            string connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);
            SqlConnection con = new SqlConnection(connectionString);
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@OrderProcessId", SqlDbType.VarChar, 128);
                prm[0].Value = orderProcessId;

                SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "OrderProcess_DeleteAllItemsForOrderProcess", prm);

            }
            finally
            {
                con.Close();
            }
        }

	 
		public List<Item.Item> GetItemsAsList(bool parents = true)
		{
			List<Item.Item> items = new List<Item.Item>();
			AppendItemsList(items, parents);
			return items;
		}

        private void AppendItemsList(List<Item.Item> items, bool loadParents)
        {
            foreach (Item.Item item in Items.Values)
            {
                //skip if no posid or identifier
                if (string.IsNullOrWhiteSpace(item.POSId) || string.IsNullOrWhiteSpace(item.Identifier))
                {
                    continue;
                }

                //load items, if the item is already added that means that the child overrode this item and it is already added 
                //or this means that the saved copy overrode it and it is already added
                //if the item is a saved copy and is flagged for delete then  also skip this item
                if (!item.IsOverridden && !item.IsSuppressed)
                {
                    items.Add(item);
                }
            }

            //if this is a saved copy then grab all the items from the non saved copy version
            if (this.IsSavedCopy && NonSavedCopyOrderProcess != null)
            {
                NonSavedCopyOrderProcess.AppendItemsList(items, false);
            }

            //traverse to the top the hierarchy and start loading items from the top down.
            if (ParentOrderProcess != null && loadParents)
            {
                ParentOrderProcess.AppendItemsList(items, true);
            }
        }


        public DataTable GetItemsDataTable()
        {
            return GetItemsDataTable(false, null, null);
        }

        /// <summary>
        /// Creates a datatable for the hierarchy of items.
        /// If this order process is a saved copy, the items from the non saved copy that are not overridden will be brought it
        /// </summary>
        /// <returns></returns>
        public DataTable GetItemsDataTable(bool getExtendedColumns, string attributeName, string attributeValue, bool caseSensitive = true)
		{

			//start with the top parent and loop through all items, building the datatable along the way
			DataTable dt = new DataTable("Items");
            dt.CaseSensitive = caseSensitive;
			dt.Columns.Add("Enabled", Type.GetType("System.String"));
			dt.Columns.Add("POSId", Type.GetType("System.String"));
			dt.Columns.Add("ButtonText", Type.GetType("System.String"));
			dt.Columns.Add("Price", Type.GetType("System.Decimal"));
			dt.Columns.Add("ItemId", Type.GetType("System.String"));
			dt.Columns.Add("Identifier", Type.GetType("System.String"));
			dt.Columns.Add("MultiPriced", Type.GetType("System.Boolean"));
			dt.Columns.Add("ButtonTextPOSID", Type.GetType("System.String"));
			dt.Columns.Add("KitchenText", Type.GetType("System.String"));
			dt.Columns.Add("POSText", Type.GetType("System.String"));
			dt.Columns.Add("ReceiptText", Type.GetType("System.String"));
			dt.Columns.Add("MenuBoardText", Type.GetType("System.String"));
			dt.Columns.Add("Description", Type.GetType("System.String"));
			dt.Columns.Add("MenuBoardDescription", Type.GetType("System.String"));
			dt.Columns.Add("Prices", Type.GetType("System.String"));
			dt.Columns.Add("ItemClassId", Type.GetType("System.String"));          // GUID
			dt.Columns.Add("ParentItemClassId", Type.GetType("System.String"));  // GUID
			dt.Columns.Add("Category", Type.GetType("System.String"));           // Text for ParentItemClassId if present, otherwise text for ItemClassId
			dt.Columns.Add("SubCategory", Type.GetType("System.String"));        // Text for ItemClassId if ParentItemClassId is present
			dt.Columns.Add("IsLookupOnly", Type.GetType("System.String"));
			dt.Columns.Add("ItemOrModifier", Type.GetType("System.String"));
            dt.Columns.Add("OverrideState", Type.GetType("System.String"));
            dt.Columns.Add("SearchText", Type.GetType("System.String"));

			if (getExtendedColumns)
			{
				dt.Columns.Add("Image", Type.GetType("System.String"));
				dt.Columns.Add("MenuBoardImage", Type.GetType("System.String"));
				dt.Columns.Add("Daypart", Type.GetType("System.String"));
				dt.Columns.Add("Alcoholflag", Type.GetType("System.String"));
				dt.Columns.Add("Buildgroup", Type.GetType("System.String"));
				dt.Columns.Add("Upsellflag", Type.GetType("System.String"));
				dt.Columns.Add("Pound", Type.GetType("System.String"));
				dt.Columns.Add("Slice", Type.GetType("System.String"));
				dt.Columns.Add("Container", Type.GetType("System.String"));
				dt.Columns.Add("Quantity", Type.GetType("System.String"));
				dt.Columns.Add("Saleflag", Type.GetType("System.String"));
				dt.Columns.Add("Newflag", Type.GetType("System.String"));
				dt.Columns.Add("SuggestedModifierColumnName", Type.GetType("System.String"));
				dt.Columns.Add("SuggestedModifierValue", Type.GetType("System.String"));
				dt.Columns.Add("RecipeItemColumnName", Type.GetType("System.String"));
				dt.Columns.Add("RecipeItemColumnValue", Type.GetType("System.String"));
				dt.Columns.Add("RecipeQuantityColumnName", Type.GetType("System.String"));
				dt.Columns.Add("RecipeQuantityColumnValue", Type.GetType("System.String"));
				dt.Columns.Add("AttributeTitleName", Type.GetType("System.String"));
				dt.Columns.Add("AttributeTitleValue", Type.GetType("System.String"));
				dt.Columns.Add("AttributeValueName", Type.GetType("System.String"));
				dt.Columns.Add("AttributeValueValue", Type.GetType("System.String"));
			}

            DataColumn[] cols = new DataColumn[1];
            cols[0] = dt.Columns[5];
            dt.PrimaryKey = cols;

			//load the objects (will load all parent objects and tie the relationships together
			if (this.Items == null)
			{
                Common.API.Logger.Publish(Log.LogLevel.Informational, "Error: OrderProcess.GetItemsDataTable: Items object is null.");
			}
			else
			{
				if (!this.Items.IsLoaded)
				{
					this.Items.Load(true);
				}

                AppendItemsDataTable(dt, true, getExtendedColumns, attributeName, attributeValue);
            }

            return dt;
        }

		public void CheckIfCorpListNeedsToUpdateItsCombosXml(XmlElement parentCombosXml)
		{
			string currentChildCombos = CombosXml;
			CombosXml = Combo.MergeCombosXml(Combo.GetCombosXmlFromString(currentChildCombos), parentCombosXml, false);
			UpdateCorpOrderProcessComboXml(currentChildCombos);
		}

		private void UpdateCorpOrderProcessComboXml(string currentChildCombos)
		{
			if (currentChildCombos.ToLower() != CombosXml.ToLower())
			{
				SaveOrderProcessRecord(false);
			}
		}


        #region Location Methods
        public void AddLocation(Guid locationId, LocationPendingStatus status)
        {
            try
            {
                _connection.Open();
                SqlCommand cmd = new SqlCommand("OrderProcess_CreateOrderProcessLocation", _connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcessId;
                cmd.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value = locationId;
                cmd.Parameters.Add("@PendingChange", SqlDbType.Int).Value = (int)status;
                SQLUtility.ExecuteNonQuery(cmd);
            }
            //TODO: BFM do we even need this?
            catch
            {
                throw;
            }
            finally
            {
                _connection.Close();
            }
        }

        public void UpdateLocation(Guid locationId, LocationPendingStatus status)
        {
            try
            {
                _connection.Open();
                SqlCommand cmd = new SqlCommand("OrderProcess_UpdateOrderProcessLocation", _connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcessId;
                cmd.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value = locationId;
                if (status != LocationPendingStatus.NoChanges)
                {
                    cmd.Parameters.Add("@PendingChange", SqlDbType.Int).Value = (int)status;
                }
                SQLUtility.ExecuteNonQuery(cmd);
            }
            //TODO: BFM do we even need this?
            catch
            {
                throw;
            }
            finally
            {
                _connection.Close();
            }
        }

        internal void DeleteLocation(Guid locationId)
        {
            try
            {
                _connection.Open();
                SqlCommand cmd = new SqlCommand("OrderProcess_DeleteOrderProcessLocation", _connection);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcessId;
                cmd.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value = locationId;
                SQLUtility.ExecuteNonQuery(cmd);
            }
            //TODO: BFM do we even need this?
            catch
            {
                throw;
            }
            finally
            {
                _connection.Close();
            }
        }

		/// <summary>
		/// undoes any pending change to the Locations tied to this order process
		/// </summary>
		public void UndoPendingLocationChanges()
		{
			try
			{
				_connection.Open();
				SqlCommand cmd = new SqlCommand("OrderProcess_ClearPendingLocationChanges", _connection);
				cmd.CommandType = CommandType.StoredProcedure;
				cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcessId;
				SQLUtility.ExecuteNonQuery(cmd);
			}
			finally
			{
				_connection.Close();
			}
		}


        private string _changeDescription;

        public string ChangeDescription
        {
            get { return _changeDescription; }
            set { _changeDescription = value; }
        }

        /// <summary>
        /// updates the database for all pending location changes and returns list of locationid that were updated
        /// </summary>
        /// <returns></returns>
        public System.Collections.Generic.List<OrderProcess> CommitLocationChanges(string companyId)
        {

            System.Collections.Generic.List<OrderProcess> changedOrderProcesses = new List<OrderProcess>();

            try
            {
                //get the locations that have changes.
                SqlCommand cmd = new SqlCommand("OrderProcess_GetOrderProcessLocationsByOrderProcessId", _connection);
                cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcessId;
                DataTable dt = SQLUtility.ExecuteDataTable(_connection, cmd);
                LocationPublishStatusEventArgs args = new LocationPublishStatusEventArgs();

                ReportLocationPublishStatus("Starting processing of location changes", Guid.Empty, false);

				if (dt.Rows.Count == 0)
				{
					return changedOrderProcesses; //nothing to do since there are no locatoins
				}
				else
				{
                    LocationPendingStatus status = LocationPendingStatus.NoChanges;
                    Guid locationId = Guid.Empty;
					foreach (DataRow dr in dt.Rows)
					{
						//if there is no change then just get the next record
						if (dr["PendingChange"] == DBNull.Value)
						{
							continue;
						}

						status = (LocationPendingStatus)Convert.ToInt32(dr["PendingChange"]);
						locationId = new Guid(Convert.ToString(dr["LocationId"]));
						args.LocationId = locationId;
						args.Error = false;
						args.StatusMessage = "";

                        OrderProcess activeOP = null;
                        bool ret = false;
                        string activeLocationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(CurrentCompany, locationId.ToString());

                        //need to loop through all menus and set them all to be children of the parent corp item list
                        DataTable dtMenus = Common.API.MenuManagement.GetLocationMenuIdsForLocation(CurrentCompany, locationId.ToString());
                        foreach (DataRow menuRow in dtMenus.Rows)
                        {
                            string locationMenuId = menuRow["LocationMenuId"].ToString();

                            //remove all saved copies first                         
                            Common.API.MenuManagement.DeleteLocationMenuSaves(CurrentCompany, locationId.ToString(), Common.API.Users.GetCurrentLoggedInUser(), locationMenuId);

							//string locationMenuId = Common.API.MenuManagement.FindActiveLocationMenuId(CurrentCompany, locationId.ToString());
							OrderProcess opSavedCopy = new OrderProcess(CurrentCompany, locationMenuId)
							{
								LocationId = locationId,
								IsSavedCopy = true
							};

							if (locationMenuId == activeLocationMenuId)
                            {
                                activeOP = opSavedCopy;
                            }

                            //if add set the parent, else remove
                            if ((int)status > (int)LocationPendingStatus.NoChanges)
                            {
                                opSavedCopy.ParentOrderProcessId = _orderProcessId;
                                opSavedCopy.ParentOrderProcess = this;

                                opSavedCopy.NonSavedCopyOrderProcess.ParentOrderProcessId = _orderProcessId;
                                opSavedCopy.NonSavedCopyOrderProcess.ParentOrderProcess = this;

								OrderProcess parentProcess = new OrderProcess(CurrentCompany, string.Empty)
								{
									OrderProcessId = opSavedCopy.ParentOrderProcessId
								};
								parentProcess.LoadAbstractOrderProcess(false, false);

								opSavedCopy.CombosXml = Combo.MergeCombosXml(Combo.GetCombosXmlFromString(opSavedCopy.CombosXml), Combo.GetCombosXmlFromString(parentProcess.CombosXml), false);
							}
                            else
                            {
                                opSavedCopy.ParentOrderProcessId = Guid.Empty;
                                opSavedCopy.ParentOrderProcess = null;

                            opSavedCopy.NonSavedCopyOrderProcess.ParentOrderProcessId = Guid.Empty;
                            opSavedCopy.NonSavedCopyOrderProcess.ParentOrderProcess = null;
                        }

							//commit the change to the parent logic before doing the rest of the logic
							opSavedCopy.LoadLocationOrderProcess(false, false);
                            opSavedCopy.SaveOrderProcessRecord();
                            opSavedCopy.NonSavedCopyOrderProcess.SaveOrderProcessRecord();
                            ReportLocationPublishStatus("Location's Parent Changed", locationId, false);

                            //based on the status take the required action
                            switch (status)
                            {
                                case LocationPendingStatus.Add_MoveAllItemsToCorporateLevel:
                                    ret = AddLocation_MoveAllLocationItemsToCorporateLevel(opSavedCopy);
                                    ChangeDescription = "Added to corporate item list. Moved all items to corporate level.";
                                    break;
                                case LocationPendingStatus.Add_RemoveAllExistingItems:
                                    ret = AddLocation_RemoveAllExistingItems(opSavedCopy);
                                    ChangeDescription = "Added to corporate item list. Removed all existing items.";
                                    break;
                                case LocationPendingStatus.Add_RemoveAllItemsWherePOSIDExists:
                                    ret = AddLocation_RemoveAllItemsWherePOSIDExists(opSavedCopy);
                                    ChangeDescription = "Added to corporate item list. Removed all items where posid exited at the corporate level.";
                                    break;
                                case LocationPendingStatus.Remove_CopyAllCorporateItemsToLocationLevel:
                                    ret = RemoveLocation_CopyAllCorporateItemsToLocationLevel(opSavedCopy);
                                    ChangeDescription = "Removed from corporate item list. Copied all items to location level.";
                                    break;
                                case LocationPendingStatus.Remove_DisconnectAndRemoveCorporateItems:
                                    ret = RemoveLocation_DisconnectAndRemoveCorporateItems(opSavedCopy);
                                    ChangeDescription = "Removed from corporate item list. Removed all corporate items from location level.";
                                    break;
                            }

                        }

						if (ret && activeOP != null)
						{
							changedOrderProcesses.Add(activeOP);

                            if ((int)status > 0)
                            {
                                //update location since pending change was an add
                                UpdateLocation(locationId, LocationPendingStatus.NoChanges);
                            }
							else
							{
								//remove location since pending change was for a remove
								DeleteLocation(locationId);
							}
						}
					}

                    if ((int)status > 0)
                    {

                        AttachParentToAll(CurrentCompany.CompanyId, locationId, _orderProcessId);
                    }
                }

                ReportLocationPublishStatus("Process of location changes complete. Ready to publish items to changed locations.", Guid.Empty, false);

				return changedOrderProcesses;
			}
			finally
			{
				_connection.Close();
			}
		}
		#endregion

		#region Private Methods


        private static void AttachParentToAll(string companyId, Guid locationId, Guid parentOrderProcessId)
        {
            string connectionString = Database.GetConnectionStringForMyMenus(companyId);
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                //first pull the OP data from the database
                SqlCommand cmd = new SqlCommand("OrderProcess_AttachParentToAll", con);
                cmd.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value = locationId;
                cmd.Parameters.Add("@ParentOrderProcessId", SqlDbType.UniqueIdentifier).Value = parentOrderProcessId;
                cmd.CommandType = CommandType.StoredProcedure;
                SQLUtility.ExecuteNonQuery(cmd);
            }

        }

        private string GetItemTextValue(Item.Item item, Text.TextType textType)
        {
            if (item.Texts.Count == 0 && item.Parent != null
                    && item.Parent.Texts.ContainsKey(textType)
                    && item.Parent.Texts[textType].ContainsKey("English"))
            {
                return item.Parent.Texts[textType]["English"].ItemText;
            }
            else if (item.Texts.ContainsKey(textType) && item.Texts[textType].ContainsKey("English"))
            {
                return item.Texts[textType]["English"].ItemText;
            }
            else
            {
                return string.Empty;
            }
        }

        private void AppendItemsDataTable(DataTable dt, bool loadParents, bool getExtendedColumns, string attributeName, string attributeValue)
        {
            string enabled;
            string posId;
            string buttonText;
            string price = string.Empty;
            string itemId;
            string identifier;
            bool multiprices = false;
            string kitchenText = string.Empty;
            string menuBoardText = string.Empty;
            string description = string.Empty;
            string menuBoardDescription = string.Empty;
            StringBuilder prices = new StringBuilder();
            string itemClassId = string.Empty;
            string parentItemClassId = string.Empty;
            string receiptText = string.Empty;
            string posText = string.Empty;
            string IsLookupOnly = string.Empty;
            string Category = string.Empty;
            string SubCategory = string.Empty;
            var genericAttributeAndValue = new Dictionary<string, int>();
			int attributeIndex;
			string itemOrModifier = "Item";
            int OverrideState;
            string searchText = string.Empty;


            foreach (Item.Item item in Items.Values)
			{

                posId = item.POSId;
                identifier = item.Identifier;

                //skip if no posid or identifier
                if (posId == null || posId.Length == 0 || identifier == null || identifier.Length == 0)
                {
                    continue;
                }

                //load items, if the item is already added that means that the child overrode this item and it is already added 
                //or this means that the saved copy overrode it and it is already added
                //if the item is a saved copy and is flagged for delete then  also skip this item
                if (!item.IsOverridden && !item.IsSuppressed)
                {
                    try
                    {
                        enabled = item.IsEnabled.ToString();
                        buttonText = GetItemTextValue(item, Text.TextType.ButtonText);
                        kitchenText = GetItemTextValue(item, Text.TextType.KitchenText);
                        menuBoardText = GetItemTextValue(item, Text.TextType.MenuBoardText);
                        description = GetItemTextValue(item, Text.TextType.Description);
                        menuBoardDescription = GetItemTextValue(item, Text.TextType.MenuBoardDescription);
                        receiptText = GetItemTextValue(item, Text.TextType.ReceiptText);
                        posText = GetItemTextValue(item, Text.TextType.POSText);
                        IsLookupOnly = item.IsLookupOnly.HasValue ? item.IsLookupOnly.ToString() : "False";
                        Category = (item.Category == null ? "" : item.Category);
                        SubCategory = (item.SubCategory == null ? "" : item.SubCategory);
                        itemOrModifier = (item.Type == null ? "" : item.Type.Value.ToString());
                        OverrideState = (int)item.OverrideState;
                        searchText = $"{buttonText?.ToLower()} {posId?.ToLower()} {identifier?.ToLower()} {posText?.ToLower()} {receiptText?.ToLower()} {kitchenText?.ToLower()} {description?.ToLower()} {menuBoardDescription?.ToLower()} {menuBoardText?.ToLower()}";

                        price = (item.Prices.GetFirstPrice().ItemPrice ?? 0m).ToString("########.00");

                        if (item.Prices.Count > 1)
                        {
                            multiprices = true;
                        }

                        itemId = item.ID.ToString();

                        prices = new StringBuilder();
                        //Create a pipe delimited string of prices to be used by the item grid for searching.
                        foreach (NEXTEP.Gateway.OrderProcess.Item.Price itemPrice in item.Prices.GetSortedPricesByPriceLevel())
                        {
                            if (prices.Length > 0)
                            {
                                prices.Append("|");
                            }
                            prices.Append(itemPrice.ItemPrice.Value.ToString("0.00"));
                        }
                        //prices = string.Join("|", item.Prices.GetSortedPrices().ToArray());
                        itemClassId = item.ItemClassId.ToString();
                        parentItemClassId = item.ParentItemClassId.ToString();

                        if (getExtendedColumns)
                        {
                            string buttonImage = null;
                            string mbImage = null;

							if (item.Media.ContainsKey(Media.MediaType.ButtonImage))
							{
								buttonImage = item.Media[Media.MediaType.ButtonImage].FileName;
							}
							if (item.Media.ContainsKey(Media.MediaType.MenuBoardImage))
							{
								mbImage = item.Media[Media.MediaType.MenuBoardImage].FileName;
							}

                            bool pound = false;
                            bool slice = false;
                            bool container = false;
                            bool quantity = false;

                            foreach (UOM uom in item.UOMs)
                            {
                                switch (uom.Type)
                                {
                                    case UOM.UOMType.Container:
                                        container = true;
                                        break;
                                    case UOM.UOMType.Pound:
                                        pound = true;
                                        break;
                                    case UOM.UOMType.Quantity:
                                        quantity = true;
                                        break;
                                    case UOM.UOMType.Slice:
                                        slice = true;
                                        break;
                                }

							}
							
							DataRow dr = dt.NewRow();
							dr["Enabled"] = enabled;
							dr["IsLookupOnly"] = IsLookupOnly;
							dr["POSId"] = posId;
							dr["ButtonText"] = buttonText;
							dr["POSText"] = posText;
							dr["Price"] = price;
							dr["ItemId"] = itemId;
							dr["Identifier"] = identifier;
							dr["MultiPriced"] = multiprices;
							dr["ButtonTextPOSID"] = buttonText + " - " + posId;
							dr["KitchenText"] = kitchenText;
							dr["ReceiptText"] = receiptText;
							dr["MenuBoardText"] = menuBoardText;
							dr["Description"] = description;
							dr["MenuBoardDescription"] = menuBoardDescription;
							dr["Prices"] = price;
							dr["Category"] = item.Category;
							dr["SubCategory"] = item.SubCategory;
							dr["ItemClassId"] = itemClassId;
							dr["ParentItemClassId"] = parentItemClassId;
							dr["Image"] = buttonImage;
							dr["Menuboardimage"] = mbImage;
							dr["ItemOrModifier"] = (item.Type == null ? "" : item.Type.Value.ToString());
							dr["Daypart"] = item.DayPart;
							dr["Alcoholflag"] = (item.IsAlcohol == null ? "" : item.IsAlcohol.Value.ToString());
							dr["Buildgroup"] = item.BuildGroup;
							dr["Upsellflag"] = (item.IsUpSell == null ? "" : item.IsUpSell.Value.ToString());
							dr["Pound"] = pound.ToString();
							dr["Slice"] = slice.ToString();
							dr["Container"] = container.ToString();
							dr["Quantity"] = quantity.ToString();
							dr["Saleflag"] = (item.IsSale == null ? "" : item.IsSale.Value.ToString());
							dr["Newflag"] = (item.IsNew == null ? "" : item.IsNew.Value.ToString());
							if (item.GetAttributes().Count > 0)
							{
								//Add a row for each attribute, for each distinct posid.
								//
								//In order to dynamically show columns for attributes, there can be multiple rows per
								//posid. We group on the posid in the report, then add a column group which groups on Attribute name.
								foreach (KeyValuePair<string, NEXTEP.Gateway.OrderProcess.Item.Attribute> kvp in item.GetAttributes())
								{
									if (genericAttributeAndValue.ContainsKey(kvp.Value.Name.ToLower()))
									{
										attributeIndex = genericAttributeAndValue[kvp.Value.Name.ToLower()];
									}
									else
									{
										attributeIndex = genericAttributeAndValue.Keys.Count;
										//don't want to have separate entries for New and new
										genericAttributeAndValue.Add(kvp.Value.Name.ToLower(), genericAttributeAndValue.Keys.Count);
									}

                                    DataRow drAttribute = dt.NewRow();
                                    drAttribute.ItemArray = dr.ItemArray;

                                    //Identifier is constrained to be unique, this value is not on the report so ok to put a guaranteed unique value there.
                                    drAttribute["Identifier"] = System.Guid.NewGuid();
                                    drAttribute["AttributeTitleName"] = "attr" + attributeIndex.ToString();
                                    drAttribute["AttributeTitleValue"] = kvp.Value.Name;
                                    drAttribute["AttributeValueName"] = "attrvalue" + attributeIndex.ToString();
                                    drAttribute["AttributeValueValue"] = kvp.Value.Value;
                                    dt.Rows.Add(drAttribute);
                                }
                            }
                            else
                            {
                                //They don't have any attributes, just add the row like normal.
                                dr["AttributeTitleName"] = "attr0";
                                dr["AttributeTitleValue"] = string.Empty;
                                dr["AttributeValueName"] = "attrvalue0";
                                dr["AttributeValueValue"] = string.Empty;
                            }

                            int suggestedModifierIndex = 0;
                            SortedDictionary<string, SuggestedModifier> suggestedModifiers = item.GetSuggestedMods();
                            if (suggestedModifiers.Values.Count > 0)
                            {
                                foreach (SuggestedModifier suggestedModifier in suggestedModifiers.Values)
                                {
                                    DataRow drSuggestedModifier = dt.NewRow();
                                    drSuggestedModifier.ItemArray = dr.ItemArray;

                                    drSuggestedModifier["Identifier"] = Guid.NewGuid();
                                    drSuggestedModifier["SuggestedModifierColumnName"] = string.Format("suggested{0}", suggestedModifierIndex);
                                    drSuggestedModifier["SuggestedModifierValue"] = suggestedModifier.SuggestedModifierItem.Identifier;
                                    dt.Rows.Add(drSuggestedModifier);

                                    suggestedModifierIndex++;
                                }
                            }
                            else
                            {
                                dr["SuggestedModifierColumnName"] = "suggested0";
                                dr["SuggestedModifierValue"] = string.Empty;
                            }

                            int recipeIndex = 0;
                            SortedDictionary<string, Recipe> recipes = item.GetRecipes();
                            if (recipes.Values.Count > 0)
                            {
                                foreach (Recipe recipe in recipes.Values)
                                {
                                    DataRow drRecipe = dt.NewRow();
                                    drRecipe.ItemArray = dr.ItemArray;

                                    drRecipe["Identifier"] = Guid.NewGuid();
                                    drRecipe["RecipeItemColumnName"] = string.Format("recipe{0}", recipeIndex);
                                    drRecipe["RecipeItemColumnValue"] = recipe.ItemIdentifier;
                                    //drRecipe["RecipeQuantityColumnName"] = string.Format("recipequantity{0}", recipeIndex);
                                    //drRecipe["RecipeQuantityColumnValue"] = recipe.UseQuantity;
                                    dt.Rows.Add(drRecipe);

                                    recipeIndex++;
                                }
                            }
                            else
                            {
                                dr["RecipeItemColumnName"] = "recipe0";
                                dr["RecipeItemColumnValue"] = string.Empty;
                                //dr["RecipeQuantityColumnName"] = "recipequantity0";
                                //dr["RecipeQuantityColumnValue"] = string.Empty;
                            }

							dt.Rows.Add(dr);
						}
						else
						{
							if (!string.IsNullOrEmpty(attributeName) && !string.IsNullOrEmpty(attributeValue))
							{
								bool added = false;
								foreach (KeyValuePair<string, Item.Attribute> attr in item.GetAttributes())
								{
									if (attr.Value.Name.ToLower() == attributeName.ToLower())
									{
                                        if (attributeValue == "*" || attr.Value.Value.ToLower() == attributeValue.ToLower() && attributeName.ToLower() != "upc")
										{
											if (!added)
											{
                                                //columns in order (order matters): "Enabled", "POSId", "ButtonText", "Price", "ItemId", "Identifier", "MultiPriced", "ButtonTextPOSID", "KitchenText", "POSText", "ReceiptText", "MenuBoardText", "Description", "MenuBoardDescription", "Prices", "ItemClassId", "ParentItemClassId", "Category", "SubCategory", "IsLookupOnly", "ItemOrModifier"
                                                dt.Rows.Add(enabled, posId, buttonText, price, itemId, identifier, multiprices, buttonText + " - " + posId, kitchenText, posText, receiptText, menuBoardText, description, menuBoardDescription, prices.ToString(), itemClassId, parentItemClassId, Category, SubCategory, IsLookupOnly, itemOrModifier, OverrideState, searchText);
												added = true;
											}
										}
                                        //handles pipe split UPCS
                                        if (attributeName.ToLower() == "upc" && !added)
                                        {
                                            string[] splitAttributeValues = attr.Value.Value.Split('|');
                                            foreach (string splitAttributeValue in splitAttributeValues )
                                            {
                                                if(attributeValue.ToLower() == splitAttributeValue.ToLower() && !added)
                                                {
                                                    //columns in order (order matters): "Enabled", "POSId", "ButtonText", "Price", "ItemId", "Identifier", "MultiPriced", "ButtonTextPOSID", "KitchenText", "POSText", "ReceiptText", "MenuBoardText", "Description", "MenuBoardDescription", "Prices", "ItemClassId", "ParentItemClassId", "Category", "SubCategory", "IsLookupOnly", "ItemOrModifier"
                                                    dt.Rows.Add(enabled, posId, buttonText, price, itemId, identifier, multiprices, buttonText + " - " + posId, kitchenText, posText, receiptText, menuBoardText, description, menuBoardDescription, prices.ToString(), itemClassId, parentItemClassId, Category, SubCategory, IsLookupOnly, itemOrModifier, OverrideState, searchText);
                                                    added = true;
                                                }
                                            }
                                        }
									}
								}
							}
							else
							{
                                //columns in order (order matters): "Enabled", "POSId", "ButtonText", "Price", "ItemId", "Identifier", "MultiPriced", "ButtonTextPOSID", "KitchenText", "POSText", "ReceiptText", "MenuBoardText", "Description", "MenuBoardDescription", "Prices", "ItemClassId", "ParentItemClassId", "Category", "SubCategory", "IsLookupOnly", "ItemOrModifier"
                                dt.Rows.Add(enabled, posId, buttonText, price, itemId, identifier, multiprices, buttonText + " - " + posId, kitchenText, posText, receiptText, menuBoardText, description, menuBoardDescription, prices.ToString(), itemClassId, parentItemClassId, Category, SubCategory, IsLookupOnly, itemOrModifier, OverrideState, searchText);
							}
						}
					}
					catch (Exception ex)
					{
                        Common.API.Logger.Publish(Log.LogLevel.Informational, "Error adding item to row. Item: " + item.ToString());
                        Common.API.Logger.Publish(ex);
					}
				}
			}

            //if this is a saved copy then grab all the items from the non saved copy version
            if (this.IsSavedCopy && NonSavedCopyOrderProcess != null)
            {
                NonSavedCopyOrderProcess.AppendItemsDataTable(dt, false, getExtendedColumns, attributeName, attributeValue);
            }

            //traverse to the top the hierarchy and start loading items from the top down.
            if (ParentOrderProcess != null && loadParents)
            {
                ParentOrderProcess.AppendItemsDataTable(dt, true, getExtendedColumns, attributeName, attributeValue);
            }
        }

        private bool IsValidCombosXML(string combosXML)
        {
            if (!IsNew)
            {
                if (string.IsNullOrWhiteSpace(combosXML))
                {
                    return false;
                }
                else if (combosXML.Trim().ToUpper() == "<COMBOS />")
                {
                    return false;
                }
            }

            return true;
        }

		/// <summary>
		/// Saves the order process object settings to the database. Return the order process id
		/// </summary>
		private Guid SaveInternal(bool fromComboUI = false)
		{
			SqlCommand cmd = null;
			SqlParameter param = null;
			bool updateCalled = false;
            bool updateCombosXML = true;


            if (!fromComboUI)
            {
                if (!IsAbstract 
                    && NonSavedCopyOrderProcess != null 
                    && !IsValidCombosXML(_combosXml)
                    && NonSavedCopyOrderProcess.IsValidCombosXML(NonSavedCopyOrderProcess.CombosXml))
                {
                    //sanity to prevent saved copies from being created without a combos xml when the save is not trigged from the combo UI
                    Common.API.Logger.Publish(Log.LogLevel.Informational, $"OrderProcess.SaveInternal - the combos xml are empty and not from a combo UI save. the parent has valid combos xml so pulling those instead for this save. opid: {_orderProcessId}, locationmenuid: {_locationMenuId}");
                    _combosXml = NonSavedCopyOrderProcess.CombosXml;
                }
            }

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                con.Open();
                if (_orderProcessId == Guid.Empty || IsNew)
                {
                    cmd = new SqlCommand("OrderProcess_CreateOrderProcess", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    param = cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier);
                    param.Direction = ParameterDirection.InputOutput;
                    param.Value = GetTransLock();
                }
                else
                {
                    //this is an update
                    cmd = new SqlCommand("OrderProcess_UpdateOrderProcess", con);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = _orderProcessId;
                    updateCalled = true;
                    updateCombosXML = fromComboUI || IsValidCombosXML(_combosXml);
                    cmd.Parameters.Add("@TrustCombosXML", SqlDbType.Bit).Value = updateCombosXML;
                }

                param = cmd.Parameters.Add("@LocationMenuId", SqlDbType.VarChar, 10);
                param.Value = _locationMenuId;

                param = cmd.Parameters.Add("@CombosXml", SqlDbType.Xml);
                param.Value = _combosXml;
                if (updateCombosXML && _combosXml != _priorCombosXml)
                {
                    NEXTEP.Gateway.Common.API.Logger.Publish(Log.LogLevel.Informational, $"OrderProcess.Save combos xml has been updated {this.CurrentCompany.CompanyIdentifier}, location: {this.LocationIdentifier}, opid: {this.OrderProcessId}, locationmenuid: {_locationMenuId}, is saved copy: {_isSavedCopy.ToString()}, new combo xml: {(this._combosXml ?? string.Empty)}");
                }

                param = cmd.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier);
                if (_locationId != Guid.Empty)
                {
                    param.Value = _locationId;
                }

                param = cmd.Parameters.Add("@ParentOrderProcessId", SqlDbType.UniqueIdentifier);
                if (_parentOrderProcessId != Guid.Empty)
                {
                    param.Value = _parentOrderProcessId;
                }
                else if (_isSavedCopy && NonSavedCopyOrderProcess != null && NonSavedCopyOrderProcess.ParentOrderProcessId != Guid.Empty)
                {
                    //double check to ensure that hte non saved copy doesn't get disconnected from the corporate items on save
                    Common.API.Logger.Publish(Log.LogLevel.Informational, $"OrderProcess.SaveInternal() - the saved copy has no parent but the live copy does! pull from non saved since they should match. saved copy id: {this.OrderProcessId.ToString()}, non saved id: {this.NonSavedCopyOrderProcess.OrderProcessId.ToString()}");
                    param.Value = NonSavedCopyOrderProcess.ParentOrderProcessId;
                }

                cmd.Parameters.Add("@IsAbstract", SqlDbType.Bit).Value = _isAbstract;
                cmd.Parameters.Add("@IsSavedCopy", SqlDbType.Bit).Value = _isSavedCopy;

                param = cmd.Parameters.Add("@CompanyId", SqlDbType.UniqueIdentifier);
                if (_isAbstract)
                {
                    param.Value = new Guid(CurrentCompany.CompanyId);
                }

                cmd.Parameters.Add("@Name", SqlDbType.VarChar, 64).Value = _name;

                param = cmd.Parameters.Add("@ThemeId", SqlDbType.UniqueIdentifier);
                if (_themeId != Guid.Empty)
                {
                    param.Value = _themeId;
                }

                int ret = SQLUtility.ExecuteNonQuery(cmd);

                //get id if this was an add
                if (_orderProcessId == Guid.Empty)
                {
                    _orderProcessId = (Guid)cmd.Parameters["@OrderProcessId"].Value;
                }

                if (ret <= 0 && updateCalled)
                {
                    //there is an issue. The update sp was called but nothing was updated because this record must no longer exist.
                }
            }

            IsNew = false;

            return _orderProcessId;
        }

		/// <summary>
		/// Loads the location level order process into memory from the database.
		/// </summary>
		/// <returns></returns>
		public void LoadLocationOrderProcess( bool loadCollections, bool loadParents)
		{
			
		   
			try
			{
				//first pull the OP data from the database
				
				SqlCommand cmd = new SqlCommand("OrderProcess_GetOrderProcess", _connection);
				cmd.Parameters.Add("@LocationMenuId", SqlDbType.VarChar).Value = _locationMenuId;
				cmd.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value = _locationId;
				cmd.Parameters.Add("@IsSavedCopy", SqlDbType.Bit).Value = _isSavedCopy;
				DataTable dt = SQLUtility.ExecuteDataTable(_connection, cmd);

				if (dt.Rows.Count == 0)
				{
					//an order process does not exist yet for this location. create one.
					SaveOrderProcessRecord();
					//return; //nothing else to do
				}
				else
				{
					//go through the data in the first row to popuplate this object
					_isAbstract = bool.Parse(dt.Rows[0]["IsAbstract"].ToString());
					_orderProcessId = new Guid(dt.Rows[0]["OrderProcessId"].ToString());
				   _locationMenuId = (dt.Rows[0]["LocationMenuId"].ToString());
                    if (dt.Rows[0]["CombosXml"] != DBNull.Value && string.IsNullOrEmpty(dt.Rows[0]["CombosXml"].ToString()) == false)
                    {
						string xml = dt.Rows[0]["CombosXml"].ToString();
						if (string.IsNullOrWhiteSpace(CombosXml))
						{
							_combosXml = (xml);
						}
						_priorCombosXml = xml;
					}
                    else
                    {
                        _combosXml = "<COMBOS />";
                        _priorCombosXml = "<COMBOS />";

                        if (!IsAbstract && IsSavedCopy && !string.IsNullOrEmpty(LocationMenuId))
                        {
                            if (NonSavedCopyOrderProcess != null && IsValidCombosXML(NonSavedCopyOrderProcess.CombosXml))
                            {
                                //no combos xml loaded, use parent ones if then exist
                                Common.API.Logger.Publish(Log.LogLevel.Informational, $"OrderProcess.LoadLocaitonOrderProcess - the saved copy loaded with empty combos xml, but live version has combos. Loading up the combos xml from live version. opid: {_orderProcessId}, locationmenuid: {_locationMenuId}");
                                _combosXml = NonSavedCopyOrderProcess.CombosXml;
                            }
                        }

                    }
                    if (dt.Rows[0]["ParentOrderProcessId"] != DBNull.Value)
                    {
                        _parentOrderProcessId = new Guid(dt.Rows[0]["ParentOrderProcessId"].ToString());

                        if (loadParents)
                        {
                            //create the parent process
                            ParentOrderProcess = new OrderProcess(CurrentCompany, _parentOrderProcessId, loadCollections, _locationId, _locationIdentifier);
                        }
                    }
				}

                if (loadCollections)
                {
                    _items.Load(loadParents);
                }
            }
            //TODO: BFM do we even need this?
            catch
            {
                //rethrow for now
                throw;
            }
            finally
            {
                if (_connection != null)
                {
                    _connection.Close();
                }
            }
        }


        /// <summary>
        /// This method will:
        /// 1. remove all items at the corporate level
        /// 2. copy all location items to the corporate level
        /// 3. Create a new saved copy for the location and remove all items from that saved copy
        /// 4. set the parent process for the location's saved copy to the OrderProcessId of the corporate Order Process
        /// </summary>
        private bool AddLocation_MoveAllLocationItemsToCorporateLevel(OrderProcess opSaved)
        {
            try
            {
                ReportLocationPublishStatus("Begin moving location items to corporate level", opSaved.LocationId, false);

                //remove all exsiting items from this corporate parent
                Items.DeleteAllItems();
                ReportLocationPublishStatus("Items deleted from corporate level", opSaved.LocationId, false);

                //copy all items from the child to the parent...
                opSaved.NonSavedCopyOrderProcess.Items.MoveItemsToOrderProcess(_orderProcessId);
                ReportLocationPublishStatus("Items moved from location level to corporate level", opSaved.LocationId, false);

                //remove ALL items from save and live
                opSaved.NonSavedCopyOrderProcess.Items.DeleteAllItems();
                opSaved.Items.DeleteAllItems();

                ReportLocationPublishStatus("Items deleted from location level", opSaved.LocationId, false);


                ReportLocationPublishStatus("Fin ished moving location items to corporate level", opSaved.LocationId, false);

				return true;
			}
			catch (Exception ex)
			{
				ReportLocationPublishStatus(ex.Message, opSaved.LocationId, true);
                Common.API.Logger.Publish(ex);
				return false;
			}
		}

        /// <summary>
        /// Create a new saved copy for the location and remove all items from that saved copy
        /// </summary>
        /// <param name="connectionString"></param>
        /// <param name="parentOrderProcessId"></param>
        /// <param name="locationId"></param>
        /// <returns></returns>
        private bool AddLocation_RemoveAllExistingItems(OrderProcess opSaved)
        {
            try
            {
                ReportLocationPublishStatus("Begin removing all location items", opSaved.LocationId, false);

                opSaved.NonSavedCopyOrderProcess.Items.DeleteAllItems();
                opSaved.Items.DeleteAllItems();

                ReportLocationPublishStatus("Finished removing all location items", opSaved.LocationId, false);

				return true;
			}
			catch (Exception ex)
			{
				ReportLocationPublishStatus(ex.Message, opSaved.LocationId, true);
                Common.API.Logger.Publish(ex);
				return false;
			}
		}

        private bool AddLocation_RemoveAllItemsWherePOSIDExists(OrderProcess opSaved)
        {
            try
            {
                ReportLocationPublishStatus("Begin removing all location items where POSID exists at the corporate level", opSaved.LocationId, false);

                opSaved.Items.DeleteAllItems();
                opSaved.NonSavedCopyOrderProcess.Items.DeleteAllItemsWherePOSIDExistInParent();

                ReportLocationPublishStatus("Finished removing all location items where POSID exists at the corporate level", opSaved.LocationId, false);

				return true;
			}
			catch (Exception ex)
			{
				ReportLocationPublishStatus(ex.Message, opSaved.LocationId, true);
                Common.API.Logger.Publish(ex);
				return false;
			}
		}

        private bool RemoveLocation_CopyAllCorporateItemsToLocationLevel(OrderProcess opSaved)
        {
            try
            {
                ReportLocationPublishStatus("Begin copying all corporate items to location level", opSaved.LocationId, false);

                opSaved.Items.DeleteAllItems();
                opSaved.NonSavedCopyOrderProcess.Items.DeleteAllItems();

                //copy all items from the parent to the child
                Items.CopyItemsToOrderProcess(opSaved.NonSavedCopyOrderProcess.OrderProcessId);

                ReportLocationPublishStatus("Finished copying all corporate items to location level", opSaved.LocationId, false);

				return true;
			}
			catch (Exception ex)
			{
				ReportLocationPublishStatus(ex.Message, opSaved.LocationId, true);
                Common.API.Logger.Publish(ex);
				return false;
			}
		}


        private bool RemoveLocation_DisconnectAndRemoveCorporateItems(OrderProcess opSaved)
        {
            try
            {
                ReportLocationPublishStatus("Begin disconnecting all corporate items from location", opSaved.LocationId, false);

                opSaved.Items.DeleteAllItems();
                opSaved.NonSavedCopyOrderProcess.Items.DeleteAllItemsThatHaveAParent();

                ReportLocationPublishStatus("Finished disconnecting all corporate items from location", opSaved.LocationId, false);

				return true;
			}
			catch (Exception ex)
			{
				ReportLocationPublishStatus(ex.Message, opSaved.LocationId, true);
                Common.API.Logger.Publish(ex);
				return false;
			}
		}


        private void ReportLocationPublishStatus(string message, Guid locationId, bool error)
        {
            LocationPublishStatusEventArgs args = new LocationPublishStatusEventArgs();
            args.Error = error;
            args.StatusMessage = message;
            args.LocationId = locationId;

            //raise event is there is a listener
            if (LocationPublishStatus != null)
            {
                LocationPublishStatus(args);
            }
        }

        #endregion

        #region IDisposable Members

        public void Dispose()
        {
            _connection.Dispose();
            _connection = null;
            _items.Clear();
            _items = null;
            _priceLevels = null;
            _combos = null;
        }

        #endregion

        #region Static Methods

        /// <summary>
        /// returns true if a saved copy order process exists
        /// </summary>
        public static bool DoesSavedCopyExistsForLocation(Common.API.Company company, Guid locationId, string locationMenuId)
        {
            string connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                //first pull the OP data from the database
                SqlCommand cmd = new SqlCommand("OrderProcess_GetOrderProcess", con);
                cmd.Parameters.Add("@LocationMenuId", SqlDbType.VarChar, 10).Value = locationMenuId;
                cmd.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value = locationId;
                cmd.Parameters.Add("@IsSavedCopy", SqlDbType.Bit).Value = 1;

                DataTable dt = SQLUtility.ExecuteDataTable(con, cmd);

                if (dt.Rows.Count == 0)
                {
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }


        /// <summary>
        /// copies the saved items to the live side. Only call this if you are sure that the saved copy items are good.
        /// This call will also delete the saved copy (if it exists)
        /// </summary>
        public static void CopySavedToLive(Common.API.Company company, string locationMenuId, Guid locationId, bool deleteSaved)
        {
            string connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);

            //do in a transaction...
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                //first pull the OP data from the database
                SqlCommand cmd = new SqlCommand("OrderProcess_CopySavedToLiveForLocation", con);
                cmd.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value = locationId;
                cmd.Parameters.Add("@LocationMenuId", SqlDbType.VarChar).Value = locationMenuId;
                cmd.Parameters.Add("@DeleteSave", SqlDbType.Bit).Value = deleteSaved;
                cmd.CommandType = CommandType.StoredProcedure;
                int count = SQLUtility.ExecuteNonQuery(cmd);
            }
        }


        /// <summary>
        /// copies the saved items to the live side. Only call this if you are sure that the saved copy items are good.
        /// This call will also delete the saved copy (if it exists)
        /// </summary>
        public static void CopySavedToLiveForCorporate(Common.API.Company company, Guid orderProcessId)
        {
            string connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();
                //first pull the OP data from the database
                SqlCommand cmd = new SqlCommand("OrderProcess_CopySavedToLiveForCorporate", con);
                cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = orderProcessId;
                cmd.CommandType = CommandType.StoredProcedure;
                int count = SQLUtility.ExecuteNonQuery(cmd);
            }
        }


        /// <summary>
        /// Retuns dataset with order processes that are children of the passed in order process
        /// </summary>
        public static System.Data.DataTable GetChildOrderProcesses(Common.API.Company company, Guid orderProcessId, bool isAbstract)
        {
            string connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("OrderProcess_GetAllChildORderProcesses");
                cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = orderProcessId;
                cmd.Parameters.Add("@IsAbstract", SqlDbType.Bit).Value = isAbstract;
                cmd.CommandType = CommandType.StoredProcedure;
                return SQLUtility.ExecuteDataTable(conn, cmd);
            }
        }


        /// <summary>
        /// Retuns true if at least one corporate order process exists for this company
        /// </summary>
        public static bool DoesCorporateOrderProcessExistForCompany(Common.API.Company company, Guid companyId)
        {
            string connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {

                SqlCommand cmd = new SqlCommand("OrderProcess_DoesCorporateOrderProcessExist");
                cmd.Parameters.Add("@CompanyId", SqlDbType.UniqueIdentifier).Value = companyId;
                cmd.CommandType = CommandType.StoredProcedure;
                DataTable dt = SQLUtility.ExecuteDataTable(conn, cmd);
                if (dt.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }



        /// <summary>
        /// Retuns dataset with location menu xml files
        /// </summary>
        internal static System.Data.DataTable LoadLocationMenus(Common.API.Company company, Guid locationId, bool saveCopy, string locationMenuId)
        {
            string connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);

            string sql;


            if (saveCopy)
            {
                sql = "LocationMenuSaves_GetLocationMenus";
            }
            else
            {
                sql = "LocationMenus_GetLocationMenus";
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(sql);
                cmd.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value = locationId;
                cmd.Parameters.Add("@LocationMenuId", SqlDbType.VarChar).Value = locationMenuId;
                cmd.CommandType = CommandType.StoredProcedure;

                return SQLUtility.ExecuteDataTable(conn, cmd);

            }
        }



        /// <summary>
        /// Retuns dataset with location's tied to the given order process
        /// </summary>
        public static System.Data.DataTable GetOrderProcessLocations(Common.API.Company company, Guid orderProcessId)
        {
            string connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("OrderProcess_GetOrderProcessLocationsByOrderProcessId");
                cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = orderProcessId;
                cmd.CommandType = CommandType.StoredProcedure;
                return SQLUtility.ExecuteDataTable(conn, cmd);
            }
        }

        public static DataTable GetOrderProcessByCompany(Company selectedCompany, Guid? themeId, Users currentUser = null)
        {
            Guid companyId = new Guid(selectedCompany.CompanyId);
            string connectionString = Database.GetConnectionStringForMyMenus(companyId.ToString());
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string command = currentUser == null 
                    ? "OrderProcess_GetAllOrderProcessByCompanyId" 
                    : "OrderProcess_GetAllOrderProcessByCompanyIdAndLocationIds";
                SqlCommand cmd = new SqlCommand(command);
                cmd.Parameters.Add("@CompanyId", SqlDbType.UniqueIdentifier).Value = companyId;
                SqlParameter param = cmd.Parameters.Add("@ThemeId", SqlDbType.UniqueIdentifier);
                if (themeId != null)
                {
                    param.Value = themeId.Value;
                }

                if (currentUser != null)
                {
                    SqlParameter paramLocationIds = cmd.Parameters.Add("@LocationIds", SqlDbType.Structured);
                    DataSet locations = UserLocations.GetLocationsForUserAndCompany(currentUser, selectedCompany, true);
                    if (locations.Tables[0].Rows.Count > 0)
                    {
                        DataTable paramDt = new DataTable();
                        paramDt.Columns.Add("ID", typeof(Guid));

                        foreach (DataRow locationDr in locations.Tables[0].Rows)
                        {
                            DataRow paramDr = paramDt.NewRow();
                            paramDr["ID"] = locationDr["LocationId"].ToString();
                            paramDt.Rows.InsertAt(paramDr, 0);
                        }

                        if (paramDt.Rows.Count > 0)
                        {
                            paramLocationIds.Value = paramDt;
                        }
                    }
                }

                cmd.CommandType = CommandType.StoredProcedure;
                return SQLUtility.ExecuteDataTable(conn, cmd);
            }
        }

        /// <summary>
        /// Returns true if there is at least one item in the this location item hierarchy where IsAlcohol = true
        /// </summary>
        /// <param name="locationId"></param>
        /// <returns></returns>
        public static bool DoesAlcoholExist(Common.API.Company company, string locationId, string locationMenuId)
        {
            OrderProcess op = new OrderProcess(company, new Guid(locationId), locationMenuId, false, false);
            return (DoesAlcoholExistInternal(company, op));
        }


        private static bool DoesAlcoholExistInternal(Common.API.Company company, OrderProcess op)
        {
            string connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand("OrderProcess_DoesAlcoholExist");
                cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = op.OrderProcessId;
                cmd.CommandType = CommandType.StoredProcedure;
                DataTable dtResult = SQLUtility.ExecuteDataTable(conn, cmd);
                if (dtResult.Rows.Count > 0)
                {
                    return true;
                }
                else if (op.ParentOrderProcess != null)
                {
                    return DoesAlcoholExistInternal(company, op.ParentOrderProcess);
                }
                else
                {
                    return false;
                }


            }
        }

        /// <summary>
        /// returns the abstract order process for the passed in location id. will return null if the location
        /// </summary>
        /// <param name="locationId"></param>
        /// <param name="connectionString"></param>
        /// <returns></returns>
        public static OrderProcess GetAbstractOrderProcessForLocation(Common.API.Company company, Guid locationId)
        {

            //OrderProcess_GetAbstractOrderProcessByLocationId
            string connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);
            SqlConnection con = new SqlConnection(connectionString);

            SqlCommand cmd = new SqlCommand("OrderProcess_GetAbstractOrderProcessByLocationId", con);
            cmd.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value = locationId;
            DataTable dt = SQLUtility.ExecuteDataTable(con, cmd);

            if (dt.Rows.Count == 0)
            {
                return null;
            }
            else
            {
                Guid orderProcessId = new Guid(dt.Rows[0]["OrderProcessId"].ToString());
                OrderProcess op = new OrderProcess(company, orderProcessId, true);
                return op;
            }
        }
        /// <summary>
        /// Gets all the orderProcess rows for the current location and returns the list of orderprocessId where ISSavedCopy = 1
        /// </summary>
        /// <param name="locationId"></param>
        /// <param name="connectionString"></param>
        /// <returns></returns>
        public static DataTable GetOrderProcessForLocation(Common.API.Company company, string locationId)
        {
            string connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("OrderProcess_GetOrderProcessByLocation", con);
            cmd.Parameters.Add("@LocationId", SqlDbType.VarChar).Value = locationId;
            DataTable dt = SQLUtility.ExecuteDataTable(con, cmd);
            return dt;
        }
        /// <summary>
        /// Returns orderprocesId for passed locationMenuId
        /// </summary>
        /// <param name="connectionString"></param>
        /// <param name="locationMenuId"></param>
        /// <returns></returns>
        public static DataTable GetOrderProcessByLocationMenuId(Common.API.Company company, string locationMenuId, string locationId)
        {
            string connectionString = Database.GetConnectionStringForMyMenus(company.CompanyId);
            SqlConnection con = new SqlConnection(connectionString);
            SqlCommand cmd = new SqlCommand("OrderProcess_GetOrderProcessByLocationMenuId", con);
            cmd.Parameters.Add("@LocationMenuId", SqlDbType.VarChar).Value = locationMenuId;
            cmd.Parameters.Add("@LocationId", SqlDbType.VarChar).Value = locationId;
            DataTable dt = SQLUtility.ExecuteDataTable(con, cmd);
            return dt;
        }


        /// <summary>
        /// Merges the opFromXml order process into this order process
        /// </summary>
        public void MergeOrderProcess(OrderProcess opFromXml)
        {
            Item.Item tempItem = null;
            Item.Item newItem = null;

            //check for added or updated items by looping through the objects from the xml file and searching for the objects in the actual object
            foreach (Item.Item xmlItem in opFromXml.Items.Values)
            {
                //item has identifier, look it up
                tempItem = this.Items.FindItemRecursive(xmlItem.Identifier);
                if (tempItem == null)
                {
                    //item not found. Add it
                    tempItem = xmlItem.Clone(this);
                    this.TrackChangedItem(tempItem);
                }
                else
                {
                    //item found. check for changes.
                    if (!tempItem.Equals(xmlItem))
                    {
                        //item was found and they don't match.
                        if (tempItem.ContainingOrderProcess.OrderProcessId == this.OrderProcessId)
                        {
                            //item is already overridden at the location level. update local item with new changes
                            tempItem.SyncWithItem(xmlItem);
                            this.TrackChangedItem(tempItem);
                        }
                        else
                        {
                            if (this.IsSavedCopy)
                            {
                                newItem = xmlItem.Clone(this);
                                newItem.Save_OriginalItem = tempItem;
                                tempItem.IsOverridden = true;
                                this.TrackChangedItem(newItem);
                            }
                            else
                            {
                                //item exists at the corporate level. create new local version of the item
                                tempItem = xmlItem.Clone(this);
                                this.TrackChangedItem(tempItem);
                            }


                        }
                    }
                }

            }

            if (_changedItems != null)
            {
                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Deserialize complete for added and changed items. Added/Changed items: " + _changedItems.Count);
            }

            //check for deleted items by looping through live items and looking for items that are missing.
            //this loop will only go through local items

            foreach (Item.Item liveItem in this.Items.Values)
            {
                if (!opFromXml.Items.ContainsKey(liveItem.Identifier))
                {
                    this.TrackDeletedItem(liveItem);
                }
            }

            if (NonSavedCopyOrderProcess != null)
            {
                foreach (Item.Item nsliveItem in NonSavedCopyOrderProcess.Items.Values)
                {
                    if (!opFromXml.Items.ContainsKey(nsliveItem.Identifier))
                    {
                        newItem = nsliveItem.Clone(this);
                        this.TrackDeletedItem(newItem);
                    }
                }
            }


            //look for corporate items that have been removed.
            if (this.ParentOrderProcess != null)
            {
                CheckIfParentItemsHaveBeenDeleted(this, this.ParentOrderProcess, opFromXml);
            }
        }

        /// <summary>
        /// deserializes from an xml file and return the order process merged with the passed in xml file.
        /// Save the order process after this call to deserialize to commit the changes found in the xml file to the database.
        /// </summary>

        public static OrderProcess DeserializeAndMerge(Common.API.Company company, Guid locationId, string itemsXml, string locationMenuId)
        {
            try
            {
                //create two order process objects. one direct from xml and one from the object in the database
                OrderProcess opFromXml = new OrderProcess(company, locationId, locationMenuId, false, false);
                opFromXml.Items.Deserialize(itemsXml);

                Common.API.Logger.Publish(NEXTEP.Log.LogLevel.Informational, "Xml deserialized into temporary objects. Item Count: " + opFromXml.Items.Count);

                //create the order process from the database objects and load the entire structure into memory
                OrderProcess opLive = new OrderProcess(company, locationId, locationMenuId, false, true);
                opLive.MergeOrderProcess(opFromXml);
                return opLive;
            }
            catch (Exception ex)
            {
                throw new Exception("Error on Deserialize", ex);
            }
        }

        private static void CheckIfParentItemsHaveBeenDeleted(OrderProcess opLive, OrderProcess opLiveParent, OrderProcess opFromXml)
        {

            Item.Item newItem;

            //check for deleted items by looping through live items and looking for items that are missing.
            //this loop will only go through local items
            foreach (Item.Item liveItem in opLiveParent.Items.Values)
            {
                if (!liveItem.IsOverridden)
                {
                    if (!opFromXml.Items.ContainsKey(liveItem.Identifier))
                    {
                        newItem = liveItem.Clone(opLive);
                        opLive.TrackDeletedItem(newItem);
                    }
                }
            }

            if (opLiveParent.ParentOrderProcess != null)
            {
                CheckIfParentItemsHaveBeenDeleted(opLive, opLiveParent.ParentOrderProcess, opFromXml);
            }
        }

		public void OverrideChildItemPrices(OrderProcess childProcess, bool isCorpLevel)
		{
			childProcess.ChangedItems = new List<Item.Item>();
			if (Items != null && childProcess.Items != null)
			{
				foreach (KeyValuePair<string, Item.Item> item in Items)
				{
					if (childProcess.Items.ContainsKey(item.Key))
					{
						Item.Item childItem = childProcess.Items[item.Key];
						foreach (KeyValuePair<string, Price> price in item.Value.Prices)
						{
							if (childItem.Prices.ContainsKey(price.Key))
							{
								childItem.Prices[price.Key].ItemPrice = price.Value.ItemPrice;
								childProcess.ChangedItems.Add(childItem);
							}
						}
					}
				}
				if (isCorpLevel)
					childProcess.Items = Items;
			}			
		}

		public void DeleteOrderProcessItemPrice(int? itemIntId)
		{
			try
			{
				using (SqlConnection conn = new SqlConnection(_connectionString))
				using (SqlCommand comm = new SqlCommand("OrderProcess_DeleteItemPriceByItemIntId", conn))
				{
					SqlParameter[] prm = new SqlParameter[1];
					prm[0] = new SqlParameter("@ItemIntId", SqlDbType.Int);
					prm[0].Value = itemIntId;

					SqlHelper.ExecuteNonQuery(conn, CommandType.StoredProcedure, "OrderProcess_DeleteItemPriceByItemIntId", prm);
				}
			}
			catch (Exception ex)
			{
				Log.Logger.Publish(Log.LogLevel.Informational, $"Failed to delete item's price with ItemIntId: {itemIntId.ToString()}; OrderProcessId: {_orderProcessId.ToString()}. Message: {ex.Message}");
			}
		}

		#endregion


        /// <summary>
        /// Returns a table of all location that override this item
        /// </summary>
        /// <param name="identifier"></param>
        /// <returns></returns>
        public DataTable GetLocalOverridesForItem(string identifier)
        {
            //start with the top parent and loop through all items, building the datatable along the way
            DataTable dt = new DataTable("Locations");
            dt.Columns.Add("Name", Type.GetType("System.String"));
            dt.Columns.Add("LocationIdentifier", Type.GetType("System.String"));

            List<string> locations = new List<string>();

            AppendLocalOverrides(dt, locations, this, identifier);

            return dt;
        }

        public DataTable GetItemByIdentifier(string identifier)
        {
            var orderProcessId = NonSavedCopyOrderProcess?.OrderProcessId ?? _orderProcessId;

            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                using (SqlCommand command = new SqlCommand("OrderProcess_GetItemByIdentifier"))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = orderProcessId;

                    command.Parameters.Add("@Identifier", SqlDbType.VarChar, 32).Value = identifier;

                    return SQLUtility.ExecuteDataTable(connection, command);
                }
            }
        }

        private void AppendLocalOverrides(DataTable dt, List<string> locations, OrderProcess op, string identifier)
        {
            Guid opid;
            if (NonSavedCopyOrderProcess != null)
            {
                opid = NonSavedCopyOrderProcess.OrderProcessId;
            }
            else
            {
                opid = _orderProcessId;
            }

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("OrderProcess_GetAllLocationItemOverides");
                cmd.Parameters.Add("@OrderProcessId", SqlDbType.UniqueIdentifier).Value = opid;
                cmd.Parameters.Add("@Identifier", SqlDbType.VarChar, 32).Value = identifier;
                cmd.CommandType = CommandType.StoredProcedure;
                DataTable dtResult = SQLUtility.ExecuteDataTable(conn, cmd);

				foreach (DataRow dr in dtResult.Rows)
				{
					if (!locations.Contains(Convert.ToString(dr["Name"])))
					{
						locations.Add(Convert.ToString(dr["Name"]));
						dt.Rows.Add(Convert.ToString(dr["Name"]), Convert.ToString(dr["LocationIdentifier"]));
					}
				}
			}
		}
	}
}
