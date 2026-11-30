using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;
using System.IO;

namespace NEXTEP.Gateway.Common.API
{
    public class ItemClass
    {

        public enum SaveResults
        {
            Success = 0,
            DuplicateName = 1,
            Fail_Other = -1
        }

        private Guid _itemClassId = Guid.Empty;
        private ItemClass _parentItemClass;
        private Guid _parentItemClassId = Guid.Empty;
        private string _companyId;
        private string _locationIdentifier;
        private string _name;

	    public Guid ItemClassId
	    {
		    get { return _itemClassId;}
		    set { _itemClassId = value;}
	    }
	
	    public Guid ParentItemClassId
	    {
		    get { return _parentItemClassId;}
		    set { _parentItemClassId = value;}
	    }

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

         public ItemClass ParentItemClass
	    {
		    get {
                if (_parentItemClassId == null || _parentItemClassId == Guid.Empty)
                {
                    return null;
                }

                if (_parentItemClass == null)
                {
                    _parentItemClass = new ItemClass(_parentItemClassId, _companyId, _locationIdentifier);
                }

                return _parentItemClass;
            }
	    }

         public string LocationIdentifier
         {
             get { return _locationIdentifier; }
         }


        /// <summary>
        /// create a new item class for saving
        /// </summary>
         public ItemClass(string companyId, string locationIdentifier)
         {
             _locationIdentifier = locationIdentifier;
             _companyId = companyId;
         }

        /// <summary>
        /// Retrieves the record with the given  class id and initialize this instance with.
        /// </summary>
        public ItemClass(Guid itemClassId, string companyId, string locationIdentifier)
        {
            _locationIdentifier = locationIdentifier;
            _companyId = companyId;
            _itemClassId = itemClassId;

            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = null;

            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@ItemClassId", SqlDbType.UniqueIdentifier);
                prm[0].Value = itemClassId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "ItemClass_Get", prm);
                DataRow dr = ds.Tables[0].Rows[0];
                
                Name = dr["Name"].ToString();
                if (dr["ParentItemClassId"] != DBNull.Value)
                {
                    ParentItemClassId = new Guid(dr["ParentItemClassId"].ToString());
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public SaveResults Save()
        {
            if (_itemClassId == Guid.Empty)
            {
                return Insert();
            }
            else
            {
                return Update();
            }
        }

        private SaveResults Insert()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);

            try
            {
                ItemClassId = Guid.NewGuid();
                SqlParameter[] prm = new SqlParameter[5];
                prm[0] = new SqlParameter("@ItemClassId", SqlDbType.UniqueIdentifier);
                prm[0].Value = ItemClassId;
                
                prm[1] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[1].Value = _locationIdentifier;
                prm[2] = new SqlParameter("@ParentItemClassId", SqlDbType.UniqueIdentifier);
                if (_parentItemClassId != Guid.Empty)
                {
                    prm[2].Value = _parentItemClassId;
                }
                prm[3] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[3].Value = _name;
                prm[4] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[4].Direction = ParameterDirection.ReturnValue;

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "ItemClass_Insert", prm);
                int ret = Convert.ToInt32(prm[4].Value);

                if (ret == 0)
                {
                    return SaveResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SaveResults.DuplicateName;
                    }
                    return SaveResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        private SaveResults Update()
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(_companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[4];
                prm[0] = new SqlParameter("@ItemClassId", SqlDbType.UniqueIdentifier);
                prm[0].Value = _itemClassId;
                prm[1] = new SqlParameter("@ParentItemClassId", SqlDbType.UniqueIdentifier);
                if (_parentItemClassId != Guid.Empty)
                {
                    prm[1].Value = _parentItemClassId;
                }
                prm[2] = new SqlParameter("@Name", SqlDbType.VarChar, 50);
                prm[2].Value = _name;
                prm[3] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[3].Direction = ParameterDirection.ReturnValue;

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "ItemClass_Update", prm);
                int ret = Convert.ToInt32(prm[3].Value);

                if (ret == 0)
                {
                    return SaveResults.Success;
                }
                else
                {
                    if (ret == -100)
                    {
                        return SaveResults.DuplicateName;
                    }
                    return SaveResults.Fail_Other;
                }
            }
            finally
            {
                sqlConn.Close();
            }
        }

        /// <summary>
        /// returns the item class as a visual string showing the entire hierarchy (e.g., "Food|Soup")
        /// </summary>
        /// <returns></returns>
        public string ToDisplayString()
        {
            string displayString = string.Empty;
            ItemClass parent = this.ParentItemClass;

            while(parent != null)
            {
                displayString = displayString + parent.Name + "|";
                parent = parent.ParentItemClass;
            }

            displayString = displayString + this.Name;

            return displayString;
        }


        public static SaveResults DeleteItemClass(Guid itemClassId, string companyId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);

            try
            {
                SqlParameter[] prm = new SqlParameter[2];
                prm[0] = new SqlParameter("@ItemClassId", SqlDbType.UniqueIdentifier);
                prm[0].Value = itemClassId;
                prm[1] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
                prm[1].Direction = ParameterDirection.ReturnValue;

                // Commit changes to the db.
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "ItemClass_Delete", prm);
                int ret = Convert.ToInt32(prm[1].Value);

                if (ret == 0)
                {
                    return SaveResults.Success;
                }
                else
                {
                    return SaveResults.Fail_Other;
                }
            }
                catch(Exception ex)
            {
                   Logger.Publish(ex);
                    return SaveResults.Fail_Other;
                }
            finally
            {
                sqlConn.Close();
            }
        }

        public static DataTable GetAllItemClasses(string companyId, string locationIdentifier, Guid? parentId, string searchString, bool includeAllChildClasses = false)
        {
            Logger.Publish(Log.LogLevel.Debug, "ItemClass.GetAllItemClasses: companyId='" + companyId + "'; locationIdentifier='" + locationIdentifier + "'; parentId='" + ((parentId == null) ? "NULL" : parentId.ToString()) + "'; searchString='" + searchString + "'");

            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            if (sqlConn == null)
            {
                Logger.Publish(Log.LogLevel.Informational, "Error: ItemClass.GetAllItemClasses: SqlConnection object for transaction database is null. CompanyId='" + companyId + "'");
                return null;
            }
            else
            {
                if (sqlConn.State != ConnectionState.Open)
                {
                    if (sqlConn.ConnectionString.Length > 0)
                    {
                        sqlConn.Open();
                    }
                    else
                    {
                        Logger.Publish(Log.LogLevel.Informational, "Error: ItemClass.GetAllItemClasses: SqlConnection object for transaction database has no ConnectionString; CompanyId='" + companyId + "'");
                    }
                }
                if (sqlConn.State != ConnectionState.Open)
                {
                    Logger.Publish(Log.LogLevel.Informational, "Error: ItemClass.GetAllItemClasses: SqlConnection object for transaction database is not connected. ConnectionString='" + sqlConn.ConnectionString + "'; CompanyId='" + companyId + "'");
                    return null;
                }
                else
                {
                    DataSet ds = new DataSet();
                    try
                    {
                        byte parameterCount = 2;
                        if (parentId != null)
                        {
                            if (parentId != Guid.Empty)
                            {
                                parameterCount ++;
                            }
                        }
                        if (! String.IsNullOrEmpty(searchString))
                        {
                            parameterCount ++;
                        }

                        SqlParameter[] prm = new SqlParameter[parameterCount];
                        prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                        prm[0].Value = locationIdentifier;

                        parameterCount = 0;  // Now reusing this to track the current parameter

                        // parentId GUID is an optional parameter best left null if not needed
                        if (parentId != null)
                        {
                            if (parentId != Guid.Empty)
                            {
                                Logger.Publish(Log.LogLevel.Debug, "ItemClass.GetAllItemClasses: Calling ItemClass_Search with ParentItemClassId='" + parentId.ToString() + "'");
                                parameterCount ++;
                                prm[parameterCount] = new SqlParameter("@ParentItemClassId", SqlDbType.UniqueIdentifier);
                                prm[parameterCount].Value = parentId;
                            }
                        }

                        // Search string is an optional parameter in the proc best left null if not needed
                        if (! String.IsNullOrEmpty(searchString))
                        {
                            Logger.Publish(Log.LogLevel.Debug, "ItemClass.GetAllItemClasses: Calling ItemClass_Search with searchString='" + searchString + "'");
                            parameterCount ++;
                            prm[parameterCount] = new SqlParameter("@SearchString", SqlDbType.VarChar, 50);
                            prm[parameterCount].Value = searchString;
                        }

                        // IncludeAllChildClasses gets all classes for the location including all subcategories
                        parameterCount ++;
                        prm[parameterCount] = new SqlParameter("@IncludeAllChildClasses", SqlDbType.Bit);
                        prm[parameterCount].Value = includeAllChildClasses;

                        ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "ItemClass_Search", prm);
                        return ds.Tables[0];
                    }
                    finally
                    {
                        sqlConn.Close();
                    }
                }  // check for db connection
            }  // check for null connection object
        }




        /// <summary>
        /// Returns the list of categories that are being offered on menu for the passed in location
        /// </summary>
        /// <param name="companyId"></param>
        /// <param name="locationIdentifier"></param>
        /// <returns></returns>
        public static DataTable GetAllItemsOffered(string companyId, string locationIdentifier)
        {

            DataSet ds = new DataSet();
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            try
            {

                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[0].Value = locationIdentifier;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "ItemsOfferedForLocation", prm);

            }

            catch (Exception ex)
            {
                Logger.Publish(ex);
                return null;
                
            }
            finally
            {
                sqlConn.Close();
            }

             return ds.Tables[0]; 
        }
            
        /// <summary>
        /// will return an ItemClass based on the passed in string array where the first element of the array
        /// is the top level item class and the second element is the child, and so on.
        /// returns NULL if no ItemClass is found that matches the hierarchy
        /// </summary>
        public static ItemClass GetItemClassFromStrings(string companyId, string locationIdentifier, string[] itemClassString)
        {
            try
            {
                ItemClass ic = null;
                Guid parentItemClassId = Guid.Empty;

                foreach (string itemClassName in itemClassString)
                {
                    ic = GetItemClassFromName(companyId, locationIdentifier, itemClassName, parentItemClassId);
                    if (ic == null)
                    {
                        break;
                    }
                    else
                    {
                        parentItemClassId = ic.ParentItemClassId;
                    }
                }

                return ic;
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }

            return null;
        }

        public static ItemClass GetItemClassFromName(string companyId, string locationIdentifier, string name, Guid parentItemClassId)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[0].Value = locationIdentifier;
                prm[1] = new SqlParameter("@Name", SqlDbType.VarChar, 64);
                prm[1].Value = name;
                prm[2] = new SqlParameter("@ParentItemClassId", SqlDbType.UniqueIdentifier);
                if (parentItemClassId != Guid.Empty)
                {
                    prm[2].Value = parentItemClassId;
                }
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "ItemClass_GetFromName", prm);


                if (ds.Tables.Count > 0 && ds.Tables[0].Rows.Count > 0)
                {
                    DataRow dr = ds.Tables[0].Rows[0];
                    ItemClass ic = new ItemClass(companyId, locationIdentifier);
                    ic.Name = dr["Name"].ToString();
                    ic.ItemClassId = (Guid)dr["ItemClassId"];
                    if (dr["ParentItemClassId"] != DBNull.Value)
                    {
                        ic.ParentItemClassId = new Guid(dr["ParentItemClassId"].ToString());
                    }

                    return ic;
                }
            }
            finally
            {
                sqlConn.Close();
            }

            return null;
        }


        public static string GetItemClassesXml(string companyId, string locationIdentifier)
        {
            SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(companyId);
            DataSet ds = new DataSet();
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationNumber", SqlDbType.VarChar, 8);
                prm[0].Value = locationIdentifier;
                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "ItemClass_GetAll", prm);
                DataTable dt = ds.Tables[0];
                sqlConn.Close();
                sqlConn = null;

                StringBuilder sb = new StringBuilder();
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                XmlWriter writer = XmlTextWriter.Create(sb, settings);
                writer.WriteStartElement("ITEMCLASSES");

                foreach (DataRow dr in dt.Rows)
                {
                    writer.WriteStartElement("ITEMCLASS");
                    writer.WriteAttributeString("id", dr["ItemClassId"].ToString());
                    writer.WriteAttributeString("name", dr["Name"].ToString());
                    if (dr["ParentItemClassId"] != DBNull.Value)
                    {
                        writer.WriteAttributeString("parent-id", dr["ParentItemClassId"].ToString());
                    }
                    else
                    {
                        writer.WriteAttributeString("parent-id", string.Empty);
                    }

                    writer.WriteEndElement();
                }

                writer.WriteEndElement();
                writer.Close();

                return sb.ToString();

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
                return string.Empty;
            }
            finally
            {
                if (sqlConn != null)
                {
                    sqlConn.Close();
                }
            }
        }
    }
}
