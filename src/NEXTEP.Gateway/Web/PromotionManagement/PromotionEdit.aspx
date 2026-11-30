<%@ Page Language="C#" AutoEventWireup="true" MasterPageFile="~/MynextepPage.Master" CodeBehind="PromotionEdit.aspx.cs" Inherits="NEXTEP.Gateway.Web.PromotionManagement.PromotionEdit" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="~/WebControls/PromotionAvailabilityPrompt.ascx" TagName="PromotionAvailabilityPrompt"
	TagPrefix="uc1" %>
<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
    <asp:Panel ID="pnlList" runat="server" Visible="true">
        
        <table style="width:100%" class="editorContainer">
            <tr>
                <td>
                    <asp:Label ID="lblName" Text="Name: " runat="server" CssClass="labelText"/>
                    <asp:TextBox ID="txtName" runat="server" CssClass="labelText"/>
                </td>
            </tr>
            <tr>
                								<td id="PromotionAvailabilityPrompt">
                                                    <asp:Label ID="lblAvailability" Text="Availability: " runat="server" CssClass="labelText"/>
									<uc1:PromotionAvailabilityPrompt ID="PromotionAvailabilityPrompt1" runat="server" />
								</td>
                <tr>
                    <td>
                        <asp:Label ID="lblPause" Text="Disable (ignores availability): " runat="server" CssClass="labelText"/>
                        <asp:CheckBox ID="chkPause" Checked="false" runat="server" CssClass="labelText"/>
                    </td>
                </tr>
 <%--               <td>
                    
                    <asp:DropDownList ID="ddlAvailability" runat="server" CssClass="labelText">
                    </asp:DropDownList>
                    <asp:ImageButton ID="imgAvailablity" runat="server" OnClick="btnNewAvailability_Click" ImageUrl="~/Images/Add.png" AlternateText="Availability" ToolTip="Promotion availability creation." />
                </td>--%>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblType" Text="Pricing: " runat="server" CssClass="labelText"/>
                    <asp:DropDownList ID="ddlType" runat="server" CssClass="labelText">
                        <asp:ListItem Selected="True" Text="Amount Off" Value="amount" />
                        <asp:ListItem Text="Percent Off" Value="percent" />
                        <asp:ListItem Text="Fixed Price" Value="fixed" />
                    </asp:DropDownList>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblValue" Text="Amount (must be a number, do not include $ or % symbol): " runat="server" CssClass="labelText"/>
                    <telerik:RadNumericTextBox ID="txtValue" runat="server" Value="0" Type="Number"
							NumberFormat-DecimalDigits="2" NumberFormat-KeepTrailingZerosOnFocus="false"
							MaxLength="6" CssClass="dataTextNumber" EnableEmbeddedSkins="false"
							Skin="NEXTEP" Width="50px" />
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="lblShowOnReceipt" Text="Show On Receipt: " runat="server" CssClass="labelText" Visible="false"/>
                    <asp:CheckBox ID="chkShowOnReceipt" Checked="true" runat="server" CssClass="labelText" Visible="false"/>
                </td>
            </tr>
            <tr>
                <td>
                   <asp:Panel ID="tabAlternates" runat="server">
                        <table class="editorContainer" width="100%">
                            <tr class="editorTitle">
                                <td>
                                    <asp:Label ID="Label1" runat="server" Text="Items included" CssClass="editorTitleText"></asp:Label>
                                </td>
                            </tr>
                            <tr>
                                <td class="auto-style1">
                                    &nbsp;
                                </td>
                            </tr>
                            <tr>
                                <td style="width: 100%" align="left">
                                    <div class="fl">
                                        <strong>
                                            <asp:Label ID="lblAvailableItems" runat="server" Text="Available Items" CssClass="block"></asp:Label>
                                        </strong>
                                        &nbsp;
                                        <asp:ListBox ID="lbAvailableItems" runat="server" Width="400px" Height="300px" SelectionMode="Multiple" CssClass="dataText block" on></asp:ListBox>
                                    </div>

                                        <div id="" class="fl dualListButtonGroup col-md-1 text-center" >

                                        <asp:Button ID="btnAddPromotions" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                                                    BorderStyle="Solid" BorderWidth="1px" Font-Size="8pt" CssClass="block"
                                                    ForeColor="#284775" Text=">" Width="45px" OnClick="btnAddPromotions_Click" CausesValidation="false"/>
                                        <asp:Button ID="btnRemovePromotions" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC" BorderStyle="Solid"
                                                    BorderWidth="1px" Font-Size="8pt" ForeColor="#284775" CssClass="block"
                                                    Text="<" Width="45px" OnClick="btnRemovePromotions_Click" CausesValidation="false"/>
                                    </div>

                                    <div class="fl">
                                        <strong>
                                            <asp:Label ID="lblSelectedItems" runat="server" CssClass="block" Text="Promotional Items"></asp:Label>
                                        </strong>
                                        &nbsp;
                                        <asp:ListBox ID="lbSelectedItems" runat="server" Width="400px" Height="300px" SelectionMode="Multiple" CssClass="dataText block"></asp:ListBox>
                                    </div>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    &nbsp;
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="okButton" runat="server" Text="OK" OnClick="okButton_Click" CssClass="labelText" CausesValidation="false"/>
                </td> 
            </tr>
        </table>
    </asp:Panel>

</asp:Content>
