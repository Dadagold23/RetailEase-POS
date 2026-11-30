<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ItemPrompt.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ItemPrompt" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<telerik:RadComboBox runat="server" ID="cmbItem" 
    EmptyMessage="" 
    MaxHeight="600px"
    SortCaseSensitive="true"
    MarkFirstMatch="true" 
    EnableLoadOnDemand="true"
    EnableItemCaching="false"
    ErrorMessage="An error has occurred. Ensure that you are still logged in."
    ShowMoreResultsBox="true"
    EnableVirtualScrolling="false"
     
    HighlightTemplatedItems="true"  
    AppendDataBoundItems="false"
    DataTextField="Name" 
    DataValueField="POSID"

    OnDataBound="cmbItem_DataBound" 
    OnItemDataBound="cmbItem_ItemDataBound"
    OnItemsRequested="cmbItem_ItemsRequested"
    EnableEmbeddedSkins="false"
    Skin="NEXTEP"
    IsCaseSensitive="false"
    ViewStateMode="Enabled"
    OnPreRender="cmbItem_PreRender"
    AutoPostBack="false"
    DropDownWidth="280px"
    CssClass="locationDropdown"
    ItemRequestTimeout="500"
    >
</telerik:RadComboBox>

 <asp:Image ImageUrl="~/Images/warning_small.gif" ID="warningImage"  runat="server" Style="visibility:hidden" Title="Warning" />
&nbsp;

<asp:RequiredFieldValidator ID="rfItem"  runat="server" ControlToValidate="cmbItem" 
										Display="None" ErrorMessage="Item is required." ></asp:RequiredFieldValidator>
<cc1:ValidatorCalloutExtender ID="vceItem" runat="server" TargetControlID="rfItem">
</cc1:ValidatorCalloutExtender>