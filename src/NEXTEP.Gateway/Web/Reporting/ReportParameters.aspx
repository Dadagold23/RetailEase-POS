<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="ReportParameters.aspx.cs" Inherits="NEXTEP.Gateway.Web.Reporting.ReportParameters" Title="Report Parameters" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../../WebControls/ItemClassPrompt.ascx" TagName="ItemClassPrompt" TagPrefix="uc1" %>
<%@ Register Src="../../WebControls/InventoryClassPrompt.ascx" TagName="InventoryClassPrompt" TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">

    <asp:Panel ID="pnlReportParameters" runat="server" Visible="false">
    <asp:UpdatePanel ID="upnlReportParamaters" runat="server">
    <ContentTemplate>
        <asp:ValidationSummary ID="validationSummary" runat="server" />
        <asp:Panel ID="pnlTabs" runat="server" Visible="false">
            <table  style="width:600px; text-align:left">
                <tr>
                    <td>
                        <asp:Button ID="btnParameters" runat="server"  SkinID="tabButtonSkin" Width="125px"  CausesValidation="false"  Text="Parameters" onmouseover="this.style.backgroundColor='DarkGray'; this.style.color='#FFFFFF'" onmouseout="this.style.backgroundColor='#EDEDED'; this.style.color='#404040'" OnClick="btnParameters_Click"  />
                        <asp:Button ID="btnScheduled" runat="server"  SkinID="tabButtonSkin"  Width="125px"  CausesValidation="false" Text="Scheduled" onmouseover="this.style.backgroundColor='DarkGray'; this.style.color='#FFFFFF'" onmouseout="this.style.backgroundColor='#EDEDED'; this.style.color='#404040'" OnClick="btnScheduled_Click"  />
                        &nbsp;
                    </td>
                    <td >&nbsp;</td>
                </tr>
                <tr><td colspan="2" style="padding-top:1px"></td></tr>
            </table>
        </asp:Panel>
<%--        <asp:ObjectDataSource ID="EmployeeDataSource" runat="server" SelectMethod="GetEmployeesForLocation"
			TypeName="NEXTEP.Gateway.Common.API.Employee" MaximumRowsParameterName="" StartRowIndexParameterName="">
			<SelectParameters>
				<asp:SessionParameter DbType="String" Name="companyId" SessionField="CompanyId" />
				<asp:Parameter DbType="String" Name="locationIdentifier" />
				<asp:ControlParameter Name="includeInActive" ControlID="chkIncludeInactive" DbType="Boolean" PropertyName="Checked" />			
			</SelectParameters>
		</asp:ObjectDataSource>--%>
        <table id="tbParams" runat="server" class="editorContainer"  width="600">
            <tr>
                <td align="left">
                    <table class="editor" width="600px">
                        <tr class="editorTitle">
                            <td colspan="2"><asp:Label ID="lblReportParameters" runat="server" Text="Report Parameters" CssClass="editorTitleText"></asp:Label></td>
                        </tr>
                        <tr><td colspan="2" class="emptySeperator"></td></tr>

                          <tr id="rowDateDefaults" runat="server" visible="false">
                            <td style="width:100px" ><asp:Label ID="Label7" runat="server" CssClass="labelText" Text="Date Range:" /></td>
                            <td >
                                <asp:DropDownList ID="ddlDateRanges" runat="server" AutoPostBack="true" 
                                    onselectedindexchanged="ddlDateRanges_SelectedIndexChanged">
                                    <asp:ListItem Text="" Value="-1" ></asp:ListItem>
                                    <asp:ListItem Text="Today" Value="0"></asp:ListItem>
                                    <asp:ListItem Text="Yesterday" Value="1" ></asp:ListItem>
                                    <asp:ListItem Text="This Week" Value="2" ></asp:ListItem>
                                    <asp:ListItem Text="Last Week" Value="3" ></asp:ListItem>
                                    <asp:ListItem Text="This Month" Value="4" ></asp:ListItem>
                                    <asp:ListItem Text="Last Month" Value="5" ></asp:ListItem>
                                    <asp:ListItem Text="This Quarter" Value="6" ></asp:ListItem>
                                    <asp:ListItem Text="Last Quarter" Value="7" ></asp:ListItem>
                                </asp:DropDownList>
                            </td>
                            
                          </tr>
                        <tr id="rowStartDate" runat="server">
                            <td style="width:100px" ><asp:Label ID="lblStartDate" runat="server" CssClass="labelText" Text="Start Date:" />&nbsp;</td>
                            <td >
                                <asp:TextBox ID="txtStartDate" runat="server" CssClass="dataText"></asp:TextBox>&nbsp;
                                    <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/Images/calendar.jpg" />
                                    <ajaxToolkit:CalendarExtender ID="ceStartDate" runat="server" PopupButtonID="imgStartDate" TargetControlID="txtStartDate" />
                                    <asp:RequiredFieldValidator ID="validStartDate1" runat="server" ControlToValidate="txtStartDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy">*</asp:RequiredFieldValidator>
                                    <asp:CompareValidator ID="validStartDate2" runat="server" ControlToValidate="txtStartDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator>
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate1" runat="server" TargetControlID="validStartDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate2" runat="server" TargetControlID="validStartDate2" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                            </td>
                        </tr>
                        <tr id="rowStartTime" runat="server">
                            <td style="width:100px" ><asp:Label ID="lblStartTime" runat="server" CssClass="labelText" Text="Start Time:" /></td>
                            <td >
                                <asp:DropDownList ID="ddlStartTime" runat="server" CssClass="dataText"
                                    Height="24px" Width="115px"></asp:DropDownList>
                            </td>
                        </tr>
                        <tr id="rowEndDate" runat="server">
                            <td style="width:100px"><asp:Label ID="lblEndDate" runat="server" CssClass="labelText" Text="End Date:" /></td>
                            <td >
                                <asp:TextBox ID="txtEndDate" runat="server" CssClass="dataText"></asp:TextBox>&nbsp;
                                    <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/Images/calendar.jpg" />
                                    <ajaxToolkit:CalendarExtender ID="ceEndDate" runat="server" PopupButtonID="imgEndDate" TargetControlID="txtEndDate" />
                                    <asp:RequiredFieldValidator ID="validEndDate1" runat="server" ControlToValidate="txtEndDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy">*</asp:RequiredFieldValidator>
                                    <asp:CompareValidator ID="validEndDate2" runat="server" ControlToValidate="txtEndDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" Operator="DataTypeCheck" Type="Date">*</asp:CompareValidator>
                                    <asp:CompareValidator ID="validEndDate3" runat="server" ControlToCompare="txtStartDate" ControlToValidate="txtEndDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is greater than or equal to Start Date." Operator="GreaterThanEqual" Type="Date">*</asp:CompareValidator>
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate1" runat="server" TargetControlID="validEndDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate2" runat="server" TargetControlID="validEndDate2" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                                    <ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate3" runat="server" TargetControlID="validEndDate3" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                            </td>
                        </tr>
                        <tr id="rowEndTime" runat="server">
                            <td style="width:100px" ><asp:Label ID="lblEndTime" runat="server" CssClass="labelText" Text="End Time:" /></td>
                            <td >
                                <asp:DropDownList ID="ddlEndTime" runat="server" CssClass="dataText"
                                    Height="24px" Width="115px"></asp:DropDownList>
                                <asp:CustomValidator ID="cvdEndTime" runat="server" ErrorMessage="End Time should be later than Start Time."
                                    onservervalidate="cvdEndTime_ServerValidate"></asp:CustomValidator>
                            </td>
                        </tr>
                        <tr id="rowPLUStart" runat="server">
                            <td style="width:100px"><asp:Label ID="lblStartPLU" runat="server" CssClass="labelText" Text="Start POSID:" /></td>
                            <td >
                                <asp:TextBox ID="txtStartPLU" runat="server" CssClass="dataText"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="rowPLUEnd" runat="server">
                            <td style="width:100px"><asp:Label ID="lblEndPLU" runat="server" CssClass="labelText" Text="End POSID:" /></td>
                            <td >
                                <asp:TextBox ID="txtEndPLU" runat="server" CssClass="dataText"></asp:TextBox>
                            </td>
                        </tr>
                        <tr id="rowLocation" runat="server">
                            <td style="width:100px"><asp:Label ID="lblLocation" runat="server" CssClass="labelText" Text="Location:" /></td>
                            <td  style="width: 525px" align="left" >
                                <asp:DropDownList ID="ddlLocation" runat="server" CssClass="dataText" AutoPostBack="true" 
                                    onselectedindexchanged="ddlLocation_SelectedIndexChanged"/></td>
                        </tr>
                        <tr id="rowLocations" runat="server" valign="top">
                            <td style="width:100px">
                                &nbsp;
                            </td>
                            <td >
                                <table style="width: 500px; height: 150px" >
                                    <tr>
                                        <td style="width: 225px" align="left">
                                            &nbsp;<asp:Label ID="lblAvailableLocations" runat="server" Text="Available Locations" CssClass="labelText"></asp:Label><asp:ListBox ID="lbAvailableLocations" runat="server" Width="204px" Height="122px" SelectionMode="Multiple" CssClass="dataText"></asp:ListBox></td>
                                        <td style="width: 50px" align="left">
                                            <asp:Button id="btnAddAll" runat="server" Text=">>" 
                                                BorderStyle="Solid" BorderWidth="1px"  Font-Size="8pt" 
                                                ForeColor="#284775" BackColor="#FFFBFF" BorderColor="#CCCCCC" Width="75px" OnClick="btnAddAll_Click" />
                                            <asp:Button ID="btnAdd" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                                                BorderStyle="Solid" BorderWidth="1px"  Font-Size="8pt"
                                                ForeColor="#284775" Text=">" Width="75px" OnClick="btnAdd_Click" />
                                            <asp:Button ID="btnRemove" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC" BorderStyle="Solid"
                                                BorderWidth="1px"  Font-Size="8pt" ForeColor="#284775"
                                                Text="<" Width="75px" OnClick="btnRemove_Click" />
                                            <asp:Button ID="btnRemoveAll" runat="server" BackColor="#FFFBFF" BorderColor="#CCCCCC"
                                                BorderStyle="Solid" BorderWidth="1px"  Font-Size="8pt"
                                                ForeColor="#284775" OnClick="btnRemoveAll_Click" Text="<<" Width="75px" />
                                        </td>
                                        <td style="width: 228px" align="left">
                                            <asp:Label ID="lblSelectedLocations" runat="server" CssClass="labelText" Text="Selected Locations"></asp:Label>
                                            <asp:ListBox ID="lbSelectedLocations" runat="server" Width="205px" Height="128px" SelectionMode="Multiple" CssClass="dataText"></asp:ListBox></td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                        <tr id="rowEmployee" runat="server">
                            <td style="width:100px"><asp:Label ID="Label8" runat="server" CssClass="labelText" Text="Employee:" /></td>
                            <td  style="width: 525px" align="left" >
                                <asp:DropDownList ID="ddlEmployee" runat="server" CssClass="dataText" AutoPostBack="true" 
                                    onselectedindexchanged="ddlEmployee_SelectedIndexChanged"/></td>
                        </tr>
                        <tr id="rowUnits" runat="server">
                            <td style="width:100px"><asp:Label ID="Label6" runat="server" CssClass="labelText" Text="Units:" /></td>
                            <td  style="width: 525px" align="left" >
                                <asp:DropDownList ID="ddlUnits" runat="server" CssClass="dataText" Width="115px">
                                           <asp:ListItem Text="Sales ($)" Value="0" Selected="True"></asp:ListItem>
                                           <asp:ListItem Text="Pounds" Value="1"></asp:ListItem>
                                        </asp:DropDownList></td>
                        </tr>
                         <tr id="rowItemClass" runat="server">
                            <td colspan="2" style="text-align:left"><uc1:ItemClassPrompt id="icpItemClass" runat="server" TextColWidth="98" ></uc1:ItemClassPrompt></td>
                        </tr>
                         <tr id="rowInventoryClass" runat="server">
                            <td colspan="2" style="text-align:left"><uc1:InventoryClassPrompt id="icpInv" runat="server" TextColWidth="98" ></uc1:InventoryClassPrompt></td>
                        </tr>
                        <tr id="rowFormat" runat="server">
                            <td style="width:100px" ><asp:Label ID="lblFormats" runat="server" CssClass="labelText" Text="Format:" /></td>
                            <td >
                                <asp:DropDownList ID="ddlFormats" runat="server" CssClass="dataText" onchange="DisableDataLabels();" Width="115px"/></td>
                        </tr>
                        <tr id="rowDataLabels" runat="server">
                            <td style="width:100px"><asp:Label ID="lblDataLabels" runat="server" CssClass="labelText" Text="Data Labels:" /></td>
                            <td ><asp:CheckBox ID="chkDataLabels" runat="server" CssClass="labelText" /></td>
                        </tr>
                        <tr id="rowDetails" runat="server">
                            <td style="width:100px"><asp:Label ID="lblDetails" runat="server" CssClass="labelText" Text="Details:" /></td>
                            <td ><asp:CheckBox ID="chkDetails" runat="server" CssClass="labelText"/></td>
                        </tr>
                        <tr id="trRunReportButtonRow" runat="server">
                            <td colspan="2" align="right"><asp:Button id="btnRunReport" runat="server" Text="Run Once" OnClick="btnRunReport_Click"></asp:Button>&nbsp;<asp:Button id="btnShowSchedule" runat="server" Text="Schedule" OnClick="btnShowSchedule_Click"  ></asp:Button>&nbsp;<asp:Button id="btnCancel" runat="server" Text="Cancel" CausesValidation="False" OnClick="btnCancel_Click"></asp:Button></td>
                        </tr>
                        <tbody id="tbScheduling" runat="server">
                            <tr><td colspan="2" class="emptySeperator"></td></tr>
                            <tr >
                                <td colspan="2"><asp:Label ID="Label4" runat="server" CssClass="labelText" Text="Enter scheduling options below. The report will be generated using the above parameters and will be emailed as a pdf document." />&nbsp;</td>
                            </tr>
                            <tr><td colspan="2" class="emptySeperator" style="height: 21px"></td></tr>
                           <tr >
                                <td style="width:100px"><asp:Label ID="Label1" runat="server" CssClass="labelText" Text="Name:" /></td>
                                <td >
                                    <asp:TextBox ID="txtName" runat="server" CssClass="dataText" MaxLength="128" Width="380px" ></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="validname" runat="server" ControlToValidate="txtName"
                                        Display="Dynamic" ErrorMessage="Name is required and must be unique">*</asp:RequiredFieldValidator></td>
                            </tr>
                           <tr>
                                <td style="width:100px"><asp:Label ID="Label2" runat="server" CssClass="labelText" Text="Frequency:" /></td>
                                <td >
                                    <asp:DropDownList ID="ddlSchedule" runat="server" AutoPostBack="true" CssClass="dataText" OnSelectedIndexChanged="ddlSchedule_SelectedIndexChanged" >
                                        <asp:ListItem Value="0" Text="Daily" Selected="true"></asp:ListItem>
                                        <asp:ListItem Value="1" Text="Weekly"></asp:ListItem>
                                        <asp:ListItem Value="2" Text="Monthly"></asp:ListItem>
                                    </asp:DropDownList>
                                    <asp:Label ID="lblScheduleText" runat="server" CssClass="labelText" Text="will run daily Monday-Sunday" />
                                </td>
                            </tr>
                           <tr>
                                <td style="vertical-align:top"><asp:Label ID="Label3" runat="server" CssClass="labelText" Text="Email(s):" /></td>
                                <td >
                                    <asp:TextBox ID="txtEmails" MaxLength="1000" runat="server" CssClass="dataText" Width="380px" TextMode="MultiLine" Height="75px"></asp:TextBox>
                                    <asp:CustomValidator ID="validEmail" runat="server" ControlToValidate="txtEmails"
                                        Display="Dynamic" ErrorMessage="Invalid Email Address" OnServerValidate="validEmail_ServerValidate">*</asp:CustomValidator>
                                    <asp:RequiredFieldValidator ID="reqEMail" runat="server" ControlToValidate="txtEmails"
                                        Display="Dynamic" ErrorMessage="Email is required">*</asp:RequiredFieldValidator><br /><asp:Label ID="Label5" runat="server" CssClass="labelText" Text="(separate multiple emails with a comma)" />
                                </td>
                            </tr>
                            <tr>
                                <td colspan="2" align="right">
                                     <asp:Button id="btnScheduleReport" runat="server" Text="Schedule Report" OnClick="btnScheduleReport_Click" ></asp:Button>&nbsp;
                                     <asp:Button id="btnCancelSchedule" runat="server" Text="Cancel" CausesValidation="False" OnClick="btnCancelSchedule_Click"  >
                                    </asp:Button>
                                </td>
                            </tr>
                       </tbody>
                    </table>
                </td>
            </tr>
        </table>
        <table id="tbScheduled" runat="server" class="editorContainer"  width="600">
            <tr>
                <td align="left">
                    <table class="editor" width="600">
                        <tr class="editorTitle">
                            <td colspan="2"><asp:Label ID="lblScheduledTitle" runat="server" Text="Scheduled Reports" CssClass="editorTitleText"></asp:Label></td>
                        </tr>
                        <tr><td colspan="2" class="emptySeperator"></td></tr>
                        <tr>
                            <td colspan="2">
                                <asp:GridView AllowPaging="false" ID="dgScheduled" runat="server" EnableViewState="true" Width="590px" PageSize="1000" OnRowCommand="dgScheduled_RowCommand" OnSelectedIndexChanged="dgScheduled_SelectedIndexChanged" OnRowDeleted="dgScheduled_RowDeleted" OnRowDeleting="dgScheduled_RowDeleting" >
                                    <RowStyle HorizontalAlign="Left" />
                                    <AlternatingRowStyle HorizontalAlign="Left" />
                                    <HeaderStyle HorizontalAlign="left" />
                                    <Columns>
                                         <asp:TemplateField HeaderText="Name" ItemStyle-Width="400" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                 <asp:LinkButton ID="lnkEdit" CommandArgument='<%# Eval("Name").ToString() %>' runat="server" Text='<%# Eval("Name").ToString() %>' CommandName="EditReport"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:BoundField DataField="FrequencyText" HeaderText="Frequency" ItemStyle-Width="125" HeaderStyle-HorizontalAlign="Left"  />
                                        <asp:TemplateField HeaderText="Delete" ItemStyle-Width="50" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                                            <ItemTemplate>
                                                 <asp:ImageButton ID="lnkDelete" CommandArgument='<%# Eval("Name").ToString() %>' OnClientClick="return confirm('Are you sure you want to delete this scheduled report?');" runat="server"  ImageUrl="~/Images/delete.png" AlternateText="Delete" CommandName="Delete"></asp:ImageButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
        </table>
        <br />
        <div>
            <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upnlReportParamaters">
                <ProgressTemplate>
                    <div style="text-align: center;"><img src="../../Images/processingbar.gif" alt="" /></div>
                </ProgressTemplate>
            </asp:UpdateProgress>
        </div>
    </ContentTemplate>
    </asp:UpdatePanel>
    </asp:Panel>
    <asp:Panel ID="pnlError" runat="server" Visible="false">
        <asp:Label ID="lblError" runat="server" CssClass="pageLabel Red Medium" Text="An error has occurred." />
    </asp:Panel>
</asp:Content>
