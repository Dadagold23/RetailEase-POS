<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="LocationAPIKey.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.LocationAPIKey" %>

<!DOCTYPE html>

<head runat="server">
    <title>API Key Locations</title>
</head>
<body>
    <form style="font-family:'Roboto', Arial, Sans-Serif; width:600px; height:600px;" id="form1" runat="server">
        <div>
            <script type="text/javascript">
                function CancelEdit()
                {
                    window.close();
                }

                function ConfirmRemoval() {
                    if (confirm("Are you sure you want to remove the Location from the list?")) {
                        return true;
                    }
                    return false;
                }
            </script>
            <asp:ScriptManager ID="ScriptManager1" runat="server" />
            <table width="100%">
                <tr>
                    <td>
                        <asp:Label ID="Label1" runat="server" Text="Select Revenue Center:"></asp:Label>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:DropDownList ID="ddlRevCenters" runat="server" Width="180px" AutoPostBack="true" DataTextField="Name" DataValueField="LocationId" OnSelectedIndexChanged="ddlRevCenters_SelectedIndexChanged">
                        </asp:DropDownList>
                    </td>
                    <td>
                        <asp:CheckBox ID="chkAllRVCs" runat="server" Text="All Locations?" AutoPostBack="false" OnCheckedChanged="chkAllRVCs_OnCheckChanged"></asp:CheckBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        <asp:Button ID="btnAddRC" runat="server" Text="Add Revenue Center(s)" OnClick="btnAddRC_Click"/>
                    </td>
                </tr>
                <tr>
                    <td colspan="2">
                        <telerik:RadGrid ID="rgLocationAPIKeys" runat="server" Width="100%" AutoGenerateColumns="true" Skin="NEXTEP" GridLines="Horizontal"
                            OnNeedDataSource="rgLocationAPIKeys_NeedDataSource"
                            OnItemCommand="rgLocationAPIKeys_ItemCommand"
                            OnPreRender="rgLocationAPIKeys_PreRender">
                            <MasterTableView ShowHeadersWhenNoRecords="false" ShowHeader="true" DataKeyNames="LocationId">
                                <Columns>
                                    <telerik:GridTemplateColumn HeaderStyle-ForeColor="White" HeaderText="Key ID" UniqueName="LicenseKeyId">
                                        <ItemTemplate>
                                            <asp:Label ID="lblLicenseKeyId" runat="server" Text='<%# Eval("LicenseKeyId") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridBoundColumn HeaderStyle-ForeColor="White" HeaderText="Location ID" DataField="LocationId" ReadOnly="true" Visible="true" />
                                    <telerik:GridTemplateColumn HeaderStyle-ForeColor="White" HeaderText="All Locs" UniqueName="AllLocations">
                                        <ItemTemplate>
                                            <asp:Label ID="lblAllLocations" runat="server" Text='<%# Eval("AllLocations") %>'></asp:Label>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn  HeaderStyle-ForeColor="White" HeaderText="Lock/Unlock" UniqueName="Locked" Visible="true">
                                        <ItemTemplate>
                                            <asp:Button ID="chkLocLockChange" CssClass="normalButton" runat="server" AutoPostBack="true" Text='<%# Eval("Locked").ToString().ToLower() == "true" ? "Unlock" : "Lock" %>' CommandName="UpdateLock" CommandArgument='<%# Eval("Locked")%>' />
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                    <telerik:GridTemplateColumn UniqueName="DeleteColumn">
                                        <ItemTemplate>
                                            <asp:ImageButton ID="btnRemoveLocationFromList" runat="server" CommandName="Delete" CommandArgument='<%# Eval("LocationId")%>' OnClientClick="return ConfirmRemoval();" CausesValidation="false" ForeColor="#1B3E91" ToolTip="Save" ImageUrl="~/Images/Delete.png" AlternateText="Delete"></asp:ImageButton>
                                        </ItemTemplate>
                                    </telerik:GridTemplateColumn>
                                </Columns>
                                <NoRecordsTemplate>
                                    <div>No Locations Have Been Selected</div> 
                                </NoRecordsTemplate>
                            </MasterTableView>

                        </telerik:RadGrid>
                    </td>
                </tr>
            </table>
            <br />
            <asp:Button ID="btnOK" runat="server" CssClass="normalButton" Text="OK" OnClientClick="CancelEdit(); return false;" />
            <asp:Label ID="lblGeneratedKey" runat="server" Text=""></asp:Label>
        </div>
    </form>
</body>
