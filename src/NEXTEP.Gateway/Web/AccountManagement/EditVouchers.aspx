<%@ Page Title="Edit Voucher" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="EditVouchers.aspx.cs" Inherits="NEXTEP.Gateway.Web.AccountManagement.EditVouchers" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .control-container {
            display: flex;
            justify-content: space-between;
            width: 480px;
            margin: auto;
            margin-top: 1px;
        }

        .content {
            background: white;
            width: 500px;
            margin-top: 5px;
            padding: 2px;
            border: 1px solid black;
            border-radius: 10px;
            font-size: 12px;
        }

        .page-title {
            font-size: 12px;
            font-weight: 600;
            padding-bottom: 4px;
            margin: auto;
            margin-top: 4px;
        }

        .button-container {
            display: flex;
            justify-content: space-around;
            width: 400px;
            margin: auto;
            margin-top: 15px;
        }

        .button-container > input {
            width: 125px;
            height: 30px;
        }

        .header-container {
            background: #002454;
            width: 100%;
            color: #ffffff;
            border-radius: 5px;
        }
        DIV.RadGrid_NEXTEP .rgDataDiv {
            height: 100% !important;
        }

    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphu" runat="server"></asp:Content>
<asp:Content ContentPlaceHolderID="cph" runat="server">
    <div class="content">
        <div class="control-container header-container">
            <span class="page-title">Voucher Details</span>

        </div>
        <div class="control-container">
            <div>
                <asp:Label runat="server" Text="Account Type"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="VoucherAccountType"></asp:Label>
            </div>
        </div>
        <div class="control-container">
            <div>
                <asp:Label runat="server" Text="Name"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="Name"></asp:Label>
            </div>
        </div>
        <div class="control-container">
            <div>
                <asp:Label runat="server" Text="Email"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="Email"></asp:Label>
            </div>
        </div>
        <div class="control-container">
            <div>
                <asp:Label runat="server" Text="Account Number"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="AccountNumber"></asp:Label>
            </div>
        </div>
        <div class="control-container">
            <div>
                <asp:Label runat="server" Text="Voucher Amount"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="Value"></asp:Label>
            </div>
        </div>
                <div class="control-container">
            <div>
                <asp:Label runat="server" Text="Voucher Current Value"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="CurrentValue"></asp:Label>
            </div>
        </div>
        <div class="control-container">
            <div>
                <asp:Label runat="server" Text="Reason Code"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="ReasonCode"></asp:Label>
            </div>
        </div>
        <div class="control-container">
            <div>
                <asp:Label runat="server" Text="Start Date"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="StartDate"></asp:Label>
            </div>
        </div>
        <div class="control-container">
            <div>
                <asp:Label runat="server" Text="Expiration Date"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="ExpirationDate"></asp:Label>
            </div>
        </div>
        <div class="control-container" runat="server" id="divValidTime">
            <div>
                <asp:Label runat="server" Text="Valid Time"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="ValidTime"></asp:Label>
            </div>
        </div>
        <div class="control-container">
            <div>
                <asp:Label runat="server" Text="Usage"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="Usage"></asp:Label>
            </div>
        </div>
        <div class="control-container">
            <div>
                <asp:Label runat="server" Text="Notes"></asp:Label>
            </div>
            <div style="overflow-wrap: break-word; max-width: 275px;">
                <asp:Label runat="server" ID="Notes"></asp:Label>
            </div>
        </div>
        <div class="control-container">
            <div>
                <asp:Label runat="server" Text="Status"></asp:Label>
            </div>
            <div>
                <asp:Label runat="server" ID="Status"></asp:Label>
            </div>
        </div>
        <div class="control-container">
            <telerik:RadGrid ID="grdVouchers" runat="server" Skin="NEXTEP" EnableEmbeddedSkins="false" AllowPaging="false" AllowSorting="false" PageSize="25">
                <ClientSettings>
                    <Scrolling AllowScroll="True" UseStaticHeaders="true" SaveScrollPosition="false"/>
                    <ClientEvents OnGridCreated="SetGridSize" />
                </ClientSettings>
                <MasterTableView AutoGenerateColumns="false" DataKeyNames="VoucherId" TableLayout="Fixed" ClientDataKeyNames="VoucherId" NoMasterRecordsText="No Meal Vouchers Found!">
                    <Columns>
                        <telerik:GridBoundColumn HeaderText="Insert Date" DataField="InsertDate" Visible="true">
                            <HeaderStyle Width="170px"/>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn HeaderText="Activity Type" DataField="ActivityType" Visible="true">
                            <HeaderStyle Width="150px"/> 
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn HeaderText="Source" DataField="Source" Visible="true">
                          <HeaderStyle Width="95px"/>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn HeaderText="Amount" DataField="Amount" Visible="true" DataFormatString="{0:C}" >                            
                        </telerik:GridBoundColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </div>
        <div class="button-container">
            <asp:Button runat="server" Text="Back" ID="BackButton" OnClientClick="JavaScript:window.history.back(1);return false;" /><%--OnClick="BackButton_OnClick" />--%>
            <asp:Button runat="server" Text="Resend Email" 
                ID="ResendEmailButton" 
                OnClientClick="return confirm('Are you sure you want to resend this email?');" 
                OnClick="ResendEmailButton_Click" />
            <asp:Button runat="server" Text="Deactivate" 
                ID="DeactivateButton"
                OnClientClick="return confirm('Are you sure you want to deactivate this voucher?');" 
                OnClick="DeactivateButton_Click"/>
        </div>
    </div>
</asp:Content>
