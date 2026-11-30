using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Data;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.OrderProcess
{
	public abstract class BaseObject : IDisposable
	{
		private bool _isSuppressed;
		protected BaseObject _parent = null;

		OrderProcess _op;

		public BaseObject(OrderProcess op)
		{
			_op = op;
		}
        public BaseObject() { }

		#region Properties

		public OrderProcess ContainingOrderProcess => _op;

		/// <summary>
		/// Is true then this record is suppressing the value of the parent record. No parent record values will be flow down.
		/// </summary>
		public bool IsSuppressed
		{
			get
			{
				return _isSuppressed;
			}
			set
			{
				_isSuppressed = value;
			}
		}

		public int? IntId { get; set; }

		private DateTime _timeStamp = DateTime.Now;

		public DateTime TimeStamp
		{
			get { return _timeStamp; }
			set { _timeStamp = value; }
		}
	

		protected bool _newRecord = false;

		/// <summary>
		/// By default IsNewRecord is true if there is no ID assigned to this object. 
		/// Override in child class if there is unique logic for specifying if the object is a new record (one to be inserted)
		/// </summary>
		public virtual bool IsNewRecord
		{
			get
			{
				//new default this is a new record if the guid is empty
				return (_newRecord || IntId == null);
			}
			set
			{
				_newRecord = value;
			}
		}

		Item.Item _parentItem;
		public Item.Item ParentItem
		{
			get
			{
				return _parentItem;
			}
			set
			{
				_parentItem = value;
			}
		}

		
		#endregion


		#region Abstract Methods

		/// <summary>
		/// Overridden by child object. Use to fill in the properties of child object
		/// </summary>
		/// <param name="deserializeIds"></param>
		/// <param name="elementName">The name of the element that contains the attribute</param>
		/// <param name="attributeName">The name of the attribute</param>
		/// <param name="attributeValue">The value of the attribute</param>
		public abstract void PopulateFromXmlAttribute(bool deserializeIds, string elementName, string attributeName, string attributeValue);

		internal abstract string UpdateProcedure { get;}
		internal abstract string InsertProcedure { get;}
		internal abstract string DeleteProcedure { get;}
		internal abstract string IdColumnName { get;}

		internal virtual bool AppendInsertAndUpdateParameters(SqlCommand cmd, int? primaryTableId)
		{
			return false;
		}

		internal virtual bool AppendInsertAndUpdateParameters(SqlCommand cmd, Guid primaryTableId)
		{
			return false;
		}

		//internal abstract bool AppendInsertAndUpdateParameters(SqlCommand cmd, Guid primaryTableId);

		internal virtual bool MatchesParent()
		{
			return false;

		}

		#endregion

		/// <summary>
		/// override in a child class if code needs to be executed after the object is saved to the DB
		/// </summary>
		protected virtual void AfterSave()
		{
			IsNewRecord = false;
	   }

		/// <summary>
		/// override in child class to do any needed clean up
		/// </summary>
		public virtual void Dispose()
		{
			_op = null;
			_parentItem = null;
			_parent = null;
		}


		/// <summary>
		/// every object should be able to load from a datarow.
		/// </summary>
		/// <param name="dr"></param>
		public virtual void Load(DataRow dr)
		{
			IntId = (int)dr[IdColumnName];
			
			IsSuppressed = dr["IsSuppressed"] != DBNull.Value && bool.Parse(dr["IsSuppressed"].ToString());

			if (dr["TimeStamp"] != DBNull.Value)
			{
				TimeStamp = DateTime.Parse(dr["TimeStamp"].ToString());
			}

			IsNewRecord = false;
		}


		/// <summary>
		/// Will call PopulateFromXmlAttribute for each attribute found in this reader
		/// </summary>
		/// <param name="reader"></param>
		/// <param name="deserializeIds"></param>
		public void Deserialize(XmlReader reader, bool deserializeIds)
		{
			string elementName = reader.Name;

			//loop through all attribute and allow the child to populate based on the value of the attribute
			while (reader.MoveToNextAttribute())
			{
				//set the ID field if it there for this object
				if (deserializeIds && reader.Name.ToLower() == "id")
				{
					int id;

					bool success = int.TryParse(reader.Value, out id);

					if(success)
					{
						IntId = id;
						IsNewRecord = false;
					}
				}
				else
				{
					PopulateFromXmlAttribute(deserializeIds, elementName, reader.Name.ToLower(), reader.Value);
				}
			}
		}

		/// <summary>
		/// Saves the object to the database. Uses the passed in connection
		/// </summary>
		/// <returns></returns>
		public bool Save(string connectionString, object primaryTableId, Type primaryTableIdType, DateTime timeStamp)
		{
			try
			{
				//if this an add or update? use this to figure out the sp to call
				string sp = IsNewRecord ? InsertProcedure : UpdateProcedure;
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(sp, con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    //have the child object set the actual parameters for the sql call
                    SqlParameter param = cmd.Parameters.Add("@" + IdColumnName, SqlDbType.Int);

                    if (IsNewRecord)
                    {
                        param.Direction = ParameterDirection.Output;
                    }
                    else
                    {
                        param.Value = IntId;
                    }

                    //second param is always the @SaveId. The @SaveId is used to determine what records have been dropped in the xml
                    cmd.Parameters.Add("@TimeStamp", SqlDbType.DateTime).Value = timeStamp;

                    if (primaryTableIdType == typeof(int?))
                    {
                        if (!AppendInsertAndUpdateParameters(cmd, (int?)primaryTableId))
                        {
                            //bail out of save since child record is reporting an issue.
                            return false;
                        }
                    }
                    else if (!AppendInsertAndUpdateParameters(cmd, (Guid)primaryTableId))
                    {
                        //bail out of save since child record is reporting an issue.
                        return false;
                    }

                    cmd.Parameters.Add("@ReturnValue", SqlDbType.Int).Direction = ParameterDirection.ReturnValue;

                    //execute the insert/update
                    int count = cmd.ExecuteNonQuery();

                    if (IsNewRecord && param.Value != null)
                    {
                        IntId = (int)param.Value;
                    }

                    if (!IsNewRecord && count <= 0)
                    {
                        Common.API.Logger.Publish(Log.LogLevel.Informational, string.Format("Update call did not update the record (affected row count was 0). Object: {0}", this.ToString()));
                    }
                }

				AfterSave();

				//not sure if this is an add or update... need to figure that out.
				return true;
			}
			catch (Exception ex)
			{
                Common.API.Logger.Publish(ex);
			}

			return false;
		}


		/// <summary>
		/// Deletes this object from the database
		/// </summary>
		public void Delete(string connectionString)
		{
			try
			{
				//nothing to delete if this is a new record
				if (IsNewRecord)
					return;

                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand(DeleteProcedure, con);
                    cmd.CommandType = CommandType.StoredProcedure;

                    //have the child object set the actual parameters for the sql call
                    SqlParameter param = cmd.Parameters.Add("@" + IdColumnName, SqlDbType.Int);
                    param.Value = IntId;

                    cmd.ExecuteNonQuery();
                }
			}
			catch (Exception ex)
			{
                Common.API.Logger.Publish(ex);
			}
		}

		public override string ToString()
		{
			return string.Format("Type: {0}, OP: {1}, ID: {2}", this.GetType(), _op.OrderProcessId, IntId);
		}
	}
}
