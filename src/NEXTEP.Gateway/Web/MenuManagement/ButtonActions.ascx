<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ButtonActions.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ButtonActions" %>
<%@ Register Src="ItemAttributesSelector.ascx" TagName="ItemAttributesSelector" TagPrefix="uc1" %>
<!--filter action-->
<asp:Panel ID="pnlFilter" runat="server" Style="padding-top: 20px">

    <table style="width: 100%; text-align: left">
        <tr>
            <td colspan="2" class="editorTitle">
                <asp:Label ID="lblFilters" runat="server" CssClass="editorTitleText" Text="Menu and Item Filtering" />
            </td>
        </tr>

        <tr id="trPriceLevel" runat="server">
            <td>
                <asp:Label ID="Label3" runat="server" CssClass="dataText" Text="Only show items with this Price Level:" />
            </td>
           <td style="width: 100px;">
                <asp:DropDownList ID="ddlPriceLevel" runat="server">
                </asp:DropDownList>
            </td>
        </tr>
        <tbody runat="server" id="kioskonly">
            <tr>
                <td style="width: 1%; vertical-align: top">
                    <asp:Label ID="Label1" runat="server" CssClass="dataText" Text="Menu Filters:" />
                </td>
                <td style="width: 100px;">
                    <asp:CheckBox Text="&nbsp;Hide Upsell Menus" ID="chkHideUpsells" runat="server" CssClass="dataText" />
                    <br />
                    <asp:CheckBox Text="&nbsp;Hide Alcohol Menus" ID="chkHideAlcohol" runat="server" CssClass="dataText" />
                </td>
            </tr>

            <tr>
                <td colspan="2" style="padding-top: 10px">
                    <asp:Label ID="Label4" runat="server" CssClass="dataText" Text="Only show items with this Button Text:" />
                    <asp:TextBox ID="txtButtonText" runat="server" CssClass="dataText" MaxLength="32" Width="200px"></asp:TextBox>
                </td>
            </tr>

            <tr>
                <td colspan="2" style="padding-top: 10px">
                    <asp:Label ID="Label2" runat="server" CssClass="dataText" Text="Only show items with these Attributes:" />
                </td>
            </tr>
             <tr>
                <td colspan="2" >
                    <uc1:ItemAttributesSelector ID="iaInclude" runat="server" ShowOperator="False" />
                </td>
            </tr>
            <tr>
                <td colspan="2" style="padding-bottom: 10px">
                    <asp:CheckBox Text="Keep items that do not have the attribute(s)" ID="chkAttributeOnly" runat="server" CssClass="dataText" />
                </td>
            </tr>

            <tr ID="trOrderTypeFilterTitle" runat="server">
                <td colspan="2" class="editorTitle">
                    <asp:Label ID="Label8" runat="server" CssClass="editorTitleText" Text="Filter By Order Type" />
                </td>
            </tr>
            <tr>
                <td colspan="2" style="vertical-align: top; width: 100%">
                    <div ID="divOrderTypeFilter" runat="server">
				        <table style="width: 100%;">
                            <asp:PlaceHolder ID="orderTypePlaceholder" runat="server"/>
				        </table>
                    </div>
                </td>
            </tr>

            <tr>
                <td colspan="2" class="editorTitle">
                    <asp:Label ID="Label7" runat="server" CssClass="editorTitleText" Text="Tender Filtering" />
                </td>
            </tr>
            <tr>
                <td colspan="2" style="vertical-align: top; width: 100%">
                    <table style="width: 100%;">
                        <tr>
                            <td>
                                <asp:CheckBox Text="Cash" ID="chkCash" runat="server" CssClass="dataText" />
                            </td>
                            <td>
                                <asp:CheckBox Text="Coupon" ID="chkCoupon" runat="server" CssClass="dataText" />
                            </td>
                            <td>
                                <asp:CheckBox Text="Counter" ID="chkCounter" runat="server" CssClass="dataText" />
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <asp:CheckBox Text="Credit" ID="chkCredit" runat="server" CssClass="dataText" />
                            </td>
                            <td>
                                <asp:CheckBox Text="Employee" ID="chkEmployee" runat="server" CssClass="dataText" />
                            </td>
                            <td>
                                <asp:CheckBox Text="Loyalty" ID="chkLoyalty" runat="server" CssClass="dataText" AutoPostBack="true" OnCheckedChanged="LoyaltyCheckClicked" />
                            </td>
                            <td>
                                <asp:Label ID="allowedLoyaltyIDLabel" runat="server" CssClass="dataText" Text="Loyalty Tender IDs allowed" ToolTip="Enter in the 3rd party loyalty's specific tender IDs to allow separated by a comma. Leave blank to allow for any loyalty payment. This feature is only enforced when a loyalty has multiple tender options to choose from." />
                                <asp:TextBox ID="allowedLoyaltyIDsTextbox" runat="server" CssClass="dataText" MaxLength="1000" />
                            </td>
                            <td>
                                <asp:Label ID="notAllowedLoyaltyIDLabel" runat="server" CssClass="dataText" Text="Loyalty Tender IDs NOT allowed" ToolTip="Enter in the 3rd party loyalty's specific tender IDs to NOT allow separated by a comma. Leave blank to allow for any loyalty payment. This feature is only enforced when a loyalty has multiple tender options to choose from." />
                                <asp:TextBox ID="notAllowedLoyaltyIDsTextbox" runat="server" CssClass="dataText" MaxLength="1000" />
                            </td>
                        </tr>
                        <asp:PlaceHolder ID="genericTendersPlaceHolder" runat="server"/>
                    </table>
                </td>
            </tr>
        </tbody>
    </table>

</asp:Panel>


<!--dico action -->
<asp:Panel ID="pnlDico" runat="server" Style="padding-top: 20px">
    <table style="width: 600px; text-align: left;">
        <tr>
            <td class="editorTitle">
                <asp:Label ID="Label5" runat="server" CssClass="editorTitleText" Text="Set Order Type on button press?" />
            </td>
        </tr>
        <tr>
            <td>
                <asp:Label ID="Label6" runat="server" CssClass="dataText" Text="Setting:" />&nbsp;
                <asp:DropDownList ID="ddlToGo" runat="server" CssClass="dataText">
                    <asp:ListItem Text="" Value="" />
                    <asp:ListItem Text="To-Go" Value="togo" />
                    <asp:ListItem Text="Dine In" Value="dinein" />
                </asp:DropDownList>
            </td>
        </tr>
    </table>

</asp:Panel>
