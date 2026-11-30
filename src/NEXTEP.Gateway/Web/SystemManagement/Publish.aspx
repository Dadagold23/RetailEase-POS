<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Publish.aspx.cs" Inherits="NEXTEP.Gateway.Web.SystemManagement.Publish" Title="Publish" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
    <style>
        #radioButtonMoreSpace {
            margin: 8px 4px 20px 10px;
        }

            #radioButtonMoreSpace input[type="radio"] {
                vertical-align: text-bottom !important;
            }

            #radioButtonMoreSpace label {
                vertical-align: baseline !important;
                margin-left: 5px;
                font-weight: normal !important;
            }

            #radioButtonMoreSpace .riTextBox {
                width: 313px !important;
                height: 27px !important;
            }

            #radioButtonMoreSpace .rcTimePopup {
                width: 22px !important;
                height: 25px !important;
            }

            #radioButtonMoreSpace .rcCalPopup {
                width: 22px !important;
                height: 25px !important;
                margin-left: 8px !important;
            }
    </style>
    <asp:Panel ID="pnlEditor" runat="server">
        <div class="editorContainer">
            <div class="editorTitle">
                <asp:Label ID="lblTitle" runat="server" Text="Publish" CssClass="editorTitleText"></asp:Label>
            </div>
            <div style="margin-top: 12px;">
                <asp:Label ID="lblError" runat="server" CssClass="labelText Red" Text=""></asp:Label>
                <div id="notifications_ValidationSummary" class="labelText Red" style="color: Red;">
                    <ul>
                        <li id="EffectiveDateInput_Empty" style="display: none;">Please enter date and time in mm/dd/yyyy & hh:mm format.</li>
                        <li id="EffectiveDateInput_Invalid" style="display: none;">Effective time should be greater than or equal to current time.</li>
                        <li id="EffectiveDateInput_UpperLimit" style="display: none;">Future date exceeds the maximum limit of 3 days.</li>
                    </ul>
                </div>
            </div>
            <div class="editor">
                <asp:Panel ID="pnlAdvanced" runat="server">
                    <div id="radioButtonMoreSpace">
                        <div>
                            <asp:RadioButton ID="rbPublishNow" Text="Publish Now" CssClass="dataText" runat="server" AutoPostBack="true"
                                OnCheckedChanged="rbPublishNow_CheckedChanged" GroupName="publish" Checked="true"></asp:RadioButton>
                        </div>
                        <div>
                            <asp:RadioButton ID="rbPublishLater" Text="Publish Later" CssClass="dataText" runat="server" AutoPostBack="true"
                                OnCheckedChanged="rbPublishLater_CheckedChanged" GroupName="publish"></asp:RadioButton>
                        </div>
                        <div style="padding-left: 18px;">
                            <asp:Label ID="lblEffectiveDate" runat="server" style="margin-right: 12px;" Text="Effective Time:" CssClass="labelText"></asp:Label>
							<telerik:RadDateTimePicker CssClass="dataTextSameSize" ID="EffectiveDateInput"
                                Style="display: inline-block" runat="server">
                            </telerik:RadDateTimePicker>
                            <div style="display: none;">
                                <asp:TextBox runat="server" ID="txtEffectiveDateInput" Width="80px" CssClass="dataText"></asp:TextBox>
                            </div>
                        </div>
                        <div>
                            <span class="labelText" style="display: block; margin-top: 10px;">Click 'OK' to publish all pending changes. </span>
                        </div>
                    </div>
                </asp:Panel>
            </div>
            <div class="clearfix editorfooter">
                <div class="fr">
                    <asp:Button ID="btnOK" runat="server" Text="OK" OnClientClick="return btnOK_OnClientClick();" OnClick="btnOK_Click" />
                    &nbsp;
                    <asp:Button ID="btnCancel" CssClass="fr" runat="server" Text="Cancel" OnClick="btnContinue_Click" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlSuccess" runat="server" Visible="false">
        <div class="editorContainer" style="width: 100%;">
            <div class="editorTitle">
                <asp:Label Width="100%" ID="lblSuccessTitle" runat="server" Text="Publish Pending" CssClass="editorTitleText"></asp:Label>
            </div>
            <div class="editor" style="margin-top: 6px; margin-left: 10px;">
                <asp:Label ID="lblMessage" runat="server" CssClass="labelText"></asp:Label>
            </div>
            <div class="clearfix editorfooter" style="width: 100%; margin-top: 20px;">
                <asp:Button ID="btnContinue" CssClass="fr" runat="server" Text="Continue" OnClick="btnContinue_Click" />
            </div>
        </div>
    </asp:Panel>
    <script>
        function btnOK_OnClientClick() {
            var radioChecked = $(":radio:checked").val();
            if (radioChecked == 'rbPublishNow') {
                return true;
            }

            var effectiveDateInput = $find("ctl00_cph_EffectiveDateInput_dateInput");
            if (effectiveDateInput.get_selectedDate() == null || effectiveDateInput.get_selectedDate() == '') {
                $('#EffectiveDateInput_Empty').css('display', '');
                $("#EffectiveDateInput_Invalid").css('display', 'none');
                return false;
            }
            else {
                $('#EffectiveDateInput_Empty').css('display', 'none');
            }

            var txtEffectiveDateInput = $("#ctl00_cph_txtEffectiveDateInput").val();
            var serverCurrentTime = new Date(txtEffectiveDateInput);
            serverCurrentTime.setSeconds(0);
            if (effectiveDateInput.get_selectedDate() >= serverCurrentTime) {
                $("#EffectiveDateInput_Invalid").css('display', 'none');
            } else {
                $("#EffectiveDateInput_Invalid").css('display', '');
                return false;
            }

            // Validate that if the user selects beyond the maximum limit of 3 days
            serverCurrentTime = new Date(txtEffectiveDateInput);
            serverCurrentTime.setDate(serverCurrentTime.getDate() + 3);
            if (effectiveDateInput.get_selectedDate() < serverCurrentTime) {
                $("#EffectiveDateInput_UpperLimit").css('display', 'none');
            } else {
                $("#EffectiveDateInput_UpperLimit").css('display', '');
                return false;
            }

            return true;
        }

        $(function () {
            var txtEffectiveDateInput = $("#ctl00_cph_txtEffectiveDateInput");
            if (txtEffectiveDateInput.val()) {
                var serverCurrentTime = new Date(txtEffectiveDateInput.val());
                serverCurrentTime.setSeconds(serverCurrentTime.getSeconds() + 1);
                setInterval(function UpdateSystemTime() {
                    serverCurrentTime.setSeconds(serverCurrentTime.getSeconds() + 1);
                    txtEffectiveDateInput.val(serverCurrentTime);
                }, 1000);
            }
        });
    </script>
</asp:Content>
