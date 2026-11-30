<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Publish.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.Publish" Title="Publish" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
	Namespace="System.Web.UI" TagPrefix="asp" %>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
	<asp:Panel ID="pnlEditor" runat="server" Visible="false">
		<div class="editorContainer">
			<div class="editorTitle">
				<asp:Label ID="lblTitle" runat="server" Text="Publish" CssClass="editorTitleText"></asp:Label>
			</div>
			<div class="editor">
				<asp:Panel ID="pnlBasic" runat="server" Visible="true" Style="text-align: center">
					<br />
					<asp:Label ID="lblInstructions" runat="server" Font-Bold="true" Font-Size="14px" Text="Click 'OK' to publish all pending changes to {0}. <br /> It can take up to several minutes for a publish to complete." CssClass="labelText"></asp:Label>
					<br />
					<br />
					<asp:LinkButton ID="lnkAdvanced" runat="server" Font-Size="11px" OnClick="lnkAdvanced_Click" Text="Advanced Publishing Options"></asp:LinkButton>
				</asp:Panel>
				<asp:Panel ID="pnlAdvanced" runat="server" Visible="false">
					<div>
                        <div style="text-align:center;">
						    <asp:Label ID="Label1" runat="server" Text="Contact NEXTEP Support if you need help with advanced publishing options."	CssClass="labelText"></asp:Label>&nbsp;
                            <br />
						    <asp:LinkButton ID="lnkHideAdvanced" Font-Size="12px" runat="server" OnClick="lnkAdvanced_Click" Text="Hide Advanced Publishing Options"></asp:LinkButton>
                        </div>
                        <asp:Panel ID="Panel1" runat="server"> 
                            <asp:RadioButton id="rbFull" Text="Full Publish" CssClass="dataText" AutoPostBack="true" runat="server" GroupName="publish" OnCheckedChanged="rdButton_CheckedChanged" ></asp:RadioButton>                                                
                        </asp:Panel>
                        <asp:Panel ID="pnlDate" runat="server"> 
                            &emsp;<asp:Label ID="lblEffectiveDate" runat="server" Text="Effective Date:" CssClass="labelText"></asp:Label>
						    &nbsp;
							    <asp:TextBox ID="txtEffectiveDate" runat="server" CssClass="dataText" Text="3/23/2007"></asp:TextBox>
						    &nbsp;
							    <asp:Image ID="imgEffectiveDate" runat="server" ImageUrl="~/Images/calendar.jpg" />
						    <ajaxToolkit:CalendarExtender ID="ceStartDate" runat="server" PopupButtonID="imgEffectiveDate" TargetControlID="txtEffectiveDate" />
						    &nbsp;
						    <asp:CompareValidator ID="cvEffectiveDate" runat="server" ControlToValidate="txtEffectiveDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" Operator="DataTypeCheck" Type="Date"></asp:CompareValidator>
						    <asp:CompareValidator ID="cvEffectiveDate2" runat="server" ControlToValidate="txtEffectiveDate"
							    Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is greater then or equal to today's date."
							    Operator="GreaterThanEqual" Type="Date" ValueToCompare="1/1/2007"></asp:CompareValidator>&nbsp;
							    <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate" runat="server" TargetControlID="cvEffectiveDate" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
						    <ajaxToolkit:ValidatorCalloutExtender ID="vceEffectiveDate2" runat="server" TargetControlID="cvEffectiveDate2" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                        </asp:Panel>
                        <asp:Panel ID="Panel2" runat="server">                             
                            <asp:RadioButton id="rbPartial" Text="Partial Publish" CssClass="dataText" AutoPostBack="true" runat="server" GroupName="publish" OnCheckedChanged="rdButton_CheckedChanged"></asp:RadioButton>
                        </asp:Panel>
                        <asp:Panel ID="pnlPartial" runat="server" Visible="false">
                            &emsp;<asp:Label ID="lblPartial" runat="server" Text="Include:" CssClass="labelText"></asp:Label>
                            <br />
                            &emsp;<asp:CheckBox ID="cbItems" runat="server" CssClass="dataText" Checked="false" Text="Items" AutoPostBack="true" OnCheckedChanged="chkItem_CheckedChanged" /> 
                            <br />
                            &emsp;<asp:CheckBox ID="cbPosMenu" runat="server" CssClass="dataText" Checked="true" Text="POS Menu" />
                            <asp:Label ID="lblItemWarning1" Visible="false" runat="server" Text=" - Included to publish items" CssClass="labelText"></asp:Label>
                            <br />
                            &emsp;<asp:CheckBox ID="cbKioskMenu" runat="server" CssClass="dataText" Checked="true" Text="Kiosk Menu" />
                            <asp:Label ID="lblItemWarning2" Visible="false" runat="server" Text=" - Included to publish items" CssClass="labelText"></asp:Label>
                            <br />
                            &emsp;<asp:CheckBox ID="cbMenuBoards" runat="server"  CssClass="dataText" Checked="true" Text="Menu Boards" />
                            <asp:Label ID="lblItemWarning3" Visible="false" runat="server" Text=" - Included to publish items" CssClass="labelText"></asp:Label>
                            <br />
                            &emsp;<asp:CheckBox ID="cbDMD" runat="server" CssClass="dataText" Checked="true" Text="DMDs" />
                            <br />
                            &emsp;<asp:CheckBox ID="cbDayParts" runat="server" CssClass="dataText" Checked="true" Text="DayParts" />
                            <br />
                            &emsp;<asp:CheckBox ID="cbCombo" runat="server" CssClass="dataText" Checked="true" Text="Combos" />
                            <asp:Label ID="lblItemWarning4" Visible="false" runat="server" Text=" - Included to publish items" CssClass="labelText"></asp:Label>
                            <br />
                        </asp:Panel>
					</div>
					<asp:Panel ID="pnlRevenueCenter" runat="server" Visible="false">
						&emsp;<asp:Label ID="lblLocations" runat="server" Text="Locations:" CssClass="labelText"></asp:Label>
                        <asp:CheckBox ID="chkSelectAll" runat="server" CssClass="dataText" AutoPostBack="True" Text="Select All" OnCheckedChanged="chkSelectAll_CheckedChanged" />
                        <asp:CheckBox ID="chkShowAll" runat="server" AutoPostBack="True" CssClass="dataText" Text="Show All" OnCheckedChanged="chkShowAll_CheckedChanged" />                        
                    </asp:Panel>
					<telerik:RadGrid ID="rgLocationGroups" runat="server"
						OnSortCommand="rgLocationGroups_SortCommand"
						OnItemDataBound="rgLocationGroups_ItemDataBound"
						OnPageIndexChanged="rgLocationGroups_PageIndexChanged"
						AllowPaging="true" PageSize="100">
						<ClientSettings>
							<Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="400px" />
						</ClientSettings>
						<MasterTableView>
							<Columns>
								<telerik:GridTemplateColumn>
									<ItemTemplate>
										<asp:CheckBox ID="chkSelected" runat="server" CausesValidation="True" />
									</ItemTemplate>
								</telerik:GridTemplateColumn>

								<telerik:GridBoundColumn DataField="Name" HeaderText="Name">
								</telerik:GridBoundColumn>
							</Columns>
						</MasterTableView>
					</telerik:RadGrid>
                    <asp:RadioButton id="rbCross" Text="Cross Publish" CssClass="dataText" AutoPostBack="true" runat="server" GroupName="publish" OnCheckedChanged="rdButton_CheckedChanged" ></asp:RadioButton>
                    <br />
                    <asp:Label ID="lblCompanies" runat="server" Text="Destination Company:" CssClass="labelText" Visible="false"></asp:Label>
                    <asp:DropDownList ID="ddlCompanies" runat="server" CssClass="ddl" Width="301px" AutoPostBack="True" onselectedindexchanged="ddl_UpdateLocation" Visible="false"></asp:DropDownList>                   
                    <asp:Label ID="lblLocation" runat="server" Text="Destination Revenue Center:" CssClass="labelText" Visible="false"></asp:Label>
                    <asp:DropDownList ID="ddlLocation" runat="server" CssClass="ddl" Width="301px" Visible="false"></asp:DropDownList>
				</asp:Panel>

			</div>
			<div class="clearfix editorfooter">
				<div class="fr" style="width: 55.5%">
                    <div style="padding-right: 56%; display:inline-block;">
                        <asp:CheckBox runat="server" id="chkUnlockMenu" Checked="true" Text="Unlock Menu On Publish" CssClass="labelText" Visible="false" />
                    </div>
                    &nbsp;
					<asp:Button ID="btnOK" runat="server" Text="OK" OnClick="btnOK_Click" OnClientClick="ShowLoading('Publishing, Please Wait.', 0, this);" />
					&nbsp;
					<asp:Button ID="btnCancelEdit" runat="server" Text="Cancel" OnClick="btnCancelEdit_Click" />
				</div>
			</div>
		</div>
	</asp:Panel>

	<asp:Panel ID="pnlSuccess" runat="server" Visible="false">
		<div class="editorContainer" style="width: 100%;">
			<div class="editorTitle">
				<asp:Label Width="100%" ID="lblSuccessTitle" runat="server" Text="Publish Overview" CssClass="editorTitleText"></asp:Label>
			</div>
			<div class="editor">
				<asp:Label ID="lblMessage" runat="server" Text="The changes you have made will be available:" CssClass="labelText"></asp:Label>
			</div>
			<div class="clearfix editorfooter" style="width: 100%">
				<asp:Button ID="btnContinue" CssClass="fr" runat="server" Text="Continue" OnClick="btnContinue_Click" />
			</div>
		</div>
	</asp:Panel>
</asp:Content>
