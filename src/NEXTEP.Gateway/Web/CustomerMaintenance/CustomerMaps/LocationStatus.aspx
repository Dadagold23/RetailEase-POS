<%@ Page Language="C#" AutoEventWireup="true" EnableTheming="False" StylesheetTheme="" Theme="" CodeBehind="LocationStatus.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.CustomerMaps.LocationStatus" %>

<html>
    <head>
        <title>Location Status</title>
    </head>
    <body>
        <asp:Repeater ID="rptLocation" runat="server" OnItemDataBound="rptLocation_ItemDataBound">
            <ItemTemplate>
                <div class="wrap accordionSection">
                    <div class="accordionHeader">
                        <div>
                            <div style="display: inline-block; width: 90%"><asp:Label ID="lblTitle2" runat="server" Text=""></asp:Label></div>
                            <div id="accordionDelete" style="display: inline-block; vertical-align: top; padding-top: 10px">
                                <img src="../../../Images/Delete.png" />
                            </div>
                        </div>
                    </div>
                    <div class="accordionContent">
                        <div>
                            <table class="table">
                                <thead>
                                    <tr>
                                        <th>Device</th>
                                        <th>Status</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    <asp:Repeater ID="rptTableBody" runat="server">
                                        <ItemTemplate>
                                            <tr>
                                                <td id="device" class="device" style="padding: 4px; font-size: .85em">
                                                    <%# Eval("DeviceName") %>
                                                    <span class="<%# Eval("DeviceNeedsAttentionCss") %>" data-toggle="tooltip" title="Device needs attention!"></span>
                                                    <span class="<%# Eval("DeviceHasNotesCss") %>" data-toggle="tooltip" title="Device has support notes"></span>
                                                </td>
                                                <td id="deviceStatus" class="device" style="padding: 4px; font-size: .85em">
                                                    <span class="controlPanel_status controlPanel_status_<%# Eval("StatusColor") %>"><%# Eval("StatusText") %></span>
                                                </td>
                                            </tr>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                </tbody>
                            </table>
                        </div>
                        <div>
                            <asp:HyperLink ID="hldash" runat="server" Text="View Dashboard"></asp:HyperLink>
                        </div>
                    </div>
                </div>
                </ItemTemplate>
        </asp:Repeater>
    </body>
</html>