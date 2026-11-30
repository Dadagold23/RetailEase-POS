using System;
using System.Data;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.API
{
    public class NutritionalInfo
    {

        public NutritionalInfo(DataRow dr)
        {
            _nutritionalInfoType = (NutritionalInfoType)Enum.Parse(typeof(NutritionalInfoType), dr["NutritionalInfoId"].ToString());
            _attribute = dr["Attribute"].ToString();
            _title = dr["Title"].ToString();
        }


        private NutritionalInfoType _nutritionalInfoType;

        public NutritionalInfoType NutritionalInfoType
        {
            get { return _nutritionalInfoType; }
            set { _nutritionalInfoType = value; }
        }

        private string _attribute;

        public string Attribute
        {
            get { return _attribute; }
            set { _attribute = value; }
        }

        private string _title;

        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }
	

        /// <summary>
        /// returns all NutritionInfo records for the passed in locationid
        /// </summary>
        public static DataSet GetAllNutritionalInfos(Guid locationId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds;
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@LocationId",   SqlDbType.UniqueIdentifier);
                prm[0].Value = locationId;

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "GetAllNutritionalInfo", prm);
                return ds;
            }
            finally
            {
                sqlConn.Close();
            }
        }

        public static System.Collections.Generic.Dictionary<int, NutritionalInfo> GetAllNutritionalInfoDictionary(Guid locationId)
        {
            DataSet ds = NutritionalInfo.GetAllNutritionalInfos(locationId);
            System.Collections.Generic.Dictionary<int, NutritionalInfo>  nutritionInfos = new System.Collections.Generic.Dictionary<int, NutritionalInfo>(ds.Tables[0].Rows.Count);

            foreach (DataRow dr in ds.Tables[0].Rows)
            {
                NutritionalInfo ni = new NutritionalInfo(dr);
                nutritionInfos.Add((int)ni.NutritionalInfoType, ni);
            }

            return nutritionInfos;
        }
    }
}
