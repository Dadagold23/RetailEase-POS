using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.Utilities;
using System.Xml;

namespace NEXTEP.Gateway.Common.API.GuestAccounts
{
    public class GuestAccountAddress
    {
        public int GuestAccountAddressId { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }

        public GuestAccountAddress(DataRow dr)
        {
            GuestAccountAddressId = Convert.ToInt32(dr["AddressId"]);

            if (dr["Address"] != DBNull.Value)
            {
                Address1 = dr["Address"].ToString();
            }
            if (dr["Address2"] != DBNull.Value)
            {
                Address2 = dr["Address2"].ToString();
            }
            if (dr["City"] != DBNull.Value)
            {
                City = dr["City"].ToString();
            }
            if (dr["State"] != DBNull.Value)
            {
                State = dr["State"].ToString();
            }
            if (dr["PostalCode"] != DBNull.Value)
            {
                PostalCode = dr["PostalCode"].ToString();
            }
        }

        public GuestAccountAddress()
        {
            GuestAccountAddressId = 0;
        }

        public void Save(int guestAccountId, string companyCode)
        {
            //add the guest account to the db and store this previous order with it

            SqlConnection sqlConn = GuestAccount.GuestAccountController.GetDBConnection(companyCode);

            try
            {
                SqlParameter[] prm = new SqlParameter[7];

                prm[0] = new SqlParameter("@GuestAccountId", SqlDbType.Int);
                prm[0].Value = guestAccountId;

                prm[1] = new SqlParameter("@AddressId", SqlDbType.Int);
                if (GuestAccountAddressId > 0)
                {
                    prm[1].Value = GuestAccountAddressId;
                }

                prm[2] = new SqlParameter("@Address", SqlDbType.VarChar, 128);
                prm[3] = new SqlParameter("@Address2", SqlDbType.VarChar, 128);
                prm[4] = new SqlParameter("@City", SqlDbType.VarChar, 50);
                prm[5] = new SqlParameter("@State", SqlDbType.VarChar, 2);
                prm[6] = new SqlParameter("@PostalCode", SqlDbType.VarChar, 10);

                if (!string.IsNullOrWhiteSpace(Address1))
                {
                    prm[2].Value = Address1;
                }
                else
                {
                    prm[2].Value = string.Empty;
                }

                if (!string.IsNullOrWhiteSpace(Address2))
                {
                    prm[3].Value = Address2;
                }
                if (!string.IsNullOrWhiteSpace(City))
                {
                    prm[4].Value = City;
                }
                if (!string.IsNullOrWhiteSpace(State))
                {
                    if (State.Length > 2)
                    {
                        State = State.Substring(0, 2);
                    }
                    prm[5].Value = State;
                }
                if (!string.IsNullOrWhiteSpace(PostalCode))
                {
                    if (PostalCode.Length > 10)
                    {
                        PostalCode = PostalCode.Substring(0, 10);
                    }
                    prm[6].Value = PostalCode;
                }


                int result = SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "GuestAccountAddress_Save", prm);

            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
            finally
            {
                sqlConn.Close();
            }
        }
    }
}
