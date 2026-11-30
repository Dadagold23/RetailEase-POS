<%@ Page Title="Messages" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="MyMessage.aspx.cs" Inherits="NEXTEP.Gateway.Web.myMessages.MyMessage" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>


<asp:Content ID="Content2" ContentPlaceHolderID="cphu" runat="server">

    <script>
        resizeGrid = '<%= rgMyMessage.ClientID %>';
        _resizeGridOffset = 50;
     
        </script>
    <div class="pageToolbar">

        <asp:DropDownList runat="server" ID="ddlMymessage" Width="150px" CausesValidation="false" AutoPostBack="true" OnSelectedIndexChanged="ddlMymessage_SelectedIndexChanged">
            <asp:ListItem Value="Messages" Text="Messages"> </asp:ListItem>
            <asp:ListItem Value="Archived" Text="Archived"> </asp:ListItem>
        </asp:DropDownList>
        <br />
    </div>
  
    <telerik:RadGrid ID="rgMyMessage" runat="server" AutoGenerateColumns="false" OnItemCommand="rgMyMessage_ItemCommand" AllowPaging="true"
        PageSize="6" OnPageIndexChanged="rgMyMessage_PageIndexChanged" GridLines="Horizontal" CellSpacing="4" ActiveItemStyle-BorderWidth="10px" PagerStyle-PageSizeControlType="None" Width="100%">
        <PagerStyle Mode="NextPrevAndNumeric" PagerTextFormat="Navigate pages {4} Page {0} of {1}" />

        <ClientSettings>
            <ClientEvents OnGridCreated="SetGridSize" />
            <Resizing AllowResizeToFit="true" />
        </ClientSettings>
        <MasterTableView NoMasterRecordsText="There are no messages in your mail box" Height="20px">
 
             <Columns>
                <telerik:GridTemplateColumn>
                    <ItemTemplate>
                       
                         <div class="editorContainer">
                            
                            <table style="width:100%" >
                                <tr>
                                    <td style="border-bottom-width: 0px;text-align:right">
                                      <div class="msg-Title">
                                            <asp:Label runat="server" ID="Label1" Text="Posted:" />
                                            <asp:Label runat="server" ID="Label2" Text='<%# Eval("EffectiveDate") %>' />
                                      </div>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="border-bottom-width: 0px">
                                        <div class="msg-Title">
                                            <asp:Label runat="server" ID="subject" Text="Subject: " />
                                            <asp:Label runat="server" ID="subjectText" Text='<%# Eval("Subject") %>' />
                                        </div>
                                </tr>

                                <tr>
                                    <td style="border-bottom-width: 0px;">
                                        <div id="msg-Txt">
                                            <asp:Literal ID="messageText" runat="server" Mode ="Transform" Text='<%# Eval("Description") %>' />
                                        </div>
                                    </td>
                                </tr>

                                <tr>
                                    <td style="border-bottom-width: 0px;">
                                        <br />
                                        <asp:LinkButton runat="server" ID="deletBtn" Text="Archive" Visible='<%#!(bool) Eval("IsArchived") %>' CommandName="markArchivedMessage" CommandArgument='<%#Eval("MessageId")%>'
                                            OnClientClick="javascript:if(!confirm('Are you sure you want to delete this message?')){return false;}" />
                                        &nbsp;&nbsp;&nbsp;
                           
                                        <asp:LinkButton runat="server" ID="readBtn" Text="Mark as Read" Visible='<%#!(bool) Eval("IsRead") %>' CommandName="markReadMessage"
                                         CommandArgument='<%#Eval("MessageId")%>' />
                                    </td>
                                </tr>
                            </table>
                        
                   
                    </ItemTemplate>
                </telerik:GridTemplateColumn>
            </Columns>
        </MasterTableView>
    </telerik:RadGrid>
</asp:Content>
