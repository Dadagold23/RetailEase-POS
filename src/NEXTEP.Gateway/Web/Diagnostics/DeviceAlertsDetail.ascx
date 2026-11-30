<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="DeviceAlertsDetail.ascx.cs" Inherits="NEXTEP.Gateway.Web.Diagnostics.DeviceAlertsDetail" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<telerik:RadGrid ID="grdDeviceDiagnostic" runat="server" OnItemDataBound="grdDeviceDiagnostic_ItemDataBound"  Width="774px"> 
	<ClientSettings AllowRowsDragDrop="false" >
	    <Selecting AllowRowSelect="false" EnableDragToSelectRows="false" />
	    <Scrolling AllowScroll="True" UseStaticHeaders="True" />
    </ClientSettings>
    <MasterTableView AutoGenerateColumns="False" TableLayout="Fixed"  NoMasterRecordsText="No Event Data Found!">
		<Columns>
            <telerik:GridImageColumn UniqueName="Severity" HeaderText="Severity"  DataImageUrlFields="Severity">
				<ItemStyle ForeColor="#1b3e91" />
                <HeaderStyle HorizontalAlign="Left" Width="200px" />
			</telerik:GridImageColumn>
            <telerik:GridBoundColumn DataField="Date / Time" HeaderText="Date / Time" SortExpression="Date / Time"  DataFormatString="{0:MM/dd/yyyy hh:mm tt}" HtmlEncode="False">
				<ItemStyle HorizontalAlign="Left" />
				<HeaderStyle HorizontalAlign="Left" />
			</telerik:GridBoundColumn>
            <telerik:GridBoundColumn DataField="Description" HeaderText="Description">
				<ItemStyle HorizontalAlign="Left" />
				<HeaderStyle HorizontalAlign="Left"  Width="300px"/>
			</telerik:GridBoundColumn>
		</Columns>
    </MasterTableView>
</telerik:RadGrid>