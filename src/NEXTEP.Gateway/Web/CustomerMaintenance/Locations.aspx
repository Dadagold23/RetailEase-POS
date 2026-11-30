<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Locations.aspx.cs"
    Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.Locations" Title="Revenue Centers" EnableEventValidation="false" %>

<%@ Register Src="../../WebControls/UpdateLocationGroupPopUp.ascx" TagName="UpdateLocationGroupPopUp" TagPrefix="uc3" %>
<%@ Register Src="../../WebControls/AddNewLocationGroupPopUp.ascx" TagName="AddNewLocationGroupPopUp" TagPrefix="uc1" %>
<%@ Register Src="../../WebControls/PreviewLocationGroupLocationsPopUp.ascx" TagName="PreviewLocationGroupLocationsPopUp" TagPrefix="uc2" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../../WebControls/LocationSupportLevel.ascx" TagName="LocationSupportLevel" TagPrefix="uc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>


<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <script type='text/javascript' src='https://www.bing.com/api/maps/mapcontrol'></script>
    <script type="text/javascript">

        _resizeGrid = '<%= dgLocations.ClientID %>';
        _resizeGridOffset = 50;

        var pinid = 0;

        var map = null;
        var locLayer = null;
        var streetviewMap = null;

        $(window).load(function () {
            SetCustomSupport();
            loadMaps();
        });

        function setFees(sender, eventArgs) {

            var oneTimeFee = $find("txtOneTimeFee");
            var oneTimeDiscount = $find("txtOneTimeDiscount");
            var annualFee = $find("txtAnnualFee");
            var annualDiscount = $find("txtAnnualDiscount");

            var oneTimeSub = $("#lblOneTimeSubtotal");
            var annualSub = $("#lblAnnualSubtotal");

            try {
                var ot = (oneTimeFee.get_value() - oneTimeDiscount.get_value()).toLocaleString();
                var an = (annualFee.get_value() - annualDiscount.get_value()).toLocaleString();

                oneTimeSub.html("$" + ot);
                annualSub.html("$" + an);


            } catch (e) {
                oneTimeSub.html("$0");
                annualSub.html("$0");
            }
        }

        function setInvoiceCommision(sender, eventArgs) {

            var amount = $find("txtAmount");
            var percent = $find("txtCommissionPercent");
            var commission = $("#lblCommissionAmount");

            try {
                var ot = (amount.get_value() * percent.get_value() / 100.0).toLocaleString();
                commission.html("$" + ot);
            } catch (e) {
                commission.html("$0.00");
            }
        }

        function ShowPopup(controlid) {

            alert(controlid);
        }

        function AttributeNameSelected(sender, ev) {
            try {
                var extValue = $find('extValue');
                extValue.set_contextKey(ev.get_text());
                extValue.get_element().value = '';
            } catch (e) {
                window.console && console.log(e.Message);
            }
        }

        function AttributeValueFocus(txt) {
            try {
                var extName = $find('extName');
                var extValue = $find('extValue');
                extValue.set_contextKey(extName.get_element().value);
            } catch (e) {
                window.console && console.log(e.Message);
            }
        }


        function SetDiv() {
            try {
                var divActive = $('#<%= divActive.ClientID %>');
                var divServiceHold = $('#<%= divServiceHold.ClientID %>');
                var divSubSupportHold = $('#<%= divSubSupportHold.ClientID %>');
                var divSubArchive = $('#<%= divSubArchive.ClientID %>');
                var divPurSupportHold = $('#<%= divPurSupportHold.ClientID %>');
                var divPurArchive = $('#<%= divPurArchive.ClientID %>');
                var divFutureArchive = $('#<%= divFutureArchive.ClientID %>');
                var cbxFutureArchive = $('#trFutureArchiveEmails');

                divActive.hide();
                divServiceHold.hide();
                divSubSupportHold.hide();
                divSubArchive.hide();
                divPurSupportHold.hide();
                divPurArchive.hide();
                divFutureArchive.hide();
                cbxFutureArchive.hide();

                var ddlSoftwareLicense = $('#<%= ddlSoftwareLicense.ClientID %>');
	          var ddlSupportState = $('#<%= ddlSupportState.ClientID %>');

                var lic = ddlSoftwareLicense.val();
                var state = ddlSupportState.val();
                if (state == "Active") {
                    divActive.show();
                }
                else if (state == "ServiceHold") {
                    divServiceHold.show();
                }
                else if (state == "SupportHold") {
                    if (lic == "Subscription") {
                        divSubSupportHold.show();
                    }
                    else {
                        divPurSupportHold.show();
                    }
                }
                else if(state == "FutureArchive") {
                    divFutureArchive.show();
                    cbxFutureArchive.show();
                    var overrideState = '<%=FutureArchiveEmailOverride%>';
                    var stateChange = 'FutureArchive' !== '<%= ddlSupportState.SelectedValue%>'
                    if(stateChange)
                    {
                        if(overrideState.toLowerCase() === 'true') {
                            cbxFutureArchive.find('input').prop('checked', true);
                        }
                    }
                }
                else {
                    if (lic == "Subscription") {
                        divSubArchive.show();
                    }
                    else {
                        divPurArchive.show();
                    }
                }

                var grdSOW = $telerik.findControl(document.forms[0], "grdSOW");

                if (lic == "Subscription") {
                    grdSOW.get_masterTableView().showColumn(6);
                }
                else {
                    grdSOW.get_masterTableView().hideColumn(6);
                }
            }
            catch (e) {
                window.console && console.log(e.Message);
            }
        }

        function SetCustomSupport() {
            try {
                var tdCSH = $('#<%= tdCSH.ClientID %>');
              var ddlLocSupport = $('#<%= ddlLocSupport.ClientID %>');

              tdCSH.hide();
              var level = ddlLocSupport.val();
              if (level == "Custom") {
                  tdCSH.show();
              }
          }
          catch (e) {
              window.console && console.log(e.Message);
          }
      }

        function ThemeChanged(args) {
            try {
                var previousValue = $(args).attr('previous');
                var selectedValue = args.options[args.selectedIndex].value;

                if (previousValue != '' && (previousValue != selectedValue)) {
                    var labelThemeChanged = document.getElementById("<%= divLabelThemeChanged.ClientID %>");
                    labelThemeChanged.style.visibility = 'visible';
                }
                else {
                    labelThemeChanged.style.visibility = 'hidden';
                }
            }
            catch (e) {
                window.console && console.log(e.Message);
            }
        }

        function loadMaps() {
            if ($("#myMap").length && $("#myStreetViewMap").length) {
                map = new Microsoft.Maps.Map('#myMap', {
                    credentials: _mapKey,
                    center: new Microsoft.Maps.Location(40, -95),
                    mapTypeId: Microsoft.Maps.MapTypeId.aerial,
                    zoom: 16,
                });

                streetviewMap = new Microsoft.Maps.Map('#myStreetViewMap', {
                    credentials: _mapKey,
                    zoom: 18,
                    center: new Microsoft.Maps.Location(40, -95),
                    mapTypeId: Microsoft.Maps.MapTypeId.road
                });

                locLayer = new Microsoft.Maps.Layer();

                loadPins();

                map.layers.insert(locLayer);
            }
        }

        function loadPins() {
            var lon = 0;
            var lat = 0;
            var name = "";

            if ($("#<%= txtLocLat.ClientID %>").length && $("#<%= txtLocLon.ClientID %>").length) {
                lat = $("#<%= txtLocLat.ClientID %>").val();
                lon = $("#<%= txtLocLon.ClientID %>").val();
            }

            if ($("#<%= txtLocIdentifier.ClientID %>").length)
            {
                name = $("#<%= txtLocIdentifier.ClientID %>").val();
            }

            var pin = new Microsoft.Maps.Pushpin(new Microsoft.Maps.Location(lat, lon), {});

            locLayer.add(pin);

            var options = map.getOptions();
            var streetOptions = streetviewMap.getOptions();

            // Set the zoom level of the map
            options.center = new Microsoft.Maps.Location(lat, lon);
            streetOptions.center = new Microsoft.Maps.Location(lat, lon);

            map.setView(options);
            streetviewMap.setView(options);

            var bounds = new Microsoft.Maps.LocationRect(new Microsoft.Maps.Location(lat, lon), 0.01, 0.01);

            Microsoft.Maps.Map.getClosestPanorama(bounds, function (panoramaInfo) {
                streetviewMap.setView({
                    mapTypeId: Microsoft.Maps.MapTypeId.streetside,
                    streetsideOptions: {
                        panoramaInfo: panoramaInfo,
                        locationToLookAt: new Microsoft.Maps.Location(lat, lon),
                        //showCurrentAddress: false,
                        showProblemReporting: false,
                        showExitButton: false,
                        disablePanoramaNavigation: true,
                        //showHeadingCompass: false,
                        showZoomButtons: false,
                        overviewMapMode: Microsoft.Maps.OverviewMapMode.hidden,
                        onErrorLoading: function () { $("#myStreetViewMap").hide(); }
                    }
                });
            }, function () {
                $("#myStreetViewMap").hide();
            });
        }

        $(document).ready(function () {
            SetDiv();
        });
    </script>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">

    <asp:Panel ID="pnlList" runat="server" Visible="false" DefaultButton="btnSearch">

        <div class="pageToolbar" id="searchCriteria">
            <asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:" />
            &nbsp;
				<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />
            &nbsp;
				<asp:Label ID="Label26" runat="server" CssClass="toolbarText" Text="Filter:" />
            &nbsp;
				<asp:DropDownList ID="ddlSearchFilter" runat="server">
                    <asp:ListItem Text="All Available"></asp:ListItem>
                    <asp:ListItem Text="Service Hold Only"></asp:ListItem>
                    <asp:ListItem Text="Support Hold Only"></asp:ListItem>
                    <asp:ListItem Text="Future Archive Only"></asp:ListItem>
                    <asp:ListItem Text="Archived Only"></asp:ListItem>
                </asp:DropDownList>
            &nbsp;
				<asp:Button ID="btnSearch" runat="server" Text="Search"
                    OnClick="btnSearch_Click" />
            <input id="HiddenBox" type="text" style="visibility: hidden; width: 1px" />
        </div>

        <asp:SqlDataSource ID="LocationsDataSource" runat="server" SelectCommand="SELECT [LocationId], [CompanyId], [Name], [LocationIdentifier], [City], [State], [Phone], [IsApproved], IsServiceHold, IsSupportHold, IsFutureArchive FROM [Locations] WHERE CompanyId = @CompanyId ORDER BY [Name]"
            OnSelecting="LocationsDataSource_Selecting">
            <SelectParameters>
                <asp:SessionParameter SessionField="CustomerMaintenance_CompanyId" DbType="String" Name="CompanyId" DefaultValue="" />
            </SelectParameters>
        </asp:SqlDataSource>

        <telerik:RadGrid ID="dgLocations" runat="server" DataSourceID="LocationsDataSource" AllowSorting="true"
            OnItemCommand="dgLocations_RowCommand" OnItemDataBound="OnRowDataBound">
            <ClientSettings>
                <Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="500px" />
                <ClientEvents OnGridCreated="SetGridSize" />
            </ClientSettings>
            <MasterTableView NoMasterRecordsText="No Revenue Centers Found!" DataKeyNames="LocationId">
                <Columns>
                    <telerik:GridTemplateColumn ShowSortIcon="true" HeaderText="Name" SortExpression="Name">
                        <ItemTemplate>
                            <asp:LinkButton CommandName="EditLocation" CausesValidation="False" CommandArgument='<%# Eval("LocationId") %>' Width="200px" runat="server" Text='<%# Eval("Name") %>'></asp:LinkButton>
                            <br />
                            <uc1:LocationSupportLevel ID="lsl" runat="server" IsGrid="True" LocationId='<%# Eval("LocationId").ToString() %>'></uc1:LocationSupportLevel>
                        </ItemTemplate>
                        <ItemStyle Width="300px" VerticalAlign="Middle" />
                        <HeaderStyle Width="300px" />
                    </telerik:GridTemplateColumn>

                    <telerik:GridBoundColumn DataField="LocationIdentifier" HeaderText="Revenue Center Id" SortExpression="LocationIdentifier">
                        <ItemStyle HorizontalAlign="Center" Width="100px" />
                        <HeaderStyle HorizontalAlign="Center" Width="100px" />
                    </telerik:GridBoundColumn>

                    <telerik:GridBoundColumn DataField="City" HeaderText="City" SortExpression="City">
                        <ItemStyle Width="100px" />
                        <HeaderStyle Width="100px" />
                    </telerik:GridBoundColumn>

                    <telerik:GridBoundColumn DataField="State" HeaderText="State" SortExpression="State">
                        <ItemStyle Width="100px" />
                        <HeaderStyle Width="100px" />
                    </telerik:GridBoundColumn>

                    <telerik:GridBoundColumn DataField="Phone" HeaderText="Phone" SortExpression="Phone" UniqueName="PHONE">
                        <ItemStyle Width="120px" />
                        <HeaderStyle Width="120px" />
                    </telerik:GridBoundColumn>
                </Columns>
            </MasterTableView>
        </telerik:RadGrid>

        <div class="editorfooter">
            <asp:Button ID="btnAddLocation" runat="server" Text="Add New Revenue Center" OnClick="btnAddLocation_Click" />
        </div>
    </asp:Panel>

    <asp:Panel ID="pnlEdit" runat="server" Visible="false">
        <div class="row">
            <div class="col-md-12 btn-group">
                <asp:Button ID="btnLocation" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="REVENUE CENTER"
                    OnClick="btnLocation_Click" />

                <asp:Button ID="btnSales" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="SALES"
                    OnClick="btnSales_Click" />

                <asp:Button ID="btnSupport" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="SUPPORT"
                    OnClick="btnSupport_Click" />

                <asp:Button ID="btnLocationGroups" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="GROUPS"
                    OnClick="btnLocationGroups_Click" />

                <asp:Button ID="btnLocationEventAlerts" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="EVENTS"
                    OnClick="btnLocationEventAlerts_Click" />

                <asp:Button ID="btnOrderDelivery" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="ONLINE"
                    OnClick="btnOrderDelivery_Click" />

                <asp:Button ID="btnAttributes" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="ATTRIBUTES"
                    OnClick="btnAttributes_Click" />

                <asp:Button ID="btnUsers" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="USERS"
                    OnClick="btnUsers_Click" />

                <asp:Button ID="btnLocationMaster" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="REVENUE CENTER SHARING"
                    OnClick="btnLocationMaster_Click" />

                <asp:Button ID="btnUpdates" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="UPDATES"
                    OnClick="btnUpdates_Click" />
            </div>
        </div>
        <div class="row">

            <div class="col-md-12">
                <div class="editorContainer" style="padding: 3px">
                    <div class="editorTitle">
                        <asp:Label ID="lblTitle" runat="server" Text="Revenue Center Title" CssClass="editorTitleText"></asp:Label>
                    </div>
                    <div>
                        <asp:Label ID="lblError" runat="server" CssClass="dataText Red" Text="&nbsp;"></asp:Label>
                    </div>

                    <div class="editor">

                        <asp:Panel ID="tabLocation" runat="server">
                            <div class="col-md-12">
                                <div class="col-md-9">
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblLocName" runat="server" Text="Name" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <asp:TextBox ID="txtLocName" runat="server" CssClass="dataText" MaxLength="50"
                                                    Width="200px"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvLocationName" runat="server" ControlToValidate="txtLocName"
                                                    CssClass="labelText" Display="None" ErrorMessage="Revenue Center Name is Required. Please enter a unique Revenue Center Name."></asp:RequiredFieldValidator>
                                                <cc1:ValidatorCalloutExtender ID="vceLocationName" runat="server" TargetControlID="rfvLocationName">
                                                </cc1:ValidatorCalloutExtender>
                                            </td>
                                            <td>
                                                <asp:Label ID="Label6" runat="server" Text="Description" CssClass="labelText"></asp:Label></td>
                                            <td colspan="2" rowspan="3">
                                                <asp:TextBox ID="txtLocDescription" runat="server" TextMode="MultiLine" Height="70px" Width="200px" Text="" CssClass="dataText"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblLocIdentifier" runat="server" Text="Revenue Center Id" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <asp:TextBox ID="txtLocIdentifier" runat="server" CssClass="dataText" MaxLength="8"
                                                    Width="200px"></asp:TextBox>
                                                <asp:RequiredFieldValidator ID="rfvLocationIdentifier" runat="server" ControlToValidate="txtLocIdentifier"
                                                    CssClass="labelText" Display="None" ErrorMessage="id is required and must be 8 characters. Enter a unique id."></asp:RequiredFieldValidator>
                                                <asp:RegularExpressionValidator ID="reloc" runat="server"
                                                    ControlToValidate="txtLocIdentifier" CssClass="labelText" Display="None" ErrorMessage="id is required and must be 8 characters. Only upper case letters or numbers are allowed."
                                                    ValidationExpression="^[A-Z0-9]{8}$"></asp:RegularExpressionValidator>
                                                <cc1:ValidatorCalloutExtender ID="vceLocationIdentifier" runat="server" TargetControlID="rfvLocationIdentifier">
                                                </cc1:ValidatorCalloutExtender>
                                                <cc1:ValidatorCalloutExtender ID="vceLocationIdentifier2" runat="server" TargetControlID="reloc">
                                                </cc1:ValidatorCalloutExtender>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label14" runat="server" Text="QuickBooks Id" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td colspan="2">
                                                <asp:TextBox ID="txtQuickBooksId" runat="server" CssClass="dataText" MaxLength="128"
                                                    Width="200px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblLocTheme" runat="server" Text="Customer Theme" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td colspan="5">
                                                <asp:DropDownList ID="ddlLocTheme" AutoPostBack="true" OnSelectedIndexChanged="ddlLocTheme_SelectedIndexChanged" runat="server" CssClass="dataText" DataSourceID="dsThemes" Width="200px"
                                                    DataTextField="ThemeName" DataValueField="ThemeId" onChange="javascript:ThemeChanged(this)">
                                                </asp:DropDownList>
                                                <asp:RequiredFieldValidator ID="rfvLocationTheme" runat="server" ControlToValidate="ddlLocTheme"
                                                    CssClass="labelText" Display="None" ErrorMessage="Theme is Required. Please select a theme."></asp:RequiredFieldValidator>
                                                <cc1:ValidatorCalloutExtender ID="vceLocationTheme" runat="server" TargetControlID="rfvLocationTheme">
                                                </cc1:ValidatorCalloutExtender>
                                                <asp:SqlDataSource ID="dsThemes" runat="server" SelectCommand="SELECT DISTINCT * FROM [Themes] Order By ThemeName ASC"></asp:SqlDataSource>
                                                <div id="divLabelThemeChanged" runat="server" style="visibility: hidden; display: inline;">
                                                    <asp:Label ID="LabelThemeChanged" runat="server" Text="* When changing Theme, consider changing Revenue Center Sharing to match *" CssClass="labelPagerText" Style="padding-left: 10px;"></asp:Label>
                                                </div>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblProductTheme" runat="server" Text="Product Theme" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:Label ID="productThemeLabel" runat="server" CssClass="labelText"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="Label9" runat="server" Text="Franchise" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td colspan="5">
                                                <asp:CheckBox ID="chkLocFranchise" runat="server" Checked="false" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="white-space: nowrap">
                                                <asp:Label ID="lblLocAddressLine1" runat="server" Text="Address Line 1" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td colspan="5">
                                                <asp:TextBox ID="txtLocAddressLine1" runat="server" CssClass="dataText" MaxLength="100"
                                                    Width="100%"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblLocAddressLine2" runat="server" Text="Address Line 2" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td colspan="5">
                                                <asp:TextBox ID="txtLocAddressLine2" runat="server" CssClass="dataText" MaxLength="100"
                                                    Width="100%"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblLocCity" runat="server" Text="City" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtLocCity" runat="server" CssClass="dataText" MaxLength="50"
                                                    Columns="25"></asp:TextBox></td>
                                            <td>
                                                <asp:Label ID="lblLocState" runat="server" Text="State/Province" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlLocStateProvince" runat="server" DataSourceID="StateProvinceDataSource" 
                                                    CssClass="labelText" DataTextField="Description" DataValueField="Abbreviation">
                                                </asp:DropDownList>
                                                <asp:SqlDataSource ID="StateProvinceDataSource" runat="server" SelectCommand="SELECT [Abbreviation], [Description], [Sequence], [CountryId] FROM [StateProvince] WHERE [CountryId] = @CountryIdParam ORDER BY [Sequence]">
                                                    <SelectParameters>
                                                        <asp:ControlParameter Name="CountryIdParam" ControlID="ddlLocCountry" PropertyName="SelectedValue" />
                                                    </SelectParameters>
                                                </asp:SqlDataSource>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblLocCountry" runat="server" Text="Country" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlLocCountry" AutoPostBack="true" runat="server" DataSourceID="CountryDataSource"
                                                    CssClass="labelText" DataTextField="Name" DataValueField="CountryId">
                                                </asp:DropDownList>
                                                <asp:SqlDataSource ID="CountryDataSource" runat="server" SelectCommand="SELECT [CountryId], [Name] FROM [Country] ORDER BY [Name]"></asp:SqlDataSource> 
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblLocPostalCode" runat="server" Text="Postal Code" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtLocPostalCode" runat="server" CssClass="dataText" MaxLength="10"
                                                    Columns="10"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="Label4" runat="server" Text="Lat" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtLocLat" runat="server" CssClass="dataText" MaxLength="20" onKeyPress="NumericOnly();"
                                                    Columns="15"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="Label10" runat="server" Text="Lon" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtLocLon" runat="server" onKeyPress="NumericOnly();" CssClass="dataText" MaxLength="20"
                                                    Columns="15"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="vertical-align: top">
                                                <asp:Label ID="lblGuestInfo" runat="server" Text="Location Details" CssClass="labelText" ToolTip="Enter text to show in the mobile app for the revenue center. A token {ADDRESS} is supported. When used it will be replaced with the full address."></asp:Label></td>
                                            <td colspan="5">
                                                <asp:TextBox ID="txtLocGuestInformation" TextMode="MultiLine" runat="server" Height="100%" Width="100%" Text="" CssClass="dataText"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td style="vertical-align: top">
                                                <asp:Label ID="Label11" runat="server" Text="Directions" CssClass="labelText"></asp:Label></td>
                                            <td colspan="5">
                                                <asp:TextBox ID="txtLocDirections" runat="server" TextMode="MultiLine" Height="100%" Width="100%" Text="" CssClass="dataText"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblLocPhone" runat="server" Text="Phone" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td style="white-space: nowrap">
                                                <asp:TextBox ID="txtLocPhoneAreaCode" runat="server" CssClass="dataText" MaxLength="3" Columns="25" Width="30px"></asp:TextBox>
                                                <asp:TextBox ID="txtLocPhonePrefix" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="30px"></asp:TextBox>
                                                <asp:TextBox ID="txtLocPhoneNumber" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="35px"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblLocationFax" runat="server" Text="Fax" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td style="white-space: nowrap">
                                                <asp:TextBox ID="txtLocFaxAreaCode" runat="server" CssClass="dataText" MaxLength="3" Columns="3" Width="30px"></asp:TextBox>
                                                <asp:TextBox ID="txtLocFaxPrefix" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="30px"></asp:TextBox>
                                                <asp:TextBox ID="txtLocFaxNumber" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="35px"></asp:TextBox>
                                            </td>
                                            <td>
                                                <asp:Label ID="lblLocFax2" runat="server" Text="Fax 2" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td style="white-space: nowrap">
                                                <asp:TextBox ID="txtLocFax2AreaCode" runat="server" CssClass="dataText" MaxLength="25" Columns="3" Width="30px"></asp:TextBox>
                                                <asp:TextBox ID="txtLocFax2Prefix" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="30px"></asp:TextBox>
                                                <asp:TextBox ID="txtLocFax2Number" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="35px"></asp:TextBox>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="vertical-align: top">
                                                <asp:Label ID="Label15" runat="server" Text="Email" CssClass="labelText"></asp:Label></td>
                                            <td colspan="5">
                                                <asp:TextBox ID="txtLocEmail" runat="server" Width="100%" Text="" CssClass="dataText"></asp:TextBox></td>
                                        </tr>
                                        <tr>
                                            <td>
                                                <asp:Label ID="lblLocGMTOffset" runat="server" Text="Time Zone" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlTimeZone" runat="server" CssClass="labelText">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td style="white-space: nowrap">
                                                <asp:Label ID="Label18" runat="server" Text="Preview Mode:" CssClass="labelText"></asp:Label>
                                            </td>
                                            <td>
                                                <asp:CheckBox ID="chkPreviewMode" runat="server" Checked="false" />
                                            </td>
                                            <td colspan="2" style="text-align: right"></td>
                                            <td colspan="2" style="text-align: left"></td>
                                        </tr>
                                    </table>
                                </div>
                               <div class="col-md-3">
                                    <div style="height: 250px; padding-top: 5px">
                                        <div id='myMap' style="position: relative; width: 100%; height: 100%"></div>
                                    </div>
                                    <br />
                                    <div style="height: 250px">
                                        <div id='myStreetViewMap' style="position: relative; width: 100%; height: 100%"></div>
                                    </div>
                                    <br />
                                </div>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="tabOrderDelivery" runat="server" Width="100%">
                            <table>
                                <tr>
                                    <td style="white-space: nowrap">
                                        <asp:Label ID="Label5" runat="server" Text="Enable Online Ordering:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:CheckBox ID="chkEnableOrderDelivery" runat="server" Checked="true" />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 121px">
                                        <asp:Label ID="lblStart" runat="server" Text="Start Time:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td style="width: 269px">
                                        <asp:DropDownList ID="ddStartTime" runat="server" CssClass="dataText" AutoPostBack="True" OnSelectedIndexChanged="ddStartTime_SelectedIndexChanged">
                                            <asp:ListItem Selected="True" Value="0">Time of Order</asp:ListItem>
                                            <asp:ListItem Value="1">Time of Fulfillment</asp:ListItem>
                                            <asp:ListItem Value="2">Time of Day</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:DropDownList ID="ddTimeOfDay" runat="server" CssClass="dataText" Visible="False">
                                        </asp:DropDownList>
                                        <asp:Label ID="lblPrepTime" runat="server" CssClass="dataText" Text="Prep Time (mins):"
                                            Visible="False" Height="22px"></asp:Label>
                                        <asp:TextBox ID="txtPrepTime" runat="server" Width="30px" CssClass="dataText" Visible="False" MaxLength="4"></asp:TextBox>
                                        <asp:RangeValidator ID="rngPrepTime" runat="server" ControlToValidate="txtPrepTime"
                                            Display="None" Enabled="False" ErrorMessage="Prep Time must between 0 and 1000."
                                            MaximumValue="1000" MinimumValue="0" Type="Integer"></asp:RangeValidator>
                                        <cc1:ValidatorCalloutExtender ID="vcePrepTime" runat="server" TargetControlID="rngPrepTime">
                                        </cc1:ValidatorCalloutExtender>
                                        <asp:RequiredFieldValidator ID="rfvPrepTime" runat="server" ControlToValidate="txtPrepTime"
                                            CssClass="labelText" Display="None" ErrorMessage="Prep Time is Required."></asp:RequiredFieldValidator><cc1:ValidatorCalloutExtender ID="vcePrepTimeRequired" runat="server" TargetControlID="rfvPrepTime" Enabled="True">
                                            </cc1:ValidatorCalloutExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 121px">
                                        <asp:Label ID="lblMethod1" runat="server" Text="Delivery Method 1:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td style="width: 269px">
                                        <asp:DropDownList ID="ddMethod1" runat="server" CssClass="dataText" OnSelectedIndexChanged="ddMethod1_SelectedIndexChanged" AutoPostBack="True">
                                            <asp:ListItem Value="1">DirectFax</asp:ListItem>
                                            <asp:ListItem Value="2">DirectPrint</asp:ListItem>
                                            <asp:ListItem Value="3">DirectPOS</asp:ListItem>
                                        </asp:DropDownList></td>
                                </tr>
                                <tr>
                                    <td style="width: 121px">
                                        <asp:Label ID="lblMethod1Timeout" runat="server" Text="Method 1 Timeout:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td style="width: 269px">
                                        <asp:DropDownList ID="ddMethod1Timeout" runat="server" CssClass="dataText">
                                        </asp:DropDownList>
                                        <asp:Label ID="Label1" runat="server" CssClass="dataText" EnableViewState="False"
                                            Height="22px" Text="minutes"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td style="width: 121px">
                                        <asp:Label ID="lblMethod2" runat="server" Text="Delivery Method 2:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td style="width: 269px">
                                        <asp:DropDownList ID="ddMethod2" runat="server" CssClass="dataText" OnSelectedIndexChanged="ddMethod2_SelectedIndexChanged" AutoPostBack="True">
                                            <asp:ListItem Value="1">DirectFax</asp:ListItem>
                                            <asp:ListItem Value="4">SMS</asp:ListItem>
                                        </asp:DropDownList>
                                        <asp:Label ID="lblSMSNumber" runat="server" CssClass="dataText" EnableViewState="False"
                                            Height="22px" Text="Number:" Visible="False"></asp:Label>
                                        <asp:TextBox ID="txtLocationSMSAreaCode" runat="server" CssClass="dataText" Visible="False" Width="30px" MaxLength="3"></asp:TextBox>
                                        <asp:TextBox ID="txtLocationSMSPrefix" runat="server" CssClass="dataText" MaxLength="3" Visible="False" Width="30px"></asp:TextBox>
                                        <asp:TextBox ID="txtLocationSMSNumber" runat="server" CssClass="dataText" MaxLength="4" Visible="False" Width="35px"></asp:TextBox>
                                        <asp:RequiredFieldValidator ID="rfvSMSNumber" runat="server"
                                            ControlToValidate="txtLocationSMSNumber" CssClass="labelText" Display="None" ErrorMessage="SMS Number is Required."></asp:RequiredFieldValidator><cc1:ValidatorCalloutExtender ID="vceSMSNumber" runat="server" TargetControlID="rfvSMSNumber" Enabled="True">
                                            </cc1:ValidatorCalloutExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="width: 121px; height: 26px;">
                                        <asp:Label ID="lblMethod2Timeout" runat="server" Text="Method 2 Timeout:" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td align="left" style="width: 269px">
                                        <asp:DropDownList ID="ddMethod2Timeout" runat="server" CssClass="dataText">
                                        </asp:DropDownList>
                                        <asp:Label ID="Label2" runat="server" CssClass="dataText" EnableViewState="False"
                                            Height="22px" Text="minutes"></asp:Label></td>
                                </tr>
                                <tr>
                                    <td colspan='2'>
                                        <asp:CheckBox ID="chkEveryOrder" runat="server" CssClass="labelText" Text="Email every order to" AutoPostBack="True" Height="25px" OnCheckedChanged="chkEveryOrder_CheckedChanged" />
                                        <asp:TextBox ID="txtEveryOrder" runat="server" Width="248px" CssClass="dataText"></asp:TextBox><asp:RequiredFieldValidator
                                            ID="rfvEveryOrder" runat="server" ControlToValidate="txtEveryOrder" CssClass="labelText"
                                            Display="None" Enabled="False" ErrorMessage="Email address is Required."></asp:RequiredFieldValidator><cc1:ValidatorCalloutExtender ID="vceEveryEmeil" runat="server" TargetControlID="rfvEveryOrder" Enabled="True">
                                            </cc1:ValidatorCalloutExtender>
                                    </td>

                                </tr>
                                <tr>
                                    <td colspan='2'>
                                        <asp:CheckBox ID="chkFailure" runat="server" CssClass="labelText" Text="Email failures to" Height="25px" />
                                        <asp:TextBox ID="txtFailureEmail" runat="server" Width="248px" CssClass="dataText"></asp:TextBox></td>

                                </tr>
                            </table>
                        </asp:Panel>

                        <asp:Panel ID="tabLocationGroups" runat="server" Width="100%">
                            <asp:SqlDataSource ID="LocationGroupsDataSource" runat="server" SelectCommand="SELECT LocationGroupId, LocationGroupName, LocationGroupDescription FROM LocationGroups where CompanyId = @companyid ORDER BY LocationGroupName" ConflictDetection="CompareAllValues">
                                <SelectParameters>
                                    <asp:SessionParameter SessionField="CustomerMaintenance_CompanyId" DbType="String" Name="companyid" DefaultValue="" />
                                </SelectParameters>
                            </asp:SqlDataSource>

                            <table style="width: 100%">
                                <tr class="editorTitle">
                                    <td>
                                        <asp:Label ID="Label30" runat="server" Text="Revenue Center Groups" CssClass="editorTitleText"></asp:Label>
                                    </td>
                                </tr>
                                <tr style="visible: '<%# !IsReadOnly %>'">
                                    <td>&nbsp;
											<asp:Label ID="Label32" runat="server" Text="Name:"></asp:Label>
                                        &nbsp;
											<asp:TextBox ID="NewGroupName" runat="server" MaxLength="50"></asp:TextBox>
                                        &nbsp;
											<asp:Label ID="Label31" runat="server" Text="Description:"></asp:Label>
                                        &nbsp;
											<asp:TextBox ID="NewGroupDescription" runat="server" Width="200px" MaxLength="300"></asp:TextBox>
                                        &nbsp;
											<asp:Button ID="btnAddGroup" runat="server" OnClick="btnAddGroup_Click" Text="New Group" />
                                        <br />
                                        <asp:Button ID="btnUpdateGroup" runat="server" CommandArgument="" CommandName="Update" OnCommand="btnGroup_Command" Visible="false" Text="Update Group" />
                                        &nbsp;
											<asp:Button ID="btnCancelGroupEdit" runat="server" CommandName="Cancel" OnCommand="btnGroup_Command" Visible="false" Text="Cancel Edit" />

                                    </td>
                                </tr>
                            </table>
                            <telerik:RadGrid ID="dgLocationGroups2" runat="server"
                                AllowAutomaticUpdates="true"
                                DataSourceID="LocationGroupsDataSource" OnItemCommand="dgLocationGroups2_ItemCommand"
                                OnItemDataBound="dgLocationGroups2_ItemDataBound">
                                <ClientSettings>
                                    <Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="400px" />
                                </ClientSettings>
                                <MasterTableView DataKeyNames="LocationGroupId">
                                    <Columns>
                                        <telerik:GridBoundColumn UniqueName="LocationGroupId" DataField="LocationGroupId" Visible="false" HeaderText="Group Id" ReadOnly="true"></telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn UniqueName="LocationGroupName" DataField="LocationGroupName" Visible="false" HeaderText="Group Name"></telerik:GridBoundColumn>

                                        <telerik:GridTemplateColumn>
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkSelected" Enabled='<%# !IsReadOnly %>' runat="server" AutoPostBack="True" OnCheckedChanged="chkSelected_CheckedChanged" />
                                            </ItemTemplate>
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderText="Name" SortExpression="LocationGroupName">
                                            <ItemTemplate>
                                                <uc2:PreviewLocationGroupLocationsPopUp ID="PreviewLocationGroupLocationsPopUp1" runat="server" Visible="true"></uc2:PreviewLocationGroupLocationsPopUp>
                                            </ItemTemplate>
                                            <ItemStyle VerticalAlign="Middle" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridBoundColumn UniqueName="LocationGroupDescription" DataField="LocationGroupDescription" HeaderText="Description" SortExpression="LocationGroupDescription" />

                                        <telerik:GridTemplateColumn>
                                            <ItemTemplate>
                                                <asp:LinkButton Visible='<%# !IsReadOnly %>' ID="EditGrouplnk" runat="server" CausesValidation="false" CommandName="EditLocationGroup"
                                                    Text="Edit" CommandArgument='<%# Eval("LocationGroupId") %>'></asp:LinkButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Right" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn>
                                            <ItemTemplate>
                                                <asp:ImageButton Visible='<%# !IsReadOnly %>' ID="lnkDelete" runat="server" CausesValidation="false" CommandName="DeleteLocationGroup"
                                                    AlternateText="Delete" OnClientClick='return confirm("Are you sure you want to delete this revenue center group?");'
                                                    CommandArgument='<%# Eval("LocationGroupId") %>' OnCommand="lnkDelete_Command" ImageUrl="~/Images/delete.png"></asp:ImageButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Right" />
                                        </telerik:GridTemplateColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </asp:Panel>

                        <asp:Panel ID="tabLocationEventAlerts" runat="server">

                            <table style="width: 100%">
                                <tr class="editorTitle">
                                    <td>
                                        <asp:Label ID="Label33" runat="server" Text="Revenue Center Events" CssClass="editorTitleText"></asp:Label>
                                    </td>
                                </tr>
                            </table>

                            <telerik:RadGrid ID="dgEvents2" runat="server" OnItemDataBound="dgEvents2_ItemDataBound">
                                <ClientSettings>
                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="400px" />
                                </ClientSettings>
                                <MasterTableView>
                                    <Columns>
                                        <telerik:GridBoundColumn DataField="Description" HeaderText="Event">
                                            <HeaderStyle Width="300px" />
                                            <ItemStyle Width="300px" />
                                        </telerik:GridBoundColumn>

                                        <telerik:GridTemplateColumn HeaderText="Enable/Disable Alerts">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkEnabled" runat="server" OnCheckedChanged="chkEventEnabled_CheckedChanged" AutoPostBack="true" />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" />
                                            <HeaderStyle HorizontalAlign="Center" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn>
                                            <ItemTemplate>
                                                <asp:Button ID="btnSetup" runat="server" Text="Setup Alerts" CausesValidation="False" CommandName='<%# Eval("Description") %>' CommandArgument='<%# Eval("EventId") %>' UseSubmitBehavior="False" OnClick="btnSetupEvent_Click"></asp:Button>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Right" />
                                        </telerik:GridTemplateColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>

                            <div class="editorfooter clearfix">
                                <div class="fr">
                                    <asp:Button ID="MigrateUsersBtn" runat="server" Text="Migrate Users" OnClick="MigrateUsersBtn_Click"></asp:Button>
                                </div>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="tabMigrateUsers" runat="server">
                            <table>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblMigrateFromUser" runat="server">From User:</asp:Label></td>
                                    <td>
                                        <asp:DropDownList ID="ddlMigrateFromUser" runat="server"></asp:DropDownList></td>
                                    <td>
                                        <asp:Label ID="lblMigrateToUser" runat="server">To User:</asp:Label></td>
                                    <td>
                                        <asp:DropDownList ID="ddlMigrateToUser" runat="server"></asp:DropDownList></td>
                                </tr>
                            </table>

                            <div class="editorfooter clearfix">
                                <div class="fr" id="Div2" runat="server">
                                    <asp:Button ID="SaveMigration" runat="server" Text="Migrate Users" OnClick="SaveMigrationBtn_Click"></asp:Button>
                                    <asp:Button ID="CancelMigration" runat="server" Text="Cancel" OnClick="CancelMigrationBtn_Click"></asp:Button>
                                </div>
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="tabLocationEventAlertsEdit" runat="server">

                            <telerik:RadGrid ID="dgEventAlertLevels2" runat="server" OnItemCommand="dgEventAlertLevels2_ItemCommand" OnItemDataBound="dgEventAlertLevels2_ItemDataBound">
                                <ClientSettings>
                                    <Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="400px" />
                                </ClientSettings>
                                <MasterTableView NoMasterRecordsText="No Events Alert Levels Found!" DataKeyNames="LocationEventAlertLevelId">
                                    <Columns>
                                        <telerik:GridTemplateColumn HeaderText="Enabled">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="chkEnabled" runat="server" Checked='<%# bool.Parse(Eval("IsEnabled").ToString()) %>' />
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="75" />
                                            <HeaderStyle Width="75" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderText="Delivery">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlDelivery" runat="server">
                                                    <asp:ListItem Value="0" Text="Email"></asp:ListItem>
                                                    <asp:ListItem Value="1" Text="SMS"></asp:ListItem>
                                                </asp:DropDownList>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" Width="100" />
                                            <ItemStyle Width="100" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderText="User">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlUser" runat="server"></asp:DropDownList>
                                                <asp:Label ID="lblNextep" runat="server" Text="NEXTEP Support" Font-Bold="true"></asp:Label>
                                            </ItemTemplate>
                                            <ItemStyle Width="200" />
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn HeaderText="Minutes">
                                            <ItemTemplate>
                                                <asp:DropDownList ID="ddlTime" runat="server" Width="90"></asp:DropDownList>
                                            </ItemTemplate>
                                            <HeaderStyle HorizontalAlign="Left" />
                                        </telerik:GridTemplateColumn>

                                        <telerik:GridTemplateColumn>
                                            <ItemTemplate>
                                                <asp:ImageButton ImageUrl="~/Images/delete.png" Visible='<%# !IsReadOnly %>' ID="lnkDelete" runat="server" CausesValidation="false" CommandName="Delete" AlternateText="Delete" OnClientClick='return confirm("Are you sure you want to delete this alert level?");' CommandArgument='<%# Eval("LocationEventAlertLevelId") %>'></asp:ImageButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Center" Width="100" />
                                            <HeaderStyle Width="75" />
                                        </telerik:GridTemplateColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>

                            <table width="100%">
                                <tr>
                                    <td align="left">
                                        <asp:Button ID="btnAddAlertLevel" runat="server"
                                            Text="Add Alert Level" UseSubmitBehavior="False"
                                            OnClick="btnAddAlertLevel_Click" />
                                    </td>
                                    <td align="right">
                                        <asp:Button ID="chkLocationEventsOK" runat="server" Text="OK" UseSubmitBehavior="False" OnClick="chkLocationEventsOK_Click" />
                                        <asp:Button ID="chkLocationEventCancel" runat="server" Text="Cancel" UseSubmitBehavior="False" OnClick="chkLocationEventCancel_Click" />&nbsp;
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>

                        <asp:Panel ID="tabAttributes" runat="server">
                            <table style="width: 100%">
                                <tr class="editorTitle">
                                    <td>
                                        <asp:Label ID="Label3" runat="server" Text="Revenue Center Attributes" CssClass="editorTitleText"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;
											<asp:Label ID="Label7" runat="server" Text="Name:" CssClass="labelText" />
                                        &nbsp;
											<asp:TextBox ID="txtAttributeNAme" runat="server" CssClass="dataText" MaxLength="32" Rows="1" Columns="25"></asp:TextBox>
                                        &nbsp;
											<asp:Label ID="Label8" runat="server" Text="Value:" CssClass="labelText" />
                                        &nbsp;
											<asp:TextBox ID="txtAttributeValue" onFocus="javascript:AttributeValueFocus(this);" runat="server" CssClass="dataText" MaxLength="32" Rows="1" Columns="25"></asp:TextBox>
                                        &nbsp;
											<asp:Button ID="btnAddAttribute" runat="server" Text="Add Attribute" Width="100px" OnClick="btnAddAttribute_Click" />



                                        <cc1:AutoCompleteExtender ID="extName" runat="server" BehaviorID="extName"
                                            ServicePath="CustomerMaintService.asmx" ServiceMethod="GetCompanyAttributeNames"
                                            TargetControlID="txtAttributeNAme"
                                            CompletionSetCount="100" MinimumPrefixLength="0"
                                            CompletionInterval="150"
                                            CompletionListCssClass="autoListContainer"
                                            CompletionListItemCssClass="autoList"
                                            CompletionListHighlightedItemCssClass="autoListSelected"
                                            FirstRowSelected="True" OnClientItemSelected="AttributeNameSelected" UseContextKey="false" ContextKey="false">
                                        </cc1:AutoCompleteExtender>

                                        <cc1:AutoCompleteExtender ID="extValue" runat="server" BehaviorID="extValue"
                                            ServicePath="CustomerMaintService.asmx" ServiceMethod="GetCompanyAttributeValues"
                                            TargetControlID="txtAttributeValue"
                                            CompletionSetCount="100" MinimumPrefixLength="0"
                                            CompletionInterval="150"
                                            CompletionListCssClass="autoListContainer"
                                            CompletionListItemCssClass="autoList"
                                            CompletionListHighlightedItemCssClass="autoListSelected"
                                            FirstRowSelected="True" UseContextKey="true" ContextKey="">
                                        </cc1:AutoCompleteExtender>
                                    </td>
                                </tr>
                            </table>
                            <telerik:RadGrid ID="dgAttributes2" runat="server" OnItemCommand="dgAttributes2_ItemCommand">
                                <ClientSettings>
                                    <Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="500px" SaveScrollPosition="true" />
                                </ClientSettings>
                                <MasterTableView DataKeyNames="Name">
                                    <Columns>
                                        <telerik:GridBoundColumn UniqueName="Name" DataField="Name" HeaderText="Name">
                                        </telerik:GridBoundColumn>

                                        <telerik:GridBoundColumn DataField="Value" HeaderText="Value">
                                        </telerik:GridBoundColumn>

                                        <telerik:GridTemplateColumn>
                                            <ItemTemplate>
                                                <asp:ImageButton ID="lnkAttributeDelete" runat="server" CausesValidation="false" CommandName="DeleteAttribute" ForeColor="#1B3E91"
                                                    AlternateText='Remove' CommandArgument='<%# Eval("Name")%>' ImageUrl="~/Images/Delete.png"></asp:ImageButton>
                                            </ItemTemplate>
                                            <ItemStyle HorizontalAlign="Right" Width="50px" />
                                        </telerik:GridTemplateColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                        </asp:Panel>

                        <asp:Panel ID="tabUsers" runat="server" Visible="false">
                            <telerik:RadGrid ID="grdUsers" runat="server" OnNeedDataSource="grdUsers_NeedDataSource" OnItemDataBound="grdUsers_OnItemDataBound"
                                OnDetailTableDataBind="grdUsers_DetailTableDataBind">
                                <ClientSettings>
                                    <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
                                    <ClientEvents OnGridCreated="SetGridSize" />
                                </ClientSettings>
                                <MasterTableView AutoGenerateColumns="False" DataKeyNames="UserId" TableLayout="Fixed" ClientDataKeyNames="UserId" NoMasterRecordsText="No Users Found!">
                                    <DetailTables>
                                        <telerik:GridTableView DataKeyNames="LocationGroupId" NoDetailRecordsText="No Revenue Center Groups Assigned">
                                            <Columns>
                                                <telerik:GridBoundColumn DataField="LocationGroupId" Visible="false" />
                                                <telerik:GridBoundColumn HeaderText="Revenue Center Group" DataField="LocationGroupName">
                                                    <HeaderStyle HorizontalAlign="Left" />
                                                    <ItemStyle HorizontalAlign="Left" />
                                                </telerik:GridBoundColumn>
                                                <telerik:GridBoundColumn HeaderText="Group Description" DataField="LocationGroupDescription">
                                                    <HeaderStyle HorizontalAlign="Left" />
                                                    <ItemStyle HorizontalAlign="Left" />
                                                </telerik:GridBoundColumn>
                                            </Columns>
                                        </telerik:GridTableView>
                                    </DetailTables>
                                    <SortExpressions>
                                        <telerik:GridSortExpression FieldName="LastName" SortOrder="Ascending" />
                                    </SortExpressions>
                                    <Columns>
                                        <telerik:GridBoundColumn HeaderText="Last Name" DataField="LastName">
                                            <HeaderStyle Width="100px" HorizontalAlign="Left" />
                                            <ItemStyle Width="100px" HorizontalAlign="Left" />
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn HeaderText="First Name" DataField="FirstName">
                                            <HeaderStyle Width="100px" HorizontalAlign="Left" />
                                            <ItemStyle Width="100px" HorizontalAlign="Left" />
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn DataField="InLocationGroup" Visible="false">
                                        </telerik:GridBoundColumn>
                                        <telerik:GridBoundColumn HeaderText="User Name/Email" DataField="UserName">
                                            <HeaderStyle Width="200px" HorizontalAlign="Left" />
                                            <ItemStyle Width="200px" HorizontalAlign="Left" />
                                        </telerik:GridBoundColumn>
                                        <telerik:GridTemplateColumn HeaderText="Remove From Revenue Center">
                                            <ItemTemplate>
                                                <asp:ImageButton ID="btnRemoveFromLocation" runat="server" ImageUrl="~/Images/delete.png" Height="16px" Width="16px" OnClick="RemoveFromLocation" ToolTip="Remove user from Revenue Center" CommandArgument='<%# Eval("UserId")%>' />
                                            </ItemTemplate>
                                            <HeaderStyle Width="75px" HorizontalAlign="Center" />
                                            <ItemStyle Width="75px" HorizontalAlign="Center" />
                                        </telerik:GridTemplateColumn>
                                    </Columns>
                                </MasterTableView>
                            </telerik:RadGrid>
                            <div class="editorfooter">
                                <asp:Button ID="btnAddUser" runat="server" Visible="false" Text="Add User to Revenue Center" />
                            </div>
                        </asp:Panel>

                        <asp:Panel ID="tabSupport" runat="server">
                            <table style="width: 100%">
                                <tr>
                                    <td style="vertical-align: top; width: 200px">
                                        <table style="width: 100%">
                                            <tr>
                                                <td style="text-align: left">
                                                    <asp:Label ID="Label28" runat="server" Text="Support Details" CssClass="labelText" Font-Bold="true"></asp:Label>
                                                </td>
                                                <td></td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label12" runat="server" Text="Support Level" CssClass="labelText"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlLocSupport" runat="server" CssClass="dataText" Width="100px" onChange="javascript:SetCustomSupport()">
                                                        <asp:ListItem Text="Gold" Value="Gold"></asp:ListItem>
                                                        <asp:ListItem Text="Platinum" Value="Platinum" Selected="True"></asp:ListItem>
                                                        <asp:ListItem Text="Diamond" Value="Diamond"></asp:ListItem>
                                                        <asp:ListItem Text="Custom" Value="Custom"></asp:ListItem>
                                                        <asp:ListItem Text="CBORD" Value="CBORD"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="white-space: nowrap">
                                                    <asp:Label ID="Label19" runat="server" Text="Software License" CssClass="labelText"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlSoftwareLicense" runat="server" Width="100px" onChange="javascript:SetDiv()">
                                                        <asp:ListItem Text="Subscription" Value="Subscription"></asp:ListItem>
                                                        <asp:ListItem Text="Purchase" Value="Purchase"></asp:ListItem>
                                                        <asp:ListItem Text="Demo (Purchase with no fees)" Value="Demo"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>

                                            </tr>
                                            <tr>
                                                <td style="width: 150px">
                                                    <asp:Label ID="Label13" runat="server" Text="Support Status" CssClass="labelText"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlSupportState" runat="server" Width="100px" onChange="javascript:SetDiv()">
                                                        <asp:ListItem Text="Active" Value="Active"></asp:ListItem>
                                                        <asp:ListItem Text="Service Hold" Value="ServiceHold"></asp:ListItem>
                                                        <asp:ListItem Text="Support Hold" Value="SupportHold"></asp:ListItem>
                                                        <asp:ListItem Text="Future Archive" Value="FutureArchive"></asp:ListItem>
                                                        <asp:ListItem Text="Archive" Value="Archive"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="white-space: nowrap">
                                                    <asp:Label ID="Label25" runat="server" Text="Grace Period" CssClass="labelText"></asp:Label>
                                                </td>
                                                <td>
                                                    <telerik:RadNumericTextBox ID="txtGracePeriod" runat="server" Type="Number" NumberFormat-DecimalDigits="0"
                                                        NumberFormat-KeepTrailingZerosOnFocus="false" MinValue="0" MaxValue="9999999"
                                                        EnableEmbeddedSkins="false" Skin="NEXTEP" MaxLength="8" Width="100px">
                                                    </telerik:RadNumericTextBox>
                                                </td>
                                            </tr>
                                            <tr id="trFutureArchiveEmails">
                                                <td style="white-space: nowrap">
                                                    <asp:Label ID="Label17" runat="server" Text="Disable Future Archive Emails" CssClass="labelText"></asp:Label>
                                                </td>
                                                <td>
                                                    <asp:CheckBox ID="chxFutureArchive" runat="server" />
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                    <td>&nbsp;</td>
                                    <td style="vertical-align: top; text-align: left; width: 575px">
                                        <table style="width: 100%; height: 100%">
                                            <tr>
                                                <td style="text-align: left">
                                                    <asp:Label ID="Label29" runat="server" Text="Notes" CssClass="labelText" Font-Bold="true"></asp:Label>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td style="padding-bottom: 10px">
                                                    <asp:TextBox ID="txtSupportNotes" runat="server" TextMode="MultiLine" Height="85px" Width="515px" Text="" CssClass="dataText"></asp:TextBox>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" style="padding: 5px 5px 5px 5px; margin-top: 20px; border: 1px solid #DDDDDD">
                                        <div id="divActive" runat="server" style="display: none; width: 100%" class="labelText">
                                            Revenue Center is active in mynextep.
                                            <br />
                                            On save, the local software will receive a message indicating this Revenue Center is active and supported.
                                        </div>
                                        <div id="divSubSupportHold" runat="server" style="display: none; width: 100%" class="labelText">
                                            <b>Disables the software on save!</b>
                                            <br />
                                            On save, a "go offline" message will be sent to the local software.<br />
                                            No services will be provided to this Revenue Center.
                                        </div>
                                        <div id="divSubArchive" runat="server" style="display: none; width: 100%" class="labelText">
                                            <b>Disables the software on save!</b>
                                            <br />
                                            On save, a "go offline" message will be sent to the local software.<br />
                                            None of this company's users will be able to access this Revenue Center in mynextep<br />
                                            This Revenue Center will no longer show up for NEX users anywhere other than in Customer Maintenance
                                        </div>
                                        <div id="divServiceHold" runat="server" style="display: none; width: 100%" class="labelText">
                                            The software will not be affected.<br />
                                            No services will be provided to this Revenue Center.
                                        </div>
                                        <div id="divPurSupportHold" runat="server" style="display: none; width: 100%" class="labelText">
                                            The software will not be affected.<br />
                                            None of this company's users will be able to access this Revenue Center in mynextep.
                                        </div>
                                        <div id="divPurArchive" runat="server" style="display: none; width: 100%" class="labelText">
                                            The software will not be affected.<br />
                                            None of this company's users will be able to access this Revenue Center in mynextep<br />
                                            This Revenue Center will no longer show up for NEX users anywhere other than in Customer Maintenance
                                        </div>
                                        <div id="divFutureArchive" runat="server" style="display: none; width: 100%" class="labelText">
                                            The software will not be affected immediately.<br />
                                            On save, this Revenue Center will be scheduled to get archived on the Software Expiration date.
                                        </div>
                                    </td>
                                </tr>
                                <tr id="tdCSH" runat="server" style="display: none;">
                                    <td colspan="3" style="text-align: left; padding-top: 10px">
                                        <asp:Label ID="Label16" runat="server" Text="Days and Time Available:" CssClass="labelText" Font-Bold="true"></asp:Label>
                                        <table>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblMonday" runat="server" CssClass="labelText" Text="Monday:" Width="100px" /></td>
                                                <td>
                                                    <div id="rowMonStartTime" runat="server">
                                                        <asp:Label ID="lblMonStartTime" runat="server" CssClass="labelText" Text="Start Time:" Width="60px" />
                                                        <asp:DropDownList ID="ddlMonStartTime" runat="server" CssClass="dataText"
                                                            Height="24px" Width="115px">
                                                        </asp:DropDownList>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div id="rowMonEndTime" runat="server" style="padding-left: 25px">
                                                        <asp:Label ID="lblMonEndTime" runat="server" CssClass="labelText" Text="End Time:" Width="55px" />
                                                        <asp:DropDownList ID="ddlMonEndTime" runat="server" CssClass="dataText"
                                                            Height="24px" Width="115px">
                                                        </asp:DropDownList>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblTuesday" runat="server" CssClass="labelText" Text="Tuesday:" Width="100px" /></td>
                                                <td>
                                                    <div id="rowTuesStartTime" runat="server">
                                                        <asp:Label ID="lblTuesStartTime" runat="server" CssClass="labelText" Text="Start Time:" Width="60px" />
                                                        <asp:DropDownList ID="ddlTuesStartTime" runat="server" CssClass="dataText"
                                                            Height="24px" Width="115px">
                                                        </asp:DropDownList>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div id="rowTuesEndTime" runat="server" style="padding-left: 25px">
                                                        <asp:Label ID="lblTuesEndTime" runat="server" CssClass="labelText" Text="End Time:" Width="55px" />
                                                        <asp:DropDownList ID="ddlTuesEndTime" runat="server" CssClass="dataText"
                                                            Height="24px" Width="115px">
                                                        </asp:DropDownList>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblWednesday" runat="server" CssClass="labelText" Text="Wednesday:" Width="100px" /></td>
                                                <td>
                                                    <div id="rowWedStartTime" runat="server">
                                                        <asp:Label ID="lblWedStartTime" runat="server" CssClass="labelText" Text="Start Time:" Width="60px" />
                                                        <asp:DropDownList ID="ddlWedStartTime" runat="server" CssClass="dataText"
                                                            Height="24px" Width="115px">
                                                        </asp:DropDownList>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div id="rowWedEndTime" runat="server" style="padding-left: 25px">
                                                        <asp:Label ID="lblWedEndTime" runat="server" CssClass="labelText" Text="End Time:" Width="55px" />
                                                        <asp:DropDownList ID="ddlWedEndTime" runat="server" CssClass="dataText"
                                                            Height="24px" Width="115px">
                                                        </asp:DropDownList>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblThursday" runat="server" CssClass="labelText" Text="Thursday:" Width="100px" /></td>
                                                <td>
                                                    <div id="rowThurStartTime" runat="server">
                                                        <asp:Label ID="lblThurStartTime" runat="server" CssClass="labelText" Text="Start Time:" Width="60px" />
                                                        <asp:DropDownList ID="ddlThurStartTime" runat="server" CssClass="dataText"
                                                            Height="24px" Width="115px">
                                                        </asp:DropDownList>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div id="rowThurEndTime" runat="server" style="padding-left: 25px">
                                                        <asp:Label ID="lblThurEndTime" runat="server" CssClass="labelText" Text="End Time:" Width="55px" />
                                                        <asp:DropDownList ID="ddlThurEndTime" runat="server" CssClass="dataText"
                                                            Height="24px" Width="115px">
                                                        </asp:DropDownList>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblFriday" runat="server" CssClass="labelText" Text="Friday:" Width="100px" /></td>
                                                <td>
                                                    <div id="rowFriStartTime" runat="server">
                                                        <asp:Label ID="lblFriStartTime" runat="server" CssClass="labelText" Text="Start Time:" Width="60px" />
                                                        <asp:DropDownList ID="ddlFriStartTime" runat="server" CssClass="dataText"
                                                            Height="24px" Width="115px">
                                                        </asp:DropDownList>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div id="rowFriEndTime" runat="server" style="padding-left: 25px">
                                                        <asp:Label ID="lblFriEndTime" runat="server" CssClass="labelText" Text="End Time:" Width="55px" />
                                                        <asp:DropDownList ID="ddlFriEndTime" runat="server" CssClass="dataText"
                                                            Height="24px" Width="115px">
                                                        </asp:DropDownList>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblSaturday" runat="server" CssClass="labelText" Text="Saturday:" Width="100px" /></td>
                                                <td>
                                                    <div id="rowSatStartTime" runat="server">
                                                        <asp:Label ID="lblSatStartTime" runat="server" CssClass="labelText" Text="Start Time:" Width="60px" />
                                                        <asp:DropDownList ID="ddlSatStartTime" runat="server" CssClass="dataText"
                                                            Height="24px" Width="115px">
                                                        </asp:DropDownList>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div id="rowSatEndTime" runat="server" style="padding-left: 25px">
                                                        <asp:Label ID="lblSatEndTime" runat="server" CssClass="labelText" Text="End Time:" Width="55px" />
                                                        <asp:DropDownList ID="ddlSatEndTime" runat="server" CssClass="dataText"
                                                            Height="24px" Width="115px">
                                                        </asp:DropDownList>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblSunday" runat="server" CssClass="labelText" Text="Sunday:" Width="100px" /></td>
                                                <td>
                                                    <div id="rowSunStartTime" runat="server">
                                                        <asp:Label ID="lblSunStartTime" runat="server" CssClass="labelText" Text="Start Time:" Width="60px" />
                                                        <asp:DropDownList ID="ddlSunStartTime" runat="server" CssClass="dataText"
                                                            Height="24px" Width="115px">
                                                        </asp:DropDownList>
                                                    </div>
                                                </td>
                                                <td>
                                                    <div id="rowSunEndTime" runat="server" style="padding-left: 25px">
                                                        <asp:Label ID="lblSunEndTime" runat="server" CssClass="labelText" Text="End Time:" Width="55px" />
                                                        <asp:DropDownList ID="ddlSunEndTime" runat="server" CssClass="dataText"
                                                            Height="24px" Width="115px">
                                                        </asp:DropDownList>
                                                    </div>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="3">
                                                    <asp:LinkButton ID="lbDelete" runat="server" OnClick="lbDelete_Click" Text="Clear all hours" ToolTip="Click to remove current custom support hours"
                                                        OnClientClick="return confirm('Delete these custom support hours?')"></asp:LinkButton>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3" style="text-align: left; padding-top: 10px">
                                        <asp:Label ID="Label21" runat="server" Text="Statements of Work" CssClass="labelText" Font-Bold="true"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3">
                                        <telerik:RadGrid ID="grdSOW" runat="server"
                                            Width="100%" AllowPaging="true" AllowSorting="false"
                                            OnNeedDataSource="grdSOW_NeedDataSource"
                                            OnDeleteCommand="grdSOW_DeleteCommand"
                                            OnInsertCommand="grdSOW_InsertCommand"
                                            OnUpdateCommand="grdSOW_UpdateCommand"
                                            OnCancelCommand="grdSOW_CancelCommand"
                                            OnItemCreated="grdSOW_ItemCreated"
                                            OnItemDeleted="grdSOW_ItemDeleted"
                                            OnItemDataBound="grdSOW_ItemDataBound"
                                            PageSize="100"
                                            GridLines="Horizontal"
                                            EnableEmbeddedSkins="false"
                                            AllowFilteringByColumn="false"
                                            Skin="NEXTEP" OnItemCommand="grdSOW_ItemCommand"
                                            ShowFooter="true"
                                            AllowMultiRowEdit="false">

                                            <MasterTableView CommandItemDisplay="Bottom" CommandItemSettings-ShowAddNewRecordButton="true"
                                                AutoGenerateColumns="false" DataKeyNames="StatementOfWork" BorderStyle="None"
                                                InsertItemPageIndexAction="ShowItemOnLastPage" EditMode="EditForms"
                                                InsertItemDisplay="Bottom"
                                                Enabled="<%# (CurrentUser.GetRights(NEXTEP.Gateway.Common.Enumerations.Permissions.CustomerMaintenance_LocationServiceAgreement) == NEXTEP.Gateway.Common.Enumerations.PermissionRights.Full) %>">
                                                <Columns>

                                                    <telerik:GridTemplateColumn HeaderText="SOW" SortExpression="SOW" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkEditSOW" CommandName="Edit" CausesValidation="False" CommandArgument='<%# Eval("StatementOfWork") %>' Width="120px" runat="server" Text='<%# Eval("StatementOfWork") %>'></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            Total
                                                        </FooterTemplate>
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridTemplateColumn HeaderText="Renew" SortExpression="Renew" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkRenewSOW" CommandName="RenewSOW" CausesValidation="False" CommandArgument='<%# Eval("StatementOfWork") %>' Width="120px" runat="server" Text="Renew"></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            Total
                                                        </FooterTemplate>
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridTemplateColumn HeaderText="Effective Date" SortExpression="DeliveryDate"
                                                        HeaderStyle-Width="68px"
                                                        ItemStyle-Width="68px"
                                                        ItemStyle-HorizontalAlign="Left">
                                                        <ItemTemplate>
                                                            <%# (DataBinder.Eval(Container.DataItem, "DeliveryDate") == DBNull.Value) ? string.Empty : ((DateTime)DataBinder.Eval(Container.DataItem, "DeliveryDate")).ToString("MM/dd/yyyy") %>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridTemplateColumn HeaderText="Software Expiration" SortExpression="SoftwareExpirationDate" HeaderStyle-Width="68px" ItemStyle-Width="68px" ItemStyle-HorizontalAlign="Left">
                                                        <ItemTemplate>
                                                            <%# (DataBinder.Eval(Container.DataItem, "SoftwareExpirationDate") == DBNull.Value) ? string.Empty : ((DateTime)DataBinder.Eval(Container.DataItem, "SoftwareExpirationDate")).ToString("MM/dd/yyyy") %>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridTemplateColumn HeaderText="Hardware Expiration" SortExpression="HardwareExpirationDate" HeaderStyle-Width="68px" ItemStyle-Width="68px">
                                                        <ItemTemplate>
                                                            <%# (DataBinder.Eval(Container.DataItem, "HardwareExpirationDate") == DBNull.Value) ? string.Empty : ((DateTime)DataBinder.Eval(Container.DataItem, "HardwareExpirationDate")).ToString("MM/dd/yyyy") %>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridTemplateColumn DataField="MynextepFee" HeaderText="mynextep" SortExpression="MynextepFee"
                                                        HeaderStyle-Width="60px" UniqueName="MynextepFee"
                                                        ItemStyle-Width="60px"
                                                        ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <%# (DataBinder.Eval(Container.DataItem, "MynextepFee") == DBNull.Value || decimal.Parse(DataBinder.Eval(Container.DataItem, "MynextepFee").ToString()) == 0m) ? string.Empty : "$" + decimal.Parse(DataBinder.Eval(Container.DataItem, "MynextepFee").ToString()).ToString("##,###,###") %>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridTemplateColumn DataField="SoftwareSubscriptionFee" HeaderText="Software Sub."
                                                        HeaderStyle-Width="60px" UniqueName="SoftwareSubscriptionFee"
                                                        ItemStyle-Width="60px"
                                                        SortExpression="SoftwareSubscriptionFee" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <%# (DataBinder.Eval(Container.DataItem, "SoftwareSubscriptionFee") == DBNull.Value || decimal.Parse(DataBinder.Eval(Container.DataItem, "SoftwareSubscriptionFee").ToString()) == 0m) ? string.Empty : "$" + decimal.Parse(DataBinder.Eval(Container.DataItem, "SoftwareSubscriptionFee").ToString()).ToString("##,###,###") %>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>


                                                    <telerik:GridTemplateColumn DataField="OnlineOrderingFee" HeaderText="Online Ordering"
                                                        HeaderStyle-Width="60px" UniqueName="OnlineOrderingFee"
                                                        ItemStyle-Width="60px"
                                                        SortExpression="OnlineOrderingFee" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <%# (DataBinder.Eval(Container.DataItem, "OnlineOrderingFee") == DBNull.Value || decimal.Parse(DataBinder.Eval(Container.DataItem, "OnlineOrderingFee").ToString()) == 0m) ? string.Empty : "$" + decimal.Parse(DataBinder.Eval(Container.DataItem, "OnlineOrderingFee").ToString()).ToString("##,###,###") %>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridTemplateColumn DataField="SoftwareMaintenanceFee" HeaderText="Software Maint."
                                                        HeaderStyle-Width="60px" UniqueName="SoftwareMaintenanceFee"
                                                        ItemStyle-Width="60px"
                                                        SortExpression="SoftwareMaintenanceFee" ItemStyle-HorizontalAlign="Right"
                                                         HeaderStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <%# (DataBinder.Eval(Container.DataItem, "SoftwareMaintenanceFee") == DBNull.Value || decimal.Parse(DataBinder.Eval(Container.DataItem, "SoftwareMaintenanceFee").ToString()) == 0m) ? string.Empty : "$" + decimal.Parse(DataBinder.Eval(Container.DataItem, "SoftwareMaintenanceFee").ToString()).ToString("##,###,###") %>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>


                                                    <telerik:GridTemplateColumn DataField="HardwareMaintenanceFee" HeaderText="Hardware Maint."
                                                        HeaderStyle-Width="60px" UniqueName="HardwareMaintenanceFee"
                                                        ItemStyle-Width="60px"
                                                        SortExpression="HardwareMaintenanceFee" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <%# (DataBinder.Eval(Container.DataItem, "HardwareMaintenanceFee") == DBNull.Value || decimal.Parse(DataBinder.Eval(Container.DataItem, "HardwareMaintenanceFee").ToString()) == 0m) ? string.Empty : "$" + decimal.Parse(DataBinder.Eval(Container.DataItem, "HardwareMaintenanceFee").ToString()).ToString("##,###,###") %>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>


                                                    <telerik:GridTemplateColumn DataField="Total" Visible="true" HeaderText="Total"
                                                        HeaderStyle-Width="60px"
                                                        ItemStyle-Width="60px" UniqueName="Total"
                                                        SortExpression="Total" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" FooterStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <%# (DataBinder.Eval(Container.DataItem, "Total") == DBNull.Value || decimal.Parse(DataBinder.Eval(Container.DataItem, "Total").ToString()) == 0m) ? string.Empty : "$" + decimal.Parse(DataBinder.Eval(Container.DataItem, "Total").ToString()).ToString("##,###,###") %>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>


                                                    <telerik:GridTemplateColumn HeaderText="Paid" SortExpression="" HeaderStyle-Width="40px" ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:ImageButton ID="lnkPaid" runat="server" CommandName="RemovePayment" ImageUrl="~/images/Paid.png" Visible='<%# (Eval("PaidDate") != null && Eval("PaidDate") != DBNull.Value) %>'
                                                                ToolTip="SOW is paid. Click to remove payment" CommandArgument='<%# Eval("StatementOfWork") %>' />

                                                            <asp:ImageButton ID="lnkNotPaid" runat="server" CommandName="AddPayment" ImageUrl="~/images/NotPaid.png" Visible='<%# (Eval("PaidDate") == null || Eval("PaidDate") == DBNull.Value) %>'
                                                                ToolTip="SOW is not paid. Click to mark as paid" CommandArgument='<%# Eval("StatementOfWork") %>' />
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                        </FooterTemplate>
                                                    </telerik:GridTemplateColumn>

                                                </Columns>
                                                <CommandItemSettings AddNewRecordText="Add Statement of Work" ShowAddNewRecordButton="true" ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png" />

                                                <EditFormSettings UserControlName="LocationStatementOfWork.ascx"
                                                    EditFormType="WebUserControl" InsertCaption="New Statement Of Work"
                                                    EditColumn-UpdateText="Edit Statement Of Work">
                                                </EditFormSettings>
                                            </MasterTableView>
                                        </telerik:RadGrid>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>


                        <asp:Panel ID="tabSales" runat="server">
                            <table style="width: 100%">

                                <tr>
                                    <td colspan="3" style="text-align: left; padding-top: 10px">
                                        <asp:Label ID="Label27" runat="server" Text="Project Agreements" CssClass="labelText" Font-Bold="true"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3">
                                        <telerik:RadGrid ID="grdSales" runat="server"
                                            Width="100%" AllowPaging="true" AllowSorting="false"
                                            OnNeedDataSource="grdSales_NeedDataSource"
                                            OnDeleteCommand="grdSales_DeleteCommand"
                                            OnInsertCommand="grdSales_InsertCommand"
                                            OnUpdateCommand="grdSales_UpdateCommand"
                                            PageSize="100"
                                            GridLines="Horizontal"
                                            EnableEmbeddedSkins="false"
                                            AllowFilteringByColumn="false"
                                            Skin="NEXTEP"
                                            OnItemCommand="grdSales_ItemCommand"
                                            ShowFooter="false"
                                            AllowMultiRowEdit="false">

                                            <MasterTableView CommandItemDisplay="Bottom" CommandItemSettings-ShowAddNewRecordButton="true"
                                                AutoGenerateColumns="false" DataKeyNames="LocationProjectId,Commission" BorderStyle="None"
                                                InsertItemPageIndexAction="ShowItemOnLastPage" EditMode="EditForms"
                                                InsertItemDisplay="Bottom"
                                                Enabled="<%# (CurrentUser.GetRights(NEXTEP.Gateway.Common.Enumerations.Permissions.CustomerMaintenance_LocationSales) == NEXTEP.Gateway.Common.Enumerations.PermissionRights.Full) %>">
                                                <Columns>

                                                    <telerik:GridTemplateColumn HeaderText="Project ID" SortExpression="ProjectID" HeaderStyle-Width="120px" ItemStyle-HorizontalAlign="Left">
                                                        <ItemTemplate>
                                                            <asp:LinkButton ID="lnkEdit" CommandName="Edit" CausesValidation="False" CommandArgument='<%# Eval("LocationProjectId") %>' Width="120px" runat="server" Text='<%# Eval("ProjectId") %>'></asp:LinkButton>
                                                        </ItemTemplate>
                                                        <FooterTemplate>
                                                            Total
                                                        </FooterTemplate>
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridBoundColumn DataField="Description" HeaderText="Description">
                                                    </telerik:GridBoundColumn>

                                                    <telerik:GridTemplateColumn HeaderText="Closed" SortExpression="ClosedDate"
                                                        ItemStyle-HorizontalAlign="Left">
                                                        <ItemTemplate>
                                                            <%# (DataBinder.Eval(Container.DataItem, "ClosedDate") == DBNull.Value) ? string.Empty : ((DateTime)DataBinder.Eval(Container.DataItem, "ClosedDate")).ToString("MM/dd/yyyy") %>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>


                                                    <telerik:GridTemplateColumn DataField="OneTimeFee" HeaderText="One-Time"
                                                        SortExpression="OneTimeFee" UniqueName="OneTimeFee"
                                                        ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right"
                                                        FooterStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <%# "$" + (decimal.Parse(DataBinder.Eval(Container.DataItem, "OneTimeFee").ToString())
                                                                    - decimal.Parse(DataBinder.Eval(Container.DataItem, "OneTimeDiscount").ToString())).ToString("##,###,###") %>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridTemplateColumn DataField="AnnualFee" HeaderText="Annual"
                                                        SortExpression="AnnualFee" UniqueName="AnnualFee"
                                                        ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right"
                                                        FooterStyle-HorizontalAlign="Right">
                                                        <ItemTemplate>
                                                            <%# "$" + (decimal.Parse(DataBinder.Eval(Container.DataItem, "AnnualFee").ToString()) 
                                                                    - decimal.Parse(DataBinder.Eval(Container.DataItem, "AnnualDiscount").ToString())).ToString("##,###,###") %>
                                                        </ItemTemplate>
                                                    </telerik:GridTemplateColumn>

                                                    <telerik:GridBoundColumn DataField="SalesRepName" HeaderText="Sales Rep">
                                                    </telerik:GridBoundColumn>
                                                </Columns>
                                                <CommandItemSettings AddNewRecordText="Add Project Agreement" ShowAddNewRecordButton="true" ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png" />

                                                <EditFormSettings UserControlName="LocationProjectEdit.ascx"
                                                    EditFormType="WebUserControl" InsertCaption="New Project Agreement"
                                                    EditColumn-UpdateText="Edit">
                                                </EditFormSettings>
                                            </MasterTableView>
                                        </telerik:RadGrid>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>


                        <asp:Panel ID="tabLocationMaster" runat="server">
                            <table style="{ border-collapse: collapse; border-spacing: 0; margin: 0; }" border="0">
                                <tr>
                                    <td colspan="2" style="{ padding: 0px; }">
                                        <asp:Label ID="LabelLocationMasterHelp" runat="server" Text="Revenue Center Sharing allows Revenue Centers to share Menu Item Categories and Inventory Classes." CssClass="labelText"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="2" style="{ padding: 0px; }">
                                        <asp:BulletedList ID="blLocationMasterHelp" runat="server" CssClass="labelText" Style="margin-bottom: 0;">
                                            <asp:ListItem Text="Revenue Centers with the same Revenue Center Sharing Master share a common set of Item Categories and Inventory Classes."></asp:ListItem>
                                            <asp:ListItem Text="Typically, Revenue Centers with the same Theme will share the same Revenue Center Sharing Master."></asp:ListItem>
                                            <asp:ListItem Text="Revenue Center Sharing Master cannot be changed if any Revenue Center Menu Items have a Category, or if there are any Inventory transactions."></asp:ListItem>
                                        </asp:BulletedList>
                                        <hr style="background: #000000; border: 0; height: 1px; padding: 0px; margin: 6px;" />
                                    </td>
                                </tr>
                                <tr>
                                    <td style="{ padding: 0px; }">
                                        <asp:Label ID="LabelLocationMaster" runat="server" Text="Current Revenue Center Sharing Master:" CssClass="labelText"></asp:Label>
                                        <asp:Label ID="LabelNoChange" Visible="false" runat="server" Text="" CssClass="labelPagerText" Style="padding-left: 20px;"></asp:Label>
                                        <br />
                                        <asp:Label ID="LabelLocationMasterCurrent" runat="server" Text="<%# this.LocationMasterName %>" CssClass="dataText" Style="font-size: 14px; padding-right: 8px; padding-left: 8px;" BorderStyle="Groove"></asp:Label>
                                    </td>
                                    <td style="{ padding: 0px; }">
                                        <asp:Label ID="LabelLocationMasterNew" Visible="false" runat="server" Text="Change Revenue Center Sharing Master:" CssClass="labelText"></asp:Label>
                                        <br />
                                        <asp:DropDownList ID="ddlLocationMaster" Visible="false" runat="server" CssClass="dataText" Width="300px" OnSelectedIndexChanged="ddlLocationMaster_SelectedIndexChanged" AutoPostBack="True"></asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td style="{ padding: 0px; }">
                                        <telerik:RadGrid ID="rgLocationMasterLocationList" runat="server">
                                            <ClientSettings>
                                                <Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="350px" SaveScrollPosition="true" />
                                            </ClientSettings>
                                            <MasterTableView AutoGenerateColumns="False" TableLayout="Fixed" NoMasterRecordsText="No Revenue Centers for Item Category / Inventory Class Group (Revenue Center Master)">
                                                <Columns>
                                                    <telerik:GridBoundColumn HeaderText="All Revenue Centers sharing this Revenue Center Master" DataField="LocationName">
                                                        <HeaderStyle HorizontalAlign="Left" />
                                                        <ItemStyle HorizontalAlign="Left" />
                                                    </telerik:GridBoundColumn>
                                                </Columns>
                                            </MasterTableView>
                                        </telerik:RadGrid>
                                    </td>
                                    <td style="{ padding: 0px; }">
                                        <telerik:RadGrid ID="rgLocationMasterLocationListNew" Visible="false" runat="server">
                                            <ClientSettings>
                                                <Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="350px" SaveScrollPosition="true" />
                                            </ClientSettings>
                                            <MasterTableView AutoGenerateColumns="False" TableLayout="Fixed" NoMasterRecordsText="No Revenue Centers for selected Item Category / Inventory Class Group (Revenue Center Master)">
                                                <Columns>
                                                    <telerik:GridBoundColumn HeaderText="All Revenue Centers sharing the selected Revenue Center Master" DataField="LocationName">
                                                        <HeaderStyle HorizontalAlign="Left" />
                                                        <ItemStyle HorizontalAlign="Left" />
                                                    </telerik:GridBoundColumn>
                                                </Columns>
                                            </MasterTableView>
                                        </telerik:RadGrid>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                        <asp:Panel ID="tabUpdates" runat="server" >
                            <table style="{ border-collapse: collapse; border-spacing: 0; margin: 0; }" border="0">
                                <tr>
                                    <td>
                                        <asp:Label ID="lblCurrentVersion" runat="server" Text="Current Installed Version" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td style="width:900px" colspan="2" >
                                        <asp:Label ID="lblCurrentVersionValue" runat="server" Text="" CssClass="labelText" Font-Bold="true" ></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblNextDeployment" runat="server" Text="Next Deployment" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td style="width:450px" >
                                        <asp:Label ID="lblNextDeploymentValue" runat="server" Text="" CssClass="labelText" Font-Bold="true" ></asp:Label>
                                    </td>
                                    <td style="width:450px" >
                                        <asp:Label ID="lblLocationUpdateExists"  runat="server" Text="A location update exists for this location" CssClass="alert alert-warning"></asp:Label>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblExcludeFromReport" runat="server" Text="Exclude from Software Version Report" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td style="width:900px" colspan="2" >
                                        <asp:CheckBox ID="chkExcludeFromReport" runat="server" Checked="false" AutoPostBack="True" OnCheckedChanged="chkExcludeFromReport_Changed" />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="3">
                                        <span class="labelText">
                                        A Revenue Center is only to be excluded from the Software Version Status Report when it 
                                        will be closed for an extended period of time that will prevent the clients and TM from 
                                        receiving software updates. This is primarily intended for seasonal locations, like amusement 
                                        parks or higher educations locations.<br />
                                        <b>IMPORTANT:</b> An excluded Revenue Center continues to receive Software Updates, just doesn't appear on the Software Version Status Report.
                                        </span>
                                    </td>
                                </tr>                        
                                <tr>
                                    <td>
                                        <asp:Label ID="lblExcludeDates" runat="server" Text="Exclude Dates" CssClass="labelText"></asp:Label>
                                    </td>
                                    <td style="width:900px" colspan="2" >
                                        <telerik:RadDatePicker ID="rdpExclusionStartDate" DateFormat="MM/dd/yyyy" runat="server" Width="100px"
                                            CssClass="dataText" SkinID="NEXTEP" >
                                        </telerik:RadDatePicker>
                                        <asp:RequiredFieldValidator ID="rfvExclustionStartDate" runat="server" ControlToValidate="rdpExclusionStartDate"
                                                    CssClass="labelText" Display="None" ErrorMessage="A start date is required.">*</asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="vldExclusionStartDate" runat="server" ControlToValidate="rdpExclusionStartDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" Operator="DataTypeCheck" Type="Date" />                                        
                                        <cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="server" TargetControlID="vldExclusionStartDate"></cc1:ValidatorCalloutExtender>    
                                        <span class="labelText"> to </span>
                                        <telerik:RadDatePicker ID="rdpExclusionEndDate" DateFormat="MM/dd/yyyy" runat="server" Width="100px"
                                            CssClass="dataText" SkinID="NEXTEP" >
                                        </telerik:RadDatePicker>
                                        <asp:RequiredFieldValidator ID="rfvExclustionEndDate" runat="server" ControlToValidate="rdpExclusionEndDate"
                                                    CssClass="labelText" Display="None" ErrorMessage="A end date is required.">*</asp:RequiredFieldValidator>
                                        <asp:CompareValidator ID="vldExclusionEndDate" runat="server" ControlToCompare="rdpExclusionStartDate" ControlToValidate="rdpExclusionEndDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is greater than or equal to Start Date." Operator="GreaterThanEqual" Type="Date">*</asp:CompareValidator>
                                        <cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender3" runat="server" TargetControlID="vldExclusionEndDate"></cc1:ValidatorCalloutExtender>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="lblReason" runat="server" Text="Reason" CssClass="labelText"  ></asp:Label>
                                    </td>
                                    <td style="width:900px" colspan="2" >
                                        <asp:TextBox ID="txtReason" runat="server" TextMode="MultiLine" Height="40px" Width="300 px" Text="" CssClass="dataText" MaxLength="128" ></asp:TextBox>                                        
                                        <asp:RequiredFieldValidator ID="rfvExclusionReason" runat="server" ControlToValidate="txtReason"
                                                    CssClass="labelText" Display="None" ErrorMessage="A reason is required"></asp:RequiredFieldValidator>
                                        <cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server" TargetControlID="rfvExclusionReason">
                                                </cc1:ValidatorCalloutExtender>
                                    </td>
                                </tr>
                            </table>
                        </asp:Panel>
                    </div>

                    <div class="editorfooter clearfix">
                        <div class="fr" id="tdLocationSaveCancelButtons" runat="server">
                            <asp:Button ID="btnLocationSave" runat="server" Text="Save" OnClick="btnLocationSave_Click"></asp:Button>
                            &nbsp;
									<asp:Button ID="btnLocationCancel" runat="server" Text="Cancel" OnClick="btnLocationCancel_Click" CausesValidation="False"></asp:Button>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <asp:Panel ID="pnlPopups" runat="server">
            <cc1:ModalPopupExtender ID="mpePopup" runat="server" PopupControlID="pnlPopupMenu"
                BackgroundCssClass="modalBackground" CancelControlID="btnPopupCancel"
                Drag="true" PopupDragHandleControlID="trPopupTitleBar" TargetControlID="btnAddUser">
            </cc1:ModalPopupExtender>

            <asp:Panel ID="pnlPopupMenu" runat="server" Width="100%" Style="display: none" BorderStyle="Double" CssClass="editContainer" BackColor="#E0E0E0">

                <div class="editorTitle" id="trPopupTitleBar">
                    <asp:Label ID="lblPopupTitle" runat="server" Text="Add User(s) to Revenue Center" CssClass="editorTitleText"></asp:Label>
                </div>

                <div class="editor">

                    <telerik:RadGrid OnNeedDataSource="grdUsersNotInLocation_NeedDataSource"
                        ID="grdUsersNotInLocation" AllowMultiRowSelection="True" runat="server"
                        AllowPaging="true" AllowSorting="false" PageSize="25" AllowAutomaticDeletes="True"
                        EnableLinqExpressions="false">
                        <MasterTableView AutoGenerateColumns="False" DataKeyNames="UserName" NoMasterRecordsText="All users in company are in this revenue center.">
                            <SortExpressions>
                                <telerik:GridSortExpression FieldName="LastName" SortOrder="Ascending" />
                            </SortExpressions>
                            <Columns>
                                <telerik:GridClientSelectColumn UniqueName="SelectColumn">
                                    <HeaderStyle Width="30px" />
                                </telerik:GridClientSelectColumn>
                                <telerik:GridBoundColumn DataField="LastName" HeaderText="Last Name"
                                    HeaderStyle-Width="100px">
                                    <ItemStyle Wrap="False" HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="FirstName" HeaderText="First Name"
                                    HeaderStyle-Width="100px">
                                    <ItemStyle Wrap="False" HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="UserName" HeaderText="User Name"
                                    HeaderStyle-Width="200px">
                                    <ItemStyle Wrap="False" HorizontalAlign="Left" />
                                </telerik:GridBoundColumn>
                                <telerik:GridBoundColumn DataField="UserId" Visible="false" />
                            </Columns>
                        </MasterTableView>
                        <ClientSettings>
                            <Scrolling AllowScroll="True" UseStaticHeaders="true" />
                            <Selecting AllowRowSelect="true" />
                        </ClientSettings>
                    </telerik:RadGrid>
                </div>

                <div class="editorfooter clearfix">
                    <div class="fr">
                        <asp:Button ID="btnPopupOK" runat="server" Text="OK" Enabled="true" OnClick="btnPopupOK_Click" />
                        &nbsp;
							<asp:Button ID="btnPopupCancel" runat="server" Text="Cancel" Enabled="true" />
                    </div>
                </div>
            </asp:Panel>
        </asp:Panel>

    </asp:Panel>
</asp:Content>
