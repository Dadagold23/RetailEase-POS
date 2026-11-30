<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" CodeBehind="Accounts.aspx.cs"
    	Inherits="NEXTEP.Gateway.Web.AccountManagement.Accounts" Title="Accounts" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="../../WebControls/AccountTypePrompt.ascx" TagName="AccountTypePrompt" TagPrefix="uc1" %>
<%@ Register Src="../../WebControls/MultiLocationsPrompt.ascx" TagName="MultiLocationsPrompt" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ContentPlaceHolderID="cph" runat="server">
	
	<asp:Panel ID="tabGrid" Visible="true" runat="server">
		<asp:Panel ID="pnlSearch" runat="server" Visible="true" DefaultButton="btnSearch">
			<div class="pageToolbar">
                  <table>
                      <tr>
                          <td><asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Account #/Name:" /></td>
                          <td><asp:TextBox ID="txtNameSearch"  Width="200px" runat="server" CssClass="toolbarText" /></td>
                          <td><asp:Label ID="Label1" runat="server" CssClass="toolbarText" Text="Type:" /></td>
                          <td><uc1:AccountTypePrompt runat="server" ID="atpSearch" DisplayText="Account Type:" ShowLabel="false" ReadOnly="true" LoadEmptyRow="true" /></td>
                          <td><asp:Label ID="Label3" runat="server" CssClass="toolbarText" Text="Online Profile:" /></td>
                           <td><asp:CheckBox ID="chkHasOnlineProfile" runat="server" CssClass="toolbarText" /></td>
                          
                      </tr>
                       <tr>
                          <td><asp:Label ID="Label4" runat="server" CssClass="toolbarText" Text="Location:" /></td>
                          <td><asp:DropDownList ID="ddlLoc" runat="server" Width="200px" CssClass="dataText" /></td>
                           <td><asp:Label ID="Label2" runat="server" CssClass="toolbarText" Text="Status:" /></td>
                          <td> <asp:DropDownList ID="ddlStatusSearch" Width="160px" runat="server" CssClass="labelText">
                                    <asp:ListItem Text="Active and Locked" Value="-1"></asp:ListItem>
                                    <asp:ListItem Text="Active" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Locked" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="Archived" Value="2"></asp:ListItem>
                                </asp:DropDownList>
                          </td>

                           <td></td>
                          <td><asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" CausesValidation="false" /></td>
                      </tr>
                  </table>
			</div>
		</asp:Panel>
		<div class="editor">
		<telerik:RadGrid ID="grdAccounts" runat="server" OnNeedDataSource="grdAccounts_NeedDataSource"
			Skin="NEXTEP" EnableEmbeddedSkins="false" OnItemDataBound="grdAccounts_ItemDataBound">
			<ClientSettings>
				<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="False"
					ScrollHeight="490px" />
				<ClientEvents OnGridCreated="SetGridSize" />
			</ClientSettings>
			<MasterTableView AutoGenerateColumns="False" DataKeyNames="AccountId" TableLayout="Fixed"
				ClientDataKeyNames="AccountId" NoMasterRecordsText="No Accounts Found!">
				<SortExpressions>
					<telerik:GridSortExpression FieldName="Name" SortOrder="Ascending" />
				</SortExpressions>
				<Columns>
					<telerik:GridBoundColumn HeaderText="" DataField="AccountId" Visible="false">
					</telerik:GridBoundColumn>
					<telerik:GridTemplateColumn HeaderText="Number" UniqueName="title">
						<ItemTemplate>
							<asp:LinkButton ToolTip="Edit" ID="lnkEdit" OnClick="EditAccount" runat="server"
								Text='<%# Eval("Number") %>' ForeColor="#1b3e91" CommandArgument='<%# Eval("AccountId")%>'></asp:LinkButton>
						</ItemTemplate>
						<HeaderStyle Width="100px" HorizontalAlign="Left" />
						<ItemStyle Width="100px" HorizontalAlign="Left" />
					</telerik:GridTemplateColumn>
					<telerik:GridBoundColumn DataField="Name" HeaderText="Name">
						<HeaderStyle Width="150px" HorizontalAlign="Left" />
						<ItemStyle Width="150px" HorizontalAlign="Left" />
					</telerik:GridBoundColumn>
					<telerik:GridBoundColumn DataField="Email" HeaderText="Email">
						<HeaderStyle Width="150px" HorizontalAlign="Left" />
						<ItemStyle Width="150px" HorizontalAlign="Left" />
					</telerik:GridBoundColumn>
					<telerik:GridBoundColumn DataField="Notes" HeaderText="Notes">
						<HeaderStyle Width="150px" HorizontalAlign="Left" />
						<ItemStyle Width="150px" HorizontalAlign="Left" />
					</telerik:GridBoundColumn>
					
                    
                    <telerik:GridTemplateColumn HeaderText="Online Profile">
					<ItemTemplate>
                        <asp:Image ID="imgOO" runat="server" Visible='<%# (Eval("CustomerProfileId") != DBNull.Value) %>' ImageUrl="~/Images/Checked.png" AlternateText="OO" ToolTip="" />
					</ItemTemplate>
					<ItemStyle HorizontalAlign="Center" />
                    <ItemStyle Width="60px" />
					<HeaderStyle Width="60px" />
				</telerik:GridTemplateColumn>

                    
                    <telerik:GridTemplateColumn HeaderText="Active">
					<ItemTemplate>
                        <asp:Image ID="imgStatus" runat="server" Visible='<%# Eval("Status").ToString() == "0" %>' ImageUrl="~/Images/Delete.png" AlternateText="Approving" ToolTip="User received Revenue Center approval requests for all Revenue Centers they are approved for." />
					</ItemTemplate>
					<ItemStyle HorizontalAlign="Center" />
                    <ItemStyle Width="60px" />
					<HeaderStyle Width="60px" />
				</telerik:GridTemplateColumn>

				</Columns>
			</MasterTableView>
		</telerik:RadGrid>
		</div>
		<div class="editorfooter">
			<asp:Button ID="btnAdd" runat="server" Text="Add Account" OnClick="btnAdd_Click"  />
            &nbsp;
            <asp:Button ID="btnImport" runat="server" Text="Import" OnClick="btnImport_Click" />
		</div>
	</asp:Panel>

	<asp:Panel ID="tabDetailsParent" runat="server" Visible="false" >
        <div class="row">
		    <div class="col-sm-12 btn-group" >
        	    <asp:Button ID="btnDetails" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="DETAILS" OnClick="btnDetails_Click" Width="100px" />
				    <asp:Button ID="btnOOPRofile" Visible="false" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="ONLINE PROFILE" 
                        OnClick="btnOOPRofile_Click" Width="120px" />
				    <asp:Button ID="btnOrders" Visible="true" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="RECENT ORDERS" OnClick="btnOrders_Click" Width="120px" />
            </div>
        </div>
        <div class="editorContainer">
        <div class="row" >
			<div class="col-md-12">
                <div class="editorTitle">
				    <asp:Label ID="lblTitle" runat="server" Text="Add/Edit Account" CssClass="editorTitleText"></asp:Label>
                </div>
			</div>
        </div>
        <div class="row">
		    <div class="col-md-12">
			    <asp:Label ID="lblError" runat="server" CssClass="dataText Red" Text="&nbsp;"></asp:Label>
			    <asp:ValidationSummary ID="valSum" runat="server" DisplayMode="BulletList" CssClass="dataText Red" />
		    </div>
        </div>
		<div class="row editor">
					<asp:Panel runat="server" ID="tabDetails" Width="100%" >
                        <div class="col-sm-4">
							<table   class="editor">
							<tr>
								<td>
									<asp:Label ID="lblNum" runat="server" Text="Number:" CssClass="labelText"></asp:Label>
								</td>
								<td>
									<asp:TextBox ID="txtNumber" runat="server" CssClass="dataText" MaxLength="32" Width="180px">
									</asp:TextBox>
									<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtNumber"
										CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Number is Required." EnableClientScript="false"></asp:RequiredFieldValidator>
								</td>
							</tr>
                            <tr>
                                <td><asp:Label ID="lblStatus" runat="server" Text="Status:" CssClass="labelText"></asp:Label></td>
                                <td>
                                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="labelText">
                                        <asp:ListItem Text="Active" Value="0"></asp:ListItem>
                                        <asp:ListItem Text="Locked" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Archived" Value="2"></asp:ListItem>
                                    </asp:DropDownList>
                                </td>
                            </tr>
                            <tr>
                                <td><asp:Label ID="lblType" runat="server" Text="Type:" CssClass="labelText"></asp:Label></td>
                                <td><uc1:AccountTypePrompt runat="server" ID="atpType" DisplayText="Account Type:"
										ShowLabel="false" /></td>
                            </tr>
                            <tr>
								<td>
									<asp:Label ID="lblName" runat="server" Text="Name:" CssClass="labelText"></asp:Label>
								</td>
								<td>
									<asp:TextBox ID="txtName" runat="server" CssClass="dataText" MaxLength="128" Width="180px">
									</asp:TextBox>
									<asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
										CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Name is Required." EnableClientScript="false"></asp:RequiredFieldValidator>
								</td>
							</tr>
                            <tr>
								<td>
									<asp:Label ID="lblEmail" runat="server" Text="Email:" CssClass="labelText"></asp:Label>
								</td>
								<td>
                                    <asp:Label ID="txtEmailLabel" runat="server" Text="" Visible="false" CssClass="labelText"></asp:Label>
									<asp:TextBox ID="txtEmail" runat="server" CssClass="dataText" Width="180px"></asp:TextBox>
									<asp:RegularExpressionValidator  EnableClientScript="false"
										ValidationExpression="[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?" 
										ControlToValidate="txtEmail" ID="emailval" Display="Dynamic" CssClass="labelText" ErrorMessage="Email Not in a Valid Format" runat="server"></asp:RegularExpressionValidator>
								</td>
							</tr>

                            <tr>
								<td>
									<asp:Label ID="lblPin" runat="server" Text="Pin:" CssClass="labelText"></asp:Label>
								</td>
								<td>
									<asp:TextBox ID="txtPin" runat="server" CssClass="dataText" MaxLength="32" Width="180px"></asp:TextBox>
								</td>
							</tr>

							<tr>
								<td style="vertical-align:top"> 
									<asp:Label ID="lblNotes" runat="server" Text="Notes:" CssClass="labelText"></asp:Label>
								</td>
								<td style="vertical-align:top"> 
									<asp:TextBox ID="txtNotes" runat="server" CssClass="dataText" MaxLength="512" Width="180px" TextMode="MultiLine" Height="50px"></asp:TextBox>
								</td>
							</tr>
						</table>
                        </div>
                        <div class="col-sm-8" style="vertical-align:top">
                                <uc1:MultiLocationsPrompt ID="mlpLocs" runat="server" />
                        </div>
					</asp:Panel>

					<asp:Panel runat="server" ID="tabOnline" Height="100%" Width="650px"  HorizontalAlign="Center" CssClass="col-md-12">
                        <asp:Panel ID="pnlNoOO" runat="server">
                            <asp:Label ID="lblNoOONew" runat="server" Text="No online profile exists for this account. Click “Create Online Profile” below to create an online profile.

        Online ordering will allow for payments to this account using the online profile. 

        Email and Pin are required." CssClass="labelText"></asp:Label>
                            <asp:Label ID="lblNoOOOff" Visible="false" runat="server" Text="An online profile exists for this account but is disabled. Click “Create Online Profile” below to enable the online profile.

        Online ordering will allow for payments to this account using the online profile. 

        Email and Pin are required." CssClass="labelText"></asp:Label>
							<br />
                            <br />
                            <br />
                            <asp:Button ID="btnCreateOO" runat="server" Text="Create Online Profile" OnClick="btnCreateOO_Click" OnClientClick="ShowLoading('Creating link to online ordering, Please Wait.', 0, this);"/>
                        </asp:Panel>
                        <asp:Panel ID="pnlYesOO" runat="server" Visible="false">
                                <asp:Label ID="Label6" runat="server" Text="This account is tied to an online profile. Click “Remove” below to disable the online profile for this account. The account will remain active but can no longer be used from online ordering."
                                    CssClass="labelText"></asp:Label>
							<br />
                            <br />
                            <br />
                            <asp:Button ID="btnRemoveOO" runat="server" Text="Remove Online Profile" OnClick="btnRemoveOO_Click" OnClientClick="return confirm('remove online account link?')" />
                        </asp:Panel>
                            
					</asp:Panel>

                    <asp:Panel runat="server" ID="tabOrders" Height="100%" >
                        <div class="col-sm-7">
                            <asp:Label ID="Label7" runat="server" Text="Start Date" CssClass="toolbarText"></asp:Label>&nbsp;
                            <telerik:RadDatePicker  style="display: inline-block;" Width="120px" ID="txtStart" runat="server"></telerik:RadDatePicker>
                            <br />
                            <asp:Label ID="Label8" runat="server" Text="End Date" CssClass="toolbarText"></asp:Label>&nbsp;
                            <telerik:RadDatePicker style="display: inline-block;" Width="120px" ID="txtEnd" runat="server"></telerik:RadDatePicker>
                            <asp:Button id="btnSearchOrders" runat="server" Text="Search"  OnClick="btnSearchOrders_Click"></asp:Button>
                        
                            	<telerik:RadGrid ID="grdOrders" runat="server" OnNeedDataSource="grdOrders_NeedDataSource"
                                OnItemCommand="grdOrders_ItemCommand"
                            PageSize="100" Height="250px" Width="100%" > 
                            <ClientSettings AllowRowsDragDrop="true" >
                                <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="200px" />
                            </ClientSettings>
               
                            <MasterTableView AutoGenerateColumns="False" DataKeyNames="OrderId" TableLayout="Fixed"  ClientDataKeyNames="OrderId"
                                    NoMasterRecordsText="No Orders Found!" AllowSorting="true" >
                                    <Columns>
                                        <telerik:GridTemplateColumn HeaderText="Order ID" UniqueName="OrderId"  >
                                            <ItemStyle Width="50px" HorizontalAlign="Center" VerticalAlign="Middle" />
                                            <HeaderStyle Width="50px" HorizontalAlign="Center" />
                                            <ItemTemplate>
                                                <asp:LinkButton runat="server" ID="lnkOrderId" Text='<%# Eval("LocationOrderId") %>' CommandName="SelectOrder" CommandArgument='<%# Eval("OrderId") %>'  />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>
                            
                                            <telerik:GridBoundColumn DataField="FulfillmentDate"  HeaderText="Date"  DataFormatString="{0:MM/dd/yyyy hh:mm tt}" HtmlEncode="False">
                                            <ItemStyle Width="130px" HorizontalAlign="Left" />
                                            <HeaderStyle Width="130px" HorizontalAlign="Left" />
                                        </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn DataField="LocationName" HeaderText="Revenue Center" SortExpression="LocationName">
                                            <ItemStyle Width="100px" HorizontalAlign="Left" />
                                            <HeaderStyle Width="100px" HorizontalAlign="Left" />
                                        </telerik:GridBoundColumn>

                                            <telerik:GridBoundColumn DataField="Amount" HeaderText="Amount" SortExpression="Amount" DataFormatString="{0:C}" HtmlEncode="False">
                                            <ItemStyle Width="60px" HorizontalAlign="Right"  Wrap="false" />
                                            <HeaderStyle Width="60px" HorizontalAlign="Right" Wrap="false" />
                                            </telerik:GridBoundColumn>
                                    </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                        </div>
                        <div class="col-sm-5" >
                        <div id="divReceiptText" runat="server" width="100%"
                            style="OVERFLOW:auto; HEIGHT:300px; background-color: White; border: solid 1px #000; font-family: Lucida Console; font-size: 9pt" />
                        </div>
					</asp:Panel>

		</div>
		<div class="row" >
            <div class="col-md-12">
                <br />
			    <asp:Button ID="btnSave" runat="server" Text="OK" OnClick="btnSave_Click" OnClientClick="ShowLoading('Saving and Publishing account, Please Wait.', 100, this);" />&nbsp;
			    <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click"
				    CausesValidation="False" />
            </div>
		</div>
            </div>
	</asp:Panel>


	<script type="text/javascript">

		_resizeGrid = '<%= grdAccounts.ClientID %>';
		_resizeGridOffset = 140;
	</script>
</asp:Content>
