<%@ Page Title="License Key Maintenance" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="LicenseKeyMaintenance.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.LicenseKeyMaintenance" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../../WebControls/ItemClassPrompt.ascx" TagName="ItemClassPrompt" TagPrefix="uc1" %>
<%@ Register Src="../../WebControls/InventoryClassPrompt.ascx" TagName="InventoryClassPrompt" TagPrefix="uc1" %>
<%@ Register Src="../AccountManagement/GuestAccountTypePrompt.ascx" TagName="GuestAccountTypePrompt" TagPrefix="uc1" %>
<%@ Import Namespace="System.Data" %>

<asp:Content ID="Content4" ContentPlaceHolderID="cph" runat="server">
    <style type="text/css">
        .RadDataPager {
            font-size:12px;
        }

        .RadDataPager_Silk {
            background-color: #2e486d ;
            color:whitesmoke;
        }

        .RadDataPager_Silk input[type=submit] {
            background-color: #e4e4e3 ;
            color:black;
            padding:0px;
            border-radius:2px;
            width:20px;
            height:20px;
        }

        .RadDataPager_Silk input[type=text] {
            background-color: #e4e4e3 ;
            color:black;
            padding:0px;
            border-radius:2px;
            height:20px;
        }

        .rdpNumPart a:hover {
            border-color:none;
            color: white;
            background-color:#2e486d;
        }

        .RadDataPager .rdpNumPart a, .RadDataPager .rdpPagerButton, .RadDataPager .rdpActionButton {
            line-height:20px;
            height:20px;
            padding-top:0px;
            padding-bottom:0px;
        }

        .RadComboBox_Silk .rcbReadOnly .rcbHovered {
            background-color:none;
            color:black;
            border-color:blue;
        }
    </style>
    <asp:Panel ID="pnlEdit" runat="server" Visible="true" CssClass="row">
        <div class="col-xs-12 btn-group">
            <asp:Button ID="btnClientKeys" OnClick="btnClientKeys_Click" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="CLIENT KEYS"
                Width="120px" />

            <asp:Button ID="btnTMKeys" OnClick="btnTMKeys_Click" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="TM KEYS"
                Width="120px" />

            <asp:Button ID="btnAPIKeys" OnClick="btnAPIKeys_Click" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="API KEYS"
                Width="120px" />

        </div>

        <div class="col-xs-12">
            <div class="editorContainer" style="width: 100%">
                <div class="editor" style="width: 100%">

                    <asp:Panel ID="tabClient" runat="server" Width="100%">
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Panel ID="Panel2" runat="server" Visible="true" DefaultButton="btnClientKeySearch">
                                    <div class="editorTitle">
                                        <asp:Label ID="lblTitle" runat="server" Text="Client Keys" CssClass="editorTitleText"></asp:Label>
                                    </div>
                                    <div class="pageToolbar" style="vertical-align: middle;" id="pnlClientSearchCriteria">
                                        <asp:DropDownList AutoPostBack="true" ID="ddClientFilter" runat="server" OnSelectedIndexChanged="ddClientFilter_SelectedIndexChanged">
                                            <asp:ListItem Value="2">Available</asp:ListItem>
                                            <asp:ListItem Value="1">Registered</asp:ListItem>
                                            <asp:ListItem Value="0">Expired</asp:ListItem>
                                            <asp:ListItem Value="-1" Selected="True">All</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:Label ID="Label2" runat="server" CssClass="toolbarText" Text="Search:" />
                                        <asp:TextBox ID="txtClientSearch" runat="server" CssClass="toolbarText" />
                                        <asp:Button ID="btnClientKeySearch" runat="server" Text="Submit" OnClick="btnClientKeySearch_Click" />

                                    </div>
                                </asp:Panel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Label ID="clientFilterLabel" runat="server" Text=""></asp:Label>
                                <telerik:RadCodeBlock ID="RadCodeBlock1" runat="server">
                                    <script type="text/javascript">
                                        function ResponseCodeClick(sender, softwareLicenseID, licenseKey) {
                                            var oWnd = window.radopen("IssueResponseCode.aspx?SoftwareLicenseId=" + softwareLicenseID + "&LicenseKey=" + licenseKey, "UserListDialog");
                                            oWnd.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
                                        }

                                    </script>
                                </telerik:RadCodeBlock>
                                <telerik:RadGrid
                                    ID="clientRadGrid"
                                    runat="server"
                                    Style="border: none;"
                                    OnItemDataBound="clientRadGrid_ItemDataBound"
                                    OnItemCommand="clientRadGrid_RowCommand"
                                    AllowSorting="True"
                                    OnSortCommand="clientRadGrid_OnSort"
                                    AutoGenerateColumns="false" PageSize="20">
                                    <MasterTableView ShowHeadersWhenNoRecords="true" AllowNaturalSort="false" AllowCustomSorting="true" DataKeyNames="SoftwareLicenseId" ClientDataKeyNames="SoftwareLicenseId">
                                        <NoRecordsTemplate>
                                            No License Keys Found</NoRecordsTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn HeaderText="SoftwareLicenseID" DataField="SoftwareLicenseId" AllowSorting="false" Visible="false" />
                                            <telerik:GridBoundColumn HeaderText="ID" DataField="ID" SortExpression="ID" AllowSorting="false" />
                                            <telerik:GridTemplateColumn HeaderButtonType="TextButton" HeaderText="Key" DataField="KeyDisplay" SortExpression="KeyDisplay">
                                                <ItemTemplate>
                                                    <a style="font-family: Courier New, Courier, monospace" href="#" id="lnkResponseCode" onclick="ResponseCodeClick(this, <%# Eval("SoftwareLicenseId")%>, '<%# Eval("Key")%>');"><%# Eval("KeyDisplay")%></a>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Key" DataField="KeyDisplay" SortExpression="KeyDisplay" Visible="false" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="State" DataField="State" SortExpression="State" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Version" DataField="Version" SortExpression="Version" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="MAC Address" DataField="MACAddress" SortExpression="MACAddress" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Computer Name" DataField="ComputerName" SortExpression="ComputerName" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="License Date" DataField="LicenseDate" SortExpression="LicenseDate" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Registration Date" DataField="RegistrationDate" SortExpression="RegistrationDate" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Location" DataField="Location" SortExpression="Location" />
                                            <telerik:GridTemplateColumn UniqueName="ClientReset">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkResetClient" runat="server" CausesValidation="false" CommandName="ResetClient" CommandArgument='<%# Eval("SoftwareLicenseId")%>'>
                                                    <img title="Reset License Key" src="../../Images/update.png" />
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn>
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkRemoveClient" OnClientClick="return confirm('Are you sure you want to Delete?')" runat="server" CausesValidation="false" CommandName="RemoveClient" CommandArgument='<%# Eval("SoftwareLicenseId")%>'>
                                                    <img title="Remove License Key" src="../../Images/Delete.png" />
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>

                                    </MasterTableView>
                                    <ClientSettings>
                                      <Scrolling AllowScroll="true" ScrollHeight="450px" />
                                    </ClientSettings>
                                </telerik:RadGrid>
                                <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager1" runat="server" EnableShadow="true">
                                    <Windows>
                                        <telerik:RadWindow RenderMode="Lightweight" ID="UserListDialog" runat="server" Title="Editing record" Height="320px"
                                            Width="380px" Left="150px" ReloadOnShow="true" ShowContentDuringLoad="false"
                                            Modal="true">
                                        </telerik:RadWindow>
                                    </Windows>
                                </telerik:RadWindowManager>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12">

                                <asp:Panel ID="pnlClientPaging" runat="server">
                                    <telerik:RadDataPager RenderMode="Lightweight" ID="rdpClientPaging" runat="server" OnCommand="rdpClientPaging_Command" OnPageIndexChanged="rdpClientPaging_PageIndexChanged" OnTotalRowCountRequest="rdpClientPaging_TotalRowCountRequest" Width="100%" PageSize="20" SEOPagingQueryPageKey="" Skin="Silk" CssClass="licensePager">

                                        <Fields>
                                            <telerik:RadDataPagerTemplatePageField>
                                                <PagerTemplate>
                                                    <asp:Button runat="server" ID="rdpClientFirst" Text="<<" CommandName="Page" CommandArgument="First" />
                                                    <asp:Button runat="server" ID="rdpClientPrevious" Text="<" CommandName="Page" CommandArgument="Previous" />
                                                </PagerTemplate>
                                            </telerik:RadDataPagerTemplatePageField>
                                            <telerik:RadDataPagerButtonField FieldType="Numeric" HiddenLg="False" HiddenMd="False" HiddenSm="False" HiddenXl="False" HiddenXs="False" LastButtonImageUrl="" NextButtonImageUrl="" PageButtonCount="6" PrevButtonImageUrl="" TrimLg="False" TrimMd="False" TrimSm="False" TrimXl="False" TrimXs="False" />
                                            <telerik:RadDataPagerTemplatePageField>
                                                <PagerTemplate>
                                                    <asp:Button runat="server" ID="rdpTClientNext" Text=">" CommandName="Page" CommandArgument="Next" />
                                                    <asp:Button runat="server" ID="rdpClientLast" Text=">>" CommandName="Page" CommandArgument="Last" />
                                                </PagerTemplate>
                                            </telerik:RadDataPagerTemplatePageField>
                                            <telerik:RadDataPagerPageSizeField PageSizeComboWidth="60" PageSizeText="Page size: " PageSizes="20,50,100" />
                                        </Fields>

                                    </telerik:RadDataPager>
                                </asp:Panel>
                            </div>
                        </div>

                    </asp:Panel>

                    <asp:Panel ID="tabTM" runat="server" Visible="false">
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Panel ID="Panel1" runat="server" Visible="true" DefaultButton="btnTMKeySearch">
                                    <div class="editorTitle">
                                        <asp:Label ID="Label3" runat="server" Text="TM Keys" CssClass="editorTitleText"></asp:Label>
                                    </div>
                                    <div class="pageToolbar" id="pnlTMSearchCriteria">
                                        <asp:DropDownList AutoPostBack="true" ID="ddTMFilter" runat="server" OnSelectedIndexChanged="ddTMFilter_SelectedIndexChanged">
                                            <asp:ListItem Value="1">Primary</asp:ListItem>
                                            <asp:ListItem Value="0">Secondary</asp:ListItem>
                                            <asp:ListItem Value="-1" Selected="True">All</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:Label ID="Label1" runat="server" CssClass="toolbarText" Text="Search:" />
                                        <asp:TextBox ID="txtTMSearch" runat="server" CssClass="toolbarText" />
                                        <asp:Button ID="btnTMKeySearch" runat="server" Text="Submit" OnClick="btnTMKeySearch_Click" />
                                    </div>
                                </asp:Panel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Label ID="tmFilterLabel" runat="server" Text=""></asp:Label>
                                <telerik:RadGrid
                                    ID="tmRadGrid"
                                    runat="server"
                                    Style="border: none;"
                                    OnItemDataBound="tmRadGrid_ItemDataBound"
                                    OnItemCommand="tmRadGrid_RowCommand"
                                    AllowSorting="True"
                                    OnSortCommand="tmRadGrid_OnSort"
                                    AutoGenerateColumns="false" PageSize="20">
                                    <MasterTableView ShowHeadersWhenNoRecords="true" AllowNaturalSort="false" AllowCustomSorting="true">
                                        <NoRecordsTemplate>
                                            No License Keys Found</NoRecordsTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn HeaderText="LicenseKeyID" DataField="LicenseKeyId" AllowSorting="false" Visible="false" />
                                            <telerik:GridBoundColumn HeaderText="ID" DataField="ID" AllowSorting="false" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" ItemStyle-Font-Names="Courier New, Courier, monospace" HeaderText="Key" DataField="KeyDisplay" SortExpression="KeyDisplay" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Notes" DataField="Notes" SortExpression="NOtes" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Licensee Type" DataField="LicenseeType" SortExpression="LicenseeType" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Computer Name" DataField="ComputerName" SortExpression="ComputerName" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Primary/Secondary" DataField="IsPrimary" SortExpression="IsPrimary" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Active" DataField="IsActive" SortExpression="IsActive" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Create Date" DataField="CreateDate" SortExpression="CreateDate" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Install Date" DataField="InstallDate" SortExpression="InstallDate" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Activate Date" DataField="ActivateDate" SortExpression="ActivateDate" />
                                            <telerik:GridTemplateColumn UniqueName="TMReset">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkResetTM" runat="server" CausesValidation="false" CommandName="ResetTM" CommandArgument='<%# Eval("LicenseKeyId")%>'>
                                                        <img title="Reset License Key" src="../../Images/update.png" />
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="TMDelete">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkRemoveTM" OnClientClick="return confirm('Are you sure you want to Delete?')" runat="server" CausesValidation="false" CommandName="RemoveTM" CommandArgument='<%# Eval("LicenseKeyId")%>'>
                                                        <img title="Remove License Key" src="../../Images/Delete.png" />
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings>
							            <Scrolling AllowScroll="true" ScrollHeight="450px" />
						            </ClientSettings>
                                </telerik:RadGrid>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Panel ID="pnlTMPaging" runat="server" Visible="false">
                                    <telerik:RadDataPager RenderMode="Lightweight" ID="rdpTMPaging" runat="server" OnCommand="rdpTMPaging_Command" OnPageIndexChanged="rdpTMPaging_PageIndexChanged" OnTotalRowCountRequest="rdpTMPaging_TotalRowCountRequest" Width="100%" PageSize="20"  Skin="Simple" CssClass="licensePager">
                                        <Fields>
                                            <telerik:RadDataPagerTemplatePageField>
                                                
                                                <PagerTemplate>
                                                    <asp:Button runat="server" ID="rdpTMFirst" Text="<<" CommandName="Page" CommandArgument="First" />
                                                    <asp:Button runat="server" ID="rdpTMPrev" Text="<" CommandName="Page" CommandArgument="Prev" />
                                                </PagerTemplate>
                                            </telerik:RadDataPagerTemplatePageField>
                                            <telerik:RadDataPagerButtonField FieldType="Numeric" HiddenLg="False" HiddenMd="False" HiddenSm="False" HiddenXl="False" HiddenXs="False" LastButtonImageUrl="" NextButtonImageUrl="" PageButtonCount="6" PrevButtonImageUrl="" TrimLg="False" TrimMd="False" TrimSm="False" TrimXl="False" TrimXs="False" />
                                            <telerik:RadDataPagerTemplatePageField>
                                                <PagerTemplate>
                                                    <asp:Button runat="server" ID="rdpTMtNext" Text=">" CommandName="Page" CommandArgument="Next" />
                                                    <asp:Button runat="server" ID="rdpTMLast" Text=">>" CommandName="Page" CommandArgument="Last" />
                                                </PagerTemplate>
                                            </telerik:RadDataPagerTemplatePageField>
                                            <telerik:RadDataPagerPageSizeField PageSizeComboWidth="60" PageSizeText="Page size: " PageSizes="20,50,100" />
                                        </Fields>
                                    </telerik:RadDataPager>
                                </asp:Panel>
                            </div>
                        </div>
                    </asp:Panel>

                    <asp:Panel ID="tabAPI" runat="server" Vislble="false">
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Panel ID="Panel3" runat="server" Visible="true" DefaultButton="btnAPIKeySearch">
                                    <div class="editorTitle">
                                        <asp:Label ID="Label4" runat="server" Text="API Keys" CssClass="editorTitleText"></asp:Label>
                                    </div>
                                    <div class="pageToolbar" id="pnlAPISearchCriteria">
                                        <asp:DropDownList AutoPostBack="true" ID="ddAPIFilter" runat="server" OnSelectedIndexChanged="ddAPIFilter_SelectedIndexChanged" Visible="false">
                                            <asp:ListItem Value="1">Primary</asp:ListItem>
                                            <asp:ListItem Value="0">Secondary</asp:ListItem>
                                            <asp:ListItem Value="-1" Selected="True">All</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:Label ID="Label5" runat="server" CssClass="toolbarText" Text="Search:" />
                                        <asp:TextBox ID="txtAPISearch" runat="server" CssClass="toolbarText" />
                                        <asp:Button ID="btnAPIKeySearch" runat="server" Text="Submit" OnClick="btnAPIKeySearch_Click" />
                                    </div>
                                </asp:Panel>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Label ID="apiFilterLabel" runat="server" Text=""></asp:Label>
                                <telerik:RadCodeBlock ID="RadCodeBlock2" runat="server">
                                    <script type="text/javascript">
                                        function APIKeyUpdate(sender, softwareLicenseID, licenseKey, CustomerId) {
                                            var oWnd = window.radopen("LocationAPIKey.aspx?LicenseKeyId=" + softwareLicenseID + "&LicenseKey=" + licenseKey + "&CustomerId=" + CustomerId, "RadWindow1");
                                            oWnd.set_behaviors(Telerik.Web.UI.WindowBehaviors.Move + Telerik.Web.UI.WindowBehaviors.Close);
                                        }

                                    </script>
                                </telerik:RadCodeBlock>
                                <telerik:RadGrid
                                    ID="apiRadGrid"
                                    runat="server"
                                    Style="border: none;"
                                    OnItemDataBound="apiRadGrid_ItemDataBound"
                                    OnItemCommand="apiRadGrid_RowCommand"
                                    AllowSorting="True"
                                    OnSortCommand="apiRadGrid_OnSort"
                                    AutoGenerateColumns="false" PageSize="20">
                                    <MasterTableView ShowHeadersWhenNoRecords="true" AllowNaturalSort="false" AllowCustomSorting="true">
                                        <NoRecordsTemplate>
                                            No License Keys Found</NoRecordsTemplate>
                                        <Columns>
                                            <telerik:GridBoundColumn HeaderText="LicenseKeyID" DataField="LicenseKeyId" AllowSorting="false" Visible="false" />
                                            <telerik:GridBoundColumn HeaderText="ID" DataField="ID" AllowSorting="false" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" ItemStyle-Font-Names="Courier New, Courier, monospace" HeaderText="Key" DataField="KeyDisplay" SortExpression="KeyDisplay" />
                                            <telerik:GridTemplateColumn HeaderButtonType="TextButton" HeaderText="Key" DataField="KeyDisplay" SortExpression="KeyDisplay">
                                                <ItemTemplate>
                                                    <a style="font-family: Courier New, Courier, monospace" href="#" id="linkAPIKeyUpdate" onclick="APIKeyUpdate(this, <%# Eval("LicenseKeyId")%>, '<%# Eval("Key")%>', '<%# this.CompanyIdentifier %>');"><%# Eval("KeyDisplay")%></a>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Notes" DataField="Notes" SortExpression="NOtes" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Licensee Type" DataField="LicenseeType" SortExpression="LicenseeType" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Computer Name" DataField="ComputerName" SortExpression="ComputerName" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Primary/Secondary" DataField="IsPrimary" SortExpression="IsPrimary" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Active" DataField="IsActive" SortExpression="IsActive" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Create Date" DataField="CreateDate" SortExpression="CreateDate" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Install Date" DataField="InstallDate" SortExpression="InstallDate" />
                                            <telerik:GridBoundColumn HeaderButtonType="TextButton" HeaderText="Activate Date" DataField="ActivateDate" SortExpression="ActivateDate" />
                                            <telerik:GridTemplateColumn UniqueName="APIReset">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkResetAPI" runat="server" CausesValidation="false" CommandName="ResetAPI" CommandArgument='<%# Eval("LicenseKeyId")%>'>
                                                        <img title="Reset License Key" src="../../Images/update.png" />
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn UniqueName="APIDelete">
                                                <ItemTemplate>
                                                    <asp:LinkButton ID="lnkRemoveAPI" OnClientClick="return confirm('Are you sure you want to Delete?')" runat="server" CausesValidation="false" CommandName="RemoveAPI" CommandArgument='<%# Eval("LicenseKeyId")%>'>
                                                        <img title="Remove License Key" src="../../Images/Delete.png" />
                                                    </asp:LinkButton>
                                                </ItemTemplate>
                                            </telerik:GridTemplateColumn>
                                        </Columns>
                                    </MasterTableView>
                                    <ClientSettings>
							            <Scrolling AllowScroll="true" ScrollHeight="450px" />
						            </ClientSettings>
                                </telerik:RadGrid>
                                <telerik:RadWindowManager RenderMode="Lightweight" ID="RadWindowManager2" runat="server" EnableShadow="true">
                                    <Windows>
                                        <telerik:RadWindow RenderMode="Lightweight" ID="RadWindow1" runat="server" Title="Editing record" Height="320px"
                                            Width="650px" Left="175px" ReloadOnShow="true" ShowContentDuringLoad="false"
                                            Modal="true">
                                        </telerik:RadWindow>
                                    </Windows>
                                </telerik:RadWindowManager>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-12">
                                <asp:Panel ID="pnlAPIPaging" runat="server" Visible="false">
                                    <telerik:RadDataPager RenderMode="Lightweight" ID="rdpAPIPaging" runat="server" OnCommand="rdpAPIPaging_Command" OnPageIndexChanged="rdpAPIPaging_PageIndexChanged" OnTotalRowCountRequest="rdpAPIPaging_TotalRowCountRequest" Width="100%" PageSize="20"  Skin="Simple" CssClass="licensePager">
                                        <Fields>
                                            <telerik:RadDataPagerTemplatePageField>
                                                
                                                <PagerTemplate>
                                                    <asp:Button runat="server" ID="rdpAPIFirst" Text="<<" CommandName="Page" CommandArgument="First" />
                                                    <asp:Button runat="server" ID="rdpAPIPrev" Text="<" CommandName="Page" CommandArgument="Prev" />
                                                </PagerTemplate>
                                            </telerik:RadDataPagerTemplatePageField>
                                            <telerik:RadDataPagerButtonField FieldType="Numeric" HiddenLg="False" HiddenMd="False" HiddenSm="False" HiddenXl="False" HiddenXs="False" LastButtonImageUrl="" NextButtonImageUrl="" PageButtonCount="6" PrevButtonImageUrl="" TrimLg="False" TrimMd="False" TrimSm="False" TrimXl="False" TrimXs="False" />
                                            <telerik:RadDataPagerTemplatePageField>
                                                <PagerTemplate>
                                                    <asp:Button runat="server" ID="rdpAPINext" Text=">" CommandName="Page" CommandArgument="Next" />
                                                    <asp:Button runat="server" ID="rdpAPILast" Text=">>" CommandName="Page" CommandArgument="Last" />
                                                </PagerTemplate>
                                            </telerik:RadDataPagerTemplatePageField>
                                            <telerik:RadDataPagerPageSizeField PageSizeComboWidth="60" PageSizeText="Page size: " PageSizes="20,50,100" />
                                        </Fields>
                                    </telerik:RadDataPager>
                                </asp:Panel>
                            </div>
                        </div>
                    </asp:Panel>

                </div>
            </div>
        </div>
    </asp:Panel>
</asp:Content>

