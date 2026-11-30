<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GuestAccountTypePrompt.ascx.cs" Inherits="NEXTEP.Gateway.Web.AccountManagement.GuestAccountTypePrompt" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<telerik:RadComboBox runat="server" ID="cmbAccountType"
        EmptyMessage="" 
        Width="360px" 
        MarkFirstMatch="true" 
        EnableLoadOnDemand="false"
        EnableItemCaching="false"
        CssClass="dataText"
        ShowMoreResultsBox="false"
        EnableVirtualScrolling="false"

        HighlightTemplatedItems="true"  
        AppendDataBoundItems="false"
        EnableEmbeddedSkins="false"
        Skin="NEXTEP"
        DataTextField="Name" 
        DataValueField="LocalTypeId"

        RegisterWithScriptManager="true"
        
        OnDataBound="cmbAccountType_DataBound" 
        OnItemsRequested="cmbAccountType_ItemsRequested"
        OnPreRender="cmbAccountType_PreRender" 
        CloseDropDownOnBlur="true"
        OnSelectedIndexChanged="cmbAccountType_SelectedIndexChanged"
        OnClientDropDownOpening="cmbAccountType_ClientDropDownOpening"
        AutoPostBack="true"
        CausesValidation="false">
           
    <ItemTemplate>
        <table style="width:100%">
            <tr>
                <td style="">
                    <%# DataBinder.Eval(Container.DataItem, "Name")%>
                </td>
                <td style="text-align:right; text-wrap:none;width:90px; vertical-align:middle">
                    <%# DataBinder.Eval(Container.DataItem, "UsageName")%>
                </td>
            </tr>
        </table>
    </ItemTemplate>
</telerik:RadComboBox>


