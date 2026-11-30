using NEXTEP.Gateway.API.Models.Token;
using NEXTEP.Gateway.Common.Utilities;
using NEXTEP.Log;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace NEXTEP.Gateway.API.Business
{
    /// <summary>
    /// Helper class to save user refresh token and get user refresh token from database.
    /// </summary>
    public class RefreshToken
    {
        /// <summary>
        /// Generate refresh token.
        /// </summary>
        /// <returns>refresh token</returns>
        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[64];
            var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomNumber);
            return Convert.ToBase64String(randomNumber);
        }
        /// <summary>
        /// Retrieve user's refresh token from database.
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>UserRefreshToken</returns>
        public UserRefreshToken GetUserRefreshToken(string userId)
        {
            UserRefreshToken token = new UserRefreshToken
            {
                UserId = userId
            };
            DataSet refreshToken = GetUserRefreshTokenValue(userId);

            if (refreshToken != null && refreshToken.Tables.Count > 0 && refreshToken.Tables[0].Rows.Count > 0)
            {
                token.RefreshToken = refreshToken.Tables[0].Rows[0]["RefreshToken"].ToString();
                string refreshTokenExpirationValue = refreshToken.Tables[0].Rows[0]["RefreshTokenExpirationTime"].ToString();
                if (DateTime.TryParse(refreshTokenExpirationValue, out DateTime refreshTokenExpirationTime))
                {
                    token.RefreshTokenExpiration = refreshTokenExpirationTime;
                }
            }
            return token;
        }

        /// <summary>
        /// Save refresh token values to database
        /// </summary>
        /// <param name="userRefreshToken"></param>
        public void SaveUserRefreshToken(UserRefreshToken userRefreshToken)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            try
            {
                SqlParameter[] prm = new SqlParameter[3];
                prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier)
                {
                    Value = new Guid(userRefreshToken.UserId)
                };
                prm[1] = new SqlParameter("@RefreshToken", SqlDbType.NVarChar, 128)
                {
                    Value = userRefreshToken.RefreshToken                
                };
                prm[2] = new SqlParameter("@RefreshTokenExpirationTime", SqlDbType.DateTime)
                {
                    Value = userRefreshToken.RefreshTokenExpiration
                };
                SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "UserRefreshToken_Save", prm);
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

        private DataSet GetUserRefreshTokenValue(string userId)
        {
            SqlConnection sqlConn = new SqlConnection(Database.GetMyNextepConnectionSring());
            DataSet ds;
            
            try
            {
                SqlParameter[] prm = new SqlParameter[1];
                prm[0] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier)
                {
                    Value = new Guid(userId)
                };

                ds = SqlHelper.ExecuteDataset(sqlConn, CommandType.StoredProcedure, "UserRefreshToken_Get", prm);

                return ds;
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
        }
    }
}