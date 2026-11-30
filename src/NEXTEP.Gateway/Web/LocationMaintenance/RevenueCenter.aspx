<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="RevenueCenter.aspx.cs" Inherits="NEXTEP.Gateway.Web.LocationMaintenance.RevenueCenter" Title="RevenueCenter" %>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">	

    <asp:Panel ID="pnlMenu" runat="server">
        <div id="divRevenueCenter" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnRevenueCenter" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/items.jpg" OnClick="btnRevenueCenter_Click" />
						</td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkRevenueCenter" runat="server" CssClass="menuPageText" Text="Revenue Center" OnClick="lnkRevenueCenter_Click"></asp:LinkButton>
						</td>
						<td class="menuDescription">
							<asp:Label ID="lblRevenueCenter" runat="server" CssClass="menuPageText" Text="Perform Revenue Center Maintenance" />
						</td>
					</tr>
				</table>
			</fieldset>
		</div>

        <div id="divDrawerManagement" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnDrawerManagement" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/items.jpg" OnClick="btnDrawerManagement_Click" />
						</td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkDrawerManagement" runat="server" CssClass="menuPageText" Text="Drawer Management" OnClick="lnkDrawerManagement_Click"></asp:LinkButton>
						</td>
						<td class="menuDescription">
							<asp:Label ID="lblDrawerManagement" runat="server" CssClass="menuPageText" Text="Perform Remote Drawer Balancing and Check the Status of a Drawer" />
						</td>
					</tr>
				</table>
			</fieldset>
		</div>

        <div id="divLogBook" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnLogBook" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/items.jpg" OnClick="btnLogBook_Click" />
						</td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkLogBook" runat="server" CssClass="menuPageText" Text="Log Book" OnClick="lnkLogBook_Click"></asp:LinkButton>
						</td>
						<td class="menuDescription">
							<asp:Label ID="lblLogBook" runat="server" CssClass="menuPageText" Text="Add, Modify, and Delete Items from the Log book" />
						</td>
					</tr>
				</table>
			</fieldset>
		</div>

		<div id="divMenuImages" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnMenuImages" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/items.jpg" OnClick="btnMenuImages_Click" />
						</td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkMenuImages" runat="server" CssClass="menuPageText" Text="Menu Images" OnClick="lnkMenuImages_Click"></asp:LinkButton>
						</td>
						<td class="menuDescription">
							<asp:Label ID="lblMenuImages" runat="server" CssClass="menuPageText" Text="Manage Menu Images" />
						</td>
					</tr>
				</table>
			</fieldset>
		</div>

		<div id="divSurveys" class="menuArea">
			<fieldset class="menuBorder">
				<table class="menuItem" >
					<tr>
						<td class="menuImage">
							<asp:ImageButton ID="btnSurveys" runat="server" Height="34px" Width="34px" ImageUrl="~/Images/Surveys.png" OnClick="btnSurveys_Click" />
						</td>
						<td class="menuTitle">
							<asp:LinkButton ID="lnkSurveys" runat="server" CssClass="menuPageText" Text="Surveys" OnClick="btnSurveys_Click"></asp:LinkButton>
						</td>
						<td class="menuDescription">
							<asp:Label ID="lblSurveys" runat="server" CssClass="menuPageText" Text="Create, Modify and Delete User Surveys" />
						</td>
					</tr>
				</table>
			</fieldset>
		</div>
    </asp:Panel>
 
</asp:Content>
