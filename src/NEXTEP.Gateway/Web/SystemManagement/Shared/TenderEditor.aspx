<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="TenderEditor.aspx.cs"
	Inherits="NEXTEP.Gateway.Web.SystemManagement.Shared.TenderEditor" Title="Tender Editor" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
	
	<table class="editorContainer" width="800px" style="text-align: left">
		<tr id="criteriaGrid">
			<td>
				<telerik:RadGrid OnNeedDataSource="TenderEditorGrid_NeedDataSource" OnItemDataBound="TenderEditorGrid_ItemDataBound"
					GridLines="None" ID="TenderEditorGrid" Style="border: 0" runat="server" AllowPaging="false" AllowSorting="false"
                    AllowAutomaticUpdates="True" EnableLinqExpressions="false" EnableEmbeddedSkins="false" Skin="NEXTEP">
					<MasterTableView AutoGenerateColumns="False" DataKeyNames="PaymentTypeId" TableLayout="Fixed"
						NoMasterRecordsText="No Tender buttons defined for this location" ClientDataKeyNames="PaymentTypeId"
						BorderStyle="None" Width="800px"  EditMode="InPlace">
                        <BatchEditingSettings EditType="Cell" />
						<Columns>
                            <telerik:GridBoundColumn UniqueName="PaymentTypeId" DataField="PaymentTypeId" HeaderText="Payment Type" HeaderStyle-Width="100px" Display="true">
							</telerik:GridBoundColumn>
                            <telerik:GridTemplateColumn UniqueName="txtLocationDescription" HeaderText="Location Description" HeaderStyle-Width="100px" >
                                <ItemTemplate>
                                    <asp:TextBox Width="160px" ID="txtLocationDescription" AutoPostBack="false" runat="server" Text='<%# Bind("LocationDescription") %>' MaxLength="32"></asp:TextBox>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
                            <telerik:GridTemplateColumn UniqueName="lblCustomerDescription" HeaderText="Customer Description" HeaderStyle-Width="100px">
                                <ItemTemplate>
                                    <asp:Label ID="lblCustomerDescription" runat="server" Text='<%# Bind("CustomerDescription") %>'></asp:Label>
                                </ItemTemplate>
                            </telerik:GridTemplateColumn>
						</Columns>
					</MasterTableView>

					<ClientSettings>
						<Scrolling AllowScroll="True" UseStaticHeaders="true" />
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
                                &nbsp;<asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" Width="60px" />
                                &nbsp;<asp:Button ID="btnResetXML" runat="server" Text="Reset" OnClick="btnResetXML_Click" Width="60px" />
								&nbsp;<asp:Button ID="btnCancelEdit" runat="server" Text="Cancel"
							    OnClick="btnCancelEdit_Click" Width="60px" OnClientClick="return confirm('Continue without saving?');" />
							</div>
						</td>
					</tr>
				</table>
			</td>
		</tr>
	</table>
</asp:Content>