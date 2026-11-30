<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="TrainingMaterials.aspx.cs" Inherits="NEXTEP.Gateway.Web.TrainingMaterials.TrainingMaterials" Title="Training" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
  <script type="text/javascript">
  		_resizeGrid = '<%= rgMaterials.ClientID %>';
  		_resizeGridOffset = 50;
	</script>
</asp:Content>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
	<script type="text/javascript">
		  function ShowTraining(name, description)
		  {
		      window.open("Viewer.aspx?fileName=" + name + "&Description=" + description, 'TrainingMaterial', 'resizable=0,menubar=1,toolbar=0,status=0,directories=1,width=762,height=371');
		  }
	</script>

	<telerik:RadGrid ID="rgMaterials" runat="server" OnItemDataBound="rg_ItemDataBound">
		<ClientSettings>
			<Scrolling AllowScroll="true" SaveScrollPosition="true" ScrollHeight="500px" UseStaticHeaders="true" />
			<ClientEvents OnGridCreated="SetGridSize" />
		</ClientSettings>
		<MasterTableView DataKeyNames="MaterialID">
			<Columns>
				<telerik:GridTemplateColumn HeaderText="Select a video to view" SortExpression="Description">
					<EditItemTemplate>
						<asp:TextBox ID="TextBox2" runat="server" Text='<%# Bind("Description") %>'></asp:TextBox>
					</EditItemTemplate>
					<ItemTemplate>
						<asp:LinkButton ID="lbViewItem" runat="server" CommandArgument='<%# Eval("FileName") %>'
								CommandName="ViewItem" Text='<%# Eval("Description") %>'></asp:LinkButton>
					</ItemTemplate>
					<ItemStyle HorizontalAlign="Left" />
				</telerik:GridTemplateColumn>

				<telerik:GridBoundColumn DataField="FileName" HeaderText="FileName" SortExpression="FileName" Visible="False" ItemStyle-HorizontalAlign="Left" />
			</Columns>
		</MasterTableView>
	</telerik:RadGrid>
</asp:Content>
