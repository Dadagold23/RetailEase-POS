<%@ Page Title="Retrieve Logs" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="RetrieveLogs.aspx.cs" Inherits="NEXTEP.Gateway.Web.WebDashboard.RetrieveLogs" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
	<script type="text/javascript">
		var LogsTimePickerStart;
		var LogsTimePickerEnd;

		var SoftwareLogsTimePickerStart;
		var SoftwareLogsTimePickerEnd;

		var ProxyLogsTimePickerStart;
		var ProxyLogsTimePickerEnd;

		
		function validateLogs(sender, args) {
			var Date1 = new Date(LogsTimePickerStart.get_selectedDate());
			var Date2 = new Date(LogsTimePickerEnd.get_selectedDate());
			args.IsValid = true;
			if ((Date2 - Date1) < 0) {
				args.IsValid = false;
			}
		}

		function validateSoftwareLogs(sender, args) {
			var Date1 = new Date(SoftwareLogsTimePickerStart.get_selectedDate());
			var Date2 = new Date(SoftwareLogsTimePickerEnd.get_selectedDate());
			args.IsValid = true;
			if ((Date2 - Date1) < 0) {
				args.IsValid = false;
			}
		}

		function validateProxyLogs(sender, args) {
			var Date1 = new Date(SoftwareLogsTimePickerStart.get_selectedDate());
			var Date2 = new Date(SoftwareLogsTimePickerEnd.get_selectedDate());
			args.IsValid = true;
			if ((Date2 - Date1) < 0) {
				args.IsValid = false;
			}
		}


	
		function onLoadLogsTimePickerStart(sender, args) {
			LogsTimePickerStart = sender;
		}

		function onLoadLogsTimePickerEnd(sender, args) {
			LogsTimePickerEnd = sender;
		}

		function onLoadSoftwareLogsTimePickerStart(sender, args) {
			SoftwareLogsTimePickerStart = sender;
		}

		function onLoadSoftwareLogsTimePickerEnd(sender, args) {
			SoftwareLogsTimePickerEnd = sender;
		}

		function onLoadProxyLogsTimePickerStart(sender, args) {
			ProxyLogsTimePickerStart = sender;
		}

		function onLoadProxyLogsTimePickerEnd(sender, args) {
			ProxyLogsTimePickerEnd = sender;
		}
	
     </script>
</asp:Content>


<asp:Content ID="Content2" ContentPlaceHolderID="cphu" runat="server">

	<div class="editorContainer">
		<div class="editorTitle">
			<asp:Label ID="lblMenuInfo" runat="server" Text="Retrieve Logs" />
		</div>

		<div class="editor">
            <div class="clearfix editorfooter">
			    <div class="fr">
				    <asp:Button id="GetLogsBtn2" runat="server" Text="Get Logs" UseSubmitBehavior="true" CausesValidation="true" OnClick="GetLogsBtn_Click" />
			    </div>
		    </div>
			<div class="clearfix" style="margin-top: 10px;">

				<div class="fl" style="width: 45%">
					<div class="editorContainer">
						<div class="editorTitle">
							email list
						</div>

						<div>
							<asp:DropDownList ID="newEmailddl"  runat="server"></asp:DropDownList>
							<asp:Button ID="addEmailBtn" runat="server" OnClick="addEmailBtn_Click" Text="Add Email" />
						</div>

						<div>
							<asp:ListBox ID="emailsLB" CssClass="labelText" runat="server" Height="200px"></asp:ListBox>
						</div>

						<div>
							<asp:Button ID="removeEmailBtn" runat="server" Text="Remove Selected Email" OnClick="removeEmailBtn_Click" CausesValidation="false" UseSubmitBehavior="false" />
						</div>

					</div>

					<div class="editorContainer" style="margin-top: 10px">
						<div class="editorTitle">
							Notes
						</div>

						<div class="editor">
							<asp:TextBox ID="NotesTB" runat="server" Rows="10" Width="323" TextMode="MultiLine"></asp:TextBox>
						</div>
					</div>
					
					<div class="editorContainer" style="margin-top: 10px">
						<div class="editorTitle">
							Software Update Logs
						</div>

						<div class="editor">
							<div style="margin-top: 10px">
								<asp:CheckBox id="SULogsEnabled" runat="server" CssClass="labelText" Text="Include Software Update Logs" Checked="false"/>
							</div>

							<div style="margin-top: 10px">
								<label style="display: inline-block; width: 75px;" class="labelText">Start Date:</label>
								<telerik:RadDateTimePicker ID="SUStartDate" runat="server" style="display: inline-block; width: 250px;">
									<DateInput runat="server" ID="SUStartDateInput" ClientEvents-OnLoad="onLoadSoftwareLogsTimePickerStart"></DateInput>
								</telerik:RadDateTimePicker>
								<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator1" ControlToValidate="SUStartDate" EnableClientScript="true" Display="Dynamic" Text="* required"></asp:RequiredFieldValidator>
							</div>

							<div style="margin-top: 10px">
								<label style="display: inline-block; width: 75px;" class="labelText">End Date:</label>
								<telerik:RadDateTimePicker ID="SUEndDate" runat="server" style="display: inline-block; width: 250px;">
									<DateInput runat="server" ID="SUEndDateInput" ClientEvents-OnLoad="onLoadSoftwareLogsTimePickerEnd"></DateInput>
								</telerik:RadDateTimePicker>
								<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator2" ControlToValidate="SUEndDate" EnableClientScript="true" Display="Dynamic" Text="* required"></asp:RequiredFieldValidator>
								
								<asp:CustomValidator id="SUDateValidator" runat="server" ControlToValidate="SUEndDate" EnableClientScript="true" ClientValidationFunction="validateSoftwareLogs" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is greater than or equal to Start Date." Display="Dynamic"></asp:CustomValidator>
								<ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server" TargetControlID="SUDateValidator" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
							</div>

						</div>
					</div>
					
					<div class="editorContainer" style="margin-top: 10px">
						<div class="editorTitle">
							Software Update Proxy Logs
						</div>

						<div class="editor">
							<div style="margin-top: 10px">
								<asp:CheckBox id="ProxyLogsEnabled" runat="server" CssClass="labelText" Text="Include Software Update Proxy Logs" Checked="false"/>
							</div>

							<div style="margin-top: 10px">
								<label style="display: inline-block; width: 75px;" class="labelText">Start Date:</label>
								<telerik:RadDateTimePicker ID="ProxyStartDate" runat="server" style="display: inline-block; width: 250px;">
									<DateInput runat="server" ID="ProxyStartDateInput" ClientEvents-OnLoad="onLoadProxyLogsTimePickerStart"></DateInput>
								</telerik:RadDateTimePicker>
								<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator3" ControlToValidate="ProxyStartDate" EnableClientScript="true" Display="Dynamic" Text="* required"></asp:RequiredFieldValidator>
							</div>

							<div style="margin-top: 10px">
								<label style="display: inline-block; width: 75px;" class="labelText">End Date:</label>
								<telerik:RadDateTimePicker ID="ProxyEndDate" runat="server" style="display: inline-block; width: 250px;">
									<DateInput runat="server" ID="ProxyEndDateInput" ClientEvents-OnLoad="onLoadProxyLogsTimePickerEnd"></DateInput>
								</telerik:RadDateTimePicker>
								<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator4" ControlToValidate="ProxyEndDate" EnableClientScript="true" Display="Dynamic" Text="* required"></asp:RequiredFieldValidator>

								<asp:CustomValidator id="ProxyDateValidator" runat="server" ControlToValidate="ProxyEndDate" EnableClientScript="true" ClientValidationFunction="validateProxyLogs" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is greater than or equal to Start Date." Display="Dynamic"></asp:CustomValidator>
								<ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender3" runat="server" TargetControlID="ProxyDateValidator" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
							</div>

						</div>
					</div>		                
        
                    
                </div>
                	
				<div class="fr" style="width: 50%">

					<div class="editorContainer">
						<div class="editorTitle">
							Logs
						</div>

						<div class="editor">
							<div style="margin-top: 10px">
								<label style="display: inline-block; width: 75px;" class="labelText">Start Date:</label>
								<telerik:RadDateTimePicker ID="startDate" runat="server" style="display: inline-block; width: 250px;">
									<DateInput runat="server" ID="startDateInput" ClientEvents-OnLoad="onLoadLogsTimePickerStart"></DateInput>
								</telerik:RadDateTimePicker>

								<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator6" ControlToValidate="startDate" EnableClientScript="true" Display="Dynamic" Text="* required"></asp:RequiredFieldValidator>
							</div>

							<div style="margin-top: 10px">
								<label style="display: inline-block; width: 75px;" class="labelText">End Date:</label>
								<telerik:RadDateTimePicker ID="endDate" runat="server" style="display: inline-block; width: 250px;">
									<DateInput runat="server" ID="endDateInput" ClientEvents-OnLoad="onLoadLogsTimePickerEnd"></DateInput>
								</telerik:RadDateTimePicker>

								<asp:RequiredFieldValidator runat="server" ID="RequiredFieldValidator5" ControlToValidate="endDate" EnableClientScript="true" Display="Dynamic" Text="* required"></asp:RequiredFieldValidator>

								<asp:CustomValidator id="DateValidator" runat="server" ControlToValidate="endDate" EnableClientScript="true" ClientValidationFunction="validateLogs" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is greater than or equal to Start Date." Display="Dynamic"></asp:CustomValidator>
								<ajaxToolkit:ValidatorCalloutExtender ID="ValidatorCalloutExtender2" runat="server" TargetControlID="DateValidator" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
							</div>

							<div style="margin-top: 10px">
								<asp:CheckBox id="tmLogs" runat="server" CssClass="labelText" Text="TM Server" Checked="false"/>
								<asp:CheckBox id="allCLientLogs" runat="server" CssClass="labelText" Text="All Clients" Checked="false" AutoPostBack="true" CausesValidation="false" OnCheckedChanged="allCLientLogs_CheckedChanged" />
                                <asp:CheckBox id="mobileLogs" runat="server" CssClass="labelText" Text="Mobile Logs" Checked="false" AutoPostBack="true" CausesValidation="false" Visible="false" />
							</div>

							<div style="margin-top: 10px" id="logsCBLcontainer" runat="server" visible="true">
								<label class="labelText">Select which Clients</label>
								<asp:CheckBoxList ID="logsCBL" runat="server" CssClass="labelText"></asp:CheckBoxList>
							</div>
						</div>
					</div>

					
					<div class="editorContainer" style="margin-top: 10px;">
						<div class="editorTitle">Screenshot</div>
						<div style="margin-top: 10px;">
							<asp:CheckBox id="tmScreenshot" CssClass="labelText" runat="server" Text="TM Server" Checked="false" />
							<asp:CheckBox id="allClientScreenshots" CssClass="labelText" runat="server" Text="All Clients" Checked="false" AutoPostBack="true" CausesValidation="false" OnCheckedChanged="allClientScreenshots_CheckedChanged" />
						</div>
					
						<div style="margin-top: 10px;" id="screenCBLcontainer" runat="server" visible="true">
							<label class="labelText">Select which Clients</label>
							<asp:CheckBoxList ID="screenshotCBL" runat="server" CssClass="labelText"></asp:CheckBoxList>
						</div>
					</div>

					
                    <div class="editorContainer" style="margin-top: 10px;">
						<div class="editorTitle">Process Info</div>
						<div style="margin-top: 10px;">
							<asp:CheckBox id="tmProcInfo" CssClass="labelText" runat="server" Text="TM Server" Checked="false" />
							<asp:CheckBox id="allClientProcInfo" CssClass="labelText" runat="server" Text="All Clients" Checked="false" AutoPostBack="true" CausesValidation="false" OnCheckedChanged="allClientProcInfo_CheckedChanged" />
						</div>
					
						<div style="margin-top: 10px;" id="procCBLcontainer" runat="server" visible="true">
							<label class="labelText">Select which Clients</label>
							<asp:CheckBoxList CssClass="labelText" ID="procInfoCBL" runat="server"></asp:CheckBoxList>
						</div>
					</div>

					<div class="editorContainer" style="margin-top: 10px;">
						<div class="editorTitle">File Info</div>
						<div style="margin-top: 10px;">
							<asp:CheckBox id="tmFileInfo" CssClass="labelText" runat="server" Text="TM Server" Checked="false" />
							<asp:CheckBox id="allClientFileInfo" CssClass="labelText" runat="server" Text="All Clients" Checked="false" AutoPostBack="true" CausesValidation="false" OnCheckedChanged="allClientFileInfo_CheckedChanged" />
						</div>
					
						<div style="margin-top: 10px;" id="fileCBLcontainer" runat="server" visible="true">
							<label class="labelText">Select which Clients</label>
							<asp:CheckBoxList ID="fileInfoCBL" CssClass="labelText" runat="server"></asp:CheckBoxList>
						</div>
					 </div>
                     
                     
	  	      <!-- Adding UI for Order xml -->
                    <div class="editorContainer" style="margin-top: 10px;">
						<div class="editorTitle">OrderXml</div>
						<div style="margin-top: 10px">
								<asp:CheckBox id="OrderXmlEnabled" runat="server" CssClass="labelText" Text="Include OrderXml" Checked="false"/>
					   </div>

						<div style="margin-top: 10px;" id="Div1" runat="server" visible="true">
							<label class="labelText">OrderId</label>
							<asp:TextBox ID ="OrderXmlTB" runat="server"  ></asp:TextBox>
						</div>
					</div>

                </div>
	         </div>
		   </div>
           
		<div class="clearfix editorfooter">
			<div class="fr">
				<asp:Button id="GetLogsBtn" runat="server" Text="Get Logs" UseSubmitBehavior="true" CausesValidation="true" OnClick="GetLogsBtn_Click" />
			</div>
		</div>
</div>

</asp:Content>
