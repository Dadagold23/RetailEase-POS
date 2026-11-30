<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="PromotionAvailabilityPrompt.ascx.cs"
    Inherits="NEXTEP.Gateway.WebControls.PromotionAvailabilityPrompt" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<script type="text/javascript" language="javascript">
   
    function ChkTimeAvailable() {
        var cb = document.getElementById('<%= chkTimeAvailable.ClientID %>');

        if (cb.checked) {
            $('#<%= timeRow.ClientID %>').show();
            $('#<%= timeRow2.ClientID %>').show();
        }
        else
        {
            $('#<%= timeRow.ClientID %>').hide();
            $('#<%= timeRow2.ClientID %>').hide();
        }
    }

    function Edit(id) {
        __doPostBack("<%= btnSaveEdit.ClientID %>", id);

        return false;
    }

    function Delete(id) {
        if(confirm("Delete this availability entry?"))
        {
            __doPostBack("<%= btnSaveDelete.ClientID %>", id);
        }
        return false;
    }

</script>
<div style="display: none">
    <asp:Button ID="btnSaveEdit" runat="server" />
    <asp:Button ID="btnSaveDelete" runat="server" />
    <asp:Button ID="btnSaveNew" runat="server" />
</div>
<asp:Panel ID="pnlArea" runat="server" Width="350px">
    <table style="text-align: left"  >
        <tr>
            <td>
                <telerik:RadComboBox runat="server" ID="cmbPrintJobTime" EmptyMessage="" Width="300px"
                    MarkFirstMatch="true" EnableLoadOnDemand="false" EnableItemCaching="false" CssClass="dataText"
                    ShowMoreResultsBox="false" EnableVirtualScrolling="false" HighlightTemplatedItems="true"
                    AppendDataBoundItems="false" EnableEmbeddedSkins="false" Skin="NEXTEP" DataTextField="Name"
                    DataValueField="Id" RegisterWithScriptManager="true" OnDataBound="cmbPrintJobTime_DataBound"
                    OnItemDataBound="cmbPrintJobTime_ItemDataBound" OnItemsRequested="cmbPrintJobTime_ItemsRequested"
                    OnPreRender="cmbPrintJobTime_PreRender" CloseDropDownOnBlur="true">
                    <ItemTemplate>
                        <ul>
                            <li class="icpcol1">
                                <%# DataBinder.Eval(Container.DataItem, "Name")%></li>
                            <li class="icpcol2">
                                <asp:ImageButton ID="ibEdit" runat="server" ToolTip="Click to edit name" CommandName="editprintjobtime"
                                    ImageUrl="~/Images/update.png" />
                                <asp:ImageButton ID="ibDelete" runat="server" ToolTip="Click to delete" CommandName="deleteprintjobtime"
                                    ImageUrl="~/Images/delete.png" />
                            </li>
                        </ul>
                    </ItemTemplate>
                </telerik:RadComboBox>
                &nbsp;<asp:ImageButton ID="ibNewPrintJobTime" runat="server" ToolTip="Click to add new availability"
                    CommandName="newprintjobtime" ImageUrl="~/Images/add.png" />
            </td>
        </tr>
    </table>
</asp:Panel>
<asp:Panel ID="pnlPopups" runat="server">
    <cc1:ModalPopupExtender ID="mpePopup" runat="server" PopupControlID="pnlPopupMenu"
        BackgroundCssClass="modalBackground" CancelControlID="btnPopupCancel"
        Drag="true" PopupDragHandleControlID="trPopupTitleBar" TargetControlID="ibNewPrintJobTime">
    </cc1:ModalPopupExtender>
    <asp:Panel ID="pnlPopupMenu" runat="server" Style="display: none" Width="400px" BorderStyle="Double"
        CssClass="editContainer" BackColor="#E0E0E0">
        <div style="padding:5px">
            <table style="width:100%">
                <tr class="editorTitle" id="trPopupItemTestTitleBar">
                    <td colspan="4">
                        <asp:Label ID="Label9" runat="server" Text="Availability Time Entry" CssClass="editorTitleText"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td colspan="4">
                        <asp:Label ID="lblError" Text="An Availability with that name already exists." runat="server" CssClass="labelText" ForeColor="Red" Visible="false"/>
                    </td>
                </tr>
                <tr>
                    <td class="emptySeperator" colspan="4">
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblTimeAlias" Text="Name:" runat="server" CssClass="labelText"></asp:Label>
                    </td>
                    <td colspan="3">
                        <asp:TextBox ID="txtTimeAlias" runat="server" CssClass="dataText"></asp:TextBox>&nbsp;
                        <asp:CustomValidator id="CustomValidator1" runat="server" OnServerValidate="TextValidate" ControlToValidate="txtTimeAlias" ErrorMessage="Duplicate name already exists">*</asp:CustomValidator>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtTimeAlias" Display="Dynamic" ErrorMessage="Enter a name for the availability">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td style="width:100px" ><asp:Label ID="lblStartDate" runat="server" CssClass="labelText" Text="Start Date/Time:" />&nbsp;</td>
                    <td>
                        <telerik:RadDateTimePicker ID="txtStartDate" runat="server" ZIndex="90000" />&nbsp;
                    </td>
                    <td colspan="2">
                        <asp:RequiredFieldValidator ID="validStartDate1" runat="server" ControlToValidate="txtStartDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy">*</asp:RequiredFieldValidator>
                    </td>
                </tr>
                <tr>
                    <td style="width:100px"><asp:Label ID="lblEndDate" runat="server" CssClass="labelText" Text="End Date:" /></td>
                    <td>
                        <telerik:RadDateTimePicker ID="txtEndDate" runat="server" ZIndex="90000" />&nbsp;
                    </td>
                    <td colspan="2">
                        <asp:RequiredFieldValidator ID="validEndDate1" runat="server" ControlToValidate="txtEndDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy">*</asp:RequiredFieldValidator>
                        <asp:CompareValidator ID="validEndDate3" runat="server" ControlToCompare="txtStartDate" ControlToValidate="txtEndDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is greater than or equal to Start Date." Operator="GreaterThanEqual">*</asp:CompareValidator>   
                    </td>
                </tr>
                <tr>
                    <td class="emptySeperator" colspan="4">
                    </td>
                </tr>
                <tr>
                    <td colspan="1"><asp:Label ID="lblTime" runat="server" CssClass="labelText" Text="Time available:" Font-Bold="true"/></td>
                    <td colspan="1"><asp:CheckBox ID="chkTimeAvailable" runat="server" Checked="false" onclick="ChkTimeAvailable()"  CausesValidation="false"/></td>
                    <td colspan="2"><asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="pickerFromTime" ControlToValidate="pickerToTime" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is greater than or equal to Start Date." Operator="GreaterThanEqual">*</asp:CompareValidator></td>
                </tr>
                <tr id="timeRow" runat="server" style="display:none">
                    <td>
                        <asp:Label ID="lblFromTime" runat="server" CssClass="labelText" Text="From:" />&nbsp;
                    </td>
                    <td colspan="3">
                        <telerik:RadTimePicker ID="pickerFromTime" runat="server" ZIndex="90000"/>
                    </td>
                </tr>
                <tr id="timeRow2" runat="server" style="display:none">
                    <td>
                        <asp:Label ID="lblToTime" runat="server" CssClass="labelText" Text="To:" />&nbsp;
                    </td>
                    <td colspan="3">
                        <telerik:RadTimePicker ID="pickerToTime" runat="server" ZIndex="90000"/>
                    </td>
                </tr>
                <tr id="timeRowSeperator" runat="server" style="display:none">
                    <td class="emptySeperator" colspan="4">
                    </td>
                </tr>
                <tr><td colspan="4"><asp:Label ID="lblDays" runat="server" CssClass="labelText" Text="Days available:" Font-Bold="true"/></td></tr>
                <tr>
                    <td style="width:80px"><asp:Label ID="lblMonday" runat="server" CssClass="labelText" Text="Monday" /></td>
                    <td><asp:CheckBox ID="chkMonday" Checked="true" runat="server" /></td>
                    <td style="width:80px"><asp:Label ID="lblTuesday" runat="server" CssClass="labelText" Text="Tuesday" /></td>
                    <td><asp:CheckBox ID="chkTuesday" Checked="true" runat="server" /></td>
                </tr>
                <tr>
                    <td style="width:80px"><asp:Label ID="lblWednesday" runat="server" CssClass="labelText" Text="Wednesday" /></td>
                    <td><asp:CheckBox ID="chkWednesday" Checked="true" runat="server" /></td>
                    <td style="width:80px"><asp:Label ID="lblThursday" runat="server" CssClass="labelText" Text="Thursday" /></td>
                    <td><asp:CheckBox ID="chkThursday" Checked="true" runat="server" /></td>
                </tr>
                <tr>
                    <td style="width:80px"><asp:Label ID="lblFriday" runat="server" CssClass="labelText" Text="Friday" /></td>
                    <td><asp:CheckBox ID="chkFriday" Checked="true" runat="server" /></td>
                    <td style="width:80px"><asp:Label ID="lblSaturday" runat="server" CssClass="labelText" Text="Saturday" /></td>
                    <td><asp:CheckBox ID="chkSaturday" Checked="true" runat="server" /></td>
                </tr>
                <tr>
                    <td style="width:80px"><asp:Label ID="lblSunday" runat="server" CssClass="labelText" Text="Sunday" /></td>
                    <td><asp:CheckBox ID="chkSunday" Checked="true" runat="server" /></td>
                </tr>
            </table>
        </div>
        <div style="float: right">
            <asp:Button ID="btnPopupOk" runat="server" Text="OK" OnClick="btnPopupOk_Click" CssClass="toolbarButton" />
            &nbsp;
            <asp:Button ID="btnPopupCancel" runat="server" Text="Cancel" CausesValidation="False" OnClick="btnPopupCancel_Click" CssClass="toolbarButton" />
        </div>
    </asp:Panel>
</asp:Panel>
