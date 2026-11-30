<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Notifications.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.Notifications" Title="Notification Maintenance" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
	Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>


<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server"> 
	<script>
		_ph_offset = 40;
		_ph_SetMainContent = true;

		_resizeGrid = '<%= rgNotifications.ClientID %>';
			_resizeGridOffset = 125;
	</script>

    <script type="text/javascript">

        function pageLoad() {
            HideLoadingTimer();
        }

        function rgNotifications_Command(sender, args) {
            if (args.get_commandName() == "ExpireNotification") {
                ShowLoading('Expiring Notifications...');
            }
        }

        function validateCompanyforBroadcast(sender, args)
        {
            if (document.getElementById("<%=notBroadcast.ClientID %>").checked) {
                var ddl = document.getElementById("<%=notCompany.ClientID %>");
                if (ddl.selectedIndex <= 0) {
                    args.IsValid = false
                }
            }
        }
        function checkTextAreaMaxLength(textBox, e, length) {

            var mLen = textBox["MaxLength"];
            if (null == mLen)
                mLen = length;

            var maxLength = parseInt(mLen);
            if (!checkSpecialKeys(e)) {
                if (textBox.value.length > maxLength - 1) {
                    if (window.event)//IE
                        e.returnValue = false;
                    else//Firefox
                        e.preventDefault();
                }
            }
        }
        function checkSpecialKeys(e) {
            if (e.keyCode != 8 && e.keyCode != 46 && e.keyCode != 37 && e.keyCode != 38 && e.keyCode != 39 && e.keyCode != 40)
                return false;
            else
                return true;
        }
        function showProgress() {
            if (Page_ClientValidate()) {
                ShowLoading('Saving Notifications...');
            }
        }
    </script>

	<asp:Panel ID="pnlList" runat="server" Visible="false">
		<div class="pageToolbar">
				<asp:DropDownList ID="ddlFutureOrPast" AutoPostBack="true" CausesValidation="false" runat="server" OnSelectedIndexChanged="ddlFutureOrPast_SelectedIndexChanged">
					<asp:ListItem Value="CurrentAndFuture" Text="Current And Future"></asp:ListItem>
					<asp:ListItem Value="Past" Text="Past"></asp:ListItem>
				</asp:DropDownList>
            &nbsp;
				<asp:Button ID="newNotificationBtn" runat="server" Text="Create New Notification" OnClick="newNotificationBtn_Click" />
		</div>

		<telerik:RadGrid ID="rgNotifications" runat="server" Width="100%" OnItemCommand="Notifications_ItemCommand" OnItemDataBound="rgNotifications_ItemDataBound">
			<ClientSettings>
				<Scrolling AllowScroll="true" SaveScrollPosition="true" UseStaticHeaders="true" ScrollHeight="200px" />
				<ClientEvents OnGridCreated="SetGridSize" />
                <ClientEvents OnCommand="rgNotifications_Command" />
			</ClientSettings>
			<MasterTableView DataKeyNames="NotificationId" NoMasterRecordsText="No Current or Future Notifications" AllowSorting="false">
				<Columns>
					<telerik:GridButtonColumn CommandName="Edit" DataTextField="Title" HeaderText="Title">

					</telerik:GridButtonColumn>
					
					<telerik:GridBoundColumn DataField="StartDate" HeaderText="Start" DataFormatString="{0:g}">
						<HeaderStyle Width="150px" />
						<ItemStyle Width="150px" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="EndDate" HeaderText="End" DataFormatString="{0:g}">
						<HeaderStyle Width="150px" />
						<ItemStyle Width="150px" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="Placement" HeaderText="Placement">
						<HeaderStyle Width="75px" HorizontalAlign="Center" />
						<ItemStyle Width="75px" HorizontalAlign="Center" />
					</telerik:GridBoundColumn>

					<telerik:GridImageColumn UniqueName="Dismissible" DataImageUrlFormatString="~/Images/Dismissible_{0}.png" DataImageUrlFields="Dismissible" HeaderText="Can Close">
						<HeaderStyle Width="75px" HorizontalAlign="Center" />
						<ItemStyle Width="75px" HorizontalAlign="Center" />
					</telerik:GridImageColumn>

					<telerik:GridBoundColumn DataField="CompanyId" Visible="false"></telerik:GridBoundColumn>
					<telerik:GridBoundColumn DataField="Type" Visible="false"></telerik:GridBoundColumn>

					<telerik:GridButtonColumn UniqueName="CopyNotification" CommandName="CopyNotification" Text="Copy" HeaderText="" Visible="false">
						<ItemStyle Width="50px" HorizontalAlign="Center" />
						<HeaderStyle Width="50px" HorizontalAlign="Center" />
					</telerik:GridButtonColumn>

					<telerik:GridButtonColumn UniqueName="ExpireNotification" CommandName="ExpireNotification" Text="Expire" HeaderText="" Visible="false">
						<ItemStyle Width="50px" HorizontalAlign="Center" />
						<HeaderStyle Width="50px" HorizontalAlign="Center" />
					</telerik:GridButtonColumn>

					<telerik:GridButtonColumn UniqueName="ActivateNotification" CommandName="ActivateNotification" Text="Activate Copy" HeaderText="" Visible="false">
						<ItemStyle Width="100px" HorizontalAlign="Center" />
						<HeaderStyle Width="100px" HorizontalAlign="Center" />
					</telerik:GridButtonColumn>
				</Columns>
			</MasterTableView>
		</telerik:RadGrid>

	</asp:Panel>

	<asp:Panel ID="pnlEdit" runat="server" Visible="false">
		<div class="editorContainer" style="width: 100%;">
			<div class="editorTitle"style="text-align:center">
				<asp:Label ID="lblTitle" runat="server" Text="Notification" CssClass="editorTitleText"></asp:Label>
			</div>

			<div class="editor">
				<div class="control-group">
					<label class="labelText">Start Date:</label>
					<telerik:RadDateTimePicker CssClass="dataText" ID="notStartDate" style="display: inline-block" runat="server"></telerik:RadDateTimePicker>

					<asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="notStartDate" Display="Dynamic" ErrorMessage="Please enter the notification start date time!">*</asp:RequiredFieldValidator>
					<ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender3" runat="server" TargetControlID="RequiredFieldValidator3" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				</div>

				<div class="control-group">
					<label class="labelText">End Date:</label>
					<telerik:RadDateTimePicker CssClass="dataText" ID="notEndDate" style="display: inline-block" runat="server"></telerik:RadDateTimePicker>

					<asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="notEndDate" Display="Dynamic" ErrorMessage="Please enter the notification end date time!">*</asp:RequiredFieldValidator>
					<ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender4" runat="server" TargetControlID="RequiredFieldValidator4" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				</div>

				<div class="control-group">
					<label class="labelText">Title:</label>
					<asp:TextBox ID="notTitle" CssClass="dataText" runat="server"></asp:TextBox>

					<asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="notTitle" Display="Dynamic" ErrorMessage="Please enter the notification title!">*</asp:RequiredFieldValidator>
					<ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server" TargetControlID="RequiredFieldValidator1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				</div>

				<div class="control-group">
					<label class="labelText" style="vertical-align: top;">Text:</label>
					<asp:TextBox ID="notText" CssClass="dataText" TextMode="MultiLine" Rows="5" Width="200px" runat="server" MaxLength="500" onkeyDown="checkTextAreaMaxLength(this,event,'500');"></asp:TextBox>

					<asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="notText" Display="Dynamic" ErrorMessage="Please enter the notification text!">*</asp:RequiredFieldValidator>
					<ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="server" TargetControlID="RequiredFieldValidator2" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				</div>

				<div class="control-group">
					<label class="labelText">Placement:</label>
					<asp:DropDownList CssClass="dataText" ID="notPlacement" AutoPostBack="true" runat="server" OnSelectedIndexChanged="notPlacement_SelectedIndexChanged" CausesValidation="false">
						<asp:ListItem Value="0" Text="Top"></asp:ListItem>
						<asp:ListItem Value="1" Text="Overlay"></asp:ListItem>
					</asp:DropDownList>
				</div>

				<div class="control-group">
					<label class="labelText">Type:</label>
					<asp:DropDownList CssClass="dataText" ID="notType" runat="server">
						<asp:ListItem Value="info" Text="Info"></asp:ListItem>
						<asp:ListItem Value="warning" Text="Warning"></asp:ListItem>
						<asp:ListItem Value="error" Text="Critical Alert"></asp:ListItem>
					</asp:DropDownList>
				</div>

				<div class="control-group">
					<label class="labelText">Company:</label>
					<asp:DropDownList CssClass="dataText" ID="notCompany" runat="server" CausesValidation="true"></asp:DropDownList>
                    <asp:CustomValidator id="cvCompany" runat="server" ControlToValidate = "notCompany"
                        ErrorMessage = "A Company is required if Broadcast is selected" ValidateEmptyText="True" ClientValidationFunction="validateCompanyforBroadcast">*</asp:CustomValidator>
                    <ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender5" runat="server" TargetControlID="cvCompany" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
				</div>

				<div class="control-group">
					<label class="labelText">Can Close:</label>
					<asp:CheckBox CssClass="dataText" ID="notDismissible" runat="server"></asp:CheckBox>
				</div>

                <div class="control-group">
					<label class="labelText">Broadcast to All Locations:</label>
					<asp:CheckBox CssClass="dataText" ID="notBroadcast" runat="server" CausesValidation="true"></asp:CheckBox>
				</div>
				
				<div class="control-group">
					<asp:Button id="Save" runat="server" CausesValidation="true" Text="Save" OnClick="Save_Click" OnClientClick="showProgress();" />
					<asp:Button id="Cancel" runat="server" CausesValidation="false" Text="Cancel" OnClick="Cancel_Click" />
				</div>
			</div>
		</div>
	</asp:Panel>

</asp:Content>