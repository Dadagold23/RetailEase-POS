<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LocationProjectEdit.ascx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.LocationProjectEdit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<br />

<script type="text/javascript">



</script>

<div class="pageToolbar" style="padding-top: 10px; padding-bottom: 10px">
    <div class="row">
        <div class="col-sm-12">
            <div class="editorTitle">
                <asp:ImageButton ID="lnkDelete" runat="server" Width="16px" Height="16px" CommandName="Delete" ImageUrl="~/images/Delete.png" Visible="true"
                    ToolTip="Click to remove project" OnClientClick="return confirm('Delete this Project?')" />

                &nbsp;
                <asp:Label ID="lblPopupTitle" runat="server" Text="Project Agreement" CssClass="editorTitleText"></asp:Label>
            </div>
        </div>
    </div>

    <div class="row">
        <div class="col-sm-6">
            <table style="width: 100%">
                <tr>
                    <td style="text-align: left; width: 150px">
                        <asp:Label ID="lblSearch" runat="server" CssClass="labelText" Text="Project ID:" />&nbsp;
                    </td>
                    <td style="text-align: left">
                        <asp:TextBox ID="txtProjectId" runat="server" MaxLength="20" Width="150px" CssClass="dataText"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" CssClass="labelText" Text="Project Type:" />&nbsp;</td>
                    <td>
                        <asp:DropDownList ID="ddlType" runat="server" CssClass="dataText" DataTextField="Name" DataValueField="LocationProjectTypeId">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label2" runat="server" CssClass="labelText" Text="Description:" />&nbsp;</td>
                    <td>
                        <asp:TextBox ID="txtDescription" runat="server" CssClass="dataText" Width="150px" TextMode="MultiLine" Rows="2"></asp:TextBox>
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="lblStartDate" runat="server" CssClass="labelText" Text="Close Date:" />&nbsp;</td>
                    <td>
                        <telerik:RadDatePicker ID="rdpClosedDate" DateFormat="MM/dd/yyyy" runat="server" Width="100px"
                            CssClass="dataText" SkinID="NEXTEP">
                        </telerik:RadDatePicker>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label3" runat="server" CssClass="labelText" Text="Vertical:" />&nbsp;</td>
                    <td>
                        <asp:DropDownList ID="ddlVertical" runat="server" CssClass="dataText" DataTextField="Name" DataValueField="LocationProjectVerticalId">
                        </asp:DropDownList>
                    </td>
                </tr>

                <tr>
                    <td>
                        <asp:Label ID="Label14" runat="server" CssClass="labelText" Text="Sales Rep:" />&nbsp;</td>
                    <td>
                        <asp:DropDownList ID="ddlSalesRep" runat="server" CssClass="dataText" DataTextField="Name" DataValueField="UserId" OnSelectedIndexChanged="ddlSalesRep_SelectedIndexChanged" AutoPostBack="true">
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label16" runat="server" CssClass="labelText" Text="Commission:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox Width="100px" ID="txtCommission" runat="server" MinValue="-100" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="100" Type="Percent" CssClass="dataText">
                            <NumberFormat DecimalDigits="2" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
            </table>
        </div>
        <div class="col-sm-6">
            <table>
                <tr>
                    <td style="text-align: left; width: 150px">
                        <asp:Label ID="Label4" runat="server" CssClass="labelText" Text="One-Time Fees:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtOneTimeFee" runat="server" MinValue="-9999999" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setFees">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label5" runat="server" CssClass="labelText" Text="One-Time Discount:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtOneTimeDiscount" runat="server" 
                            MinValue="-9999999" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setFees">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label15" runat="server" CssClass="labelText" Text="One-Time Subtotal:" />&nbsp;</td>
                    <td style="text-align: right">
                        <asp:Label ClientIDMode="Static" ID="lblOneTimeSubtotal" runat="server" CssClass="labelHeaderText" Text="$0.00" />
                    </td>
                </tr>
                <tr>
                    <td>&nbsp;</td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label17" runat="server" CssClass="labelText" Text="Annual Fees:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox ClientIDMode="Static" Width="100px" ID="txtAnnualFee" runat="server" MinValue="-9999999" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setFees">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label18" runat="server" CssClass="labelText" Text="Annual Discount:" />&nbsp;</td>
                    <td>
                        <telerik:RadNumericTextBox Width="100px" ID="txtAnnualDiscount" ClientIDMode="Static" runat="server" MinValue="-9999999" EnabledStyle-HorizontalAlign="Right"
                            MaxValue="9999999" Type="Currency" CssClass="dataText" ClientEvents-OnValueChanged="setFees">
                            <NumberFormat DecimalDigits="0" />
                        </telerik:RadNumericTextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label19" runat="server" CssClass="labelText" Text="Annual Subtotal:" />&nbsp;</td>
                    <td style="text-align: right">
                        <asp:Label ClientIDMode="Static" ID="lblAnnualSubtotal" runat="server" CssClass="labelHeaderText" Text="$0.00" />
                    </td>
                </tr>
            </table>
        </div>
    </div>
    <div class="row">
        <div class="col-sm-1"></div>
        <div class="col-sm-10">
            <telerik:RadGrid ID="grdInvoices" runat="server" Width="100%" AllowPaging="true" AllowSorting="false"
                OnNeedDataSource="grdInvoices_NeedDataSource"
                OnDeleteCommand="grdInvoices_DeleteCommand"
                OnInsertCommand="grdInvoices_InsertCommand"
                OnUpdateCommand="grdInvoices_UpdateCommand"
                OnItemCommand="grdInvoices_ItemCommand"
                OnItemCreated="grdInvoices_ItemCreated"
                PageSize="100" GridLines="Horizontal" EnableEmbeddedSkins="false" AllowFilteringByColumn="false" Skin="NEXTEP"
                ShowFooter="false" AllowMultiRowEdit="false">

                <MasterTableView CommandItemDisplay="Bottom" CommandItemSettings-ShowAddNewRecordButton="true"
                    AutoGenerateColumns="false" DataKeyNames="LocationProjectInvoiceId,LocationProjectId" BorderStyle="None"
                    InsertItemPageIndexAction="ShowItemOnLastPage" EditMode="EditForms"
                    InsertItemDisplay="Bottom"
                    Enabled="<%# (CurrentUser.GetRights(NEXTEP.Gateway.Common.Enumerations.Permissions.CustomerMaintenance_LocationSales) == NEXTEP.Gateway.Common.Enumerations.PermissionRights.Full) %>">
                    <Columns>

                        <telerik:GridTemplateColumn HeaderText="Inv. #" SortExpression="Number" ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" CommandName="Edit" CausesValidation="False" CommandArgument='<%# Eval("LocationProjectInvoiceId") %>' Width="120px" runat="server" Text='<%# Eval("Number") %>'></asp:LinkButton>
                            </ItemTemplate>
                            <FooterTemplate>
                                Total
                            </FooterTemplate>
                        </telerik:GridTemplateColumn>


                        <telerik:GridTemplateColumn HeaderText="Inv. Date" SortExpression="InvoiceDate"
                            ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <%# (DataBinder.Eval(Container.DataItem, "InvoiceDate") == DBNull.Value) ? string.Empty : ((DateTime)DataBinder.Eval(Container.DataItem, "InvoiceDate")).ToString("MM/dd/yyyy") %>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>


                        <telerik:GridTemplateColumn DataField="Amount" HeaderText="Amount"
                            SortExpression="Amount" UniqueName="Amount"
                            ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right"
                            FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# "$" + decimal.Parse(DataBinder.Eval(Container.DataItem, "Amount").ToString()).ToString("##,###,###") %>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Paid Date" SortExpression="PaidDate"
                            ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <%# (DataBinder.Eval(Container.DataItem, "PaidDate") == DBNull.Value) ? string.Empty : ((DateTime)DataBinder.Eval(Container.DataItem, "PaidDate")).ToString("MM/dd/yyyy") %>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>


                        <telerik:GridTemplateColumn DataField="CommissionPercent" HeaderText="Comm. %"
                            SortExpression="CommissionPercent" UniqueName="CommissionPercent"
                            ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right"
                            FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# decimal.Parse(DataBinder.Eval(Container.DataItem, "CommissionPercent").ToString()).ToString("##.##") + "%" %>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn DataField="CommissionAmount" HeaderText="Comm. $"
                            SortExpression="CommissionAmount" UniqueName="CommissionAmount"
                            ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right"
                            FooterStyle-HorizontalAlign="Right">
                            <ItemTemplate>
                                <%# "$" + decimal.Parse(DataBinder.Eval(Container.DataItem, "CommissionAmount").ToString()).ToString("##,###,###") %>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Comm. Pd." SortExpression="CommissionPaidDate"
                            ItemStyle-HorizontalAlign="Left">
                            <ItemTemplate>
                                <%# (DataBinder.Eval(Container.DataItem, "CommissionPaidDate") == DBNull.Value) ? string.Empty : ((DateTime)DataBinder.Eval(Container.DataItem, "CommissionPaidDate")).ToString("MM/dd/yyyy") %>
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>


                    </Columns>
                    <CommandItemSettings AddNewRecordText="Add Invoice" ShowAddNewRecordButton="true"
                        ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png" />

                    <EditFormSettings UserControlName="LocationProjectInvoiceEdit.ascx"
                        EditFormType="WebUserControl" InsertCaption="New Invoice"
                        EditColumn-UpdateText="Edit">
                    </EditFormSettings>
                </MasterTableView>
            </telerik:RadGrid>
        </div>
        <div class="col-sm-1"></div>
    </div>
    <div class="row" style="padding-top: 20px">
        <div class="col-sm-12">
            <asp:Button ID="btnSave" CommandName="PerformInsert" Width="60px"
                Text="OK" runat="server" />
            &nbsp;
            <asp:Button ID="btnCancel" CommandName="Cancel" Width="60px"
                Text="Cancel" runat="server" />

        </div>
    </div>
</div>
