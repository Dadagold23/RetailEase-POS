<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="PrintJob.aspx.cs"
	Inherits="NEXTEP.Gateway.Web.SystemManagement.Shared.PrintJob" Title="Print Job" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
	Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="~/WebControls/PrintJobTimePrompt.ascx" TagName="PrintJobTimePrompt"
	TagPrefix="uc1" %>
<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
	
	
			<table class="editorContainer" width="100%" style="text-align: left">
				<tr>
					<td>
						<table width="100%">
							<tr class="editorTitle">
								<td>
									<asp:Label ID="lblTitle" runat="server" Text="Print Job" CssClass="editorTitleText"></asp:Label>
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
									<asp:Label ID="Label1" runat="server" CssClass="dataText" Text="Print Job Type:" Width="100px"></asp:Label>
							    </td>
                                <td colspan="2">
									<asp:DropDownList ID="ddlType" runat="server" CssClass="dataText" DataTextField="Name" DataValueField="Name" >
                                    </asp:DropDownList>
								</td>
							</tr>
							<tr>
                                <td>
                                    <asp:Label ID="lblDestination" runat="server" CssClass="dataText" Text="Will Print At:" Width="100px"></asp:Label>
                                </td>
								<td colspan="2">
									<asp:DropDownList ID="ddlDestination" runat="server" CssClass="dataText" DataTextField="Name" DataValueField="Name" Width="100px" />
								</td>
							</tr>
							<tr>
								 <td>
                                    <asp:Label ID="Label2" runat="server" CssClass="dataText" Text="During: " Width="100px"></asp:Label>
                                </td>
								<td>
								   
									<input type="checkbox" onclick="chkDuring_Change()" id="chkDuring" runat="server" /><asp:Label ID="chkLabel" runat="server" Text="" CssClass="dataText" Width="20px" ></asp:Label>
								</td>
								<td id="printJobTimePrompt">
									<uc1:PrintJobTimePrompt ID="PrintJobTimePrompt" runat="server" />
								</td>
							</tr>
                            <tr>
                                 <td>
                                    <asp:Label ID="Label3" runat="server" CssClass="dataText" Text="Enabled:" Width="100px"></asp:Label>
                                </td>
                                <td colspan="2">
                                    <asp:CheckBox runat="server" ID="chkIsEnabled" CssClass="dataText" Checked="true"/>
                                </td>
                            </tr>
                            <tr id="routeUnpaidOrdersRow">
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
						<asp:Label runat="server" ID="lblCriteria" CssClass="labelText" Text="When the following criteria is met:"></asp:Label>
					</td>
				</tr>
				<tr id="criteriaGrid">
					<td>
						<telerik:RadGrid OnNeedDataSource="PrintJobCriteriaGrid_NeedDataSource" OnDeleteCommand="PrintJobCriteriaGrid_DeleteCommand"
								OnInsertCommand="PrintJobCriteriaGrid_InsertCommand" OnUpdateCommand="PrintJobCriteriaGrid_UpdateCommand"
								OnCancelCommand="PrintJobCriteriaGrid_CancelCommand" GridLines="None" ID="PrintJobCriteriaGrid"
								Style="border: 0" runat="server" AllowPaging="True" AllowSorting="false" PageSize="20"
								AllowAutomaticDeletes="True" EnableLinqExpressions="false" EnableEmbeddedSkins="false"
								Skin="NEXTEP" PagerStyle-Mode="NextPrevNumericAndAdvanced" OnItemCommand="PrintJobCriteriaGrid_ItemCommand">
								<MasterTableView AutoGenerateColumns="False" DataKeyNames="id" TableLayout="Fixed"
									NoMasterRecordsText="No Criteria for Print Job" ClientDataKeyNames="id" CommandItemDisplay="Bottom"
									CommandItemSettings-ShowAddNewRecordButton="true" BorderStyle="None" InsertItemPageIndexAction="ShowItemOnCurrentPage"
									EditMode="EditForms">
									<SortExpressions>
										<telerik:GridSortExpression FieldName="type" SortOrder="Ascending" />
									</SortExpressions>
									<Columns>
										<telerik:GridTemplateColumn DataField="type" HeaderText="Type" UniqueName="type"
											HeaderStyle-Width="17%">
											<ItemStyle Wrap="False" HorizontalAlign="Left" ForeColor="#1b3e91" Width="170px" />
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
												<%# GetValueDisplayValue(Eval("type"), Eval("value"))  %>
											</ItemTemplate>
										</telerik:GridTemplateColumn>
										<telerik:GridBoundColumn DataField="id" UniqueName="id" Display="false">
										</telerik:GridBoundColumn>
										<telerik:GridEditCommandColumn Visible='true' ButtonType="LinkButton" ItemStyle-Width="17%"
											EditText="Edit">
											<ItemStyle ForeColor="#1b3e91" />
											</telerik:GridEditCommandColumn>
										<telerik:GridButtonColumn ItemStyle-Width="15%" ConfirmText="Delete this Print Job Criteria?"
											ConfirmDialogType="RadWindow" ConfirmTitle="Delete" ButtonType="ImageButton" CommandName="Delete"
											ImageUrl="~/Images/removex.jpg">
										</telerik:GridButtonColumn>
									</Columns>
									<CommandItemSettings AddNewRecordText="Add Print Job Criteria" ShowAddNewRecordButton="true"
										ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png"    />
									<EditFormSettings UserControlName="PrintJobCriteriaEditForm.ascx" EditFormType="WebUserControl" >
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
		$(window).load(chkDuring_Change());
		$(window).load(OnSelectedIndexChanged());

		function chkDuring_Change() {

		    if ($("#<%= chkDuring.ClientID %>")[0].checked) {

				$("#printJobTimePrompt").show();
			}
			else {
				$("#printJobTimePrompt").hide();
			}
		}
		
		function OnSelectedIndexChanged() {
			var selectedValue = $("#<%= ddlType.ClientID %> option:selected").val();

		    switch (selectedValue) {
		        //Kitchen, Label, Ticket, Prep, Item are all applicable for Route Unpaid Orders
		        case "2": case "8": case "9": case "10": case "14":
		            $("#routeUnpaidOrdersRow").show();
		            break;
		        default:
		            $("#routeUnpaidOrdersRow").hide();
		            break;
		    }

		    switch (selectedValue) {
		        //Customer, Kitchen, Label, Ticket, Prep, Item are all applicable for criteria
		        case "0": case "2": case "8": case "9": case "10": case "14":
		            $("#criteriaLabel").show();
					$("#criteriaGrid").show();
					break;
				//Report, Coupon, VOID, Need Assistance, Gratuity, Pre Authorization
				//criteria is not applicable
			    case "1": case "3": case "4": case "5": case "6": case "7": case "12": case "12":
					$("#criteriaLabel").hide();
					$("#criteriaGrid").hide();
					break;
				default:
					$("#criteriaLabel").hide();
					$("#criteriaGrid").hide();
					break;
			}
		}
	</script>
</asp:Content>
