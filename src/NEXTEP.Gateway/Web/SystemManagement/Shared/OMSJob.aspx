<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="OMSJob.aspx.cs" 
    Inherits="NEXTEP.Gateway.Web.SystemManagement.Shared.OMSJob" Title="Order Routing"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
	Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="~/WebControls/OMSJobTimePrompt.ascx" TagName="OMSJobTimePrompt"
	TagPrefix="uc1" %>
<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
	
			<table class="editorContainer" width="100%" style="text-align: left">
				<tr>
					<td>
						<table width="100%">
							<tr class="editorTitle">
								<td>
									<asp:Label ID="lblTitle" runat="server" Text="Order Route" CssClass="editorTitleText"></asp:Label>
								</td>
							</tr>
						</table>
					</td>
				</tr>
				<tr>
					<td>
						<table width="100%">
                            <tr>
                                <td style="width:100px">
                                    <asp:Label runat="server" ID="Label1" CssClass="labelText" Text="Destination:"></asp:Label>
                                </td>
								<td class="auto-style1" colspan="2">
									<asp:DropDownList ID="ddlDestination" runat="server" CssClass="dataText" DataTextField="Name" DataValueField="Name" Width="300px" />
                                    <asp:Label ID="lblUnchangableDestination" runat="server" CssClass="dataText"></asp:Label>
								</td>
							</tr>
							<tr>
								<td>
                                    <asp:Label runat="server" ID="Label3" CssClass="labelText" Text="During:"></asp:Label>
                                </td>
								<td>
                                      <asp:CheckBox runat="server" onclick="chkDuring_Change()" ID="chkDuring" Checked="false" Text="" CssClass="dataText" />
								</td>
								<td >
                                    <span id="tdJobTimePrompt" style="display:none">
									    <uc1:OMSJobTimePrompt ID="JobTimePrompt" runat="server" />
                                    </span>
								</td>
							</tr>
                            <tr>
                                <td>
                                    <asp:Label runat="server" ID="Label2" CssClass="labelText" Text="Enabled:"></asp:Label>
                                </td>
								<td colspan="2">
                                    <asp:CheckBox runat="server" ID="chkIsEnabled" Text="" CssClass="dataText" Checked="true" />
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    <asp:Label runat="server" ID="Label4" CssClass="labelText" Text="Route Unpaid Orders:"></asp:Label>
                                </td>
								<td colspan="2">
                                    <asp:CheckBox runat="server" ID="chkRouteUnpaidOrders" Text="" CssClass="dataText" Checked="true" />
                                </td>
                            </tr>
						</table>
					</td>
				</tr>
				<tr>
					<td>
					</td>
				</tr>
				<tr id="criteriaLabel">
					<td>
						<asp:Label runat="server" ID="lblCriteria" CssClass="labelText" Text="Orders will route to this destination when the following criteria are met:"></asp:Label>
					</td>
				</tr>
				<tr id="criteriaGrid">
					<td>
						<telerik:RadGrid OnNeedDataSource="JobCriteriaGrid_NeedDataSource" OnDeleteCommand="JobCriteriaGrid_DeleteCommand"
								OnInsertCommand="JobCriteriaGrid_InsertCommand" OnUpdateCommand="JobCriteriaGrid_UpdateCommand"
								OnCancelCommand="JobCriteriaGrid_CancelCommand" GridLines="None" ID="jobCriteriaGrid"
								Style="border: 0" runat="server" AllowPaging="True" AllowSorting="false" PageSize="20"
								AllowAutomaticDeletes="True" EnableLinqExpressions="false" EnableEmbeddedSkins="false"
								Skin="NEXTEP" PagerStyle-Mode="NextPrevNumericAndAdvanced" OnItemCommand="JobCriteriaGrid_ItemCommand">
								<MasterTableView AutoGenerateColumns="False" DataKeyNames="id" TableLayout="Fixed"
									NoMasterRecordsText="No Criteria for Order Route" ClientDataKeyNames="id" CommandItemDisplay="Bottom"
									CommandItemSettings-ShowAddNewRecordButton="true" BorderStyle="None" InsertItemPageIndexAction="ShowItemOnCurrentPage"
									EditMode="EditForms">
									<SortExpressions>
										<telerik:GridSortExpression FieldName="type" SortOrder="Ascending" />
									</SortExpressions>
									<Columns>
										<telerik:GridTemplateColumn DataField="type" HeaderText="Type" UniqueName="type"
											HeaderStyle-Width="17%">
											<ItemStyle Wrap="False" HorizontalAlign="Left" ForeColor="#1b3e91" />
											<ItemTemplate>
												<%# GetTypeDisplayValue(Eval("type"))  %>
											</ItemTemplate>
										</telerik:GridTemplateColumn>
										<telerik:GridBoundColumn DataField="name" HeaderText="Name" UniqueName="name" HeaderStyle-Width="17%">
											<ItemStyle Wrap="False" HorizontalAlign="Left" />
										</telerik:GridBoundColumn>
										<telerik:GridTemplateColumn DataField="operator" HeaderText="Operator" UniqueName="Operator"
											HeaderStyle-Width="17%">
											<ItemTemplate>
												<%# GetOperatorDisplayValue(Eval("operator"))  %>
											</ItemTemplate>
										</telerik:GridTemplateColumn>
										<telerik:GridTemplateColumn DataField="value" HeaderText="Value" UniqueName="Value"
											HeaderStyle-Width="17%">
											<ItemTemplate>
												<%# GetValueDisplayValue(Eval("value"))  %>
											</ItemTemplate>
										</telerik:GridTemplateColumn>
										<telerik:GridBoundColumn DataField="id" UniqueName="id" Display="false">
										</telerik:GridBoundColumn>
										<telerik:GridEditCommandColumn Visible='true' ButtonType="LinkButton" ItemStyle-Width="17%"
											EditText="Edit">
											<ItemStyle ForeColor="#1b3e91" />
											</telerik:GridEditCommandColumn>
										<telerik:GridButtonColumn ItemStyle-Width="15%" ConfirmText="Delete this Order Routing Criteria?"
											ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton" CommandName="Delete"
											ImageUrl="~/Images/removex.jpg">
										</telerik:GridButtonColumn>
									</Columns>
									<CommandItemSettings AddNewRecordText="Add Order Routing Criteria" ShowAddNewRecordButton="true"
										ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png"    />
									<EditFormSettings UserControlName="OMSJobCriteriaEditForm.ascx" EditFormType="WebUserControl" >
										<EditColumn UniqueName="id">
										</EditColumn>
									</EditFormSettings>
								</MasterTableView>
								<ClientSettings>
									<Scrolling AllowScroll="True" />
									<Selecting AllowRowSelect="true" />
								</ClientSettings>
							</telerik:RadGrid>
					</td>
				</tr>
				<tr>
					<td>
						<table width="100%">
							<tr>
								<td>
									<div style="float: right">
										&nbsp;<asp:Button ID="btnOK" runat="server"  Text="OK" OnClick="btnOK_Click"
											Width="60px" />
										&nbsp;<asp:Button ID="btnCancelEdit" runat="server"  Text="Cancel"
											OnClick="btnCancelEdit_Click" Width="60px" OnClientClick="return confirm('Continue without saving?');" />
									</div>
								</td>
							</tr>
						</table>
					</td>
				</tr>
			</table>
	
    <script type="text/javascript">
        try {
            
	        $(window).load(chkDuring_Change());
	        $(window).load(OnSelectedIndexChanged());
	    }
	    catch (e) { }

	    function chkDuring_Change() {

	        if (document.getElementById("<%= chkDuring.ClientID %>").checked) {

	            $("#tdJobTimePrompt").show();
		    }
		    else {
	            $("#tdJobTimePrompt").hide();
		    }
		}
	</script>
</asp:Content>
<asp:Content ID="Content1" runat="server" contentplaceholderid="head">
    <style type="text/css">
        .dataText {}
        .auto-style1 {
            height: 30px;
        }
    </style>
</asp:Content>

