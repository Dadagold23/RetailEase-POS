<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NEXTEP.Gateway.Web.MediaManagement.Default" Title="Media" %>

<asp:Content ID="HeaderContent" ContentPlaceHolderID="head" runat="server">
    <script src="../../Scripts/modernizr-2.6.2.js"></script>
    <script type="text/javascript">
        window.alert = function () { };
        var defaultCSS = document.getElementById('bootstrap-css');
        function changeCSS(css) {
            if (css) $('head > link').filter(':first').replaceWith('<link rel="stylesheet" href="' + css + '" type="text/css" />');
            else $('head > link').filter(':first').replaceWith(defaultCSS);
        }
        var pageNo = 1, pageSize = 9;
        var moreImages = true;
        var webmSupport = false;
        var viewMode = "ViewImages";
        $(document).ready(function () {
            $("#main")[0].onscroll = function () { loadMore() };
            if (Modernizr.video) {
                if ((Modernizr.video.webm == 'maybe') || (Modernizr.video.webm == 'probably')) {
                    webmSupport = true;
                }
                loadInitialHtml();
            }
        });
        function loadInitialHtml() {
            var mediaType = $get('<%=ddlMediaType.ClientID%>').value;
            var postData = JSON.stringify({ mediaType: mediaType, webmSupport: webmSupport, viewMode: viewMode });
            $.ajax({
                type: "POST",
                url: "Default.aspx/buildInitialImageHtml",
                data: postData,
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (resp) {
                    if (resp.d.length > 0) {
                        $("<%="#" + mediaMessage.ClientID%>").hide();
                        $get("<%=content.ClientID%>").innerHTML = resp.d;
                    } else {
                        $("<%="#" + mediaMessage.ClientID%>").show();
                        $("<%="#" + content.ClientID%>").html("");
                    }
                    $('.img-hover-thumbnail').tooltip({ html: true, placement: "auto", container: "#main" });
                },
                complete: function () {
                    HideLoadingTimer();
                },
                error: function (jqXHR, error, errorThrown) {
                    if (jqXHR.status) {
                        alert(jqXHR.responseText);
                    } else {
                        alert("Something went wrong");
                    }
                }
            });
        }

        var retrievingImages = false;
        function loadMore() {
            var yPos = $(document).scrollTop();
            if (!moreImages) return;
            for (i = (pageNo * pageSize) + 1; i < ((pageNo * pageSize) + pageSize) + 1; i++) {
                loadImage(i);
                if (i > $('.img-responsive').length) {
                    moreImages = false;
                    break;
                }
            }
            pageNo += 1;
        }

        function loadImage(imageNumber) {
            if ($("#imgTN" + imageNumber).attr("title") != "") {
                $("#imgTN" + imageNumber).attr("src", $("#imgTN" + imageNumber).attr("title"));
                $("#imgTN" + imageNumber).attr("title", "");
            }
        }

        function deleteImage(imageData) {
            var r = confirm("Are you sure you want to remove this file?");
            if (r == true) {
                var postData = JSON.stringify({ imageData: imageData })
                $.ajax({
                    type: "POST",
                    url: "Default.aspx/deleteImage",
                    data: postData,
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (resp) {
                        loadInitialHtml();
                    },
                    complete: function () {

                    },
                    error: function (jqXHR, error, errorThrown) {
                        if (jqXHR.status) {
                            alert(jqXHR.responseText);
                        } else {
                            alert("Something went wrong");
                        }
                    }
                });
            }
        }

        function deleteImagesBulk() {
            var chkItems = $(".mediaSearchItem :checked");
            if (chkItems == undefined || chkItems.length == 0) {
                alert("Error: Items must be selected before you can remove them.");
                return false;
            }
            var r = confirm("Are you sure you want to remove " + chkItems.length + " item(s)?");
            if (r == true) {
                ShowLoading("Removing " + chkItems.length + " item(s)", 0, this);
                var imageDataArray = [];
                chkItems.each(function () {
                    imageDataArray.push(this.value);
                });
                $.ajax({
                    type: "POST",
                    url: "Default.aspx/deleteImagesBulk",
                    data: JSON.stringify({ imageDataArray: imageDataArray }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (resp) {
                        if (resp.d) {
                            changeViewMode("ViewImages");
                        }
                    },
                    complete: function () {
                        HideLoadingTimer();
                    },
                    error: function (jqXHR, error, errorThrown) {
                        if (jqXHR.status) {
                            alert(jqXHR.responseText);
                        } else {
                            alert("Something went wrong");
                            return false;
                        }
                    }
                });
            }
        }

        function changeViewMode(modeName) {
            ShowLoading('Changing View', 0, this);
            viewMode = modeName;
            switch (viewMode) {
                case "ViewImages":
                    $("<%="#" + btnAddMedia.ClientID%>").show();
                    $("<%="#" + btnDeleteMultiple.ClientID%>").show();
                    $("<%="#" + btnDeleteMultipleExecute.ClientID%>").hide();
                    $("<%="#" + btnDeleteMultipleCancel.ClientID%>").hide();
                    break;
                case "ViewSelect":
                    $("<%="#" + btnAddMedia.ClientID%>").hide();
                    $("<%="#" + btnDeleteMultiple.ClientID%>").hide();
                    $("<%="#" + btnDeleteMultipleExecute.ClientID%>").show();
                    $("<%="#" + btnDeleteMultipleCancel.ClientID%>").show();
            }
            loadInitialHtml();
        }
    </script>
    <style>
        .tooltip-inner {
            max-width: 412px;
            width: 412px;
        }

        .tooltip.in {
            opacity: 1;
        }

        .img-hover-thumbnail + .tooltip > .tooltip-inner {
            background-color: #5484FF;
            color: #FFFFFF;
            border: 1px solid blue;
            padding: 5px;
            font-size: 20px;
        }
        /* Tooltip on top */
        .img-hover-thumbnail + .tooltip.top > .tooltip-arrow {
            border-top: 5px solid green;
        }
        /* Tooltip on bottom */
        .img-hover-thumbnail + .tooltip.bottom > .tooltip-arrow {
            border-bottom: 5px solid blue;
        }
        /* Tooltip on left */
        .img-hover-thumbnail + .tooltip.left > .tooltip-arrow {
            border-left: 5px solid red;
        }
        /* Tooltip on right */
        .img-hover-thumbnail + .tooltip.right > .tooltip-arrow {
            border-right: 5px solid black;
        }

        .tooltip.top > .tooltip-arrow {
            background-color: #FFFFFF;
        }
    </style>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
    <asp:Panel ID="pnlList" runat="server" Visible="true">
        <div class="pageToolbar">
            <asp:Label ID="lblThemeSelector" runat="server" Text="Theme:" CssClass="toolbarText" />
            &nbsp;
			<asp:DropDownList ID="ddlThemeSelector" runat="server" CssClass="toolbarText" AutoPostBack="True" OnSelectedIndexChanged="ddlThemeSelector_SelectedIndexChanged" Width="150px" OnChange="ShowLoading('Loading Media', 0, this);" />
            &nbsp;
			<asp:Label ID="lblMediaType" runat="server" Text="Type:" CssClass="toolbarText" />
            &nbsp;
			<asp:DropDownList ID="ddlMediaType" runat="server" CssClass="toolbarText" AutoPostBack="True" OnSelectedIndexChanged="ddlMediaType_SelectedIndexChanged" OnChange="ShowLoading('Loading Media', 0, this);">
            </asp:DropDownList>
            &nbsp;&nbsp;
			<asp:Button ID="btnAddMedia" runat="server" Visible="False" Text="Add Media" OnClick="btnAddMedia_Click" class="btn btn-lg normalButton" />
            &nbsp;&nbsp;
            <span id="spnDeleteItems" runat="server" visible="False">
                <asp:Button ID="btnDeleteMultiple" runat="server" Text="Delete Multiple" OnClientClick="changeViewMode('ViewSelect'); return false;" class="btn btn-lg normalButton" />
                &nbsp;&nbsp;
			    <asp:Button ID="btnDeleteMultipleExecute" runat="server" Text="Delete Selected" OnClientClick="deleteImagesBulk(); return false;" class="btn btn-lg normalButton" Style="display: none" />
                &nbsp;&nbsp;
			    <asp:Button ID="btnDeleteMultipleCancel" runat="server" Text="Cancel" OnClientClick="changeViewMode('ViewImages'); return false;" class="btn btn-lg normalButton" Style="display: none" />
                &nbsp;&nbsp;
            </span>
            <input type="text" id="search" placeholder="Type to search" />
            &nbsp;&nbsp;
            <asp:Button ID="btnTestThemeRefresh" runat="server" OnClick="btnThemeRefresh_Click" Text="Theme Refresh" />
        </div>
        <%----%>
        <div id="scrollingImages">
            <strong>
                <asp:Label ID="mediaMessage" runat="server" Style="display: none">No media is available.</asp:Label></strong>
            <div id="content" runat="server" style="margin-top: 20px;">
            </div>
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlAddMedia" runat="server" Visible="false">
        <div class="editorContainer" style="width: 590px;">
            <div class="editorTitle">
                <asp:Label CssClass="editorTitleText" ID="lblimage" runat="server" Text="Add Media"></asp:Label>
                <br />
            </div>
            <div class="editor">
                <br />
                <telerik:RadAsyncUpload runat="server" ID="imageUpload"
                    MaxFileSize="50000000"
                    OnFileUploaded="imageUpload_FileUploaded"
                    MultipleFileSelection="Automatic"
                    AutoAddFileInputs="true"
                    EnableInlineProgress="true" Width="390px"
                    InputSize="60"
                    Skin="NEXTEP" EnableEmbeddedSkins="False">
                </telerik:RadAsyncUpload>
                <br />
                <asp:Label CssClass="toolbarText" ID="Label1" runat="server" Text="Select 1 or more media files to upload. Press 'OK' to save."></asp:Label>
                <br />
                <asp:Label CssClass="toolbarText" ID="Label2" runat="server" Text="The following characters are not allowed in file names:"></asp:Label>
                <asp:Label CssClass="toolbarText" ID="Label3" runat="server" Font-Bold="true" Font-Names="Courier new" Text="\ < > # % { } | ^ ~ [ ] ` ’ ' ( )"></asp:Label>
            </div>
            <div class="editorfooter clearfix">
                <div class="fr">
                    <asp:Button runat="server" ID="btnSubmit" Text="OK" OnClick="btnSubmit_Click" OnClientClick="ShowLoading('Completing Media Upload', 0, this)" />
                    <asp:Button runat="server" ID="btnCancel" Text="Cancel" CommandArgument="cancel" OnClick="btnCancel_Click" />
                </div>
            </div>
        </div>
    </asp:Panel>

    <%-- Javascript for search --%>
    <script type="text/javascript">
        $('#search').keyup(function () {
            var rows = $(".mediaSearchItem");
            var searchText = $(this).val();
            if (searchText == "") {
                rows.each(function (rowIndex, row) {
                    $(row).show();
                });
            }
            else {
                rows.each(function (rowIndex, row) {
                    var fileName = $(".mfn", row);
                    if (fileName[0].title.toLowerCase().indexOf(searchText) >= 0) {
                        $(row).show();
                        loadImage(rowIndex + 1);
                    }
                    else {
                        $(row).hide();
                    }
                });
            }
        });
    </script>

</asp:Content>
