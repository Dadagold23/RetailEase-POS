<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MenuDetails.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.MenuDetails" %>
<%@ Register Src="~/Web/MenuManagement/ItemPrompt.ascx" TagPrefix="uc1" TagName="ItemPrompt" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<script type="text/javascript">

    function forceLowerCase(sender)
    {
        //sender.value = sender.value.replace(" ", "").toLowerCase();
        var str = $("#<%=txtTag.ClientID%>").val();
        str = str.replace(" ", "").toLowerCase();
        $("#<%=txtTag.ClientID%>").val(str.replace(/[^0-9a-z]/g, ''));
    }

</script>

<table style="text-align:left; width:575px;">
    <tr id='trMenuPosition' runat="server">
        <td style="width:150px" ><asp:Label id="Label1" runat="server" Text="Position:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px"><asp:DropDownList ID='ddlPosition' runat="server"></asp:DropDownList></td>
    </tr>
    <tr>
        <td style="width:150px" ><asp:Label id="lblMenuTitle" runat="server" Text="Title:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px"><asp:TextBox ID="txtMenuTitle" runat="server" CssClass="dataText" MaxLength="64" Columns="64"></asp:TextBox></td>
    </tr>
    <tr>
        <td style="width:150px" ><asp:Label id="Label2" runat="server" Text="Menu Tag:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px">
            <asp:Label id="Label3" runat="server" Text="#" CssClass="labelText"></asp:Label>
            <asp:TextBox ID="txtTag" runat="server" CssClass="dataText" MaxLength="64" Columns="60"  onkeyup="forceLowerCase(this)" onchange="forceLowerCase(this)" onpaste="forceLowerCase(this)" ></asp:TextBox>
        </td>
    </tr>
    <tr>
        <td style="width:150px"><asp:Label id="lblHeader" runat="server" Text="Header:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px">
            <asp:DropDownList ID="ddlLanguage" runat="server" CssClass="dataText" DataSourceID="LanguageDataSource" DataTextField="Name" DataValueField="Name" AutoPostBack="True" OnSelectedIndexChanged="ddlLanguage_SelectedIndexChanged"></asp:DropDownList>
            <asp:TextBox ID="txtMenuHeader" runat="server" CssClass="dataText" Columns="52"/>
        </td>
        <td style="padding: 5px;"><asp:Label id="lblModHeader" runat="server" Text="Modification Header:" CssClass="labelText"></asp:Label></td>
        <td>
            <asp:TextBox ID="txtModHeader" runat="server" CssClass="dataText" Columns="52" />
        </td>
    </tr>
    <tr id="trMenuDescription" runat="server">
        <td style="width:150px"><asp:Label id="lblMenuDescription" runat="server" Text="Menu Description:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px">
            <asp:TextBox ID="txtMenuDescription" TextMode="MultiLine" runat="server" CssClass="dataText" MaxLength="512" Columns="64"/>
        </td>
        <td style="padding: 5px;"><asp:Label id="lblModMenuDescription" runat="server" Text="Modification Menu Description:" CssClass="labelText"></asp:Label></td>
        <td>
            <asp:TextBox ID="txtModMenuDescription" TextMode="MultiLine" runat="server" CssClass="dataText" MaxLength="512" Columns="64"/>
        </td>
    </tr>
    <tr>
        <td style="width:150px"><asp:Label id="lblVoiceover" runat="server" Text="Voiceover:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px">
            <asp:DropDownList ID="ddlVoiceover" runat="server" CssClass="dataText" DataTextField="FileName" DataValueField="FileName"></asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td style="width:150px"><asp:Label id="lblAd" runat="server" Text="Ad:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px">
            <asp:DropDownList ID="ddlAd" runat="server" CssClass="dataText" DataTextField="FileName" DataValueField="FileName"></asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td style="width:150px"><asp:Label id="lblUpsellItem" runat="server" Text="Upsell Item:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px">
            <uc1:ItemPrompt runat="server" ID="ddlUpsellItem" LoadEmptyRow="true" IsRequired="false" />
        </td>
    </tr>                                                    
    <tr>
        <td style="width:150px"><asp:Label id="lblAlcohol" runat="server" Text="Alcohol:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px"><asp:CheckBox ID="chkAlcohol" runat="server" /></td>
    </tr>
    <tr>
        <td style="width:150px"><asp:Label id="lblUpsell" runat="server" Text="Upsell:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px"><asp:CheckBox ID="chkUpsell" runat="server" /></td>
    </tr>
    <tr>
        <td style="width:150px"><asp:Label id="lblEmployee" runat="server" Text="Employee:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px"><asp:CheckBox ID="chkEmployee" runat="server" /></td>
    </tr>
    <tr>
        <td style="width:150px"><asp:Label id="lblPromotedItems" runat="server" Text="Promoted Items:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px"><asp:CheckBox ID="chkPromotedItems" runat="server" /></td>
    </tr>
    <tr>
        <td style="width:150px"><asp:Label id="lblStartMenu" runat="server" Text="Start Menu:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px"><asp:CheckBox ID="chkStartMenu" runat="server" /></td>
    </tr>  
    <tr>
        <td style="width:150px"><asp:Label id="lblHighlight" runat="server" Text="Highlight:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px"><asp:CheckBox ID="chkHighlight" runat="server" /></td>
    </tr>
    <tr>
        <td style="width:150px"><asp:Label id="lblAnnounce" runat="server" Text="Announcement Popup:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px"><asp:CheckBox ID="chkAnnounce" runat="server" OnCheckedChanged="chkAnnounce_CheckedChanged" AutoPostBack="true" ToolTip="When enabled, the UI will prompt the guest with an announcement popup using the title and text provided" /></td>
    </tr>
    <tr>
        <td style="width:150px"><asp:Label id="lblAnnounceHeader" runat="server" Text="Announcement Title:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px">
            <asp:DropDownList ID="ddlAnnounceLanguage" runat="server" CssClass="dataText" DataSourceID="LanguageDataSource" DataTextField="Name" DataValueField="Name" AutoPostBack="True" OnSelectedIndexChanged="ddlLanguage_SelectedIndexChanged"></asp:DropDownList>
            <asp:TextBox ID="txtAnnounceHeader" runat="server" CssClass="dataText" MaxLength="55" Columns="52"/>
        </td>
    </tr>
    <tr>
        <td style="width:150px"><asp:Label id="lblAnnounceText" runat="server" Text="Announcement Text:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px">
            <asp:TextBox ID="txtAnnounceText" TextMode="MultiLine" runat="server" CssClass="dataText" MaxLength="300" Columns="64"/>
        </td>
    </tr>
    <tr>
        <td style="width:150px"><asp:Label id="lblBackground" runat="server" Text="Background:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px">
            <asp:DropDownList ID="ddlBackGround" runat="server" CssClass="dataText" DataTextField="FileName" DataValueField="FileName"></asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td style="width:150px"><asp:Label id="lblTemplate" runat="server" Text="Template:" CssClass="labelText"></asp:Label></td>
        <td style="width:425px">
              <asp:DropDownList ID="ddlTemplate" OnSelectedIndexChanged="ddlTemplate_OnSelectedIndexChange" AutoPostBack="true" runat="server" CssClass="dataText" DataTextField="Name" DataValueField="Name"></asp:DropDownList>
        </td>
    </tr>
</table>     