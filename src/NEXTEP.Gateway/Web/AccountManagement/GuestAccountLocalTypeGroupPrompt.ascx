<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GuestAccountLocalTypeGroupPrompt.ascx.cs" 
        Inherits="NEXTEP.Gateway.Web.AccountManagement.GuestAccountLocalTypeGroupPrompt" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<script type="text/javascript" lang="javascript">
    var _currentGAGTypeId = '';

    function ga_typegroup_HideCombos() {
        var cat = $find("<%= cmbAccountType.ClientID %>");
        cat.hideDropDown();

    }

    function ga_typegroup_newCat() {
        ga_typegroup_HideCombos();
        radprompt('Enter New Group Name:', ga_typegroup_newCatCallBack, 330, 160, null, 'New Group Name', '');

        return false;
    }

    function ga_typegroup_newCatCallBack(arg) {
        //need to post back
        if (arg != null) {
            __doPostBack("<%= btnSaveNew.ClientID %>", arg);
        }
    }

    function ga_typegroup_edit(id, name) {

        _currentGAGTypeId = id;
        ga_typegroup_HideCombos();
        radprompt('Edit Group:', ga_typegroup_editCallBack, 330, 160, null, 'Edit Group', name);

        return false;
    }

    function ga_typegroup_editCallBack(arg) {
        if (arg != null) {
            __doPostBack("<%= btnSaveEdit.ClientID %>", _currentGAGTypeId + "," + arg);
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
        Width="180px" 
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
        DataValueField="GuestAccountLocalTypeGroupId"

        RegisterWithScriptManager="true"
        OnDataBound="cmbAccountType_DataBound" 
        OnItemDataBound="cmbAccountType_ItemDataBound"
        OnItemsRequested="cmbAccountType_ItemsRequested"
        OnPreRender="cmbAccountType_PreRender" 
        CloseDropDownOnBlur="true" >
           
        <ItemTemplate>
            <table style="width:100%">
                <tr>
                    <td style="width:160px">
                        <%# DataBinder.Eval(Container.DataItem, "Name")%>
                    </td>
                    <td style="text-align:right">
                        <asp:ImageButton ID="ibEdit" runat="server" Visible='<%# !ReadOnly && DataBinder.Eval(Container.DataItem, "Name").ToString().Length > 0%>' ToolTip="Click to edit the Group name" CommandName="editclass" ImageUrl="~/Images/update.png" />
                    </td>
                </tr>
            </table>
        </ItemTemplate>
</telerik:RadComboBox>
&nbsp;
<asp:ImageButton ID="ibNewArea" OnClientClick="return ga_typegroup_newCat()" runat="server"  ToolTip="Click to add new Account Type" CommandName="newclass" ImageUrl="~/Images/add.png" />