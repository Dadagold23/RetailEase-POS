<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="false" CodeBehind="Menus.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.Menus" Title="Kiosk Menus" EnableEventValidation="false" EnableViewStateMac="false" ValidateRequest="false" %>

<%@ Register Src="../../WebControls/ImagePopUpPreview.ascx" TagName="ImagePopUpPreview" TagPrefix="uc1" %>
<%@ Register Src="MenuDetails.ascx" TagName="MenuDetails" TagPrefix="uc1" %>
<%@ Register Src="MenuAssignedTo.ascx" TagName="MenuAssignedTo" TagPrefix="uc1" %>
<%@ Register Src="ButtonActions.ascx" TagName="ButtonActions" TagPrefix="uc1" %>
<%@ Register Src="../../WebControls/SelectPosition.ascx" TagName="SelectPosition" TagPrefix="uc1" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
	Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="ItemAttributesSelector.ascx" TagName="ItemAttributesSelector" TagPrefix="uc1" %>
<%@ Register Src="ItemAttribute.ascx" TagName="ItemAttribute" TagPrefix="uc2" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>
<%@ Register Src="MultiMenuSelectOneProperties.ascx" TagName="MultiMenuSelectOneProperties" TagPrefix="uc6" %>
<%@ Register Src="MenuFilters.ascx" TagName="MenuFilters" TagPrefix="uc1" %>
<%@ Register Src="~/Web/MenuManagement/ItemPrompt.ascx" TagPrefix="uc1" TagName="ItemPrompt" %>
<%@ Register Src="~/Web/MenuManagement/MenuPrompt.ascx" TagPrefix="uc1" TagName="MenuPrompt" %>
<%@ Register Src="~/Web/MenuManagement/ButtonTypes/LessMore.ascx" TagPrefix="uc1" TagName="LessMore" %>
<%@ Register Src="~/Web/MenuManagement/ButtonTypes/SelectNE.ascx" TagPrefix="uc1" TagName="SelectNE" %>
<%@ Register Src="~/Web/MenuManagement/ButtonTypes/SelectMany.ascx" TagPrefix="uc1" TagName="SelectMany" %>


<asp:Content ID="Script" ContentPlaceHolderID="head" runat="server">

	<script type="text/javascript" src="../../Scripts/InventoryClassPrompt.js" ></script>

	<script type="text/javascript" language="javascript">
        function CheckPromotedItems() {
			var chkPromotedItems = $('#ctl00_cph_mdMenuDetailsMain_chkPromotedItems');
            var menuId = "<%= ViewState["menuId"] != null? ViewState["menuId"]: null%>";
            if (chkPromotedItems.length > 0 && chkPromotedItems[0].checked) {
                $.ajax({
                    type: "POST",
                    url: "Menus.aspx/CheckPromotedItems",
					contentType: "application/json",
                    data: JSON.stringify({ currentMenuId: menuId }),
                    dataType: "json",
					success: function (result) {
						if (result.d.length > 0) {
                            $('#lblErrorMessage').text(result.d);
                            $('#popupErrorMessage').modal('toggle');
                        } else {
                            $('#<%= btnOK.ClientID %>').click();
                        }
                    },
					error: function (result) {
                        $('#lblErrorMessage').text('Error:' + result);
                        $('#popupErrorMessage').modal('toggle');
					}
                });
            }
            else {
                $('#<%= btnOK.ClientID %>').click();
            }
        }
		function kioskChecked() {
			var obj = document.getElementById('<%= tdKioskDevices.ClientID %>');
			if (obj.style.visibility=="hidden") {
				obj.style.visibility = "visible";
			} else {
				obj.style.visibility = "hidden";
			}
		}

		function SelectOne_AttributeValueFocus(txt) {
			try {
				var extName = $find('extSelectOne_Name');
				var extValue = $find('extSelectOne_Value');
				extValue.set_contextKey(extName.get_element().value);
			} catch (e) {
				window.console && console.log(e.Message);
			}
		}

		_resizeGrid = '<%= grdMenus.ClientID %>';
        _resizeGridOffset = 50;

        _resizeGrid2 = '<%= grdMenuItems.ClientID %>';
        _resizeGridOffset2 = 110;

	</script>

    <style type="text/css">
        .dataText {}
    	.modal {
    		top: 130px !important;
		}
		.modal-footer {
			text-align: center !important;
		}
    </style>

</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">

	<asp:ObjectDataSource ID="LanguageDataSource" runat="server" SelectMethod="GetLanguages" TypeName="NEXTEP.Gateway.Common.API.Collections.SystemXml" EnableViewState="True">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedSystemXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<asp:ObjectDataSource ID="VoiceoverDataSource" runat="server" SelectMethod="GetMedia" TypeName="NEXTEP.Gateway.Common.API.MediaManagement" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="companyId" SessionField="CompanyId" Type="String" />
			<asp:SessionParameter Name="themeName" SessionField="ThemeName" Type="String" />
			<asp:Parameter Name="mediaType" DefaultValue="Sounds" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<asp:ObjectDataSource ID="AdDataSource" runat="server" SelectMethod="GetMedia" TypeName="NEXTEP.Gateway.Common.API.MediaManagement" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="companyId" SessionField="CompanyId" Type="String" />
			<asp:SessionParameter Name="themeName" SessionField="ThemeName" Type="String" />
			<asp:Parameter Name="mediaType" DefaultValue="Banners" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>


	<asp:ObjectDataSource ID="TemplateDataSource" runat="server" SelectMethod="GetTemplates" TypeName="NEXTEP.Gateway.Common.API.Collections.TemplatesXml" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedTemplatesXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<asp:ObjectDataSource ID="ButtonTypesDataSource" runat="server" SelectMethod="GetButtonTypes" TypeName="NEXTEP.Gateway.Common.API.Collections.TemplatesXml" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedTemplatesXml" Type="String" />
			<asp:SessionParameter Name="templateName" SessionField="templateName" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>
	<asp:ObjectDataSource ID="DayPartsDataSource" runat="server" SelectMethod="GetDayPartsList" TypeName="NEXTEP.Gateway.Common.API.Collections.DayPartsXml" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedDayPartsXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>


	<asp:ObjectDataSource ID="OtherDataSource" runat="server" EnableViewState="False" SelectMethod="GetMedia" TypeName="NEXTEP.Gateway.Common.API.MediaManagement">
		<SelectParameters>
			<asp:SessionParameter Name="companyId" SessionField="CompanyId" Type="String" />
			<asp:SessionParameter Name="themeName" SessionField="ThemeName" Type="String" />
			<asp:Parameter Name="mediaType" DefaultValue="Other" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<asp:UpdatePanel ID="pnlList" runat="server" Visible="False" UpdateMode="Conditional">
		<ContentTemplate>
			<asp:Panel ID="pnlAlcoholFlag" runat="server">
				<asp:ImageButton ID="lnkEnableAlcohol" runat="server" CausesValidation="false" ImageUrl="~/Images/enable.png" OnClick="lnkEnableAlcohol_Click"></asp:ImageButton>
				&nbsp;
				<b>Sale of Alcohol</b>
			</asp:Panel>
			<div class="editor">
				<asp:Panel runat="server" ID="pnlXenialMenuSyncMsg" Visible="false">
					<asp:Label ForeColor="Red" runat="server" Text="Menu Integration is enabled. Menus are managed in the Xenial Portal."></asp:Label>
				</asp:Panel>
				<telerik:RadGrid ID="grdMenus" runat="server" OnNeedDataSource="grdMenus_NeedDataSource"
					OnPreRender="grdMenus_PreRender" OnItemDataBound="grdMenus_OnItemDataBound"
					OnRowDrop="grdMenus_OnRowDrop">
					<ClientSettings AllowRowsDragDrop="true">
						<Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
						<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
						<ClientEvents OnGridCreated="SetGridSize" />
					</ClientSettings>
					<MasterTableView AutoGenerateColumns="False" DataKeyNames="id" TableLayout="Fixed" ClientDataKeyNames="id" NoMasterRecordsText="No Menus Found!">
						<SortExpressions>
							<telerik:GridSortExpression FieldName="id" SortOrder="Ascending" />
						</SortExpressions>
						<Columns>
							<telerik:GridDragDropColumn HeaderStyle-Width="16px" />

							<telerik:GridBoundColumn HeaderText="" DataField="id">
								<HeaderStyle Width="30px" HorizontalAlign="Center" />
								<ItemStyle Width="30px" HorizontalAlign="Center" />
							</telerik:GridBoundColumn>

							<telerik:GridTemplateColumn HeaderText="Title" UniqueName="title">
								<ItemTemplate>
									<asp:LinkButton ToolTip="Edit menu items" ID="lnkEditItems" OnClick="EditItems" runat="server" Text='<%# string.IsNullOrEmpty(Eval("title").ToString()) ? "Edit" : Eval("title") %>' ForeColor="#1b3e91" CommandArgument='<%# Eval("id")%>'></asp:LinkButton>
								</ItemTemplate>
								<HeaderStyle HorizontalAlign="Left" />
								<ItemStyle HorizontalAlign="Left" />
							</telerik:GridTemplateColumn>

							<telerik:GridTemplateColumn HeaderText="Promoted Item" UniqueName="promotedlItem">
								<ItemTemplate>
									<asp:Image ImageUrl="../../Images/Dismissible_True.png" runat="server" Visible='<%# Eval("IsPromoted")%>' />
								</ItemTemplate>
								<HeaderStyle HorizontalAlign="Center" />
								<ItemStyle HorizontalAlign="Center" />
							</telerik:GridTemplateColumn>

							<telerik:GridBoundColumn HeaderText="Tag" DataField="tag">
								<HeaderStyle  HorizontalAlign="Left" />
								<ItemStyle  HorizontalAlign="Left" />
							</telerik:GridBoundColumn>

							<telerik:GridBoundColumn HeaderText="Template" DataField="template">
								<HeaderStyle  HorizontalAlign="Left" />
								<ItemStyle  HorizontalAlign="Left" />
							</telerik:GridBoundColumn>

							<telerik:GridTemplateColumn>
								<ItemTemplate>
									<asp:LinkButton ToolTip="Edit menu settings" ID="lnkEditMenu" OnClick="EditMenu" runat="server" Text='Edit Menu' ForeColor="#1b3e91" CommandArgument='<%# Eval("id")%>'></asp:LinkButton>
								</ItemTemplate>
								<HeaderStyle Width="100px" HorizontalAlign="Center" />
								<ItemStyle Width="100px" HorizontalAlign="Center" />
							</telerik:GridTemplateColumn>


							<telerik:GridTemplateColumn>
								<ItemTemplate>
									<asp:LinkButton ToolTip="Copy" ID="lnkCopy" OnClick="CopyMenu" runat="server" Text="Copy" ForeColor="#1b3e91" CommandArgument='<%# Eval("id")%>'></asp:LinkButton>
								</ItemTemplate>
								<HeaderStyle Width="75px" HorizontalAlign="Center" />
								<ItemStyle Width="75px" HorizontalAlign="Center" />
							</telerik:GridTemplateColumn>

							<telerik:GridTemplateColumn>
								<ItemTemplate>
									<asp:ImageButton ID="btnRemoveMenu" runat="server" ImageUrl="~/Images/delete.png" Height="16px" Width="16px" OnClick="RemoveMenu" ToolTip="Remove Menu" CommandArgument='<%# Eval("id")%>' />
								</ItemTemplate>
								<HeaderStyle Width="75px" HorizontalAlign="Right" />
								<ItemStyle Width="75px" HorizontalAlign="Right" />
							</telerik:GridTemplateColumn>
						</Columns>
					</MasterTableView>
				</telerik:RadGrid>
			</div>
			<div class="clearfix editorfooter">
				<div class="fl">
					<asp:Button ID="btnAddMenu" runat="server" Text="Add Menu"  />
				</div>
				<div class="fr">
					<asp:Button ID="btnPreview" runat="server" Text="Preview" />
					&nbsp;&nbsp;
					<asp:Button ID="btnPublish" runat="server" Text="Publish" OnClientClick="return confirm('Save and publish changes?');" />
					&nbsp;&nbsp;
					<asp:Button ID="btnSave" runat="server" Text="Save" OnClientClick="return confirm('Save changes and return to the main menu?');" />
					&nbsp;&nbsp;
					<asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClientClick="return confirm('Cancel changes and return to the main menu without saving?');" />
				</div>
			</div>

		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnAddMenu" />
		</Triggers>
	</asp:UpdatePanel>

	<asp:UpdatePanel ID="pnlEditor" runat="server" Visible="False" UpdateMode="Always">
		<ContentTemplate>
			<div class="editorContainer">
				<div class="editorTitle">
					<asp:Label ID="lblTitle" runat="server" Text="MENU DETAIL" CssClass="editorTitleText"></asp:Label></div>

				<div class="editor">
					<uc1:MenuDetails ID="mdMenuDetailsMain" runat="server" Visible="true" />
				</div>

				<div class="clearfix editorfooter">
					<div class="fl">
						<asp:Button ID="btnMenuPrev" runat="server" Text="Prev" EnableViewState="False" />
						&nbsp;
						<asp:Button ID="btnMenuNext" runat="server" Text="Next" EnableViewState="False" />
						&nbsp;
										<asp:Label ID="lblMenuPageNumber" runat="server" Text="X of Y" CssClass="labelPagerText" />
					</div>
					<div class="fr">
						<input type="button" name="btnClientOK" value="OK" onclick="CheckPromotedItems();" id="btnClientOK" class="normalButton ">
                        <div style="display:none;"><asp:Button ID="btnOK" runat="server" OnClick="btnOK_Click" Text="OK" /></div>
                        &nbsp;
						<asp:Button ID="btnCancelEdit" runat="server" Text="Cancel" OnClientClick="return confirm('Continue without saving?');" />
					</div>
				</div>
                <div />
                <div class="editor">
                    &nbsp;
                    <asp:Label ID="assignedtosectionlabel" Text="Assigned to:" runat="server" CssClass="dataText"/>
                    &nbsp;
                    <uc1:MenuAssignedTo ID="menuAssignedTo" runat="server" Visible="true" />
                </div>
                </div>

		<%--	</div>--%>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnOK" />
			<asp:PostBackTrigger ControlID="btnCancelEdit" />
			<asp:PostBackTrigger ControlID="btnPreview" />


			<asp:AsyncPostBackTrigger ControlID="btnMenuPrev" EventName="click" />
			<asp:AsyncPostBackTrigger ControlID="btnMenuNext" EventName="click" />
		</Triggers>
	</asp:UpdatePanel>

    <div id="popupErrorMessage" class="modal" tabindex="-1" data-backdrop="static" role="dialog">
        <div id="import-progress-container" class="modal-dialog modal-sm" role="document">
            <div class="modal-content" style="background: #f4f4f2">
                <div class="modal-body">
                    <div style="display: inline-block; height: 50px; text-align:center; vertical-align: middle; padding-top: 10px; padding-bottom: 10px;">
                        <label id="lblErrorMessage" class="labelText"></label>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-default" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>

	<asp:UpdatePanel ID="pnlItemEditor" runat="server" Visible="False" UpdateMode="Conditional">
		<ContentTemplate>
			<div class="editorTitle"><asp:Label ID="lblMenuInfo" CssClass="editorTitleText" runat="server" Text="Menu Info:" /></div>
			<div class="pageToolbar clearfix">

				<div class="fl">
				    <div id="sortAttribute">
			            <uc2:ItemAttribute ID="itemSortAttribute" runat="server"  />
	                </div>
					<div id="ContinueMenuControls" runat="server">
						<asp:Label ID="lblContinueMenu" runat="server" CssClass="dataText" Text="Continue Menu:" />
						&nbsp;
                        <uc1:MenuPrompt runat="server" id="ddlContinueMenu" ShowGoToNext="false" ShowAdd="false" />
					</div>
                    <asp:Panel runat="server" Visible="false" id="panSecondaryMenu">
                        <asp:CheckBox runat="server" id="chkNoThanksMenu" Text="No Thanks Menu" CssClass="labelText" OnCheckedChanged="chkNoThanksMenu_CheckedChanged" AutoPostBack="true" />
                        <asp:Panel runat="server" Visible="false" id="panNoThanksMenu">
                            <div>
                                <asp:Label ID="Label8" runat="server" CssClass="dataText" Text="No Thanks Menu:" />
						        &nbsp;
                                <uc1:MenuPrompt runat="server" id="ddlNoThanksMenu" ShowGoToNext="false" ShowAdd="false" />
                            </div>
                        </asp:Panel>
                    </asp:Panel>
					<div id="EditMinMaxControls" runat="server">
						<asp:Label ID="lblMinQuantity" runat="server" CssClass="dataText" Text="Included Quantity:" />
						&nbsp;
						<asp:TextBox ID="txtMinQuantity" runat="server" CssClass="dataText" MaxLength="2" Width="37px" OnTextChanged="txtMinQuantity_TextChanged"></asp:TextBox>
						&nbsp;
						<asp:Label ID="lblMaxQuantity" runat="server" CssClass="dataText" Text="Maximum Quantity:" />
						&nbsp;
					   <asp:TextBox ID="txtMaxQuantity" runat="server" CssClass="dataText" MaxLength="3" Width="37px" OnTextChanged="txtMaxQuantity_TextChanged"></asp:TextBox>
					</div>

                    <div id="DDMDMenuControls" runat="server">
						<asp:Label ID="DMD" runat="server" CssClass="dataText" Text="Background DMD:" />
						&nbsp;
                        <asp:DropDownList ID="ddlBackgroundDMD" runat="server" CssClass="dataText" />
					</div>
				</div>

				<div class="fr">
					<asp:Button ID="btnQuickSort" runat="server" Text="Reorder by Name" OnClick="btnQuickSort_Click" />
				</div>
				<div class="fr">
					<asp:Button ID="btnDeleteAll" runat="server" Text="Delete All"  OnClick="btnDeleteAll_Click" OnClientClick="return confirm('Are you sure you want to delete all menu items?');"/>
				</div>

				<div id="divMenuBundle" class="fl" runat="server" visible="false">
					<br />
					<table style="width: 100%; text-align: left">
						<tr>
							<td colspan="2">
								Bundle Settings:
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblMenuBundle_Enabled" runat="server" Text="Enabled:" CssClass="labelText" EnableViewState="False" ></asp:Label></td>
							<td>
								<asp:CheckBox ID="chkMenuBundle_Enabled" runat="server" EnableViewState="False" /></td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblMenuBundle_Language" runat="server" Text="Language:" CssClass="labelText" EnableViewState="False"></asp:Label>
							</td>
							<td>
								<asp:DropDownList ID="ddlMenuBundle_Language" runat="server" CssClass="dataText" DataSourceID="LanguageDataSource" DataTextField="name" DataValueField="name" Width="100px" AutoPostBack="True" OnSelectedIndexChanged="ddlMenuBundle_Language_SelectedIndexChanged" EnableViewState="True" CausesValidation="True" />
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblMenuBundle_Text" runat="server" Text="Bundle Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtMenuBundle_Text" runat="server" CssClass="dataText" Columns="64" MaxLength="150" EnableViewState="False" />
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblMenuBundle_Description" runat="server" Text="Bundle Description:" CssClass="labelText" EnableViewState="False"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtMenuBundle_Description" runat="server" CssClass="dataText" Columns="64" MaxLength="500" EnableViewState="False" />
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblMenuBundle_Image" runat="server" Text="Image:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
							<td>
								<asp:DropDownList ID="ddlMenuBundle_Image" runat="server" CssClass="dataText" DataTextField="FileName" DataValueField="FileName" AutoPostBack="True" OnSelectedIndexChanged="ddlMenuBundle_Image_SelectedIndexChanged"/>&nbsp;&nbsp;
											<uc1:ImagePopUpPreview ID="ddlMenuBundle_ImagePreview" runat="server" Visible="true" />
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblMenuBundle_Alcohol" runat="server" Text="Alcohol:" CssClass="labelText" EnableViewState="False" ></asp:Label></td>
							<td>
								<asp:CheckBox ID="chkMenuBundle_Alcohol" runat="server" EnableViewState="False" /></td>
						</tr>
							<tr>
								<td>
									<asp:Label ID="lblMenuBundle_DayPart" runat="server" Text="Day Part:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								<td>
									<asp:DropDownList ID="ddlMenuBundle_DayPart" runat="server" CssClass="dataText" DataSourceID="DayPartsDataSource" DataTextField="name" DataValueField="name" EnableViewState="False" />
								</td>
							</tr>
						<tr>
							<td>
								<asp:Label ID="lblMenuBundle_AddItem" runat="server" Text="Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
							<td>
                                <uc1:ItemPrompt runat="server" id="ddlMenuBundle_AddItem" IsRequired="false" ShowLookupOnlyItems="false" AutoPostBacK="false" ShowReceiptText="true"
                                    LoadEmptyRow="true" CacheOK="true" />
								&nbsp;
								<asp:Button ID="btnMenuBundle_AddItem" runat="server" Text="Add Item" OnClick="btnMenuBundle_AddItem_Click" />
								&nbsp;
								<asp:Label ID="lblMenuBundle_AddItem_Error" runat="server" CssClass="dataText Red" EnableViewState="False"></asp:Label>
							</td>
						</tr>
						<tr>
							<td colspan ="2">									
								<telerik:RadGrid 
									ID="rgMenuBundle_Items" 
									runat="server" 
									Width="100%" 
									AllowSorting="True" 
									AutoGenerateColumns="False" 
									Skin="NEXTEP"
									GridLines="Horizontal" 
									OnItemCommand="rgMenuBundle_Items_ItemCommand">
									<ClientSettings>
										<Scrolling AllowScroll="True" UseStaticHeaders="true" SaveScrollPosition="false" ScrollHeight="" />                        
									</ClientSettings>
									<MasterTableView ShowHeadersWhenNoRecords="true" DataKeyNames="posid" >
										<SortExpressions>
											<telerik:GridSortExpression FieldName="POSID" SortOrder="Ascending" />
										</SortExpressions>
										<Columns>
											<telerik:GridBoundColumn HeaderText="POSID" DataField="posid" Visible="true"><HeaderStyle Width="40%" /> </telerik:GridBoundColumn>
											<telerik:GridBoundColumn HeaderText="Name" DataField="name" Visible="true"><HeaderStyle Width="40%" /> </telerik:GridBoundColumn>
											<telerik:GridTemplateColumn UniqueName="deleteColumn">
												<ItemTemplate>
													<asp:ImageButton ID="btnDeleteItem" runat="server" CommandName="DeleteItem" CommandArgument='<%# Eval("posid")%>' CausesValidation="false" ForeColor="#1B3E91" ImageUrl="~/Images/Delete.png" AlternateText="Remove"></asp:ImageButton>
												</ItemTemplate>
											</telerik:GridTemplateColumn>
										</Columns>
										<NoRecordsTemplate>
											<div>No items have been added yet</div> 
										</NoRecordsTemplate>
									</MasterTableView>
								</telerik:RadGrid>
							</td>
						</tr>
					</table>
				</div>
            </div>

			<div class="editor">
				<telerik:RadGrid ID="grdMenuItems" runat="server" OnNeedDataSource="grdMenuItems_NeedDataSource"
					OnItemDataBound="grdMenuItems_OnItemDataBound"
					OnRowDrop="grdMenuItems_OnRowDrop"
					OnDataBound="grdMenuItems_DataBound">
					<ClientSettings AllowRowsDragDrop="true">
						<Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
						<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
						<ClientEvents OnGridCreated="SetGridSize" />
					</ClientSettings>
					<MasterTableView AutoGenerateColumns="False" DataKeyNames="buttonnumber,enabled,buttontype,buttonposid" TableLayout="Fixed"
						ClientDataKeyNames="buttonnumber,enabled,buttontype,buttonposid" NoMasterRecordsText="No Menu Items Found!">
						<SortExpressions>
							<telerik:GridSortExpression FieldName="buttonnumber" SortOrder="Ascending" />
						</SortExpressions>
						<Columns>
							<telerik:GridDragDropColumn HeaderStyle-Width="16px" />

							<telerik:GridTemplateColumn HeaderText="Off/On">
								<ItemTemplate>
									<asp:ImageButton ID="lnkEnable" runat="server" ImageUrl="~/Images/enable.png" OnClick="lnkEnable_Click" CommandArgument='<%# Eval("buttonnumber")%>' CausesValidation="False"
										AlternateText='<%# Eval("enabled") %>' />
								</ItemTemplate>
								<ItemStyle HorizontalAlign="Left" Width="50px" />
								<HeaderStyle Width="50px" />
							</telerik:GridTemplateColumn>

							<telerik:GridBoundColumn DataField="buttonnumber">
								<ItemStyle HorizontalAlign="Left" Width="25px" />
								<HeaderStyle Width="25px" />
							</telerik:GridBoundColumn>

							<telerik:GridTemplateColumn HeaderText="Button Type">
								<ItemTemplate>
									<asp:DropDownList ID="ddlButtonType" CssClass="dataText" runat="server" DataTextField="buttontype" DataValueField="buttontype" DataSourceID="ButtonTypesDataSource" OnSelectedIndexChanged="ddlButtonType_SelectedIndexChanged" AutoPostBack="True" />
								</ItemTemplate>
								<ItemStyle HorizontalAlign="Left" Width="150px" />
								<HeaderStyle HorizontalAlign="Left" Width="150px" />
							</telerik:GridTemplateColumn>

							<telerik:GridTemplateColumn>
								<ItemTemplate>
									<asp:LinkButton ID="lnkEditMenuItem" runat="server" CausesValidation="true" OnClick="lnkEditMenuItem_Click" Text='<%# string.IsNullOrEmpty(Eval("buttontext").ToString()) ? "Edit" : Eval("buttontext")%>' CommandArgument='<%# Eval("buttonnumber")%>' PostBackUrl="~/web/MenuManagement/Menus.aspx?"></asp:LinkButton>
								</ItemTemplate>
							</telerik:GridTemplateColumn>
						</Columns>
					</MasterTableView>
				</telerik:RadGrid>
			</div>

			<div class="clearfix editorfooter">
				<div class="fl">
					<asp:Button ID="btnMenuItemsPrev" runat="server" Text="Prev" EnableViewState="False" />
					&nbsp;
						<asp:Button ID="btnMenuItemsNext" runat="server" Text="Next" EnableViewState="False" />
					&nbsp;
				<asp:Label ID="lblMenuItemsPageNumber" runat="server" Text="X of Y" CssClass="labelPagerText" />
					&nbsp;&nbsp;
						<asp:Button ID="btnAddMenuItem" runat="server" Text="Add Menu Item" />
				</div>
				<div class="fr">
					<asp:Button ID="btnMenuItemsOk" OnClick="btnMenuItemsOk_Click" runat="server" Text="OK" EnableViewState="False" />
					&nbsp;
						<asp:Button ID="btnMenuItemsCancel" OnClick="btnMenuItemsCancel_Click" runat="server" Text="Cancel" OnClientClick="return confirm('Continue without saving?');" EnableViewState="False" />
				</div>
			</div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnMenuItemsOk" />
			<asp:PostBackTrigger ControlID="btnMenuItemsCancel" />
			<asp:PostBackTrigger ControlID="btnQuickSort" />
		</Triggers>
	</asp:UpdatePanel>

	<asp:UpdatePanel ID="pnlButtonEditor" runat="server" Visible="False" UpdateMode="Always">
		<ContentTemplate>
            <div style="display:none"><asp:Button ID="btnAddMenuPopup" runat="server" /></div>
			<asp:Panel ID="pnlPopupMenuContainer" runat="server" Visible="false">
				<cc1:ModalPopupExtender ID="mpeAddMenuPopup" runat="server" PopupControlID="pnlPopupMenu"
					BackgroundCssClass="modalBackground" OkControlID="btnPopMenuOK" CancelControlID="btnPopupMenuCancel"
					Drag="true" PopupDragHandleControlID="trMenuPopupTitleBar" TargetControlID="btnAddMenuPopup">
				</cc1:ModalPopupExtender>

				<asp:Panel ID="pnlPopupMenu" runat="server" Style="display: none">
					<div class="editorContainer" style="width: 500px;">
						<div class="editorTitle" id="trMenuPopupTitleBar">
							<asp:Label ID="Label6" runat="server" Text="ADD MENU" CssClass="editorTitleText"></asp:Label>
						</div>

						<div class="editor">
							<uc1:MenuDetails ID="mdMenuDetailsPopup" runat="server" Visible="true" />
						</div>

						<div class="clearfix editorfooter">
							<div class="fr">
								<asp:Button ID="btnPopMenuOK" UseSubmitBehavior="False" runat="server" Text="OK" />
								&nbsp;
								<asp:Button ID="btnPopupMenuCancel" runat="server" Text="Cancel" />
							</div>
						</div>
					</div>
				</asp:Panel>
			</asp:Panel>
            <asp:Panel ID ="pnlEditorContainer" runat="server">
                <div class="editorContainer">
				    <div class="editorTitle">
					    <asp:Label ID="lblButtonEditorTitle" runat="server" Text="Edit Button - [Button type]" CssClass="editorTitleText" EnableViewState="True"></asp:Label>
				    </div>

				    <div>
					    <asp:Label ID="lblButtonEditorError" runat="server" CssClass="dataText Red" EnableViewState="False"></asp:Label>
					    <asp:Label ID="lblError" runat="server" CssClass="dataText Red" EnableViewState="False"></asp:Label>
				    </div>

				    <div class="editor">
					    <asp:Panel ID="btCheckOut" runat="server">
						    <table style="width: 100%;">
							    <colgroup>
								    <col width="200px" />
								    <col width="100px" />
								    <col width="200px" />
								    <col width="100px" />
							    </colgroup>
							    <tr>
								    <td>
									    <asp:Label ID="lblCheckOut_DineIn" runat="server" Text="Dine In:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkCheckOut_DineIn" runat="server" EnableViewState="False" /></td>
								    <td>
									    <asp:Label ID="lblCheckOut_Cash" runat="server" Text="Cash:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkCheckOut_Cash" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblCheckOut_TakeOut" runat="server" Text="Take Out:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkCheckOut_TakeOut" runat="server" EnableViewState="False" /></td>
								    <td>
									    <asp:Label ID="lblCheckOut_Credit" runat="server" Text="Credit:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkCheckOut_Credit" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td></td>
								    <td></td>
								    <td>
									    <asp:Label ID="lblCheckOut_Debit" runat="server" Text="Debit:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkCheckOut_Debit" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td></td>
								    <td></td>
								    <td>
									    <asp:Label ID="lblCheckOut_Coupon" runat="server" Text="Coupon / Voucher:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkCheckOut_Coupon" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td></td>
								    <td></td>
								    <td>
									    <asp:Label ID="lblCheckOut_Loyalty" runat="server" Text="Loyalty:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkCheckOut_Loyalty" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td></td>
								    <td></td>
								    <td>
									    <asp:Label ID="lblCheckOut_RoomCharge" runat="server" Text="Room Charge:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkCheckOut_RoomCharge" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td></td>
								    <td></td>
								    <td>
									    <asp:Label ID="lblCheckOut_Counter" runat="server" Text="Counter:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkCheckOut_Counter" runat="server" EnableViewState="False" /></td>
							    </tr>
						    </table>
					    </asp:Panel>
<%-- LESS MORE --%>
					    <asp:Panel ID="btLessMore" runat="server">
                            <uc1:LessMore runat="server" id="btnLessMore" />
					    </asp:Panel>
<%-- None Less Normal --%>
					    <asp:Panel ID="btSelectNLN" runat="server">
						    <table style="width: 100%;">
							    <colgroup>
								    <col width="100px" />
								    <col width="500px" />
							    </colgroup>
							    <tr>
								    <td>
									    <asp:Label ID="lblSelectNLN_NoneItem" runat="server" Text="None Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
                                        <uc1:ItemPrompt runat="server" id="ddlSelectNLN_NoneItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                                            LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="None Item is required." CacheOK="true" />
									    &nbsp;<asp:DropDownList ID="ddlSelectNLN_NoneItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                                        &nbsp;  &nbsp;  &nbsp;
                                        <asp:Label ID="Label9" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                        &nbsp;
                                        <asp:Label ID="lblSelectNLN_NoneItemButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblSelectNLN_LessItem" runat="server" Text="Less Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
                                            <uc1:ItemPrompt runat="server" id="ddlSelectNLN_LessItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                                            LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="Less Item is required." CacheOK="true" />
									    &nbsp;<asp:DropDownList ID="ddlSelectNLN_LessItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                                                                                &nbsp;  &nbsp;  &nbsp;
                                        <asp:Label ID="Label10" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                        &nbsp;
                                        <asp:Label ID="lblSelectNLN_LessItemButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblSelectNLN_NormalItem" runat="server" Text="Normal Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>

                                        <uc1:ItemPrompt runat="server" id="ddlSelectNLN_NormalItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                                            LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="Normal Item is required." CacheOK="true" />
									    &nbsp;<asp:DropDownList ID="ddlSelectNLN_NormalItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                                                                                                                        &nbsp;  &nbsp;  &nbsp;
                                        <asp:Label ID="Label11" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                        &nbsp;
                                        <asp:Label ID="lblSelectNLN_NormalItemButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblSelectNLN_ShowPrice" runat="server" Text="Show Price:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkSelectNLN_ShowPrice" runat="server" />
								    </td>
							    </tr>
						    </table>
					    </asp:Panel>
<%-- None Normal Double --%>
					    <asp:Panel ID="btSelectNND" runat="server">
						    <table style="width: 100%;">
							    <colgroup>
								    <col width="100px" />
								    <col width="500px" />
							    </colgroup>
							    <tr>
								    <td>
									    <asp:Label ID="Label1" runat="server" Text="None Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
                                        <uc1:ItemPrompt runat="server" id="ddSelectNND_NoneItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                                            LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="None Item is required." CacheOK="true" />
									    &nbsp;<asp:DropDownList ID="ddSelectNND_NoneItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                                        &nbsp;  &nbsp;  &nbsp;
                                        <asp:Label ID="Label13" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                        &nbsp;
                                        <asp:Label ID="lbl_NND_NoneItem_ButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="Label2" runat="server" Text="Normal Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
                                        <uc1:ItemPrompt runat="server" id="ddSelectNND_NormalItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                                            LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="Normal Item is required." CacheOK="true" />
									    &nbsp;<asp:DropDownList ID="ddSelectNND_NormalItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
                                        &nbsp;  &nbsp;  &nbsp;
                                        <asp:Label ID="Label14" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                        &nbsp;
                                        <asp:Label ID="lbl_NND_NormalItem_ButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="Label3" runat="server" Text="Double Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
                                        <uc1:ItemPrompt runat="server" id="ddSelectNND_DoubleItem" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                                            LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" ErrorMessage="Double Item is required." CacheOK="true" />
									    &nbsp;<asp:DropDownList ID="ddSelectNND_DoubleItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList></td>
                                        &nbsp;  &nbsp;  &nbsp;
                                        <asp:Label ID="Label15" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                        &nbsp;
                                        <asp:Label ID="lbl_NND_DoubleItem_ButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="Label4" runat="server" Text="Show Price:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkSelectNND_ShowPrice" runat="server" />
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="Label5" runat="server" Text="Portion:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:DropDownList ID="ddSelectNND_Portion" runat="server">
										    <asp:ListItem>Whole</asp:ListItem>
										    <asp:ListItem>Left</asp:ListItem>
										    <asp:ListItem>Right</asp:ListItem>
									    </asp:DropDownList></td>
							    </tr>
						    </table>
					    </asp:Panel>
<%-- SELECT ONE --%>
					    <asp:Panel ID="btSelectOne" runat="server">
						    <table style="width: 100%;">
							    <tr>
								    <td>
									    <asp:Label ID="Label7" runat="server" Text="Use Menu Genie:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkSelectOne_Filter" runat="server" AutoPostBack="true" OnCheckedChanged="chkSelectOne_Filter_CheckedChanged" />
                                    </td>
							    </tr>
							    <tr id="trSelectOne_SelectItem" runat="server">
								    <td>
									    <asp:Label ID="lblSelectOne_Item" runat="server" Text="Item:" CssClass="labelText" EnableViewState="False"></asp:Label>
								    </td>
								    <td>
								        <uc1:ItemPrompt runat="server" id="ddlSelectOne_Item" ShowLookupOnlyItems="false" AutoPostBacK="true" ShowReceiptText="true"
                                            LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged"   ErrorMessage="Item is required." CacheOK="true"/>
									    &nbsp;<asp:DropDownList ID="ddlSelectOne_Item_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>&nbsp;
                                        <asp:Image ID="imgValidItemType" runat="server" Visible="false" ImageUrl="~/Images/Warning.png" ToolTip="Item is not correct type for selected button type." />
                                         &nbsp;  &nbsp;  &nbsp;
                                        <asp:Label ID="Label16" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                        &nbsp;
                                        <asp:Label ID="lblbtSelectOneButtonText" runat="server" Text="" CssClass="labelText" EnableViewState="False"></asp:Label>
								    </td>
							    </tr>
                                <tr>
                                    <td colspan="2">
                                        <uc1:MenuFilters id="selectOneFilters" runat="server" ShowRecepeAndSuggested="true"></uc1:MenuFilters>
                                    </td>
                                </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblSelectOne_ShowPrice" runat="server" Text="Show Price:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkSelectOne_ShowPrice" runat="server" EnableViewState="False" /></td>
							    </tr>

							    <tr>
								    <td>
									    <asp:Label ID="lblSelectOne_SelectQuantity" runat="server" Text="Select Quantity:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkSelectOne_SelectQuantity" runat="server" EnableViewState="False" /></td>
							    </tr>
                                <tr id="trSelectOne_Highlight" runat="server" visible="false">
								    <td>
									    <asp:Label ID="lblSelectOne_Highlight" runat="server" Text="Highlight:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkSelectOne_Highlight" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr id="trSelectOne_AutoMod" runat="server" visible="false">
								    <td>
									    <asp:Label ID="Label17" runat="server" Text="Add Suggested Modifiers:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkSelectOne_AutoMod" runat="server" EnableViewState="False" ToolTip="When enabled, this button will add all of the suggested modifiers to the order for the current item. If no suggested modifiers exist then the current item will be added instead." /></td>
							    </tr>
							    <tr id="trSelectOne_NextMenu" runat="server">
								    <td>
									    <asp:Label ID="lblSelectOne_NextMenu" runat="server" Text="Next Menu:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
                                        <uc1:MenuPrompt runat="server" id="ddlSelectOne_NextMenu" ShowGoToNext="true" ShowAdd="true" />
								    </td>
							    </tr>
						    </table>
					    </asp:Panel>
<%-- SELECT NE --%>
					    <asp:Panel ID="pnlSelectNE" runat="server">
                            <uc1:SelectNE runat="server" id="btnSelectNE" />
					    </asp:Panel>
<%-- MENU BUTTON --%>
					    <asp:Panel ID="btMenuButton" runat="server">
						    <table style="width: 100%; text-align: left">
							    <colgroup>
								    <col width="100px" />
								    <col width="500px" />
							    </colgroup>
							    <tr>
								    <td>
									    <asp:Label ID="lblMuliMenuButton_ButtonText" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:DropDownList ID="ddlMenuButton_Language" runat="server" CssClass="dataText" DataSourceID="LanguageDataSource" DataTextField="name" DataValueField="name" Width="100px" AutoPostBack="True" OnSelectedIndexChanged="ddlMenuButton_Language_SelectedIndexChanged" EnableViewState="True" CausesValidation="True" /><br />
									    <asp:TextBox ID="txtMenuButton_ButtonText" runat="server" CssClass="dataText" Columns="64" MaxLength="50" EnableViewState="False" />
								    </td>
							    </tr>
                                <tr>
                                    <td>
                                        <asp:Label ID="menuButton_DescriptionLabel" runat="server" Text="Button Description:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                    </td>
                                    <td>
                                        <asp:TextBox ID="menuButton_DescriptionTextBox" runat="server" CssClass="dataText" Columns="64" MaxLength="50" EnableViewState="False" />
                                    </td>
                                </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblMenuButton_Image" runat="server" Text="Image:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:DropDownList ID="ddlMenuButton_Image" runat="server" CssClass="dataText" DataTextField="FileName" DataValueField="FileName" AutoPostBack="True" OnSelectedIndexChanged="ddlMenuButton_Image_SelectedIndexChanged" CausesValidation="True" />&nbsp;&nbsp;
												    <uc1:ImagePopUpPreview ID="ImagePopUpPreview1" runat="server" Visible="true" />
								    </td>
							    </tr>
                                <tr>
								    <td>
									    <asp:Label ID="menuButton_backgroundImageLabel" runat="server" Text="Background Image:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:DropDownList ID="menuButton_bgImageDropDown" runat="server" CssClass="dataText" DataTextField="FileName" DataValueField="FileName" AutoPostBack="True" OnSelectedIndexChanged="menuButton_bgImage_SelectedIndexChanged"  CausesValidation="True" />&nbsp;&nbsp;
												    <uc1:ImagePopUpPreview ID="menuButton_bgImagePopUpPreview" runat="server" Visible="true" />
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblMenuButton_ShowPrice1" runat="server" Text="Show Price 1:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkMenuButton_ShowPrice1" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblMenuButton_ShowPrice2" runat="server" Text="Show Price 2:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkMenuButton_ShowPrice2" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblMenuButton_ShowPrice3" runat="server" Text="Show Price 3:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkMenuButton_ShowPrice3" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblMenuButton_ShowDescription" runat="server" Text="Show Description:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkMenuButton_ShowDescription" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr id="trMenuButton_Highlight" runat="server" visible="false">
								    <td>
									    <asp:Label ID="lblMenuButton_Highlight" runat="server" Text="Highlight:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkMenuButton_Highlight" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblMenuButton_DayPart" runat="server" Text="Day Part:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:DropDownList ID="ddlMenuButton_DayPart" runat="server" CssClass="dataText" DataSourceID="DayPartsDataSource" DataTextField="name" DataValueField="name" EnableViewState="False" />
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblMenuButton_NextMenu" runat="server" Text="Next Menu:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
                                        <uc1:MenuPrompt runat="server" id="ddlMenuButton_NextMenu" ShowGoToNext="true" ShowAdd="true" />
								    </td>
							    </tr>
							    <tr id="trMenuButton_visibility" runat="server" style="padding-top: 10px;">
								    <td style="vertical-align: top;">
									    <asp:Label ID="Label12" runat="server" Text="Menu Visibility:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <table style="width: 100%">
										    <tr>
											    <td style="vertical-align: top; width: 150px;">
												    <!--show checkboxes for different visibilities-->
												    <asp:CheckBox ID="chkmbVisibleKiosk" Text="Kiosk" runat="server" EnableViewState="False" CssClass="dataText" onchange="kioskChecked();" />
												    <br />
												    <asp:CheckBox ID="chkmbVisibleOnline" Text="Online Ordering" runat="server" EnableViewState="False" CssClass="dataText" />
												    <br />
												    <asp:CheckBox ID="chkmbVisibleMobile" Text="Mobile" runat="server" EnableViewState="False" CssClass="dataText" />
											    </td>
											    <td style="margin-left: 10px; position:relative;" >

												    <div class="KioskDevices" runat="server" id="tdKioskDevices">
													    <asp:CheckBoxList ID="chblKioskDevices" runat="server" ></asp:CheckBoxList>
												    </div>
											    </td>
										    </tr>
									    </table>
								    </td>
							    </tr>
                                <tr id="mbMenuDiscountsRow" runat="server">
                                    <td colspan="2">
                                        <table style="width: 100%; text-align: left">
                                            <tr>
                                                <td colspan="2" class="editorTitle">
                                                    <asp:Label ID="TitleText" runat="server" CssClass="editorTitleText" Text="Menu Discount" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblMenuDiscount_Discount" runat="server" CssClass="dataText" Text="Discount:" />
                                                </td>
                                                <td>
                                                    <asp:DropDownList ID="ddlMenuDiscount" runat="server" CssClass="dataText">
                                                        <asp:ListItem Text="None" Value="" />
                                                    </asp:DropDownList>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
			                                        <asp:Label ID="lblMenuDiscount_DiscountText" runat="server" Text="Discount Challenge Prompt:" CssClass="labelText" EnableViewState="False"></asp:Label>
                                                    <br />
                                                    <asp:Label ID="lblMenuDiscount_DiscountTextHelper" runat="server" Text="(leave blank for no prompt)" CssClass="labelText" EnableViewState="False"></asp:Label>
                                                </td>
			                                    <td>
				                                    <asp:TextBox ID="txtMenuDiscount_DiscountText" runat="server" CssClass="dataText" Rows="3" Columns="100" MaxLength="100" EnableViewState="False" />
			                                    </td>
                                            </tr>
											<tr>
												<td>
													<asp:Label ID="lblMenuDiscount_EmployeeNumber" runat="server" Text="Employee Number Entry:" CssClass="labelText" EnableViewState="False"></asp:Label>
												</td>
												<td>
													<asp:CheckBox ID="chkMenuDiscount_EmployeeNumber" runat="server" EnableViewState="False" /></td>
												</td>
											</tr>
                                        </table>
                                    </td>
                                </tr>
							    <tr>
								    <td colspan="2">
									    <uc1:ButtonActions ID="mbButtonActions" runat="server"></uc1:ButtonActions>
								    </td>
							    </tr>
						    </table>
					    </asp:Panel>
<%-- MULTI MENU BUTTON --%>
                        <asp:Panel ID="btMultiMenuButton" runat="server">
						    <table style="width: 100%; text-align: left">
							    <colgroup>
								    <col width="100px" />
								    <col width="500px" />
							    </colgroup>
							    <tr>
								    <td>
									    <asp:Label ID="lblMultiMenuButton_ButtonText" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:DropDownList ID="ddlMultiMenuButton_Language" runat="server" CssClass="dataText" DataSourceID="LanguageDataSource" DataTextField="name" DataValueField="name" Width="100px" AutoPostBack="True" OnSelectedIndexChanged="ddlMultiMenuButton_Language_SelectedIndexChanged" EnableViewState="False" CausesValidation="True" /><br />
									    <asp:TextBox ID="txtMultiMenuButton_ButtonText" runat="server" CssClass="dataText" Columns="64" MaxLength="50" EnableViewState="False" />
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblMultiMenuButton_Image" runat="server" Text="Image:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:DropDownList ID="ddlMultiMenuButton_Image" runat="server" CssClass="dataText" DataTextField="FileName" DataValueField="FileName" AutoPostBack="True" OnSelectedIndexChanged="ddlMultiMenuButton_Image_SelectedIndexChanged" CausesValidation="True" />&nbsp;&nbsp;
												    <uc1:ImagePopUpPreview ID="ImagePopUpPreview4" runat="server" Visible="true" />
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblMultiMenuButton_ShowPrice1" runat="server" Text="Show Price 1:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkMultiMenuButton_ShowPrice1" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblMultiMenuButton_ShowPrice2" runat="server" Text="Show Price 2:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkMultiMenuButton_ShowPrice2" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblMultiMenuButton_ShowPrice3" runat="server" Text="Show Price 3:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkMultiMenuButton_ShowPrice3" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblMultiMenuButton_ShowDescription" runat="server" Text="Show Description:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkMultiMenuButton_ShowDescription" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblMultiMenuButton_DayPart" runat="server" Text="Day Part:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:DropDownList ID="ddlMultiMenuButton_DayPart" runat="server" CssClass="dataText" DataSourceID="DayPartsDataSource" DataTextField="name" DataValueField="name" EnableViewState="False" />
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblMultiMenuButton_NextMenu" runat="server" Text="Next Menu:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
                                        <uc1:MenuPrompt runat="server" id="ddlMultiMenuButton_NextMenu" ShowGoToNext="true" ShowAdd="true" />
								    </td>
							    </tr>
                                <tr>
                                    <td colspan="2" visible="true" class="editor">
                                    <telerik:RadGrid  ID="MultiMenuSelectOneGrid" OnNeedDataSource="MultiMenuSelectOneGrid_NeedDataSource" OnDeleteCommand="MultiMenuSelectOneGrid_DeleteCommand"
								    OnInsertCommand="MultiMenuSelectOneGrid_InsertCommand" OnUpdateCommand="MultiMenuSelectOneGrid_UpdateCommand"
								    OnCancelCommand="MultiMenuSelectOneGrid_CancelCommand" OnItemCommand="MultiMenuSelectOneGrid_ItemCommand"
                                    OnRowDrop="MultiMenuSelectOneGrid_RowDrop" EnableViewState="true" GridLines="None"
								    Style="border: 0" runat="server" AllowPaging="false" AllowSorting="false"
								    AllowAutomaticDeletes="True" EnableLinqExpressions="false" EnableEmbeddedSkins="false"
								    Skin="NEXTEP">
                                    <ClientSettings AllowRowsDragDrop="true">
						                <Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
					                </ClientSettings>
								    <MasterTableView AutoGenerateColumns="False" DataKeyNames="buttonnumber,posid,pricelevel,showpriceflag,nextmenu" TableLayout="Auto"
									    NoMasterRecordsText="No SelectOne buttons here" ClientDataKeyNames="posid,pricelevel,showpriceflag,nextmenu" CommandItemDisplay="Bottom"
									    CommandItemSettings-ShowAddNewRecordButton="true" BorderStyle="None" InsertItemPageIndexAction="ShowItemOnCurrentPage"
									    EditMode="EditForms">
									    <Columns>
                                            <telerik:GridDragDropColumn HeaderStyle-Width="2%" />
                                            <telerik:GridTemplateColumn DataField="buttonnumber" UniqueName="buttonnumber"
											    HeaderStyle-Width="3%">
											    <ItemStyle HorizontalAlign="Left" ForeColor="#1b3e91" />
											    <ItemTemplate>
												    <%# GetButtonNumberValue(Eval("buttonnumber"))  %>
											    </ItemTemplate>
										    </telerik:GridTemplateColumn>
										    <telerik:GridTemplateColumn DataField="posid" HeaderText="Item" UniqueName="item"
											    HeaderStyle-Width="28%">
											    <ItemStyle HorizontalAlign="Left" ForeColor="#1b3e91" />
											    <ItemTemplate>
												    <%# GetPosIdValue(Eval("posid"))  %>
											    </ItemTemplate>
										    </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn DataField="pricelevel" HeaderText="Price Level" UniqueName="pricelevel"
											    HeaderStyle-Width="17%">
											    <ItemStyle HorizontalAlign="Left" ForeColor="#1b3e91" />
											    <ItemTemplate>
												    <%# GetPriceLevelValue(Eval("pricelevel"))  %>
											    </ItemTemplate>
										    </telerik:GridTemplateColumn>
										    <telerik:GridTemplateColumn DataField="showpriceflag" HeaderText="Show Price" UniqueName="showprice" HeaderStyle-Width="14%">
											    <ItemTemplate>
                                                    <%#GetShowPriceValue(Eval("showpriceflag"))%>
											    </ItemTemplate>
										    </telerik:GridTemplateColumn>
										    <telerik:GridTemplateColumn DataField="nextmenu" HeaderText="Next Menu" UniqueName="nextmenu"
											    HeaderStyle-Width="28%">
											    <ItemTemplate>
												    <%# GetNextMenuValue(Eval("nextmenu"))  %>
											    </ItemTemplate>
										    </telerik:GridTemplateColumn>
                                            <telerik:GridEditCommandColumn Visible='true' ButtonType="LinkButton" ItemStyle-Width="8%" EditText="Edit">
                                                <ItemStyle ForeColor="#1b3e91" />
                                            </telerik:GridEditCommandColumn>
										    <telerik:GridButtonColumn ItemStyle-Width="15%" ConfirmText="Delete this Select One Button?"
											    ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton" CommandName="Delete"
											    ImageUrl="~/Images/delete.png">
										    </telerik:GridButtonColumn>
									    </Columns>
									    <CommandItemSettings AddNewRecordText="Add SelectOne button" ShowAddNewRecordButton="true"
										    ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png"    />
									    <EditFormSettings UserControlName="MultiMenuSelectOneProperties.ascx" EditFormType="WebUserControl" >
										    <EditColumn UniqueName="id">
										    </EditColumn>
									    </EditFormSettings>
								    </MasterTableView>
							    </telerik:RadGrid>
                                        </td>
                                </tr>
							    <tr id="trMultiMenuButton_visibility" runat="server" style="padding-top: 10px;">
								    <td style="vertical-align: top;">
									    <asp:Label ID="lblMultiMenuVisibility" runat="server" Text="Menu Visibility:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <table style="width: 100%">
										    <tr>
											    <td style="vertical-align: top; width: 150px;">
												    <!--show checkboxes for different visibilities-->
												    <asp:CheckBox ID="chkmmbVisibleKiosk" Text="Kiosk" runat="server" EnableViewState="False" CssClass="dataText" onchange="kioskChecked();" />
												    <br />
												    <asp:CheckBox ID="chkmmbVisibleOnline" Text="Online Ordering" runat="server" EnableViewState="False" CssClass="dataText" />
												    <br />
												    <asp:CheckBox ID="chkmmbVisibleMobile" Text="Mobile" runat="server" EnableViewState="False" CssClass="dataText" />
											    </td>
											    <td style="margin-left: 10px; position:relative;" >

												    <div class="KioskDevices" runat="server" id="tdmmKioskDevices">
													    <asp:CheckBoxList ID="chblKioskDevices2" runat="server" ></asp:CheckBoxList>
												    </div>
											    </td>
										    </tr>
									    </table>
								    </td>
							    </tr>
							    <tr>
								    <td colspan="2">
									    <uc1:ButtonActions ID="mmbButtonActions" runat="server"></uc1:ButtonActions>
								    </td>
							    </tr>
						    </table>
					    </asp:Panel>
<%-- MANY ITEMS MENU BUTTON --%>
						<asp:Panel ID="btManyItemsMenuButton" runat="server">
						    <table style="width: 100%; text-align: left">
							    <colgroup>
								    <col width="100px" />
								    <col width="500px" />
							    </colgroup>
							    <tr>
								    <td>
									    <asp:Label ID= "lblManyItemsMenuButton_ButtonText" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label ></td>
								    <td>
									    <asp:DropDownList ID="ddlManyItemsMenuButton_Language" runat="server" CssClass="dataText" DataSourceID="LanguageDataSource" DataTextField="name" DataValueField="name" Width="100px" AutoPostBack="True" OnSelectedIndexChanged="ddlManyItemsMenuButton_Language_SelectedIndexChanged" EnableViewState="False" CausesValidation="True" /><br />
									    <asp:TextBox ID="txtManyItemsMenuButton_ButtonText" runat="server" CssClass="dataText" Columns="64" MaxLength="50" EnableViewState="False" />
								    </td>
							    </tr>
								<tr>
								    <td>
									    <asp:Label ID= "lblManyItemsMenuButton_ButtonDescription" runat="server" Text="Button Description:" CssClass="labelText" EnableViewState="False"></asp:Label ></td>
								    <td>
										 <asp:TextBox ID="txtManyItemsMenuButton_ButtonDescription" runat="server" CssClass="dataText" TextMode="MultiLine" Columns="64" MaxLength="150" EnableViewState="False" />
								    </td>
								</tr>
								<tr>
									<td>
										<asp:Label ID= "lblManyItemsButtonId" runat="server" Text="Button ID:" CssClass="labelText" EnableViewState="False"></asp:Label ></td>
									<td>
									    <asp:TextBox ID="txtManyItemsButtonId" runat="server" CssClass="dataText" Columns="5" MaxLength="5" EnableViewState="False" />
									</td>
								</tr>
								 <tr>
								    <td>
									    <asp:Label ID="lblManyItemsMenuButton_Image" runat="server" Text="Image:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:DropDownList ID="ddlManyItemsMenuButton_Image" runat="server" CssClass="dataText" DataTextField="FileName" DataValueField="FileName" AutoPostBack="True" OnSelectedIndexChanged="ddlManyItemsMenuButton_Image_SelectedIndexChanged" CausesValidation="True" />&nbsp;&nbsp;
												    <uc1:ImagePopUpPreview ID="ImagePopUpPreview5" runat="server" Visible="true" />
								    </td>
						        </tr>
							    <tr>
								    <td>
									    <asp:Label ID= "lblManyItemsMenuButton_DayPart" runat="server" Text="Day Part:" CssClass="labelText" EnableViewState="False"></asp:Label ></td>
								    <td>
									    <asp:DropDownList ID= "ddlManyItemsMenuButton_DayPart" runat="server" CssClass="dataText" DataSourceID="DayPartsDataSource" DataTextField="name" DataValueField="name" EnableViewState="False" />
								    </td>
							    </tr>
                                <tr>
                                    <td colspan="2" visible="true" class="editor">
                                    <telerik:RadGrid  ID= "ManyItemsMenuSelectOneGrid" OnNeedDataSource="ManyItemsMenuSelectOneGrid_NeedDataSource" OnDeleteCommand="ManyItemsMenuSelectOneGrid_DeleteCommand"
								    OnInsertCommand="ManyItemsMenuSelectOneGrid_InsertCommand" OnUpdateCommand="ManyItemsMenuSelectOneGrid_UpdateCommand"
								    OnCancelCommand="ManyItemsMenuSelectOneGrid_CancelCommand" OnItemCommand="ManyItemsMenuSelectOneGrid_ItemCommand"
                                    OnRowDrop="ManyItemsMenuSelectOneGrid_RowDrop" EnableViewState="true" GridLines="None"
								    Style="border: 0" runat="server" AllowPaging="false" AllowSorting="false"
								    AllowAutomaticDeletes="True" EnableLinqExpressions="false" EnableEmbeddedSkins="false"
								    Skin="NEXTEP">
                                    <ClientSettings AllowRowsDragDrop="true">
						                <Selecting AllowRowSelect="true" EnableDragToSelectRows="false" />
					                </ClientSettings>
								    <MasterTableView AutoGenerateColumns="False" DataKeyNames="buttonnumber,posid,pricelevel,showpriceflag,nextmenu" TableLayout="Auto"
									    NoMasterRecordsText="No SelectOne buttons here" ClientDataKeyNames="posid,pricelevel,showpriceflag,nextmenu" CommandItemDisplay="Bottom"
									    CommandItemSettings-ShowAddNewRecordButton="true" BorderStyle="None" InsertItemPageIndexAction="ShowItemOnCurrentPage"
									    EditMode="EditForms">
									    <Columns>
                                            <telerik:GridDragDropColumn HeaderStyle-Width="2%" />
                                            <telerik:GridTemplateColumn DataField="buttonnumber" UniqueName="buttonnumber"
											    HeaderStyle-Width="3%">
											    <ItemStyle HorizontalAlign="Left" ForeColor="#1b3e91" />
											    <ItemTemplate>
												    <%# GetButtonNumberValue(Eval("buttonnumber"))  %>
											    </ItemTemplate>
										    </telerik:GridTemplateColumn>
										    <telerik:GridTemplateColumn DataField="posid" HeaderText="Item" UniqueName="item"
											    HeaderStyle-Width="28%">
											    <ItemStyle HorizontalAlign="Left" ForeColor="#1b3e91" />
											    <ItemTemplate>
												    <%# GetPosIdValue(Eval("posid"))  %>
											    </ItemTemplate>
										    </telerik:GridTemplateColumn>
                                            <telerik:GridTemplateColumn DataField="pricelevel" HeaderText="Price Level" UniqueName="pricelevel"
											    HeaderStyle-Width="17%">
											    <ItemStyle HorizontalAlign="Left" ForeColor="#1b3e91" />
											    <ItemTemplate>
												    <%# GetPriceLevelValue(Eval("pricelevel"))  %>
											    </ItemTemplate>
										    </telerik:GridTemplateColumn>
										    <telerik:GridTemplateColumn DataField="showpriceflag" HeaderText="Show Price" UniqueName="showprice" HeaderStyle-Width="14%">
											    <ItemTemplate>
                                                    <%#GetShowPriceValue(Eval("showpriceflag"))%>
											    </ItemTemplate>
										    </telerik:GridTemplateColumn>
										    <telerik:GridTemplateColumn DataField="nextmenu" HeaderText="Next Menu" UniqueName="nextmenu"
											    HeaderStyle-Width="28%">
											    <ItemTemplate>
												    <%# GetNextMenuValue(Eval("nextmenu"))  %>
											    </ItemTemplate>
										    </telerik:GridTemplateColumn>
                                            <telerik:GridEditCommandColumn Visible='true' ButtonType="LinkButton" ItemStyle-Width="8%" EditText="Edit">
                                                <ItemStyle ForeColor="#1b3e91" />
                                            </telerik:GridEditCommandColumn>
										    <telerik:GridButtonColumn ItemStyle-Width="15%" ConfirmText="Delete this Select One Button?"
											    ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton" CommandName="Delete"
											    ImageUrl="~/Images/delete.png">
										    </telerik:GridButtonColumn>
									    </Columns>
									    <CommandItemSettings AddNewRecordText="Add SelectOne button" ShowAddNewRecordButton="true"
										    ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png"    />
									    <EditFormSettings UserControlName="MultiMenuSelectOneProperties.ascx" EditFormType="WebUserControl" >
										    <EditColumn UniqueName="id">
										    </EditColumn>
									    </EditFormSettings>
								    </MasterTableView>
							    </telerik:RadGrid>
                                        </td>
                                </tr>
							    <tr id= "trManyItemsMenuButton_visibility" runat ="server" style="padding-top: 10px;">
								    <td>
									    <asp:Label ID= "lblManyItemsMenuVisibility" runat="server" Text="Menu Visibility:" CssClass="labelText" EnableViewState="False"></asp:Label ></td>
								    <td style="vertical-align: top;">
									    <table style="width: 100%">
										    <tr>
											    <td style="vertical-align: top; width: 150px;">
												    <!--show checkboxes for different visibilities-->
												    <asp:CheckBox ID="chkmibVisibleKiosk" Text="Kiosk" runat="server" EnableViewState="False" CssClass="dataText" onchange="kioskChecked();" />
												    <br />
												    <asp:CheckBox ID="chkmibVisibleOnline" Text="Online Ordering" runat="server" EnableViewState="False" CssClass="dataText" />
												    <br />
												    <asp:CheckBox ID="chkmibVisibleMobile" Text="Mobile" runat="server" EnableViewState="False" CssClass="dataText" />
											    </td>
											    <td style="margin-left: 10px; position:relative;" >

												    <div class="KioskDevices" runat="server" id="tdmiKioskDevices">
													    <asp:CheckBoxList ID="chblKioskDevices3" runat="server" ></asp:CheckBoxList>
												    </div>
											    </td>
										    </tr>
									    </table>
								    </td>
									</tr>
									<tr>
								    <td colspan="2">
									    <uc1:ButtonActions ID="mibButtonActions" runat="server"></uc1:ButtonActions>
								    </td>
							    </tr>
						    </table>
					    </asp:Panel>


<%-- SELECT OTHER --%>
					    <asp:Panel ID="btSelectOther" runat="server" Visible="false">
						    <table style="width: 100%;">
							    <colgroup>
								    <col width="100px" />
								    <col width="500px" />
							    </colgroup>
							    <tr>
								    <td>
									    <asp:Label ID="lblSelectOther_ButtonText" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:DropDownList ID="ddlSelectOther_Language" runat="server" CssClass="dataText" DataSourceID="LanguageDataSource" DataTextField="name" DataValueField="name" Width="100px" AutoPostBack="True" OnSelectedIndexChanged="ddlSelectOther_Language_SelectedIndexChanged" EnableViewState="False" />&nbsp;
												    <asp:TextBox ID="txtSelectOther_ButtonText" runat="server" CssClass="dataText" Columns="64" MaxLength="32" EnableViewState="False" />
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblSelectOther_Image" runat="server" Text="Image:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:DropDownList ID="ddlSelectOther_Image" runat="server" CssClass="dataText" DataTextField="FileName" DataValueField="FileName" AutoPostBack="True" OnSelectedIndexChanged="ddlSelectOther_Image_SelectedIndexChanged" />&nbsp;&nbsp;
												    <uc1:ImagePopUpPreview ID="ImagePopUpPreview2" runat="server" Visible="true" />
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblSelectOther_AddItem" runat="server" Text="Item:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>

                                        <uc1:ItemPrompt runat="server" id="ddlSelectOther_AddItem" ShowLookupOnlyItems="false" AutoPostBacK="true"
                                            LoadEmptyRow="true" OnSelectedIndexChanged="itemPrompt_SelectedIndexChanged" CacheOK="true" />

												    &nbsp;<asp:DropDownList ID="ddlSelectOther_AddItem_PriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
									    <asp:Button ID="btnSelectOther_AddItem" runat="server" Text="Add Item" Width="60px" EnableViewState="False" OnClick="btnSelectOther_AddItem_Click" />
								    </td>
							    </tr>
							    <tr>
								    <td colspan="2">
									    <telerik:RadGrid ID="rgSelectOther_Items" runat="server" OnItemCommand="rgSelectOther_Items_ItemCommand">
										    <ClientSettings>
											    <Scrolling AllowScroll="true" SaveScrollPosition="true" ScrollHeight="200px" />
										    </ClientSettings>
										    <MasterTableView DataKeyNames="posid" NoMasterRecordsText="No Items Found!" ShowHeader="false">
											    <Columns>
												    <telerik:GridBoundColumn DataField="posid">
													    <ItemStyle HorizontalAlign="Left" Width="125px" />
													    <HeaderStyle HorizontalAlign="Left" />
												    </telerik:GridBoundColumn>

												    <telerik:GridBoundColumn DataField="name">
													    <ItemStyle HorizontalAlign="Left" Width="325px" />
													    <HeaderStyle HorizontalAlign="Left" />
												    </telerik:GridBoundColumn>

												    <telerik:GridTemplateColumn>
													    <ItemTemplate>
														    <asp:ImageButton ID="lnkSelectOther_ItemDelete" runat="server" CausesValidation="false" CommandName="DeleteItem"
															    AlternateText='Remove' ImageUrl="~/Images/Delete.png" CommandArgument='<%# Eval("posid")%>'></asp:ImageButton>
													    </ItemTemplate>
													    <ItemStyle HorizontalAlign="Center" Width="50px" />
												    </telerik:GridTemplateColumn>
											    </Columns>
										    </MasterTableView>
									    </telerik:RadGrid>
								    </td>
							    </tr>
						    </table>
					    </asp:Panel>
<%-- MODIFER POP UP --%>
					    <asp:Panel ID="btSelectModifierPopup" runat="server">
						    <table style="width: 100%; text-align: left">
							    <colgroup>
								    <col width="100px" />
								    <col width="500px" />
							    </colgroup>
							    <tr>
								    <td>
									    <asp:Label ID="lblSelectModifierPopup_ButtonText" runat="server" Text="Button Text:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:DropDownList ID="ddlSelectModifierPopup_Language" runat="server" CssClass="dataText" DataSourceID="LanguageDataSource" DataTextField="name" DataValueField="name" Width="100px" AutoPostBack="True" OnSelectedIndexChanged="ddlSelectModifierPopup_Language_SelectedIndexChanged" EnableViewState="False" />&nbsp;
												    <asp:TextBox ID="txtSelectModifierPopup_ButtonText" runat="server" CssClass="dataText" Columns="64" MaxLength="32" EnableViewState="False" />
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblSelectModifierPopup_Image" runat="server" Text="Image:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:DropDownList ID="ddlSelectModifierPopup_Image" runat="server" CssClass="dataText" DataTextField="FileName" DataValueField="FileName" AutoPostBack="True" OnSelectedIndexChanged="ddlSelectModifierPopup_Image_SelectedIndexChanged" />&nbsp;&nbsp;
												    <uc1:ImagePopUpPreview ID="ImagePopUpPreview3" runat="server" Visible="true" />
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblSelectModifierPopup_ShowPrice" runat="server" Text="Show Price:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:CheckBox ID="chkSelectModifierPopup_ShowPrice" runat="server" EnableViewState="False" /></td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblSelectModifierPopup_DayPart" runat="server" Text="Day Part:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
									    <asp:DropDownList ID="ddlSelectModifierPopup_DayPart" runat="server" CssClass="dataText" DataSourceID="DayPartsDataSource" DataTextField="name" DataValueField="name" EnableViewState="False" />
								    </td>
							    </tr>
							    <tr>
								    <td>
									    <asp:Label ID="lblSelectModifierPopup_NextMenu" runat="server" Text="Next Menu:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
								    <td>
                                        <uc1:MenuPrompt runat="server" id="ddlSelectModifierPopup_NextMenu" ShowGoToNext="true" ShowAdd="true" />
								    </td>
							    </tr>
						    </table>
					    </asp:Panel>
<%-- SELECT MANY --%>
					    <asp:Panel ID="btSelectMany" runat="server">
                            <uc1:SelectMany runat="server" id="btnSelectMany" />
					    </asp:Panel>
				    </div>
			    </div>
            </asp:Panel>
			<div class="clearfix editorfooter">
					    <div class="fl">
						    <asp:Button ID="btnButtonEditorPrevious" runat="server" Text="Prev" Width="60px" EnableViewState="False" />
						    &nbsp;
											    <asp:Button ID="btnButtonEditorNext" runat="server" Text="Next" Width="60px" EnableViewState="False" />
						    &nbsp;
										    <asp:Label ID="lblButtonPageNumber" runat="server" Text="X of Y" CssClass="labelPagerText" />
					    </div>
					    <div class="fr">
						    <asp:Button ID="btnButtonEditorOK" OnClick="btnButtonEditorOK_Click" runat="server" Text="OK" Width="60px" EnableViewState="False" />
						    &nbsp;
											    <asp:Button ID="btnButtonEditorCancel" runat="server" Text="Cancel" Width="60px" OnClientClick="return confirm('Continue without saving?');" EnableViewState="False" />
					    </div>
				    </div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="chkSelectOne_Filter" />
			<asp:PostBackTrigger ControlID="btnButtonEditorCancel" />
			<asp:PostBackTrigger ControlID="btnButtonEditorOK" />
			<asp:PostBackTrigger ControlID="btnSelectOther_AddItem" />
			<asp:AsyncPostBackTrigger ControlID="btnPopMenuOK" />
		</Triggers>
	</asp:UpdatePanel>

	<asp:UpdateProgress ID="MenuProg" runat="server">
		<ProgressTemplate>
			<div id='loader' ><div class='loaderText'>Loading</div></div>
			<div class='loaderMask' ></div>
		</ProgressTemplate>
	</asp:UpdateProgress>
</asp:Content>
