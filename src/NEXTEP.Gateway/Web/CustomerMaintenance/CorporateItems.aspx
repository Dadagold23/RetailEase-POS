<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="CorporateItems.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.CorporateItems" Title="Corporate Item List" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="CorporateItemsAddLocation.ascx" TagName="AddLocation"   TagPrefix="uc1" %>
<%@ Register Src="CorporateItemsRemoveLocation.ascx" TagName="RemoveLocation"   TagPrefix="uc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
	<script type="text/javascript" language="javascript">
		_resizeGrid = '<%= dgCorporateItemsLists2.ClientID %>';
	    _resizeGridOffset = 125;


	    function confirmPublish()
	    {
	        if (confirm("Publishing will affect all Revenue Centers tied to this corporate item list that have pending changes"))
	        {
	            ShowLoading('Publishing changes... This may take a minute.');
	            return true;
	        }

	        return false;
	    }
	</script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">

	<asp:SqlDataSource ID="dsThemes" runat="server" SelectCommandType="StoredProcedure" SelectCommand="Themes_GetThemesByCompanyId" >
		<SelectParameters>
				<asp:SessionParameter Name="companyId" SessionField="CustomerMaintenance_CompanyId" Type="String" />
		</SelectParameters>
	</asp:SqlDataSource>
 
	<%--<asp:SqlDataSource ID="dsCorporateItems" runat="server" SelectCommandType="StoredProcedure" SelectCommand="OrderProcess_GetAllOrderProcessByCompanyId" >
		<SelectParameters>
				<asp:SessionParameter Name="CompanyId" SessionField="CustomerMaintenance_CompanyId" Type="String" />
				<asp:ControlParameter Name="ThemeId" ControlID="ddlThemes" ConvertEmptyStringToNull="true" PropertyName="SelectedValue" Type="String" />
		</SelectParameters>
	</asp:SqlDataSource>--%>
 
	<%--<asp:SqlDataSource ID="dsParentCorporateItems" runat="server" SelectCommandType="StoredProcedure" SelectCommand="OrderProcess_GetAllOrderProcessByCompanyId" >
		<SelectParameters>
				<asp:SessionParameter Name="CompanyId" SessionField="CustomerMaintenance_CompanyId" Type="String" />
				<asp:ControlParameter Name="ThemeId" ControlID="ddlEditTheme" ConvertEmptyStringToNull="true" PropertyName="SelectedValue" Type="String" />
		</SelectParameters>
	</asp:SqlDataSource>--%>
 
<%--	<asp:SqlDataSource ID="dsOrderProcessLocations" runat="server" SelectCommandType="StoredProcedure" SelectCommand="OrderProcess_GetOrderProcessLocationsByOrderProcessId" >
		<SelectParameters>
				<asp:ControlParameter Name="OrderProcessId"  ControlID="txtOrderProcessId" PropertyName="Text" Type="String" ConvertEmptyStringToNull="true" />
		</SelectParameters>
	</asp:SqlDataSource>--%>
			 
	<div style="display:none"><asp:TextBox ID="txtOrderProcessId" runat="server" ></asp:TextBox></div>
							
<asp:Panel ID="pnlList" runat="server" Visible="true">
	
	<div class="pageToolbar hideMe">
		<asp:Label ID="lblTheme" runat="server" CssClass="toolbarText" Text="Theme:" />
		&nbsp;
		<asp:DropDownList Id="ddlThemes" CssClass="dataText" runat="server" AutoPostBack="true" DataSourceID="dsThemes" 
			DataValueField="ThemeId" DataTextField="ThemeName" OnDataBound="ddlThemes_OnDataBound" OnSelectedIndexChanged="ddlThemes_SelectedIndexChanged" ></asp:DropDownList>
	</div>


	<div><asp:Label ID="lblCorpError" runat="server" CssClass="dataText Red" Text=""></asp:Label></div>

	<telerik:RadGrid ID="dgCorporateItemsLists2" runat="server"  OnItemCommand="dgCorporateItemsLists2_ItemCommand" >
		<ClientSettings>
			<Scrolling AllowScroll="true" SaveScrollPosition="true" ScrollHeight="500px" UseStaticHeaders="true" />
			<ClientEvents OnGridCreated="SetGridSize" />
		</ClientSettings>
		<MasterTableView DataKeyNames="Name,OrderProcessId" NoMasterRecordsText="No Corporate Item Lists Found!" AllowSorting="true">
			<Columns>
				<telerik:GridTemplateColumn HeaderText="Name" SortExpression="Name">
					<ItemTemplate>
						<asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="EditCorporateItem"
							Text='<%# Eval("Name") %>' CommandArgument='<%# Eval("OrderProcessId") %>' Width="200px" ForeColor="#1B3E91"  ></asp:LinkButton>
					</ItemTemplate>
					<ItemStyle HorizontalAlign="Left" Width="150px" Wrap="false" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridTemplateColumn>

				<telerik:GridBoundColumn UniqueName="Parent" DataField="Parent" HeaderText="Parent" >
					<ItemStyle HorizontalAlign="Left" Width="150px" Wrap="false" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>

				<telerik:GridBoundColumn UniqueName="ThemeName" DataField="ThemeName" HeaderText="Theme" Display="false">
					<ItemStyle HorizontalAlign="Left" Width="75px" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>

				<telerik:GridTemplateColumn HeaderText="Pending Changes" SortExpression="PendingChanges">
					<ItemTemplate>
						<asp:Label ID="lblPending" runat="server" Text="Yes" Visible='<%# (int.Parse(Eval("PendingChanges").ToString()) == 1) %>'></asp:Label>
					</ItemTemplate>         
					<ItemStyle HorizontalAlign="Left" Width="100px" />
				</telerik:GridTemplateColumn>
				
				<telerik:GridBoundColumn UniqueName="LocationCount" DataField="LocationCount" HeaderText="Revenue Center" >
					<ItemStyle HorizontalAlign="Left" Width="150px" Wrap="false" />
					<HeaderStyle HorizontalAlign="Left" />
				</telerik:GridBoundColumn>

				<telerik:GridTemplateColumn>
					<ItemTemplate>
<%--						<asp:ImageButton ID="lnkDelete" runat="server" CausesValidation="False" CommandName="DeleteCorporateItem"
							AlternateText="Delete" OnClientClick='return confirm("Are you sure you want to delete this Corporate Item List?");'
							CommandArgument='<%# Eval("OrderProcessId") %>'  ImageUrl="~/Images/delete.png"></asp:ImageButton>--%>

						<asp:LinkButton ID="lnkDelete" runat="server" CausesValidation="False" CommandName="DeleteCorporateItem"
							Text='Delete' CommandArgument='<%# Eval("OrderProcessId") %>' ForeColor="#FF3300"  ><img src="../../Images/Delete.png" alt="delete" /></asp:LinkButton>
					</ItemTemplate>
					<ItemStyle HorizontalAlign="Center" Width="40px" />
				</telerik:GridTemplateColumn>
			</Columns>
		</MasterTableView>
	</telerik:RadGrid>
	<div class="editorfooter"><asp:Button ID="btnAddCorporateItems" runat="server"  Text="Add Item List" OnClick="btnAddCorporateItems_Click"  /></div>
</asp:Panel> 

<asp:Panel ID="pnlEdit" runat="server" Visible="false">
	<div class="editorContainer">
		<div class="editorTitle">
			<asp:Label ID="lblTitle" runat="server" Text="Corporate Item List" CssClass="editorTitleText"></asp:Label>
		</div>

		<div class="pageToolbar">
			<div>
				<asp:Label ID="lblName" runat="server" Text="Name:" CssClass="labelText"></asp:Label>
				&nbsp;
				<asp:TextBox ID="txtName" runat="server" CssClass="dataText" MaxLength="100" Columns="50"></asp:TextBox>
				&nbsp;
				<asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
					CssClass="labelText" Display="None" ErrorMessage="Name is Required. Please enter a unique Name."></asp:RequiredFieldValidator>
				<cc1:ValidatorCalloutExtender ID="vceLocationName" runat="server" TargetControlID="rfvName">
				</cc1:ValidatorCalloutExtender>
			</div>

			<div>
				<asp:Label ID="lblEditTheme" runat="server" Text="Theme:" CssClass="labelText"></asp:Label>
				&nbsp;
				<asp:DropDownList ID="ddlEditTheme" runat="server" CssClass="dataText" DataSourceID="dsThemes" Width="200px"
					DataTextField="ThemeName" DataValueField="ThemeId"  AutoPostBack="true" OnSelectedIndexChanged="ddlEditTheme_SelectedIndexChanged">
				</asp:DropDownList>
			</div>

			<div>
				<asp:Label ID="Label12" runat="server" Text="Parent Item List:" CssClass="labelText"></asp:Label>
				&nbsp;
				<asp:DropDownList ID="ddlParent" runat="server" CssClass="dataText" Width="200px"
					DataTextField="Name" DataValueField="OrderProcessId" OnDataBound="dllParent_OnDataBound" >
					<asp:ListItem Text="" Value="" Enabled="true" Selected="True" ></asp:ListItem> 
				</asp:DropDownList>
			</div>
		</div>
	
		<div class="editor">
			<telerik:RadGrid ID="dgLocations2" runat="server" OnItemCommand="dgLocations2_ItemCommand" Width="100%">
				<ClientSettings>
					<Scrolling AllowScroll="true" ScrollHeight="200px" UseStaticHeaders="true" />
				</ClientSettings>
				<MasterTableView  DataKeyNames="OrderProcessId,LocationId" NoMasterRecordsText="No Revenue Centers Found!">
					<Columns>
						<telerik:GridBoundColumn DataField="Name" HeaderText="Revenue Center" >
							<ItemStyle HorizontalAlign="Left" Width="150px" />
							<HeaderStyle HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn DataField="LocationIdentifier" HeaderText="Identifier" >
							<ItemStyle HorizontalAlign="Left" Width="75px" />
							<HeaderStyle HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridTemplateColumn HeaderText="Pending Change" >
							<ItemTemplate>
								<asp:Label ID="lblPending" runat="server" ToolTip='<%# GetChangeToolTipText(Eval("PendingChange")) %>' Text='<%# GetChangeText(Eval("PendingChange")) %>'></asp:Label>
							</ItemTemplate> 
							<ItemStyle HorizontalAlign="Left" Width="75px" />
							<HeaderStyle HorizontalAlign="Left" />
						</telerik:GridTemplateColumn>

						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:ImageButton ID="lnknDelete" runat="server" CausesValidation="false" CommandName="RemoveLocation"
									AlternateText="Delete" CommandArgument='<%# Eval("LocationId") %>' Visible='<%# (Eval("PendingChange") == DBNull.Value) %>'  ImageUrl="~/Images/delete.png"></asp:ImageButton>
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Center" Width="40px" />
						</telerik:GridTemplateColumn>
					</Columns>
				</MasterTableView>
			</telerik:RadGrid>
		</div>

		<div class="clearfix editorfooter">
			<div class="fl">
				<asp:Button ID="btnAddLocation" runat="server" Text="Add Revenue Center" OnClick="btnAddLocation_Click" ></asp:Button>
			</div>
			<div class="fr">
				<asp:Button ID="btnUndoChanges" runat="server" Text="Undo All" OnClientClick='return confirm("This will revert all pending changes to the Revenue Centers.");' OnClick="btnUndoChanges_Click" ></asp:Button>
				<asp:Button ID="btnPublishChanges" runat="server" Text="Publish Changes" OnClick="btnPublishChanges_Click" OnClientClick='return confirmPublish()' ></asp:Button>
				<asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" Text="Save" />&nbsp;
				<asp:Button ID="btnCancel" runat="server" Text="Cancel" CausesValidation="False" OnClick="btnCancel_Click"></asp:Button>
			</div>
		</div>
	</div>
 </asp:Panel> 
 
 <asp:Panel ID="pnlPublishChanges" runat="server" Visible="false" >
	<div class="editorContainer" style="width: 100%">
		<div class="editorTitle"><asp:Label ID="Label1" runat="server" Text="Publish Results" CssClass="editorTitleText"></asp:Label></div>

		<div class="editor" style="width:100%">
            <table class="editor" style="width:100%">
			    <asp:Literal ID="litPublish" runat="server" ></asp:Literal>
            </table>
		</div>

		<div class="clearfix editorfooter">
			<asp:Button ID="btnPublishOK" UseSubmitBehavior="False" runat="server"  Text="OK" CssClass="fr" OnClick="btnPublishOK_Click"  />
		</div>
	</div>
 </asp:Panel>
 
 <asp:Panel ID="pnlPopups" Visible="false" runat="server">
	 <cc1:ModalPopupExtender ID="mpePopup" runat="server" PopupControlID="pnlPopupMenu"
							BackgroundCssClass="modalBackground" OkControlID="btnPopupOK" CancelControlID="btnPopupCancel"
							Drag="true" PopupDragHandleControlID="trPopupTitleBar" >
	</cc1:ModalPopupExtender>
	
	<asp:Panel ID="pnlPopupMenu" runat="server" style="display:none" Width="365px" CssClass="editContainer" BorderStyle="Double" BackColor="#E0E0E0">
		<div class="editorTitle" id="trPopupTitleBar"><asp:Label ID="lblPopupTitle" runat="server" Text="" CssClass="editorTitleText"></asp:Label></div>
		<div class="editor" style="padding-left: 5px;">
			<uc1:RemoveLocation id="removeLocation" Visible="false" runat="server"></uc1:RemoveLocation>       
			<uc1:AddLocation id="addLocation" Visible="false" runat="server"></uc1:AddLocation>                                
		</div>
		<div class="clearfix editorfooter">
			<div class="fr">
				<asp:Button ID="btnPopupOK" UseSubmitBehavior="False" runat="server"  Text="OK" OnClick="btnPopupOK_Click" />
				&nbsp;<asp:Button ID="btnPopupCancel" UseSubmitBehavior="False" runat="server"  Text="Cancel" OnClick="btnPopupCancel_Click"  />
			</div>
		</div>
	</asp:Panel>
 </asp:Panel>
 
 </asp:Content>
 