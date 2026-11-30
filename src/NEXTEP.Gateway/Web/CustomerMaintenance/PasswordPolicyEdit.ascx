<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="PasswordPolicyEdit.ascx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.PasswordPolicyEdit" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
 <table class="pageToolbar" style="width:100%">
    <tr>
         <td style="text-align:center">
            <table style="width:100%; padding: 10px 0px 10px 0px; text-align:left">
                <tr>
                    <td style="width:200px" >
                        <asp:Label ID="lblSearch" runat="server" CssClass="labelText"  Text="Name:"/>&nbsp;
                    </td>
                    <td >
                        <asp:TextBox ID="txtName" runat="server"  CssClass="dataText" ></asp:TextBox>
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator7" runat="server" ControlToValidate="txtName" ErrorMessage="Name is required" Text="*" ></asp:RequiredFieldValidator>
                     </td>          
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" CssClass="labelText"  Text="Password Provider:"/>&nbsp;
                    </td>
                    <td >
                        <asp:DropDownList ID="ddlPasswordProvider" runat="server" OnSelectedIndexChanged="ddlPasswordProvider_SelectedIndexChanged"
                            AutoPostBack="true">
                        </asp:DropDownList>
                    </td>          
                </tr>
                <tbody id="passwordSettings" runat="server">
                    <tr>
                        <td>
                            <asp:Label ID="Label2" runat="server" CssClass="labelText"  Text="Minimum Password Length:"/>&nbsp;
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtMinLength" runat="server" Type="Number" NumberFormat-DecimalDigits="0"
							    NumberFormat-KeepTrailingZerosOnFocus="false" MinValue="1" MaxValue="64"
							    EnableEmbeddedSkins="false" Skin="NEXTEP" MaxLength="2" Width="100px" />
                            <asp:RequiredFieldValidator ID="r" runat="server" ControlToValidate="txtMinLength" ErrorMessage="Min Length is required" Text="*" ></asp:RequiredFieldValidator>
                        </td>          
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="Label3" runat="server" CssClass="labelText"  Text="# of unique passwords before reuse:"/>&nbsp;
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtUniqueHistory" runat="server" Type="Number" NumberFormat-DecimalDigits="0"
							    NumberFormat-KeepTrailingZerosOnFocus="false" MinValue="0" MaxValue="64"
							    EnableEmbeddedSkins="false" Skin="NEXTEP" MaxLength="2" Width="100px" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="txtMinLength" ErrorMessage="Unique History is required" Text="*" ></asp:RequiredFieldValidator>
                        </td>          
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="Label4" runat="server" CssClass="labelText"  Text="Password Expiration (days):"/>&nbsp;
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtExpiration" runat="server" Type="Number" NumberFormat-DecimalDigits="0"
							    NumberFormat-KeepTrailingZerosOnFocus="false" MinValue="7" MaxValue="99999999"
							    EnableEmbeddedSkins="false" Skin="NEXTEP" MaxLength="5" Width="100px" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="txtExpiration" ErrorMessage="Expiration is required" Text="*" ></asp:RequiredFieldValidator>
                        </td>          
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="Label7" runat="server" CssClass="labelText"  Text="Max attempts before lockout:"/>&nbsp;
                        </td>
                        <td>
                            <telerik:RadNumericTextBox ID="txtMaxAttempts" runat="server" Type="Number" NumberFormat-DecimalDigits="0"
							    NumberFormat-KeepTrailingZerosOnFocus="false" MinValue="1" MaxValue="64"
							    EnableEmbeddedSkins="false" Skin="NEXTEP" MaxLength="2" Width="100px" />
                            <asp:RequiredFieldValidator ID="RequiredFieldValidator5" runat="server" ControlToValidate="txtMaxAttempts" ErrorMessage="Max Attempts is required" Text="*" ></asp:RequiredFieldValidator>
                        </td>          
                    </tr>
                 <tr>
                    <td>
                        <asp:Label ID="Label9" runat="server" CssClass="labelText"  Text="Regular Expression Validation:"/>&nbsp;
                    </td>
                    <td>
                         <asp:TextBox ID="txtRegex" runat="server"  CssClass="dataText" MaxLength="50" ></asp:TextBox>
                    </td>          
                </tr>
                 <tr>
                    <td>
                        <asp:Label ID="Label10" runat="server" CssClass="labelText"  Text="Regular Expression Failure Message:"/>&nbsp;
                    </td>
                    <td>
                         <asp:TextBox ID="txtRegexMessage" runat="server"  CssClass="dataText" MaxLength="256" width="300px" ></asp:TextBox>
                    </td>          
                </tr>
                </tbody>
                
                 <tr>
                    <td>
                        <asp:Label ID="Label5" runat="server" CssClass="labelText"  Text="Session Time out (minutes):"/>&nbsp;
                    </td>
                    <td>
                        <telerik:RadNumericTextBox ID="txtSessionTimeout" runat="server" Type="Number" NumberFormat-DecimalDigits="0"
							NumberFormat-KeepTrailingZerosOnFocus="false" MinValue="1" MaxValue="600"
							EnableEmbeddedSkins="false" Skin="NEXTEP" MaxLength="2" Width="100px" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="txtSessionTimeout" ErrorMessage="Session timeout is required" Text="*" ></asp:RequiredFieldValidator>
                    </td>          
                </tr>
                <tr>
                    <td>
                        <asp:Label ID="Label8" runat="server" CssClass="labelText"  Text="Lockout duration (minutes):"/>&nbsp;
                    </td>
                    <td>
                        <telerik:RadNumericTextBox ID="txtLockOutDuration" runat="server" Type="Number" NumberFormat-DecimalDigits="0"
							NumberFormat-KeepTrailingZerosOnFocus="false" MinValue="1" MaxValue="9999"
							EnableEmbeddedSkins="false" Skin="NEXTEP" MaxLength="2" Width="100px" />
                        <asp:RequiredFieldValidator ID="RequiredFieldValidator6" runat="server" ControlToValidate="txtLockOutDuration" ErrorMessage="Lockout Duration is required" Text="*" ></asp:RequiredFieldValidator>
                    </td>          
                </tr>
                
                <tr>
                    <td colspan="2">
                        <asp:Button ID="btnSave" CommandName="PerformInsert" Width="70px" 
                                Text="Save" runat="server" />
                        <asp:Button ID="btnCancel" CommandName="Cancel" Width="70px" 
                               Text="Cancel" runat="server" CausesValidation="false" />
                    </td>
                </tr>

            </table>
          </td>
    </tr>
</table>

