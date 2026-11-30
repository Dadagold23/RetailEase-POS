<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" CodeBehind="Default.aspx.cs"
	Inherits="NEXTEP.Gateway.Web.VendorManagement.Vendors" Title="Vendors" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="../../WebControls/VendorTermsPrompt.ascx" TagName="VendorTermsPrompt"
	TagPrefix="uc1" %>
<%@ Register Src="../../WebControls/ItemClassPrompt.ascx" TagName="ItemClassPrompt"
	TagPrefix="icp" %>
<asp:Content ContentPlaceHolderID="cph" runat="server">
	<script type="text/javascript" src="../../Scripts/InventoryClassPrompt.js" ></script>

	<asp:Panel ID="tabGrid" Visible="true" runat="server">
		<asp:Panel ID="pnlSearch" runat="server" Visible="true" DefaultButton="btnSearch">
			<div class="pageToolbar">
				<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:" />
				&nbsp;
				<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />
				&nbsp;
				<asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CausesValidation="false" />
			</div>
		</asp:Panel>
		<div class="editor">
		<telerik:RadGrid ID="grdVendors" runat="server" OnNeedDataSource="grdVendors_NeedDataSource"
			Skin="NEXTEP" EnableEmbeddedSkins="false" OnItemDataBound="grdVendors_OnItemDataBound">
			<ClientSettings>
				<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="False"
					ScrollHeight="500px" />
				<ClientEvents OnGridCreated="SetGridSize" />
			</ClientSettings>
			<MasterTableView AutoGenerateColumns="False" DataKeyNames="VendorId" TableLayout="Fixed"
				ClientDataKeyNames="VendorId" NoMasterRecordsText="No Vendors Found!">
				<SortExpressions>
					<telerik:GridSortExpression FieldName="Name" SortOrder="Ascending" />
				</SortExpressions>
				<Columns>
					<telerik:GridBoundColumn HeaderText="" DataField="VendorId" Visible="false">
					</telerik:GridBoundColumn>
					<telerik:GridTemplateColumn HeaderText="Vendor" UniqueName="title">
						<ItemTemplate>
							<asp:LinkButton ToolTip="Edit vendor" ID="lnkVendor" OnClick="EditVendor" runat="server"
								Text='<%# Eval("Name") %>' ForeColor="#1b3e91" CommandArgument='<%# Eval("VendorId")%>'></asp:LinkButton>
						</ItemTemplate>
						<HeaderStyle Width="200px" HorizontalAlign="Left" />
						<ItemStyle Width="200px" HorizontalAlign="Left" />
					</telerik:GridTemplateColumn>
					<telerik:GridBoundColumn DataField="Address" HeaderText="Address">
						<HeaderStyle Width="100px" HorizontalAlign="Left" />
						<ItemStyle Width="100px" HorizontalAlign="Left" />
					</telerik:GridBoundColumn>
					<telerik:GridBoundColumn DataField="City" HeaderText="City">
						<HeaderStyle Width="75px" HorizontalAlign="Left" />
						<ItemStyle Width="75px" HorizontalAlign="Left" />
					</telerik:GridBoundColumn>
					<telerik:GridBoundColumn DataField="State" HeaderText="State">
						<HeaderStyle Width="50px" HorizontalAlign="Left" />
						<ItemStyle Width="50px" HorizontalAlign="Left" />
					</telerik:GridBoundColumn>
					<telerik:GridBoundColumn DataField="PostalCode" HeaderText="Zip">
						<HeaderStyle Width="50px" HorizontalAlign="Left" />
						<ItemStyle Width="50px" HorizontalAlign="Left" />
					</telerik:GridBoundColumn>
					<telerik:GridBoundColumn DataField="Phone" HeaderText="Phone">
						<HeaderStyle Width="75px" HorizontalAlign="Left" />
						<ItemStyle Width="75px" HorizontalAlign="Left" />
					</telerik:GridBoundColumn>
					<telerik:GridTemplateColumn>
						<ItemTemplate>
							<asp:ImageButton ID="btnRemoveVendor" runat="server" ImageUrl="~/Images/delete.png"
								Height="16px" Width="16px" OnClick="RemoveVendor" ToolTip="Remove Vendor" CommandArgument='<%# Eval("VendorId")%>'
								OnClientClick="return confirm('Are you sure you want to delete this vendor?');" />
						</ItemTemplate>
						<HeaderStyle Width="75px" HorizontalAlign="Right" />
						<ItemStyle Width="75px" HorizontalAlign="Right" />
					</telerik:GridTemplateColumn>
				</Columns>
			</MasterTableView>
		</telerik:RadGrid>
		</div>
		<div class="editorfooter">
			<asp:Button ID="btnAddVendor" runat="server" Text="Add Vendor" OnClick="btnAddVendor_Click" />
		</div>
	</asp:Panel>

	<asp:Panel ID="tabDetailsParent" runat="server" Visible="false" Width="100%">
		<div class="row">
			<div class="col-md-12 btn-group" >
				<asp:Button ID="btnDetails" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="DETAILS" OnClick="btnDetails_Click"  />
				<asp:Button ID="btnInventoryClasses" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="INVENTORY CLASSES" OnClick="btnInventoryClasses_Click"  />
			</div>
        </div>
        <div class="row">
			<div class="col-md-12" >
				<div class="editorContainer">
					<div class="editorTitle">
						<asp:Label ID="lblTitle" runat="server" Text="Add/Edit Vendor" CssClass="editorTitleText"></asp:Label>
					</div>
					<div>
						<asp:Label ID="lblError" runat="server" CssClass="dataText Red" Text="&nbsp;"></asp:Label>
						<asp:ValidationSummary ID="valSum" runat="server" DisplayMode="BulletList" CssClass="dataText Red" />
					</div>

					<div class="editor">

						<asp:Panel runat="server" ID="tabDetails" Height="100%" Width="100%">
							<table   class="editor">
								<tr>
									<td>
										<asp:Label ID="lblName" runat="server" Text="Name:" CssClass="labelText"></asp:Label>
									</td>
									<td>
										<asp:TextBox ID="txtName" runat="server" CssClass="dataText" MaxLength="128" Width="220px">
										</asp:TextBox>
										<asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
											CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Name is Required."></asp:RequiredFieldValidator>
									</td>
								</tr>
								<tr>
									<td>
										<asp:Label ID="lblAddress1" runat="server" Text="Address Line 1:" CssClass="labelText"></asp:Label>
									</td>
									<td>
										<asp:TextBox ID="txtAddress1" runat="server" CssClass="dataText" MaxLength="128"></asp:TextBox>
										<asp:RequiredFieldValidator ID="rfvAddress" runat="server" ControlToValidate="txtAddress1"
											CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Address Line 1 is Required."></asp:RequiredFieldValidator>
									</td>
								</tr>
								<tr>
									<td>
										<asp:Label ID="lblAddress2" runat="server" Text="Address Line 2:" CssClass="labelText"></asp:Label>
									</td>
									<td>
										<asp:TextBox ID="txtAddress2" runat="server" CssClass="dataText" MaxLength="128">
										</asp:TextBox>
									</td>
								</tr>
								<tr>
									<td>
										<asp:Label ID="lblCity" runat="server" Text="City:" CssClass="labelText"></asp:Label>
									</td>
									<td>
										<asp:TextBox ID="txtCity" runat="server" CssClass="dataText" MaxLength="50">
										</asp:TextBox>
										<asp:RequiredFieldValidator ID="rfvCity" runat="server" ControlToValidate="txtCity"
											CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="City is Required."></asp:RequiredFieldValidator>
									</td>
								</tr>
								<tr>
									<td>
										<asp:Label ID="lblState" runat="server" Text="State:" CssClass="labelText"></asp:Label>
									</td>
									<td>
										<asp:DropDownList ID="ddlState" runat="server" DataSourceID="StateProvinceDataSource"
											Width="120px" CssClass="dataText" DataTextField="Description" DataValueField="Abbreviation">
										</asp:DropDownList>
										<asp:RequiredFieldValidator ID="rfvState" runat="server" ControlToValidate="ddlState"
											CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="State is Required."></asp:RequiredFieldValidator>
										<asp:SqlDataSource ID="StateProvinceDataSource" runat="server" SelectCommand="SELECT [Abbreviation], [Description], [Sequence] FROM [StateProvince] ORDER BY [Sequence]">
										</asp:SqlDataSource>
									</td>
								</tr>
								<tr>
									<td>
										<asp:Label ID="lblZip" runat="server" Text="Zip:" CssClass="labelText"></asp:Label>
									</td>
									<td>
										<asp:TextBox ID="txtZip" runat="server" CssClass="dataText" MaxLength="10" Columns="10"></asp:TextBox>
										<asp:RequiredFieldValidator ID="rfvZip" runat="server" ControlToValidate="txtZip"
											CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Zip is Required."></asp:RequiredFieldValidator>
									</td>
								</tr>
								<tr>
									<td>
										<asp:Label ID="lblCountry" runat="server" Text="Country:" CssClass="labelText"></asp:Label>
									</td>
									<td>
										<asp:DropDownList ID="ddlCountry" runat="server" CssClass="dataText">
										</asp:DropDownList>
										<asp:RequiredFieldValidator ID="rfvCountry" runat="server" ControlToValidate="ddlCountry"
											CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Country is Required."></asp:RequiredFieldValidator>
									</td>
								</tr>
								<tr>
									<td>
										<asp:Label ID="lblPhone" runat="server" Text="Phone:" CssClass="labelText"></asp:Label>
									</td>
									<td>
										<asp:TextBox ID="txtPhone1" runat="server" CssClass="dataText" MaxLength="3" Columns="25"
											Width="30px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 3, event)"></asp:TextBox>
										<asp:TextBox ID="txtPhone2" runat="server" Columns="25" CssClass="dataText" MaxLength="3"
											Width="30px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 3, event)"></asp:TextBox>
										<asp:TextBox ID="txtPhone3" runat="server" Columns="25" CssClass="dataText" MaxLength="4"
											Width="35px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 4, event)"></asp:TextBox>
										<asp:RequiredFieldValidator ID="rfvPhone" runat="server" ControlToValidate="txtPhone1"
											CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Phone is Required."></asp:RequiredFieldValidator>
									</td>
								</tr>
								<tr>
									<td>
										<asp:Label ID="lblFax" runat="server" Text="Fax:" CssClass="labelText"></asp:Label>
									</td>
									<td>
										<asp:TextBox ID="txtFax1" runat="server" CssClass="dataText" MaxLength="3" Columns="25"
											Width="30px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 3, event)"></asp:TextBox>
										<asp:TextBox ID="txtFax2" runat="server" Columns="25" CssClass="dataText" MaxLength="3"
											Width="30px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 3, event)"></asp:TextBox>
										<asp:TextBox ID="txtFax3" runat="server" Columns="25" CssClass="dataText" MaxLength="4"
											Width="35px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 4, event)"></asp:TextBox>
									</td>
								</tr>

								<tr>
									<td>
										<asp:Label ID="Label1" runat="server" Text="Ordering Email:" CssClass="labelText"></asp:Label>
									</td>
									<td>
										<asp:TextBox ID="email" runat="server" CssClass="dataText"></asp:TextBox>
										<asp:RegularExpressionValidator 
											ValidationExpression="[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?" 
											ControlToValidate="email" ID="emailval" Display="Dynamic" CssClass="labelText" ErrorMessage="Email Not in a Valid Format" runat="server"></asp:RegularExpressionValidator>
									</td>
								</tr>

								<tr>
									<td>
										<asp:Label ID="lblDeliveryDays" runat="server" Text="Delivery Days:" CssClass="labelText"></asp:Label>
									</td>
									<td>
										<asp:CheckBoxList ID="clbDeliveryDays" runat="server" CssClass="labelText" RepeatDirection="Horizontal"
											RepeatLayout="Table">
											<asp:ListItem Text="Sunday" Value="SU"></asp:ListItem>
											<asp:ListItem Text="Monday" Value="MO"></asp:ListItem>
											<asp:ListItem Text="Tuesday" Value="TU"></asp:ListItem>
											<asp:ListItem Text="Wednesday" Value="WE"></asp:ListItem>
											<asp:ListItem Text="Thursday" Value="TH"></asp:ListItem>
											<asp:ListItem Text="Friday" Value="FR"></asp:ListItem>
											<asp:ListItem Text="Saturday" Value="SA"></asp:ListItem>
										</asp:CheckBoxList>
									</td>
								</tr>
								<tr>
									<td colspan="2">
										<uc1:VendorTermsPrompt runat="server" ID="vtpVendor" DisplayText="Default Terms:"
											ShowLabel="true" />
									</td>
								</tr>
							</table>
						</asp:Panel>

						<asp:Panel runat="server" ID="tabInventoryClasses" Height="100%" Width="100%">
							<table   class="editor">
								<tr>
									<td>
										<asp:Label runat="server" ID="lblInventoryClassName" Text="Inventory Class Name"
											CssClass="labelText"></asp:Label>
									</td>
									<td>
										<asp:TextBox runat="server" ID="txtInventoryClassName" CssClass="dataText"></asp:TextBox>
									</td>

						
								</tr>
                                   <tr>
                                        <td>
											
										<asp:Label runat="server" ID="lblInventoryClassProductId" Text="Inventory Class Product Id"
											CssClass="labelText"></asp:Label>
									</td>
									<td>
										<asp:TextBox runat="server" ID="txtInventoryClassProductId" CssClass="dataText"></asp:TextBox>
									</td>
	                            </tr>
								<tr>
									<td colspan="4">
										<icp:ItemClassPrompt runat="server" ID="icpItemClassPrompt" TextColWidth="90" />
									</td>
									<td align="right" colspan="1">
										<asp:Button ID="btnSearchInventoryClasses" runat="server" Text="Search" OnClick="btnSearchInventoryClasses_Click" />
									</td>
								</tr>
								   
								<tr>
									<td style="width: 225px" align="left" colspan="2">
										&nbsp;<asp:Label ID="lblAvailableInventoryClasses" runat="server" Text="Available Inventory Classes"
											CssClass="labelText"></asp:Label>
										<asp:ListBox ID="lbAvailableInventoryClasses" runat="server" Width="260px" Height="350px"
											SelectionMode="Multiple" CssClass="dataText"></asp:ListBox>
									</td>
									<td style="width: 50px" align="left">
										<asp:Button ID="btnAddAll" runat="server" Text=">>" BorderStyle="Solid" BorderWidth="1px"
											Font-Size="8pt" ForeColor="#284775" BackColor="#FFFBFF" BorderColor="#CCCCCC"
											Width="75px" OnClick="btnAddAll_Click" />
										<asp:Button ID="btnAdd" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
											BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt" ForeColor="#284775" Text=">"
											Width="75px" OnClick="btnAdd_Click" />
										<asp:Button ID="btnRemove" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
											BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt" ForeColor="#284775" Text="<"
											Width="75px" OnClick="btnRemove_Click" />
										<asp:Button ID="btnRemoveAll" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
											BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt" ForeColor="#284775" OnClick="btnRemoveAll_Click"
											Text="<<" Width="75px" />
									</td>
									<td style="width: 228px" align="left" colspan="2">
										&nbsp;
										<asp:Label ID="lblSelectedInventoryClasses" runat="server" CssClass="labelText" Text="Selected Inventory Classes"></asp:Label>
										<asp:ListBox ID="lbSelectedInventoryClasses" runat="server" Width="260px" Height="350px"
											SelectionMode="Multiple" CssClass="dataText"></asp:ListBox>
									</td>
								</tr>
							</table>
						</asp:Panel>

					</div>
					<div class="editorfooter clearfix">
						<div class="fr">
							<asp:Button ID="btnSaveVendor" runat="server" Text="OK" OnClick="btnSaveVendor_Click" />&nbsp;
							<asp:Button ID="btnCancelVendor" runat="server" Text="Cancel" OnClick="btnCancelVendor_Click"
								CausesValidation="False" />
						</div>
					</div>
				</div>
			</div>
		</div>

	</asp:Panel>


	<script type="text/javascript">

		_resizeGrid = '<%= grdVendors.ClientID %>';
		_resizeGridOffset = 100;
	</script>
</asp:Content>
