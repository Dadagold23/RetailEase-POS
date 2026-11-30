<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="VendorTermsPrompt.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.VendorTermsPrompt" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<script type="text/javascript" language="javascript">
    var _currentId = '';

    function icap_HideCombos() {
        var cat = $find("<%= cmbVendorTerm.ClientID %>");
        cat.hideDropDown();

    }

    function icap_newCat() {
        icap_HideCombos();
        radprompt('Enter New Vendor Term:', icap_newCatCallBack, 330, 160, null, 'New Vendor Term', '');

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
        radprompt('Edit Vendor Term:', icap_editCallBack, 330, 160, null, 'Edit Vendor Term', name);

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
         <td id="tdTermCol" runat="server">
            <asp:Label ID="lblTitle" runat="server" Text="Terms:" CssClass="labelText"></asp:Label> 
        </td>
       <td  >
            <telerik:RadComboBox runat="server" ID="cmbVendorTerm"
            EmptyMessage="" 
            Width="200px" 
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
            DataTextField="VendorTerm" 
            DataValueField="VendorTermId"

            RegisterWithScriptManager="true"
        
            OnDataBound="cmbVendorTerm_DataBound" 
            OnItemDataBound="cmbVendorTerm_ItemDataBound"
            OnItemsRequested="cmbVendorTerm_ItemsRequested"
            OnPreRender="cmbVendorTerm_PreRender" 
            CloseDropDownOnBlur="true"
            
            >
           
            <ItemTemplate>
                <ul>
                    <li class="icpcol1">
                        <%# DataBinder.Eval(Container.DataItem, "VendorTerm")%></li>
                    <li class="icpcol2">
                        <asp:ImageButton ID="ibEdit" runat="server"  ToolTip="Click to edit vendor term" CommandName="editclass" ImageUrl="~/Images/update.png" />
                        <asp:ImageButton ID="ibDelete" runat="server"  ToolTip="Click to delete vendor term" CommandName="deleteclass" ImageUrl="~/Images/delete.png" />
                    </li>
                </ul>
            </ItemTemplate>
        </telerik:RadComboBox>
        &nbsp;<asp:ImageButton ID="ibNewArea" OnClientClick="return icap_newCat()" runat="server"  ToolTip="Click to add new vendor term" CommandName="newclass" ImageUrl="~/Images/add.png" />
        </td>
    </tr>

</table>
    
</asp:Panel>


