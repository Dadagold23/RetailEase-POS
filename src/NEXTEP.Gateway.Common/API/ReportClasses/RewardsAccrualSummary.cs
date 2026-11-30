using NEXTEP.Gateway.Common.Utilities;
using System;
using System.Data;
using System.Data.SqlClient;
using NEXTEP.Gateway.Common.API.Collections;

namespace NEXTEP.Gateway.Common.API.ReportClasses
{
    class RewardsAccrualSummary : ReportClass
    {

        public override ReportResults Init(System.Data.SqlClient.SqlConnection sqlConnection, string[] parameters)
        {
            int j = 0;
            foreach (string val in parameters)
            {
                Log.Logger.Publish(Log.LogLevel.Debug, $"Array Index [{j}] = {parameters[j]}");
                j++;
            }

            SqlParameter[] sqlparams = new SqlParameter[4];
            sqlparams[0] = new SqlParameter("@Locations", SqlDbType.Xml);
            sqlparams[0].Value = parameters[1];
            sqlparams[1] = new SqlParameter("@FromDateTime", SqlDbType.DateTime);
            sqlparams[1].Value = DBNull.Value;
            sqlparams[2] = new SqlParameter("@ToDateTime", SqlDbType.DateTime);
            sqlparams[2].Value = parameters[0];
            sqlparams[3] = new SqlParameter("@UsageType", SqlDbType.Int);
            sqlparams[3].Value = DBNull.Value;

            //make empty parameters dbnull
            SqlHelper.NullifyEmptyParameters(sqlparams);

            ReportResults rr = new ReportResults();


            rr.DataSetName = "RewardsAccrualSummaryReport";
            rr.DataResults = SqlHelper.ExecuteDataset(sqlConnection, CommandType.StoredProcedure, "Reporting_RewardsAccrualSummaryReport", sqlparams);

            foreach (DataRow dataRow in rr.DataResults.Tables[0].AsEnumerable().OrderBy(x=>x.Field<string>("RevenueCenterNumber")))
            {
                string locationId = dataRow["LocationId"].ToString();
                int rewardsProgramId = int.Parse(dataRow["RewardsProgramId"].ToString());
                decimal pointsAccrued = decimal.Parse(dataRow["PointsAccrued"].ToString());
                decimal pointsRedeemed = decimal.Parse(dataRow["PointsRedeemed"].ToString());
                decimal netPoints = decimal.Parse(dataRow["NetPoints"].ToString());
                decimal rewardsValueMin = decimal.Parse(dataRow["RewardsValueMin"].ToString());
                decimal rewardsValueMax = decimal.Parse(dataRow["RewardsValueMax"].ToString());
                decimal netRewardsValueMin = decimal.Parse(dataRow["NetRewardsValueMin"].ToString());
                decimal netRewardsValueMax = decimal.Parse(dataRow["NetRewardsValueMax"].ToString());
                string rewardsProgramSettings = dataRow["RewardsProgramSettings"].ToString();


                System.Xml.Linq.XElement rewardsProgramSettingsElement = null;
                if (rewardsProgramSettings !=null)
                {
                    rewardsProgramSettingsElement = System.Xml.Linq.XElement.Parse(rewardsProgramSettings);
                }

                Locations location = Locations.GetLocation(locationId);
                
                decimal pointsValueMax = 0;
                decimal pointsValueMin = 0;


                switch (rewardsProgramId)
                {
                    //Earned Value
                    case (1):
                        {
                            Rewards.Programs.PointsToCash pointsToCash = new Rewards.Programs.PointsToCash();
                            pointsToCash.LoadProgram(Rewards.RewardsProgramType.PointsToCash, rewardsProgramSettingsElement, location.CompanyIdentifier);
                            rewardsValueMin = pointsToCash.GetRewardsValue(pointsAccrued, out pointsValueMin);
                            pointsValueMax = pointsValueMin;
                            rewardsValueMax = rewardsValueMin;
                            netRewardsValueMin = pointsToCash.GetRewardsValue(netPoints, out pointsValueMin);  
                            netRewardsValueMax = netRewardsValueMin;
                            pointsValueMax = pointsValueMin;
                            break;
                        }
                    //Configurable Accrual With Cash Redemption
                    case (2):
                        {
                            Rewards.Programs.ConfigurableAccrualWithCashRedemption cawr = new Rewards.Programs.ConfigurableAccrualWithCashRedemption();
                            cawr.LoadProgram(Rewards.RewardsProgramType.ConfigurableAccrualWithCashRedemption, rewardsProgramSettingsElement, location.CompanyIdentifier);
                            rewardsValueMin = cawr.GetRewardsValue(pointsAccrued,locationId, out pointsValueMin);
                            rewardsValueMax = rewardsValueMin;
                            pointsValueMax = pointsValueMin;
                            netRewardsValueMin = cawr.GetRewardsValue(netPoints, locationId, out pointsValueMin);
                            netRewardsValueMax = netRewardsValueMin;
                            break;
                        }
                    //Configurable Accrual With Item Redemption or Exxon
                    case (3):
                    case (100):
                        {
                            Rewards.Programs.ConfigurableAccrualWithItemRedemption cawir = new Rewards.Programs.ConfigurableAccrualWithItemRedemption();
                            cawir.LoadProgram(Rewards.RewardsProgramType.ConfigurableAccrualWithItemRedemption, rewardsProgramSettingsElement, location.CompanyIdentifier);
                            decimal[] rewardsValues = cawir.GetRewardsValueRange(pointsAccrued, locationId, out pointsValueMin);
                            pointsValueMin = rewardsValues[0];
                            pointsValueMax = rewardsValues[1];
                            rewardsValueMin = rewardsValues[2];
                            rewardsValueMax = rewardsValues[3];
                            rewardsValues = cawir.GetRewardsValueRange(netPoints, locationId, out pointsValueMin);
                            netRewardsValueMin = rewardsValues[2];
                            netRewardsValueMax = rewardsValues[3];
                            break;
                        }
                    //Super Rewards
                    case (4):
                        {
                            Rewards.Programs.SuperRewardsProgram srp = new Rewards.Programs.SuperRewardsProgram();
                            srp.LoadProgram(Rewards.RewardsProgramType.SuperRewardsProgram, rewardsProgramSettingsElement, location.CompanyIdentifier);
                            decimal[] rewardsValues = srp.GetRewardsValueRange(pointsAccrued, locationId, out pointsValueMin);
                            pointsValueMin = rewardsValues[0];
                            pointsValueMax = rewardsValues[1];
                            rewardsValueMin = rewardsValues[2];
                            rewardsValueMax = rewardsValues[3];
                            rewardsValues = srp.GetRewardsValueRange(netPoints, locationId, out pointsValueMin);
                            pointsValueMin = rewardsValues[0];
                            pointsValueMax = rewardsValues[1];
                            netRewardsValueMin = rewardsValues[2];
                            netRewardsValueMax = rewardsValues[3];
                            break;
                        }
                    default:
                        {
                            //fdr if not a defined and accounted for rewards program include it but set everything to zeroes -> needs to be addressed
                            dataRow["PointsAccrued"] = 0;
                            dataRow["PointsRedeemed"] = 0;
                            dataRow["NetPoints"] = 0;
                            pointsValueMin = 0;
                            pointsValueMax = 0;
                            rewardsValueMin = 0;
                            rewardsValueMax = 0;
                            netRewardsValueMin = 0;
                            netRewardsValueMax = 0;
                            break;
                        }
                }

                dataRow["PointsValueMin"] = pointsValueMin;
                dataRow["PointsValueMax"] = pointsValueMax;
                dataRow["RewardsValueMin"] = rewardsValueMin;
                dataRow["RewardsValueMax"] = rewardsValueMax;
                dataRow["NetRewardsValueMin"] = netRewardsValueMin;
                dataRow["NetRewardsValueMax"] = netRewardsValueMax;

            }

            return rr;
        }



    }
}

