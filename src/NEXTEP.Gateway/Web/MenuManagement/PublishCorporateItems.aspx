<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="PublishCorporateItems.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.PublishCorporateItems" Title="Publish Corporate Items" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <asp:Panel ID="pnlEditor" runat="server" Visible="false"  Width="100%" CssClass="editorContainer">
        <div class="editorTitle">
            <asp:Label Width="100%" ID="lblTitle" runat="server" Text="Publish Corporate Items - {0}" CssClass="editorTitleText"></asp:Label>
        </div>
        <div class="editor">
                    <asp:Label ID="lblInstructions" runat="server" Font-Bold="true" Font-Size="14px" Text="<br />Click 'OK' to publish pending corporate item changes to all {1} using '{0}'. <br /> It can take up to several minutes for a publish to complete."
						CssClass="labelText"></asp:Label>
        </div>
        <div class="clearfix editorfooter">
			<asp:Button ID="btnOK" runat="server"  Text="Ok" OnClientClick="ShowLoading('Publishing, Please Wait.', 0, this);" OnClick="btnOK_Click" Width="100px" />&nbsp;
            <asp:Button ID="btnCancelEdit" runat="server"  Text="Cancel" OnClick="btnCancelEdit_Click" Width="100px" />
            <asp:CheckBox ID="chkOverrideLocalPricing" runat="server" CssClass="dataText" Checked="false" Text="Override Local Prices" />
        </div>
    </asp:Panel>
    <asp:Panel ID="pnlSuccess" runat="server" Visible="false" Width="100%">
        <table style="width:100%; height:380px"  class="editorContainer">
            <tr>
                <td>
                    <table style="width:100%">
                        <tr class="editorTitle"><td><asp:Label Width="100%" ID="lblSuccessTitle" runat="server" Text="Publish Overview" CssClass="editorTitleText"></asp:Label></td></tr>
                        <tr>
                            <td class="emptySeperator">&nbsp;</td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td style="padding-left:10px" class="labelText">
                    <table style="width:100%; text-align:left" class="editor">
                        <asp:Literal ID="litPublish" runat="server" ></asp:Literal>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <table style="width:100%">
                        <tr>
                            <td align="right"><asp:Button ID="btnContinue" runat="server"  Text="Continue" OnClick="btnContinue_Click" Width="100px" /></td>
                        </tr>
                    </table>                                                
                </td>
            </tr>
        </table>
    </asp:Panel>                  
</asp:Content>
