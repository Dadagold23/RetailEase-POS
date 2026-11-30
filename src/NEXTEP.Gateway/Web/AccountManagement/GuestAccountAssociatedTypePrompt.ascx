<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GuestAccountAssociatedTypePrompt.ascx.cs" 
        Inherits="NEXTEP.Gateway.Web.AccountManagement.GuestAccountAssociatedTypePrompt" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<script type="text/javascript" language="javascript">
    var _currentGAATypeId = '';

    function ga_associated_type_HideCombos() {
        var cat = $find("<%= cmbAccountType.ClientID %>");
        cat.hideDropDown();
    }

    function ga_associated_type_newCat() {
        ga_associated_type_HideCombos();
        radprompt('Enter New Associated ID Type:', ga_associated_type_newCatCallBack, 330, 160, null, 'New Associated ID Type', '');
        window.WebForm_GetElementById('dialogcheckbox').checked = true;
        window.WebForm_GetElementById('dialogcheckbox').disabled = true;
        return false;
    }

    function ga_associated_type_newCatCallBack(arg) {
        //need to post back
        if (arg != null) {
            __doPostBack("<%= btnSaveNew.ClientID %>", arg);
        }
    }

    function ga_associated_type_edit(id, name, isActive) {
        _currentGAATypeId = id;
        ga_associated_type_HideCombos();
        radprompt('Edit Associated ID Type:', ga_associated_type_editCallBack, 330, 160, null, 'Edit Associated ID Type', name);
        window.WebForm_GetElementById('dialogcheckbox').checked = isActive === "True";
        window.WebForm_GetElementById('dialogcheckbox').disabled = false;
        return false;
    }

    function ga_associated_type_editCallBack(arg) {
        if (arg != null) {
            __doPostBack("<%= btnSaveEdit.ClientID %>", _currentGAATypeId + "," + arg + "," + window.WebForm_GetElementById('dialogcheckbox').checked.toString());
        }
    }

    function checkForDuplicates(id, name) {
        var datasource = $find("<%= cmbAccountType.ClientID %>")._itemData;
        for (var i = 0; i < datasource.length; i++) {
            if (datasource[i].text.toLowerCase() === name.toLowerCase() && datasource[i].value !== id) {
                return true;
            }
        }
        return false;
    }

    function validateField(id, window) {
        var value = window.parentNode.parentNode.getElementsByTagName('input')[0].value;
        var letterNumberSpace = /^[A-Za-z0-9 _]*[A-Za-z0-9][A-Za-z0-9 _]*$/;
        var duplicateFound = checkForDuplicates(_currentGAATypeId, value);
        if (duplicateFound) {
            window.parentNode.parentNode.getElementsByClassName('dialogerrortext')[0].innerHTML = 'The Associated ID Type already exists. Please choose a different name.';
        }
        else if (!value.match(letterNumberSpace) || value.trim() === "") { // Allow letters, numbers, or whitespace. Can't be only whitespace.
            window.parentNode.parentNode.getElementsByClassName('dialogerrortext')[0].innerHTML = 'The Associated ID Type must only contain letters and numbers and cannot be empty.';
        }
        else {
            $find(id).close(value);
        }
    }
</script>

<telerik:RadWindowManager ID="icWindows" runat="server" EnableShadow="true"  >
<PromptTemplate>
        <div id="dialogprompt" class="rwDialogPopup radprompt">
            <div class="rwDialogText">
                {1}
            </div>
            <div>
                <script type="text/javascript">
                    function RadWindowprompt_detectenter(id, ev, input) {
                        if (!ev) ev = window.event;
                        if (ev.keyCode == 13) {
                            var but = input.parentNode.parentNode.getElementsByTagName("A")[0];
                            if (but) {
                                if (but.click) but.click();
                                else if (but.onclick) {
                                    but.focus(); var click = but.onclick; but.onclick = null; if (click) click.call(but);
                                }
                            }
                            return false;
                        }
                        else return true;
                    }
                </script>
                <input onkeydown="return RadWindowprompt_detectenter('{0}', event, this);" type="text" class="rwDialogInput" value="{2}" />
                <label for="dialogcheckbox">Active:</label>&nbsp;<input type="checkbox" id="dialogcheckbox" name="dialogcheckbox" value="active">
                <div class="dialogerrortext" style="color:red"></div>
            </div>
            <div>
                <a onclick="validateField('{0}', this);"
                    class="rwPopupButton" href="javascript:void(0);"><span class="rwOuterSpan"><span
                        class="rwInnerSpan">##LOC[OK]##</span></span></a> <a onclick="$find('{0}').close(null);"
                            class="rwPopupButton" href="javascript:void(0);"><span class="rwOuterSpan"><span
                                class="rwInnerSpan">##LOC[Cancel]##</span></span></a>
            </div>
        </div>
    </PromptTemplate>
    </telerik:RadWindowManager>

<div style="display:none">
    <asp:Button ID="btnSaveEdit" runat="server" />
    <asp:Button ID="btnSaveNew" runat="server" />
</div>

<telerik:RadComboBox runat="server" ID="cmbAccountType"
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
        DataTextField="Name" 
        DataValueField="GuestAccountIdentifierTypeId"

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
                    <td style="width:160px">
                        <%# DataBinder.Eval(Container.DataItem, "Name")%>
                    </td>
                    <td style="text-align:right">
                        <a onclick="return ga_associated_type_edit('<%# DataBinder.Eval(Container.DataItem, "GuestAccountIdentifierTypeId")%>','<%# DataBinder.Eval(Container.DataItem, "Name")%>','<%# DataBinder.Eval(Container.DataItem, "IsActive")%>');">
                            <asp:ImageButton ID="ibEdit" CssClass="associatedtypeeditimage" runat="server" Visible='<%# !ReadOnly && DataBinder.Eval(Container.DataItem, "Name").ToString().Length > 0%>' ToolTip="Click to edit Associated ID Type" CommandName="editclass" ImageUrl="~/Images/update.png" />
                        </a>
                    </td>
                </tr>
            </table>
        </ItemTemplate>
</telerik:RadComboBox>
&nbsp;
<asp:ImageButton ID="ibNewArea" OnClientClick="return ga_associated_type_newCat()" runat="server"  ToolTip="Click to add new Account Type" CommandName="newclass" ImageUrl="~/Images/add.png" />
<script type="text/javascript">
    var disabledImages = document.getElementsByClassName('associatedtypeeditimage');
    for (var di = 0; di < disabledImages.length; di++) {
        console.log(disabledImages[di]);
        disabledImages[di].disabled = false;
    }
</script>