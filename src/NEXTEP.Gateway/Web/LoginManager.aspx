<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" Title="Login Page Manager" AutoEventWireup="true" CodeBehind="LoginManager.aspx.cs" Inherits="NEXTEP.Gateway.Web.LoginManager" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<asp:Content ID="Script" ContentPlaceHolderID="head" runat="server">

</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">

	<div class="pageToolbar clearfix">
		<div class="fl" style="width: 40%;">
			<telerik:RadAsyncUpload runat="server" ID="uplader"  TargetFolder="" ></telerik:RadAsyncUpload>
			<asp:Button runat="server" id="uploadOk" Text="OK" OnClick="uploadOk_Click"/>
		</div>

		<div class="fr" style="width: 60%;">
			<div  style="height: 150px; overflow: auto">
				<asp:BulletedList runat="server" ID="ImageList"></asp:BulletedList>
			</div>
		</div>
	</div>
	<div class="editor" style="margin-top: 15px;">
		<div>Tooltip Title: <asp:TextBox runat="server" ID="tooltipText"></asp:TextBox></div>
		<br />
		<div>
			<asp:TextBox runat="server" ID="LoginSiteEditor" TextMode="MultiLine" Height="400px" Width="99%"></asp:TextBox>
		</div>
	</div>
	<div class="editorfooter clearfix">
		<div class="fr">
			<asp:Button ID="btnRestoreOriginal" runat="server" OnClick="btnRestoreOriginal_Click" Text="Restore Original" />
			<asp:Button ID="btnUndoChanges" runat="server" OnClick="btnUndoChanges_Click" Text="Undo Changes" />
			<asp:Button ID="btnSave" runat="server" OnClick="btnSave_Click" Text="Save" />
		</div>
	</div>
</asp:Content>