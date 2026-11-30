<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MynextepPage.Master" CodeBehind="DiscountEdit.aspx.cs" Inherits="NEXTEP.Gateway.Web.PromotionManagement.DiscountEdit" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">


    <div class="editorContainer">
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="80px" ID="lblName" Text="Name: " runat="server" CssClass="labelText" />
                <asp:TextBox ID="txtName" runat="server" CssClass="labelText" Width="119px" />
                <asp:Label Width="89px" ID="lblPromoCode" Text="Promo Code: " runat="server" CssClass="labelText" style="margin-left: 196px" />
                <asp:TextBox ID="txtPromoCode"  runat="server" CssClass="labelText" Width="200px" style="margin-left: 65px" />
                <asp:RegularExpressionValidator Display = "Dynamic" ControlToValidate = "txtPromoCode" ID="promoValidation" ValidationExpression = "^[a-zA-Z0-9\s]{3,}$" runat="server" ErrorMessage="Minimum 3 characters and no special characters." Font-Size="10pt"></asp:RegularExpressionValidator>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="80px" ID="lblType" Text="Type: " runat="server" CssClass="labelText" />
                <asp:DropDownList ID="ddlType" runat="server" CssClass="labelText" Height="23px" Width="80px">
                    <asp:ListItem Selected="True" Text="amount" Value="amount" />
                    <asp:ListItem Text="percent" Value="percent" />
                </asp:DropDownList>
                <asp:Label Width="158px" ID="lblPromoNotCombined" Text="Cannot be combined: " runat="server" CssClass="labelText" style="margin-left: 233px" />
                <asp:CheckBox ID="chkPromoNotCombined" Visible="true" runat="server" />
                <asp:Label ID="Label13" Text="if checked, this promo code cannot be combined with another promo code" runat="server" CssClass="labelText" />
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="80px" ID="lblValue" Text="Value:" runat="server" CssClass="labelText" />
                <telerik:RadNumericTextBox ID="txtValue" runat="server" Value="0" Type="Number"
                    NumberFormat-DecimalDigits="2" NumberFormat-KeepTrailingZerosOnFocus="false"
                    MaxLength="8" MinValue="0" CssClass="dataTextNumber" EnableEmbeddedSkins="false"
                    Skin="NEXTEP" Width="50px" />
                <asp:Label ID="Label4" Text="(must be a number, do not include $ or % symbol)" runat="server" CssClass="labelText" />

            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="80px" ID="lblTaxExempt" Text="Tax Exempt: " runat="server" Visible="true" CssClass="labelText" />
                <asp:CheckBox ID="chkTaxExempt" Checked="true" Visible="true" runat="server" />
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="80px" ID="lblText" Text="Text: " runat="server" CssClass="labelText" />
                <asp:DropDownList ID="ddlText" runat="server" CssClass="labelText" />
                <asp:TextBox ID="txtText" runat="server" CssClass="labelText" />
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="80px" ID="lblPriceRange" Text="Price Range:" runat="server" CssClass="labelText" />
                <asp:Label Width="40px" ID="Label6" Text="Usage" runat="server" CssClass="labelText" />
                <asp:DropDownList ID="ddlRangeUsage" runat="server" CssClass="labelText" Width="80px" >
                    <asp:ListItem Text="Order" Value="1"></asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="80px" ID="Label11" Text="" runat="server" CssClass="labelText" />
                <asp:Label Width="32px" ID="Label9" Text="From" runat="server" CssClass="labelText" />
                $<telerik:RadNumericTextBox ID="txtFromRange" runat="server" Type="Number"
                    NumberFormat-DecimalDigits="2" NumberFormat-KeepTrailingZerosOnFocus="false"
                    MaxLength="8" MinValue="0" CssClass="dataTextNumber" EnableEmbeddedSkins="false"
                    Skin="NEXTEP" Width="75px" />
                <asp:Label ID="Label8" Text="(Leave blank for 0)" runat="server" CssClass="labelText" />
                </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="80px" ID="Label12" Text="" runat="server" CssClass="labelText" />
                <asp:Label Width="32px" ID="Label10" Text="To" runat="server" CssClass="labelText" />
                $<telerik:RadNumericTextBox ID="txtToRange" runat="server" Type="Number"
                    NumberFormat-DecimalDigits="2" NumberFormat-KeepTrailingZerosOnFocus="false"
                    MaxLength="8" MinValue="0" CssClass="dataTextNumber" EnableEmbeddedSkins="false"
                    Skin="NEXTEP" Width="75px" />
                <asp:Label ID="Label7" Text="(Leave blank for open ended)" runat="server" CssClass="labelText" />
            </div>
        </div>
        <div id="pnlMenuDiscountMenus" class="row" runat="server">
            <div class="col-md-12">
                <asp:Label ID="lblMenuDiscountMenus" Text="Assigned To Menu Path:" runat="server" CssClass="labelText" />
                <asp:Label ID="lblMenuDiscountMenuPath" runat="server" CssClass="labelText" />
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <asp:Label Width="80px" ID="Label2" Text="Item Level:" runat="server" CssClass="labelText" />
                <asp:CheckBox ID="chkItemLevelDiscounts" runat="server" CssClass="labelText" Checked="true" OnCheckedChanged="chkItemLevelDiscounts_CheckedChanged" AutoPostBack="true" />
                <asp:Label ID="Label5" Text="if checked, allows a discount to be applied to individual items on the order" runat="server" CssClass="labelText" />
            </div>
        </div>
        <asp:Panel ID="tabSelectedItems" runat="server">
            <br />
            <div class="row">
                <div class="col-md-12">
                    <div class="editorTitle">
                        <asp:Label ID="Label1" runat="server" Text="Select Specific Items to Discount (optional)" CssClass="editorTitleText"></asp:Label>
                    </div>
                </div>
            </div>

            <div id="itemsDualList" runat="server" class="row">
                <div class="col-sm-5">
                    <asp:Label ID="lblAvailableItems" runat="server" Text="Available Items" CssClass="labelHeaderText"></asp:Label>
                    <br />
                    <asp:ListBox ID="lbAvailableItems" runat="server" Width="100%" Height="300px" SelectionMode="Multiple" CssClass="dataText"></asp:ListBox>
                </div>
                <div class="col-sm-2" style="align-content: center; text-align: center; display: block;">
                    <br />
                    <asp:Button ID="Button1" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                        BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt"
                        ForeColor="#284775" Text=">" Width="45px" OnClick="btnAdd_Click" />
                    <br />
                    <asp:Button ID="btnRemove" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC" BorderStyle="Solid"
                        BorderWidth="1px" Font-Size="8pt" ForeColor="#284775"
                        Text="<" Width="45px" OnClick="btnRemove_Click" />

                </div>
                <div class="col-sm-5">
                    <asp:Label ID="lblSelectedItems" runat="server" CssClass="labelHeaderText" Text="Discounted Items"></asp:Label>
                    <br />
                    <asp:ListBox ID="lbSelectedItems" runat="server" Width="100%" Height="300px" SelectionMode="Multiple" CssClass="dataText"></asp:ListBox>
                </div>
            </div>
        </asp:Panel>

        <asp:Panel ID="PanelRoles" runat="server" Width="100%">
            <br />
            <div class="row">
                <div class="col-md-12">
                    <div class="editorTitle">
                        <asp:Label ID="LabelRoles" runat="server" Text="Valid Roles For Discount" CssClass="editorTitleText"></asp:Label>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Label ID="Label3" runat="server" Text="Role:" CssClass="labelText" />
                    &nbsp;
                                    <asp:DropDownList ID="DropDownListRoles" runat="server" CssClass="dataText" MaxLength="100" Rows="1" Columns="25" />

                    &nbsp;
                                    <asp:Button ID="ButtonRoles" Width="90px" Text="Add"
                                        runat="server" OnClick="ButtonRoles_Click" CssClass="labelText" />
                </div>
            </div>

            <div class="row">
                <div class="col-md-12">

                    <telerik:RadGrid ID="RadGridRoles" runat="server" OnNeedDataSource="RadGridRoles_NeedDataSource"
                        AllowPaging="false" AllowSorting="false" OnDeleteCommand="RadGridRoles_DeleteCommand"
                        OnInsertCommand="RadGridRoles_InsertCommand" AllowFilteringByColumn="false"
                        GridLines="Horizontal" OnCancelCommand="RadGridRoles_CancelCommand"
                        EnableEmbeddedSkins="false" Skin="NEXTEP">
                        <MasterTableView CommandItemDisplay="None" CommandItemSettings-ShowAddNewRecordButton="false"
                            AutoGenerateColumns="false" DataKeyNames="ID" BorderStyle="None"
                            InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms">
                            <Columns>
                                <telerik:GridBoundColumn DataField="ID" ReadOnly="true" Visible="false" UniqueName="ID" />

                                <telerik:GridBoundColumn DataField="Text" ItemStyle-HorizontalAlign="Left"
                                    ItemStyle-Width="125px" HeaderText="Role" UniqueName="RoleText" />

                                <telerik:GridTemplateColumn ItemStyle-Width="20px">
                                    <ItemTemplate>
                                        <asp:ImageButton ID="rgDeleteRole" runat="server" CommandArgument='<%# Eval("ID") %>' OnClick="rgDeleteRole_Click" ImageUrl="~/Images/delete.png" AlternateText="Delete" />
                                    </ItemTemplate>
                                </telerik:GridTemplateColumn>
                            </Columns>
                        </MasterTableView>
                    </telerik:RadGrid>
                </div>
            </div>
        </asp:Panel>


        <div class="row">
            <div class="col-md-12">
                <asp:Button ID="okButton" runat="server" Text="OK" OnClick="okButton_Click" CssClass="labelText" />
            </div>
        </div>
    </div>


</asp:Content>
