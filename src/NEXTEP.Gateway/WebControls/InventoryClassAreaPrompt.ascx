<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="InventoryClassAreaPrompt.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.InventoryClassAreaPrompt" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<script type="text/javascript" language="javascript">
    var _currentId = '';

      function icap_HideCombos() {
          var cat = $find("<%= cmbArea.ClientID %>");
          cat.hideDropDown();

      }

      function icap_newCat() {
          icap_HideCombos();
          radprompt('Enter Name for New Area:', icap_newCatCallBack, 330, 160, null, 'New Area', '');

          return false;
      }

      function icap_newCatCallBack(arg) {
          //need to post back
          if (arg != null) {
              __doPostBack("<%= btnSaveNew.ClientID %>", arg);
          }
      }

      function icap_edit(id, name) {

          _currentId = id;
          icap_HideCombos();
          radprompt('Rename Item Area:', icap_editCallBack, 330, 160, null, 'New Item Class', name);

          return false;
      }

      function icap_editCallBack(arg) {
          if (arg != null) {
              __doPostBack("<%= btnSaveEdit.ClientID %>", _currentId + arg);
          }
      }

      function icap_delete(id, name) {
          icap_HideCombos();
          _currentId = id;
          radconfirm('Delete ' + name + '?', icap_deleteCallBack, 330, 100, null, 'Confirm Delete');

          return false;
      }

      function icap_deleteCallBack(arg) {
          if (arg != null && arg != false && arg != "false") {
              __doPostBack("<%= btnSaveDelete.ClientID %>", _currentId);
          }
      }

    </script>
  
    <telerik:RadWindowManager ID="icWindows" runat="server" EnableShadow="true"  >
    </telerik:RadWindowManager>

<div style="display:none">
    <asp:Button ID="btnSaveEdit" runat="server" />
    <asp:Button ID="btnSaveDelete" runat="server" />
    <asp:Button ID="btnSaveNew" runat="server" />
    <asp:Button ID="btnSaveNewSub" runat="server" />
</div>


<asp:Panel ID="pnlArea" runat="server">
<table style="text-align:left"  >
    <tr>
         <td id="tdCatCol" runat="server">
            <asp:Label ID="Label20" runat="server" Text="Area:" CssClass="labelText"></asp:Label> 
        </td>
       <td  >
            <telerik:RadComboBox runat="server" ID="cmbArea"
            EmptyMessage="" 
            Width="300px" 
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
            DataValueField="InventoryClassAreaId"

            RegisterWithScriptManager="true"
        
            OnDataBound="cmbCat_DataBound" 
            OnItemDataBound="cmbArea_ItemDataBound"
            OnItemsRequested="cmbCat_ItemsRequested"
            OnPreRender="cmbCat_PreRender" 
            CloseDropDownOnBlur="true"
            
            >
           
            <ItemTemplate>
                <ul>
                    <li class="icapcol1">
                        <%# DataBinder.Eval(Container.DataItem, "Name")%></li>
                    <li class="icapcol2">
                        <asp:ImageButton ID="ibEdit" runat="server"  ToolTip="Click to add edit name" CommandName="editclass" ImageUrl="~/Images/update.png" />
                        <asp:ImageButton ID="ibDelete" runat="server"  ToolTip="Click to delete" CommandName="deleteclass" ImageUrl="~/Images/delete.png" />
                    </li>
                </ul>
            </ItemTemplate>
        </telerik:RadComboBox>
        &nbsp;<asp:ImageButton ID="ibNewArea" OnClientClick="return icap_newCat()" runat="server"  ToolTip="Click to add new area" CommandName="newclass" ImageUrl="~/Images/add.png" />
        </td>
    </tr>

</table>
    
</asp:Panel>


