<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true"
    CodeBehind="ThirdPartyMenuSyncSetup.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ThirdPartyMenuSyncSetup" Title="3rd Party Menu Sync" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="uc" TagName="SchedulePickerForMenuSync" Src="~/WebControls/SchedulePickerForMenuSync.ascx" %>
<asp:Content ID="HeaderContent" ContentPlaceHolderID="head" runat="server">
    <script src="../../Scripts/bootstrap-tooltip.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('[data-toggle="tooltip"]').tooltip();
        });

        function runNow() {
            var result = confirm('Run Integration Process Now?');

            if (result === true) {
                ShowLoading('Starting Sync Process...')
                return true;
            }
            return false;
        }
    </script>
    <style>
        .imageQuestion {
            vertical-align: 19%;
            width: 6px;
            height: 9px;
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
                margin-top: -3px;
            }

        .tooltip-inner {
            max-width: 240px;
            padding: 8px;
            color: #ffffff;
            text-align: center;
            text-decoration: none;
            background-color: #284775;
            -webkit-border-radius: 4px;
            -moz-border-radius: 4px;
            border-radius: 4px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
    <input type="hidden" id="tpsLoadSave" runat="server" />
    <asp:Panel ID="pnlThirdPartyMenuSync" runat="server">
        <div class="editorContainer">
            <div class="row">
                <div class="col-md-12">
                    <table style="width: 100%;">
                        <tr class="editorTitle">
                            <td>
                                <asp:Label ID="lblThirdPartyMenuSyncTitle" Width="400" runat="server" Text="Third Party Menu Sync - Integration Settings" CssClass="editorTitleText" />
                            </td>
                        </tr>
                    </table>
                    <table style="width: 50%; float: left;">
                        <tr style="vertical-align: top;">
                            <td>
                                <table style="width: 100%">
                                    <tr>
                                        <td>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="height:6px;"></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblThirdPartySyncMessage" runat="server" Text="An integration is available for this revenue center" CssClass="labelText" />
                                            <asp:Label ID="Label3" runat="server" Text="" CssClass="labelText" />
                                        </td>
                                    </tr>
                                    <tr>
                                        <td class="emptySeperator"></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table style="width: 44%; text-align: left">
                                                <tr>
                                                    <asp:Panel runat="server" ID="ddlEnableMenuIntegration" >
                                                        <td>
                                                            <asp:Label ID="Label1" runat="server" Text="Enable Menu Integration" CssClass="labelText" />
                                                        </td>

                                                        <td style="width:60px;">
                                                            <asp:CheckBox ID="chkTPSEnableMenuIntegration" runat="server" AutoPostBack="True" OnCheckedChanged="chkTPSEnableMenuIntegration_CheckedChanged" />
                                                            <asp:ImageButton runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                                                data-original-title="Enable to turn on the syncing of menu data from the third party system. Select applicable templates in Xenial Menu Template Mappings." />
                                                        </td>
                                                    </asp:Panel>
                                                </tr>
                                                <tr>
                                                    <asp:Panel runat="server" ID="ddlShowPriceFlag" >
                                                        <td>
                                                            <asp:Label ID="Label2" runat="server" Text="Show Price" CssClass="labelText" />
                                                        </td>

                                                        <td style="width:60px;">
                                                            <asp:CheckBox ID="chkTPSShowPriceFlag" runat="server" AutoPostBack="True" />
                                                            <asp:ImageButton runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                                                data-original-title="Disable to turn off showing the item price." />
                                                        </td>
                                                    </asp:Panel>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblThirdPartyIntegrationEnabled" runat="server" Text="Enable Item Integration " CssClass="labelText" />
                                                    </td>
                                                    <td style="width:60px;">
                                                        <asp:CheckBox ID="chkTPSEnableItemIntegration" runat="server" AutoPostBack="True" OnCheckedChanged="chkTPSEnableItemIntegration_CheckedChanged" />
                                                        <asp:ImageButton ID="ImageButton1" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                                            data-original-title="Enable to turn on the syncing of item data from the third party system. Item POSIDs will always sync when this is enabled. Select additional fields to sync below." />
                                                    </td>
                                                </tr>
                                                <asp:Panel ID="pnlCommonSection" runat="server">
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblTPSAllowNewItemsMyNextep" runat="server" Text="Allow new items in Nextep " CssClass="labelText" />
                                                    </td>
                                                    <td>
                                                        <asp:CheckBox runat="server" ID="chkAllowNewItemsMyNextep" />
                                                        <asp:ImageButton ID="ImageButton2" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                                            data-original-title="Enable to allow new items in the third party system to be created automatically in Nextep." />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblAutoPublish" runat="server" Text="Auto Publish " CssClass="labelText" />
                                                    </td>
                                                    <td>
                                                        <asp:CheckBox runat="server" ID="chkTPSAutoPublish" />
                                                        <asp:ImageButton ID="ImageButton3" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                                            data-original-title="Enable to have the item sync process to automatically publish all item updates after the sync has completed. When disabled, the publish must be done manually using the Nextep portal." />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="emptySeperator"></td>
                                                </tr>
                                                <tr>
                                                    <td class="emptySeperator"></td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2">
                                                        <asp:Panel ID="pnlItemFieldsOptions" runat="server">
                                                            <label>Item Fields Options</label>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblThirdPartyIntegrationSyncPrices" runat="server" Text="Sync Prices " CssClass="labelText" />
                                                    </td>
                                                    <td>
                                                        <asp:CheckBox ID="chkSyncPrices" runat="server" />
                                                        <asp:ImageButton ID="ImageButton4" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                                            data-original-title="Enable to pull new pricing from the third party system." />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblThirdPartyIntegrationSyncItems" runat="server" Text="Sync Item On/Off " CssClass="labelText" />
                                                    </td>
                                                    <td>
                                                        <asp:CheckBox runat="server" ID="chkSyncItems" />
                                                        <asp:ImageButton ID="ImageButton5" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                                            data-original-title="Enable to pull item enable/disable flag from the third party system." />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblThirdPartyIntegrationSyncText" runat="server" Text="Sync Text " CssClass="labelText" />
                                                    </td>
                                                    <td>
                                                        <asp:CheckBox runat="server" ID="chkSyncText" />
                                                        <asp:ImageButton ID="ImageButton6" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                                            data-original-title="Enable to pull item text from the third party system." />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblThirdPartyIntegrationSyncNutrition" runat="server" Text="Sync Nutrition " CssClass="labelText" />
                                                    </td>
                                                    <td>
                                                        <asp:CheckBox runat="server" ID="chkSyncNutrition" />
                                                        <asp:ImageButton ID="ImageButton7" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                                            data-original-title="Enable to pull nutrition facts from the third party system." />
                                                    </td>
                                                </tr>
                                                    <tr>
                                                    <td>
                                                        <asp:Label ID="lblThirdPartyIntegrationSyncImage" runat="server" Text="Sync Image" CssClass="labelText" />
                                                    </td>
                                                    <td>
                                                        <asp:CheckBox runat="server" ID="chkSyncImage" />
                                                        <asp:ImageButton ID="imgSyncImage" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                                            data-original-title="Enable to pull item/menu images from the third party system." />
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td class="emptySeperator"></td>
                                                </tr>
                                                <tr>
                                                    <td class="emptySeperator"></td>
                                                </tr>
                                                </asp:Panel>
                                            </table>
                                        </td>
                                    </tr>
                                    <asp:Panel ID="pnlSchedulingSection" runat="server">
                                    <tr>
                                        <td>
                                            <table style="width: 24%; text-align: left">
                                                <tr>    
                                                    <td>
                                                        <asp:Panel ID="pnlSchedulingOptions" runat="server">
                                                            <label>Scheduling</label>
                                                        </asp:Panel>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblThirdPartyIntegrationEnableSchedule" runat="server" Text="Enable Schedule " CssClass="labelText" />
                                                    </td>
                                                    <td style="width:60px;">
                                                        <asp:CheckBox runat="server" ID="chkSyncEnableSchedule" AutoPostBack="True" OnCheckedChanged="chkSyncEnableSchedule_Clicked" />
                                                        <asp:ImageButton ID="ImageButton8" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                                            data-original-title="Enable to have the sync auto run on a configured schedule." />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table style="width: 85%; text-align: left">
                                                <tr>
                                                    <td>
                                                        <uc:SchedulePickerForMenuSync ID="thirdPartySyncSchedulePicker" runat="server" ShowAdvancedSection="true" AllowHoursEdit="true" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    </asp:Panel>
                                </table>
                            </td>
                        </tr>
                    </table>
                 
                    <table style="width: 50%; float:right;">
                        <asp:Panel runat="server" ID="xenialMenuMappings">
                            <asp:ValidationSummary runat="server" HeaderText="*" ID="ValidationSummary1"></asp:ValidationSummary>
                            <tr>
                                <td style="height:6px;"></td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Panel ID="PanelXenialMappings" runat="server">
                                        <label>Xenial Menu Mappings</label>
                                    </asp:Panel>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="MenuLbl" runat="server" Text="Menu" CssClass="labelText" />
                                </td>
                                <td>
                                    <asp:RequiredFieldValidator runat="server" InitialValue="" ID="ddlMenuDropDownValidator" ControlToValidate="ddlMenuDropDown"></asp:RequiredFieldValidator>
                                    <asp:DropDownList ID="ddlMenuDropDown" runat="server"></asp:DropDownList>
                                    <asp:ImageButton ID="ImageButton9" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                        data-original-title="Select applicable Menu template from the dropdown." />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="MenuCatLbl" runat="server" Text="Menu Category" CssClass="labelText" />
                                </td>
                                <td>
                                    <asp:RequiredFieldValidator runat="server" InitialValue="" ID="ddlMenuCatDropDownValidator" ControlToValidate="ddlMenuCatDropDown"></asp:RequiredFieldValidator>
                                    <asp:DropDownList ID="ddlMenuCatDropDown" runat="server"></asp:DropDownList>
                                    <asp:ImageButton ID="ImageButton10" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                        data-original-title="Select applicable Menu Category template from the dropdown." />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="MenuItemGroupLbl" runat="server" Text="Menu Item Group" CssClass="labelText" />
                                </td>
                                <td>
                                    <asp:RequiredFieldValidator runat="server" InitialValue="" ID="ddlMenuItemGroupDropDownValidator" ControlToValidate="ddlMenuItemGroupDropDown"></asp:RequiredFieldValidator>
                                    <asp:DropDownList ID="ddlMenuItemGroupDropDown" runat="server"></asp:DropDownList>
                                    <asp:ImageButton ID="ImageButton11" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                        data-original-title="Select applicable Menu Item Group template from the dropdown." />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="ItemOptionsLbl" runat="server" Text="Item Options" CssClass="labelText" />
                                </td>
                                <td>
                                    <asp:RequiredFieldValidator runat="server" InitialValue="" ID="ddlItemOptionsValidator" ControlToValidate="ddlItemOptionsDropDown"></asp:RequiredFieldValidator>
                                    <asp:DropDownList ID="ddlItemOptionsDropDown" runat="server"></asp:DropDownList>
                                    <asp:ImageButton ID="ImageButton12" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                        data-original-title="Select applicable Item Options template from the dropdown." />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="ModVariationsLbl" runat="server" Text="Variations" CssClass="labelText" />
                                </td>
                                <td>
                                    <asp:RequiredFieldValidator runat="server" InitialValue="" ID="ddlModVariationsValidator" ControlToValidate="ddlModVariationsDropDown"></asp:RequiredFieldValidator>
                                    <asp:DropDownList ID="ddlModVariationsDropDown" runat="server"></asp:DropDownList>
                                    <asp:ImageButton ID="ImageButton13" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                        data-original-title="Select applicable Variations template from the dropdown." />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="ManyModsQtyDropDownLbl" runat="server" Text="Many Modifier Quantity" CssClass="labelText" />
                                </td>
                                <td>
                                    <asp:RequiredFieldValidator runat="server" InitialValue="" ID="ddlManyModsQtyValidator" ControlToValidate="ddlManyModsQtyDropDown"></asp:RequiredFieldValidator>
                                    <asp:DropDownList ID="ddlManyModsQtyDropDown" runat="server"></asp:DropDownList>
                                    <asp:ImageButton ID="ImageButton14" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                        data-original-title="Select applicable Many Modifier Quantity template from the dropdown." />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label ID="ManyModsDropDownLbl" runat="server" Text="Many Modifier" CssClass="labelText" />
                                </td>
                                <td>
                                    <asp:RequiredFieldValidator runat="server" InitialValue="" ID="ddlManyModsValidator" ControlToValidate="ddlManyModsDropDown"></asp:RequiredFieldValidator>
                                    <asp:DropDownList ID="ddlManyModsDropDown" runat="server"></asp:DropDownList>
                                    <asp:ImageButton ID="ImageButton15" runat="server" CssClass="imageQuestion" ImageUrl="~/Images/Question.png" data-toggle="tooltip"
                                        data-original-title="Select applicable Many Modifier template from the dropdown." />
                                </td>
                            </tr>
                        </asp:Panel>
                    </table>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Panel runat="server" ID="pnlThirdPartySyncResults" Visible="false" CssClass="editor">
                        <table class="editorContainer" style="width: 100%; text-align: left">
                            <tr>
                                <td>
                                    <asp:Label runat="server" ID="lblSyncResults" Text="Third Party Menu Sync" CssClass="labelText" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label runat="server" ID="lblSyncResultsDetails" Text="Third Party Menu Sync Details" CssClass="labelText" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label runat="server" ID="lblSyncErrors" Text="" CssClass="labelText Red" />
                                </td>
                            </tr>
                            <tr>
                                <td style="text-align: left">
                                    <div style="overflow: auto; width: 600px; height: 380px;">
                                        <asp:BulletedList ID="blSyncDetails" runat="server" CssClass="labelText"></asp:BulletedList>
                                    </div>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </div>
            </div>
            <div class="row">
                <div class="col-md-12">
                    <asp:Button ID="btnRunNow" runat="server" Text="Run Now" OnClientClick='return runNow();' OnClick="btnRunNow_Click" Width="100px" />&nbsp;&nbsp;                 
                    <asp:Button ID="btnHistory" runat="server" Text="History" OnClick="btnHistory_Click" Width="90px" />&nbsp;&nbsp;
                    <asp:Button ID="btnSave" runat="server" Text="Save" OnClientClick="return confirm('Save changes and return to the main menu?');" OnClick="btnSave_Click" Width="80px" />&nbsp;&nbsp;
                    <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" Width="80px" />&nbsp;&nbsp;
                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>
