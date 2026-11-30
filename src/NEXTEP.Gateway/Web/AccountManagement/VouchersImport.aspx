<%@ Page Title="Import Vouchers" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="VouchersImport.aspx.cs" Inherits="NEXTEP.Gateway.Web.AccountManagement.VouchersImport" %>
<%@ Register Src="../../WebControls/MultiLocationsPrompt.ascx" TagName="MultiLocationsPrompt" TagPrefix="uc1" %>
<%@ Register Src="GuestAccountTypePrompt.ascx" TagName="GuestAccountTypePrompt" TagPrefix="uc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">
        function checkTextAreaMaxLength(textBox, e, length) {

            var mLen = textBox["MaxLength"];
            if (null == mLen) {
                mLen = length;
            }

            var maxLength = parseInt(mLen);
            if (!checkSpecialKeys(e)) {
                if (textBox.value.length > maxLength - 1) {
                    if (window.event) { //IE
                        e.returnValue = false;
                    }
                    else { //Firefox
                        e.preventDefault();
                    }
                }
            }

            textBox.value = textBox.value.substring(0, length);
        }

        function checkSpecialKeys(e) {
            if (e.keyCode != 8 && e.keyCode != 46 && e.keyCode != 37 && e.keyCode != 38 && e.keyCode != 39 && e.keyCode != 40) {
                return false;
            }
            else {
                return true;
            }
        }
    </script>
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
                            <td colspan="2"><asp:Label ID="lblImportUtilityTitle" Width="100%" runat="server" Text="Import Vouchers" CssClass="editorTitleText"></asp:Label></td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <asp:Label id="Label8" runat="server" Text="Select import options and then select a file to import:" CssClass="labelText"></asp:Label><br />
                            </td>
                        </tr>
                       
                        <tr>
                            <td colspan="2">
                                    <asp:Panel ID="pnlHouseAccount" runat="server" >
                                        <table>
                                             <tr>
                                                <td style="width:200px"><asp:Label id="Label2" runat="server" Text="Account Type:" CssClass="labelText"></asp:Label></td>
                                                <td><uc1:GuestAccountTypePrompt runat="server" ID="atpType" DisplayText="" ShowLabel="false" ReadOnly="true" FilterBy="4" LoadEmptyRow="false"/></td>
                                            </tr>
                                        </table>
                                </asp:Panel>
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
                            <td style="text-wrap:none; width:200px">
                                
                                 <asp:Label id="lblFileName" runat="server" Text="File to Import: " CssClass="labelText"></asp:Label>
                            </td>
				            <td>
                                <asp:FileUpload ID="fileUpload" runat="server" Width="320px"  EnableViewState="true"   />
                                <asp:RequiredFieldValidator EnableClientScript="false" ID="rfFileUpload" runat="server" ErrorMessage="File to Import is required." ControlToValidate="fileUpload" Display="None" />
                                <asp:RegularExpressionValidator EnableClientScript="false" ID="revFileUpload" runat="server" ErrorMessage="Only file types of (.csv | .txt) are allowed. File name should not contain spaces or special characters." ControlToValidate="fileUpload" Display="None" ValidationExpression="[a-zA-Z0_9].*\b(.csv|.CSV|.txt|.TXT)\b" ></asp:RegularExpressionValidator>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:CheckBox ID="chkEmailOnCreation" runat="server" Checked="True" Text="&nbsp; Email On Creation" CssClass="dataText" />
                                <asp:CheckBox ID="chkEmailMe" runat="server" Checked="False" Text="&nbsp; Email Me" CssClass="dataText" />
                            </td>
                        </tr>
                     </table>
                </div>
            </div>
            <div class="column" id="divEmailDetails" runat="server" >
                <div class="row">
                    <div class="col-md-12">
                        <div class="editorTitle">
                            <asp:Label ID="lblEmailText" runat="server" Text="Customize Email Text" CssClass="editorTitleText" />
                        </div>
                    </div>
                </div>
                <div class="row">
                    <div class="col-md-12">
                        <asp:Label Width="150px" ID="lblEmailSubject" Text="Subject: " runat="server" CssClass="labelText" style="vertical-align: top;"/>
                        <asp:TextBox Width="500px" ID="txtEmailSubject" runat="server" CssClass="labelText" MaxLength="100" onblur="checkTextAreaMaxLength(this,event,'100');" onkeyDown="checkTextAreaMaxLength(this,event,'100');" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12">
                        <asp:Label Width="150px" ID="lblEmailBody" Text="Body: " runat="server" CssClass="labelText" style="vertical-align: top;"/>
				        <asp:TextBox ID="txtEmailBody" CssClass="dataText" MaxLength="500" TextMode="MultiLine" Rows="5" Width="500px" runat="server" onblur="checkTextAreaMaxLength(this,event,'500');" onkeyDown="checkTextAreaMaxLength(this,event,'500');" />
                    </div>
                </div>

                <div class="row">
                    <div class="col-md-12">
                        <asp:Button ID="btnPreviewEmail" runat="server" CausesValidation="false" Text="Send Preview Email"  CssClass="labelText" OnClick="btnPreviewEmail_Click"/>
                    </div>
                </div>
            </div>
           <div class="row">
                <br/>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Button ID="btnOk" runat="server"  Text="OK" OnClick="btnOk_Click" Width="60px" OnClientClick="if (confirm('Are you sure you want to import this file?')){ShowLoading('Importing vouchers, Please Wait.', 100, this);}else{return false;}" />&nbsp;&nbsp;
                    <asp:Button ID="btnCancel" runat="server" CausesValidation="false" Text="Cancel" OnClick="btnCancel_Click" Width="60px" />&nbsp;&nbsp;
                    <asp:Button ID="btnDownload" runat="server" CausesValidation="false" Text="Download CSV Template" OnClick="btnDownload_Click" Width="180px" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel runat="server" ID="pnlResults"  Visible="false" CssClass="editor">
        <table class="editorContainer" style="width:100%; text-align:left " >
            <tr>
                <td><asp:Label runat="server" ID="lblImportProgress" Text="Import complete. The vouchers have been imported." CssClass="labelText" /></td>                            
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