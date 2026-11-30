<%@ Control Language="C#" AutoEventWireup="false" CodeBehind="CorporateItemOverrides.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.CorporateItemOverrides" %>
<asp:hiddenfield ID="hdnCurrentMenuItemIdentifier" runat="server"/>
<asp:GridView ID="dgCorpItemDiffs" runat="server" AutoGenerateColumns="false" AllowCustomPaging="True" CssClass="table table-condensed table-striped table-bordered" GridLines="Both" Width="100%" OnRowCommand="dgCorpItemDiffs_OnRowCommand" OnPreRender="dgCorpItemDiffs_OnPreRender" OnDataBound="dgCorpItemDiffs_OnDataBound" AllowPaging="false">
    <Columns>
        <asp:BoundField DataField="TabName" HeaderText="Tab" ItemStyle-Width="25%"/>
        <asp:BoundField DataField="FieldFriendlyName" HeaderText="Field Name" ItemStyle-Width="25%"/>
        <asp:BoundField DataField="ThisValue" HeaderText="Override Value" ItemStyle-Width="25%"/>
        <asp:BoundField DataField="ParentValue" HeaderText="Parent Value" ItemStyle-Width="25%"/>
        <asp:TemplateField HeaderStyle-Width="40">
            <ItemTemplate>
                <asp:HiddenField ID="hdnVisible" runat="server" Value='<%# Eval("Visible") %>' />
                <asp:HiddenField ID="hdnRowCanBeDeleted" runat="server" Value='<%# Eval("RowCanBeDeleted") %>' />
                <asp:HiddenField ID="hdnTableName" runat="server" Value='<%# Eval("TableName") %>' />
                <asp:HiddenField ID="hdnLangId" runat ="server" Value='<%# Eval("LanguageId") %>' />
                <asp:HiddenField ID="hdnParentValue" runat ="server" Value='<%# Eval("ParentHiddenValue") %>' />
                <asp:HiddenField ID="hdnThisValue" runat ="server" Value='<%# Eval("ThisHiddenValue") %>' />
                <asp:ImageButton ID="lnkDeleteCorpOverride" runat="server" CausesValidation="false" CommandName="DeleteCorpOverride" CssClass="btn"
                                 AlternateText='Delete Corporate Item Override' CommandArgument='<%#$"{Eval("ColumnName")}|@|{Eval("TableName")}|@|{Eval("ParentValue")}|@|{Eval("ThisValue")}|@|{Eval("FieldFriendlyName")}|@|{Eval("LanguageId")}|@|{Eval("ThisHiddenValue")}|@|{Eval("ParentHiddenValue")}"%>' ImageUrl="~/Images/Delete.png"  OnClientClick="return confirm('Are you sure you want to delete this item override?')">
                </asp:ImageButton>
            </ItemTemplate>
        </asp:TemplateField>
    </Columns>
</asp:GridView>
