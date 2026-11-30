<%@ Page Title="Guest Accounts Import" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="GuestAccountsImport.aspx.cs" 
    Inherits="NEXTEP.Gateway.Web.AccountManagement.GuestAccountsImport" %>
<%@ Register Src="../../WebControls/MultiLocationsPrompt.ascx" TagName="MultiLocationsPrompt" TagPrefix="uc1" %>
<%@ Register Src="GuestAccountTypePrompt.ascx" TagName="GuestAccountTypePrompt" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphu" runat="server">

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph" runat="server">

    <asp:Panel ID="pnlImport" runat="server" Visible="true" >
        <div class="row">
            <asp:ValidationSummary ID="vsAddMedia" runat="server" CssClass="labelText Red" DisplayMode="SingleParagraph" ValidationGroup="" />
        </div>
        <div class="editorContainer">
            <div class="row">
                 <div class="col-md-12">
                    <table style="width:100%; text-align:left " >
                        <tr class="editorTitle">
                            <td colspan="2"><asp:Label ID="lblImportUtilityTitle" Width="100%" runat="server" Text="Import Guest Accounts" CssClass="editorTitleText"></asp:Label></td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:Label id="Label8" runat="server" Text="Select import options and then select a file to import:" CssClass="labelText"></asp:Label><br />
                            </td>
                        </tr>
                       
                         <tr>
                            <td colspan="2">
                                <asp:Label id="Label3" runat="server" Text="All guests must be imported as a registered guest, a guest with a chargeable account, or both:" CssClass="labelText"></asp:Label><br />
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <br />
                                <asp:Label id="Label5" runat="server" Font-Bold="true" Text="Registered guests can log in to mobile ordering sites. <br /> An email address is required <br />'Password' column header is required:" CssClass="labelText"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <p class="labelText" style="padding-left: 15px;">If value is left blank, the guest can create a temporary password through the online ordering site and then create their own password.</p>
                            </td>
                        </tr>
                        <tr>
                            <td><asp:Label id="Label1" runat="server" Text="Create/Update Registered Guests:" CssClass="labelText"></asp:Label></td>
                            <td><asp:CheckBox ID="chkLogin" runat="server" Text="" AutoPostBack="false" OnCheckedChanged="chkLogin_CheckedChanged" />

                            </td>
                        </tr>
                        
                        <tr>
                            <td colspan="2">
                                <br />
                                <asp:Label id="Label6" runat="server" Font-Bold="true" Text="Chargeable Accounts can be tendered on the POS using external tenders. <br /> Account number is required:" CssClass="labelText"></asp:Label>
                            </td>
                        </tr>
                        <tr>
                            <td><asp:Label id="Label4" runat="server" Text="Create/Update Chargeable Accounts:" CssClass="labelText"></asp:Label></td>
                            <td>
                                <asp:CheckBox ID="chkLocal" runat="server" Text="" AutoPostBack="true" OnCheckedChanged="chkLocal_CheckedChanged" />
                            </td>
                        </tr>
                        
                        <tr>
                            <td colspan="2">
                                    <asp:Panel ID="pnlHouseAccount" runat="server" Visible="false" >
                                        <table>
                                             <tr>
                                                <td style="width:200px"><asp:Label id="Label2" runat="server" Text="Account Type:" CssClass="labelText"></asp:Label></td>
                                                <td><uc1:GuestAccountTypePrompt runat="server" ID="atpType" DisplayText="" ShowLabel="false" ReadOnly="true" LoadEmptyRow="false" AutoPostBack="true" OnOnSelectedIndexChanged="atpType_OnSelectedIndexChanged"/>
                                                        <asp:CustomValidator EnableClientScript="false" ErrorMessage="Account Type is required" Display="None" ID="typeVal" runat="server" OnServerValidate="typeVal_ServerValidate" ControlToValidate="ddlFormat" ></asp:CustomValidator>
				                                </td>
                                            </tr>
                                        </table>
                                </asp:Panel>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <br />
                            </td>
                        </tr>

                        <tr>
                            <td>
                                <asp:Label id="lblImportFormat" runat="server" Text="File Format: " CssClass="labelText"></asp:Label>
                            </td>
                            <td>
                                <asp:DropDownList ID="ddlFormat" runat="server">
                                    <asp:ListItem Text="Comma Delimited" Value="0#Comma Delimited"></asp:ListItem>
                                    <asp:ListItem Text="Tab Delimited" Value="1#Tab Delimited"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td style="text-wrap:none; width:200px">
                                
                                 <asp:Label id="lblFileName" runat="server" Text="File to Import: " CssClass="labelText"></asp:Label>
                            </td>
				            <td>
                                <asp:FileUpload ID="fileUpload" runat="server" Width="320px"  EnableViewState="true"   />
                                <asp:RequiredFieldValidator EnableClientScript="false" ID="rfFileUpload" runat="server" ErrorMessage="File to Import is required." ControlToValidate="fileUpload" Display="None" />
                                <asp:RegularExpressionValidator EnableClientScript="false" ID="revFileUpload" runat="server" ErrorMessage="Only file types of (.csv | .txt) are allowed. File name should not contain spaces or special characters." ControlToValidate="fileUpload" Display="None" ValidationExpression="[a-zA-Z0_9].*\b(.csv|.CSV|.txt|.TXT)\b" ></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                     </table>
                </div>
            </div>
           
            <div class="row">
                <div class="col-md-12">
                    <asp:Button ID="btnOk" runat="server"  Text="OK" OnClick="btnOk_Click" Width="60px" OnClientClick="ShowLoading('Importing accounts, Please Wait.', 100, this);" />&nbsp;&nbsp;
                    <asp:Button ID="btnCancel" runat="server" CausesValidation="false" Text="Cancel" OnClick="btnCancel_Click" Width="60px" />&nbsp;&nbsp;
                    <asp:Button ID="btnDownload" runat="server" CausesValidation="false" Text="Download CSV Template" OnClick="btnDownload_Click" Width="180px" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel runat="server" ID="pnlResults"  Visible="false" CssClass="editor">
        <table class="editorContainer" style="width:100%; text-align:left " >
            <tr>
                <td><asp:Label runat="server" ID="lblImportProgress" Text="Import complete. The accounts have been imported." CssClass="labelText" /></td>                            
            </tr>
            <tr>
                <td><asp:Label runat="server" ID="lblImportErrors" Text="" CssClass="labelText Red" /></td>                            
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
