using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Data.SqlClient;
using System.Xml;


namespace NEXTEP.Gateway.OrderProcess.PriceLevels
{
    public class PriceLevelCollection : System.Collections.Generic.List<string>, IDisposable
    {

        public PriceLevelCollection()
        {
            _isLoaded = false;
        }


        private bool _isLoaded;

        public bool IsLoaded
        {
            get { return _isLoaded; }
            set { _isLoaded = value; }
        }

        private void SetParentPriceLevel(OrderProcess op)
        {
            op.PriceLevels = this;
            if (op.ParentOrderProcess != null)
            {
                SetParentPriceLevel(op.ParentOrderProcess);
            }
        }

        /// <summary>
        /// loads prices levels up from an xml f
        /// </summary>
        /// <param name="xml"></param>
        public void LoadPriceLevels(string xml, OrderProcess op)
        {

            if (_isLoaded)
                return;

            this.Clear();

            if (xml == null || xml.Length == 0)
            {
                return;
            }


            System.IO.StringReader sr = new System.IO.StringReader(xml);
            XmlReaderSettings settings = new XmlReaderSettings();
            settings.IgnoreComments = true;
            settings.IgnoreWhitespace = true;
            
            XmlReader reader= XmlReader.Create(sr, settings);

            while(reader.Read())
            {
                if (reader.Name.ToLower() == "pricelevel")
                {
                    this.Add(reader.GetAttribute("name"));
                }
            }

            _isLoaded = true;

            if (op.NonSavedCopyOrderProcess != null)
            {
                op.NonSavedCopyOrderProcess.PriceLevels = this;
            }
            if (op.ParentOrderProcess != null)
            {
                SetParentPriceLevel(op.ParentOrderProcess);
            }
        }


        //public void LoadPriceLevels(string connectionString, Guid locationId, bool savedCopy, OrderProcess op)
        //{
        //    if (_isLoaded)
        //        return;

        //    this.Clear();

        //    using (SqlConnection conn = new SqlConnection(connectionString))
        //    {
        //        SqlCommand cmd = new SqlCommand("LocationMenus_GetPriceLevels");
        //        cmd.Parameters.Add("@LocationId", SqlDbType.UniqueIdentifier).Value = locationId;
        //        cmd.Parameters.Add("@@SavedCopy", SqlDbType.Bit).Value = savedCopy;
        //        cmd.CommandType = CommandType.StoredProcedure;

        //        DataTable dt = SQLUtility.ExecuteDataTable(conn, cmd);

        //        if (dt.Rows.Count > 0)
        //        {
        //            LoadPriceLevels(dt.Rows[0]["pricelevelsXml"].ToString(), op);
        //        }
        //    }
        //}

        public void Dispose()
        {
            
        }
    }
}
