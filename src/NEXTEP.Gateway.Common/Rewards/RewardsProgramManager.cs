using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using NEXTEP.Gateway.Common.Rewards.Programs;
using System.Web.UI.WebControls;
using System.Data;

namespace NEXTEP.Gateway.Common.Rewards
{
    public class RewardsProgramManager
    {

        public static BaseRewardsProgram GetProgram(RewardsProgramType rewardsProgram, XElement rewardsSettings, string companyCode)
        {
            BaseRewardsProgram program = null;

            switch (rewardsProgram)
            {
                case RewardsProgramType.DemoRewards:
                    program = new DemoRewards();
                    break;
                case RewardsProgramType.PointsToCash:
                    program = new PointsToCash();
                    break;
                case RewardsProgramType.ConfigurableAccrualWithCashRedemption:
                    program = new ConfigurableAccrualWithCashRedemption();
                    break;
                case RewardsProgramType.ConfigurableAccrualWithItemRedemption:
                case RewardsProgramType.Custom_ExxonMobile: //leave this here for backwards compatibility
                    program = new ConfigurableAccrualWithItemRedemption();
                    break;
                case RewardsProgramType.SuperRewardsProgram:
                    program = new SuperRewardsProgram();
                    break;
            }


            if (program != null)
            {
                program.LoadProgram(rewardsProgram, rewardsSettings, companyCode);
            }

            return program;
        }

        public static void WriteAvailableRewardsProgramsToDropdown(DropDownList ddl, string companyCode, bool addEmptyRow)
        {
            try
            {
                ddl.Items.Clear();
                if (addEmptyRow)
                {
                    ddl.Items.Add(string.Empty);
                }

                IEnumerable<Programs.RewardsProgram> programs = GetAvailableRewardsPrograms(companyCode, null);
                if (programs != null)
                {
                    foreach (Programs.RewardsProgram p in programs)
                    {
                        ddl.Items.Add(new ListItem(p.Name, p.RewardsProgramId.ToString()));
                    }
                }
            }
            catch (Exception ex)
            {
                API.Logger.Publish(ex);
            }
        }

        public static IEnumerable<Programs.RewardsProgram> GetAvailableRewardsPrograms(string companyCode, int? rewardsProgramId)
        {
            Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
            paramList.Add("RewardsProgramId", rewardsProgramId, DbType.Int32, ParameterDirection.Input, null);
            using (IDbConnection con = Common.API.GuestAccounts.GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                return Utilities.Database.Query<Programs.RewardsProgram>(con, "RewardsProgram_Search", paramList);
            }
        }

        public static XElement GetRewardsProgramDefaults(string companyCode, int rewardsProgramId)
        {
            Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
            paramList.Add("RewardsProgramId", rewardsProgramId, DbType.Int32, ParameterDirection.Input, null);
            using (IDbConnection con = Common.API.GuestAccounts.GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                return Utilities.Database.Query<XElement>(con, "RewardsProgram_DefaultSettings", paramList).FirstOrDefault();
            }
        }

        public static XElement GetRewardsProgramDetails(string companyCode, int rewardsProgramId, int guestAccountLocalTypeId)
        {
            Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
            paramList.Add("RewardsProgramId", rewardsProgramId, DbType.Int32, ParameterDirection.Input, null);
            paramList.Add("GuestAccountLocalTypeId", guestAccountLocalTypeId, DbType.Int32, ParameterDirection.Input, null);
            using (IDbConnection con = Common.API.GuestAccounts.GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                return Utilities.Database.Query<XElement>(con, "RewardsProgram_GuestAccountLocalTypeRewardSettings", paramList).FirstOrDefault();
            }
        }

        public static void AdjustRewardsPoints(string companyCode, int guestAccountLocalId, Guid orderTenderId, decimal amount)
        {
            Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
            paramList.Add("GuestAccountLocalId", guestAccountLocalId, DbType.Int32, ParameterDirection.Input, null);
            paramList.Add("OrderTenderId", orderTenderId, DbType.Guid, ParameterDirection.Input, null);
            paramList.Add("Amount", amount, DbType.Decimal, ParameterDirection.Input, null);
            using (IDbConnection con = Common.API.GuestAccounts.GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                Utilities.Database.Query<XElement>(con, "RewardsProgram_AdjustRewardPoints", paramList).FirstOrDefault();
            }
        }

        public static decimal RewardsPoints(string companyCode, int guestAccountLocalId)
        {
            Dapper.DynamicParameters paramList = new Dapper.DynamicParameters();
            paramList.Add("GuestAccountLocalId", guestAccountLocalId, DbType.Int32, ParameterDirection.Input, null);
            using (IDbConnection con = Common.API.GuestAccounts.GuestAccount.GuestAccountController.GetDBConnection(companyCode))
            {
                return Utilities.Database.Query<decimal>(con, "RewardsProgram_PointsBalance", paramList).FirstOrDefault();
            }
        }
    }
}