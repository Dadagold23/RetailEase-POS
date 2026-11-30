<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="MobileApps.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.MobileApp.MobileApps" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
	Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="~/Web/MenuManagement/ItemPrompt.ascx" TagPrefix="uc1" TagName="ItemPrompt" %>
<%@ Register Src="~/Web/MenuManagement/MenuPrompt.ascx" TagPrefix="uc1" TagName="MenuPrompt" %>
<%@ Register Src="~/Web/MenuManagement/ButtonTypes/LessMore.ascx" TagPrefix="uc1" TagName="LessMore" %>
<%@ Register Src="~/Web/MenuManagement/ButtonTypes/SelectNE.ascx" TagPrefix="uc1" TagName="SelectNE" %>
<%@ Register Src="~/Web/MenuManagement/ButtonTypes/SelectMany.ascx" TagPrefix="uc1" TagName="SelectMany" %>


<asp:Content ID="Script" ContentPlaceHolderID="head" runat="server">

	<script type="text/javascript" language="javascript">

        function isDirtyMobileApp() {
            if (document.getElementById('<%= txtMobileAppDetailsName.ClientID%>').value != document.getElementById('<%= hdnMobileAppDetailsName.ClientID%>').value
                || document.getElementById('<%= txtMobileAppDetailsDescription.ClientID%>').value != document.getElementById('<%= hdnMobileAppDetailsDescription.ClientID%>').value )
			{
                return confirm('Continue without saving?');
            }
        }
        function isDirtyMobileAppTheme() {
            if (document.getElementById('<%= ddlMobileAppThemeDetailsTheme.ClientID%>').value != document.getElementById('<%= hdnMobileAppThemeDetailsTheme.ClientID%>').value 
                || document.getElementById('<%= txtMobileAppThemeDetailsThemeMediaPath.ClientID%>').value != document.getElementById('<%= hdnMobileAppThemeDetailsThemeMediaPath.ClientID%>').value 
                || document.getElementById('<%= txtMobileAppThemeDetailsBaseThemeFolder.ClientID%>').value != document.getElementById('<%= hdnMobileAppThemeDetailsBaseThemeFolder.ClientID%>').value )
			{
                return confirm('Continue without saving?');
            }
		}

        function isDirtyMobileAppLocation() {
            if (document.getElementById('<%= ddlMobileAppLocationDetailsLocation.ClientID%>').value != document.getElementById('<%= hdnMobileAppLocationDetailsLocation.ClientID%>').value 
                || document.getElementById('<%= txtMobileAppLocationDetailsDisplayName.ClientID%>').value != document.getElementById('<%= hdnMobileAppLocationDetailsDisplayName.ClientID%>').value 
                || document.getElementById('<%= ddlMobileAppLocationDetailsRegistrationCode.ClientID%>').value != document.getElementById('<%= hdnMobileAppLocationDetailsRegistrationCode.ClientID%>').value 
				|| document.getElementById('<%= cbxMobileAppLocationDetailsActive.ClientID%>').checked != (document.getElementById('<%= hdnMobileAppLocationDetailsActive.ClientID%>').value === "True")
                || document.getElementById('<%= txtMobileAppLocationDetailsDefaultColor.ClientID%>').value != document.getElementById('<%= hdnMobileAppLocationDetailsDefaultColor.ClientID%>').value)
            {
                return confirm('Continue without saving?');
            }
        }

		function validateMobileApp() {
			var isValid = true;
			if (!document.getElementById('<%= txtMobileAppDetailsName.ClientID%>').value)
			{
				isValid = false;
				toastr.error('App name is required');
            }
			return isValid;
        }

        function validateMobileAppTheme() {
            var isValid = true;
            if (!document.getElementById('<%= ddlMobileAppThemeDetailsTheme.ClientID%>').value)
			{
				isValid = false;
				toastr.error('Theme selection is required');
            }
            if (!document.getElementById('<%= txtMobileAppThemeDetailsThemeMediaPath.ClientID%>').value) {
                isValid = false;
                toastr.error('Theme media path is required');
            }
            if (!document.getElementById('<%= txtMobileAppThemeDetailsBaseThemeFolder.ClientID%>').value) {
                isValid = false;
                toastr.error('Base theme folder is required');
            }
            return isValid;
        }

        function validateMobileAppLocation() {
            var isValid = true;
            if (!document.getElementById('<%= ddlMobileAppLocationDetailsLocation.ClientID%>').value) {
                isValid = false;
                toastr.error('Location is required');
            }
            if (!document.getElementById('<%= txtMobileAppLocationDetailsDisplayName.ClientID%>').value) {
                isValid = false;
                toastr.error('Display name is required');
			}

			var defaultColor = document.getElementById('<%= txtMobileAppLocationDetailsDefaultColor.ClientID%>').value;
            var patt = /^#([a-fA-F0-9]{6}|[a-fA-F0-9]{3})$/;
            if (defaultColor.length > 0 && !patt.test(defaultColor)) {
                isValid = false;
                toastr.error('Default color must start with "#" and be a valid hex code');
			}

            return isValid;
        }

		function validateRegistrationCode() {
            var regCode = document.getElementById('<%= txtMobileAppLocationDetailsAddRegistrationCodeNew.ClientID%>').value;
            var patt = /^[A-Z\d&Ñ]{6}$/;
            if (!patt.test(regCode)) {
                toastr.error("Invalid Registration Code, must be capital letters and numbers and 6 characters max.");
                return false;
			}
			
			var regCodes = document.getElementById('<%= ddlMobileAppLocationDetailsRegistrationCode.ClientID%>');
			
			for(var i = 0 ; i < regCodes.length ; i++)
			{
					if(regCodes[i].label == regCode)
					{
						toastr.error("Please Input a Unique Registration Code.");
						return false;
					}
			};	
        }
    </script>

    <style type="text/css">
        .dataText {}
    </style>

</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">

	<asp:UpdatePanel ID="pnlMobileAppList" runat="server" Visible="False" UpdateMode="Always">
		<ContentTemplate>
			<div class="editorTitle">
				<asp:Label ID="lblMobileAppsTitle" runat="server" Text="MOBILE APPS" CssClass="editorTitleText"></asp:Label>
			</div>

			<div class="editor">
				<telerik:RadGrid
					ID="grdMobileApps"
					runat="server"
					OnNeedDataSource="grdMobileApps_NeedDataSource">
					<ClientSettings AllowRowsDragDrop="true">
						<Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
						<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
						<ClientEvents OnGridCreated="SetGridSize" />
					</ClientSettings>
					<MasterTableView AutoGenerateColumns="False" DataKeyNames="mobileappid" TableLayout="Fixed" ClientDataKeyNames="mobileappid" NoMasterRecordsText="No Apps Found">
						<SortExpressions>
							<telerik:GridSortExpression FieldName="appname" SortOrder="Ascending" />
						</SortExpressions>
						<Columns>
							<telerik:GridTemplateColumn HeaderText="App Name" UniqueName="appname">
								<ItemTemplate>
									<asp:HiddenField ID="hdnMobileAppId" runat="server" Value='<%# Eval("mobileappid") %>' />
									<asp:LinkButton ToolTip="Edit app details" ID="lnkEditMobileApp" OnClick="lnkEditMobileApp_Click" runat="server" Text='<%# string.IsNullOrEmpty(Eval("appname").ToString()) ? "Edit App" : Eval("appname") %>' ForeColor="#1b3e91" CommandArgument='<%# Eval("mobileappid")%>'></asp:LinkButton>
								</ItemTemplate>
								<HeaderStyle HorizontalAlign="Left" />
								<ItemStyle HorizontalAlign="Left" />
							</telerik:GridTemplateColumn>

							<telerik:GridTemplateColumn HeaderText="App Description" UniqueName="appdescription">
								<ItemTemplate>
									<%# Eval("appdescription")  %>
								</ItemTemplate>
								<HeaderStyle HorizontalAlign="Left" />
								<ItemStyle HorizontalAlign="Left" />
							</telerik:GridTemplateColumn>

							<telerik:GridTemplateColumn>
								<ItemTemplate>
									<asp:ImageButton ID="btnRemoveMobileApp" runat="server" ImageUrl="~/Images/delete.png" Height="16px" Width="16px" OnClick="btnDeleteMobileApp_Click" ToolTip="Remove App" CommandArgument='<%# Eval("mobileappid")%>' Visible='<%# Eval("hasthemes").ToString() == "0" %>' />
								</ItemTemplate>
								<HeaderStyle Width="75px" HorizontalAlign="Right" />
								<ItemStyle Width="75px" HorizontalAlign="Right" />
							</telerik:GridTemplateColumn>
						</Columns>
						<NoRecordsTemplate>
						   <div>No Mobile Apps have been added yet</div> 
						</NoRecordsTemplate>
					</MasterTableView>
				</telerik:RadGrid>
			</div>
			<div class="clearfix editorfooter">
				<div class="fl">
					<asp:Button ID="btnAddMobileApp" OnClick="btnAddMobileApp_Click" runat="server" Text="Add Mobile App"  />
				</div>
			</div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnAddMobileApp" />
			<asp:PostBackTrigger ControlID="grdMobileApps" />
		</Triggers>
	</asp:UpdatePanel>

	<asp:UpdatePanel ID="pnlMobileAppDetails" runat="server" Visible="False" UpdateMode="Always">
		<ContentTemplate>
			<div class="editorContainer">
				<div class="editorTitle">
					<asp:Label ID="lblMobileAppDetailsTitle" runat="server" Text="MOBILE APP DETAILS" CssClass="editorTitleText"></asp:Label>
					<asp:HiddenField ID="hdnMobileAppDetailsId" runat="server" />
				</div>

				<div class="editor">
					<table style="width: 100%; text-align: left">
						<tr>
							<td>
								<asp:Label ID="lblMobileAppDetailsName" runat="server" Text="Mobile App Name:" CssClass="labelText" EnableViewState="False"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtMobileAppDetailsName" runat="server" CssClass="dataText" Columns="64" MaxLength="150" EnableViewState="False" />
								<asp:HiddenField ID="hdnMobileAppDetailsName" runat="server" />
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblMobileAppDetailsDescription" runat="server" Text="Mobile App Description:" CssClass="labelText" EnableViewState="False"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtMobileAppDetailsDescription" runat="server" CssClass="dataText" Columns="64" MaxLength="500" EnableViewState="False" />
								<asp:HiddenField ID="hdnMobileAppDetailsDescription" runat="server" />
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblMobileAppDetailsNutritionEnabled" runat="server" Text="Show Nutrition and Allergy Information:" CssClass="labelText" EnableViewState="False"></asp:Label>
							</td>
							<td>
								<asp:CheckBox ID="chkNutritionEnabled" runat="server" CssClass="dataText" EnableViewState="False" />
							</td>
						</tr>
						<tr>
							<td colspan ="2">
								<telerik:RadGrid 
									ID="grdMobileAppDetailsThemes" 
									runat="server" 
									Width="100%" 
									AllowSorting="True" 
									AutoGenerateColumns="False" 
									Skin="NEXTEP"
									GridLines="Horizontal" 
									OnNeedDataSource="grdMobileAppDetailsThemes_NeedDataSource">
									<ClientSettings>
										<Scrolling AllowScroll="True" UseStaticHeaders="true" SaveScrollPosition="false" ScrollHeight="" />                        
									</ClientSettings>
									<MasterTableView ShowHeadersWhenNoRecords="true" DataKeyNames="mobileappthemeid" >
										<SortExpressions>
											<telerik:GridSortExpression FieldName="mobileappthemeid" SortOrder="Ascending" />
										</SortExpressions>
										<Columns>											
											<telerik:GridTemplateColumn HeaderText="Theme" UniqueName="themeid">
												<ItemTemplate>
													<asp:LinkButton ToolTip="Edit app details" ID="lnkEditMobileAppTheme" OnClick="lnkEditMobileAppTheme_Click" runat="server" Text='<%# Eval("themeid")%>' ForeColor="#1b3e91" CommandArgument='<%# Eval("mobileappthemeid")%>'></asp:LinkButton>
												</ItemTemplate>
												<HeaderStyle HorizontalAlign="Left" />
												<ItemStyle HorizontalAlign="Left" />
											</telerik:GridTemplateColumn>

											<telerik:GridTemplateColumn HeaderText="Client Uri" UniqueName="clienturi">
												<ItemTemplate>
													<%# Eval("clienturi")%>
												</ItemTemplate>
												<HeaderStyle HorizontalAlign="Left" />
												<ItemStyle HorizontalAlign="Left" />
											</telerik:GridTemplateColumn>

											<telerik:GridTemplateColumn HeaderText="Theme Media Path" UniqueName="thememediapath">
												<ItemTemplate>
													<%# Eval("thememediapath")%>
												</ItemTemplate>
												<HeaderStyle HorizontalAlign="Left" />
												<ItemStyle HorizontalAlign="Left" />
											</telerik:GridTemplateColumn>

											<telerik:GridTemplateColumn HeaderText="Base Theme Folder" UniqueName="basethemefolder">
												<ItemTemplate>
													<%# Eval("basethemefolder")%>
												</ItemTemplate>
												<HeaderStyle HorizontalAlign="Left" />
												<ItemStyle HorizontalAlign="Left" />
											</telerik:GridTemplateColumn>

											<telerik:GridTemplateColumn>
												<ItemTemplate>
													<asp:ImageButton ID="btnRemoveMobileAppTheme" runat="server" ImageUrl="~/Images/delete.png" Height="16px" Width="16px" OnClick="btnDeleteMobileAppTheme_Click" ToolTip="Remove App" CommandArgument='<%# Eval("mobileappthemeid")%>' Visible='<%# Eval("haslocations").ToString() == "0" %>' />
												</ItemTemplate>
												<HeaderStyle Width="75px" HorizontalAlign="Right" />
												<ItemStyle Width="75px" HorizontalAlign="Right" />
											</telerik:GridTemplateColumn>
										</Columns>
										<NoRecordsTemplate>
											<div>No themes have been added yet</div> 
										</NoRecordsTemplate>
									</MasterTableView>
								</telerik:RadGrid>
							</td>
						</tr>
					</table>
				</div>

				<div class="clearfix editorfooter">
					<div class="fl">
						<asp:Button ID="btnMobileAppDetailsAddTheme" runat="server" OnClick="btnMobileAppDetailsAddTheme_Click" Text="Add Theme"  />
					</div>
					<div class="fr">
						<asp:Button ID="btnMobileAppDetailsSave" runat="server" OnClientClick="return validateMobileApp();" OnClick="btnMobileAppDetailsSave_Click" Text="OK" />
						&nbsp;
						<asp:Button ID="btnMobileAppDetailsCancel" runat="server" Text="Cancel" OnClientClick="return isDirtyMobileApp();" OnClick="btnMobileAppDetailsCancel_Click" />
					</div>
				</div>
            </div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnMobileAppDetailsAddTheme" />
			<asp:PostBackTrigger ControlID="btnMobileAppDetailsSave" />
			<asp:PostBackTrigger ControlID="btnMobileAppDetailsCancel" />
			<asp:PostBackTrigger ControlID="grdMobileAppDetailsThemes" />
		</Triggers>
	</asp:UpdatePanel>

	<asp:UpdatePanel ID="pnlMobileAppThemeDetails" runat="server" Visible="False" UpdateMode="Conditional">
		<ContentTemplate>
			<div class="editorContainer">
				<div class="editorTitle">
					<asp:Label ID="lblMobileAppThemeDetailsTitle" runat="server" Text="MOBILE APP THEME DETAILS" CssClass="editorTitleText"></asp:Label>
				</div>

				<div class="editor">
					<table style="width: 100%; text-align: left">
						<tr>
							<td>
								<asp:Label ID="lblMobileAppThemeDetailsTheme" runat="server" Text="Theme:" CssClass="labelText" EnableViewState="False"></asp:Label>
							</td>
							<td>
								<asp:HiddenField ID="hdnMobileAppThemeId" runat="server" />
								<asp:DropDownList ID="ddlMobileAppThemeDetailsTheme" runat="server" CssClass="dataText" AutoPostBack="false" EnableViewState="True" CausesValidation="True" />
								<asp:HiddenField ID="hdnMobileAppThemeDetailsTheme" runat="server" />
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblMobileAppThemeDetailsThemeMediaPath" runat="server" Text="Theme Media Path:" CssClass="labelText" EnableViewState="False"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtMobileAppThemeDetailsThemeMediaPath" runat="server" CssClass="dataText" Columns="64" MaxLength="500" EnableViewState="False" />
								<asp:HiddenField ID="hdnMobileAppThemeDetailsThemeMediaPath" runat="server" />
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblMobileAppThemeDetailsBaseThemeFolder" runat="server" Text="Base Theme Folder:" CssClass="labelText" EnableViewState="False"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtMobileAppThemeDetailsBaseThemeFolder" runat="server" CssClass="dataText" Columns="64" MaxLength="500" EnableViewState="False" />
								<asp:HiddenField ID="hdnMobileAppThemeDetailsBaseThemeFolder" runat="server" />
							</td>
						</tr>
						<tr>
							<td colspan ="2">
								<telerik:RadGrid 
									ID="grdMobileAppThemeDetailsLocations" 
									runat="server" 
									Width="100%" 
									AllowSorting="True" 
									AutoGenerateColumns="False" 
									Skin="NEXTEP"
									GridLines="Horizontal" 
									OnNeedDataSource="grdMobileAppThemeDetailsLocations_NeedDataSource">
									<ClientSettings>
										<Scrolling AllowScroll="True" UseStaticHeaders="true" SaveScrollPosition="false" ScrollHeight="" />                        
									</ClientSettings>
									<MasterTableView ShowHeadersWhenNoRecords="true" DataKeyNames="MobileLocationId" >
										<SortExpressions>
											<telerik:GridSortExpression FieldName="title" SortOrder="Ascending" />
										</SortExpressions>
										<Columns>											
											<telerik:GridTemplateColumn HeaderText="Revenue Center" UniqueName="locationname">
												<ItemTemplate>
													<asp:LinkButton ToolTip="Edit revenue center" ID="lnkEditMobileAppLocation" OnClick="lnkEditMobileAppLocation_Click" runat="server" Text='<%# Eval("title")%>' ForeColor="#1b3e91" CommandArgument='<%# Eval("mobilelocationid")%>'></asp:LinkButton>
												</ItemTemplate>
												<HeaderStyle HorizontalAlign="Left" />
												<ItemStyle HorizontalAlign="Left" />
											</telerik:GridTemplateColumn>

											<telerik:GridTemplateColumn HeaderText="Registration Code" UniqueName="regcode">
												<ItemTemplate>
													<%# Eval("registrationcode")%>
												</ItemTemplate>
												<HeaderStyle HorizontalAlign="Left" />
												<ItemStyle HorizontalAlign="Left" />
											</telerik:GridTemplateColumn>

											<telerik:GridTemplateColumn HeaderText="Active" UniqueName="active">
												<ItemTemplate>
													<%# Eval("active")%>
												</ItemTemplate>
												<HeaderStyle HorizontalAlign="Left" />
												<ItemStyle HorizontalAlign="Left" />
											</telerik:GridTemplateColumn>

											<telerik:GridTemplateColumn>
												<ItemTemplate>
													<asp:ImageButton ID="btnRemoveMobileAppLocation" runat="server" ImageUrl="~/Images/delete.png" Height="16px" Width="16px" OnClick="btnDeleteMobileAppLocation_Click" ToolTip="Remove App" CommandArgument='<%# Eval("mobilelocationid")%>' />
												</ItemTemplate>
												<HeaderStyle Width="75px" HorizontalAlign="Right" />
												<ItemStyle Width="75px" HorizontalAlign="Right" />
											</telerik:GridTemplateColumn>
										</Columns>
										<NoRecordsTemplate>
											<div>No revenue centers have been added yet</div> 
										</NoRecordsTemplate>
									</MasterTableView>
								</telerik:RadGrid>
							</td>
						</tr>
					</table>
				</div>

				<div class="clearfix editorfooter">
					<div class="fl">
						<asp:Button ID="btnMobileAppThemeDetailsAddLocation" runat="server" OnClick="btnMobileAppThemeDetailsAddLocation_Click" Text="Add Revenue Center"  />
					</div>
					<div class="fr">
						<asp:Button ID="btnMobileAppThemeDetailsSave" runat="server" OnClientClick="return validateMobileAppTheme();" OnClick="btnMobileAppThemeDetailsSave_Click" Text="Save" />
						&nbsp;
						<asp:Button ID="btnMobileAppThemeDetailsCancel" runat="server" Text="Cancel" OnClick="btnMobileAppThemeDetailsCancel_Click" OnClientClick="return isDirtyMobileAppTheme();" />
					</div>
				</div>
            </div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnMobileAppThemeDetailsAddLocation" />
			<asp:PostBackTrigger ControlID="btnMobileAppThemeDetailsSave" />
			<asp:PostBackTrigger ControlID="btnMobileAppThemeDetailsCancel" />
			<asp:PostBackTrigger ControlID="grdMobileAppThemeDetailsLocations" />
		</Triggers>
	</asp:UpdatePanel>

	<asp:UpdatePanel ID="pnlMobileAppLocationDetails" runat="server" Visible="False" UpdateMode="Always">
		<ContentTemplate>
			<asp:Panel ID="pnlMobileAppLocationDetailsContainer" runat="server">
				<cc1:ModalPopupExtender ID="mpeMobileAppLocationDetailsPopup" runat="server" PopupControlID="pnlMobileAppLocationDetailsAddRegistrationCode"
					BackgroundCssClass="modalBackground" CancelControlID="btnMobileAppLocationDetailsCancelRegistrationCode"
					Drag="true" PopupDragHandleControlID="trMobileAppLocationDetailsPopupTitleBar" TargetControlID="btnMobileAppLocationDetailsNewRegistrationCode">
				</cc1:ModalPopupExtender>

				<asp:Panel ID="pnlMobileAppLocationDetailsAddRegistrationCode" runat="server">
					<div class="editorContainer" style="width: 500px;">
						<div class="editorTitle" id="trMenuPopupTitleBar">
							<asp:Label ID="Label6" runat="server" Text="ADD REGISTRATION CODE" CssClass="editorTitleText"></asp:Label>
						</div>

						<div class="editor">
							<table style="width: 100%; text-align: left">
							    <colgroup>
								    <col width="200px" />
								    <col width="600px" />
							    </colgroup>
								<tr>
									<td colspan ="2">
										<telerik:RadGrid 
											ID="grdMobileAppLocationDetailsRegistrationCodes" 
											runat="server" 
											Width="100%" 
											AllowSorting="True" 
											AutoGenerateColumns="False" 
											Skin="NEXTEP"
											GridLines="Horizontal">
											<ClientSettings>
												<Scrolling AllowScroll="True" UseStaticHeaders="true" SaveScrollPosition="false" ScrollHeight="360" />                        
											</ClientSettings>
											<MasterTableView ShowHeadersWhenNoRecords="true" DataKeyNames="RegCodeId" >
												<SortExpressions>
													<telerik:GridSortExpression FieldName="RegCode" SortOrder="Ascending" />
												</SortExpressions>
												<Columns>											
													<telerik:GridTemplateColumn HeaderText="Registration Codes" UniqueName="regcode">
														<ItemTemplate>
															<%# Eval("RegCode")%>
														</ItemTemplate>
														<HeaderStyle HorizontalAlign="Left" />
														<ItemStyle HorizontalAlign="Left" />
													</telerik:GridTemplateColumn>
												</Columns>
												<NoRecordsTemplate>
													<div>No registration codes have been added yet</div> 
												</NoRecordsTemplate>
											</MasterTableView>
										</telerik:RadGrid>
									</td>
								</tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblMobileAppLocationDetailsAddRegistrationCodeNew" runat="server" Text="Registration Code:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtMobileAppLocationDetailsAddRegistrationCodeNew" runat="server" CssClass="dataText" Columns="10" MaxLength="6" EnableViewState="False" />
                                    </td>
                                </tr>
						    </table>
						</div>
						<div class="clearfix editorfooter">
							<div class="fr">
								<asp:Button ID="btnMobileAppLocationDetailsSaveRegistrationCode" runat="server" Text="Save Code" OnClick="btnMobileAppLocationDetailsSaveRegistrationCode_Click" OnClientClick="return validateRegistrationCode();" />
								&nbsp;
								<asp:Button ID="btnMobileAppLocationDetailsCancelRegistrationCode" runat="server" Text="Close" />
							</div>
						</div>
					</div>
				</asp:Panel>
			</asp:Panel>
            <asp:Panel ID ="pnlEditorContainer" runat="server">
                <div class="editorContainer">
				    <div class="editorTitle">
					    <asp:Label ID="lblButtonEditorTitle" runat="server" Text="Edit Revenue Center" CssClass="editorTitleText" EnableViewState="True"></asp:Label>
				    </div>

				    <div>
					    <asp:Label ID="lblButtonEditorError" runat="server" CssClass="dataText Red" EnableViewState="False"></asp:Label>
					    <asp:Label ID="lblError" runat="server" CssClass="dataText Red" EnableViewState="False"></asp:Label>
				    </div>

				    <div class="editor">
						<table style="width: 100%; text-align: left">
							<colgroup>
								<col width="100px" />
								<col width="500px" />
							</colgroup>
							<tr>
								<td>
									<asp:Label ID="lblMobileAppLocationDetailsLocation" runat="server" Text="Location:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:HiddenField ID="hdnMobileAppLocationDetailsId" runat="server" />
									<asp:DropDownList ID="ddlMobileAppLocationDetailsLocation" runat="server" CssClass="dataText" AutoPostBack="false" EnableViewState="True" />
									<asp:HiddenField ID="hdnMobileAppLocationDetailsLocation" runat="server" />
								</td>
							</tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblMobileAppLocationDetailsDisplayName" runat="server" Text="Display Name:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtMobileAppLocationDetailsDisplayName" runat="server" CssClass="dataText" Columns="64" MaxLength="50" EnableViewState="False" />
									<asp:HiddenField ID="hdnMobileAppLocationDetailsDisplayName" runat="server" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblMobileAppLocationDetailsRegistrationCode" runat="server" Text="Registration Code:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                </td>
                                <td>
									<asp:DropDownList ID="ddlMobileAppLocationDetailsRegistrationCode" runat="server" CssClass="dataText" AutoPostBack="false" EnableViewState="True" />
									<asp:HiddenField ID="hdnMobileAppLocationDetailsRegistrationCode" runat="server" />
                                </td>
                            </tr>
							<tr>
                                <td>
                                    <asp:Label ID="lblMobileAppLocationDetailsDefaultColor" runat="server" Text="Default Color:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtMobileAppLocationDetailsDefaultColor" runat="server" CssClass="dataText" Columns="10" MaxLength="7" EnableViewState="False" />
									<asp:HiddenField ID="hdnMobileAppLocationDetailsDefaultColor" runat="server" />
                                </td>
                            </tr>
							<tr style="display:none">
								<%--NOTE: This is a placeholder, this is currently handled on the dashboard. Loading/saving here is solely to ensure it isn't getting overlooked/overwritten.--%>
								<td>
									<asp:Label ID="lblMobileAppLocationDetailsLocationEnabled" runat="server" Text="Location Enabled:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="cbxMobileAppLocationDetailsLocationEnabled" runat="server" EnableViewState="False" />
									<asp:HiddenField ID="hdnMobileAppLocationDetailsLocationEnabled" runat="server" />
								</td>
							</tr>
							<tr>
								<td>
									<asp:Label ID="lblMobileAppLocationDetailsActive" runat="server" Text="Active:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:CheckBox ID="cbxMobileAppLocationDetailsActive" runat="server" EnableViewState="False" />
									<asp:HiddenField ID="hdnMobileAppLocationDetailsActive" runat="server" />
								</td>
							</tr>
						</table>
				    </div>
			    </div>
            </asp:Panel>
			<div class="clearfix editorfooter">
				<div class="fl">
					<asp:Button ID="btnMobileAppLocationDetailsNewRegistrationCode" runat="server" Text="New Registration Code"  />
					&nbsp;
				</div>
				<div class="fr">
					<asp:Button ID="btnMobileAppLocationDetailsSave" OnClientClick="return validateMobileAppLocation();" OnClick="btnMobileAppLocationDetailsSave_Click"  runat="server" Text="Save"  />
					&nbsp;
					<asp:Button ID="btnMobileAppLocationDetailsCancel" runat="server" Text="Cancel" OnClick="btnMobileAppLocationDetailsCancel_Click" OnClientClick="return isDirtyMobileAppLocation();" />
				</div>
			</div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnMobileAppLocationDetailsSaveRegistrationCode" />

			<asp:PostBackTrigger ControlID="btnMobileAppLocationDetailsSave" />
			<asp:PostBackTrigger ControlID="btnMobileAppLocationDetailsCancel" />
		</Triggers>
	</asp:UpdatePanel>

	<asp:UpdateProgress ID="MobileAppProgBar" runat="server">
		<ProgressTemplate>
			<div style="text-align: center;">
				<img style="margin: auto;" src="../../Images/processingbar.gif" alt="" /></div>
		</ProgressTemplate>
	</asp:UpdateProgress>
</asp:Content>
