<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="SurveysManagement.aspx.cs" Inherits="NEXTEP.Gateway.Web.LocationMaintenance.SurveysManagement" Title="Surveys" %>

<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="head" runat="server">
    <style>
        #ctl00_cph_grdSurveys {
            border-width: 1px !important;
            border-color: black !important;
        }
        .rgNoRecords {
            height: 80px;
        }
        .RadGrid .rgMasterTable {
            border-collapse: collapse !important;
        }
    </style>
</asp:Content>

<asp:Content ID="CPHContent" ContentPlaceHolderID="cph" runat="server">

    <asp:Panel ID="pnlList" runat="server">
        <div class="editor">
            <telerik:RadGrid ID="grdSurveys" runat="server" AllowSorting="false" AllowPaging="false"
                OnItemCommand="grdSurveys_ItemCommand"
                OnPreRender="grdSurveys_PreRender">
                <MasterTableView AutoGenerateColumns="False" BorderWidth="0" DataKeyNames="SurveyId"
                    TableLayout="Fixed" ClientDataKeyNames="SurveyId" NoMasterRecordsText="">
                    <Columns>
                        <telerik:GridTemplateColumn HeaderText="Survey">
                            <ItemTemplate>
                                <asp:LinkButton ToolTip="Edit Survey" ID="lnkEditSurvey" OnClick="EditSurvey" runat="server"
                                    Text='<%# string.IsNullOrEmpty(Eval("SurveyName").ToString()) ? "Edit" : Eval("SurveyName") %>'
                                    ForeColor="#1b3e91" CommandArgument='<%# Eval("SurveyId")%>'></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Left" />
                            <HeaderStyle HorizontalAlign="Left" />
                        </telerik:GridTemplateColumn>

                        <telerik:GridBoundColumn HeaderText="Active On" DataField="ActiveOn">
                            <HeaderStyle HorizontalAlign="Center" Width="200px" />
                            <ItemStyle HorizontalAlign="Center" />
                        </telerik:GridBoundColumn>

                        <telerik:GridTemplateColumn UniqueName="EnableItem" HeaderText="On/Off">
                            <ItemTemplate>
                                <asp:ImageButton ID="btnEnableItem" runat="server" CommandName="Enable" CausesValidation="false"
                                    AlternateText='<%# Eval("IsEnabled") %>' CommandArgument='<%# Eval("SurveyId")%>'></asp:ImageButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle HorizontalAlign="Center" Width="100px" />
                        </telerik:GridTemplateColumn>


                        <telerik:GridTemplateColumn UniqueName="RemoveItem" HeaderText="Delete">
                            <ItemTemplate>
                                <asp:ImageButton ID="btnRemoveItem" runat="server" CommandName="Remove" CausesValidation="false"
                                    CommandArgument='<%# Eval("SurveyId")%>' ForeColor="#1B3E91" ImageUrl="~/Images/Delete.png" AlternateText="Remove"></asp:ImageButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle HorizontalAlign="Center" Width="100px" />
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </div>

        <div class="clearfix editorfooter">
            <div class="fl">
                <asp:Button ID="btnCreateSurvey" runat="server" Text="Create Survey" OnClick="btnCreateSurvey_Click" />
            </div>
            <div class="fr">
                <asp:Button ID="btnReturn" runat="server" Text="Cancel" OnClick="btnReturn_Click" />
            </div>
        </div>
    </asp:Panel>

</asp:Content>