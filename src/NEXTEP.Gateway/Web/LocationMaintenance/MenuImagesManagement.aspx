<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" ValidateRequest="false" CodeBehind="MenuImagesManagement.aspx.cs" Inherits="NEXTEP.Gateway.Web.LocationMaintenance.MenuImagesManagement" Title="Menu Images" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="~/WebControls/MenuImagePopUpPreview.ascx" TagName="MenuImagePopUpPreview" TagPrefix="uc1" %>


<asp:Content ID="HeaderContent" ContentPlaceHolderID="head" runat="server">    
    <script type="text/javascript">       
        function scaleDom(ele) {
            let scale = parseFloat((ele.style.transform || `scale(1)`).replace(/[^0-9.]/gi, ''))
            let size = event.wheelDelta / 800;
            scale += size;
            if (scale >= 0.5) ele.style.transform = `scale(${scale})`;
        }
    </script>
    <style>
        .LinkPreviewInApp {
            vertical-align: middle;
        }
        .modalBackground {
            background-color: Gray;
            filter: alpha(opacity=50);
            opacity: 0.6;
        }

        .modalPopup {
            background-color: White;
            opacity: 0;
        }
    </style>
</asp:Content>

<asp:Content ID="CPHUContent" ContentPlaceHolderID="cphu" runat="server">
</asp:Content>

<asp:Content ID="CPHContent" ContentPlaceHolderID="cph" runat="server">
    
    <asp:Panel ID="pnlList" runat="server">

        <div class="pageToolbar menuImageToolBarContainer" id="searchCriteria">
            <div>
                <label>Preview Menu Images:</label>
            </div>
            <div>
                <label for="lnkPreviewInApp">Mobile </label>
                <asp:ImageButton ID="lnkPreviewInApp" runat="server" CssClass="LinkPreviewInApp" CausesValidation="false" OnClick="lnkPreviewInApp_Click" />
            </div>
            <div>
                <label for="lnkPreviewInApp">Online Ordering </label>
                <asp:ImageButton ID="lnkPreviewInOnlineOrdering" runat="server" CssClass="LinkPreviewInApp" CausesValidation="false" OnClick="lnkPreviewInOnlineOrdering_Click" />
            </div>
        </div>

        <div class="editor">
            <telerik:RadGrid ID="grdMenuImages" runat="server" AllowSorting="false" AllowPaging="false"
                OnRowDrop="grdMenuImages_OnRowDrop"
                OnItemCommand="grdMenuImages_ItemCommand"
                OnPreRender="grdMenuImages_PreRender" 
                OnNeedDataSource="grdMenuImages_NeedDataSource">
                <ClientSettings AllowRowsDragDrop="true">
                    <Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
                    <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="300px" />
                    <ClientEvents OnGridCreated="SetGridSize" />
                </ClientSettings>

                <MasterTableView AutoGenerateColumns="False" DataKeyNames="ImageId" TableLayout="Fixed" ClientDataKeyNames="ImageId" NoMasterRecordsText="No Images Found!">
                    <Columns>
                        <telerik:GridDragDropColumn HeaderStyle-Width="16px" />

                        <telerik:GridBoundColumn DataField="ImageNumber" HeaderStyle-Width="50px">
                        </telerik:GridBoundColumn>
                    
                         <telerik:GridTemplateColumn HeaderText="Image">
                            <ItemTemplate>
                                <uc1:MenuImagePopUpPreview ID="menuImagePreview" runat="server" ImageName='<%# Eval("ImageName")%>' ImageFolderName='<%#MEDIA_TYPE%>' Visible="true" />
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Left" />
                            <HeaderStyle HorizontalAlign="Left" />
                        </telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn UniqueName="Enable" HeaderText="Display" >
                            <ItemTemplate>
                                <asp:ImageButton ID="btnEnable" runat="server" CausesValidation="false" CommandName="Enable" AlternateText='<%# Eval("Display") %>'
                                    CommandArgument='<%# Eval("ImageId")%>'></asp:ImageButton>
                            </ItemTemplate>
                            <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle HorizontalAlign="Center" Width="100px" />
                        </telerik:GridTemplateColumn>


                        <telerik:GridTemplateColumn UniqueName="Remove" HeaderText="Delete">
                            <ItemTemplate>
                                <asp:ImageButton ID="btnDeleteItem" runat="server" CommandName="Delete" CommandArgument='<%# Eval("ImageId")%>' CausesValidation="false" ForeColor="#1B3E91" ImageUrl="~/Images/Delete.png" AlternateText="Remove"></asp:ImageButton>
                            </ItemTemplate>
                             <ItemStyle HorizontalAlign="Center" />
                            <HeaderStyle HorizontalAlign="Center" Width="100px" />
                        </telerik:GridTemplateColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
        </div>

        <div class="clearfix editorfooter">
            <div class="fl">
                <asp:Button ID="btnAddImage" runat="server" Text="Add Image" OnClick="btnAddImage_Click" />
            </div>
            <div class="fr">
                <asp:Button ID="btnSave" runat="server" Text="Save" OnClientClick="return confirm('Save changes and return to the RevenueCenters page?');" OnClick="btnSave_Click" />
                &nbsp;&nbsp;
				<asp:Button ID="btnReturn" runat="server" Text="Cancel" OnClientClick="return confirm('Cancel changes and return to the RevenueCenters page without saving?');" OnClick="btnReturn_Click" />
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlAddImage" runat="server" Visible="false">
        <div class="editorContainer" style="width: 590px;">
            <div class="editorTitle">
                <asp:Label CssClass="editorTitleText" ID="lblimage" runat="server" Text="Add Image"></asp:Label>
                <br />
            </div>
            <div class="editor">
                <br />
                <telerik:RadAsyncUpload runat="server"
                    ID="imageUpload"
                    MaxFileSize="50000000"
                    OnFileUploaded="ImageUpload_FileUploaded"
                    MultipleFileSelection="Automatic"
                    AutoAddFileInputs="true"
                    EnableInlineProgress="true"
                    Width="390px"
                    InputSize="60"
                    Skin="NEXTEP"
                    EnableEmbeddedSkins="False">
                </telerik:RadAsyncUpload>
                <br />
                <asp:Label CssClass="toolbarText" ID="Label1" runat="server" Text="You can select 1 or more images to upload."></asp:Label>
                <br />
                <asp:Label CssClass="toolbarText" ID="Label4" runat="server" Text="Image formats supported: jpeg, svg, and png"></asp:Label>
                <br />
                <asp:Label CssClass="toolbarText" ID="Label2" runat="server" Text="The following characters are not allowed in file names:"></asp:Label>
                <asp:Label CssClass="toolbarText" ID="Label3" runat="server" Font-Bold="true" Font-Names="Courier new" Text="\ < > # % { } | ^ ~ [ ] ` ’ ' ( )"></asp:Label>
            </div>
            <div class="editorfooter clearfix">
                <div class="fr">
                    <asp:Button runat="server" ID="btnSubmit" Text="OK" OnClick="btnSubmit_Click" />
                    <asp:Button runat="server" ID="btnHide" Text="Cancel" OnClick="btnHide_Click" />
                </div>
            </div>
        </div>
    </asp:Panel>

</asp:Content>
