<%@ Page Title="Multi-Revenue Center Setting" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="SystemSettingsMulti.aspx.cs" Inherits="NEXTEP.Gateway.Web.SystemManagement.SystemSettingsMulti" %>

<asp:Content ID="ContentHead" ContentPlaceHolderID="head" runat="server">
    <meta http-equiv="X-UA-Compatible" content="IE=edge,chrome=1" />
    <meta name="viewport" content="width=device-width" />
    <link href="./NSM/css/normalize.css" rel="stylesheet" type="text/css" />
    <link href="./NSM/css/MultiLocation.css" rel="stylesheet" type="text/css" />
    <link href="./NSM/css/toastr.css" rel="stylesheet" type="text/css" />
    <link href="//netdna.bootstrapcdn.com/font-awesome/4.0.3/css/font-awesome.css" rel="stylesheet" type="text/css" />
	<%--<link href="~/NSM/css/jquery.colorpicker.css" rel="stylesheet" />
	<%--<link href="~/NSM/css/anytime.5.0.5.css" rel="stylesheet" />--%>
</asp:Content>

<asp:Content ID="cphbody" ContentPlaceHolderID="cph" runat="server">

    <asp:UpdatePanel ID="UpdatePanelSettings" runat="server" UpdateMode="Conditional" >
        <ContentTemplate>
            <div class="content">
                <p>This allows a single System Setting change to be saved to multiple Revenue Centers for one Customer.</p>

                <table style="border-collapse: separate; border-spacing: 10px;">
                    <tr>
                        <td>
                            <div id="panelselectlabeldiv" style="float:right">
                                Select the area of System Settings to edit:
                            </div>
                        </td>
                        <td>
                            <select id="SettingsPanelSelect" name="SettingsPanelSelect" class="required" 
                                data-bind="value: SettingsPanelValue, options: ViewModelSelectArea.SettingPanels, optionsText: 'disp', optionsValue: 'val'" onchange="SettingsPanelSelected(this)" >
                            </select>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div id="settinglabeldiv" style="display: none; float:right">
                                Select the System Setting:
                            </div>
                        </td>
                        <td>
                            <div id="settingselectdiv" style="display: none">
                                <select id="SettingSelect" name="SettingSelect" class="required" required 
                                    data-bind="value: SystemSettingName, options: ViewModelSelectSetting.SystemSettings, optionsText: 'disp', optionsValue: 'val'" onchange="SettingSelected(this)">
                                </select>
                            </div>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div id="editlabeldiv" style="display: none; float:right">
                                Set it to:
                            </div>
                        </td>
                        <td>
                            <div id="editdivserver" style="display: inline" runat="server">
                                <div id="editdiv" style="display: none; vertical-align:middle">
                                    <input type="hidden" name="SettingValueHidden" id="SettingValueHidden">
                                    <div id="settinghtml" style="display: inline; vertical-align:middle">

                                    </div>&nbsp;&nbsp;
                                    <div class="control-group" id="tooltiphtml" style="display: inline; vertical-align:top">

                                    </div>
                                    <div id="settinghtmlhidden">

                                    </div>
                                </div>
                            </div>
                        </td>
                    </tr>
                </table>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdatePanel ID="UpdatePanelLocations" runat="server" updatemode="Always">
        <ContentTemplate>
            <div id="editsubmitdiv" style="display: none; position:absolute">
                <asp:Button ID="btnSubmitSetting" runat="server" OnClick="btnSubmitSetting_Click" OnClientClick="btnSubmitSetting_Click()" UseSubmitBehavior="false" Text="Submit" />
                <div>A list of Revenue Centers will appear to select from, showing current settings.<BR />No setting will be changed yet.</div>
                <input id="btnSubmitSettingname" name="btnSubmitSettingname" type="hidden" value="<%=btnSubmitSetting.ClientID%>" />
            </div>
            <input id="locationsdivname" name="locationsdivname" type="hidden" value="<%=locationsdiv.ClientID%>" />
            <div id="locationsdiv" runat="server" style="display: none">
                <div class="editorTitle">
			        <span id="locationsTitle" class="editorTitleText">Select Revenue Centers to apply this setting</span>
                </div>

                <input id="rgLocationsname" name="rgLocationsname" type="hidden" value="<%=rgLocations.ClientID%>" />
                <input id="chkAllname" name="chkAllname" runat="server" type="hidden" value="" />
                <input id="chkAllnameName" name="chkAllnameName" type="hidden" value="<%=chkAllname.ClientID%>" />

			    <telerik:RadGrid ID="rgLocations" runat="server" OnItemCreated="rgLocations_ItemCreated" >
				    <ClientSettings>
					    <Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="300px" />
                        <ClientEvents OnGridCreated="LocationsGridCreated" />
				    </ClientSettings>
				    <MasterTableView>
					    <Columns>
                            <telerik:GridTemplateColumn UniqueName="Select">
                                <HeaderTemplate>
                                    <asp:CheckBox ID="chkAll" runat="server" onclick="CheckAll(this)" />
                                </HeaderTemplate>
                                <ItemTemplate>
                                    <asp:CheckBox ID="chkSelect" runat="server" onclick="unCheckHeader(this)" />
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
						    <telerik:GridBoundColumn DataField="LocationNumber" HeaderText="Revenue Center"></telerik:GridBoundColumn>
						    <telerik:GridBoundColumn DataField="Name" HeaderText="Name"></telerik:GridBoundColumn>
						    <telerik:GridBoundColumn DataField="CityState" HeaderText="City / State"></telerik:GridBoundColumn>
						    <telerik:GridBoundColumn DataField="Theme" HeaderText="Theme"></telerik:GridBoundColumn>
						    <telerik:GridBoundColumn DataField="SettingValue" HeaderText="Current Setting" ItemStyle-CssClass="SettingValueClass"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn DataField="LocationId" Display="false"></telerik:GridBoundColumn>
					    </Columns>
				    </MasterTableView>
			    </telerik:RadGrid>

			    <div class="clearfix editorfooter">
				    <div id="buttonsDiv" style="display: none" class="fr">
			            <asp:CheckBox ID="chkPublish" runat="server" CssClass="dataText" Text="Save and Publish to Selected Revenue Centers" />
					    &nbsp; &nbsp;
					    <asp:Button type="submit" ID="btnSubmitLocations" runat="server" Text="Save" OnClick="SubmitLocations_Click" OnClientClick="var ret = confirm('Update setting at all selected Revenue Centers?'); if (ret) {SetHiddenValue(); ShowLoading('Updating selected Revenue Centers, Please Wait.', 0, this)} return ret;" class="normalButton" />
					    <%--<asp:Button type="submit" ID="Button1" runat="server" Text="Save" OnClick="SubmitLocations_Click" OnClientClick="var ret = confirm('Update setting at all selected Locations?'); return ret;" class="normalButton" />--%>
					    <%--<input type="submit" ID="btnSubmitLocations" Name="btnSubmitLocations" Value="Save" OnClick="SubmitLocations_Click" OnClientClick="ShowLoading('Updating selected Locations, Please Wait.', 0, this);" class="normalButton" />--%>
                        <%--<input type="submit" value="OK" onclick="ShowLoading('Publishing, Please Wait.', 0, this);WebForm_DoPostBackWithOptions(new WebForm_PostBackOptions(&quot;ctl00$cph$btnOK&quot;, &quot;&quot;, true, &quot;&quot;, &quot;&quot;, false, false))" id="ctl00_cph_btnOK" class="normalButton ">					        &nbsp;--%>
					    <asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" />
				    </div>
			    </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    <asp:UpdatePanel ID="UpdatePanelResults" runat="server" updatemode="Always">
        <ContentTemplate>
            <div id="locationsupdateddiv" runat="server" style="display: none">
                <div class="editorTitle">
			        <span id="locationsupdatedTitle" class="editorTitleText">System Setting Update Results</span>
                </div>

		        <telerik:RadGrid ID="rgLocationsUpdated" runat="server" >
			        <ClientSettings>
				        <Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="400px" />
                        <ClientEvents OnGridCreated="LocationsUpdatedGridCreated" />
			        </ClientSettings>
			        <MasterTableView>
				        <Columns>
					        <telerik:GridBoundColumn DataField="LocationNumber" HeaderText="Revenue Center"></telerik:GridBoundColumn>
					        <telerik:GridBoundColumn DataField="Name" HeaderText="Name"></telerik:GridBoundColumn>
					        <telerik:GridBoundColumn DataField="CityState" HeaderText="City / State"></telerik:GridBoundColumn>
					        <telerik:GridBoundColumn DataField="Theme" HeaderText="Theme"></telerik:GridBoundColumn>
					        <telerik:GridBoundColumn DataField="SettingValue" HeaderText="Setting" ItemStyle-CssClass="SettingValueClass"></telerik:GridBoundColumn>
					        <telerik:GridBoundColumn DataField="Result" HeaderText="Save Status"></telerik:GridBoundColumn>
				        </Columns>
			        </MasterTableView>
		        </telerik:RadGrid>

		        <div class="clearfix editorfooter">
			        <div class="fr">
			        </div>
		        </div>
            </div>
        </ContentTemplate>
    </asp:UpdatePanel>

    </asp:Content>

<asp:Content ID="cphafterbody" ContentPlaceHolderID="afterbody" runat="server">
    <script src="./NSM/js/Libs/spin.min.js" ></script>
    <%--<script src="./NSM/js/Libs/jquery-1.10.2.min.js"></script>--%>
    <script src="./NSM/js/Libs/jquery.validate.min.js" ></script>
    <script src="../../Scripts/knockout-3.1.0.js"></script>
    <script src="../../Scripts/knockout.mapping-latest.debug.js"></script>
    <script src="./NSM/js/Utilities.js" ></script>
    <script src="./NSM/js/Libs/sammy.js" ></script>
    <script src="./NSM/js/Libs/cookies.js" ></script>
    <script src="./NSM/js/Libs/bootstrap-tab.js" ></script>
    <script src="./NSM/js/Libs/bootstrap-tooltip.js" ></script>
    <%--<script src="./NSM/js/Libs/jquery.colorpicker.js" ></script>--%>

    <script src="./NSM/js/CommonData.js" ></script>
    <script src="./NSM/js/MultiLocationData.js" ></script>
    <script src="./NSM/js/ServerData.js" ></script>
    <%--<script src="./NSM/js/Server.js" ></script>--%>
    <script src="./NSM/js/LocationData.js" ></script>
    <%--<script src="./NSM/js/Location.js" ></script>--%>
    <%--<script src="./NSM/js/app.js" ></script>--%>
    <script src="./NSM/js/MultiLocation.js"></script>
</asp:Content>
