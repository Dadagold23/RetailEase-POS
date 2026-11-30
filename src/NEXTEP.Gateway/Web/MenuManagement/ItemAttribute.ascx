<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ItemAttribute.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ItemAttribute" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

     <table style="width:100%; padding:0 0 0 0; margin:0 0 0 0;"  >
    <tr>
        <td style="width:100px">
            <asp:Label ID="SortByLabel" CssClass="labelText" Text="Sort By: " runat="server"/>
        </td>
        <td >
            <asp:DropDownList ID="SortByDropdown" runat="server" OnSelectedIndexChanged="DropdownChanged" AutoPostBack="true">
                <asp:ListItem Selected="True" Value="Name" Text="Name" />
                <asp:ListItem Value="Attribute" Text="Attribute" />
                <asp:ListItem Value="Popularity" Text="Popularity" />
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td style="width:100px">
            <asp:Label ID="AttributeNameLabel" CssClass="labelText" Visible="false" runat="server" Text="Attribute Name: " />
        </td>
        <td>
            <asp:TextBox ID="txtName" Visible="false" runat="server" CssClass="dataText" MaxLength="32" Rows="1" Columns="22"/>
        </td>
    </tr>
     <cc1:AutoCompleteExtender ID="extAttrName" runat="server"  BehaviorID="extAttrName"
                    ServicePath="MenuManagement.asmx" ServiceMethod="GetItemAttributeNames"
                    TargetControlID="txtName"
                    CompletionSetCount="100" MinimumPrefixLength="0"
                    CompletionInterval="150"
                    CompletionListCssClass="autoListContainer"
                    CompletionListItemCssClass="autoList"
                    CompletionListHighlightedItemCssClass="autoListSelected"
                    FirstRowSelected="True" UseContextKey="true" ContextKey="true"></cc1:AutoCompleteExtender>
     </table>
