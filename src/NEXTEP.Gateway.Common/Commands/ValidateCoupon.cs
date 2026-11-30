using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Log;

using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Common.Enumerations;

namespace NEXTEP.Gateway.Common.Commands
{
    public class ValidateCoupon : BaseCommand
    {
        public override void Parse()
        {
            bool isValid = false;
            string result = string.Empty;

            SqlConnection con = Utilities.Database.GetTransDBSqlConnection(Company.CompanyId);
            try
            {
                SqlParameter[] prm;

                // if the coupon has a set type, create the response with the appropriate return data. 
                if ((CouponType)Enum.Parse(typeof(CouponType), CommandXml.DocumentElement.GetAttribute("coupontype")) == CouponType.Standard)
                {
                    prm = new SqlParameter[2];
                    prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                    prm[0].Value = new Guid(Location.LocationId);
                    prm[1] = new SqlParameter("@CouponNumber", SqlDbType.VarChar, 64);
                    prm[1].Value = CommandXml.DocumentElement.GetAttribute("couponnumber").ToString();

                    DataSet ds = SqlHelper.ExecuteDataset(con, CommandType.StoredProcedure, "Coupons_ValidateCoupon", prm);
                    if (ds.Tables[0].Rows.Count != 0)
                    {
                        DataRow dr = ds.Tables[0].Rows[0];
                        result = "<VALIDATECOUPONRESPONSE isvalid='true' number='" + dr["CouponNumber"] + "' couponvalue='" + dr["Amount"] + "' deductiontype='" + dr["Type"] + "' />";
                    }
                    else
                    {
                        result = "<VALIDATECOUPONRESPONSE isvalid='false' />";
                    }
                }
                else
                {
                    // keep the response format used by the older coupons
                    prm = new SqlParameter[3];
                    prm[0] = new SqlParameter("@LocationId", SqlDbType.UniqueIdentifier);
                    prm[0].Value = new Guid(Location.LocationId);
                    prm[1] = new SqlParameter("@CouponNumber", SqlDbType.VarChar, 64);
                    prm[1].Value = CommandXml.DocumentElement.GetAttribute("couponnumber").ToString();
                    prm[2] = new SqlParameter("@IsValid", SqlDbType.Bit);
                    prm[2].Direction = ParameterDirection.Output;

                    int ret = SqlHelper.ExecuteNonQuery(con, CommandType.StoredProcedure, "ValidateCoupon", prm);
                    isValid = Convert.ToBoolean(prm[2].Value);
                    result = "<VALIDATECOUPONRESPONSE isvalid='" + isValid.ToString() + "' />";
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

            //return result in VALIDATECOUPONRESPONSE xml
            ResultString = result;
        }
    }
}
