<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LogBookEditForm.ascx.cs" Inherits="NEXTEP.Gateway.Web.LocationMaintenance.LogBookEditForm" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<div style="width: 100%" class="pageToolbar">
    <div>
        <div style="display: inline-block; vertical-align:top">
            <asp:Label ID="lblNote" runat="server" CssClass="labelText" Text="Note:" />&nbsp;
        </div>
        <div style="display: inline-block; width:85%">
            <asp:TextBox ID="txtNote" runat="server" Text="" TextMode="MultiLine" Width="100%" />
            <asp:RequiredFieldValidator ID="RequiredFieldValidator1"  ControlToValidate="txtNote" ErrorMessage="Notes cannot be empty" Text="*" runat="server" />
        </div>
    </div>
    <div style="margin-top: 5px; margin-bottom: 10px;">
        <div style="display: inline-block; vertical-align:top">
            <asp:Label ID="lblSupportFlag" runat="server" CssClass="labelText" Text="Email to nextepsupport@globalpay.com:" />&nbsp;
        </div>
        <div style="display: inline-block;">
            <asp:CheckBox ID="cbxSupportFlag" runat="server" />
        </div>
    </div>
    <div style="margin-bottom: 5px;">
        <div style="display: inline-block;">
            <asp:HiddenField ID="hfEntryId" runat="server" />
            <asp:HiddenField ID="hfTransactionID" runat="server" />
            <asp:Button ID="btnSave" CommandName="PerformInsert" Width="80px" Text="Save" runat="server" />
        </div>
        <div style="display: inline-block;">
            <asp:Button ID="btnCancel" CommandName="Cancel" Width="80px" Text="Cancel" runat="server" CausesValidation="false" />
        </div>
    </div>
</div>