<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="PrintJobTimePrompt.ascx.cs"
    Inherits="NEXTEP.Gateway.WebControls.PrintJobTimePrompt" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<script type="text/javascript" language="javascript">
    
    function Edit(id) {
        __doPostBack("<%= btnSaveEdit.ClientID %>", id);

        return false;
    }

    function Delete(id) {
        if(confirm("Delete this print job time entry?"))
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
                &nbsp;<asp:ImageButton ID="ibNewPrintJobTime" runat="server" ToolTip="Click to add new print job time"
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
    <asp:Panel ID="pnlPopupMenu" runat="server" Style="display: none" Width="365px" BorderStyle="Double"
        CssClass="editContainer" BackColor="#E0E0E0">
        <div>
            <table style="width:100%">
                <tr class="editorTitle" id="trPopupItemTestTitleBar">
                    <td colspan="2">
                        <asp:Label ID="Label9" runat="server" Text="Print Job Time Entry" CssClass="editorTitleText"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td class="emptySeperator" colspan="2">
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblTimeAlias" Text="Time:" runat="server" CssClass="labelText"></asp:Label>
                    </td>
                    <td>
                        <asp:TextBox ID="txtTimeAlias" runat="server" CssClass="dataText"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblStartTime" runat="server" Text="Start:" CssClass="labelText"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTimePicker ID="radStartTime" runat="server" SkinID="NEXTEP" ZIndex="25000" CssClass="dataText" />
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="lblEndTime" runat="server" Text="End:" CssClass="labelText"></asp:Label>
                    </td>
                    <td>
                        <telerik:RadTimePicker ID="radEndTime" runat="server" SkinID="NEXTEP" ZIndex="25000" CssClass="dataText">
                            <TimeView ID="TimeView1" runat="server">
                            </TimeView>
                        </telerik:RadTimePicker>
                        <input id="hdnPrintJobTimeId" runat="server" type="hidden" />
                    </td>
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
