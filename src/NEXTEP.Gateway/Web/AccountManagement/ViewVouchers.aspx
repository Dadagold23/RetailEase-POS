<%@ Page Title="View Vouchers" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="ViewVouchers.aspx.cs" Inherits="NEXTEP.Gateway.Web.AccountManagement.ViewVouchers" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="GuestAccountTypePrompt.ascx" TagName="GuestAccountTypePrompt" TagPrefix="uc1" %>
<%@ Register Src="../../WebControls/MultiLocationsPrompt.ascx" TagName="MultiLocationsPrompt" TagPrefix="uc1" %>
<%@ Register Src="GuestAccountAssociatedTypePrompt.ascx" TagName="GuestAccountAssociatedTypePrompt" TagPrefix="uc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphu" runat="server">
</asp:Content>
<asp:Content ContentPlaceHolderID="cph" runat="server">
    <style>
        
    </style>
    <script type="text/javascript">
    </script>
    <div class="row">
        <div class="col-md-12">
            <asp:Label ID="lblError" runat="server" CssClass="dataText Red" Text="&nbsp;"></asp:Label>
            <asp:ValidationSummary ID="valSum" runat="server" DisplayMode="BulletList" CssClass="dataText Red" />
        </div>
    </div>
    <div class="editorContainer" id="searchCriteria">
        <div class="row ">
            <div class="col-sm-4">
                <asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:" />
                <asp:TextBox ID="txtAccountEmailSearch" Width="292px" runat="server" CssClass="toolbarText" MaxLength="250"/>
            </div>
            <div class="col-sm-6">
                <asp:Label ID="lblVoucherType" runat="server" CssClass="toolbarText" Text="Account Type:" />
                <uc1:GuestAccountTypePrompt runat="server" ID="atpSearch" DisplayText="Chargeable Account Type:" ShowLabel="false" FilterBy="4" ReadOnly="true" LoadEmptyRow="false" OnOnSelectedIndexChanged="atpSearch_OnSelectedIndexChanged" OnOnIsLoaded="atpSearch_IsLoaded"/>
            </div>
            <div class="col-sm-4"></div>
        </div>
        <div class="row" style="padding:2px;">
            <div class="col-sm-4"></div>
            <div class="col-sm-4">
                <asp:Label ID="lblReasonCode" runat="server" CssClass="toolbarText" Text="Reason Code:" />
                <asp:DropDownList ID="ddlReasonCode" runat="server" Width="180px" CssClass="labelText" DataTextField="Code" DataValueField="Code" />
            </div>
            <div class="col-sm-4">
                <asp:Label ID="lblStartDate" runat="server" Text="Start Date:" CssClass="toolbarText"></asp:Label>
                <telerik:RadDateTimePicker runat="server" ID="txtStartDate"  ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday" Width="180px" DateInput-ReadOnly="true" OnSelectedDateChanged="ValidateDates" AutoPostBack="true" AutoPostBackControl="Both">
                    <TimeView runat="server" StartTime="00:00" EndTime="23:59" Interval="00:30:00" Columns="4"/>
                </telerik:RadDateTimePicker>
            </div>
        </div>
        <div class="row" style="padding:2px;">
            <div class="col-sm-4">
                <asp:Button ID="btnSearch" runat="server" OnClick="btnSearch_Click" Text="Search" Width="70px" CausesValidation="false" />
            </div>
            <div class="col-sm-4">
                <asp:Label ID="lblStatus" runat="server" CssClass="toolbarText" Text="Status:" />
                <asp:DropDownList ID="ddlVoucherStatus" Width="180px" runat="server" CssClass="labelText">
                    <asp:ListItem Text="Active" Value="0"></asp:ListItem>
                    <asp:ListItem Text="Inactive" Value="1"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-sm-4">
                <asp:Label ID="lblEndDate" runat="server" Text="Expiration Date:" CssClass="toolbarText"></asp:Label>
                <telerik:RadDateTimePicker runat="server" ID="txtEndDate" ShowRowHeaders="false" Width="180px" Calendar-FirstDayOfWeek="Monday" DateInput-ReadOnly="true" OnSelectedDateChanged="ValidateDates" AutoPostBack="true" AutoPostBackControl="Both">
                    <TimeView runat="server" StartTime="00:00" EndTime="23:59" Interval="00:30:00" Columns="4"/>
                </telerik:RadDateTimePicker>
            </div>
        </div>
    </div>
    <div class="editor row">
        <div class="col-md-12">
            <telerik:RadGrid ID="grdVouchers" runat="server" Skin="NEXTEP" EnableEmbeddedSkins="false" AllowPaging="true" AllowSorting="true" PageSize="25" OnPreRender="grdVouchers_PreRender" OnPageIndexChanged="grdVouchers_PageIndexChanged" OnPageSizeChanged="grdVouchers_PageSizeChanged">
                <ClientSettings>
                    <Scrolling AllowScroll="True" UseStaticHeaders="true" SaveScrollPosition="false" ScrollHeight="490px" />
                    <ClientEvents OnGridCreated="SetGridSize" />
                </ClientSettings>
                <MasterTableView AutoGenerateColumns="false" DataKeyNames="VoucherId" TableLayout="Fixed" ClientDataKeyNames="VoucherId" NoMasterRecordsText="No Meal Vouchers Found!">
                    <Columns>
                        <telerik:GridHyperLinkColumn HeaderText="Account" 
                            DataTextFormatString="{0}" 
                            Visible="true"
                            DataTextField="AccountNumber"
                            DataNavigateUrlFields="VoucherId"
                            DataNavigateUrlFormatString="EditVouchers.aspx?id={0}"
                            AllowSorting="True">
                            <HeaderStyle Width="175px"/>
                        </telerik:GridHyperLinkColumn>

                        <telerik:GridBoundColumn HeaderText="Start Date" DataField="StartDate" Visible="true" AllowSorting="True">
                            <HeaderStyle Width="175px"/>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn HeaderText="Expiration Date" DataField="ExpirationDate" Visible="true" AllowSorting="True">
                            <HeaderStyle Width="175px"/> 
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn HeaderText="Type" DataField="VoucherType" Visible="true" AllowSorting="True">
                          <HeaderStyle Width="55px"/>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn HeaderText="Value" DataField="Value" Visible="true" AllowSorting="True" DataFormatString="{0:C}" >
                            
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn HeaderText="Reason Code" DataField="TypeCode" Visible="true" AllowSorting="True">
                           
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn HeaderText="Status" DataField="Status" Visible="true" AllowSorting="True">
                           <HeaderStyle Width="55px"/>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn HeaderText="Created By" DataField="CreatedBy" Visible="true" AllowSorting="True">
                            <HeaderStyle Width="175px"/>
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn HeaderText="Redeemd" DataField="Redeemd" Display="false" AllowSorting="false"></telerik:GridBoundColumn>
                        <telerik:GridTemplateColumn UniqueName="RedeemdImg" HeaderText="Redemption" Visible="true" >
							<ItemTemplate>
								<asp:Image ID="imgRedeem" runat="server" ImageUrl="~/Images/Checked.png"></asp:Image>
							</ItemTemplate>

						</telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </div>
    </div>
    <div class="row">
        <div class="col-md-12">
            <asp:Button ID="btnAdd" runat="server" Text="Add Voucher" OnClick="btnAdd_Click"/>
            <asp:Button ID="btnPublishAll" runat="server" Text="Import Vouchers" OnClick="btnImport_Click"/>
        </div>
    </div>
</asp:Content>
