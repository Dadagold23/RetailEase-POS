<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="OMSJobCriteriaEditForm.ascx.cs" Inherits="NEXTEP.Gateway.Web.SystemManagement.Shared.OMSJobCriteriaEditForm" %>
<script src="../../../Scripts/jquery-1.11.1.min.js" type="text/javascript"></script>
	<script type="text/javascript">
	    $(document).ready(function () {
	        HideControls();
	    });

	    function HideControls() {

	        var selectedType = $("#<%= ddlType.ClientID %> option:selected").text();
		    if (selectedType === 'Device Type' || selectedType === 'Event' || selectedType === 'Order Type' || selectedType == "Device Name") {
		        $('#NameRow').hide();
		        $("#<%= txtName.ClientID %>").val('');

				if (selectedType === 'Event') {
				    $("#textValue").hide();
				    $("#orderddlValue").hide();
				    $("#eventddlValue").show();
				} else if (selectedType === 'Order Type') {
				    $("#textValue").hide();
				    $("#eventddlValue").hide();
				    $("#orderddlValue").show();
				}
				else {
				    $("#orderddlValue").hide();
				    $("#eventddlValue").hide();
				    $("#textValue").show();
				}
            }
            else {
                $('#NameRow').show();
                $("#orderddlValue").hide();
                $("#eventddlValue").hide();
                $("#textValue").show();
            }
        }

	</script>
<table class="pageToolbar" style="width: 100%">
	<tr>
		<td align="left" style="height: 27px">
			<asp:Label ID="lblType" runat="server" CssClass="labelText" Text="Type:" />&nbsp;
		</td>
		<td style="text-align: left">
			<asp:DropDownList ID="ddlType" runat="server" onchange="HideControls()">
			</asp:DropDownList>
			
		</td>
	</tr>
	<tr id="NameRow">
		<td style="width: 100px">
			<asp:Label ID="lblName" runat="server" CssClass="labelText" Text="Name:" />&nbsp;
		</td>
		<td>
			<asp:TextBox runat="server" ID="txtName" CssClass="dataText"></asp:TextBox>
			
		</td>
	</tr>
	<tr>
		<td style="width: 100px">
			<asp:Label ID="lblOperator" runat="server" CssClass="labelText" Text="Operator" />
		</td>
		<td>
			<asp:DropDownList ID="ddlOperator" runat="server">
			</asp:DropDownList>
		</td>
	</tr>
	<tr>
		<td style="width: 100px">
			<asp:Label ID="lblValue" runat="server" CssClass="labelText" Text="Value:" />&nbsp;
		</td>
		<td id="textValue">
			<asp:TextBox runat="server" ID="txtValue" CssClass="dataText"></asp:TextBox>
		</td>
		<td id="eventddlValue"> 
			<asp:DropDownList ID="ddlPrintEvent" runat="server">
			</asp:DropDownList>
		</td>
		<td id="orderddlValue"> 
			<asp:DropDownList ID="ddlPrintOrder" runat="server">
			</asp:DropDownList>
		</td>
	</tr>
	<tr>
		<td colspan="2">
			<asp:Button ID="btnSave" CommandName="PerformInsert" Width="80px"
				Text="Save" runat="server" />
			<asp:Button ID="btnCancel" CommandName="Cancel" Width="80px" 
				Text="Cancel" runat="server" />
		</td>
	</tr>
</table>

