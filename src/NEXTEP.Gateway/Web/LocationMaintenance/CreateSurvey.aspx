<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="CreateSurvey.aspx.cs" Inherits="NEXTEP.Gateway.Web.LocationMaintenance.CreateSurvey" Title="Create Survey" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="head" runat="server">
    <script src="../../Scripts/bootstrap-tooltip.js"></script>
    <script type="text/javascript">       
        $(document).ready(function () {
            $('[data-toggle="tooltip"]').tooltip();
            $('#divSurveyQuestion input[type="text"]')
                .each(function (index, item) {
                    getTextLength(item);
                });
        });

        function getTextLength(textBox) {
            var text = $(textBox).val();
            var len = text.length;
            var classNameForlimitSpan = $(textBox).attr("associateditem");
            $("span[class='" + classNameForlimitSpan + "']").text(len);
        };

        function checkTextAreaMaxLength(textBox, e, length) {
            var mLen = textBox["MaxLength"];
            if (null == mLen)
                mLen = length;

            var maxLength = parseInt(mLen);
            if (!checkSpecialKeys(e)) {
                var classNameForlimitSpan = $(textBox).attr("associateditem");
                if (textBox.value.length > maxLength - 1) {
                    textBox.value = textBox.value.substring(0, maxLength);
                    $("span[class='" + classNameForlimitSpan + "']").text(maxLength);
                    if (window.event)
                        e.returnValue = false;
                    else
                        e.preventDefault();
                }
                else {
                    $("span[class='" + classNameForlimitSpan + "']").text(textBox.value.length);
                }
            }
        }
        function checkSpecialKeys(e) {
            if (e.keyCode != 8 && e.keyCode != 46 && e.keyCode != 37 && e.keyCode != 38 && e.keyCode != 39 && e.keyCode != 40)
                return false;
            else
                return true;
        }
    </script>

    <style>
        .checkbox_align {
            margin-top: 0 !important;
        }

        .imageButton_OnOff {
            width: 30px;
            height: 20px;
        }

        .imageQuestion {
            vertical-align: 20%;
            width: 8px;
            height: 11px;
        }

        .RadGrid .rgMasterTable, .RadGrid .rgDetailTable, .RadGrid .rgEditForm table {
            border-collapse: collapse !important;
        }

        .tooltip {
            position: absolute;
            z-index: 1030;
            display: block;
            font-size: 10px;
            line-height: 1.4;
            opacity: 0;
            filter: alpha(opacity=0);
            visibility: visible;
        }

            .tooltip.in {
                opacity: 1.0;
            }

            .tooltip.top {
                padding: 5px 0;
                margin-top: -5px;
            }

        .tooltip-inner {
            max-width: 150px;
            padding: 10px;
            color: #ffffff;
            text-align: center;
            text-decoration: none;
            background-color: #284775;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
            border-radius: 4px;
        }

        #ctl00_cph_grdRating {
            border-width: 0 !important;
        }

        #ctl00_cph_grdFreeForm {
            border-width: 0 !important;
        }

        .margin-top30 {
            margin-top: 30px;
        }
    </style>
</asp:Content>

<asp:Content ID="CPHContent" ContentPlaceHolderID="cph" runat="server">

    <asp:Panel ID="pnlList" runat="server">
        <div class="editor" style="border-width: 1px; border-radius: 5px; padding: 4px; background-color: white;">
            <div class="editorTitle" style="height: 29px; padding-top: 3px; padding-left: 3px;">
                <asp:Label ID="lblCreateSurvey" class="editorTitleText" runat="server" Text="Create Survey"></asp:Label>
            </div>
            <div style="margin: 11px 5px 10px 6px; display: flex;">
                <div style="display: flex; align-items: center;">
                    <asp:Label ID="lblSurveyTitle" CssClass="labelText" runat="server" Text="Survey Title:"></asp:Label>
                    <span style="color: red; vertical-align: sub; margin-right: 13px;">*</span>
                    <asp:TextBox ID="txtSurveyTitle" runat="server" CssClass="dataText" Width="400px" Height="27px"
                        MaxLength="100" placeholder="Give your survey a name ex. Customer Feedback Survey" Text=''></asp:TextBox>

                    <span class="labelText" style="margin-left: 45px; margin-right: 30px;">Active On:</span>
                    <span class="labelText" style="display:none; margin-right: 5px;">Kiosk</span> <%--Hide the kiosk option temporarily, until FST-842 release--%>
                    <asp:CheckBox ID="chkKiosk" runat="server" CssClass="checkbox_align" Checked="false" />
                    <span class="labelText" style="margin-right: 5px;">Online Ordering</span><%--Hide the kiosk option temporarily, until FST-842 release, remove margin-left:20px;--%>
                    <asp:CheckBox ID="chkOnline" runat="server" CssClass="checkbox_align" Checked="false" />
                    <span class="labelText" style="margin-left: 20px; margin-right: 5px;">Mobile</span>
                    <asp:CheckBox ID="chkMobile" runat="server" CssClass="checkbox_align" Checked="false" />
                </div>
                <div style="display: flex; justify-content: flex-end; align-items: center; flex: 1;">
                    <span class="labelText" style="margin-right: 8px;">On/Off</span>
                    <asp:ImageButton ID="btnEnableItem" runat="server" CssClass="imageButton_OnOff" OnClick="btnEnableItem_Click"></asp:ImageButton>
                </div>
            </div>
            <div id="divSurveyQuestion" class="editor" style="border-width: 1px; padding: 0; background-color: white; min-height: 450px;">
                <telerik:RadGrid ID="grdRating" runat="server" AllowSorting="false" AllowPaging="false"
                    OnRowDrop="grdRating_OnRowDrop"
                    OnItemCommand="grdRating_ItemCommand">
                    <ClientSettings AllowRowsDragDrop="true">
                        <Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
                    </ClientSettings>
                    <MasterTableView BorderWidth="0" AutoGenerateColumns="False" DataKeyNames="SurveyQuestionNumber" TableLayout="Fixed"
                        ClientDataKeyNames="SurveyQuestionNumber" NoMasterRecordsText="">
                        <Columns>
                            <telerik:GridDragDropColumn HeaderStyle-Width="16px" />

                            <telerik:GridTemplateColumn HeaderText="Question">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurveyQuestionNumber" runat="server" Text='<%# $"Rating Question 0{Eval("SurveyQuestionNumber")}:" %>'
                                        ForeColor="#000000"></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" />
                                <HeaderStyle HorizontalAlign="Left" Width="150px" />
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="">
                                <ItemTemplate>
                                    <asp:TextBox ID="txtSurveyQuestionTitle" runat="server" Width="750px" MaxLength="100" CssClass="dataText"
                                        associateditem='<%# "ratingLimitForDesp_" + Eval("SurveyQuestionNumber") %>' Text='<%# Eval("SurveyQuestionTitle") %>'
                                        onkeyup="getTextLength(this);" onkeydown="checkTextAreaMaxLength(this,event,'100');"
                                        onblur="checkTextAreaMaxLength(this,event,'100');"></asp:TextBox>
                                    <div class="limitDescription" style="display: inline;">
                                        <asp:Label ID="limitForDesp" CssClass='<%# "ratingLimitForDesp_" + Eval("SurveyQuestionNumber") %>' runat="server" Text="0"></asp:Label>/<asp:Label ID="Label3" runat="server" Text="100"></asp:Label>
                                    </div>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" />
                                <HeaderStyle HorizontalAlign="Left" />
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn UniqueName="RemoveItem" HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hfSurveyQuestionNumber" runat="server" Value='<%# Eval("SurveyQuestionNumber")%>' />
                                    <asp:ImageButton ID="btnRemoveItem" runat="server" CommandName="Remove" CausesValidation="false"
                                        CommandArgument='<%# Eval("SurveyQuestionNumber")%>' ForeColor="#1B3E91" ImageUrl="~/Images/Delete.png"
                                        AlternateText="Remove"></asp:ImageButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                                <HeaderStyle HorizontalAlign="Center" Width="100px" />
                            </telerik:GridTemplateColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
                <div style="margin-top: 10px; margin-left: 23px;">
                    <asp:Button ID="btnAddRating" runat="server" Text="Add Rating" OnClick="btnAddRating_Click" />
                    <asp:ImageButton ID="imgBtnRatingQuestion" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                        data-original-title="Create a question that allows a user to respond with a 1 to 5 star rating. 5 questions max." />
                </div>
                <telerik:RadGrid ID="grdFreeForm" runat="server" CssClass="margin-top30" AllowSorting="false"
                    AllowPaging="false" ShowHeader="false"
                    OnRowDrop="grdFreeForm_OnRowDrop"
                    OnItemCommand="grdFreeForm_ItemCommand"
                    OnPreRender="grdFreeForm_PreRender">
                    <ClientSettings AllowRowsDragDrop="true">
                        <Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
                    </ClientSettings>
                    <MasterTableView BorderWidth="0" AutoGenerateColumns="False" DataKeyNames="SurveyQuestionNumber" TableLayout="Fixed"
                        ClientDataKeyNames="SurveyQuestionNumber" NoMasterRecordsText="">
                        <Columns>
                            <telerik:GridDragDropColumn HeaderStyle-Width="16px" />

                            <telerik:GridTemplateColumn HeaderText="Question">
                                <ItemTemplate>
                                    <asp:Label ID="lblSurveyQuestionNumber" runat="server" Text='<%# $"Free Form Question 0{Eval("SurveyQuestionNumber")}:" %>'></asp:Label>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" />
                                <HeaderStyle HorizontalAlign="Left" Width="150px" />
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn HeaderText="">
                                <ItemTemplate>
                                    <asp:HiddenField ID="hfSurveyQuestionNumber" runat="server" Value='<%# Eval("SurveyQuestionNumber")%>' />
                                    <asp:TextBox ID="txtSurveyQuestionTitle" runat="server" Width="750px" MaxLength="100" CssClass="dataText"
                                        associateditem='<%# "freeFormLimitForDesp_" + Eval("SurveyQuestionNumber") %>' Text='<%# Eval("SurveyQuestionTitle") %>'
                                        onkeyup="getTextLength(this);" onkeydown="checkTextAreaMaxLength(this,event,'100');"
                                        onblur="checkTextAreaMaxLength(this,event,'100');"></asp:TextBox>
                                    <div class="limitDescription" style="display: inline;">
                                        <asp:Label ID="limitForDesp" CssClass='<%# "freeFormLimitForDesp_" + Eval("SurveyQuestionNumber") %>' runat="server" Text="0"></asp:Label>/<asp:Label ID="Label3" runat="server" Text="100"></asp:Label>
                                    </div>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Left" />
                                <HeaderStyle HorizontalAlign="Left" />
                            </telerik:GridTemplateColumn>

                            <telerik:GridTemplateColumn UniqueName="RemoveItem" HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:ImageButton ID="btnRemoveItem" runat="server" CommandName="Remove" CausesValidation="false"
                                        CommandArgument='<%# Eval("SurveyQuestionNumber")%>' ForeColor="#1B3E91" ImageUrl="~/Images/Delete.png"
                                        AlternateText="Remove"></asp:ImageButton>
                                </ItemTemplate>
                                <ItemStyle HorizontalAlign="Center" />
                                <HeaderStyle HorizontalAlign="Center" Width="100px" />
                            </telerik:GridTemplateColumn>
                        </Columns>
                    </MasterTableView>
                </telerik:RadGrid>
                <div style="margin-top: 10px; margin-bottom: 30px; margin-left: 23px;">
                    <asp:Button ID="btnAddFreeForm" runat="server" Text="Add Free Form" OnClick="btnAddFreeForm_Click" />
                    <asp:ImageButton ID="imgBtnFreeFormQuestion" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                        data-original-title="Create a question that allows a user to respond with a comment. 5 questions max." />
                </div>
            </div>
        </div>

        <div class="clearfix editorfooter">
            <div class="fr">
                <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" />
                &nbsp;&nbsp;
				<asp:Button ID="btnReturn" runat="server" Text="Cancel" OnClick="btnReturn_Click"
                    OnClientClick="return confirm('Cancel changes and return to the surveys page without saving?');" />
            </div>
        </div>
    </asp:Panel>
</asp:Content>
