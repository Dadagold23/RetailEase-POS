<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ItemClassPrompt.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.ItemClassPrompt" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>


    <telerik:RadWindowManager ID="icWindows" runat="server" EnableShadow="true" >
    </telerik:RadWindowManager>

<div style="display:none">
    <asp:Button ID="ICPbtnSaveEdit" ClientIDMode="Static" runat="server" />
    <asp:Button ID="ICPbtnSaveDelete" ClientIDMode="Static" runat="server" />
    <asp:Button ID="ICPbtnSaveNew" ClientIDMode="Static" runat="server" />
    <asp:Button ID="ICPbtnSaveNewSub" ClientIDMode="Static" runat="server" />
</div>


<asp:Panel ID="ICPpnlCat" runat="server" ClientIDMode="Static">
<table style="text-align:left"  >
    <tr>
         <td id="tdCatCol" runat="server">
            <asp:Label ID="Label20" runat="server" Text="Category:" CssClass="labelText"></asp:Label> 
        </td>
       <td >
            <telerik:RadComboBox runat="server" ID="ICPcmbCat" ClientIDMode="Static"
            EmptyMessage="" 
            Width="200px" 
            MarkFirstMatch="true" 
            EnableLoadOnDemand="false"
            EnableItemCaching="false"
            ShowMoreResultsBox="false"
            EnableVirtualScrolling="false"
            EnableEmbeddedSkins="false"
            Skin="NEXTEP"

            HighlightTemplatedItems="true"  
            AppendDataBoundItems="false"

            DataTextField="Name" 
            DataValueField="ItemClassId"

            RegisterWithScriptManager="true"
        
            OnDataBound="ICPcmbCat_DataBound" 
            OnItemDataBound="ICPcmbCat_ItemDataBound"
            OnItemsRequested="ICPcmbCat_ItemsRequested"
            OnPreRender="ICPcmbCat_PreRender" 
            CloseDropDownOnBlur="true"
            
            OnClientSelectedIndexChanging="icp_loadSub"
            OnClientSelectedIndexChanged="icp_catChanged"  
            >
           
            <ItemTemplate>
                <ul>
                    <li class="icpcol1">
                        <%# DataBinder.Eval(Container.DataItem, "Name")%></li>
                    <li class="icpcol2">
                        <asp:ImageButton ID="ibEdit" runat="server"  ToolTip="Click to edit category name" CommandName="editclass" ImageUrl="~/Images/update.png" />
                        <asp:ImageButton style="display:none" ID="ibDelete" runat="server"  ToolTip="Click to delete" CommandName="deleteclass" ImageUrl="~/Images/delete.png" />
                    </li>
                </ul>
            </ItemTemplate>
        </telerik:RadComboBox>
        &nbsp;<asp:ImageButton ID="ibNewCat" OnClientClick="return icp_newCat()" runat="server"  ToolTip="Click to add new category" CommandName="newclass" ImageUrl="~/Images/add.png" />
        </td>
    </tr>

</table>
    
</asp:Panel>

<asp:Panel  ID="ICPpnlSub" runat="server" ClientIDMode="Static" >
<table   >
    <tr>
        <td id="tdSubCol" runat="server" style="padding-top:5px">
            <asp:Label ID="Label1" runat="server" Text="Sub Category:" CssClass="labelText"></asp:Label> 
        </td>
       <td style="padding-top:5px">
            <telerik:RadComboBox runat="server" ID="ICPcmbSub" ClientIDMode="Static"
                EmptyMessage="" 
                Width="200px" 
                MarkFirstMatch="true" 
                EnableLoadOnDemand="false"
                EnableItemCaching="false"
                
                ShowMoreResultsBox="false"
                EnableVirtualScrolling="false"
                CssClass="dataText"
                HighlightTemplatedItems="true"  
                AppendDataBoundItems="false"
                EnableEmbeddedSkins="false"
                Skin="NEXTEP"

                DataTextField="Name" 
                DataValueField="ItemClassId"

                RegisterWithScriptManager="true"
        
                OnItemDataBound="ICPcmbCat_ItemDataBound"
                CloseDropDownOnBlur="true"
       
                font-family="'Roboto'"
                font-size="12px"
                font-weight="normal"
                ForeColor="#000000"
                font-style="normal"
       
                OnItemsRequested="ICPcmbSub_ItemsRequested"
                  OnClientItemsRequested="icp_itemsLoaded"
                >
                
           
                <ItemTemplate>
                    <ul>
                        <li class="icpcol1">
                            <%# DataBinder.Eval(Container.DataItem, "Name")%></li>
                        <li class="icpcol2">
                            <asp:ImageButton ID="ibEdit" runat="server" ToolTip="Click to edit sub category name" CommandName="editclass" ImageUrl="~/Images/update.png" />
                            <asp:ImageButton style="display:none" ID="ibDelete" runat="server" ToolTip="Click to delete" CommandName="deleteclass" ImageUrl="~/Images/delete.png" />
                        </li>
                    </ul>
                </ItemTemplate>
            </telerik:RadComboBox>
            &nbsp;<asp:ImageButton ID="ibNewSub" OnClientClick="return icp_newSub()" runat="server" ToolTip="Click to add new sub category" CommandName="newclass" ImageUrl="~/Images/add.png" />
          </td>
    </tr>
</table>
</asp:Panel>

