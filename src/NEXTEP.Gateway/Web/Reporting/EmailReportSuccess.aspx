<%@ page title="Email Report Success" language="C#" masterpagefile="~/MynextepPage.Master" autoeventwireup="true" codebehind="EmailReportSuccess.aspx.cs" inherits="NEXTEP.Gateway.Web.Reporting.EmailReportSuccess" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:content id="cMainContent" contentplaceholderid="cphu" runat="server">
	<div class="clearfix">
		<div class="editorContainer" style="padding: 0;">
			<div class="editor">
				<div class="editorbody" style="padding-left: 4px;">
					<asp:label id="lblEmailReportSuccess" runat="server" text="" cssclass="labelText"></asp:label>
					<br/>
					<asp:listview runat="server" id="lvEmails">
						<LayoutTemplate>
							<ul runat="server" id="itemPlaceholder"/>
						</LayoutTemplate>
						<ItemTemplate><li class="labelText"><%# Container.DataItem %></li></ItemTemplate>
					</asp:listview>
					<br/>
					<asp:button runat="server" id="btnDone" text="Done" onclick="btnDone_Click" />
				</div>
			</div>
		</div>
	</div>
</asp:content>
