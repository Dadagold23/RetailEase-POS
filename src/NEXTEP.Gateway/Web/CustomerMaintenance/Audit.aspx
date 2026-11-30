<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Audit.aspx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.Audit" Title="Untitled Page" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cphu" runat="server">
	<script type="text/javascript">
		_resizeGrid = '<%= gvAudit.ClientID %>';
	    _resizeGridOffset = 50;

		$(document).ready(function () {
			//override labels for splash

            let parentMenu = 'LocationMenus';
			let parentTitle = 'Menus - Default';
			let originalPath = 'CustomerMaintenance/Audit.aspx';
			let destPath = 'MenuManagement/Menu.aspx';
			let currentURL = window.location.pathname;

            if (getQueryStringArgByName('tableName')) {
                parentMenu = getQueryStringArgByName('tableName');
			}

            if (parentMenu === 'ConfigurationXml') {
                destPath = 'SystemManagement/Menu.aspx';
                parentTitle = 'System Management';
                
			}
            currentURL = currentURL.replace(originalPath, destPath);
            $('#ctl00_SiteMapPath').prepend('<span><span><a class="pathNodes" href="' + currentURL + '">' + parentTitle + '</a></span><span class="pathNodes"> :: </span>');
		});

	    function ShowAuditPrompt(auditHeaderId) {
	        var url = "Audits/<%= Request.QueryString["TableName"].ToString() %>.aspx?auditheaderid=" + auditHeaderId;
	        window.radopen(url, "<%= Request.QueryString["TableName"].ToString() %>");
		}

		function getQueryStringArgByName(name) {
			let args = getQueryStringArgs();
            if (name in args) {
				return args[name];
			}
		}

        function getQueryStringArgs() {
            let qs = (location.search.length > 0 ? location.search.substring(1) : "");
			let args = {};

            for (let item of qs.split('&').map(kv => kv.split("="))) {
                let name = decodeURIComponent(item[0]);
                let value = decodeURIComponent(item[1]);
                if (name.length) {
                    args[name] = value;
                }
            }
            return args;
        }

    </script>

	<asp:Panel ID="pnlList" runat="server">
	<telerik:RadGrid ID="gvAudit" runat="server" DataSourceID="dsAudit">
		<ClientSettings>
			<Scrolling AllowScroll="true" SaveScrollPosition="true" ScrollHeight="500px" UseStaticHeaders="true" />
            <ClientEvents OnGridCreated="SetGridSize" />
		</ClientSettings>
		<MasterTableView DataKeyNames="AuditHeaderId" AllowSorting="true">
			<Columns>
				  <telerik:GridTemplateColumn >
					  <ItemStyle Width="300px" />
					  <HeaderStyle Width="300px" />
					<ItemTemplate>
							<asp:CheckBox ID="compareChk" AutoPostBack="true" runat="server" Visible='<%# (Eval("Action").ToString() == "Publish" && Eval("Action").ToString() != "Delete" && Eval("Action").ToString() != "Update")  %>' Text='<%# Eval("AuditHeaderId").ToString() %>' OnCheckedChanged="compareChk_CheckedChanged" CssClass="checkhiddentext" />
					</ItemTemplate>
				</telerik:GridTemplateColumn>

				<telerik:GridBoundColumn DataField="TimeStamp" HeaderText="Time Stamp" SortExpression="TimeStamp">
					<ItemStyle HorizontalAlign="Left" Width="140px" VerticalAlign="Top" Wrap="false" />
					<HeaderStyle HorizontalAlign="Left" Width="140px" />
				</telerik:GridBoundColumn>

				<telerik:GridBoundColumn DataField="UserName" HeaderText="User" SortExpression="UserName" >
					<ItemStyle HorizontalAlign="Left" Width="200px" VerticalAlign="Top" />
					<HeaderStyle HorizontalAlign="Left" Width="200px"/>
				</telerik:GridBoundColumn>

                <telerik:GridTemplateColumn HeaderText="Action" SortExpression="Action">
				
					<ItemTemplate>
                        <asp:Label ID="LinkButton1" runat="server" Visible='<%# (Eval("Action").ToString() != "Publish" && Eval("Action").ToString() != "Delete" && Eval("Action").ToString() != "Update")  %>' Text='<%# Eval("Action").ToString() %>'></asp:Label>
						<asp:LinkButton  ID="lnkShow" runat="server" OnClientClick='<%# "ShowAuditPrompt(\"" + Eval("AuditHeaderId").ToString() + "\"); return false;"%>'
                              Visible='<%# (Eval("Action").ToString() == "Publish" || Eval("Action").ToString() == "Delete" || Eval("Action").ToString() == "Update")  %>' 
                            Text='<%# Eval("Action").ToString() %>'></asp:LinkButton>
					</ItemTemplate>

					<HeaderStyle HorizontalAlign="Left"  Width="80px" />
					<ItemStyle HorizontalAlign="Left" Width="80px" VerticalAlign="Top" />
				</telerik:GridTemplateColumn>


				<telerik:GridTemplateColumn HeaderText="Notes" SortExpression="Notes">
					<EditItemTemplate>
						<asp:TextBox ID="TextBox1" runat="server" Text='<%# Bind("Notes") %>'></asp:TextBox>
					</EditItemTemplate>

					<ItemTemplate>
						<asp:Label ID="Label1" runat="server" Text='<%# Eval("Notes").ToString().Replace("%BR%", "<BR />") %>'></asp:Label>
					</ItemTemplate>

					<HeaderStyle HorizontalAlign="Left"  Width="350px"/>
					<ItemStyle HorizontalAlign="Left" Width="350px" />
				</telerik:GridTemplateColumn>
			</Columns>
		</MasterTableView>
	</telerik:RadGrid>

	<asp:ObjectDataSource ID="dsAudit" runat="server" SelectMethod="GetAllHeaderAndDetailRecords" TypeName="NEXTEP.Gateway.Common.API.Audit">
		<SelectParameters>
            <asp:SessionParameter Name="CompanyId" SessionField="CompanyId" Type="String" />
		    <asp:QueryStringParameter QueryStringField="tableKey" Direction="Input" Name="TableKey" Type="string" />
		    <asp:QueryStringParameter QueryStringField="tableName" Direction="Input" Name="TableName" Type="string" />
		</SelectParameters>
	</asp:ObjectDataSource>
   
	<div>
		<asp:Button ID="btnBack" runat="server" Text="Done"  OnClick="btnBack_Click" />
		<asp:Button ID="btnCompare" runat="server" Text="Compare"  OnClick="btnCompare_Click" />
	</div>

      <telerik:RadWindowManager ID="RadWindowManager" runat="server" EnableShadow="true"
            VisibleStatusbar="false" Height="475px" Width="800px" 
        Behaviors="Close, Move, Pin, Resize" BackColor="#E9E9E9" IconUrl="~/favicon.ico">
        <windows>
            <telerik:RadWindow ID="LocationMenus" runat="server" Title="Revenue Center Menus" Height="300px" NavigateUrl="~/Web/CustomerMaintenance/Audits/LocationMenus.aspx"
                Width="350px" Behaviors="Move" Modal="true"  VisibleStatusbar="false"
                BackColor="#E9E9E9"  />
        </windows>
    </telerik:RadWindowManager>
	</asp:Panel>
</asp:Content>
