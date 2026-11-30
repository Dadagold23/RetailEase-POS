<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="AccountTypePrompt.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.AccountTypePrompt" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<script type="text/javascript" language="javascript">
    var _currentId = '';

    function atp_HideCombos() {
        var cat = $find("<%= cmbAccountType.ClientID %>");
        cat.hideDropDown();

    }

    function atp_newCat() {
        atp_HideCombos();
        radprompt('Enter New Account Type:', atp_newCatCallBack, 330, 160, null, 'New Account Type', '');

        return false;
    }

    function atp_newCatCallBack(arg) {
        //need to post back
        if (arg != null) {
            __doPostBack("<%= btnSaveNew.ClientID %>", arg);
        }
    }

    function atp_edit(id, name) {

        _currentId = id;
        atp_HideCombos();
        radprompt('Edit Account Type:', atp_editCallBack, 330, 160, null, 'Edit Account Type', name);

        return false;
    }

    function atp_editCallBack(arg) {
        if (arg != null) {
            __doPostBack("<%= btnSaveEdit.ClientID %>", _currentId + "," + arg);
        }
    }

    </script>
  
    <telerik:RadWindowManager ID="icWindows" runat="server" EnableShadow="true"  >
    </telerik:RadWindowManager>

<div style="display:none">
    <asp:Button ID="btnSaveEdit" runat="server" />
    <asp:Button ID="btnSaveNew" runat="server" />
</div>

   <telerik:RadComboBox runat="server" ID="cmbAccountType"
            EmptyMessage="" 
            Width="160px" 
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
            DataValueField="AccountTypeId"

            RegisterWithScriptManager="true"
        
            OnDataBound="cmbAccountType_DataBound" 
            OnItemDataBound="cmbAccountType_ItemDataBound"
            OnItemsRequested="cmbAccountType_ItemsRequested"
            OnPreRender="cmbAccountType_PreRender" 
            CloseDropDownOnBlur="true"
            
            >
           
            <ItemTemplate>
                <table style="width:100%">
                    <tr>
                        <td style="width:140px">
                            <%# DataBinder.Eval(Container.DataItem, "Name")%>
                        </td>
                        <td style="text-align:right">
                            <asp:ImageButton ID="ibEdit" runat="server" Visible='<%# !ReadOnly && DataBinder.Eval(Container.DataItem, "Name").ToString().Length > 0%>' ToolTip="Click to edit Account Type" CommandName="editclass" ImageUrl="~/Images/update.png" />
                        </td>
                    </tr>
                </table>
            </ItemTemplate>
        </telerik:RadComboBox>
        &nbsp;<asp:ImageButton ID="ibNewArea" OnClientClick="return atp_newCat()" runat="server"  ToolTip="Click to add new Account Type" CommandName="newclass" ImageUrl="~/Images/add.png" />

