<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LocationDropdown.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.LocationDropdown" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<%@ Register Src="LocationSupportLevel.ascx" TagName="LocationSupportLevel" TagPrefix="uc1" %>
<div class="locationContainer">
    <asp:Label ID="lblL" runat="server" CssClass="pathNodes" Text="Location:"  />&nbsp;
 <telerik:RadComboBox runat="server" ID="cmbL" 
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
        DataValueField="LocationId"

        OnDataBound="cmbL_DataBound" 
        OnItemDataBound="cmbL_ItemDataBound"
        OnItemsRequested="cmbL_ItemsRequested"
        EnableEmbeddedSkins="false"
        Skin="NEXTEP"

        IsCaseSensitive="false"
       
        ViewStateMode="Enabled"
        OnPreRender="cmbL_PreRender"
        AutoPostBack="true"

        OnSelectedIndexChanged="cmbL_SelectedIndexChanged"
        OnClientSelectedIndexChanged="LocationDropown_IndexChanged"

        DropDownWidth="280px"
       
        CssClass="locationDropdown"
      
        >
    </telerik:RadComboBox>
</div>
<telerik:RadToolTip ID="cmbLtt" runat="server" TargetControlID="cmbL" Position="TopLeft" Text="" Animation="Fade" AutoCloseDelay="100000" ></telerik:RadToolTip>