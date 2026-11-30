<%@ Page Title="Inventory Classes" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true"
    CodeBehind="InventoryClasses.aspx.cs" Inherits="NEXTEP.Gateway.Web.InventoryManagement.InventoryClasses" %>

<%@ Register Src="../../WebControls/InventoryClassAreaPrompt.ascx" TagName="InventoryClassAreaPrompt"
    TagPrefix="icap" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <script type="text/javascript">

        _resizeGrid = '<%= rgInventoryClasses.ClientID %>';
        _resizeGridOffset = 125;

        _ph_offset = 20;
        _ph_SetMainContent = true;

    </script>

	<script type="text/javascript">
	    _resizeGrid = '<%= rgInventoryClasses.ClientID %>';
	    _resizeGridOffset = 125;
	</script>

	<asp:Panel ID="pnlList" runat="server" Visible="true" DefaultButton="btnSearch">
		<div class="pageToolbar">
			<div>
				<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:" />
				&nbsp;
				<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />
				&nbsp;
				<asp:CheckBox ID="chkIncludeInactive" runat="server" CssClass="toolbarText" Text="Include Inactive" />
				&nbsp;
                                <asp:Button ID="btnSearch" runat="server"  Text="Search"
					OnClick="btnSearch_Click" CausesValidation="false" />
			</div>
			<div>
				<asp:Label ID="lblPageError" runat="server" CssClass="dataText Red"></asp:Label>
			</div>
		</div>

		<div class="editor">
			<telerik:RadGrid ID="rgInventoryClasses" runat="server" AllowSorting="true" OnNeedDataSource="rgInventoryClasses_NeedDataSource" OnItemCommand="rgInventoryClasses_ItemCommand">
				<ClientSettings>
					<Scrolling AllowScroll="true" SaveScrollPosition="true" ScrollHeight="500px" UseStaticHeaders="true" />
					<ClientEvents OnGridCreated="SetGridSize" />
				</ClientSettings>
				<MasterTableView NoMasterRecordsText="No Inventory Classes Found!" AllowSorting="false" DataKeyNames="InventoryClassId">
                <Columns>
						<telerik:GridTemplateColumn HeaderText="Name">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkSelect" runat="server" CausesValidation="false" CommandName="ShowEd"
                                Text='<%# Eval("Name") %>' CommandArgument='<%# Eval("InventoryClassId")%>'></asp:LinkButton>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Left" Width="200px" />
                        <HeaderStyle HorizontalAlign="Left" />
						</telerik:GridTemplateColumn>

						<telerik:GridBoundColumn DataField="ProductId" HeaderText="ID / Barcode" AllowSorting="false" SortExpression="ProductId">
                            <ItemStyle HorizontalAlign="Left" Width="200px" />
                            <HeaderStyle HorizontalAlign="Left" />
						</telerik:GridBoundColumn>

						<telerik:GridTemplateColumn>
                        <ItemTemplate>
								<asp:ImageButton ID="lnkDelete" runat="server" CausesValidation="false" CommandName="Remove"
                                OnClientClick="return confirm('Are you sure you want to remove this inventory class?');"
									AlternateText="Remove" Visible="<%# HasFullInventoryClassRights %>" CommandArgument='<%# Eval("InventoryClassId")%>' ImageUrl="~/Images/delete.png"></asp:ImageButton>
                        </ItemTemplate>
							<ItemStyle HorizontalAlign="Right" Width="60px" />
							<HeaderStyle HorizontalAlign="Right" />
						</telerik:GridTemplateColumn>
                </Columns>
				</MasterTableView> 
			</telerik:RadGrid>
		</div>
		<div class="editorfooter">
			<asp:Button ID="btnAddInventoryClass" runat="server"  Text="Add Inventory Class"
					OnClick="btnAddInventoryClass_Click" CausesValidation="false" />
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlEditParent" runat="server" Visible="false" CssClass="row">
		<div class="col-sm-12" >
            <div class="btn-group" role="group">
                <asp:Button ID="btnDetail" runat="server" SkinID="tabButtonSkin" CssClass="btn"
				    Text="DETAIL" OnClick="btnDetail_Click" />

                <asp:Button ID="btnAlternateIds" runat="server" CssClass="btn" SkinID="tabButtonSkin"
			    Text="ALTERNATES" OnClick="btnAlternates_Click" />

                <asp:Button ID="btnHistory" runat="server" SkinID="tabButtonSkin" CssClass="btn" 
                    OnClientClick="ShowLoading('Loading history...', 200, this);"
							    Text="HISTORY" OnClick="btnHistory_Click" />
            </div>
		</div>
                
		<div class="col-sm-12" >
            <div class="editorContainer">
                <table style="width: 100%">
                    <tr class="editorTitle">
                        <td>
                            <asp:Label ID="lblTitle" runat="server" Text="Inventory Class Master Details" CssClass="editorTitleText"></asp:Label>
                        </td>
                    </tr>
                </table>
                <asp:Panel ID="tabAlternates" runat="server">
                    <table class="" width="100%">
                        <tr>
                            <td style="width: 100%" align="left">
                                &nbsp;
                                <asp:Label ID="Label7" runat="server" Text="Value:" CssClass="labelText" />
                                &nbsp;
                                <asp:TextBox ID="txtAlternateValue" runat="server" CssClass="dataText" MaxLength="100"
                                    Rows="1" Columns="25"></asp:TextBox>
                                &nbsp;
                                <asp:Label ID="Label8" runat="server" Text="Description:" CssClass="labelText" />
                                &nbsp;
                                <asp:TextBox ID="txtAlternateDescription" runat="server" CssClass="dataText" MaxLength="200"
                                    Rows="1" Columns="25" Width="200px"></asp:TextBox>
                                &nbsp;
							<asp:Button ID="btnAdd" Text="Add Alternate"
                                    runat="server" OnClick="btnAdd_Click" Visible="<%# HasFullInventoryClassRights %>" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                &nbsp;
                            </td>
                        </tr>
                    </table>

                    <telerik:RadGrid ID="AlternatesGrid" runat="server" OnNeedDataSource="AlternatesGrid_NeedDataSource" OnPreRender="AlternatesGrid_PreRender"
					AllowPaging="true" AllowSorting="false" OnDeleteCommand="AlternatesGrid_DeleteCommand"
                        OnInsertCommand="AlternatesGrid_InsertCommand" AllowFilteringByColumn="false"
                        OnUpdateCommand="AlternatesGrid_UpdateCommand" GridLines="Horizontal" OnCancelCommand="AlternatesGrid_CancelCommand"
                        EnableEmbeddedSkins="false" Skin="NEXTEP">
						
                        <MasterTableView CommandItemDisplay="None" CommandItemSettings-ShowAddNewRecordButton="false"
                            AutoGenerateColumns="false" DataKeyNames="InventoryClassAlternateId" BorderStyle="None"
                            InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms">
                            <Columns>
                                <telerik:GridBoundColumn DataField="InventoryClassAlternateId" ReadOnly="true" Visible="false">
                                </telerik:GridBoundColumn>

                                <telerik:GridBoundColumn DataField="InventoryClassAlternateValue" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-Width="125px" HeaderText="Value" UniqueName="InventoryClassAlternateValue" />

                                <telerik:GridBoundColumn DataField="InventoryClassAlternateDescription" ItemStyle-Width="200px"
                                    ItemStyle-HorizontalAlign="Left" HeaderText="Description" UniqueName="InventoryClassAlternateDescription" />

                                <telerik:GridEditCommandColumn UniqueName="editCol" ButtonType="LinkButton" ItemStyle-Width="20px" />

                                <telerik:GridButtonColumn UniqueName="deleteCol" ItemStyle-Width="20px" ConfirmText="Delete this alternate value?"
								ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton"  ImageUrl="~/Images/delete.png" CommandName="Delete"
								Text="Delete" ConfirmDialogHeight="100px" ConfirmDialogWidth="220px" ItemStyle-HorizontalAlign="Right" />
                            </Columns>

                            <EditFormSettings EditFormType="Template">
                                <EditColumn UniqueName="InventoryClassAlternateId">
                                </EditColumn>
                                <FormTemplate>
                                    <table style="background-color: #E9E9E9">
                                        <tr>
                                            <td>
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="width: 700px" align="left">
                                                &nbsp;
                                                <asp:Label ID="Label7" runat="server" Text="Value:" CssClass="labelText" />
                                                &nbsp;
                                                <asp:TextBox ID="txtAlternateValue" runat="server" CssClass="dataText" MaxLength="100"
                                                    Rows="1" Columns="25" Text='<%# Bind( "InventoryClassAlternateValue") %>'></asp:TextBox>
                                                &nbsp;
                                                <asp:Label ID="Label8" runat="server" Text="Description:" CssClass="labelText" />
                                                &nbsp;
                                                <asp:TextBox ID="txtAlternateDescription" runat="server" CssClass="dataText" MaxLength="200"
                                                    Rows="1" Width="200px" Columns="25" Text='<%# Bind( "InventoryClassAlternateDescription") %>'></asp:TextBox>
                                                &nbsp;
                                                <asp:Button ID="btnUpdate" CommandName="Update" Width="90px" Visible="<%# HasFullInventoryClassRights %>"
                                                    Text="Update" runat="server" />
                                                <asp:Button ID="btnCancel" CommandName="Cancel" Width="90px" 
                                                    Text="Cancel" runat="server" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                &nbsp;
                                            </td>
                                        </tr>
                                    </table>
                                </FormTemplate>
                            </EditFormSettings>
                        </MasterTableView>
                    </telerik:RadGrid>
                </asp:Panel>

                <asp:Panel ID="tabDetails" runat="server">
                    <table style="width: 100%">
                        <tr>
                            <td class="emptySeperator">
                                <asp:Label ID="lblError" runat="server" CssClass="dataText Red" Text="&nbsp;"></asp:Label>
                                <asp:ValidationSummary ID="valSum" runat="server" DisplayMode="BulletList" CssClass="dataText Red" />
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: left">
                                <table   class="editor">
                                    <tr>
                                        <td style="width:100px">
                                            <asp:Label ID="lblProductId" runat="server" Text="ID/Barcode" CssClass="labelText"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtProductId" runat="server" CssClass="dataText" Width="240px"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvProductId" runat="server" ControlToValidate="txtProductId"
                                                CssClass="labelText" Display="Dynamic" ErrorMessage="ID/Barcode is Required."
                                                Text="*">
                                            </asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblName" runat="server" CssClass="labelText" Text="Name"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtName" runat="server" CssClass="dataText" Width="240px"></asp:TextBox>
                                            <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
                                                CssClass="labelText" Display="Dynamic" ErrorMessage="Name is Required." Text="*">
                                            </asp:RequiredFieldValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblReceiveUnit" runat="server" CssClass="labelText" Text="Receive Unit"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:DropDownList ID="ddlReceiveUnit" runat="server" AutoPostBack="True" CssClass="dataText"
                                                OnSelectedIndexChanged="ddlReceiveUnit_SelectedIndexChanged" DataTextField="Name"
                                                DataValueField="InventoryUnitId" Width="120px">
                                            </asp:DropDownList>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblSubUnit" runat="server" CssClass="labelText" Text="Sub Unit"></asp:Label>
                                        </td>
                                        <td>
                                            <table  >
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="ddlSubUnit" runat="server" AutoPostBack="True" CssClass="dataText"
                                                            OnSelectedIndexChanged="ddlSubUnit_SelectedIndexChanged" AppendDataBoundItems="true"
                                                            DataTextField="Name" DataValueField="InventoryUnitId" Width="120px">
                                                            <asp:ListItem Text="" Value="0"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td style="padding-left: 20px; width: 120px">
                                                        <asp:Label ID="lblSubRatio" runat="server" CssClass="labelText"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <span onkeypress="return NumbersAndDecimalOnly(event);">
                                                                        <asp:TextBox ID="txtSubRatio" runat="server" CssClass="dataTextNumber" Width="50px">
                                                                        </asp:TextBox></span>
                                                                </td>
                                                                <td>
                                                                    <asp:CustomValidator ID="cvrSubRatio" runat="server" ControlToValidate="txtSubRatio"
                                                                        ValidateEmptyText="true" OnServerValidate="cvrSubRatio_ServerValidate" CssClass="dataText Red"
                                                                        Display="Dynamic" Text="*">
                                                                    </asp:CustomValidator>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblUseUnit" runat="server" CssClass="labelText" Text="Use Unit"></asp:Label>
                                        </td>
                                        <td>
                                            <table  >
                                                <tr>
                                                    <td>
                                                        <asp:DropDownList ID="ddlUseUnit" runat="server" AutoPostBack="True" CssClass="dataText"
                                                            OnSelectedIndexChanged="ddlUseUnit_SelectedIndexChanged" AppendDataBoundItems="true"
                                                            DataTextField="Name" DataValueField="InventoryUnitId" Width="120px">
                                                            <asp:ListItem Text="" Value="0"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                    <td style="padding-left: 20px; width: 120px">
                                                        <asp:Label ID="lblUseRatio" runat="server" CssClass="labelText"></asp:Label>
                                                    </td>
                                                    <td>
                                                        <table>
                                                            <tr>
                                                                <td>
                                                                    <span onkeypress="return NumbersAndDecimalOnly(event);">
                                                                        <asp:TextBox ID="txtUseRatio" runat="server" CssClass="dataTextNumber" Width="50px">
                                                                        </asp:TextBox></span>
                                                                </td>
                                                                <td>
                                                                    <asp:CustomValidator ID="cvrUseRatio" runat="server" ControlToValidate="txtUseRatio"
                                                                        ValidateEmptyText="true" OnServerValidate="cvrUseRatio_ServerValidate" CssClass="dataText Red"
                                                                        Display="Dynamic" Text="*">
                                                                    </asp:CustomValidator>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblShrinkageFactor" runat="server" Text="Shrinkage Factor" CssClass="labelText"></asp:Label>
                                        </td>
                                        <td>
                                            <span onkeypress="return DecimalOnly(event);">
                                                <asp:TextBox ID="txtShrinkageFactor" runat="server" CssClass="dataTextNumber" Width="50px">
                                                </asp:TextBox></span>
                                            <asp:Label ID="lblShrinkagePercent" runat="server" CssClass="labelText">%</asp:Label>
                                        </td>
                                    </tr>
                                       
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblIsActive" runat="server" Text="Active" CssClass="labelText"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkIsActive" runat="server"></asp:CheckBox>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr class="editorTitle" style="padding-top:10px; padding-bottom:10px">
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="Revenue Center Inventory Settings" CssClass="editorTitleText"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td style="text-align: left">
                                <table   class="editor">
                                    <tr id="trCheckOverride" runat="server" visible="false">
                                        <td>     
                                            <asp:Label ID="Label4" runat="server" Text="Override Units" CssClass="labelText"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:CheckBox ID="chkOverrideRatios" runat="server" CssClass="toolbarText" Text="" AutoPostBack="true" OnCheckedChanged="chkOverrideRatios_CheckedChanged" />
                                        </td>
                                    </tr>
                                    <tr id="trSubRatio" runat="server" visible="false">
                                            <td style="width:100px">
                                            <asp:Label ID="lblSubRatioOverride" runat="server" Text="Sub Ratio Override" CssClass="labelText"></asp:Label>
                                        </td>
                                        <td>
                                            <span onkeypress="return NumbersAndDecimalOnly(event);">
                                                <asp:TextBox ID="txtSubRatioOverride" runat="server" CssClass="dataTextNumber" Width="50px">
                                                </asp:TextBox></span>
                                            <asp:CustomValidator ID="cvrSubRatioOverride" runat="server" ControlToValidate="txtSubRatioOverride"
                                                ValidateEmptyText="true" OnServerValidate="cvrSubRatioOverride_ServerValidate" CssClass="dataText Red"
                                                Display="Dynamic" Text="*">
                                            </asp:CustomValidator>
                                        </td>
                                    </tr>
                                        <tr id="trUseRatio" runat="server" visible="false">
                                            <td style="width:100px">
                                            <asp:Label ID="lblUseRatioOverride" runat="server" Text="Use Ratio Override" CssClass="labelText"></asp:Label>
                                        </td>
                                        <td>
                                            <span onkeypress="return NumbersAndDecimalOnly(event);">
                                                <asp:TextBox ID="txtUseRatioOverride" runat="server" CssClass="dataTextNumber" Width="50px">
                                                </asp:TextBox></span>
                                                                    
                                            <asp:CustomValidator ID="cvrUseRatioOverride" runat="server" ControlToValidate="txtUseRatioOverride"
                                                ValidateEmptyText="true" OnServerValidate="cvrUseRatioOverride_ServerValidate" CssClass="dataText Red"
                                                Display="Dynamic" Text="*">
                                            </asp:CustomValidator>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width:100px">
                                            <asp:Label ID="lblOrderThreshold" runat="server" Text="Order Threshold" CssClass="labelText"></asp:Label>
                                        </td>
                                        <td>
                                            <span onkeypress="return NumbersAndDecimalOnly(event);">
                                                <asp:TextBox ID="txtOrderThreshold" runat="server" CssClass="dataTextNumber" Width="50px"></asp:TextBox></span>&nbsp
                                            <asp:Label ID="lblThresoldUnit" runat="server" CssClass="labelText"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <icap:InventoryClassAreaPrompt ID="icap" runat="server" TextColWidth="113"></icap:InventoryClassAreaPrompt>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblQtyTitle" runat="server" Text="Estimated Quantity" CssClass="labelText"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblQtyValue" runat="server" Text="" CssClass="labelText"></asp:Label>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblReservedQtyTitle" runat="server" Text="Reserved Quantity" CssClass="labelText"></asp:Label>
                                        </td>
                                        <td>
                                            <asp:Label ID="lblReservedQtyValue" runat="server" Text="" CssClass="labelText"></asp:Label>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td align="right">
                                <asp:Button ID="btnSaveInventoryClass" runat="server" Text="OK"  OnClick="btnSaveInventoryClass_Click">
							</asp:Button>
							&nbsp;
                                <asp:Button ID="btnCancelInventoryClass" runat="server" Text="Cancel"  OnClick="btnCancelInventoryClass_Click"
                                    CausesValidation="False"></asp:Button>
                            </td>
                        </tr>
                    </table>
                </asp:Panel>

                <asp:Panel ID="tabHistory" runat="server">
                        <table width="100%">
                            <tr>
                                <td>
                                    <asp:Label ID="Label3" runat="server" Text="Start Date" CssClass="toolbarText"></asp:Label>
                                    <telerik:RadDatePicker  style="display: inline-block;" Width="120px" ID="txtStart" runat="server"></telerik:RadDatePicker>
                                    &nbsp;
                                    <asp:Label ID="Label5" runat="server" Text="End Date" CssClass="toolbarText"></asp:Label>
                                    <telerik:RadDatePicker style="display: inline-block;" Width="120px" ID="txtEnd" runat="server"></telerik:RadDatePicker>
                                    &nbsp;
                                    <asp:Button id="btnSearchHistory" runat="server" Text="Search" 
                                        OnClientClick="ShowLoading('Loading history...', 200, this);"
							                OnClick="btnSearchHistory_Click"></asp:Button>
                        
                                </td>
                            </tr>
                        </table>
                                   
					<telerik:RadGrid ID="grdHistory" runat="server" OnNeedDataSource="grdHistory_NeedDataSource"
                        OnItemCommand="grdHistory_ItemCommand"
                        PageSize="100" Height="400px" Width="100%" > 
                        <ClientSettings AllowRowsDragDrop="true" >
                            <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="200px" />
                        </ClientSettings>
               
                        <MasterTableView AutoGenerateColumns="False" DataKeyNames="InventoryTransactionId" TableLayout="Fixed"  ClientDataKeyNames="InventoryTransactionId"
                                NoMasterRecordsText="No History Found!" AllowSorting="false" >
                                <Columns>
                                    <telerik:GridBoundColumn DataField="LogDateTime"  HeaderText="Date"  DataFormatString="{0:MM/dd/yyyy hh:mm tt}" HtmlEncode="False">
                                        <ItemStyle Width="130px" HorizontalAlign="Left" />
                                        <HeaderStyle Width="130px" HorizontalAlign="Left" />
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="ActionName" HeaderText="Action" SortExpression="ActionName">
                                        <ItemStyle Width="60px" HorizontalAlign="Left" />
                                        <HeaderStyle Width="60px" HorizontalAlign="Left" />
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn UniqueName="RecQuantity" DataField="RecQuantity" HeaderText="Quantity" SortExpression="Quantity" 
                                        DataFormatString="{0:0.0000}" 
                                        HtmlEncode="False">
                                        <ItemStyle Width="75px" HorizontalAlign="Right"  Wrap="true" />
                                        <HeaderStyle Width="75px" HorizontalAlign="Right" Wrap="false" />
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="QuantityBalance" HeaderText="Quantity<br/>Balance" SortExpression="Quantity" 
                                        DataFormatString="{0:0.0000}" 
                                        HtmlEncode="False">
                                        <ItemStyle Width="75px" HorizontalAlign="Right"  Wrap="false" />
                                        <HeaderStyle Width="75px" HorizontalAlign="Right" Wrap="true" />
                                    </telerik:GridBoundColumn>
                                        

                                    <telerik:GridBoundColumn DataField="BalanceDifference" HeaderText="Cost<br/>Difference" SortExpression="BalanceDifference" 
                                        DataFormatString="{0:C}" 
                                        HtmlEncode="False">
                                        <ItemStyle Width="75px" HorizontalAlign="Right"  Wrap="false" />
                                        <HeaderStyle Width="75px" HorizontalAlign="Right" Wrap="true" />
                                    </telerik:GridBoundColumn>


                                    <telerik:GridBoundColumn DataField="RunningBalance"  HeaderText="Inventory<br/>Total Cost" SortExpression="Cost" 
                                        DataFormatString="{0:C}" 
                                        HtmlEncode="False">
                                        <ItemStyle Width="75px" HorizontalAlign="Right"  Wrap="false" />
                                        <HeaderStyle Width="75px" HorizontalAlign="Right" Wrap="true" />
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="AverageUnitCost"  HeaderText="Average<br/>Unit Cost" SortExpression="Cost" 
                                        DataFormatString="{0:C}" 
                                        HtmlEncode="False">
                                        <ItemStyle Width="75px" HorizontalAlign="Right"  Wrap="false" />
                                        <HeaderStyle Width="75px" HorizontalAlign="Right" Wrap="true" />
                                    </telerik:GridBoundColumn>

                                        
                                    <telerik:GridBoundColumn DataField="UserName" HeaderText="User" SortExpression="UserName">
                                        <ItemStyle Width="175px" HorizontalAlign="Left" />
                                        <HeaderStyle Width="175px" HorizontalAlign="Left" />
                                    </telerik:GridBoundColumn>

                                </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </asp:Panel>
            </div>
		</div>
    </asp:Panel>
    
</asp:Content>

<asp:Content ID="Content3" runat="server" contentplaceholderid="head">
    <style type="text/css">
        .auto-style1
        {
            height: 23px;
        }
    </style>
</asp:Content>                                          