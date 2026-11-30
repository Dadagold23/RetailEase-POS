using System;
using System.Configuration;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Web.UI.WebControls.WebParts;
using System.Web.UI.HtmlControls;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Common.API
{
    public class PreviewSettings
    {
        public enum SettingTypes
        {
            Background = 0,
            MenuBoardBackground = 1,
            OfflineBackground = 2,
            MenuBoardOfflineBackground = 3

        }


        private Guid _companyId;

        public Guid CompanyId
        {
            get { return _companyId; }
            set { _companyId = value; }
        }

        private Guid _locationId;

        public Guid LocationId
        {
            get { return _locationId; }
            set { _locationId = value; }
        }

        private Guid  _themeId;

        public Guid  ThemeId
        {
            get { return _themeId; }
            set { _themeId = value; }
        }

        private SettingTypes _settingType;

        public SettingTypes SettingType
        {
            get { return _settingType; }
            set { _settingType = value; }
        }


        private string _settingValue;

        public string SettingValue
        {
            get { return _settingValue; }
            set { _settingValue  = value; }
        }

        public PreviewSettings(DataRow row)
        {

            _companyId = (Guid)row["CompanyId"];

            if (row["ThemeId"] != DBNull.Value)
            {
                _themeId = (Guid)row["ThemeId"];
            }

            if (row["LocationId"] != DBNull.Value)
            {
                _locationId = (Guid)row["LocationId"];
            }

            _settingType = (SettingTypes)row["Setting"];
            _settingValue = (string)row["Value"];

        }

        public static Dictionary<string, PreviewSettings> GetPreviewSettings(Guid companyId, Guid themeId, Guid locationId)
        {
            SqlConnection con = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds;

            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@CompanyId", SqlDbType.UniqueIdentifier);
                prm[0].Value = companyId;
                prm[1] = new SqlParameter("@ThemeId", SqlDbType.UniqueIdentifier);
                prm[1].Value = themeId;
                prm[2] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                prm[2].Value = locationId;

                ds = SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "PreviewSettings_GetAll", prm);
                if (ds.Tables.Count > 0)
                {
                    Dictionary<string, PreviewSettings> results = new Dictionary<string, PreviewSettings>();

                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        PreviewSettings setting = new PreviewSettings(row);
                        if (!results.ContainsKey(setting.SettingType.ToString()))
                        {
                            results.Add(setting.SettingType.ToString(), setting);
                        }
                    }

                    return results;
                } 
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                con.Close();
            }

           
            return null;
        }

    }
}
