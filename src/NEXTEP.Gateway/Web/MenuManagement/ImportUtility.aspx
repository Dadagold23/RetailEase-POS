<%@ page language="C#" masterpagefile="~/MynextepPage.Master" autoeventwireup="true" codebehind="ImportUtility.aspx.cs" inherits="NEXTEP.Gateway.Web.MenuManagement.ImportUtility" title="Import Utility" %>
<asp:content id="Content" contentplaceholderid="cph" runat="server">
	<input type="hidden" id="hdnLoadSave" runat="server" />
	<asp:panel id="pnlImportFile" runat="server" visible="false">
		<table style="width: 100%; height: 380px">
			<tr style="vertical-align: top;">
				<td style="width: 100%">
					<table class="editorContainer" style="width:50%">
						<tr>
							<td>
								<table style="width: 100%">
									<tr class="editorTitle">
										<td>
											<asp:label id="lblImportUtilityTitle" width="400" runat="server" text="Import Items From Flat File" cssclass="editorTitleText" />
										</td>
									</tr>
									<tr>
										<td class="emptySeperator">
											<asp:validationsummary id="vsAddMedia" runat="server" cssclass="labelText Red" displaymode="SingleParagraph" validationgroup="" />
										</td>
									</tr>
								</table>
							</td>
						</tr>
						<tr>
							<td>
								<table style="width: 100%; text-align: left">
									<tr>
										<td>
											<asp:label id="lblImportType" runat="server" text="Import Type: " cssclass="labelText" /></td>

										<td>
											<asp:DropDownList id="ddImportType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddImportType_Changed" onchange="javascript:ShowLoading('Updating import type...', 0, this);" >
				                                <asp:ListItem Text="Item Import" Value="itemimport"></asp:ListItem>
				                                <asp:ListItem Text="Change POSIDs" Value="changeposids"></asp:ListItem>
											</asp:DropDownList>
										</td>
									</tr>
                                    <tr>
										<td>
											<asp:label id="lblFileName" runat="server" text="Filename: " cssclass="labelText" /></td>
										<td>
											<asp:fileupload id="fileUpload" runat="server" width="300px" enableviewstate="true" />
											<asp:requiredfieldvalidator id="rfFileUpload" runat="server" errormessage="Filename is required." controltovalidate="fileUpload" display="None" EnableClientScript="false" />
											<asp:regularexpressionvalidator id="revFileUpload" runat="server" errormessage="Only file types of (.csv | .txt) are allowed. Filename should not contain spaces or special characters." controltovalidate="fileUpload" display="None" validationexpression="[a-zA-Z0_9].*\b(.csv|.CSV|.txt|.TXT)\b"  EnableClientScript="false"/>
										</td>
									</tr>
									<tr>
                                        
										<td colspan="2">
											<asp:label id="lblImportFormat" runat="server" text="File Format: " cssclass="labelText" /><br />
											<asp:radiobuttonlist id="rblImportFormat" runat="server" cssclass="labelText" repeatdirection="Horizontal">
												<asp:listitem selected="True" value="0">Comma-delimited</asp:listitem>
												<asp:listitem value="1">Tab-delimited</asp:listitem>
											</asp:radiobuttonlist>
                                            <asp:Panel ID="pnlImportMethod" runat="server">
                                                <asp:Label ID="lblImportMethod" runat="server" Text="Import Method: " CssClass="labelText" /><br />
                                                <asp:RadioButtonList ID="rblImportMethod" runat="server" CssClass="labelText">
                                                    <asp:ListItem Selected="True" Value="0">Add and Update</asp:ListItem>
                                                    <asp:ListItem Value="1">Add Only</asp:ListItem>
                                                    <asp:ListItem Value="2">Update Only</asp:ListItem>
                                                    <asp:ListItem Value="3">Replace All&nbsp;&nbsp;(WARNING: This option will delete all existing data.)</asp:ListItem>
                                                </asp:RadioButtonList>
                                            </asp:Panel>
										</td>
									</tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:Panel ID="pnlActiveUsers" runat="server">
                                                <label>Active Users</label>
                                                <p class="labelText">The following users will be locked out of the menu when the POSID import begins</p>
                                                <asp:Repeater ID="rptAffectedUsers" runat="server">
                                                    <ItemTemplate>
                                                        <div class="col-md-12">
                                                            <div class="col-md-2 col-md-offset-2">
                                                                <%# Eval("Company") %>
                                                            </div>
                                                            <div class="col-md-2">
                                                                <%# Eval("UserName") %>
                                                            </div>
                                                            <div class="col-md-2">
                                                                <%# Eval("UserEmail") %>
                                                            </div>
                                                        </div>
                                                    </ItemTemplate>
                                                </asp:Repeater>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2">
                                            <asp:Panel ID="pnlPOSIDMessage" runat="server">
                                                <label>Important</label>
                                                <br />
                                                <ul>
                                                    <li class="labelText">All users will be locked out of the menu immediately once the import begins.</li>
                                                    <li class="labelText">This process may take several minutes to complete, depending on the number of POSIDs that are begin updated and the complexity of the menu.</li>
                                                    <li class="labelText">Changing POSIDs impacts the following areas:</li>
                                                    <ul>
                                                        <li class="labelText">Previous orders - orders with a POSID being replaced will not be returned</li>
                                                        <li class="labelText">Sort by most popular - the popularity for new POSID is reset</li>
                                                    </ul>
                                                </ul>
                                            </asp:Panel>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td colspan="2" >
                                            <asp:Panel ID="pnlPOSWarning" runat="server">
                                                <label>Warning</label>
                                                <br />
                                                <p class="labelText">This revenue center is using the <b><asp:label ID="lblThirdPartyPOS" CssClass="labeltext" runat="server"></asp:label></b> 3rd Party POS Interface. Changing the POSIDs may cause order submission to fail.</p>
                                            </asp:Panel>
                                        </td>
                                    </tr>
								</table>
							</td>
						</tr>
						<tr>
							<td style="text-align: right">
								<table style="width: 100%">
									<tr>
										<td style="text-align: right">
											<asp:button id="btnOk" runat="server" text="OK" onclick="btnOk_Click" 
                                                OnClientClick="btnOKClicked();"
                                                width="60px" />&nbsp;&nbsp;
                                            <asp:button id="btnCancel" runat="server" text="Cancel" onclick="btnCancel_Click" width="60px" causesvalidation="false" />
										</td>
									</tr>
								</table>
							</td>
						</tr>
					</table>
				</td>
			</tr>
		</table>
	</asp:panel>
	<asp:panel runat="server" id="pnlImportProgress">
		<table style="width: 100%;">
			<tr>
				<td>
					<asp:label runat="server" id="lblImportProgress" text="Processing..." cssclass="labelText" />
				</td>
			</tr>
			<tr>
				<td style="text-align: left">
					<div style="overflow-y: auto; width: 100%;">
						<asp:bulletedlist id="blImportErrors" runat="server" cssclass="labelText Red" />
					</div>
				</td>
			</tr>
			<tr>
				<td style="text-align: right">
					<asp:button id="btnContinue" runat="server" text="OK" onclick="btnContinue_Click" width="60px" />                    
                    <asp:button id="btnDone" runat="server" text="Done" onclick="btnDone_Click" width="60px" Visible="false" />
				</td>
			</tr>
		</table>
	</asp:panel>
    


    <div id="popupImportProgress" class="modal" tabindex="-1" data-backdrop="static" role="dialog">
        <div id="import-progress-container" class="modal-dialog modal-sm" role="document">
            <div class="modal-content" style="background:#f4f4f2">                
                <div class="modal-body" >
                    <div class="row su-form-row" style="padding: 0 5px 0 5px;text-align:center">
                        <div id="importLoadingCircle" style="display:inline-block;height: 65px" ><center><img src="../../Images/Circle-loader.gif" /></center></div>
                        <div style="display:inline-block;height: 65px;vertical-align: middle;padding-top: 10px;padding-bottom: 10px;width:175px" >
                            <label id="importSteps" class="labelText"></label><br />
                            <label id="importStatusMessage" class="labelText">Importing...</label>
                        </div>                        
                    </div>                        
                </div>                   
            </div><!-- /.modal-content -->
        </div><!-- /.modal-dialog -->
    </div><!-- /.modal -->

    <script src="./ImportUtility.js" type="text/javascript" ></script>
</asp:content>

