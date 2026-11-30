using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Xml;

namespace NEXTEP.Gateway.Common.Commands
{
    class MigrateDeliUsers : BaseCommand
    {
        public override void Parse()
        {
			/*
				example xml from the command
				<MIGRATEDELIUSERS>
					<EMPLOYEE guid="" number="" pin="" firstname="" />
				</MIGRATEDELIUSERS>
			 */

			// we want to get the migrateadmin role guid from the first employee and add it to the system 
			try
			{
				XmlNodeList employees = CommandXml.SelectNodes("//EMPLOYEE");

				if (employees.Count > 0)
				{
					string rolestring = employees.Item(0).Attributes["role"].Value;
					Guid roleid = Guid.Parse(rolestring);

					API.EmployeeRole role = new API.EmployeeRole(Company.CompanyId, LocationIdentifier);
					role.Name = "MIGRATEADMIN";
					role.Insert(roleid);

					API.EmployeeRoleCapability.UpdateCapabilityToRoleAssignment(Company.CompanyId, 20, roleid, true);
				}
			}
			catch (Exception ex)
			{
				Log.Logger.Publish(ex);
			}



			foreach (XmlElement employeexml in CommandXml.SelectNodes("//EMPLOYEE"))
			{
				SqlConnection sqlConn = Utilities.Database.GetTransDBSqlConnection(Company.CompanyId);
			
				try
				{
					SqlParameter[] prm = new SqlParameter[29];
					prm[0] = new SqlParameter("@EmployeeId", SqlDbType.UniqueIdentifier);
					prm[0].Value = new Guid(employeexml.GetAttribute("guid"));

					prm[1] = new SqlParameter("@LocationIdentifier", SqlDbType.VarChar, 10);
					prm[1].Value = Location.LocationIdentifier;

					prm[2] = new SqlParameter("@FirstName", SqlDbType.VarChar, 50);
					prm[2].Value = employeexml.GetAttribute("firstname");

					prm[3] = new SqlParameter("@LastName", SqlDbType.VarChar, 50);
					prm[3].Value = "";

					prm[4] = new SqlParameter("@SSN", SqlDbType.VarChar, 10);
					prm[4].Value = null;

					prm[5] = new SqlParameter("@Gender", SqlDbType.Int);
					prm[5].Value = 0;

					prm[6] = new SqlParameter("@DOB", SqlDbType.DateTime);
					prm[6].Value = null;

					prm[7] = new SqlParameter("@Address1", SqlDbType.VarChar, 128);
					prm[7].Value = null;

					prm[8] = new SqlParameter("@Address2", SqlDbType.VarChar, 128);
					prm[8].Value =  null;

					prm[9] = new SqlParameter("@City", SqlDbType.VarChar, 50);
					prm[9].Value = null;

					prm[10] = new SqlParameter("@State", SqlDbType.VarChar, 2);
					prm[10].Value = null;

					prm[11] = new SqlParameter("@Zip", SqlDbType.VarChar, 10);
					prm[11].Value = null;

					prm[12] = new SqlParameter("@Phone", SqlDbType.VarChar, 20);
					prm[12].Value = null;

					prm[13] = new SqlParameter("@MobilePhone", SqlDbType.VarChar, 20);
					prm[13].Value = null;

					prm[14] = new SqlParameter("@Email", SqlDbType.VarChar, 128);
					prm[14].Value = null;

					prm[15] = new SqlParameter("@EmployeeNumber", SqlDbType.VarChar, 50);
					prm[15].Value = employeexml.GetAttribute("number");

					prm[16] = new SqlParameter("@EmployeePIN", SqlDbType.VarChar, 50);
					prm[16].Value = employeexml.GetAttribute("pin");

					prm[17] = new SqlParameter("@HireDate", SqlDbType.DateTime);
					prm[17].Value = null;

					prm[18] = new SqlParameter("@ReleaseDate", SqlDbType.DateTime);
					prm[18].Value = null;

					prm[19] = new SqlParameter("@Active", SqlDbType.Bit);
					prm[19].Value = true;

					prm[20] = new SqlParameter("@Salutation", SqlDbType.Int);
					prm[20].Value = 0;

					prm[21] = new SqlParameter("@RoleId", SqlDbType.UniqueIdentifier);
					prm[21].Value = new Guid(employeexml.GetAttribute("role"));


					DataTable positionsDataTable = new DataTable();
					positionsDataTable.Columns.Add("ID", typeof(Guid));
					prm[22] = new SqlParameter("@PositionIds", SqlDbType.Structured);
					prm[22].Value = positionsDataTable;
					prm[22].TypeName = "IDListType";

					prm[23] = new SqlParameter("@HourlyRate", SqlDbType.Money);
					prm[23].Value = null;


					prm[24] = new SqlParameter("@UserId", SqlDbType.UniqueIdentifier);
					prm[24].Value = Guid.Empty;


					prm[25] = new SqlParameter("@RETURN_VALUE", SqlDbType.Int);
					prm[25].Direction = ParameterDirection.ReturnValue;

					prm[26] = new SqlParameter("@Biometrics", SqlDbType.Int);
					prm[26].Value = 0;

					prm[27] = new SqlParameter("@Card", SqlDbType.Int);
					prm[27].Value = 1;

                    prm[28] = new SqlParameter("@LastChangedUserId", SqlDbType.UniqueIdentifier);
                    prm[28].Value = NEXTEP.Gateway.Common.API.Users.GetCurrentLoggedInUserId();

                    // Commit changes to the db.
                    SqlHelper.ExecuteNonQuery(sqlConn, CommandType.StoredProcedure, "Employee_CreateEmployee", prm);
					int ret = Convert.ToInt32(prm[25].Value);

					if (ret == 0)
					{
						Log.Logger.Publish(Log.LogLevel.Informational, "Deli User Migrated: {0}", employeexml.OuterXml);
					}
					else
					{
						if (ret == -100)
						{
							Log.Logger.Publish(Log.LogLevel.Informational, "Deli User Migration Duplicate Employee Number: {0}", employeexml.OuterXml);
						}
						else if (ret == -102)
						{
							// we shouldn't get this message. 
							Log.Logger.Publish(Log.LogLevel.Informational, "Deli User Migration Positions Problem: {0}", employeexml.OuterXml);
						}
						else if (ret == -103)
						{
							Log.Logger.Publish(Log.LogLevel.Informational, "Deli User Migration Duplicate PIN: {0}", employeexml.OuterXml);
						}
						else
						{
							Log.Logger.Publish(Log.LogLevel.Informational, "Deli User Migration Error: {0}", employeexml.OuterXml);
						}
					}
				}
				catch (Exception ex)
				{
					Log.Logger.Publish(ex);
				}
				finally
				{
					sqlConn.Close();
				}

			}


			
        }
    }
}
