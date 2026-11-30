<%@ Page Title="License Key Generator" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="LicenseKeyGenerator.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.LicenseKeyGenerator" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../../WebControls/ItemClassPrompt.ascx" TagName="ItemClassPrompt" TagPrefix="uc1" %>
<%@ Register Src="../../WebControls/InventoryClassPrompt.ascx" TagName="InventoryClassPrompt" TagPrefix="uc1" %>
<%@ Register Src="../AccountManagement/GuestAccountTypePrompt.ascx" TagName="GuestAccountTypePrompt" TagPrefix="uc1" %>

<asp:Content ID="Content4" ContentPlaceHolderID="cph" runat="server">
    <script type="text/javascript">
        function CopyToClipboard(containerid) {
            if (document.selection) {
                var range = document.body.createTextRange();
                range.moveToElementText(document.getElementById(containerid));
                range.select().createTextRange();
                document.execCommand("Copy");
                window.getSelection().removeAllRanges();

            } else if (window.getSelection) {
                var range = document.createRange();
                range.selectNode(document.getElementById(containerid));
                window.getSelection().addRange(range);
                document.execCommand("Copy");
                window.getSelection().removeAllRanges();
            }
        }
    </script>
    <div style="font-family:'Roboto', Arial, Sans-Serif;" class="clearfix">
        <div>
            <div class="editorContainer">

                    <div class="editor">
                    <div class="editorTitle">
                        <asp:Label ID="lblTitle" runat="server" Text="License Key Criteria" CssClass="editorTitleText"></asp:Label>
                    </div>
                    <div class="editorbody">
                        <asp:Panel runat="server" DefaultButton="btnGenerateKeys">
                            <table style="width:100%;">
                                <%--<tr><td><asp:Label runat="server" Text="Licensee"></asp:Label></td><td><asp:TextBox ReadOnly="true" ID="txtLicensee" runat="server"></asp:TextBox></td></tr>--%>
                                <tr><td><asp:Label runat="server" Text="Contract #"></asp:Label><asp:RequiredFieldValidator ID="contractNumberFieldValidator" ControlToValidate="txtContractNumber" runat="server" ErrorMessage="Contract Number is a Required Field."></asp:RequiredFieldValidator></td><td><asp:TextBox ID="txtContractNumber" runat="server"></asp:TextBox></td></tr>
                                <tr><td><asp:Label runat="server" Text="# of Clients"></asp:Label></td><td><asp:TextBox TextMode="Number" Text="0" min="0" max="50" step="1" ID="txtClientCount" runat="server" CausesValidation="True"></asp:TextBox></td></tr>
                                <tr><td><asp:Label runat="server" Text="# of PTM(Primary Transaction Manager)"></asp:Label></td><td><asp:TextBox TextMode="Number" Text="0" min="0" max="9" step="1" ID="txtPTMCount" runat="server" CausesValidation="True"></asp:TextBox></td></tr>
                                <tr><td><asp:Label runat="server" Text="# of STM(Secondary Transaction Manager)"></asp:Label></td><td><asp:TextBox TextMode="Number" Text="0" min="0" max="9" step="1" ID="txtSTMCount" runat="server" CausesValidation="True"></asp:TextBox></td></tr>
                                <tr><td><asp:Label runat="server" Text="# of API Keys"></asp:Label></td><td><asp:TextBox TextMode="Number" Text="0" min="0" max="9" step="1" ID="txtAPIKeyCount" runat="server" CausesValidation="True"></asp:TextBox></td></tr>
                            </table>

                            <asp:Button UseSubmitBehavior="true" ID="btnGenerateKeys" runat="server" Text="Generate Key(s)" OnClick="btnGenerateKeys_Click" />
                        </asp:Panel>
                    </div>
                    <div class="reportDescr">
                        Enter the number of each type of key to be generated.  Press "Generate Key(s)" when ready.
                    </div>
                </div>

            </div>
        </div>
        <br />
        <asp:Panel ID="pnlKeys" runat="server" Visible="false">
            <div height: 100%">
            <div class="editorContainer" style="height: 100%">
                <div class="editorTitle">
                    <asp:Label ID="Label1" runat="server" Text="Licenses" CssClass="editorTitleText"></asp:Label>
                </div>
                <div id="outputcontents">
                    <table style="padding:0px !important;">
                        <tr><td><asp:Label ID="lblLicenseeLabel" runat="server" Style="font-weight: bold;" Text="Licensee:" Visible="false"></asp:Label>
                    <asp:Label ID="lblLicenseeContract" runat="server"></asp:Label></td></tr>
                        <tr><td><asp:Repeater ID="clientRepeater" runat="server">
                        <HeaderTemplate>
                            <asp:Label ID="lblClientHeader" runat="server" Style="font-weight: bold;" Text="Client License Keys:"></asp:Label><br />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <span style="font-size: 12px; font-family: Courier New, Courier, monospace">&nbsp;&nbsp;&nbsp;<%# Container.DataItem.ToString()%></span><br />
                        </ItemTemplate>
                    </asp:Repeater></td></tr>
                        <tr><td><asp:Repeater ID="ptmRepeater" runat="server">
                        <HeaderTemplate>
                            <asp:Label ID="lblPTMHeader" runat="server" Style="font-weight: bold;" Text="Primary TM License Keys:"></asp:Label><br />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <span style="font-size: 12px; font-family: Courier New, Courier, monospace">&nbsp;&nbsp;&nbsp;<%# Container.DataItem.ToString()%></span><br />
                        </ItemTemplate>
                    </asp:Repeater></td></tr>
                        <tr><td><asp:Repeater ID="stmRepeater" runat="server">
                        <HeaderTemplate>
                            <asp:Label ID="lblSTMHeader" runat="server" Style="font-weight: bold;" Text="Secondary TM License Keys:"></asp:Label><br />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <span style="font-size: 12px; font-family: Courier New, Courier, monospace">&nbsp;&nbsp;&nbsp;<%# Container.DataItem.ToString()%></span><br />
                        </ItemTemplate>
                    </asp:Repeater></td></tr>
                        <tr><td><asp:Repeater ID="apiKeyRepeater" runat="server">
                        <HeaderTemplate>
                            <asp:Label ID="lblAPIKeyHeader" runat="server" Style="font-weight: bold;" Text="API Keys:"></asp:Label><br />
                        </HeaderTemplate>
                        <ItemTemplate>
                            <span style="font-size: 12px; font-family: Courier New, Courier, monospace">&nbsp;&nbsp;&nbsp;<%# Container.DataItem.ToString()%></span><br />
                        </ItemTemplate>
                        </asp:Repeater></td></tr>
                    <tr><td><asp:Label ID="lblNoLicenses" runat="server" Style="font-weight: bold; color: red;" Text="No Licenses Were Issued"></asp:Label></td></tr>
                    </table>
                    
                    
                    
                    
                    
                </div>
                <div style="text-align:right;">
                    <input type="button" id="btnClipboardCopy" class="normalButton" onclick="CopyToClipboard('outputcontents')" value="Copy to Clipboard" />
                </div>
            </div>
        </div>
        </asp:Panel>
    </div>
</asp:Content>
