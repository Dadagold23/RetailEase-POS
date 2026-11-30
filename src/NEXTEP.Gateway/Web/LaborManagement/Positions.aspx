<%@ Page Title="Positions" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Positions.aspx.cs" Inherits="NEXTEP.Gateway.Web.LaborManagement.Positions" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>

<asp:Content ID="Content2" ContentPlaceHolderID="head" runat="server">
	<script type="text/javascript" language="javascript">
		_resizeGrid = '<%= dgPositions2.ClientID %>';
		_resizeGridOffset = 125;
	</script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">

	<asp:Panel ID="pnlList" runat="server" Visible="true" DefaultButton="btnSearch" >
		<div class="pageToolbar">
			<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Name/Code:"/>&nbsp;
			<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />&nbsp;
			<asp:Button id="btnSearch" runat="server"  Text="Search" OnClick="btnSearch_Click" CausesValidation="false"/>&nbsp;
		</div>

		<div class="editor">
	
			<asp:ObjectDataSource ID="PositionsDataSource" runat="server" SelectMethod="GetPositionsForLocation"
				TypeName="NEXTEP.Gateway.Common.API.Positions" MaximumRowsParameterName="" StartRowIndexParameterName="">
				<SelectParameters>
					<asp:SessionParameter DbType="String" Name="companyId" SessionField="CompanyId" />
					<asp:Parameter DbType="String" Name="locationIdentifier" />
					<asp:ControlParameter Name="searchString" ControlID="txtSearch" DbType="String" PropertyName="Text" ConvertEmptyStringToNull="true" />
                    <asp:Parameter Name="getAll" DbType="Boolean" DefaultValue="true" />
				</SelectParameters>
			</asp:ObjectDataSource>

			<telerik:RadGrid runat="server" ID="dgPositions2" 
				DataSourceID="PositionsDataSource" 
				OnPreRender="dgPositions_PreRender" 
				OnItemCommand="gdPositions2_ItemCommand" 
				OnSortCommand="gdPositions2_SortCommand">
				<ClientSettings>
					<Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="500px" />
					<ClientEvents OnGridCreated="SetGridSize" />
				</ClientSettings>
				<MasterTableView NoMasterRecordsText="No Positions Found!">
					<Columns>
						<telerik:GridTemplateColumn HeaderText="Enable/Disable">
							<ItemTemplate>
								<asp:ImageButton ID="ibnEnable" runat="server" CausesValidation="false" 
									CommandName="EnablePosition" Enabled="<%# !IsReadOnly %>" AlternateText='<%# Eval("Enabled")%>'
									CommandArgument='<%# Eval("PositionId")%>'>
								</asp:ImageButton>
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Center" Width="100px" />
							<HeaderStyle HorizontalAlign="Center" Width="100px" />
						</telerik:GridTemplateColumn>

						<telerik:GridTemplateColumn HeaderText="Name" SortExpression="PositionName">
							<ItemTemplate>
								<asp:LinkButton ID="lnkSelect" runat="server" CausesValidation="false" CommandName="ShowPosition" 
									Text='<%# Eval("PositionName") %>' CommandArgument='<%# Eval("PositionId")%>'></asp:LinkButton>
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Left" />
							<HeaderStyle HorizontalAlign="Left" />
						</telerik:GridTemplateColumn>

						<telerik:GridBoundColumn DataField="PositionCode" HeaderText="Code" SortExpression="PositionCode">
							<ItemStyle HorizontalAlign="Left" Width="110px" />
							<HeaderStyle HorizontalAlign="Left" Width="110px" />
						</telerik:GridBoundColumn>

                        <telerik:GridTemplateColumn HeaderText="Driver">
							<ItemTemplate>
                                    <asp:Image ID="imgDriver" runat="server" ImageUrl="~/Images/checked.png" 
                                        Visible='<%# Eval("IsDriver").ToString() == "True" %>' />
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Center" Width="50px" />
							<HeaderStyle HorizontalAlign="Center" Width="50px" />
						</telerik:GridTemplateColumn>

                        <telerik:GridTemplateColumn HeaderText="Unavailable">
							<ItemTemplate>
                                    <asp:Image ID="imgTimeoff" runat="server" ImageUrl="~/Images/checked.png" 
                                        Visible='<%# Eval("IsTimeOff").ToString() == "True" %>' />
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Center" Width="75px" />
							<HeaderStyle HorizontalAlign="Center" Width="75px" />
						</telerik:GridTemplateColumn>



						<telerik:GridTemplateColumn>
							<ItemTemplate>
								<asp:ImageButton ID="lnkDelete" runat="server" Visible="<%# !IsReadOnly %>" CausesValidation="false" CommandName="DeletePosition"
										OnClientClick="return confirm('Are you sure you want to remove this Position?');"
									AlternateText='Delete' CommandArgument='<%# Eval("PositionId")%>' ImageUrl="~/Images/Delete.png"></asp:ImageButton>
							</ItemTemplate>
							<ItemStyle HorizontalAlign="Right" Width="75px" />
							<HeaderStyle HorizontalAlign="Right"  Width="75px" />
						</telerik:GridTemplateColumn>
					</Columns>
				</MasterTableView>
			</telerik:RadGrid>
		</div>

		<div class="editorfooter">
			<asp:Button id="btnAddPosition" runat="server"  Text="Add Position" OnClick="btnAddPosition_Click"  CausesValidation="false"/>
		</div>
	</asp:Panel>


	<asp:Panel ID="pnlEdit" runat="server" Visible="false" CssClass="containerArea">
		<div  class="editorContainer" style="width: 100%;" >
			<div class="editorTitle" >
				<asp:Label ID="lblTitle" runat="server" Text="Add/Edit Position" CssClass="editorTitleText"></asp:Label>
			</div>

			<div>
				<asp:ValidationSummary ID="valSum" runat="server" DisplayMode="BulletList"  CssClass="dataText Red" />
			</div>

			<div class="editor">
					<table   >
						<tr>
							<td>
								<asp:Label ID="lblPositionName" runat="server" Text="Name" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtPositionName" runat="server" CssClass="dataText" MaxLength="32" Columns="34"></asp:TextBox>
								<asp:RequiredFieldValidator ID="rfvFirstName" runat="server" ControlToValidate="txtPositionName"
									CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Position Name is Required."></asp:RequiredFieldValidator>
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblPositionCode" runat="server" Text="Code" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:TextBox ID="txtPositionCode" runat="server" CssClass="dataText" MaxLength="8" Columns="12"></asp:TextBox>
								<asp:RequiredFieldValidator ID="rfvPositionCode" runat="server" ControlToValidate="txtPositionCode"
									CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Position Code is Required."></asp:RequiredFieldValidator>
							</td>
						</tr>
                        <tr>
							<td><asp:Label ID="Label1" runat="server" Text="Color" CssClass="labelText"></asp:Label></td>
							<td>
								<telerik:RadColorPicker ID="colorPicker" Width="250px" Height="100px"
									runat="server" Preset="Default" SelectedColor="#444444"
									ShowEmptyColor="false" ShowIcon="true"
									PaletteModes="WebPalette"
									>
										 
								</telerik:RadColorPicker>
									
							</td>
						</tr>
                        <tr>
							<td>
								<asp:Label ID="lblIsDriver" runat="server" Text="Delivery Driver?" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:CheckBox ID="chkIsDriver" runat="server" ToolTip="Check if this position is for a delivery driver" Checked="false" />
							</td>
						</tr>
						<tr>
							<td>
								<asp:Label ID="lblEnabled" runat="server" Text="Enabled" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:CheckBox ID="chkEnabled" runat="server" Checked="true" />
							</td>
						</tr>
							<tr>
							<td>
								<asp:Label ID="Label2" runat="server" Text="Unavailable" CssClass="labelText"></asp:Label>
							</td>
							<td>
								<asp:CheckBox ID="chkIsTimeOff" runat="server" Checked="false" ToolTip="If checked, this position will be excluded from hours worked reports. Set this when scheduling vacation or other time off." />
							</td>
						</tr>
					
                      <tr>
						  <td>
								<asp:Label ID="lblpositionHourlyRate" runat="server" Text="Default Hourly Rate" CssClass="labelText"></asp:Label>
							</td>
						  <td>
								
                             $<telerik:RadComboBox ID="rcDefaultHourlyRate" runat="server" DataTextFormatString="0.00" AllowCustomText="true" EmptyMessage="Choose or Type Rate" DataTextField="HourlyRate" DataValueField="HourlyRate">
                            </telerik:RadComboBox>
							<asp:RequiredFieldValidator ID="rfvDefaultHourlyRate" runat="server" ControlToValidate="rcDefaultHourlyRate" CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Default Hourly Rate is required."></asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="cvDefaultHourlyRate" runat="server" ControlToValidate="rcDefaultHourlyRate" Type="Currency" Operator="DataTypeCheck" ErrorMessage="Default Hourly Rate must be a valid currency amount." />
                          </td>
					  </tr>
                     <tr>
						<td>
								<asp:Label ID="lblpositionOverTimeRate" runat="server" Text="Default OverTime Rate" CssClass="labelText"></asp:Label>
							</td>
							<td>
							$<telerik:RadComboBox ID="rcDefaultOvertimeRate" runat="server" DataTextFormatString="0.00" AllowCustomText="true" EmptyMessage="Choose or Type Rate" DataTextField="OvertimeRate" DataValueField="OvertimeRate">
                            </telerik:RadComboBox>
							<asp:RequiredFieldValidator ID="rfvDefaultOvertimeRate" runat="server" ControlToValidate="rcDefaultOvertimeRate" CssClass="labelText" Display="Dynamic" Text="*" ErrorMessage="Default Overtime Rate is required."></asp:RequiredFieldValidator>
                            <asp:CompareValidator ID="cvDefaultOvertimeRate" runat="server" ControlToValidate="rcDefaultOvertimeRate" Type="Currency" Operator="DataTypeCheck" ErrorMessage="Default Overtime Rate must be a valid currency amount." />
                         </td> 
					 </tr>
                    </table>
			</div>

			<div class="clearfix editorfooter">
				<div class="fr" id="tdEditButtons" runat="server">
					<asp:Button ID="btnSavePosition" runat="server" Text="OK"  OnClick="btnSavePosition_Click"></asp:Button>
					&nbsp;
					<asp:Button ID="btnCancelPosition" runat="server" Text="Cancel" OnClick="btnCancelPosition_Click" CausesValidation="False"></asp:Button>
				</div>
			</div>
		</div>
	</asp:Panel>
</asp:Content>
