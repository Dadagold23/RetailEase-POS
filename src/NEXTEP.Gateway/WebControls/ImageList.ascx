<%@ Control Language="C#" AutoEventWireup="True" CodeBehind="ImageList.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.ImageList" %>
<%@ Register Assembly="FlashControl" Namespace="Bewise.Web.UI.WebControls" TagPrefix="Bewise" %>
<link href="Css/mediaManagement.css" rel="stylesheet" type="text/css" />
<script type="text/javascript">
    ShowLoading('Loading Media', 0, this);
    $(window).load(function () {
        $("#loaderContainer").fadeOut("slow");;
    });
</script>


<div class="editorbody" id="mediaPreviewer">
    <asp:Panel ID="ListEmptyMessage" runat="server" Visible="True">
        <h3>No Media to display</h3>
    </asp:Panel>
    <br/>
    <div id="mediaList" class="row">
        <asp:Repeater ID="FileRepeater" runat="server" Visible="False" ClientIDMode="Predictable">
            <ItemTemplate>
                <div class="mediaSearchItem">
                    <div class="col-md-4">
                        <div class="col-md-10">
                            <asp:ImageButton ID="ImageDelete" runat="server" CausesValidation="false" OnCommand="ImageDelete_Command" CssClass="col-md-offset-11"
                                             AlternateText='Remove' CommandArgument='<%# Eval("ImageFileName") + "," + Eval("CurrentCompanyIdentifier")%>' OnClientClick="return confirm('Are you sure you want to remove this file?');" ImageUrl="~/Images/Delete.png">
                            </asp:ImageButton>
                            <a class="img-preview image-cropped thumbnail" href="#thumb" style="background-image: url('<%# Eval("ImageUrl") %>')">
                                link placeholder
                                <span style="text-align:center;vertical-align:middle;">
                                    <div class="img-preview image-preview-cropped" style="background-image: url('<%# Eval("ImagePreviewUrl") %>');<%# Eval("ImageStyle") %>"></div>
                                    <div id="videoPreviewer" style="<%# Eval("VideoStyle") %>">
                                        <video class="video" id="videoControl" width="320" height="240" controls runat="server" title='<%# Eval("VideoPreviewUrl") %>'>
                                            Your browser does not support the video tag.
                                        </video>
                                    </div>
                                    <div id="flashPreviewer" style="<%# Eval("FlashStyle") %>">
                                        <Bewise:FlashControl ID="FlashControl1" runat="server" Height="240px" Width="320px" MovieUrl='<%# Eval("FlashPreviewUrl") %>' UseExpressInstall="True" UseJavaScriptMethod="False" WMode="Transparent" XHTMLcompliant="True" Menu="true">
                                        </Bewise:FlashControl>
                                    </div>
                                </span>
                            </a>
                        </div>
                        <div class="col-md-10 col-md-offset-1" style="width:500px;">
                            <h4><%# Eval("ImageFileName") %></h4>
                            <br/>
                       </div>
                    </div>
                </div>
            </ItemTemplate>
        </asp:Repeater>
    </div>
</div>