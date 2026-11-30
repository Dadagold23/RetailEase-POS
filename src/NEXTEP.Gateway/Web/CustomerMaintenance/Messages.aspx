
<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Messages.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.Messages" Title="Message Maintenance" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>


<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
    <script>
       
        _resizeGrid = '<%= rgMessages.ClientID %>';
	    _resizeGridOffset = 50;
    </script>

    <asp:Panel ID="pnlList" runat="server" Visible="false">
        <div class="pageToolbar">
            <asp:DropDownList ID="ddlFoundationDeli" AutoPostBack="true" CausesValidation="false" runat="server" OnSelectedIndexChanged="ddlFoundationDeli_SelectedIndexChanged" Width="120px">
                <asp:ListItem Value="Foundation" Text="Foundation"></asp:ListItem>
                <asp:ListItem Value="Deli" Text="Deli"></asp:ListItem>
                <asp:ListItem Value="All" Text="All"></asp:ListItem>
                <asp:ListItem Value="Archived" Text="Archived"></asp:ListItem>
            </asp:DropDownList>
            &nbsp;
                <asp:Button ID="newMessageBtn" runat="server" Text="Create New Message" OnClick="newMessageBtn_Click" Width="150px" />
        </div>

        <telerik:RadGrid ID="rgMessages" runat="server" Width="100%" OnItemCommand="Message_ItemCommand" Height="316px">
            <ClientSettings>
                <Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="200px" />
                <ClientEvents OnGridCreated="SetGridSize" />
                <Resizing AllowResizeToFit="True" />
            </ClientSettings>
            <MasterTableView DataKeyNames="MessageId" NoMasterRecordsText="No messages" AllowSorting="false">
                <Columns>
                    <telerik:GridButtonColumn CommandName="Edit" DataTextField="subject" HeaderText="SubJect">
                    </telerik:GridButtonColumn>

                    <telerik:GridBoundColumn DataField="effectiveDate" HeaderText="Effective Date" DataFormatString="{0:g}">
                    </telerik:GridBoundColumn>

                    <telerik:GridBoundColumn DataField="Production" HeaderText="Customers" DataFormatString="{0:g}" >
                    </telerik:GridBoundColumn>

                    <telerik:GridTemplateColumn>
                        <ItemTemplate>
                            <asp:ImageButton ID="lnkMessageDelete" runat="server" CausesValidation="false" CommandName="DeleteMessage" CommandArgument='<%# Eval("MessageId")%>'
                             Visible='<%#!(bool) Eval("IsArchived") %>'  OnClientClick="javascript:if(!confirm('Are you sure you want to delete this message?')){return false;}"
                             AlternateText='Remove' ImageUrl="~/Images/Delete.png"></asp:ImageButton>
                        </ItemTemplate>
                        <ItemStyle HorizontalAlign="Right" Width="50px" />
                    </telerik:GridTemplateColumn>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>
    </asp:Panel>

    <asp:Panel ID="pnlEdit" runat="server" Visible="false">
        <div class="editorContainer" style="width: 100%">
            <div class="editorTitle" style="text-align:center">
                <asp:Label ID="lblTitle" runat="server" Text="Messages" CssClass="editorTitleText"></asp:Label>
            </div>

            <div class="editor">

                <div class="control-group"><br />
                  
                    <label class="labelText">Subject:</label>
                    <asp:TextBox ID="messSubject" CssClass="dataText" runat="server" Width="30%"></asp:TextBox>

                    <asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="messSubject" Display="Dynamic" ErrorMessage="Please enter the Message Subject!">*</asp:RequiredFieldValidator>
                    <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server" TargetControlID="RequiredFieldValidator1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                   
               </div>

                <div class="control-group">
                    <label class="labelText" style="vertical-align: top;">Text:</label>
                    <asp:TextBox ID="messDescription" CssClass="dataText" TextMode="MultiLine" Rows="1000" Width="80%" runat="server" Height="230px"></asp:TextBox>
                   
                    <asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="messDescription" Display="Dynamic" ErrorMessage="Please enter the message text!">*</asp:RequiredFieldValidator>
                    <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="server" TargetControlID="RequiredFieldValidator2" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                </div>

                <div class="control-group">
                    <label class="labelText">Product:</label>
                    <asp:DropDownList CssClass="dataText" ID="messProduction" AutoPostBack="true" CausesValidation="false" runat="server" OnSelectedIndexChanged="ddlFoundationOrDeli_SelectedIndexChanged">
                        <asp:ListItem Value="Foundation" Text="Foundation"></asp:ListItem>
                        <asp:ListItem Value="Customer" Text="Customer" Enabled="true"></asp:ListItem>
                        <asp:ListItem Value="Deli" Text="Deli"></asp:ListItem>
                        <asp:ListItem Value="Both" Text="Both"></asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="control-group" id ="oneCmp"  runat="server"  >

                    <label class="labelText" style="vertical-align: top;">Customers:</label>
                    <asp:DropDownList CssClass="dataText" ID="messCompanyId" Style="display: inline-block" runat="server"></asp:DropDownList>
                </div>

                <div class="control-group">
                    <label class="labelText">Effective Date:</label>
                    <telerik:RadDateTimePicker CssClass="dataText" ID="messEffectiveDate" Style="display: inline-block" runat="server" Width="200px"></telerik:RadDateTimePicker>

                    <asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="messEffectiveDate" Display="Dynamic" ErrorMessage="Please enter the message effective date!">*</asp:RequiredFieldValidator>
                    <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender3" runat="server" TargetControlID="RequiredFieldValidator3" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                </div>

                <div class="control-group">
                    <asp:Button ID="Save" runat="server" CausesValidation="true" Text="Save" OnClick="Save_Click" Font-Size="Small" Width="48px" />
                    <asp:Button ID="Cancel" runat="server" CausesValidation="false" Text="Cancel" Font-Size="Small" OnClick="Cancel_Click" />

                </div>
            </div>
        </div>
    </asp:Panel>

</asp:Content>



<asp:Content ID="Content1" runat="server" contentplaceholderid="head">
    <style type="text/css">
        .dataText {}
    </style>
</asp:Content>




