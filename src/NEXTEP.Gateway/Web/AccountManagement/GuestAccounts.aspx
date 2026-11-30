<%@ Page Title="Guest Accounts" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="GuestAccounts.aspx.cs" Inherits="NEXTEP.Gateway.Web.AccountManagement.GuestAccounts" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="GuestAccountTypePrompt.ascx" TagName="GuestAccountTypePrompt" TagPrefix="uc1" %>
<%@ Register Src="../../WebControls/MultiLocationsPrompt.ascx" TagName="MultiLocationsPrompt" TagPrefix="uc1" %>
<%@ Register Src="GuestAccountAssociatedTypePrompt.ascx" TagName="GuestAccountAssociatedTypePrompt" TagPrefix="uc1" %>
<%@ Register Src="GuestAccountRegistrationPrompt.ascx" TagName="GuestAccountRegistrationPrompt" TagPrefix="uc1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphu" runat="server">
</asp:Content>
<asp:Content ContentPlaceHolderID="cph" runat="server">
    
<script type="text/javascript">

    function reloadAccountGrid() {
        var masterTable = $find("<%= grdLocal.ClientID %>").get_masterTableView();
        masterTable.rebind();
    }

    function ga_associated_type_newCat() {
        ga_associated_type_HideCombos();
        radprompt('Enter New Associated ID Type:', ga_associated_type_newCatCallBack, 330, 160, null, 'New Associated ID Type', '');
        window.WebForm_GetElementById('dialogcheckbox').checked = true;
        window.WebForm_GetElementById('dialogcheckbox').disabled = true;
        return false;
    }

</script>
    <div class="row">
        <div class="col-md-12">
            <asp:Label ID="lblError" runat="server" CssClass="dataText Red" Text="&nbsp;"></asp:Label>
            <asp:ValidationSummary ID="valSum" runat="server" DisplayMode="BulletList" CssClass="dataText Red" />
        </div>
    </div>

    <asp:Panel ID="tabGrid" Visible="true" runat="server" DefaultButton="btnSearch">
        <div class="editorContainer" id="searchCriteria">
                <div style="width:295px;display:inline-block;">
                    <asp:Label ID="lblStatusSearch" runat="server" CssClass="toolbarText" style="width:96px;display:inline-block;" Text="Status:" />
                    <asp:DropDownList ID="ddlStatusSearch" Width="180px" Height="27px" runat="server" CssClass="labelText">
                        <asp:ListItem Text="Active, Pending, and Locked" Value="-1"></asp:ListItem>
                        <asp:ListItem Text="Active" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Locked" Value="1"></asp:ListItem>
                        <asp:ListItem Text="Archived" Value="2"></asp:ListItem>
                        <asp:ListItem Text="Pending Activation" Value="3"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div style="width:290px;display:inline-block;">
                    <div style="width:89px;display:inline-block;">
                        <asp:Label ID="lblAccountType" runat="server" CssClass="toolbarText" Text="Account Type:" />
                        <span style="color: red; vertical-align: sub;">*</span>
                    </div>
                    <asp:DropDownList ID="ddlAccountType" Width="180px" Height="27px" runat="server"
                        CssClass="labelText" AutoPostBack="true" OnSelectedIndexChanged="ddlAccountType_SelectedIndexChanged">
                        <asp:ListItem Text="" Value="-1"></asp:ListItem>
                        <asp:ListItem Text="Mobile Accounts" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Chargeable Accounts" Value="1"></asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div style="display:inline-block;">
                    <asp:Label ID="lblLocationSearch" runat="server" CssClass="toolbarText" style="width:91px;display:inline-block;" Text="Location:" />
                    <asp:DropDownList ID="ddlLoc" runat="server" Width="200px" Height="27px" CssClass="dataText" />
                    <asp:Panel ID="pnlChargeSearch" runat="server">
                        <div style="width:154px;display:inline-block;">
                            <asp:Label ID="Label1" runat="server" CssClass="toolbarText" Text="Chargeable Account Type:" />
                            <span style="color: red; vertical-align: sub;">*</span>
                        </div>
                        <uc1:GuestAccountTypePrompt runat="server" ID="atpSearch" DisplayText="Chargeable Account Type:" ShowLabel="false"
                            ReadOnly="true" LoadEmptyRow="true" OnSelectedIndexChanged="" />
                    </asp:Panel>
                </div>
                <div id="divAccountNumberSearch" runat="server" style="width:295px;display:inline-block;margin-top:8px;">
                    <asp:Label ID="lblAccountNumberSearch" runat="server" CssClass="toolbarText" style="width:96px;display:inline-block;" Text="Account Number:" />
                    <asp:TextBox ID="txtAccountNumberSearch" Width="200px" runat="server" CssClass="toolbarText" style="width:180px;" />
                </div>
                <div id="divNameSearch" runat="server" style="width:290px;display:inline-block;margin-top:8px;">
                    <asp:Label ID="lblNameSearch" runat="server" CssClass="toolbarText" style="width:89px;display:inline-block;" Text="Name:" />
                    <asp:TextBox ID="txtNameSearch" Width="200px" runat="server" CssClass="toolbarText" style="width:180px;" />
                </div>
                <div id="divEmailSearch" runat="server" style="display:inline-block;margin-top:8px;">
                    <asp:Label ID="lblEmailSearch" runat="server" CssClass="toolbarText" style="width:154px;display:inline-block;" Text="Email:" />
                    <asp:TextBox ID="txtEmailSearch" runat="server" CssClass="toolbarText" style="width:180px;" />
                </div>
            <div style="margin-top: 10px;">
                <asp:Button ID="btnSearch" runat="server" Text="Search" OnClick="btnSearch_Click" Width="70px" CausesValidation="false" />
            </div>
        </div>
        <div class="editor row">
            <div class="col-md-12">
                <telerik:RadGrid ID="grdAccounts" runat="server" Skin="NEXTEP" EnableEmbeddedSkins="false"
                    AllowPaging="true" PageSize="25" OnPageIndexChanged="grdAccounts_PageIndexChanged" OnPageSizeChanged="grdAccounts_PageSizeChanged">
                    <ClientSettings>
                        <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="False"
                            ScrollHeight="490px" />
                        <ClientEvents OnGridCreated="SetGridSize" />
                    </ClientSettings>
                    <MasterTableView AutoGenerateColumns="False" DataKeyNames="GuestAccountId" TableLayout="Fixed"
                        ClientDataKeyNames="GuestAccountId" NoMasterRecordsText="No Guest Accounts Found!">
                        <SortExpressions>
                            <telerik:GridSortExpression FieldName="Name" SortOrder="Ascending" />
                        </SortExpressions>
                        <Columns>
                            <telerik:GridBoundColumn HeaderText="" DataField="GuestAccountId" Visible="false"></telerik:GridBoundColumn>
                            <telerik:GridTemplateColumn HeaderText="Name" UniqueName="Name">
                                <ItemTemplate>
                                    <asp:LinkButton ToolTip="Edit" ID="lnkEdit" OnClick="lnkEdit_Click" runat="server"
                                        Text='<%#  Eval("Name") %>' ForeColor="#1b3e91" CommandArgument='<%# Eval("GuestAccountId")%>'></asp:LinkButton>
                                </ItemTemplate>
                                <HeaderStyle Width="100px" HorizontalAlign="Left" />
                                <ItemStyle Width="100px" HorizontalAlign="Left" />
                            </telerik:GridTemplateColumn>

                            <telerik:GridBoundColumn DataField="Email" HeaderText="Email">
                                <HeaderStyle Width="150px" HorizontalAlign="Left" />
                                <ItemStyle Width="150px" HorizontalAlign="Left" />
                            </telerik:GridBoundColumn>

                            <telerik:GridBoundColumn DataField="Notes" HeaderText="Notes">
                                <HeaderStyle Width="150px" HorizontalAlign="Left" />
                                <ItemStyle Width="150px" HorizontalAlign="Left" />
                            </telerik:GridBoundColumn>


                            <telerik:GridTemplateColumn HeaderText="Chargeable Account">
                                <ItemTemplate>
                                    <asp:Image ID="imgLocal" runat="server" Visible='<%# (Eval("AccountNumber") != DBNull.Value) %>' ImageUrl="~/Images/Checked.png" AlternateText="OO" ToolTip="" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                                <ItemStyle Width="60px" />
                                <HeaderStyle Width="60px" />
                            </telerik:GridTemplateColumn>


                            <telerik:GridTemplateColumn HeaderText="Registered">
                                <ItemTemplate>
                                    <asp:Image ID="imgReg" runat="server" Visible='<%# (Eval("UserName") != DBNull.Value) %>' ImageUrl="~/Images/Checked.png" AlternateText="OO" ToolTip="" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                                <ItemStyle Width="60px" />
                                <HeaderStyle Width="60px" />
                            </telerik:GridTemplateColumn>


                            <telerik:GridTemplateColumn HeaderText="Status">
                                <ItemTemplate>
                                    <asp:Image ID="imgStatus" runat="server" Visible='<%# Eval("Status").ToString() == "0" %>' ImageUrl="~/Images/Checked.png" AlternateText="Approving" ToolTip="Click to archive this account" />
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                                <ItemStyle Width="60px" />
                                <HeaderStyle Width="60px" />
                            </telerik:GridTemplateColumn>

                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:Button ID="btnAdd" runat="server" Text="Add Account" OnClick="btnAdd_Click" />
                &nbsp;
                <asp:Button ID="btnPublishAll" runat="server" Text="Publish" OnClick="btnPublishAll_Click" OnClientClick="if (confirm('Republish the accounts.xml to all revenue centers? This is a NEXTEP user only feature.')) { ShowLoading('Publishing new accounts.xml to all locations, Please Wait.', 100, this); } else { return false; }" />
                &nbsp;
                <asp:Button ID="btnRewardsReg" runat="server" Text="Rewards Registration" OnClick="btnRewardsReg_Click" />
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="tabDetailsParent" runat="server" Visible="false">
        <div class="row">
            <div class="col-sm-12 btn-group">
                <asp:Button ID="btnDetails" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="DETAILS" OnClick="btnDetails_Click" Width="100px" CausesValidation="false" />
                <asp:Button ID="btnOOPRofile" Visible="true" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="ONLINE REGISTRATION"
                    OnClick="btnOOPRofile_Click" Width="130px" CausesValidation="false" />
                <asp:Button ID="btnOrders" Visible="true" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="RECENT ORDERS"
                    OnClick="btnOrders_Click" Width="120px" CausesValidation="false" OnClientClick="ShowLoading('Loading Orders, Please Wait.', 100, this);" />
                <asp:Button ID="btnLocations" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="LOCATIONS" OnClick="btnLocations_Click" Width="120px" CausesValidation="false" />
                <asp:Button ID="btnHouseAccount" Visible="true" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="CHARGEABLE ACCOUNTS"
                    OnClick="btnHouseAccount_Click" Width="140px" CausesValidation="true" />
                <asp:Button ID="btnHistory" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="HISTORY" OnClick="btnHistory_Click" Width="100px" CausesValidation="false" />
                <asp:Button ID="btnAllergies" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="ALLERGENS & DIETARY" OnClick="btnAllergies_Click" Width="150px" CausesValidation="false" />
                <asp:Button ID="btnRegistrationCode" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="REGISTRATION CODE" OnClick="btnRegistrationCode_Click" Width="150px" CausesValidation="false" />
            </div>
        </div>
        <div class="editorContainer">
            <div class="row">
                <div class="col-md-12">
                    <div class="editorTitle">
                        <asp:Label ID="lblTitle" runat="server" Text="Guest Account" CssClass="editorTitleText"></asp:Label>
                    </div>
                </div>
            </div>

            <div class="editor">
                <asp:Panel runat="server" ID="tabDetails" Width="100%">
                    <div class="row">
                        <div class="col-sm-6">
                            <table class="editor">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblStatus" runat="server" Text="Status:" CssClass="labelText"></asp:Label></td>
                                    <td>
                                        <asp:DropDownList ID="ddlStatus" runat="server" CssClass="labelText">
                                            <asp:ListItem Text="Active" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Locked" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Archived" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Pending" Value="3"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblName" runat="server" Text="Company Name:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCompany" runat="server" CssClass="dataText" MaxLength="128" Width="180px">
                                        </asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblEmployeeId" runat="server" Text="EmployeeId:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtEmployeeId" runat="server" CssClass="dataText" MaxLength="64" Width="180px">
                                        </asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label15" runat="server" Text="First Name:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtFirstName" runat="server" CssClass="dataText" MaxLength="128" Width="180px">
                                        </asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label4" runat="server" Text="Last Name:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtLastName" runat="server" CssClass="dataText" MaxLength="128" Width="180px">
                                        </asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblEmail" runat="server" Text="Email:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:Label ID="txtEmailLabel" runat="server" Text="" Visible="false" CssClass="labelText"></asp:Label>
                                        <asp:TextBox ID="txtEmail" runat="server" CssClass="dataText" Width="180px"></asp:TextBox>
                                        <asp:RegularExpressionValidator EnableClientScript="false"
                                            ValidationExpression="[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-zA-Z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?\.)+[a-zA-Z0-9](?:[a-zA-Z0-9-]*[a-zA-Z0-9])?"
                                            ControlToValidate="txtEmail" ID="emailval" Display="Dynamic" CssClass="labelText" ErrorMessage="Email Not in a Valid Format" runat="server"></asp:RegularExpressionValidator>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label2" runat="server" Text="Address:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtAddress" runat="server" CssClass="dataText" MaxLength="128" Width="180px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td></td>
                                    <td>
                                        <asp:TextBox ID="txtAddress2" runat="server" CssClass="dataText" MaxLength="128" Width="180px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label12" runat="server" Text="City:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtCity" runat="server" CssClass="dataText" MaxLength="128" Width="180px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label13" runat="server" Text="State:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlState" runat="server" Width="120px"></asp:DropDownList>

                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="Label14" runat="server" Text="Postal Code:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtZip" runat="server" CssClass="dataText" MaxLength="10" Width="180px"></asp:TextBox>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <div class="col-sm-6">
                            <table class="editor">
                                <tr>
                                    <td style="vertical-align: top">
                                        <asp:Label ID="Label18" runat="server" Text="Gender:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td style="vertical-align: top">
                                        <asp:DropDownList ID="ddlGender" runat="server" CssClass="labelText">
                                            <asp:ListItem Text="" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Male" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Female" Value="2"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="vertical-align: top">
                                        <asp:Label ID="Label19" runat="server" Text="Date of Birth:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td style="vertical-align: top">
                                        <telerik:RadDatePicker Style="display: inline-block;" Width="120px" ID="txtDateOfBirth" runat="server" MinDate="1/1/1900"></telerik:RadDatePicker>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="vertical-align: top">
                                        <asp:Label ID="lblNotes" runat="server" Text="Notes:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td style="vertical-align: top">
                                        <asp:TextBox ID="txtNotes" runat="server" CssClass="dataText" MaxLength="512" Width="200px" TextMode="MultiLine" Height="80px"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="vertical-align: top">
                                        <asp:Label ID="Label22" runat="server" Text="New Phone:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="txtPhoneAreaCode" runat="server" CssClass="dataText" MaxLength="3" Columns="25" Width="35px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 3, event)"></asp:TextBox>
                                        <asp:TextBox ID="txtPhone3" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="35px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 3, event)"></asp:TextBox>
                                        <asp:TextBox ID="txtPhone4" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="35px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 4, event)"></asp:TextBox>
                                        <asp:Label ID="Label23" runat="server" Text="Ext:" CssClass="labelText"></asp:Label>
                                        <asp:TextBox ID="txtPhoneExt" runat="server" Columns="25" CssClass="dataText" MaxLength="6" Width="50px" onKeyPress="NumericOnly()" onKeyUp="return autoTab(this, 6, event)"></asp:TextBox>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="vertical-align: top">
                                        <asp:Label ID="Label25" runat="server" Text="Type:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:DropDownList ID="ddlPhoneType" runat="server">
                                            <asp:ListItem Text="Mobile" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Home" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Work" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Other" Value="3"></asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:Button ID="btnAddPhone" runat="server" OnClick="btnAddPhone_Click" Text="Add Phone" CausesValidation="false" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2">
                                        <!-- phone numbers go here -->
                                        <telerik:RadGrid ID="rgPhone" runat="server" OnNeedDataSource="rgPhone_NeedDataSource" Width="100%">
                                            <MasterTableView>
                                                <Columns>
                                                    <telerik:GridBoundColumn DataField="PhoneNumber" HeaderText="Phone Number"></telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn DataField="Extension" HeaderText="Extension"></telerik:GridBoundColumn>
                                                    <telerik:GridBoundColumn DataField="TypeName" HeaderText="Type"></telerik:GridBoundColumn>

                                                    <telerik:GridTemplateColumn HeaderText="">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="imgRemovePhone" runat="server" ImageUrl="~/Images/Delete.png" AlternateText="Remove" ToolTip="Remove phone number" OnClick="imgRemovePhone_Click"
                                                                CommandArgument='<%# Eval("PhoneNumber").ToString() %>' />
                                                        </ItemTemplate>
                                                        <ItemStyle HorizontalAlign="Center" />
                                                        <ItemStyle Width="60px" />
                                                        <HeaderStyle Width="60px" />
                                                    </telerik:GridTemplateColumn>
                                                </Columns>
                                            </MasterTableView>
                                        </telerik:RadGrid>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Button CssClass="normalbutton" ID="ObfuscateButton" runat="server" OnClick="Obfuscate_Click" Text="Obfuscate" ToolTip="Obfuscate data and archive guest account" OnClientClick="return confirm('This process cannot be undone. Guest account will be obfuscated and archived. Do you want to continue?')"/>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                    <asp:Panel ID="pnlAssociatedId" runat="server" CssClass="row">
                        <div class="col-sm-12">
                            <!-- table for associated ids -->
                            <asp:Label ID="Label24" runat="server" Text="Associated IDs:" CssClass="labelHeaderText"></asp:Label>
                            <br />
                            <telerik:RadGrid ID="rgIds" runat="server"
                                OnNeedDataSource="rgIds_NeedDataSource" Width="100%"
                                OnInsertCommand="rgIds_InsertCommand"
                                OnDeleteCommand="rgIds_DeleteCommand"
                                OnUpdateCommand="rgIds_UpdateCommand"
                                OnItemCommand="rgIds_ItemCommand"
                                OnItemCreated="rgIds_ItemCreated">

                                <MasterTableView CommandItemDisplay="Bottom" CommandItemSettings-ShowAddNewRecordButton="true"
                                    AutoGenerateColumns="false" DataKeyNames="GuestAccountAlternateIdentifierId" BorderStyle="None"
                                    InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="InPlace">
                                    <Columns>

                                        <telerik:GridTemplateColumn HeaderText="ID">
                                            <ItemTemplate>
                                                <asp:Label ID="identifier" runat="server" Text='<%# Eval("Identifier").ToString() %>'></asp:Label>
                                            </ItemTemplate>
                                            <InsertItemTemplate>
                                                <asp:TextBox ID="txtID" runat="server" CssClass="dataText" MaxLength="128" Width="180px"></asp:TextBox>
                                            </InsertItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderText="ID Type">
                                            <ItemTemplate>
                                                <asp:Label ID="typename" runat="server" Text='<%# Eval("TypeName").ToString() %>'></asp:Label>
                                            </ItemTemplate>
                                            <InsertItemTemplate>
                                                <uc1:GuestAccountAssociatedTypePrompt runat="server" ID="ddlType" DisplayText="ID Type:" ShowLabel="false" ReadOnly="false" LoadEmptyRow="false" />
                                            </InsertItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderText="" UniqueName="AddCol">
                                            <ItemTemplate>
                                            </ItemTemplate>
                                            <EditItemTemplate>
                                                <asp:ImageButton ID="imgAddAlt" runat="server" ImageUrl="~/Images/Checked.png" AlternateText="Save" ToolTip="Save associated ID"
                                                    CommandArgument='<%# Eval("GuestAccountAlternateIdentifierId").ToString() %>' CommandName="PerformInsert" />
                                            </EditItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                            <ItemStyle Width="60px" />
                                            <HeaderStyle Width="60px" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderText="">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgRemoveAltId" runat="server" ImageUrl="~/Images/Delete.png" AlternateText="Remove" ToolTip="Remove associated ID"
                                                    CommandArgument='<%# Eval("GuestAccountAlternateIdentifierId").ToString() %>' CommandName="Delete" OnClientClick="return confirm('Remove this associated ID?');" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                            <ItemStyle Width="60px" />
                                            <HeaderStyle Width="60px" />

                                        </telerik:GridTemplateColumn>
                                    </Columns>

                                    <CommandItemSettings AddNewRecordText="Add Associated ID"
                                        ShowAddNewRecordButton="true"
                                        ShowRefreshButton="false"
                                        AddNewRecordImageUrl="~/Images/Add.png" />

                                </MasterTableView>
                            </telerik:RadGrid>
                        </div>
                    </asp:Panel>
                </asp:Panel>
                <asp:Panel runat="server" ID="tabOnline" Height="100%" HorizontalAlign="Center" CssClass="row">
                    <asp:Panel ID="pnlNoOO" runat="server">
                        <asp:Label ID="lblNoOONew" runat="server" Text="No online registration exists for this guest. Click 'Register Guest' below to create an online registration.
                        &lt;br /&gt;
                        &lt;br /&gt;
This will allow the guest account to log in and place orders on online/mobile ordering sites
                        &lt;br /&gt;
                        &lt;br /&gt;
A valid Email is required."
                            CssClass="labelText"></asp:Label>
                        <br />
                        <br />
                        <asp:Button ID="btnCreateOO" runat="server" Text="Register Guest" OnClick="btnCreateOO_Click" />
                    </asp:Panel>
                    <asp:Panel ID="pnlYesOO" runat="server" Visible="false" CssClass="col-md-12" HorizontalAlign="Left">
                        <asp:Label ID="Label6" runat="server" Text="This account is registered for online ordering  and can be used to log into online/mobile sites." CssClass="labelText"></asp:Label>
                        <br />
                        <br />

                        <table class="editor">
                            <tr>
                                <td style="vertical-align: top">
                                    <asp:Label ID="Label16" runat="server" Text="User Name:" CssClass="labelText"></asp:Label>
                                </td>
                                <td style="vertical-align: top">
                                    <asp:TextBox ID="txtUserName" runat="server" CssClass="dataText" MaxLength="512" Width="180px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td style="vertical-align: top">
                                    <asp:Label ID="Label17" runat="server" Text="Last Login:" CssClass="labelText"></asp:Label>
                                </td>
                                <td style="vertical-align: top">
                                    <asp:Label ID="lblLastLogin" runat="server" Text="" CssClass="labelText"></asp:Label>
                                </td>
                            </tr>
                        </table>
                        <asp:Button ID="btnResetPassword" runat="server" Text="Reset Password" OnClick="btnResetPassword_Click" OnClientClick="return confirm('Reset the password for this registered guest?')" />

                        &nbsp;&nbsp;                  
                        <asp:Button ID="btnResetMFAFactors" runat="server" Text="Reset MFA Factors" OnClick="btnMfaResetAllFactors_Click" OnClientClick="return confirm('Reset all MFA factors for this registered guest?')" />
                        &nbsp;&nbsp;
                        <asp:Button ID="btnUnlockMFAUser" runat="server" Text="Unlock MFA Account" OnClick="btnMfaUnlockAccount_Click" OnClientClick="return confirm('Unlock MFA account for this this registered guest?')" />

                    </asp:Panel>
                </asp:Panel>

                <asp:Panel runat="server" ID="tabOrders" Height="100%" CssClass="row">
                    <div class="col-sm-7">
                        <asp:Label ID="Label7" runat="server" Text="Start Date:&nbsp&nbsp" CssClass="toolbarText" Width="100px"></asp:Label>&nbsp;
                    <telerik:RadDatePicker Style="display: inline-block;" Width="120px" ID="txtStart" runat="server"></telerik:RadDatePicker>
                        <br />
                        <asp:Label ID="Label8" runat="server" Text="End Date:&nbsp&nbsp&nbsp&nbsp" CssClass="toolbarText" Width="100px"></asp:Label>&nbsp;
                    <telerik:RadDatePicker Style="display: inline-block;" Width="120px" ID="txtEnd" runat="server"></telerik:RadDatePicker>
                        <br />
                        <asp:Label ID="Label26" runat="server" Text="Source:&nbsp&nbsp" CssClass="toolbarText" Width="100px"></asp:Label>&nbsp;
                    <asp:DropDownList ID="ddlOrderSource" runat="server">
                        <asp:ListItem Text="Any" Value=""></asp:ListItem>
                    </asp:DropDownList>
                        <br />
                        <asp:Label ID="lblOrderLocation" runat="server" Text="Location:" CssClass="toolbarText" Width="100px"></asp:Label>&nbsp;&nbsp;
                    <asp:DropDownList ID="ddlOrderLocation" runat="server">
                        <asp:ListItem Text="Any" Value=""></asp:ListItem>
                    </asp:DropDownList>
                        <br />

                        <asp:Button ID="btnSearchOrders" runat="server" Text="Search" Width="60px" OnClick="btnSearchOrders_Click" OnClientClick="ShowLoading('Loading Orders, Please Wait.', 100, this);"></asp:Button>

                        <telerik:RadGrid ID="grdOrders" runat="server" OnNeedDataSource="grdOrders_NeedDataSource"
                            OnItemCommand="grdOrders_ItemCommand"
                            PageSize="100" Height="250px" Width="100%">
                            <ClientSettings AllowRowsDragDrop="true">
                                <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="200px" />
                            </ClientSettings>

                            <MasterTableView AutoGenerateColumns="False" DataKeyNames="OrderId" TableLayout="Fixed" ClientDataKeyNames="OrderId"
                                NoMasterRecordsText="No Orders Found!" AllowSorting="true">
                                <Columns>
                                    <telerik:GridTemplateColumn HeaderText="Order ID" UniqueName="OrderId">
                                        <ItemStyle Width="50px" HorizontalAlign="Left" VerticalAlign="Middle" />
                                        <HeaderStyle Width="50px" HorizontalAlign="Left" />
                                        <ItemTemplate>
                                            <asp:LinkButton runat="server" ID="lnkOrderId" Text='<%# Eval("LocationOrderId") %>' CommandName="SelectOrder" CommandArgument='<%# Eval("OrderId") %>' />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>

                                    <telerik:GridBoundColumn DataField="ReportingDate" HeaderText="Date" DataFormatString="{0:MM/dd/yyyy hh:mm tt}" HtmlEncode="False">
                                        <ItemStyle Width="130px" HorizontalAlign="Left" />
                                        <HeaderStyle Width="130px" HorizontalAlign="Left" />
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="Location" HeaderText="Revenue Center" SortExpression="Location">
                                        <ItemStyle Width="100px" HorizontalAlign="Left" />
                                        <HeaderStyle Width="100px" HorizontalAlign="Left" />
                                    </telerik:GridBoundColumn>

                                    <telerik:GridBoundColumn DataField="Amount" HeaderText="Amount" SortExpression="Amount" DataFormatString="{0:C}" HtmlEncode="False">
                                        <ItemStyle Width="60px" HorizontalAlign="Right" Wrap="false" />
                                        <HeaderStyle Width="60px" HorizontalAlign="Right" Wrap="false" />
                                    </telerik:GridBoundColumn>
                                </Columns>
                            </MasterTableView>
                        </telerik:RadGrid>
                    </div>
                    <div class="col-sm-5">
                        <asp:Button ID="btnPrintReceipt" runat="server" Text="Print" Width="60px" OnClientClick="false;" CausesValidation="False" Style="padding: 5px 5px 5px 5px; margin-top:5px" />
                        <div id="divReceiptText" runat="server" width="100%" style="overflow: auto; height: 350px; background-color: White; border: solid 1px #000; padding: 5px 5px 5px 5px; margin-top: 5px; font-family: Lucida Console; font-size: 9pt" />
                    </div>
                </asp:Panel>

                <asp:Panel ID="tabLocations" runat="server" Height="100%" HorizontalAlign="Center">
                    <div class="row">
                        <div class="col-sm-12" style="vertical-align: top">
                            <asp:Label ID="Label9" runat="server" Text="Set the allowed revenue centers that this guest's chargeable accounts are valid at." CssClass="labelText"></asp:Label>
                            <br />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-12" style="vertical-align: top">
                            <asp:Label ID="lblAssociatedLocations" runat="server" Text="Associated Locations:" CssClass="labelText"></asp:Label>
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-12" style="vertical-align: top">
                            <uc1:MultiLocationsPrompt ID="mlpLocs" runat="server" />
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel runat="server" ID="tabHouseAccounts" Height="100%" HorizontalAlign="Center">
                    <div class="row">
                        <div class="col-sm-12" style="vertical-align: top">
                            <asp:Label ID="Label21" runat="server" Text="Chargeable accounts can be used to pay in store with external tenders." CssClass="labelText"></asp:Label>
                            <br />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-12" style="vertical-align: top; text-align: left">
                            <asp:CheckBox ID="chkLocalIncludeArchived" runat="server" Text="&nbsp;Show Archived / Deactivated" CssClass="labelText" OnCheckedChanged="chkLocalIncludeArchived_CheckedChanged" AutoPostBack="true" CausesValidation="false"></asp:CheckBox>
                            <br />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-12" style="vertical-align: top">
                            <telerik:RadGrid ID="grdLocal" runat="server"
                                Width="100%" AllowPaging="true" AllowSorting="false"
                                OnNeedDataSource="grdLocal_NeedDataSource"
                                OnDeleteCommand="grdLocal_DeleteCommand"
                                OnInsertCommand="grdLocal_InsertCommand"
                                OnUpdateCommand="grdLocal_UpdateCommand"
                                OnCancelCommand="grdLocal_CancelCommand"
                                PageSize="15"
                                GridLines="Horizontal"
                                EnableEmbeddedSkins="false"
                                AllowFilteringByColumn="false"
                                Skin="NEXTEP" OnItemCommand="grdLocal_ItemCommand"
                                OnItemCreated="grdLocal_ItemCreated"
                                OnItemDataBound="grdLocal_ItemDataBound">

                                <MasterTableView CommandItemDisplay="Bottom" CommandItemSettings-ShowAddNewRecordButton="true"
                                    AutoGenerateColumns="false" DataKeyNames="GuestAccountLocalId" BorderStyle="None"
                                    InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms">
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="GuestAccountLocalId" ReadOnly="true" Visible="false">
                                        </telerik:GridBoundColumn>

                                        <telerik:GridTemplateColumn UniqueName="AccountNumber" DataField="AccountNumber" HeaderText="Account Number"
                                            SortExpression="buttontext">
                                            <ItemTemplate>
                                                <asp:LinkButton ID="LinkButton1" runat="server" CausesValidation="false" CommandName="Edit"
                                                    Text='<%# Eval("AccountNumber")  %>' CommandArgument='<%# Eval("GuestAccountLocalId")%>'></asp:LinkButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Left" Width="125px" />
                                            <HeaderStyle HorizontalAlign="Left" Width="125px" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridBoundColumn DataField="TypeName" AllowSorting="true" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-Width="125px" HeaderText="Type" UniqueName="TypeName" />

                                        <telerik:GridBoundColumn DataField="LinkedType" AllowSorting="true" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="125px" HeaderText="" UniqueName="LinkedType" />

                                        <telerik:GridBoundColumn DataField="Pin" AllowSorting="true" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-Width="125px" HeaderText="PIN" UniqueName="Pin" />

                                        <telerik:GridBoundColumn DataField="Status" AllowSorting="true" ItemStyle-HorizontalAlign="Left"
                                            ItemStyle-Width="125px" HeaderText="Status" UniqueName="Status" />

                                    </Columns>
                                    <CommandItemSettings AddNewRecordText="Add Chargeable Account" ShowAddNewRecordButton="true" ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png" />

                                    <EditFormSettings UserControlName="ChargeableAccountEditForm.ascx" EditFormType="WebUserControl">
                                        <EditColumn UniqueName="GuestAccountLocalId">
                                        </EditColumn>
                                    </EditFormSettings>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </div>
                    </div>
                </asp:Panel>

                <asp:Panel ID="tabHistory" runat="server" Height="100%" HorizontalAlign="Left">
                    <div class="row">
                        <div class="col-sm-12">
                        &nbsp;<asp:CheckBox ID="chkHistoryIncludeArchivesCheck" runat="server" Text="&nbsp;Show Archived / Deactivated" CssClass="toolbarText" OnCheckedChanged="chkHistoryIncludeArchivesCheck_CheckedChanged" AutoPostBack="true" CausesValidation="false"></asp:CheckBox>
                            <br />
                            <asp:Label ID="Label20" runat="server" Text="Start Date:&nbsp&nbsp" CssClass="toolbarText" Width="100px"></asp:Label>&nbsp;
                    <telerik:RadDatePicker Style="display: inline-block;" Width="120px" ID="txtStartDateHis" runat="server"></telerik:RadDatePicker>
                            <br />
                            <asp:Label ID="Label29" runat="server" Text="End Date:&nbsp&nbsp&nbsp&nbsp" CssClass="toolbarText" Width="100px"></asp:Label>&nbsp;
                    <telerik:RadDatePicker Style="display: inline-block;" Width="120px" ID="txtEndDateHis" runat="server"></telerik:RadDatePicker>
                            <br />
                            <asp:Label ID="Label31" runat="server" Text="Account:&nbsp&nbsp" CssClass="toolbarText" Width="100px"></asp:Label>&nbsp;
                        <asp:DropDownList ID="ddlHisAccountType" runat="server">
                        </asp:DropDownList>
                            <br />
                            <asp:Button ID="btnSearchHis" runat="server" Text="Search" Width="60px" OnClick="btnSearchHis_Click" OnClientClick="ShowLoading('Searching History, Please Wait.', 100, this);"></asp:Button>
                            &nbsp;&nbsp;
                            <asp:Button ID="btnPrintHistory" runat="server" Text="Print" Width="60px" OnClick="btnPrintHistory_Click"
                                CausesValidation="False" />
                        </div>
                    </div>
                    <div class="row">
                        <div class="col-sm-12">
                            <telerik:RadGrid ID="grdHistory" runat="server" OnNeedDataSource="grdHistory_NeedDataSource" OnPreRender="grdHistory_PreRender"
                                PageSize="100" Height="250px" Width="100%">
                                <ClientSettings AllowRowsDragDrop="true">
                                    <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="200px" />
                                </ClientSettings>

                                <MasterTableView AutoGenerateColumns="False" DataKeyNames="GuestAccoutLocalActivityId"
                                    TableLayout="Fixed" ClientDataKeyNames="GuestAccoutLocalActivityId"
                                    NoMasterRecordsText="No Activity Found!" AllowSorting="true">
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="InsertDate" HeaderText="Date" DataFormatString="{0:MM/dd/yyyy hh:mm tt}" HtmlEncode="False">
                                            <ItemStyle Width="130px" HorizontalAlign="Left" />
                                            <HeaderStyle Width="130px" HorizontalAlign="Left" />
                                        </telerik:GridBoundColumn>

                                        <telerik:GridBoundColumn DataField="ActivityType" HeaderText="Activity" SortExpression="ActivityType">
                                            <ItemStyle Width="100px" HorizontalAlign="Left" />
                                            <HeaderStyle Width="100px" HorizontalAlign="Left" />
                                        </telerik:GridBoundColumn>

                                        <telerik:GridBoundColumn DataField="Source" HeaderText="Source" SortExpression="Source">
                                            <ItemStyle Width="100px" HorizontalAlign="Left" />
                                            <HeaderStyle Width="100px" HorizontalAlign="Left" />
                                        </telerik:GridBoundColumn>

                                        <telerik:GridBoundColumn DataField="Notes" HeaderText="Notes" SortExpression="Notes">
                                            <ItemStyle Width="200px" HorizontalAlign="Left" />
                                            <HeaderStyle Width="200px" HorizontalAlign="Left" />
                                        </telerik:GridBoundColumn>

                                        <telerik:GridBoundColumn DataField="UserName" HeaderText="User" SortExpression="UserName">
                                            <ItemStyle Width="100px" HorizontalAlign="Left" />
                                            <HeaderStyle Width="100px" HorizontalAlign="Left" />
                                        </telerik:GridBoundColumn>
                                        
                                        <telerik:GridBoundColumn DataField="CreditAmount" HeaderText="Credit" SortExpression="CreditAmount" DataFormatString="{0:C}" HtmlEncode="False">
                                            <ItemStyle Width="60px" HorizontalAlign="Right" Wrap="false" />
                                            <HeaderStyle Width="60px" HorizontalAlign="Right" Wrap="false" />
                                        </telerik:GridBoundColumn>

                                        <telerik:GridBoundColumn DataField="DebitAmount" HeaderText="Debit" SortExpression="DebitAmount" DataFormatString="{0:C}" HtmlEncode="False">
                                            <ItemStyle Width="60px" HorizontalAlign="Right" Wrap="false" />
                                            <HeaderStyle Width="60px" HorizontalAlign="Right" Wrap="false" />
                                        </telerik:GridBoundColumn>

                                        <telerik:GridBoundColumn DataField="RunningTotal" HeaderText="Running Total" SortExpression="RunningTotal" DataFormatString="{0:C}" HtmlEncode="False">
                                            <ItemStyle Width="100px" HorizontalAlign="Right" Wrap="false" />
                                            <HeaderStyle Width="100px" HorizontalAlign="Right" Wrap="false" />
                                        </telerik:GridBoundColumn>

                                        <telerik:GridBoundColumn DataField="RewardPoints" HeaderText="Reward Points" SortExpression="RewardPoints"  HtmlEncode="False">
                                            <ItemStyle Width="100px" HorizontalAlign="Right" Wrap="false" />
                                            <HeaderStyle Width="100px" HorizontalAlign="Right" Wrap="false" />
                                        </telerik:GridBoundColumn>

                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </div>
                    </div>
                </asp:Panel>
                 <asp:Panel ID="tabRegistration" runat="server" Height="100%" HorizontalAlign="Left">
               
                    <asp:Panel ID="Panel1" runat="server" CssClass="row">
                        <div class="col-sm-12">
                            <!-- table for Registration Codes -->
                            <br />
                            <telerik:RadGrid ID="rgCode" runat="server"
                                OnNeedDataSource="rgCode_NeedDataSource" Width="100%"
                                OnDeleteCommand="rgCode_DeleteCommand"
                                OnInsertCommand="rgCode_InsertCommand"
                                AllowPaging="true" PageSize="10" >
                                <PagerStyle Mode="NumericPages" PageSizeControlType="RadComboBox" NextPageText="Next Page" PrevPageText="Previous Page" FirstPageText="First Page" LastPageText="Last Page" PageSizeLabelText="Page Size" Visible="true" ></PagerStyle>
                                 <MasterTableView CommandItemDisplay="Bottom" CommandItemSettings-ShowAddNewRecordButton="true"
                                    AutoGenerateColumns="false" BorderStyle="None"
                                    InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="InPlace">
                                    <Columns>
                                         <telerik:GridTemplateColumn HeaderText="Registration Code">
                                            <ItemTemplate>
                                                <asp:Label ID="regcode" runat="server" Text='<%# Eval("RegCode").ToString() %>'  CommandArgument='<%# Eval("RegCode").ToString() %>'></asp:Label>
                                            </ItemTemplate>
                                            <InsertItemTemplate>
                                                <uc1:GuestAccountRegistrationPrompt runat="server" ID="ddlRgCode" DisplayText="Registration Code:" ShowLabel="false" ReadOnly="false" LoadEmptyRow="false" />
                                            </InsertItemTemplate>
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="" UniqueName="AddCol">
                                            <EditItemTemplate>
                                                <asp:ImageButton ID="imgAddAlt" runat="server" ImageUrl="~/Images/Checked.png" AlternateText="Save" ToolTip="Save Registration Code"
                                                    CommandArgument='<%# Eval("RegCode").ToString() %>' CommandName="PerformInsert" />
                                            </EditItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                            <ItemStyle Width="60px" />
                                            <HeaderStyle Width="60px" />    
                                        </telerik:GridTemplateColumn>
                                        <telerik:GridTemplateColumn HeaderText="">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="imgRemoveAltId" runat="server" ImageUrl="~/Images/Delete.png" AlternateText="Remove" ToolTip="Remove associated ID"
                                                    CommandArgument='<%# Eval("RegCode").ToString() %>' CommandName="Delete" OnClientClick="return confirm('Remove this registration code?');" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                            <ItemStyle Width="60px" />
                                            <HeaderStyle Width="60px" />

                                        </telerik:GridTemplateColumn>
                                       
                                    </Columns>

                                    <CommandItemSettings AddNewRecordText="Add New Registration Code"
                                        ShowAddNewRecordButton="true"
                                        ShowRefreshButton="false"
                                        AddNewRecordImageUrl="~/Images/Add.png" />

                                </MasterTableView>
                            </telerik:RadGrid>
                        </div>
                    </asp:Panel>
                </asp:Panel>
                <asp:Panel ID="tabAllergies" runat="server" Height="100%" HorizontalAlign="Left">
                    <div class="row">
                        <div class="col-sm-12" style="vertical-align: top">
                            <asp:Label ID="lblAllergies" runat="server" CssClass="labelText"></asp:Label>
                            <br />
                        </div>
                    </div>
                    <div class="row allergy-dietary-container">
                        <div class="col-sm-12" style="padding-right: 0;">
                            <telerik:RadGrid ID="grdAllergies" runat="server" OnNeedDataSource="grdAllergies_NeedDataSource"
                                PageSize="100" Height="250px" Width="100%">
                                <ClientSettings AllowRowsDragDrop="true">
                                    <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="200px" />
                                </ClientSettings>

                                <MasterTableView AutoGenerateColumns="False" NoMasterRecordsText="No Allergens" AllowSorting="true">
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="Allergy" HeaderText="Allergen" SortExpression="Allergy">
                                            <ItemStyle Width="200px" HorizontalAlign="Left" />
                                            <HeaderStyle Width="200px" HorizontalAlign="Left" />
                                        </telerik:GridBoundColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </div>
                        <div class="col-sm-12" style="padding-left: 8px;">
                            <telerik:RadGrid ID="grdDietary" runat="server" OnNeedDataSource="grdDietary_NeedDataSource"
                                PageSize="100" Height="250px" Width="100%">
                                <ClientSettings AllowRowsDragDrop="true">
                                    <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="200px" />
                                </ClientSettings>

                                <MasterTableView AutoGenerateColumns="False" NoMasterRecordsText="No Dietary" AllowSorting="true">
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="Dietary" HeaderText="Dietary" SortExpression="Dietary">
                                            <ItemStyle Width="200px" HorizontalAlign="Left" />
                                            <HeaderStyle Width="200px" HorizontalAlign="Left" />
                                        </telerik:GridBoundColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </div>
                    </div>
                </asp:Panel>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <br />
                    <asp:Button ID="btnSave" runat="server" Text="OK" Width="60px" OnClick="btnSave_Click" OnClientClick="ShowLoading('Saving account, Please Wait.', 100, this);" />&nbsp;
			    <asp:Button ID="btnCancel" runat="server" Text="Cancel" Width="60px" OnClick="btnCancel_Click"
                    CausesValidation="False" />
                </div>
            </div>

        </div>
    </asp:Panel>

    <asp:Panel ID="tabRewardsRegistration" runat="server" Visible="false">
            <div class="row">
                <asp:ValidationSummary ID="vsAddMedia" runat="server" CssClass="labelText Red" DisplayMode="SingleParagraph" ValidationGroup="" />
            </div>
            <div class="editorContainer" style="max-width: 725px;">
                <div class="row">
                    <div class="col-md-12">
                        <table style="width: 100%; text-align: left;">
                            <tr class="editorTitle">
                                <td colspan="2">
                                    <asp:Label ID="lblImportUtilityTitle" Width="100%" runat="server" Text="Resend Rewards Registration Text Message" CssClass="editorTitleText"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2">
                                    <asp:Label ID="lblInstructions" runat="server" Text="Select an Account Type to resend the signup link to all guests<br />who have signed up for rewards but have not registered:" CssClass="labelText"></asp:Label>
                                    <br />
                                </td>
                            </tr>

                            <tr>
                                <td>
                                    <asp:Label ID="lblRewardsAccounts" runat="server" Text="Rewards Account:" CssClass="labelText"></asp:Label><br />
                                </td>
                                <td>
                                    <uc1:GuestAccountTypePrompt runat="server" ID="ddlRewardsAccounts" DisplayText="Rewards Account:" ShowLabel="false" FilterBy="3" ReadOnly="true" LoadEmptyRow="true" OnOnSelectedIndexChanged="ddlRewardsAccounts_OnSelectedIndexChanged" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblInitialMessage" runat="server" Text="Message:" CssClass="labelText"></asp:Label>
                                </td>
                                <td>
                                    <asp:TextBox ID="txtInitialMessage" runat="server" Width="250px" CssClass="dataText" MaxLength="100" Text="Complete signup process to redeem offers"></asp:TextBox></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblLookupDate" runat="server" Text="Only send to guests whose original signup date is after:" CssClass="labelText"></asp:Label></td>
                                <td>
                                    <telerik:RadDatePicker runat="server" ID="txtLookupDate" Width="115px" ShowRowHeaders="false" Calendar-FirstDayOfWeek="Monday" AutoPostBack="true" OnSelectedDateChanged="txtLookupDate_SelectedDateChanged"></telerik:RadDatePicker>
                                    <asp:RequiredFieldValidator ID="validStartDate1" runat="server" ControlToValidate="txtLookupDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy">*</asp:RequiredFieldValidator>
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate1" runat="server" TargetControlID="validStartDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                </td>
                            </tr>

                            <tr>
                                <td>
                                    <asp:Label ID="lblRegistered" runat="server" Text="# of Registered Accounts:" CssClass="labelText"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblRegisteredCount" runat="server" Text="0" Font-Bold="true" CssClass="labelText"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="lblUnregistered" runat="server" Text="# of Unregistered Accounts who will receive a text:" CssClass="labelText"></asp:Label>
                                </td>
                                <td>
                                    <asp:Label ID="lblUnregisteredCount" runat="server" Text="0" Font-Bold="true" CssClass="labelText"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12">
                        <br />
                        <asp:Button ID="btnRewardsSend" runat="server" Text="Resend Link" Width="160px" OnClick="btnRewardsSend_Click" OnClientClick="ShowLoading('Sending SMS, Please Wait.', 100, this);"/>&nbsp;
			            <asp:Button ID="btnRewardsCancel" runat="server" Text="Cancel" Width="60px" OnClick="btnCancel_Click" CausesValidation="False" />
                    </div>
                </div>
            </div>
    </asp:Panel>

    <script type="text/javascript">
        _resizeGrid = '<%= grdAccounts.ClientID %>';
        _resizeGridOffset = 60;
    </script>
</asp:Content>
