<%@ Page Title="Languages" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Languages.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.Languages" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="cphu" runat="server">
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="cph" runat="server">
      <asp:Panel ID="pnlLanguage" runat="server" Visible="true">
                             <table class="editorContainer">
                                <tr>
                                    <td>
                                        <table style="width:100%">
                                            <tr class="editorTitle"><td><asp:Label ID="lblLanguage" Width="400" runat="server" Text="Import/Export Menu Text for Language Translation" CssClass="editorTitleText"></asp:Label></td></tr>
                                            <tr>
                                                <td class="emptySeperator"><asp:ValidationSummary ID="vsAddMedia" runat="server" CssClass="labelText Red" DisplayMode="SingleParagraph" ValidationGroup="" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                             <tr>
                               <td style="text-align:left ">
                                  <table style="width:100%">
                                      <tr>
                                        <td colspan="2" style="{padding: 0px; }">
                                            <asp:BulletedList ID="LanguageHelp" runat="server" cssClass="labelText" style="margin-bottom: 0;">
                                                <asp:ListItem Text="The Export button will export all of the text associated to your menus to a tab-delimitted file."></asp:ListItem>
                                                <asp:ListItem Text="You can use this file to translate all the text to a different language using a 3rd party software application."></asp:ListItem>
                                                <asp:ListItem Text="The Import button will import your new language into your menus.  Make sure the import file is a tab-delimitted file with the ENGLISH text in the first column and your new language in the 2nd column of the file."></asp:ListItem>
                                                <asp:ListItem Text="You will have to publish your menu after your import."></asp:ListItem>
                                            </asp:BulletedList>
                                            <hr style="background:#000000; border:0; height:1px; padding: 0px; margin: 6px; " />
                                        </td>
                                      </tr>
                                   </table>                                                
                                 </td>
                              </tr>
                                <tr>
                                    <td>                                            
                                        <table style="width:100%; text-align:left" border="0">
                                            <tr>
                                                <td style="text-align:left; width:200px"><asp:Label  id="LblExport" runat="server" Text="Export Menu Text: " CssClass="labelText"></asp:Label></td>
                                                <td style="text-align:left; width:270px"><asp:Button ID="btnExport" OnClick="btnExport_Click" runat="server"  Text="Export Text"  Width="90px" /></td>
                                                </tr>
                                            <tr>
                                                <td><asp:Label id="lblFileName" style="text-align:left" runat="server" Text="Import Translated Text Here: " CssClass="labelText"></asp:Label></td>
												<td><asp:FileUpload ID="fileImport" style="text-align:left" runat="server" Width="250px"  EnableViewState="true"  />
                                                    <asp:RegularExpressionValidator ID="revFileImportPath" runat="server" ErrorMessage="Please ENTER a valid path." ControlToValidate="fileImport" Display="None" ValidationExpression="([a-zA-Z0-9\s_\\.\-:])+(.txt)$" ></asp:RegularExpressionValidator>
                                                </td>
                                                    <td style="text-align:left"><asp:Button ID="btnImport" runat="server"  Text="Import" Width="90px" OnClick="btnImport_Click" /></td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                        </table>
                    </asp:Panel>
</asp:Content>

