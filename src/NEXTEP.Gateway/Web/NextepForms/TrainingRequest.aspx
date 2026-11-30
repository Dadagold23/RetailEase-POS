<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" EnableViewState="true" ViewStateMode="Enabled" CodeBehind="TrainingRequest.aspx.cs" Inherits="NEXTEP.Gateway.Web.NextepForms.TrainingRequest" Title="Training" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">
    <asp:Panel ID="pnlEditor" runat="server" Visible="true">

        <div class="editorContainer">
            <div class="editorTitle">
                <asp:Label ID="lblTitle" Width="425" runat="server" Text="Training Request Form" CssClass="editorTitleText"></asp:Label>
            </div>
            <div class="editor">
                <table id="inputWithSameSizeMoreBorderSpace">
                    <tr class="trTopBorder2px">
                        <td colspan="2">
                            <asp:Label ID="Label12" runat="server" Text="Please submit a request for help. A representative will be in touch to provide personalized training." CssClass="labelHeaderText"></asp:Label>
                        </td>
                    </tr>
                    <tr class="trTopBorder8px">
                        <td colspan="2">
                            <asp:Label ID="lblError" runat="server" CssClass="labelText Red" Text=""></asp:Label>
                            <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="labelText Red" />
                        </td>
                    </tr>
                    <tr>
                        <td class="fixedwidth139">
                            <asp:Label ID="lblLocation" runat="server" Text="Revenue Center" CssClass="labelText"></asp:Label>
                            <span class="redMark">*</span>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlLocation" runat="server" CssClass="dataTextSameSize" onchange="selectIndexChanged(this);"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="ddlLocation"
                                ErrorMessage="Revenue Center is required" InitialValue="-1" Display="None">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr class="trTopBorder4px">
                        <td>
                            <asp:Label ID="lblTrainingSubject" runat="server" CssClass="labelText" Text="Training Subject:"></asp:Label>
                            <span class="redMark">*</span>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlTrainingSubject" runat="server" CssClass="dataTextSameSize" onchange="selectIndexChanged(this);"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="ddlTrainingSubject"
                                ErrorMessage="Training Subject is required" InitialValue="-1" Display="None">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr class="trTopBorder4px">
                        <td>
                            <asp:Label ID="lblYourTimeZone" runat="server" CssClass="labelText" Text="Your Time Zone:"></asp:Label>
                            <span class="redMark">*</span>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlYourTimeZone" runat="server" CssClass="dataTextSameSize" onchange="selectIndexChanged(this);"></asp:DropDownList>
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="ddlYourTimeZone"
                                ErrorMessage="Your Time Zone is required" InitialValue="-1" Display="None">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>
                    <tr class="trTopBorder4px">
                        <td>
                            <asp:Label ID="lblPreferredTrainingTime" runat="server" CssClass="labelText" Text="Preferred Training Time:"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlPreferredTrainingTime" runat="server" CssClass="dataTextSameSize" onchange="selectIndexChanged(this);"></asp:DropDownList>
                        </td>
                    </tr>
                    <tr class="trTopBorder4px">
                        <td class="verticalAlignTop">
                            <asp:Label ID="lblComments" runat="server" Text="Additional Comments or Requests:" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <div style="display: inline-block;">
                                <asp:TextBox ID="txtComments" runat="server" ClientIDMode="Static" TextMode="MultiLine" Height="104px" Width="313px" CssClass="dataTextSameSize" Rows="4" MaxLength="500"
                                    Columns="50" onkeyup="getTextLength(this);" onkeydown="checkTextAreaMaxLength(this,event,'500');" onblur="checkTextAreaMaxLength(this,event,'500');"></asp:TextBox>
                                <div class="limitDescription">
                                    <asp:Label ID="limitForDesp" ClientIDMode="Static" runat="server" Text="0"></asp:Label>/<asp:Label ID="Label3" runat="server" Text="500"></asp:Label>
                                </div>
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
            <div class="clearfix editorfooter">
                <div class="fr">
                    <asp:Button ID="btnOK" runat="server" Text="Submit" OnClick="btnOK_Click" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlSuccess" runat="server" Visible="false">
        <div class="editorContainer" style="width: 100%">
            <div class="editorTitle">
                <asp:Label ID="lblSuccessTitle" Width="500" runat="server" Text="Training Request Confirmation" CssClass="editorTitleText"></asp:Label>
            </div>
            <div class="editor">
                <asp:Label ID="lblMessage" runat="server" Text="Your request has been submitted.<br>A Nextep training representative will reach out to you as soon as possible to schedule a virtual training session, which will be held via Google Meet.<br>" CssClass="confirmationMessage marginLeft10px"></asp:Label>
            </div>
            <div class="clearfix editorfooter">
                <asp:Button ID="btnContinue" runat="server" CssClass="fr" Text="Continue" OnClick="btnContinue_Click" />
            </div>
        </div>
    </asp:Panel>
    <script>
        function getTextLength(el) {
            var text = $(el).val();
            var len = text.length;
            $("#limitForDesp").text(len);
        };

        function checkTextAreaMaxLength(textBox, e, length) {
            var mLen = textBox["MaxLength"];
            if (null == mLen)
                mLen = length;

            var maxLength = parseInt(mLen);
            if (!checkSpecialKeys(e)) {
                if (textBox.value.length > maxLength - 1) {
                    $('#txtComments').val(textBox.value.substring(0, maxLength));
                    $("#limitForDesp").text(maxLength);
                    if (window.event)
                        e.returnValue = false;
                    else
                        e.preventDefault();
                }
                else {
                    $("#limitForDesp").text($('#txtComments').val().length);
                }
            }
        }
        function checkSpecialKeys(e) {
            if (e.keyCode != 8 && e.keyCode != 46 && e.keyCode != 37 && e.keyCode != 38 && e.keyCode != 39 && e.keyCode != 40)
                return false;
            else
                return true;
        }

        var unSelected = "#CCCCCC";
        var selected = "#000000";

        function selectIndexChanged(ele) {
            var selectItem = $(ele).val();
            if (selectItem == $(ele).find('option[value=-1]').val()) {
                $(ele).css("color", unSelected);
            } else {
                $(ele).css("color", selected);
            }
        }

        function selectInit() {
            $.each($("select"), function (index, item) {
                selectIndexChanged(item);
            });
            $("option").css("color", selected);
        }
    </script>
</asp:Content>
