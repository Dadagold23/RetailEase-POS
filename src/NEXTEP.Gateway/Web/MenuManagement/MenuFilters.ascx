<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MenuFilters.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.MenuFilters" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="ItemAttribute.ascx" TagName="ItemAttribute" TagPrefix="uc2" %>
<%@ Register Src="../../WebControls/ItemClassPrompt.ascx" TagName="ItemClassPrompt" TagPrefix="uc1" %>
<%@ Register Src="ItemsByAttribute.ascx" TagName="ItemsByAttribute" TagPrefix="uc1" %>

<table class="editorContainer">
    <tr class="editorTitle">
		<td colspan="2" class="editorTitle">
			<asp:Label ID="Label3" runat="server" Text="Menu Genie Criteria" CssClass="editorTitleText" EnableViewState="False"></asp:Label>
	    </td>
	</tr>
    <tr id="trSelectOne_Filter" runat="server" style="vertical-align: top">
		<td style="white-space: nowrap">
			<asp:Label ID="Label10" runat="server" Text="Select items where:" CssClass="labelText" />
		</td>
		<td>
			<table style="width: 100%">
				<tr>
					<td>
						<asp:TextBox ID="txtSelectOne_AttributeNAme" runat="server" CssClass="dataText" MaxLength="32" Rows="1" Columns="22"  Width="133px"></asp:TextBox>
						&nbsp;

                            <asp:DropDownList ID="txtSelectOne_AttributeOperator" runat="server"  >
                                <asp:ListItem Text ="Equals"  Enabled="true"/>
                                <asp:ListItem Text ="Not Equal" />
                            </asp:DropDownList>

                        &nbsp;
									<asp:TextBox ID="txtSelectOne_AttributeValue" onFocus="javascript:SelectOne_AttributeValueFocus(this);" runat="server" CssClass="dataText" MaxLength="32" Rows="1" Columns="22"  Width="125px" ></asp:TextBox>
						&nbsp;
						<asp:Button ID="btnSelectOne_AddAttribute" runat="server" Text="Add Criteria" OnClick="btnSelectOne_AddAttribute_Click" />

						<cc1:AutoCompleteExtender ID="extSelectOne_Name" runat="server" BehaviorID="extSelectOne_Name"
							ServicePath="MenuManagement.asmx" ServiceMethod="GetItemAttributeNames"
							TargetControlID="txtSelectOne_AttributeNAme"
							CompletionSetCount="100" MinimumPrefixLength="0"
							CompletionInterval="150"
							CompletionListCssClass="autoListContainer"
							CompletionListItemCssClass="autoList"
							CompletionListHighlightedItemCssClass="autoListSelected"
							FirstRowSelected="True" UseContextKey="true" ContextKey="true">
						</cc1:AutoCompleteExtender>

						<cc1:AutoCompleteExtender ID="extSelectOne_Value" runat="server" BehaviorID="extSelectOne_Value"
							ServicePath="MenuManagement.asmx" ServiceMethod="GetItemAttributeValues"
							TargetControlID="txtSelectOne_AttributeValue"
							CompletionSetCount="100" MinimumPrefixLength="0"
							CompletionInterval="150"
							CompletionListCssClass="autoListContainer"
							CompletionListItemCssClass="autoList"
							CompletionListHighlightedItemCssClass="autoListSelected"
							FirstRowSelected="True" UseContextKey="true" ContextKey="">
						</cc1:AutoCompleteExtender>

					</td>
				</tr>
				<tr>
					<td style="padding-top: 5px">
						<telerik:RadGrid ID="rgSelectOne_Attributes" runat="server" AutoGenerateColumns="False" CellPadding="2"
							BorderStyle="None" ShowHeader="True" OnItemCommand="rgSelectOne_Attributes_ItemCommand">
							<MasterTableView DataKeyNames="Name" NoMasterRecordsText="No Criteria Selected!">
								<Columns>
									<telerik:GridBoundColumn DataField="Name" HeaderText="Name">
										<ItemStyle HorizontalAlign="Left" Width="100px" />
										<HeaderStyle HorizontalAlign="Left" />
									</telerik:GridBoundColumn>


                                    <telerik:GridBoundColumn DataField="Operator" HeaderText="Operator">
										<ItemStyle HorizontalAlign="Left" Width="200px" />
										<HeaderStyle HorizontalAlign="Left" />
									</telerik:GridBoundColumn>


                                    <telerik:GridBoundColumn DataField="Value" HeaderText="Value">
										<ItemStyle HorizontalAlign="Left" Width="200px" />
										<HeaderStyle HorizontalAlign="Left" />
									</telerik:GridBoundColumn>

									<telerik:GridTemplateColumn>
										<ItemTemplate>
											<asp:LinkButton ID="lnkAttributeDelete" runat="server" CausesValidation="false" CommandName="DeleteAttribute"
												Text='Remove' CommandArgument='<%# Eval("Name")%>'></asp:LinkButton>
										</ItemTemplate>
										<ItemStyle HorizontalAlign="Center" Width="50px" />
									</telerik:GridTemplateColumn>
								</Columns>
							</MasterTableView>
						</telerik:RadGrid>
					</td>
				</tr>
			</table>
		</td>

	</tr>
	<tr id="trSelectOne_filter_itemclass" runat="server">
        <td colspan="2">
			<uc1:ItemClassPrompt ID="icpSelectOne_ItemClass" runat="server" TextColWidth="100"></uc1:ItemClassPrompt>
		</td>
	</tr>
    <tr>
        <td></td>
		<td>
            <asp:Button ID="btnSelectOne_TestITems" runat="server" Text="Test" OnClick="btnSelectOne_TestITems_Click" style="width: 100px"/>
		</td>
	</tr>
	<tr id="trSelectOne_Filter_PriceLevel" runat="server">
		<td>
			<asp:Label ID="Label11" runat="server" Text="Price Level:" CssClass="labelText" EnableViewState="False"></asp:Label></td>
		<td>
			<asp:DropDownList ID="ddlSelectOne_PriceLevel_Filter" CssClass="dataText" runat="server"></asp:DropDownList></td>
	</tr>
    <tbody id="modsAndSuggested" runat="server">
        <tr>
            <td>
                <asp:Label ID="Label1" runat="server" Text="Select Recipe Modifiers:" CssClass="labelText" EnableViewState="False"></asp:Label>
            </td>
            <td>
                <asp:CheckBox ID="chkSelectRecipeMods" runat="server" />
            </td>
        </tr>
	    <tr>
            <td>
                <asp:Label ID="Label2" runat="server" Text="Select Suggested Modifiers:" CssClass="labelText" EnableViewState="False"></asp:Label>
            </td>
             <td>
                <asp:CheckBox ID="chkSelectSuggestedMods" runat="server" />
            </td>
        </tr>
    </tbody>
    <tr id="trSortAttribute" runat="server">
		<td colspan="2">
			<uc2:ItemAttribute ID="itemSortAttribute" runat="server"  />
		</td>
	</tr>
</table>

<asp:Panel ID="pnlPopupItemTestContainer" runat="server" Visible="false">
	<cc1:ModalPopupExtender ID="mpeItemTest" runat="server" PopupControlID="pnlPopupItemTest"
		BackgroundCssClass="modalBackground" OkControlID="btnPopupItemTest_Close"
		Drag="true" PopupDragHandleControlID="trPopupItemTestTitleBar" TargetControlID="btnSelectOne_TestITems">
	</cc1:ModalPopupExtender>

	<asp:Panel ID="pnlPopupItemTest" runat="server" Style="display: none">
		<div class="editorContainer" style="width: 500px;">
			<div class="editorTitle" id="trPopupItemTestTitleBar">
				<asp:Label ID="Label9" runat="server" Text="The following item(s) match the criteria" CssClass="editorTitleText"></asp:Label>
			</div>

			<div class="editor">
				<uc1:ItemsByAttribute ID="iaItemAttribute" runat="server" Visible="true" />
			</div>

			<div class="clearfix editorfooter">
				<div class="fr">
					<asp:Button ID="btnPopupItemTest_Close" UseSubmitBehavior="False" runat="server" Text="OK" OnClick="btnPopupItemTest_Close_Click" />
				</div>
			</div>
		</div>
	</asp:Panel>
</asp:Panel>