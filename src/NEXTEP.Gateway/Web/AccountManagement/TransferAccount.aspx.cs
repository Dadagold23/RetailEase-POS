using System;
using System.Collections.Generic;
using System.Web.UI;
using NEXTEP.Gateway.Common.Enumerations;
using NEXTEP.Gateway.Common.API;
using NEXTEP.Gateway.Common.API.GuestAccounts;
using System.Text;

namespace NEXTEP.Gateway.Web.AccountManagement
{
    public partial class TransferAccount : BasePage
    {
        protected override Permissions RequiredPermissionForView
        {
            get
            {
                return Permissions.Accounts_ChargeableAccountTransfer;
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            lblError.Text = string.Empty;

            if (!this.IsPostBack)
            {
                SourceGuestAccountId = 0;
                DestGuestAccountId = 0;
                GuestAccountLocalId = 0;

                try
                {
                    SourceGuestAccountId = int.Parse(Request.QueryString["gaid"]);
                    GuestAccountLocalId = int.Parse(Request.QueryString["galid"]);
                }
                catch (Exception ex)
                {
                    Logger.Publish(ex);
                }
            }
        }

        private int SourceGuestAccountId
        {
            get
            {
                return int.Parse(ViewState["SourceGuestAccountId"].ToString());
            }
            set
            {
                ViewState["SourceGuestAccountId"] = value;
            }
        }

        private int GuestAccountLocalId
        {
            get
            {
                return int.Parse(ViewState["GuestAccountLocalId"].ToString());
            }
            set
            {
                ViewState["GuestAccountLocalId"] = value;
            }
        }

        private int DestGuestAccountId
        {
            get
            {
                return int.Parse(ViewState["DestGuestAccountId"].ToString());
            }
            set
            {
                ViewState["DestGuestAccountId"] = value;
            }
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            
            //look up the guest using the EMail and then move along
            if (!Page.IsValid)
            {
                return;
            }

            try
            {
                string email = txtEmail.Text.Trim();
                if (email.Length > 0)
                {
                    Common.API.GuestAccounts.GuestAccount destGuest = Common.API.GuestAccounts.GuestAccount.GetForImport(CurrentCompany.CompanyIdentifier, email, null, null);
                    if (destGuest == null)
                    {
                        LogFailure("No guest found with this email address");
                        return;
                    }
                     
                    //guest found! save away the id and move along
                    DestGuestAccountId = destGuest.GuestAccountId;
                        
                    if (SourceGuestAccountId == DestGuestAccountId)
                    {
                        LogFailure("The account is already tied to this Guest");
                        return;
                    }

                    GuestAccount sourceGuest = GuestAccount.GetById(CurrentCompany.CompanyIdentifier, SourceGuestAccountId.ToString(), 0, false, true, false, null, null);
                    if (sourceGuest != null)
                    {
                        GuestAccountLocal galToMove = null;
                        bool hasLinkedAccts = false;
                        //find the account that is moving
                        foreach(GuestAccountLocal gal in sourceGuest.ChargeableLocalAccounts)
                        {
                            if (gal.GuestAccountLocalId == GuestAccountLocalId)
                            {
                                galToMove = GuestAccountLocal.GetById(CurrentCompany.CompanyIdentifier, gal.GuestAccountLocalId);
                                if (galToMove.IsPrimaryAccountType)
								{
                                    hasLinkedAccts = true;
                                }
                            }
                        }

                        if(hasLinkedAccts)
						{
							StringBuilder displayText = new StringBuilder();
                            displayText.Append("(Primary) ");
                            displayText.Append(FormatAccountLine(galToMove));
                            List<GuestAccountLocal> linkedSecondaryAccount = GuestAccountLocal.GetLinkedSecondaryAccounts(CurrentCompany.CompanyIdentifier, galToMove);
							foreach (GuestAccountLocal gal in linkedSecondaryAccount)
							{
                                displayText.Append("; (Secondary) ");
                                displayText.Append(FormatAccountLine(gal));
							}

							lblAccountDetails.Text = displayText.ToString();
						}
						else
						{
                            lblAccountDetails.Text = FormatAccountLine(galToMove);
                        }

                        if (galToMove != null)
                        {
                            
                            lblDestGuest.Text = GetGuestString(destGuest);
                            lblSourceGuest.Text = GetGuestString(sourceGuest);

                            pnlStep1.Visible = false;
                            pnlStep2.Visible = true;

                            
                            if(galToMove.UsageType == Common.API.GuestAccounts.GuestAccountLocalUsageType.DecliningBalance)
                            {
                                decimal decliningRemaining = Common.API.GuestAccounts.GuestAccountLocal.GetCurrentDecliningBalanceUsage(CurrentCompany.CompanyIdentifier, galToMove.GuestAccountLocalId);
                                lblBalanceLabel.Text = "Current Declining Balance:";
                                lblBalance.Text = string.Format("{0:C}", decliningRemaining);

                            }
                            else if (galToMove.UsageType == Common.API.GuestAccounts.GuestAccountLocalUsageType.IncliningBalance)
                            {
                                lblBalanceLabel.Text = "Current Inclining Balance:";
                                Common.API.GuestAccounts.GuestAccountLocal.UsagesValues usage = Common.API.GuestAccounts.GuestAccountLocal.GetCurrentIncliningBalanceUsage(CurrentCompany.CompanyIdentifier, galToMove.GuestAccountLocalId, null);
                                decimal balance = (usage.TotalUsage ?? 0m);
                                lblBalance.Text = string.Format("{0:C}", balance);
                            }
                            else
                            {
                                trBalance.Visible = false;
                            }
                        }
                        else
                        {
                            LogFailure("The account can no longer be found on this guest.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

		private string FormatAccountLine(GuestAccountLocal galToMove)
		{
			return galToMove.TypeName + " : " + galToMove.AccountNumber;
		}

		private string GetGuestString(Common.API.GuestAccounts.GuestAccount guestAccount)
        {
            string msg = string.Empty;
            if (!string.IsNullOrEmpty(guestAccount.FirstName))
            {
                msg = guestAccount.FirstName;
            }

            if (!string.IsNullOrEmpty(guestAccount.LastName))
            {
                if (msg.Length > 0)
                {
                    msg += " ";
                }
                msg += guestAccount.LastName;
            }
            msg += " - " + guestAccount.Email;

            return msg;
        }

        private void LogFailure(string msg)
        {
            lblError.Text = msg;
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            pnlStep2.Visible = false;
            pnlStep1.Visible = true;
        }

        protected void btnTransfer_Click(object sender, EventArgs e)
        {
            //perform the transfer logic and move the account to the new guest
            try
            {

                GuestAccountLocal currentAccount = GuestAccountLocal.GetById(CurrentCompany.CompanyIdentifier, GuestAccountLocalId);
                if(currentAccount.IsPrimaryAccountType)
				{
                    List<GuestAccountLocal> linkedSecondaryAccount = GuestAccountLocal.GetLinkedSecondaryAccounts(CurrentCompany.CompanyIdentifier, currentAccount);
                    foreach(GuestAccountLocal gal in linkedSecondaryAccount)
					{
						PerformTransfer(gal.GuestAccountLocalId);
					}
				}

                PerformTransfer(GuestAccountLocalId);
            }
            catch (Exception ex)
            {
                Logger.Publish(ex);
            }
        }

		private void PerformTransfer(int galId)
		{
			if (GuestAccountLocal.TransferAccount(CurrentCompany.CompanyIdentifier, galId, DestGuestAccountId, lblSourceGuest.Text, lblDestGuest.Text, chkClearBalance.Checked))
			{
				//close page and exit
				ScriptManager.RegisterStartupScript(this, GetType(), "btnTransfer_Click", "CloseWindow();", true);
			}
			else
			{
				LogFailure("Unable to transfer the account at this time");
			}
		}

		protected override void SetControlsForPageRights(PermissionRights rights)
        {
            btnNext.Visible = (rights == PermissionRights.Full);
        }
    }
}