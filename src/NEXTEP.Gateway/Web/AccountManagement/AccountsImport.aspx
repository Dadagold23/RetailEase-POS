<%@ Page Title="Accounts Import" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="AccountsImport.aspx.cs" Inherits="NEXTEP.Gateway.Web.AccountManagement.AccountsImport" %>
<%@ Register Src="../../WebControls/MultiLocationsPrompt.ascx" TagName="MultiLocationsPrompt" TagPrefix="uc1" %>
<%@ Register Src="../../WebControls/AccountTypePrompt.ascx" TagName="AccountTypePrompt" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphu" runat="server">

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph" runat="server">

    <asp:Panel ID="pnlImport" runat="server" Visible="true">
        <div>
            <asp:ValidationSummary ID="vsAddMedia" runat="server" CssClass="labelText Red" DisplayMode="SingleParagraph" ValidationGroup="" />
        </div>
        <div class="editor">
            <table class="editorContainer" style="width:430px; text-align:left " >
                <tr class="editorTitle">
                    <td colspan="2"><asp:Label ID="lblImportUtilityTitle" Width="100%" runat="server" Text="Import Accounts" CssClass="editorTitleText"></asp:Label></td>
                </tr>
                
                <tr>
                    <td colspan="2">
                        <asp:Label id="Label3" runat="server" Text="First select the account type and locations to tie the imported accounts to:" CssClass="labelText"></asp:Label><br />
                    </td>
                </tr>
                <tr>
                    <td><asp:Label id="Label2" runat="server" Text="Account Type:" CssClass="labelText"></asp:Label></td>
                    <td><uc1:AccountTypePrompt runat="server" ID="atpType" DisplayText="" ShowLabel="false" ReadOnly="true" LoadEmptyRow="false" />
                            <asp:CustomValidator EnableClientScript="false" ErrorMessage="Account Type is required" Display="None" ID="typeVal" runat="server" OnServerValidate="typeVal_ServerValidate" ControlToValidate="ddlFormat" ></asp:CustomValidator>
                    
				</td>
                </tr>
                <tr>
                    <td colspan="2">
                        <uc1:MultiLocationsPrompt ID="mlpLocs" runat="server" />
                        <asp:CustomValidator EnableClientScript="false" ErrorMessage="At least one location must be selected" Display="None" ID="locVal" runat="server" OnServerValidate="locVal_ServerValidate" ControlToValidate="ddlFormat" ></asp:CustomValidator>
                    </td>
                </tr>
                <tr>
                    <td style="text-wrap:none; width:200px">
                         <asp:Label id="lblFileName" runat="server" Text="File to Import: " CssClass="labelText"></asp:Label>
                    </td>
				    <td>
                        <asp:FileUpload ID="fileUpload" runat="server" Width="320px"  EnableViewState="true"  />
                        <asp:RequiredFieldValidator EnableClientScript="false" ID="rfFileUpload" runat="server" ErrorMessage="File to Import is required." ControlToValidate="fileUpload" Display="None" />
                        <asp:RegularExpressionValidator EnableClientScript="false" ID="revFileUpload" runat="server" ErrorMessage="Only file types of (.csv | .txt) are allowed. File name should not contain spaces or special characters." ControlToValidate="fileUpload" Display="None" ValidationExpression="[a-zA-Z0_9].*\b(.csv|.CSV|.txt|.TXT)\b" ></asp:RegularExpressionValidator>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Label id="lblImportFormat" runat="server" Text="File Format: " CssClass="labelText"></asp:Label>
                    </td>
                    <td>
                        <asp:DropDownList ID="ddlFormat" runat="server">
                            <asp:ListItem Text="Comma Delimited" Value="0"></asp:ListItem>
                            <asp:ListItem Text="Tab Delimited" Value="1"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                <tr>
                    <td colspan="2" style="text-align:right">
                        <br />
                        <asp:Button ID="btnOk" runat="server"  Text="OK" OnClick="btnOk_Click" Width="60px" OnClientClick="ShowLoading('Importing accounts, Please Wait.', 100, this);" />&nbsp;&nbsp;
                        <asp:Button ID="btnCancel" runat="server" CausesValidation="false" Text="Cancel" OnClick="btnCancel_Click" Width="60px" />
                    </td>
                </tr>
            </table>
        </div>
       

    </asp:Panel>
    <asp:Panel runat="server" ID="pnlResults"  Visible="false" CssClass="editor">
        <table class="editorContainer" style="width:100%; text-align:left " >
            <tr>
                <td><asp:Label runat="server" ID="lblImportProgress" Text="Import complete. The accounts have been imported." CssClass="labelText" /></td>                            
            </tr>
            <tr>
                <td style="text-align:left ">
                    <div style="OVERFLOW:auto; WIDTH:600px; HEIGHT:380px;">
                        <asp:BulletedList ID="blImportErrors" runat="server" CssClass="labelText Red">
                        </asp:BulletedList>
                    </div>
                </td>
            </tr>
            <tr>
                <td style="text-align:right "><asp:Button ID="btnContinue" runat="server" CausesValidation="false"  Text="OK" OnClick="btnContinue_Click" Width="60px" /></td>
            </tr>
        </table>
    </asp:Panel>   
</asp:Content>
