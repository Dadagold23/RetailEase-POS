<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="ThemeMaintenance.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.ThemeMaintenance" Title="Theme Maintenance" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
    <script type="text/javascript">

        _resizeGrid = '<%= dgThemes2.ClientID %>';
        _resizeGridOffset = 100;

        _resizeGrid2 = '<%= dgTemplate2.ClientID %>';
        _resizeGridOffset2 = 100;
    </script>
    <script type="text/javascript">
        function OpenWindow(url, themename) {
            var what2load = window.location.protocol + "//" + window.location.host + "/" + window.location.pathname.split('/')[1] + "/" + "EditOnlineOrderingURL.aspx?Key=" + url;
            var contwindow = $find("<%= ContentWindow.ClientID %>");
            contwindow.argument = url + "||" + themename;
            contwindow.show(what2load, "Edit Online Ordering URL");
            return false;
        }

        function clientClose(sender, args) {
            if (args.get_argument() != null) {
                location.reload();

            }
        }


    </script>

</asp:Content>


<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">

    <asp:Panel ID="pnlGrid" runat="server" ScrollBars="Auto">
        <div class="pageToolbar">
            <asp:Label ID="lblThemeTitle" runat="server" CssClass="toolbarText" Text="Add, Edit, and Remove Templates for Themes" />
        </div>
        <telerik:RadWindow RenderMode="Auto" runat="server" Height="150px" ID="ContentWindow" NavigateUrl="EditOnlineOrderingURL.aspx" OnClientClose="clientClose" ReloadOnShow="true"
            Style="display: none;" Behaviors="Default" InitialBehaviors="None" Title="Content Window" Animation="Fade" EnableShadow="False" KeepInScreenBounds="True" Modal="True" VisibleOnPageLoad="false" ShowContentDuringLoad="False" VisibleStatusbar="False" VisibleTitlebar="False" DestroyOnClose="False">
        </telerik:RadWindow>
        <telerik:RadGrid ID="dgThemes2" runat="server" OnItemCommand="dgThemes2_ItemCommand" OnItemDataBound="dgThemes2_ItemDataBound" OnNeedDataSource="dgThemes2_NeedDataSource">
            <ClientSettings>
                <Scrolling AllowScroll="true" ScrollHeight="500px" UseStaticHeaders="true" SaveScrollPosition="true" />
                <ClientEvents OnGridCreated="SetGridSize" />
                <Resizing AllowColumnResize="True" />
            </ClientSettings>
            <MasterTableView>
                <ItemStyle HorizontalAlign="Left" />
                <RowIndicatorColumn Visible="False">
                </RowIndicatorColumn>
                <ExpandCollapseColumn Created="True">
                </ExpandCollapseColumn>
                <Columns>
                    <telerik:GridTemplateColumn HeaderText="Allow Empty.swf" UniqueName="AllowEmpty">
                        <ItemTemplate>
                            <asp:CheckBox ID="chkAllowEmpty" runat="server" Enabled="<%# !IsReadOnly %>" AutoPostBack="true" OnCheckedChanged="chkAllowEmpty_Clicked" />
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Center" />
                        <HeaderStyle Width="120px" HorizontalAlign="Center" />
                    </telerik:GridTemplateColumn>

                    <telerik:GridBoundColumn UniqueName="ThemeName" DataField="ThemeName" HeaderText="Theme">
                        <HeaderStyle Width="200px" />
                    </telerik:GridBoundColumn>
                    <telerik:GridHyperLinkColumn UniqueName="OnlineOrderingUrlSetup" DataNavigateUrlFields="OnlineOrderingUrl" HeaderText="URL" Target="ContentWindow">                     
                    <HeaderStyle Width="200px" />
                    </telerik:GridHyperLinkColumn>

                    <telerik:GridTemplateColumn HeaderText="Kiosk Template">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkAddK" Visible='<%# (!IsReadOnly && !Convert.ToBoolean(Eval("TemplatesExist")))%>' CommandArgument='<%# Eval("ThemeName").ToString() %>' runat="server" Text="Add" CommandName="AddKiosk"></asp:LinkButton>
                            &nbsp;
								<asp:LinkButton ID="lnkEditK" Visible='<%# Convert.ToBoolean(Eval("TemplatesExist"))%>' CommandArgument='<%# Eval("ThemeName").ToString() %>' runat="server" Text="Edit" CommandName="EditKiosk"></asp:LinkButton>
                            &nbsp;
								<asp:ImageButton ID="lnkDeleteK" Visible='<%# (!IsReadOnly && Convert.ToBoolean(Eval("TemplatesExist")))%>' runat="server" AlternateText="Delete" OnClientClick="return confirm('Are you sure you want to delete this template? Deleting a template can cause the menu to stop working.');" CommandArgument='<%# Eval("ThemeName").ToString() %>' CommandName="DeleteTemplateK" ImageUrl="~/Images/delete.png"></asp:ImageButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>

                    <telerik:GridTemplateColumn HeaderText="Menu Board Template">
                        <ItemTemplate>
                            <asp:LinkButton ID="lnkAddMB" Visible='<%# (!IsReadOnly && !Convert.ToBoolean(Eval("MenuBoardsExist")))%>' CommandArgument='<%# Eval("ThemeName").ToString() %>' runat="server" Text="Add" CommandName="AddMB"></asp:LinkButton>
                            &nbsp;
								<asp:LinkButton ID="lnkEditMB" Visible='<%# Convert.ToBoolean(Eval("MenuBoardsExist"))%>' CommandArgument='<%# Eval("ThemeName").ToString() %>' runat="server" Text="Edit" CommandName="EditMB"></asp:LinkButton>
                            &nbsp;
								<asp:ImageButton ID="lnkDeleteMB" Visible='<%# (!IsReadOnly && Convert.ToBoolean(Eval("MenuBoardsExist")))%>' runat="server" AlternateText="Delete" OnClientClick="return confirm('Are you sure you want to delete this template? Deleting a template can cause the menu to stop working.');" CommandArgument='<%# Eval("ThemeName").ToString() %>' CommandName="DeleteTemplateMB" ImageUrl="~/Images/delete.png"></asp:ImageButton>
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>
                    <telerik:GridTemplateColumn>
                        <ItemTemplate>
                            <asp:Button ID="btnThemeRefresh" CommandName="ThemeRefresh" CommandArgument='<%# Eval("ThemeName").ToString() %>' Text="Refresh Theme" runat="server" CausesValidation="false" />
                        </ItemTemplate>
                    </telerik:GridTemplateColumn>


                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </asp:Panel>


    <asp:Panel ID="pnlEditTemplate" runat="server" Visible="False">
        <cc1:ConfirmButtonExtender ID="cofirmUpload" runat="server" TargetControlID="btnUpload" ConfirmText="Uploading will override the existing template. Are you sure you want to do this?"></cc1:ConfirmButtonExtender>
        <cc1:ConfirmButtonExtender ID="confirmDownLoad" runat="server" TargetControlID="btnDownload" ConfirmText="Downloading will save any pending changes. Would you like to download?"></cc1:ConfirmButtonExtender>

        <div>
            <asp:Label ID="lblTitle" runat="server" CssClass="toolbarText" Text="" />
        </div>

        <div class="editor">
            <telerik:RadGrid ID="dgTemplate2" runat="server" OnPreRender="dgTemplate2_PreRender" OnItemCommand="dgTemplate2_ItemCommand">
                <ClientSettings>
                    <Scrolling AllowScroll="true" ScrollHeight="500px" UseStaticHeaders="true" SaveScrollPosition="true" />
                </ClientSettings>
                <MasterTableView>
                    <Columns>
                        <telerik:GridBoundColumn DataField="name" HeaderText="Name" HeaderStyle-Width="350px" HeaderStyle-HorizontalAlign="Left" />
                        <telerik:GridTemplateColumn>
                            <ItemTemplate>
                                <asp:ImageButton ID="btnUp" runat="server" ImageUrl="~/Images/up_arrow.gif" CommandName="MoveUp" CommandArgument='<%# Eval("name") %>' />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Right" Width="25px" />
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn>
                            <ItemTemplate>
                                <asp:ImageButton ID="btnDown" runat="server" ImageUrl="~/Images/down_arrow.gif" CommandName="MoveDown" CommandArgument='<%# Eval("name")%>' />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Right" Width="25px" />
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" Visible='<%# IsTemplateTypeEditable(Eval("name").ToString()) %>' runat="server" Text="Edit" CommandArgument='<%# Eval("name").ToString() %>' CommandName="EditTemplateType"></asp:LinkButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" Width="100px" />
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="">
                            <ItemTemplate>
                                <asp:ImageButton ImageUrl="~/Images/delete.png" ID="lnkDelete" Visible='<%# !IsReadOnly %>' runat="server" AlternateText="Delete" OnClientClick="return confirm('Delete this template type?');" CommandArgument='<%# Eval("name").ToString() %>' CommandName="DeleteTemplateType"></asp:ImageButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" Width="100px" />
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </div>
        <div class="editorfooter clearfix">
            <div class="fl">
                <asp:Button ID="btnUpload" runat="server" Text="Upload" OnClick="btnUpload_Click" />
                &nbsp;
					<asp:Button ID="btnDownload" runat="server" Text="Download" OnClick="btnDownload_Click" />
                &nbsp;
					<asp:Button ID="btnAddTemplateType" runat="server" Text="Add Template Type" OnClick="btnAddTemplateType_Click" />
            </div>

            <div class="fr">
                <asp:Button ID="btnSaveTemplate" runat="server" Text="Save" OnClick="btnSaveTemplate_Click" />
                &nbsp;
					<asp:Button ID="btnCancelTemplate" runat="server" Text="Cancel" OnClick="btnCancelTemplate_Click" OnClientClick="return confirm('Continue without saving?');" />
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlEditTemplateType" runat="server">
        <table class="editorContainer" style="width: 100%">
            <tr>
                <td>
                    <table width="100%">
                        <tr class="editorTitle">
                            <td>
                                <asp:Label ID="txtEditTitle" runat="server" Text="Edit Template Type" CssClass="editorTitleText"></asp:Label></td>
                        </tr>
                        <tr>
                            <td class="emptySeperator">
                                <asp:Label ID="lblError" runat="server" CssClass="dataText Red" Text="&nbsp;"></asp:Label>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <table width="100%" runat="server" style="text-align: left">
                        <tr id="trTemplateName" runat="server">
                            <td style="width: 40%">
                                <asp:Label ID="lblTemplateName" runat="server" Text="Name:" CssClass="labelText"></asp:Label></td>
                            <td style="width: 60%">
                                <asp:TextBox ID="txtTemplateName" ToolTip="Set the name of this template. Menus in mynextep will be tied to this template by name. BE CAREFUL! if you change the name of a template the menus aren't updated automatically so only change the name if you know the template isn't used or you plan on fixing the menu after the name change" runat="server" CssClass="dataText" MaxLength="64" Columns="32"></asp:TextBox></td>
                        </tr>
                        <tr id="trTemplateType" runat="server">
                            <td style="width: 40%">
                                <asp:Label ID="Label1" runat="server" Text="Template Type:" CssClass="labelText"></asp:Label></td>
                            <td style="width: 60%">
                                <asp:DropDownList ID="ddlTemplateType" CssClass="dataText" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlTemplateType_SelectedIndexChanged"></asp:DropDownList>
                            </td>
                        </tr>
                        <tr id="trMaxButtons" runat="server">
                            <td>
                                <asp:Label ID="Label2" runat="server" Text="Max Buttons:" CssClass="labelText"></asp:Label></td>
                            <td>
                                <asp:DropDownList ID="ddlMaxButtons" CssClass="dataText" runat="server" ToolTip="set the max number of buttons to show on this template. The template asset MUST support and have physical button laid out by creative to support the max button selected">
                                    <asp:ListItem Text="0" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="1" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="2" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="3" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="4" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="5" Value="5"></asp:ListItem>
                                    <asp:ListItem Text="6" Value="6"></asp:ListItem>
                                    <asp:ListItem Text="7" Value="7"></asp:ListItem>
                                    <asp:ListItem Text="8" Value="8"></asp:ListItem>
                                    <asp:ListItem Text="9" Value="9"></asp:ListItem>
                                    <asp:ListItem Text="10" Value="10"></asp:ListItem>
                                    <asp:ListItem Text="11" Value="11"></asp:ListItem>
                                    <asp:ListItem Text="12" Value="12"></asp:ListItem>
                                    <asp:ListItem Text="13" Value="13"></asp:ListItem>
                                    <asp:ListItem Text="14" Value="14"></asp:ListItem>
                                    <asp:ListItem Text="15" Value="15"></asp:ListItem>
                                    <asp:ListItem Text="16" Value="16"></asp:ListItem>
                                    <asp:ListItem Text="17" Value="17"></asp:ListItem>
                                    <asp:ListItem Text="18" Value="18"></asp:ListItem>
                                    <asp:ListItem Text="19" Value="19"></asp:ListItem>
                                    <asp:ListItem Text="20" Value="20"></asp:ListItem>
                                    <asp:ListItem Text="21" Value="21"></asp:ListItem>
                                    <asp:ListItem Text="22" Value="22"></asp:ListItem>
                                    <asp:ListItem Text="23" Value="23"></asp:ListItem>
                                    <asp:ListItem Text="24" Value="24"></asp:ListItem>
                                    <asp:ListItem Text="25" Value="25"></asp:ListItem>
                                    <asp:ListItem Text="26" Value="26"></asp:ListItem>
                                    <asp:ListItem Text="27" Value="27"></asp:ListItem>
                                    <asp:ListItem Text="28" Value="28"></asp:ListItem>
                                    <asp:ListItem Text="29" Value="29"></asp:ListItem>
                                    <asp:ListItem Text="30" Value="30"></asp:ListItem>
                                </asp:DropDownList></td>
                        </tr>
                        <tr id="trSCrollable" runat="server">
                            <td>
                                <asp:Label ID="Label10" runat="server" Text="Scrollable:" CssClass="labelText"></asp:Label></td>
                            <td>
                                <asp:DropDownList ID="ddlScrollable" CssClass="dataText" runat="server" ToolTip="set the scrollable behavior for this template when there are more button that can fit on the screen at once">
                                    <asp:ListItem Text="No" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yes (no class)" Value="1"></asp:ListItem>
                                    <asp:ListItem Text="More Button" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Scroll Buttons" Value="3"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr id="trDisplayReceipt" runat="server">
                            <td>
                                <asp:Label ID="Label3" runat="server" Text="Display Receipt:" CssClass="labelText"></asp:Label></td>
                            <td>
                                <asp:CheckBox ID="chkDisplayReceipt" ToolTip="When checked, the receipt is visible on the kiosk when this template is shown" CssClass="dataText" runat="server"></asp:CheckBox></td>
                        </tr>
                        <tr id="trDisplayBack" runat="server">
                            <td>
                                <asp:Label ID="Label4" runat="server" Text="Display Back Button:" CssClass="labelText"></asp:Label></td>
                            <td>
                                <asp:CheckBox ID="chkDisplayBackButton" ToolTip="When checked, the BACK button will be visible on the kiosk when this template is shown" CssClass="dataText" runat="server"></asp:CheckBox></td>
                        </tr>
                        <tr id="trDisplayDoine" runat="server">
                            <td>
                                <asp:Label ID="Label5" runat="server" Text="Display Done Button:" CssClass="labelText"></asp:Label></td>
                            <td>
                                <asp:CheckBox ID="chkDisplayDoneButton" ToolTip="When checked, the DONE button will be visible on the kiosk when this template is shown" CssClass="dataText" runat="server"></asp:CheckBox></td>
                        </tr>
                        <tr id="trDisplayContinue" runat="server">
                            <td>
                                <asp:Label ID="Label6" runat="server" Text="Display Continue Menu:" CssClass="labelText"></asp:Label></td>
                            <td>
                                <asp:CheckBox ID="chkDisplayContinueMenu" ToolTip="When checked, a continue menu can be tied to this menu in mynextep, also the CONTINUE button will be visible on the kiosk when this template is shown" CssClass="dataText" runat="server"></asp:CheckBox></td>
                        </tr>
                        <tr id="trDisplayType" runat="server">
                            <td>
                                <asp:Label ID="Label7" runat="server" Text="Display Description:" CssClass="labelText"></asp:Label></td>
                            <td>
                                <asp:DropDownList ID="ddlDisplayType" CssClass="dataText" runat="server">
                                    <asp:ListItem Text="description-text" Value="description-text"></asp:ListItem>
                                    <asp:ListItem Text="ibutton" Value="i-button"></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr id="trisPopup" runat="server">
                            <td>
                                <asp:Label ID="Label8" runat="server" Text="Is Popup:" CssClass="labelText"></asp:Label></td>
                            <td>
                                <asp:CheckBox ID="chkIsPopup" CssClass="dataText" runat="server"></asp:CheckBox></td>
                        </tr>
                        <tr id="trClassName" runat="server" visible="false">
                            <td style="width: 40%">
                                <asp:Label ID="Label9" runat="server" Text="Class Name:" CssClass="labelText"></asp:Label></td>
                            <td style="width: 60%">
                                <asp:TextBox ID="txtClassName" runat="server" CssClass="dataText" MaxLength="64" Columns="32"></asp:TextBox></td>
                        </tr>
                        <tr id="trMenuFiltering" runat="server">
                            <td>
                                <asp:Label ID="Label11" runat="server" Text="Menu, Item and Tender Filters:" CssClass="labelText"></asp:Label></td>
                            <td>
                                <asp:CheckBox ID="chkFilterAction" CssClass="dataText" runat="server" ToolTip="When checked will allow for attribute and tender filters to be assigned to menu buttons. New controls will be visible in mynextep menu editing."></asp:CheckBox></td>
                        </tr>
                        <tr id="trDICOFilter" runat="server">
                            <td>
                                <asp:Label ID="Label12" runat="server" Text="DICO Filter:" CssClass="labelText"></asp:Label></td>
                            <td>
                                <asp:CheckBox ID="chkDicoAction" CssClass="dataText" runat="server" ToolTip="When checked will allow for DICO options to be automatically selected when selecting a meun button. New controls will be visible in mynextep menu editing."></asp:CheckBox></td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <table style="width: 100%">
                        <tr>
                            <td align="right">
                                <asp:Button ID="btnOKTemplateType" runat="server" Text="OK" Width="60px" OnClick="btnOKTemplateType_Click" />
                                <asp:Button ID="btnCancelTemplateTpe" runat="server" Text="Cancel" Width="60px" OnClientClick="return confirm('Continue without saving?');" OnClick="btnCancelTemplateTpe_Click" />
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </asp:Panel>

    <asp:Panel ID="pnlUploadTemplate" runat="server">
        <table style="height: 380px; width: 400px">
            <tr valign="top">
                <td style="width: 400px">
                    <table class="editorContainer">
                        <tr>
                            <td>
                                <table width="400">
                                    <tr class="editorTitle">
                                        <td>
                                            <asp:Label ID="lblAddTemplateTitle" runat="server" CssClass="editorTitleText" Text="Upload Template"></asp:Label></td>
                                    </tr>
                                    <tr>
                                        <td class="emptySeperator">
                                            <asp:ValidationSummary ID="vsAddMedia" runat="server" CssClass="labelText Red" DisplayMode="SingleParagraph"
                                                ValidationGroup="" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table width="400">
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblFileName" runat="server" CssClass="labelText" Text="Filename: "></asp:Label></td>
                                        <td>
                                            <asp:FileUpload ID="fileUpload" runat="server" Width="300px" /><asp:RegularExpressionValidator
                                                ID="revFileUpload" runat="server" ControlToValidate="fileUpload" Display="None"
                                                ErrorMessage="Only file types of (.XML) are allowed." ValidationExpression="[a-zA-Z0_9].*\b(.xml|.XML)\b"></asp:RegularExpressionValidator>
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <table width="400">
                                    <tr>
                                        <td align="right">
                                            <asp:Button ID="btnOkUpload" runat="server"
                                                Text="OK" Width="60px" OnClick="btnOkUpload_Click" />
                                            &nbsp;<asp:Button ID="btnCancelUPlad" runat="server"
                                                Text="Cancel" Width="60px" OnClick="btnCancelUPlad_Click" /></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
    </asp:Panel>
</asp:Content>
