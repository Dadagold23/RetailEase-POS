<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MenuPrompt.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.MenuPrompt" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<telerik:RadComboBox runat="server" ID="cmbMenu" 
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
    DataValueField="Id"

    OnDataBound="cmbMenu_DataBound" 
    OnItemDataBound="cmbMenu_ItemDataBound"
    OnItemsRequested="cmbMenu_ItemsRequested"
    EnableEmbeddedSkins="false"
    Skin="NEXTEP"
    IsCaseSensitive="false"
    ViewStateMode="Enabled"
    OnPreRender="cmbMenu_PreRender"
    AutoPostBack="false"
    OnSelectedIndexChanged="cmbMenu_SelectedIndexChanged"
    DropDownWidth="280px"
    CssClass="locationDropdown"
    ItemsPerRequest="200"
    ShowDropDownOnTextboxClick="true"

    >
</telerik:RadComboBox>

<asp:RequiredFieldValidator ID="rfMenu"  runat="server" ControlToValidate="cmbMenu" 
										Display="None" ErrorMessage="Menu is required." ></asp:RequiredFieldValidator>
<cc1:ValidatorCalloutExtender ID="vceMenu" runat="server" TargetControlID="rfMenu">
</cc1:ValidatorCalloutExtender>

<asp:ImageButton ID="btnGoToMenuItems" runat="server" ImageUrl="~/Images/Menu Items.png" OnClick="btnGoToMenuItems_Click" ToolTip="Go to Menu Items" />
<asp:ImageButton ID="btnMenuPromptAddMenu" CausesValidation="false" ClientIDMode="Static" runat="server" ImageUrl="~/Images/Add Menu.png" OnClick="btnAddMenu_Click" ToolTip="Add Menu" />
