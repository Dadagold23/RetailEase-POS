<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="PayPalLocations.aspx.cs" Inherits="NEXTEP.Gateway.Web.SystemManagement.PayPalLocations" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">

    <asp:SqlDataSource ID="StateProvinceDataSource" runat="server" SelectCommand="SELECT [Abbreviation], [Description], [Sequence] FROM [StateProvince] ORDER BY [Sequence]"></asp:SqlDataSource>

    <asp:Panel ID="pnlOAuth" runat="server" Visible="true">

        <div class="editorContainer">
            <div class="editorTitle">
                <asp:Label ID="lblTitle" Width="425" runat="server" Text="PayPal Locations - Authentication Credentials" CssClass="editorTitleText"></asp:Label>
            </div>

            <div>
                <asp:Label ID="lblError" runat="server" CssClass="labelText Red" Text=""></asp:Label>
                <asp:ValidationSummary ID="ValidationSummary1" runat="server" CssClass="labelText Red" ValidationGroup="OAuth2" />
            </div>

            <div class="editor">
                <table style="width: 100%">

                    <tr>
                        <td>
                            <asp:Label ID="Label4" runat="server" Text="API Endpoint" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtAPIEndpoint" runat="server" CssClass="dataText" MaxLength="128"
                                Columns="32"></asp:TextBox>
                            <asp:RequiredFieldValidator ValidationGroup="OAuth2" ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtAPIEndpoint"
                                ErrorMessage="API Endpoint is required" Display="Dynamic">*</asp:RequiredFieldValidator>

                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="Label5" runat="server" Text="API Key" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox TextMode="MultiLine" ID="txtAPIKey" runat="server" Height="80px" CssClass="dataText" Rows="6" maxsize="300" 
                                Columns="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ValidationGroup="OAuth2" ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtAPIKey"
                                ErrorMessage="API Key is required" Display="Dynamic">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="Label1" runat="server" Text="API Secret" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox TextMode="MultiLine" ID="txtAPISecret" runat="server" Height="80px" CssClass="dataText" Rows="6" maxsize="300"
                                Columns="50"></asp:TextBox>
                            <asp:RequiredFieldValidator ValidationGroup="OAuth2" ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtAPISecret"
                                ErrorMessage="API Secret is required" Display="Dynamic">*</asp:RequiredFieldValidator>

                            <!--MaxLength is not supported before.NET 4.7.2 in textareas.  this is a workaround.  -->
                            <script>
                                $("textarea[maxsize]").each(function () {
                                    $(this).attr('maxlength', $(this).attr('maxsize'));
                                    $(this).removeAttr('maxsize'); 
                                });
                            </script>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="Label2" runat="server" Text="Merchant ID" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtMerchantId" runat="server" CssClass="dataText" MaxLength="64"
                                Columns="32"></asp:TextBox>

                            <asp:RequiredFieldValidator ValidationGroup="OAuth2" ID="RequiredFieldValidator4" runat="server" ControlToValidate="txtMerchantId"
                                ErrorMessage="Merchant ID is required" Display="Dynamic">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="Label3" runat="server" Text="BN Code" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtBNCode" runat="server" CssClass="dataText" MaxLength="64"
                                Columns="32"></asp:TextBox>

                            <asp:RequiredFieldValidator ValidationGroup="OAuth2" ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtBNCode"
                                ErrorMessage="BN Code required" Display="Dynamic">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>
                </table>
            </div>

            <div class="clearfix editorfooter">
                <div class="fr">
                    <asp:Button ID="btnOAuth2Submit" runat="server" Text="Authenticate" OnClick="btnOAuth2Submit_Click" />
                </div>
            </div>

        </div>

    </asp:Panel>


    <asp:Panel ID="pnlLocation" runat="server" Visible="false">
        <div class="editorContainer" style="width: 100%">
            <div class="editorTitle">
                <asp:Label ID="Label8" Width="425" runat="server" Text="PayPal Locations - New Location Creation" CssClass="editorTitleText"></asp:Label>
            </div>

            <div>
                <asp:Label ID="Label6" runat="server" CssClass="labelText Red" Text=""></asp:Label>
                <asp:ValidationSummary ID="ValidationSummary2" runat="server" CssClass="labelText Red" ValidationGroup="Location" />
            </div>

            <div class="editor">
                <table style="width: 100%">

                    <tr>
                        <td>
                            <asp:Label ID="Label7" runat="server" Text="Store Name" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtStoreName" runat="server" CssClass="dataText" MaxLength="128"
                                Columns="32"></asp:TextBox>
                            <asp:RequiredFieldValidator ValidationGroup="Location" ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtStoreName"
                                ErrorMessage="Store Name required" Display="Dynamic">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="Label9" runat="server" Text="Store ID" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtStoreId" runat="server" CssClass="dataText" MaxLength="64"
                                Columns="32"></asp:TextBox>
                            <asp:RequiredFieldValidator ValidationGroup="Location" ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtStoreId"
                                ErrorMessage="Store ID required" Display="Dynamic">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="Label10" runat="server" Text="Street" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtStreet" runat="server" CssClass="dataText" MaxLength="300"
                                Columns="32"></asp:TextBox>
                            <asp:RequiredFieldValidator ValidationGroup="Location" ID="RequiredFieldValidator8" runat="server" ControlToValidate="txtStreet"
                                ErrorMessage="Street required" Display="Dynamic">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="Label11" runat="server" Text="City" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCity" runat="server" CssClass="dataText" MaxLength="120"
                                Columns="32"></asp:TextBox>
                            <asp:RequiredFieldValidator ValidationGroup="Location" ID="RequiredFieldValidator9" runat="server" ControlToValidate="txtCity"
                                ErrorMessage="City required" Display="Dynamic">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="Label12" runat="server" Text="State" CssClass="labelText"></asp:Label>
                        </td>
                        <td>

                            <asp:DropDownList ID="ddlLocationStateProvince" runat="server" DataSourceID="StateProvinceDataSource"
                                CssClass="labelText" DataTextField="Description" DataValueField="Abbreviation" Width="200px">
                            </asp:DropDownList>
                            <asp:RequiredFieldValidator ValidationGroup="Location" ID="RequiredFieldValidator15" runat="server" ControlToValidate="ddlLocationStateProvince"
                                ErrorMessage="State is required" InitialValue="" Display="Dynamic">*</asp:RequiredFieldValidator>

                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="Label13" runat="server" Text="Postal Code" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtPostalCode" runat="server" CssClass="dataText" MaxLength="60"
                                Columns="32"></asp:TextBox>
                            <asp:RequiredFieldValidator ValidationGroup="Location" ID="RequiredFieldValidator11" runat="server" ControlToValidate="txtPostalCode"
                                ErrorMessage="Postal Code required" Display="Dynamic">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="Label14" runat="server" Text="Country Code" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtCountryCode" runat="server" CssClass="dataText" MaxLength="2"
                                Columns="4"></asp:TextBox>
                            <asp:RequiredFieldValidator ValidationGroup="Location" ID="RequiredFieldValidator12" runat="server" ControlToValidate="txtCountryCode"
                                ErrorMessage="Country Code required" Display="Dynamic">*</asp:RequiredFieldValidator>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="Label15" runat="server" Text="Longitude" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtLongitude" runat="server" CssClass="dataText" MaxLength="12"
                                Columns="32"></asp:TextBox>  
                            <asp:RequiredFieldValidator ValidationGroup="Location" ID="RequiredFieldValidator10" runat="server" ControlToValidate="txtLongitude"
                                ErrorMessage="Longitude required" Display="Dynamic">*</asp:RequiredFieldValidator>
                            <asp:RegularExpressionValidator runat="server" ErrorMessage="Non-Zero Decimal Value Required" ControlToValidate="txtLongitude"
                                ValidationExpression="^\-?[1-9]\d*(\.\d+)?$" Display="Dynamic"></asp:RegularExpressionValidator>
                        </td>
                    </tr>

                    <tr>
                        <td>
                            <asp:Label ID="Label16" runat="server" Text="Latitude" CssClass="labelText"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="txtLatitude" runat="server" CssClass="dataText" MaxLength="12"
                                Columns="32"></asp:TextBox>   
                            <asp:RequiredFieldValidator ValidationGroup="Location" ID="RequiredFieldValidator13" runat="server" ControlToValidate="txtLatitude"
                                ErrorMessage="Latitude required" Display="Dynamic">*</asp:RequiredFieldValidator>
                              <asp:RegularExpressionValidator runat="server" ErrorMessage="Non-Zero Decimal Value Required" ControlToValidate="txtLatitude"
                                ValidationExpression="^\-?[1-9]\d*(\.\d+)?$" Display="Dynamic"></asp:RegularExpressionValidator>
                        </td>
                    </tr>
                </table>
            </div>

            <div class="clearfix editorfooter">
                <div class="fr">
                    <asp:Button ID="btnBack" Visible="false" CausesValidation="false" runat="server" Text="Back" OnClick="btnBack_Click" />
                    &nbsp;
                    <asp:Button ID="btnLocationSubmit" runat="server" Text="Create PayPal Location" OnClick="btnLocationSubmit_Click" />
                </div>
            </div>

        </div>
    </asp:Panel>

</asp:Content>
