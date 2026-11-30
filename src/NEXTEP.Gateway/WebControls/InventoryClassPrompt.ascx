<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="InventoryClassPrompt.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.InventoryClassPrompt" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
 <telerik:RadComboBox runat="server" ID="cmbInventory" Height="190px"
    EmptyMessage="Select An Inventory Class" 
            Width="250px" 
            MarkFirstMatch="true" 
            EnableLoadOnDemand="true"
            EnableItemCaching="false"
          
            ShowMoreResultsBox="true"
            EnableVirtualScrolling="true"

            HighlightTemplatedItems="true"  
            AppendDataBoundItems="false"
            DataTextField="Name" DataValueField="InventoryClassId"
        OnDataBound="cmbInventory_DataBound" OnItemDataBound="cmbInventory_ItemDataBound"
        OnItemsRequested="cmbInventory_ItemsRequested"
        EnableEmbeddedSkins="false"
        Skin="NEXTEP"

        OnClientSelectedIndexChanged=""
        
        OnPreRender="cmbInventory_PreRender"
        AutoPostBack="true"
        OnSelectedIndexChanged="cmbInventory_SelectedIndexChanged"
        >
        <HeaderTemplate>
            <ul>
                <li class="col1">Inventory Class</li>
                <li class="col2">ID / Barcode</li>
            </ul>
        </HeaderTemplate>
        <ItemTemplate>
            <ul>
                <li class="col1">
                    <%# DataBinder.Eval(Container.DataItem, "Name")%></li>
                <li class="col2">
                    <%# DataBinder.Eval(Container.DataItem, "ProductId") %></li>
            </ul>
        </ItemTemplate>
    </telerik:RadComboBox>
            