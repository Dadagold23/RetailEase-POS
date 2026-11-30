<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="GuestAccountPrompt.ascx.cs" Inherits="NEXTEP.Gateway.Web.AccountManagement.GuestAccountPrompt" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<script type="text/javascript">

 function setHiddenFields(sender, eventArgs)                  
 {         
     var item = eventArgs.get_item();
     document.getElementById("ctl00_cphu_cmbGuestAccount_hdnAccountNumber").value = item.get_attributes().getAttribute("AccountNumber");
     document.getElementById("ctl00_cphu_cmbGuestAccount_hdnGuestAccountLocalId").value = item.get_attributes().getAttribute("GuestAccountLocalId");
     document.getElementById("ctl00_cphu_cmbGuestAccount_hdnEmail").value = item.get_attributes().getAttribute("Email");
     document.getElementById("ctl00_cphu_cmbGuestAccount_hdnName").value = item.get_attributes().getAttribute("Name");
     document.getElementById("ctl00_cphu_cmbGuestAccount_hdnFirstName").value = item.get_attributes().getAttribute("FirstName");
     document.getElementById("ctl00_cphu_cmbGuestAccount_hdnLastName").value = item.get_attributes().getAttribute("LastName");
 }      
 
    </script>

<telerik:RadComboBox runat="server" ID="cmbGuestAccount"
    EmptyMessage="Search For an Account" 
    Width="400px" 
    EnableLoadOnDemand="True"
    CssClass="dataText"
    EnableVirtualScrolling="True"
    EnableEmbeddedSkins="false"
    Skin="NEXTEP"
    OnItemsRequested="cmbGuestAccount_ItemsRequested"  
    OnClientSelectedIndexChanged="setHiddenFields"
    CloseDropDownOnBlur="true"
    CausesValidation="false">
    <ItemTemplate>
        <table style="width:100%">
            <tr>
                <td style="text-wrap:none;width:35%; vertical-align:middle">
                    <%# DataBinder.Eval(Container, "Attributes['Name']")%>
                </td>
                <td style="text-wrap:none;width:40%; vertical-align:middle">
                    <%# DataBinder.Eval(Container, "Attributes['Email']")%>
                </td>
                <td style="text-align:right; text-wrap:none;width:25%; vertical-align:middle">
                    <%# DataBinder.Eval(Container, "Attributes['AccountNumber']")%>
                </td>
            </tr>
        </table>
    </ItemTemplate>
</telerik:RadComboBox>
<input type="hidden" id="hdnAccountNumber" runat="server" />
<input type="hidden" id="hdnGuestAccountLocalId" runat="server" />
<input type="hidden" id="hdnEmail" runat="server" />
<input type="hidden" id="hdnName" runat="server" />
<input type="hidden" id="hdnFirstName" runat="server" />
<input type="hidden" id="hdnLastName" runat="server" />