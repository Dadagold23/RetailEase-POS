<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MynextepPage.Master" CodeBehind="CustomerManagement.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerManagement.CustomerManagement" Title="Customers" %>

<%@ Register Src="../../WebControls/LocationSupportLevel.ascx" TagName="LocationSupportLevel" TagPrefix="uc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="~/WebControls/NotificationPrompt.ascx" TagName="NotificationPrompt" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
	<script type="text/javascript" src="../../Scripts/date.js"></script>
	<script type="text/javascript">

		_resizeGrid = '<%= CustomersGrid.ClientID %>';
		_resizeGridOffset = 125;

		resizeGrid2 = '<%= OrdersGrid.ClientID %>';
		_resizeGridOffset2 = 125;

		function ShowMergeForm() {

			var grid = $find("<%=CustomersGrid.ClientID %>");
        	var MasterTable = grid.get_masterTableView();

        	//Make the 'to' merge record, the more recent customer record.
        	if (Date.parse(MasterTable.getCellByColumnUniqueName(MasterTable.get_selectedItems()[0], "CreateDate").innerHTML) >
               Date.parse(MasterTable.getCellByColumnUniqueName(MasterTable.get_selectedItems()[1], "CreateDate").innerHTML)) {
        		var customerId1 = "CustomerId1=" + MasterTable.get_selectedItems()[1].getDataKeyValue("CustomerID");
        		var customerId2 = "&CustomerId2=" + MasterTable.get_selectedItems()[0].getDataKeyValue("CustomerID");
        	}
        	else {
        		var customerId1 = "CustomerId1=" + MasterTable.get_selectedItems()[0].getDataKeyValue("CustomerID");
        		var customerId2 = "&CustomerId2=" + MasterTable.get_selectedItems()[1].getDataKeyValue("CustomerID");
        	}



        	var companiesControl = $('[id$=cdCompanies]');

        	window.radopen("Merge.aspx?" + customerId1 + customerId2, "MergeDialog");

        }

        function OnRowDeselect(Sender, args) {

        	OnRowSelect(Sender, args);
        }

        function OnRowSelect(Sender, args) {

        	var grid = $find("<%=CustomersGrid.ClientID %>");
        	var MasterTable = grid.get_masterTableView();
        	var selectedRows = MasterTable.get_selectedItems();

        	//Enable all buttons except merge if at least one row is selected. 
        	//Enable merge if exactly 2 rows are selected.
        	if (selectedRows.length > 0) {

        		$('[id$=uxDelete]').attr('disabled', '')


        		if (selectedRows.length == 1) {
        			$('[id$=uxEdit]').attr('disabled', '')
        			$('[id$=uxHistory]').attr('disabled', '')

        		}
        		else {
        			$('[id$=uxEdit]').attr('disabled', 'disabled')
        			$('[id$=uxHistory]').attr('disabled', 'disabled')

        		}

        		if (selectedRows.length == 2) {
        			$('[id$=uxMerge]').attr('disabled', '')
        			var btn = document.getElementById("<%=uxMerge.ClientID %>");
				}
				else {
					$('[id$=uxMerge]').attr('disabled', 'disabled')
				}
			}
			else {

				$('[id$=uxMerge]').attr('disabled', 'disabled')
				$('[id$=uxEdit]').attr('disabled', 'disabled')
				$('[id$=uxDelete]').attr('disabled', 'disabled')
				$('[id$=uxHistory]').attr('disabled', 'disabled')

			}
		}

		function refreshGrid(arg) {
			var masterTable = $find("<%= CustomersGrid.ClientID %>").get_masterTableView();
        	masterTable.rebind();
        }

        function ShowHistory() {

        	$('[id$=pnlCustomers]').hide()
        	$('[id$=pnlHistory]').show()
        	$find("<%= OrdersGrid.ClientID %>").rebind();
		}

		function ShowOrderDetails(id, index) {
			var grid = $find("<%= OrdersGrid.ClientID %>");

        	window.radopen("OrderDetails.aspx?OrderId=" + id, null);
        	return false;
        }



	</script>

	<style type="text/css">
		.buttonTop {
			margin: 10px 10px 11px 10px;
		}

		.buttonRight {
			margin: 10px 10px 11px 10px;
		}

		.RadGrid th input {
			margin-top: 0;
			margin-bottom: 0;
			height: 12px;
		}

		.filterLabel {
			color: #fcfcfc;
		}
	</style>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">

	<asp:Panel runat="server" ID="pnlCustomers">
		<div class="pageToolbar">
			<uc1:NotificationPrompt ID="npCustomerManagement" runat="server" />
			<div>
				<asp:Label ID="lblOrderLookup" runat="server" Text="Lookup:" CssClass="toolbarText" />
				&nbsp;
                            <asp:TextBox runat="server" CssClass="dataText" ID="uxSearchText" Width="200px"></asp:TextBox>
				&nbsp;
				<asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click"></asp:Button>
			</div>

			<div>
				<asp:Button runat="server" CssClass="buttonTop" ID="uxEdit" OnClick="uxEdit_Click" Text="Edit" ToolTip="Edit" Enabled="false" />
				<asp:Button runat="server" CssClass="buttonTop" ID="uxMerge" Text="Merge" ToolTip="Merge" Enabled="false" />
				<asp:Button OnClientClick="CustomAction(); return false;" CssClass="buttonTop" runat="server" ID="uxDelete" Text="Delete" ToolTip="Delete" Enabled="false" OnClick="uxDelete_Click" />
				<asp:Button OnClick="uxHistory_Click" CssClass="buttonTop" ID="uxHistory" runat="server" Text="History" ToolTip="History" Enabled="false" />
			</div>
		</div>
		<div class="editor">
			<telerik:RadGrid OnNeedDataSource="CustomersGrid_NeedDataSource"
				ID="CustomersGrid" AllowMultiRowSelection="True" runat="server"
				AllowPaging="True" AllowSorting="false" PageSize="25" AllowAutomaticDeletes="True"
				EnableLinqExpressions="false" OnItemDataBound="CustomersGrid_OnItemDataBound">
				<ClientSettings>
					<Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" ScrollHeight="500px" />
					<ClientEvents OnRowSelected="OnRowSelect" OnRowDeselected="OnRowDeselect" OnGridCreated="SetGridSize" />
					<Selecting AllowRowSelect="true" />
				</ClientSettings>
				<PagerStyle Mode="NextPrev" />
				<MasterTableView AutoGenerateColumns="False" DataKeyNames="CustomerID"
					ClientDataKeyNames="CustomerID">
					<SortExpressions>
						<telerik:GridSortExpression FieldName="LastName" SortOrder="Ascending" />
					</SortExpressions>
					<Columns>
						<telerik:GridClientSelectColumn UniqueName="SelectColumn">
							<HeaderStyle Width="30px" />
						</telerik:GridClientSelectColumn>

						<telerik:GridTemplateColumn HeaderText="Last Name" UniqueName="LastName">
							<ItemTemplate>
								<asp:LinkButton ID="LastNameLink" OnClick="EditCustomer" runat="server" Text='<%# Eval("LastName") %>'></asp:LinkButton>
							</ItemTemplate>
							<HeaderStyle Width="120px" HorizontalAlign="Left" />
							<ItemStyle Width="120px" HorizontalAlign="Left" />
						</telerik:GridTemplateColumn>

						<telerik:GridTemplateColumn HeaderText="First Name" UniqueName="FirstName">
							<ItemTemplate>
								<asp:LinkButton ID="FirstNameLink" OnClick="EditCustomer" runat="server" Text='<%# Eval("FirstName") %>'></asp:LinkButton>
							</ItemTemplate>
							<HeaderStyle Width="120px" HorizontalAlign="Left" />
							<ItemStyle Width="120px" HorizontalAlign="Left" />
						</telerik:GridTemplateColumn>

						<telerik:GridBoundColumn DataField="Address1" HeaderText="Address Line 1" SortExpression="Address1"
							UniqueName="Address1" HeaderStyle-Width="120px">
							<ItemStyle Wrap="False" HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn DataField="Address2" HeaderText="Address Line 2" SortExpression="Address2"
							UniqueName="Address2" HeaderStyle-Width="120px">
							<ItemStyle Wrap="False" HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn DataField="City" HeaderText="City" SortExpression="City"
							UniqueName="City" HeaderStyle-Width="120px">
							<ItemStyle Wrap="False" HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn DataField="State" HeaderText="State" SortExpression="State"
							UniqueName="State" HeaderStyle-Width="120px">
							<ItemStyle Wrap="False" HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn DataField="PostalCode" HeaderText="Zip" SortExpression="Zip"
							UniqueName="Zip" HeaderStyle-Width="120px">
							<ItemStyle Wrap="False" HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn HeaderText="Phone Number" DataField="Phone" SortExpression="Phone"
							UniqueName="Phone" HeaderStyle-Width="120px">
							<ItemStyle Width="120px" HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn DataField="CreateDate" HeaderText="CreateDate" SortExpression="CreateDate"
							UniqueName="CreateDate" HeaderStyle-Width="120px" Display="false">
							<ItemStyle Wrap="False" HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn HeaderText="Last Name" DataField="LastName" SortExpression="LastName"
							UniqueName="LastNameValue" HeaderStyle-Width="120px" Display="false">
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn DataField="FirstName" HeaderText="First Name" SortExpression="FirstName"
							UniqueName="FirstNameValue" HeaderStyle-Width="120px" Display="false">
						</telerik:GridBoundColumn>

					</Columns>
				</MasterTableView>
			</telerik:RadGrid>
		</div>
	</asp:Panel>

	<asp:Panel ID="pnlHistory" runat="server" Visible="false" Width="660px">
		<div class="editorContainer">
			<div class="editorTitle">
				<asp:Label ID="Label1" runat="server" Text="Order History" CssClass="editorTitleText"></asp:Label>
			</div>
		</div>
		<div class="editor">
			<telerik:RadGrid OnNeedDataSource="OrdersGrid_NeedDataSource" GridLines="None" ID="OrdersGrid"
				AllowMultiRowSelection="False" Style="border: 0" runat="server" AllowPaging="True"
				AllowSorting="false" PageSize="20" AllowAutomaticDeletes="False"
				EnableLinqExpressions="false" OnItemCreated="OrdersGrid_ItemCreated" EnableEmbeddedSkins="false"
				Skin="NEXTEP" BackColor="#E9E9E9">
				<ClientSettings>
					<Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" ScrollHeight="500px" />
					<ClientEvents OnGridCreated="SetGridSize" />
				</ClientSettings>
				<MasterTableView AutoGenerateColumns="False" DataKeyNames="OrderId" TableLayout="Fixed"
					ClientDataKeyNames="OrderId">
					<SortExpressions>
						<telerik:GridSortExpression FieldName="FulfillmentDate" SortOrder="Ascending" />
					</SortExpressions>

					<Columns>
						<telerik:GridTemplateColumn UniqueName="TemplateEditColumn" HeaderText="Date">
							<ItemTemplate>
								<asp:HyperLink ID="EditLink" runat="server" Text='<%# string.Format("{0:g}", Eval("FulfillmentDate"))%>' ForeColor="#1b3e91" />
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Left" Width="150px" />
							<HeaderStyle HorizontalAlign="Left" Width="150px" />
						</telerik:GridTemplateColumn>

						<telerik:GridBoundColumn DataField="LocationName" HeaderText="Location" HeaderStyle-Width="120px">
							<ItemStyle Wrap="False" HorizontalAlign="Left" Width="250px" />
							<HeaderStyle Width="250px" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn DataField="OrderNumber" HeaderText="Order #" HeaderStyle-Width="100px">
							<ItemStyle Wrap="False" HorizontalAlign="Left" Width="100px" />
							<HeaderStyle Width="100px" />
						</telerik:GridBoundColumn>

						<telerik:GridBoundColumn DataField="Amount" HeaderText="Amount" HeaderStyle-Width="120px"
							DataFormatString="{0:$###,###.00}">
							<ItemStyle Wrap="False" HorizontalAlign="Right" Width="150px" />
							<HeaderStyle Width="150px" HorizontalAlign="Right" />
						</telerik:GridBoundColumn>
					</Columns>
				</MasterTableView>
				<ClientSettings>
					<Scrolling AllowScroll="True" UseStaticHeaders="true" />
					<Selecting AllowRowSelect="true" />
				</ClientSettings>
			</telerik:RadGrid>
		</div>
		<div class="clearfix editorfooter">
			<div class="fr">
				<asp:Button OnClick="uxReturnToCustomerManagement_Click" ID="uxReturnToCustomerManagement"
					runat="server" Text="Return to Customer Management" ToolTip="Return" Enabled="true" />
			</div>
		</div>
	</asp:Panel>

	<asp:Panel ID="pnlEdit" runat="server" Visible="false">
		<div class="containerArea">
			<div class="editorContainer">
				<div class="editorTitle">
					<asp:Label ID="lblTitle" runat="server" Text="Edit" CssClass="editorTitleText"></asp:Label>
				</div>

				<div>
					<asp:Label ID="lblError" runat="server" CssClass="labelText" Text="&nbsp;" ForeColor="Red"></asp:Label>
				</div>

				<div class="editor">
					<table>
						<tr>
							<td>
								<asp:Label ID="lblFirstName" runat="server" Text="First Name:" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtFirstName" runat="server" CssClass="dataText" MaxLength="50"
									Columns="25"></asp:TextBox>
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblLastName" runat="server" Text="Last Name:" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtLastName" runat="server" CssClass="dataText" MaxLength="50" Columns="25"></asp:TextBox>
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblAddressLine1" runat="server" Text="Address Line 1:" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtAddressLine1" runat="server" CssClass="dataText" MaxLength="128"
									Columns="50"></asp:TextBox>
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblAddressLine2" runat="server" Text="Address Line 2:" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtAddressLine2" runat="server" CssClass="dataText" MaxLength="128"
									Columns="50"></asp:TextBox>
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblCity" runat="server" Text="City:" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtCity" runat="server" CssClass="dataText" MaxLength="50" Columns="25"></asp:TextBox>
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblState" runat="server" Text="State:" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:DropDownList ID="ddlStateProvince" runat="server" DataSourceID="StateProvinceDataSource"
									CssClass="labelText" DataTextField="Description" DataValueField="Abbreviation">
								</asp:DropDownList>
								<asp:SqlDataSource ID="StateProvinceDataSource" runat="server" SelectCommandType="StoredProcedure" SelectCommand="getStateProvinces"></asp:SqlDataSource>
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblPostalCode" runat="server" Text="Postal Code:" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtPostalCode" runat="server" CssClass="dataText" MaxLength="10"
									Columns="10"></asp:TextBox>
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblPhone" runat="server" Text="Phone:" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtPhoneAreaCode" runat="server" CssClass="dataText" MaxLength="3"
									Columns="25" Width="30px"></asp:TextBox>
								<asp:TextBox ID="txtPhonePrefix" runat="server" Columns="25" CssClass="dataText"
									MaxLength="3" Width="30px"></asp:TextBox>
								<asp:TextBox ID="txtPhoneNumber" runat="server" Columns="25" CssClass="dataText"
									MaxLength="4" Width="35px"></asp:TextBox>
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblLockedOut" runat="server" Text="Locked Out:" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:CheckBox ID="chkLockedOut" runat="server" />
							</td>
						</tr>

						<tr>
							<td>
								<asp:Label ID="note1lbl" runat="server" Text="Notes:" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtNotes" runat="server" Columns="40" Rows="6" TextMode="MultiLine" />
							</td>
						</tr>

					</table>
				</div>

				<div class="clearfix editorfooter">
					<div class="fr">
						<asp:Button ID="btnUserSave" runat="server" Text="Save" OnClick="btnUserSave_Click" />
						&nbsp;
						<asp:Button ID="btnUserCancel" runat="server" Text="Cancel"
							OnClick="btnUserCancel_Click" OnClientClick="return confirm('Continue without saving?');"
							CausesValidation="False" />
					</div>
				</div>

			</div>
		</div>
	</asp:Panel>

	<telerik:RadWindowManager ID="RadWindowManager" runat="server" EnableShadow="true"
		VisibleStatusbar="false" Height="475px" Width="800px"
		Behaviors="Close, Move, Pin, Resize" BackColor="#E9E9E9" IconUrl="~/Images/NEXTEPClient16.png">
		<Windows>
			<telerik:RadWindow ID="MergeDialog" runat="server" Title="Merge" Height="290px" NavigateUrl="~/Web/CustomerManagement/Merge.aspx"
				Width="600px" Behaviors="Move, Close" Modal="true" VisibleStatusbar="false"
				BackColor="#E9E9E9" />
		</Windows>
	</telerik:RadWindowManager>

</asp:Content>
