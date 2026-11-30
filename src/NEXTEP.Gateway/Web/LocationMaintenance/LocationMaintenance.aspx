<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" Codebehind="LocationMaintenance.aspx.cs"
	Inherits="NEXTEP.Gateway.Web.LocationMaintenance.LocationMaintenance" Title="Revenue Center" EnableEventValidation="false" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"  Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="../../WebControls/LocationSupportLevel.ascx" TagName="LocationSupportLevel" TagPrefix="uc1" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
		<script type="text/javascript">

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

		</script>

		<asp:Panel ID="pnlEdit" runat="server" Visible="true" CssClass="row">
				<div class="col-xs-12 btn-group" >
					<asp:Button ID="btnLocation" runat="server"  SkinID="tabButtonSkin" CssClass="btn"  Text="LOCATION"
						OnClick="btnLocation_Click" Width="120px" />

					<asp:Button ID="btnLocationEventAlerts" runat="server"  SkinID="tabButtonSkin" CssClass="btn"  Text="EVENTS"
						OnClick="btnLocationEventAlerts_Click" Width="120px" />

					<asp:Button ID="btnAttributes" runat="server"  SkinID="tabButtonSkin" CssClass="btn"  Text="ATTRIBUTES"
						OnClick="btnAttributes_Click" Width="120px" />
				</div>

				<div class="col-xs-12">
					<div class="editorContainer" style="width:100%">
						<div class="editorTitle">
							<asp:Label ID="lblTitle" runat="server" Text="Location Title" CssClass="editorTitleText"></asp:Label>
						</div>

						<div class="editor" style="width:100%">

							<asp:Panel ID="tabLocation" runat="server" Width="100%">
								<table   style="display:block">
									<tr>
										<td>
											<asp:Label ID="lblLocName" runat="server" Text="Name" CssClass="labelText"></asp:Label>
										</td>
										<td colspan="2">
											<asp:TextBox ID="txtLocName" runat="server" CssClass="dataText" MaxLength="50"
												Width="170px" Enabled="false"></asp:TextBox>
											<asp:RequiredFieldValidator ID="rfvLocationName" runat="server" ControlToValidate="txtLocName"
												CssClass="labelText" Display="None" ErrorMessage="Name is Required. Please enter a unique Name."></asp:RequiredFieldValidator>
											<cc1:ValidatorCalloutExtender ID="vceLocationName" runat="server" TargetControlID="rfvLocationName">
											</cc1:ValidatorCalloutExtender>
										</td>
										<td colspan="3">&nbsp;</td>
															
									</tr>
									<tr>
										<td>
											<asp:Label ID="lblLocIdentifier" runat="server" Text="Location Id" CssClass="labelText"></asp:Label>
											</td>
										<td colspan="2">
											<asp:TextBox ID="txtLocIdentifier" runat="server" CssClass="dataText" MaxLength="8"
												Columns="15" Enabled="false"></asp:TextBox>
											<asp:RequiredFieldValidator ID="rfvLocationIdentifier" runat="server" ControlToValidate="txtLocIdentifier"
												CssClass="labelText" Display="None" ErrorMessage="Identifier is Required. Please enter a unique Identifier."></asp:RequiredFieldValidator>
											<cc1:ValidatorCalloutExtender ID="vceLocationIdentifier" runat="server" TargetControlID="rfvLocationIdentifier">
											</cc1:ValidatorCalloutExtender>
										</td>
										<td colspan="3">&nbsp;</td>
									</tr>
														
										<tr>
										<td>
											<asp:Label ID="Label12" runat="server" Text="Support Level" CssClass="labelText"></asp:Label>
											</td>
										<td colspan="2" >
											<asp:DropDownList ID="ddlLocSupport" runat="server" CssClass="dataText" Width="120px" Enabled="false">
											</asp:DropDownList>
										</td>
										<td style="white-space:nowrap">
											<asp:Label ID="Label14" runat="server" Text="Support Expiration" CssClass="labelText"></asp:Label>
											</td>
										<td colspan="2">
												<asp:TextBox ID="txtLocSupportExpiration" runat="server" CssClass="dataText" Width="70px" Enabled="false"></asp:TextBox>&nbsp;
												<asp:Image ID="imgLocStartDate" runat="server" ImageUrl="~/Images/calendar.jpg" />
												<cc1:CalendarExtender ID="ceStartDate" runat="server" PopupButtonID="imgLocStartDate" TargetControlID="txtLocSupportExpiration" enabled="false"/>
										</td>
										<td>&nbsp;</td>
									</tr>
										<tr>
										<td style="white-space:nowrap">
											<asp:Label ID="Label16" runat="server" Text="Hardware Support" CssClass="labelText"></asp:Label>
											</td>
										<td colspan="2" >
											<asp:CheckBox ID="chkHardwareSupport" runat="server" Checked="false" enabled="false"/>
										</td>
										<td style="white-space:nowrap">
											<asp:Label ID="Label17" runat="server" Text="Software Support" CssClass="labelText"></asp:Label>
											</td>
										<td colspan="2">
											<asp:CheckBox ID="chkSoftwareSupport" runat="server" Checked="false" Enabled="false" />
										</td>
									</tr>
									<tr>
										<td >
											<asp:Label ID="Label9" runat="server" Text="Franchise" CssClass="labelText"></asp:Label>
										</td>
										<td colspan="5">
											<asp:CheckBox ID="chkLocFranchise" runat="server" Checked="false" />
										</td>
									</tr>
										<tr>
										<td style="white-space:nowrap" >
											<asp:Label ID="lblLocAddressLine1" runat="server" Text="Address Line 1" CssClass="labelText"></asp:Label>
											</td>
										<td colspan="5">
											<asp:TextBox ID="txtLocAddressLine1" runat="server" CssClass="dataText" MaxLength="100"
												Width="440px"></asp:TextBox></td>
									</tr>
									<tr>
										<td>
											<asp:Label ID="lblLocAddressLine2" runat="server" Text="Address Line 2" CssClass="labelText"></asp:Label>
											</td>
										<td colspan="5">
											<asp:TextBox ID="txtLocAddressLine2" runat="server" CssClass="dataText" MaxLength="100"
												Width="440px"></asp:TextBox></td>
									</tr>
									<tr>
										<td>
											<asp:Label ID="lblLocCity" runat="server" Text="City" CssClass="labelText"></asp:Label>
											</td>
										<td>
											<asp:TextBox ID="txtLocCity" runat="server" CssClass="dataText" MaxLength="50" Width="100px"
												Columns="25"></asp:TextBox></td>
										<td>
											<asp:Label ID="lblLocState" runat="server" Text="State" CssClass="labelText"></asp:Label>
											</td>
										<td>
											<asp:DropDownList ID="ddlLocStateProvince" runat="server" DataSourceID="StateProvinceDataSource" Width="120px"
												CssClass="labelText" DataTextField="Description" DataValueField="Abbreviation">
											</asp:DropDownList>
											<asp:SqlDataSource ID="StateProvinceDataSource" runat="server"
												SelectCommand="SELECT [Abbreviation], [Description], [Sequence] FROM [StateProvince] ORDER BY [Sequence]" >
											</asp:SqlDataSource>
										</td>
										<td>
											<asp:Label ID="lblLocPostalCode" runat="server" Text="Zip" CssClass="labelText"></asp:Label>
											</td>
										<td>
											<asp:TextBox ID="txtLocPostalCode" runat="server" CssClass="dataText" MaxLength="10"
												Columns="10"></asp:TextBox>
											</td>
															
									</tr>
										<tr>
										<td>
											<asp:Label ID="lblLocCountry" runat="server" Text="Country" CssClass="labelText"></asp:Label>
											</td>
										<td>
											<asp:TextBox ID="txtLocCountry" runat="server" CssClass="dataText" MaxLength="50" Width="100px"
												Columns="25"></asp:TextBox>
										</td>

										<td>
											<asp:Label ID="Label4" runat="server" Text="Lat" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtLocLat" runat="server" CssClass="dataText" MaxLength="20" onKeyPress="NumericOnly();"
												Columns="15" Width="80px"></asp:TextBox>
											</td>
											<td>
											<asp:Label ID="Label10" runat="server" Text="Lon" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtLocLon" runat="server" onKeyPress="NumericOnly();" CssClass="dataText" MaxLength="20"
												Columns="15" Width="80px"></asp:TextBox>
										</td>
										</tr>
										<tr>
											<td style="vertical-align:top"><asp:Label ID="lblGuestInfo" runat="server" Text="Location Details" CssClass="labelText" 
												ToolTip="Enter text to show in the mobile app for the revenue center. A token {ADDRESS} is supported. When used it will be replaced with the full address."></asp:Label></td>
											<td colspan="5"><asp:TextBox ID="txtLocGuestInformation" runat="server" TextMode="MultiLine" Height="100%" Width="440px" Text="" CssClass="dataText"></asp:TextBox></td>
										</tr>
										<tr>
											<td style="vertical-align:top"><asp:Label ID="Label11" runat="server" Text="Directions" CssClass="labelText"></asp:Label></td>
											<td colspan="5"><asp:TextBox ID="txtLocDirections" runat="server" TextMode="MultiLine" Height="100%" Width="440px" Text="" CssClass="dataText"></asp:TextBox></td>
										</tr>
									<tr>
										<td>
											<asp:Label ID="lblLocPhone" runat="server" Text="Phone" CssClass="labelText"></asp:Label>
											</td>
										<td style="white-space:nowrap">
											<asp:TextBox ID="txtLocPhoneAreaCode" runat="server" CssClass="dataText" MaxLength="3" Columns="25" Width="35px"></asp:TextBox>
											<asp:TextBox ID="txtLocPhonePrefix" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="35px"></asp:TextBox>
											<asp:TextBox ID="txtLocPhoneNumber" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="35px"></asp:TextBox>
											</td>
										<td>
											<asp:Label ID="lblLocationFax" runat="server" Text="Fax" CssClass="labelText"></asp:Label>
											</td>
										<td style="white-space:nowrap">
											<asp:TextBox ID="txtLocFaxAreaCode" runat="server" CssClass="dataText" MaxLength="3" Columns="3" Width="35px"></asp:TextBox>
											<asp:TextBox ID="txtLocFaxPrefix" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="35px"></asp:TextBox>
											<asp:TextBox ID="txtLocFaxNumber" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="35px"></asp:TextBox>
											</td>
										<td style="white-space:nowrap">
											<asp:Label ID="lblLocFax2" runat="server" Text="Fax 2" CssClass="labelText"></asp:Label>
											</td>
										<td style="white-space:nowrap">
											<asp:TextBox ID="txtLocFax2AreaCode" runat="server" CssClass="dataText" MaxLength="25" Columns="3" Width="35px"></asp:TextBox>
											<asp:TextBox ID="txtLocFax2Prefix" runat="server" Columns="25" CssClass="dataText" MaxLength="3" Width="35px"></asp:TextBox>
											<asp:TextBox ID="txtLocFax2Number" runat="server" Columns="25" CssClass="dataText" MaxLength="4" Width="35px"></asp:TextBox>
											</td>
									</tr>
										<tr>
											<td style="vertical-align:top"><asp:Label ID="Label15" runat="server" Text="Email" CssClass="labelText"></asp:Label></td>
											<td colspan="5"><asp:TextBox ID="txtLocEmail" runat="server" Width="440px" Text="" CssClass="dataText"></asp:TextBox></td>
										</tr>
								</table>
							</asp:Panel>

							<asp:Panel ID="tabLocationEventAlerts" runat ="server" Visible="false">
								<div class="editorTitle">
									<asp:Label ID="Label33" runat="server" Text="Events" CssClass="editorTitleText"></asp:Label>
								</div>

								<div class="editor">
									<telerik:RadGrid ID="dgEvents2" runat="server" OnItemDataBound="dgEvents2_ItemDataBound" >
										<ClientSettings>
											<Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="400px" />
										</ClientSettings>
										<MasterTableView>
											<Columns>
												<telerik:GridBoundColumn DataField="Description" HeaderText="Event">
													<HeaderStyle Width="300px"/>
													<ItemStyle Width="300px"/>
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
														<asp:Button ID="btnSetup" runat="server" text="Setup Alerts" CausesValidation="False" CommandName='<%# Eval("Description") %>' CommandArgument='<%# Eval("EventId") %>' UseSubmitBehavior="False" OnClick="btnSetupEvent_Click">
															</asp:Button>
													</ItemTemplate>
													<ItemStyle HorizontalAlign="Right" /> 
												</telerik:GridTemplateColumn>
											</Columns>
										</MasterTableView>
									</telerik:RadGrid>
								</div>
							</asp:Panel>

							<asp:Panel ID="tabLocationEventAlertsEdit" runat="server" Visible="false">
								<telerik:RadGrid ID="dgEventAlertLevels2" runat="server" OnItemCommand="dgEventAlertLevels2_ItemCommand" OnItemDataBound="dgEventAlertLevels2_ItemDataBound">
									<ClientSettings>
										<Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="400px" />
									</ClientSettings>
									<MasterTableView NoMasterRecordsText="No Events Alert Levels Found!" DataKeyNames="LocationEventAlertLevelId">
										<Columns>
											<telerik:GridTemplateColumn HeaderText="Enabled">
												<ItemTemplate>
													<asp:CheckBox  ID="chkEnabled" runat="server"  Checked='<%# bool.Parse(Eval("IsEnabled").ToString()) %>'  />
												</ItemTemplate>
												<ItemStyle HorizontalAlign="Center"  Width="75" />
												<HeaderStyle Width="75" />
											</telerik:GridTemplateColumn>

											<telerik:GridTemplateColumn HeaderText="Delivery">
												<ItemTemplate>
													<asp:DropDownList ID="ddlDelivery" runat="server"  >
														<asp:ListItem Value="0" Text="Email"></asp:ListItem>
														<asp:ListItem Value="1" Text="SMS"></asp:ListItem>
													</asp:DropDownList>
												</ItemTemplate>
												<HeaderStyle HorizontalAlign="Left" Width="100" />
												<ItemStyle Width="100" />
											</telerik:GridTemplateColumn>

											<telerik:GridTemplateColumn HeaderText="User">
												<ItemTemplate>
													<asp:DropDownList ID="ddlUser" runat="server"  > </asp:DropDownList>
													<asp:Label ID="lblNextep" runat="server" Text="NEXTEP Support" Font-Bold="true"  ></asp:Label>
												</ItemTemplate>
												<ItemStyle Width="200" />
												<HeaderStyle HorizontalAlign="Left" />
											</telerik:GridTemplateColumn>

											<telerik:GridTemplateColumn HeaderText="Minutes">
												<ItemTemplate>
													<asp:DropDownList ID="ddlTime" runat="server" Width="90" ></asp:DropDownList>
												</ItemTemplate>
												<HeaderStyle HorizontalAlign="Left" />
											</telerik:GridTemplateColumn>

											<telerik:GridTemplateColumn>
												<ItemTemplate>
													<asp:ImageButton  ImageUrl="~/Images/delete.png" Visible='<%# !IsReadOnly %>' ID="lnkDelete" runat="server" CausesValidation="false" CommandName="Delete" AlternateText="Delete" OnClientClick='return confirm("Are you sure you want to delete this alert level?");' CommandArgument='<%# Eval("LocationEventAlertLevelId") %>'></asp:ImageButton>
												</ItemTemplate>
												<ItemStyle HorizontalAlign="Center"  Width="100" />
												<HeaderStyle Width="75" />
											</telerik:GridTemplateColumn>
										</Columns>
									</MasterTableView>
								</telerik:RadGrid>

								<div class="editorfooter">
									<div class="fl">
										<asp:Button ID="btnAddAlertLevel" runat="server" Text="Add Alert Level"  UseSubmitBehavior="False" OnClick="btnAddAlertLevel_Click"/>
									</div>

									<div class="fr">
										<asp:Button ID="chkLocationEventsOK" runat="server" Text="OK"  UseSubmitBehavior="False" OnClick="chkLocationEventsOK_Click" />
										&nbsp;
										<asp:Button ID="chkLocationEventCancel" runat="server" Text="Cancel"  UseSubmitBehavior="False" OnClick="chkLocationEventCancel_Click" />
									</div>
								</div>
							</asp:Panel>

							<asp:Panel ID="tabAttributes" runat="server" Visible="false" >
								<div class="editorTitle">
									<asp:Label ID="Label3" runat="server" Text="Attributes" CssClass="editorTitleText"></asp:Label>
								</div>

								<div class="editor">
									<telerik:RadGrid ID="dgAttributes2" runat="server" OnItemCommand="dgAttributes2_ItemCommand">
										<ClientSettings>
											<Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="400px" SaveScrollPosition="true" />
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
								</div>
								<div class="editorfooter">

										<asp:Label ID="Label7" runat="server" Text="Name:" CssClass="labelText" />
										&nbsp;
										<asp:TextBox ID="txtAttributeNAme" runat="server" CssClass="dataText" MaxLength="32" Rows="1" Columns="25"></asp:TextBox>                     
										&nbsp;
										<asp:Label ID="Label8" runat="server" Text="Value:" CssClass="labelText" />
										&nbsp;
										<asp:TextBox ID="txtAttributeValue" onFocus="javascript:AttributeValueFocus(this);" runat="server" CssClass="dataText" MaxLength="32" Rows="1" Columns="25"></asp:TextBox>                     
										&nbsp;
										<asp:Button ID="btnAddAttribute" runat="server"  Text="Add Attribute" Width="100px" OnClick="btnAddAttribute_Click" />
												
											<cc1:AutoCompleteExtender ID="extName" runat="server"  BehaviorID="extName"
												ServicePath="../CustomerMaintenance/CustomerMaintService.asmx" ServiceMethod="GetCompanyAttributeNames"
												TargetControlID="txtAttributeNAme"
												CompletionSetCount="100" MinimumPrefixLength="0" 
												CompletionInterval="150" 
												CompletionListCssClass="autoListContainer"
												CompletionListItemCssClass="autoList" 
												CompletionListHighlightedItemCssClass="autoListSelected"
												FirstRowSelected="True" OnClientItemSelected="AttributeNameSelected" UseContextKey="false" ContextKey="false" ></cc1:AutoCompleteExtender> 

											<cc1:AutoCompleteExtender ID="extValue" runat="server"  BehaviorID="extValue"
												ServicePath="../CustomerMaintenance/CustomerMaintService.asmx" ServiceMethod="GetCompanyAttributeValues"
												TargetControlID="txtAttributeValue"
												CompletionSetCount="100" MinimumPrefixLength="0" 
												CompletionInterval="150" 
												CompletionListCssClass="autoListContainer"
												CompletionListItemCssClass="autoList" 
												CompletionListHighlightedItemCssClass="autoListSelected"
												FirstRowSelected="True" UseContextKey="true" ContextKey=""  ></cc1:AutoCompleteExtender>
								</div>
							</asp:Panel>

						</div>

						<div id="tdLocationSaveCancelButtons" runat="server" class="editorfooter clearfix">
							<div class="fr">
								<asp:Button ID="btnLocationSave" runat="server" Text="Save" OnClick="btnLocationSave_Click"></asp:Button>&nbsp;
								<asp:Button ID="btnLocationCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click" CausesValidation="False"></asp:Button>
							</div>
						</div>
					</div>
				</div>
		</asp:Panel>
</asp:Content>
