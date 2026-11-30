<%@ Page Title="Scheduling" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="EmployeeSchedule.aspx.cs" Inherits="NEXTEP.Gateway.Web.LaborManagement.EmployeeSchedule" %>
<%@ Register assembly="Telerik.Web.UI" namespace="Telerik.Web.UI" tagprefix="telerik" %>
<%@ Register Src="~/WebControls/GenericMessagePopup.ascx" TagName="GenericMessagePopup"
	TagPrefix="uc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <telerik:RadStyleSheetManager ID="RadStyleSheetManager1" runat="server">
    </telerik:RadStyleSheetManager>

<script type="text/javascript">
    function pageLoad(sender, eventArgs) {
        // Prevent the double click event from bubbling out of the inline template
        $telerik.$(".rsAptEditSizingWrapper").bind("dblclick", function (e) { e.stopPropagation(); });
    }

    //Cancel OnClientAppointmentInserting if a time slot in a special day is double-clicked(insert is attempted).  
    function OnClientAppointmentInserting(sender, eventArgs) {
        var slotElement = $telerik.$(eventArgs.get_targetSlot().get_domElement());
        if (slotElement.is(".scheduleTotal") || slotElement.parent().is(".scheduleTotal")) {
            // Prevent appointment inserting on total rows. 
            eventArgs.set_cancel(true);
        }

    }

    function LinkClick(evt) {
        $('[id$=pnlAdvanced]').slideToggle('normal');
    }
    function SendEmailConfirm() {
        var sendEmail = confirm('Email each employee their 7 day schedule starting on the selected date?');
        if (sendEmail === true)
            callConfirm();
        return sendEmail;
    }
    function callConfirm() {
        var includeMessage = confirm('Would you like to add a message?');
        confirmCallBackFn(includeMessage);
    }
    function confirmCallBackFn(arg) {
        var messageConfirm = $("#<%=sendMessage.ClientID%>");
        if (arg) {
            messageConfirm.val("ok");
        }
        else {
            messageConfirm.val("cancel");
        }
    }

  
</script>

     <telerik:RadAjaxManager ID="RadAjaxManager1" runat="server" >
            <AjaxSettings>
                <telerik:AjaxSetting AjaxControlID="pnlSchedule">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="scheduler" LoadingPanelID="RadAjaxLoadingPanel1"   />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="ddlDuration">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="scheduler" LoadingPanelID="RadAjaxLoadingPanel1"   />
                    </UpdatedControls>
                </telerik:AjaxSetting>
                <telerik:AjaxSetting AjaxControlID="calendar">
                    <UpdatedControls>
                        <telerik:AjaxUpdatedControl ControlID="scheduler" LoadingPanelID="RadAjaxLoadingPanel1"   />
                    </UpdatedControls>
                </telerik:AjaxSetting>
            </AjaxSettings>
        </telerik:RadAjaxManager>
     <telerik:RadAjaxLoadingPanel ID="RadAjaxLoadingPanel1" runat="server" Skin="Windows7" />

    <asp:UpdatePanel ID="pnlHeader" runat="server" Visible="true" Width="100%" >
        <ContentTemplate>
                <table style="text-align: left;width:100%;"  >
                    <tr>
                        <td style="text-align:center">
                            <asp:Label ID="lblError" runat="server" CssClass="dataText Red" Text=""></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td class="pageToolbar" style="height: 27px">
                            <table style="width:100%">
                                <tr>
                                    <td style="vertical-align:top;text-align:left">
                                        <table style="width:275px; height:100%" >
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblLastWeekSalesTitle" runat="server" CssClass="labelText" Text="Last Week Sales" />
                                                </td>
                                                <td style="text-align:right">
                                                    <asp:Label ID="lblLastWeekSales" runat="server" CssClass="labelText" Text="$0.00" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="lblAverageSalesTitle" runat="server" CssClass="labelText" Text="Average Sales" />
                                                </td>
                                                <td style="text-align:right">
                                                    <asp:Label ID="lblAverageSales" runat="server" CssClass="labelText" Text="$0.00" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                     <asp:Label ID="Label2" runat="server" CssClass="labelText" Text="Expected Sales" />
                                                </td>
                                                <td style="text-align:right">
                                                  <telerik:RadNumericTextBox ID="txtExpectedSales" Skin=""  
                                                        Enabled='<%# !IsReadOnly %>'  Value="0"
                                                        runat="server"  
                                                        Type="Currency" 
                                                        NumberFormat-DecimalDigits="2" 
                                                        NumberFormat-KeepTrailingZerosOnFocus="false" 
                                                        MaxLength="10"
                                                        MinValue="0"  
                                                        CssClass="dataTextNumber" EnabledStyle-CssClass="dataTextNumber" 
                                                        Width="100%"
                                                        AutoPostBack="true" ontextchanged="txtExpectedSales_TextChanged"
                                                        />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label4" runat="server" CssClass="labelText" Text="Estimated Hours" />
                                                </td>
                                                <td style="text-align:right">
                                                    <asp:Label ID="lblEstimatedHours" runat="server" CssClass="labelText" Text="0" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                    <asp:Label ID="Label6" runat="server" CssClass="labelText" Text="Scheduled Hours" />
                                                </td>
                                                <td style="text-align:right">
                                                    <asp:Label ID="lblScheduledHours" runat="server" CssClass="labelText" Text="0" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td>
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="lblCopyFrom" runat="server" CssClass="labelText" Text="Copy From" />&nbsp;&nbsp;
                                                          <asp:Button ID="btnLastWeek" runat="server"  Text="Prior Week"
                                                        OnClick="btnLastWeek_Click" CausesValidation="false" OnClientClick="return confirm('Remove the schedule for the currently selected day and replace with the schedule from the prior week?');" />&nbsp;
                                                    <asp:Button ID="btnYesterday" runat="server"  Text="Prior Day"
                                                        OnClick="btnYesterday_Click" CausesValidation="false" OnClientClick="return confirm('Remove the schedule for the currently selected day and replace with the schedule from the prior day?');" />&nbsp;
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <asp:Label ID="Label1" runat="server" CssClass="labelText" Text="Email Schedule" />&nbsp;&nbsp;
                                                          <asp:Button ID="btnEmailSchedule" runat="server"  Text="Send" Style="margin:1px;"
                                                         CausesValidation="false" OnClick="btnEmailSchedule_Click" OnClientClick="SendEmailConfirm()" />&nbsp;
                                                    <uc1:GenericMessagePopup ID="messagePopup" runat="server" OnOnMessageComplete="messagePopup_OnMessageComplete" />
                                                    <asp:HiddenField ID="sendMessage" runat="server" />
                                                </td>
                                            </tr>
                                            <tr>
                                                <td colspan="2">
                                                    <asp:HyperLink ID="lnkPrefs" runat="server" NavigateUrl="#" onclick="javascript:LinkClick();" CssClass="labelText">Preferences</asp:HyperLink>
                                                    <asp:Panel ID="pnlAdvanced" style="display:none;" runat="server">
                                                    <table style="text-align:right;width:100%">
                                                    <tr>
                                                            <td>
                                                                <asp:Label ID="Label8" runat="server" CssClass="labelText" Text="Start Hour" />
                                                        </td>
                                                            <td>
                                                            <asp:DropDownList ID="ddlStartHour" runat="server" Width="120px" 
                                                                    AutoPostBack="true" onselectedindexchanged="ddlStartHour_SelectedIndexChanged">
                                                                <asp:ListItem Text="12 AM" Value="0" ></asp:ListItem>
                                                                <asp:ListItem Text="1 AM" Value="1" ></asp:ListItem>
                                                                <asp:ListItem Text="2 AM" Value="2" ></asp:ListItem>
                                                                <asp:ListItem Text="3 AM" Value="3" ></asp:ListItem>
                                                                <asp:ListItem Text="4 AM" Value="4" ></asp:ListItem>
                                                                <asp:ListItem Text="5 AM" Value="5" ></asp:ListItem>
                                                                <asp:ListItem Text="6 AM" Value="6" ></asp:ListItem>
                                                                <asp:ListItem Text="7 AM" Value="7" ></asp:ListItem>
                                                                <asp:ListItem Text="8 AM" Value="8" ></asp:ListItem>
                                                                <asp:ListItem Text="9 AM" Value="9" ></asp:ListItem>
                                                                <asp:ListItem Text="10 AM" Value="10" ></asp:ListItem>
                                                                <asp:ListItem Text="11 AM" Value="11" ></asp:ListItem>
                                                                <asp:ListItem Text="12 PM" Value="12" ></asp:ListItem>
                                                                <asp:ListItem Text="1 PM" Value="13" ></asp:ListItem>
                                                                <asp:ListItem Text="2 PM" Value="14" ></asp:ListItem>
                                                                <asp:ListItem Text="3 PM" Value="15" ></asp:ListItem>
                                                                <asp:ListItem Text="4 PM" Value="16" ></asp:ListItem>
                                                                <asp:ListItem Text="5 PM" Value="17" ></asp:ListItem>
                                                                <asp:ListItem Text="6 PM" Value="18" ></asp:ListItem>
                                                                <asp:ListItem Text="7 PM" Value="19" ></asp:ListItem>
                                                                <asp:ListItem Text="8 PM" Value="20" ></asp:ListItem>
                                                                <asp:ListItem Text="9 PM" Value="21" ></asp:ListItem>
                                                                <asp:ListItem Text="10 PM" Value="22" ></asp:ListItem>
                                                                <asp:ListItem Text="11 PM" Value="23" ></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                                <asp:Label ID="Label10" runat="server" CssClass="labelText" Text="End Hour" />
                                                        </td>
                                                            <td>
                                                            <asp:DropDownList ID="ddlEndHour" runat="server" Width="120px" AutoPostBack="true" 
                                                                    onselectedindexchanged="ddlEndHour_SelectedIndexChanged">
                                                                <asp:ListItem Text="12 AM" Value="0" ></asp:ListItem>
                                                                <asp:ListItem Text="1 AM" Value="1" ></asp:ListItem>
                                                                <asp:ListItem Text="2 AM" Value="2" ></asp:ListItem>
                                                                <asp:ListItem Text="3 AM" Value="3" ></asp:ListItem>
                                                                <asp:ListItem Text="4 AM" Value="4" ></asp:ListItem>
                                                                <asp:ListItem Text="5 AM" Value="5" ></asp:ListItem>
                                                                <asp:ListItem Text="6 AM" Value="6" ></asp:ListItem>
                                                                <asp:ListItem Text="7 AM" Value="7" ></asp:ListItem>
                                                                <asp:ListItem Text="8 AM" Value="8" ></asp:ListItem>
                                                                <asp:ListItem Text="9 AM" Value="9" ></asp:ListItem>
                                                                <asp:ListItem Text="10 AM" Value="10" ></asp:ListItem>
                                                                <asp:ListItem Text="11 AM" Value="11" ></asp:ListItem>
                                                                <asp:ListItem Text="12 PM" Value="12" ></asp:ListItem>
                                                                <asp:ListItem Text="1 PM" Value="13" ></asp:ListItem>
                                                                <asp:ListItem Text="2 PM" Value="14" ></asp:ListItem>
                                                                <asp:ListItem Text="3 PM" Value="15" ></asp:ListItem>
                                                                <asp:ListItem Text="4 PM" Value="16" ></asp:ListItem>
                                                                <asp:ListItem Text="5 PM" Value="17" ></asp:ListItem>
                                                                <asp:ListItem Text="6 PM" Value="18" ></asp:ListItem>
                                                                <asp:ListItem Text="7 PM" Value="19" ></asp:ListItem>
                                                                <asp:ListItem Text="8 PM" Value="20" ></asp:ListItem>
                                                                <asp:ListItem Text="9 PM" Value="21" ></asp:ListItem>
                                                                <asp:ListItem Text="10 PM" Value="22" ></asp:ListItem>
                                                                <asp:ListItem Text="11 PM" Value="23" ></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>
                                                                <asp:Label ID="Label12" runat="server" CssClass="labelText" Text="Time Slots" />
                                                        </td>
                                                        <td>
                                                                <asp:DropDownList ID="ddlDuration" runat="server" Width="120px" ToolTip="The number of minutes each box in the schedule grid represent" 
                                                                    AutoPostBack="true" onselectedindexchanged="ddlStartHour_SelectedIndexChanged">
                                                                <asp:ListItem Text="1 Hour" Value="60" ></asp:ListItem>
                                                                <asp:ListItem Text="30 Minutes" Value="30" ></asp:ListItem>
                                                                <asp:ListItem Text="15 Minutes" Value="15" ></asp:ListItem>
                                                            </asp:DropDownList>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </asp:Panel>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                     <td style="vertical-align:top;padding-left:10px;text-align:center">
                                        <div style="display:table">
                                         <telerik:RadCalendar runat="server" ID="calendar" Skin="Windows7" AutoPostBack="true"
                                            EnableMultiSelect="false" DayNameFormat="FirstTwoLetters" EnableNavigation="true"
                                            EnableMonthYearFastNavigation="false" OnSelectionChanged="calendar_SelectionChanged"
                                              Width="300" Font-Names="'Roboto', Arial, Sans-Serif" ShowRowHeaders="false"
                                            OnDefaultViewChanged="calendar_DefaultViewChanged">
                                            <CalendarTableStyle Font-Names="'Roboto', Arial, Sans-Serif" />
                                        </telerik:RadCalendar>
                                        </div>
                                         <asp:Label ID="lblDate" runat="server" CssClass="labelText" ></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                </table>
            </ContentTemplate>
            <Triggers>
                <asp:PostBackTrigger ControlID="btnLastWeek" />
                <asp:PostBackTrigger ControlID="btnYesterday" />
                <asp:PostBackTrigger ControlID="ddlEndHour" />
                 <asp:PostBackTrigger ControlID="ddlDuration" />
                <asp:PostBackTrigger ControlID="ddlStartHour" />
                <asp:PostBackTrigger ControlID="txtExpectedSales" />
            </Triggers>
        </asp:UpdatePanel>
      <asp:Panel ID="pnlSchedule" runat="server" width="100%">
        <telerik:RadScheduler ID="scheduler" 
       
                            runat="server"
                            SelectedView="TimelineView"
                            Width="100%"
          
                            EnableRecurrenceSupport="False"
                            EnableExactTimeRendering="True"
                            StartInsertingInAdvancedForm="True" 
                            
                            DataKeyField="EmployeeScheduleId" 
                            DataSubjectField="PositionCode" 
                            DataStartField="StartTime" 
                            DataEndField="EndTime"
                            DataDescriptionField="Notes"
          
                            RowHeight="24px"
                            DisplayDeleteConfirmation="True"
                            ColumnWidth="40px" 
                            RowHeaderWidth="200px"
                             
                            ShowNavigationPane="false"                             
                            ShowDateHeaders="false"
                            ShowHeader="false"

                            onappointmentcreated="scheduler_AppointmentCreated" 
                            onappointmentdatabound="scheduler_AppointmentDataBound" 
                            onappointmentdelete="scheduler_AppointmentDelete" 
                            onappointmentinsert="scheduler_AppointmentInsert" 
                            onappointmentspopulating="scheduler_AppointmentsPopulating" 
                            onappointmentupdate="scheduler_AppointmentUpdate" 
                            onnavigationcommand="scheduler_NavigationCommand" 
                            onnavigationcomplete="scheduler_NavigationComplete" 
                            OnAppointmentCommand="scheduler_AppointmentCommand"
                            OnFormCreated="scheduler_FormCreated"
                            OnTimeSlotCreated="scheduler_TimeSlotCreated"
                            onresourceheadercreated="scheduler_ResourceHeaderCreated"
                            OnClientAppointmentInserting="OnClientAppointmentInserting"

                            WorkDayEndTime="17"

                            WorkDayStartTime="7"
                            
                             Skin="Office2010Silver"
                            >

                                <ResourceTypes >
                                <telerik:ResourceType   KeyField="EmployeeId" Name="EmployeeName" TextField="EmployeeName" ForeignKeyField="EmployeeId"   />
                                <telerik:ResourceType  KeyField="PositionId" Name="PositionCode" TextField="PositionCode" ForeignKeyField="PositionId"   />
                            </ResourceTypes>
            
                            <Localization ConfirmDeleteText="Delete this employee schedule?" 
                            ConfirmDeleteTitle="Delete Schedule?"  />
                             <WeekView UserSelectable="false" GroupBy="EmployeeName"  
                                  />
                            <TimelineView 
                                GroupBy="EmployeeName"  
                                GroupingDirection="Vertical"
                                SlotDuration="0:30:00"
                                TimeLabelSpan="2"
                                ColumnHeaderDateFormat="htt"
                                NumberOfSlots="24"
                                
                                
                                HeaderDateFormat=""
                                ReadOnly="false"
                                
                                UserSelectable="false"
                                EnableExactTimeRendering="true"

                                ShowDateHeaders="true"
                                ShowInsertArea="false"
                                
                               
                                />
                               
                                <ResourceHeaderTemplate>
                                    <table style="width:210px;"    >
                                        <tr style="vertical-align:text-top">
                                            <td style="text-align:left;vertical-align:text-top;width:25px" ><asp:Label ID="lblWeekly" ToolTip="Weekly Hours" CssClass="labelText"  runat="server" Text="20.00" ></asp:Label></td>
                                            <td style="text-align:left;vertical-align:text-top"><asp:Label ID="lblEmployee" CssClass="labelText" runat="server" ></asp:Label></td>
                                            <td style="text-align:right;vertical-align:text-top;width:25px" ><asp:Label ID="lblTotal" ToolTip="Hours for Day" CssClass="labelText"  runat="server" Text="20.00" ></asp:Label></td>
                                        </tr>
                                    </table>
                                </ResourceHeaderTemplate>

                               
                                <AdvancedForm  Modal="true"  />
               
                                <InlineInsertTemplate>
               
                                </InlineInsertTemplate>

                                <AdvancedInsertTemplate>
                                    <div class="rsAdvancedEdit editorContainer" style="position: relative; width:400px">            
                                        <%-- Title bar. --%> 
                                        <div class="rsAdvTitle" style="width:400px">  
                                            <%-- The rsAdvInnerTitle element is used as a drag handle when the form is modal. --%> 
                                            <h1 class="rsAdvInnerTitle" style="width:400px">  
                                                    <div class="editorTitle" style="width:380px">
                                                    <asp:Label ID="Label5" runat="server" CssClass="editorTitleText" Text="Schedule For Employee: "></asp:Label>
                                                    <asp:Label ID="lblEmployee" CssClass="editorTitleText" runat="server" ></asp:Label>
                                                </div>
                                            </h1> 
                                            <asp:LinkButton runat="server" ID="AdvancedEditCloseButton" CssClass="rsAdvEditClose" 
                                                CommandName="Cancel" CausesValidation="false" ToolTip='close'>  
                                            </asp:LinkButton> 
                                        </div> 
                                        <div class="rsAdvContentWrapper" style="width:400px">  
                                            <table style="width:360px;height:150px;">
                                                <tr style="padding-top:10px;">
                                                    <td style="padding-left:5px; padding-top:5px">
                                                        <asp:Label ID="Label7" CssClass="labelText" runat="server" Text="Position: "></asp:Label>
                                                    </td>
                                                    <td style="padding-top:5px">
                                                        <asp:DropDownList CssClass="dataText" id="ddlPositions" runat="server" DataTextField="Position"  DataValueField="PositionId" ></asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="padding-left:5px">
                                                        <asp:Label ID="Label9" runat="server" Text="Start Time: "></asp:Label>
                                                    </td>
                                                    <td>
                                                            <telerik:RadTimePicker ID="startTime" runat="server"></telerik:RadTimePicker>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="padding-left:5px">
                                                        <asp:Label ID="Label11" CssClass="labelText" runat="server" Text="End Time: "></asp:Label>
                                                    </td>
                                                    <td>
                                                            <telerik:RadTimePicker  CssClass="dataText" ID="endTime" runat="server"></telerik:RadTimePicker>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="padding-left:5px">
                                                        <asp:Label ID="Label3" CssClass="labelText" runat="server" Text="Notes: "></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtNotes"  CssClass="dataText"  runat="server" MaxLength="512" Width="200" Height="30" TextMode="MultiLine" ></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="padding-bottom:10px; padding-left:5px">
                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        <asp:Panel runat="server" ID="ButtonsPanel" CssClass="rsAdvancedSubmitArea">  
                                            <div class="rsAdvButtonWrapper">  
                                                <asp:Button ForeColor="#FFFFFF" Text="Save" ID="btnSave" runat="server" Width="80px" CommandName="Insert"></asp:Button>
                                                    &nbsp;    
                                                <asp:Button ForeColor="#FFFFFF" Text="Cancel" ID="btnCancel" runat="server" Width="80px" CommandName="Cancel"></asp:Button>
                                            </div> 
                                        </asp:Panel> 
                                    </div> 
                                    </div> 
                                </AdvancedInsertTemplate>
               
                                <AdvancedEditTemplate>
                                    <div class="rsAdvancedEdit editorContainer" style="position: relative; width:400px">            
                                        <%-- Title bar. --%> 
                                        <div class="rsAdvTitle" style="width:400px">  
                                            <%-- The rsAdvInnerTitle element is used as a drag handle when the form is modal. --%> 
                                            <h1 class="rsAdvInnerTitle" style="width:400px">  
                                                    <div class="editorTitle" style="width:380px">
                                                    <asp:Label ID="Label5" runat="server" CssClass="editorTitleText" Text="Schedule For Employee: "></asp:Label>
                                                    <asp:Label ID="lblEmployee" CssClass="editorTitleText" runat="server" ></asp:Label>
                                                </div>
                                            </h1> 
                                            <asp:LinkButton runat="server" ID="AdvancedEditCloseButton" CssClass="rsAdvEditClose" 
                                                CommandName="Cancel" CausesValidation="false" ToolTip='close'>  
                                                close  
                                            </asp:LinkButton> 
                                        </div> 
                                        <div class="rsAdvContentWrapper" style="width:400px">  
                                            <table style="width:360px;height:150px;">
                                                <tr style="padding-top:10px;">
                                                    <td style="padding-left:5px; padding-top:5px">
                                                        <asp:Label ID="Label7" CssClass="labelText" runat="server" Text="Position: "></asp:Label>
                                                    </td>
                                                    <td style="padding-top:5px">
                                                        <asp:DropDownList CssClass="dataText" id="ddlPositions" runat="server" DataTextField="Position" DataValueField="PositionId" ></asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="padding-left:5px">
                                                        <asp:Label ID="Label9" runat="server" Text="Start Time: "></asp:Label>
                                                    </td>
                                                    <td>
                                                            <telerik:RadTimePicker ID="startTime" runat="server"></telerik:RadTimePicker>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="padding-left:5px">
                                                        <asp:Label ID="Label11" CssClass="labelText" runat="server" Text="End Time: "></asp:Label>
                                                    </td>
                                                    <td>
                                                            <telerik:RadTimePicker  CssClass="dataText" ID="endTime" runat="server"></telerik:RadTimePicker>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td style="padding-left:5px">
                                                        <asp:Label ID="Label3" CssClass="labelText" runat="server" Text="Notes: "></asp:Label>
                                                    </td>
                                                    <td>
                                                        <asp:TextBox ID="txtNotes"  CssClass="dataText"  runat="server" MaxLength="512" Width="200" Height="30" TextMode="MultiLine" ></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td colspan="2" style="padding-bottom:10px; padding-left:5px">
                                   
                                                    </td>
                                                </tr>
                                            </table>
                                        <asp:Panel runat="server" ID="ButtonsPanel" CssClass="rsAdvancedSubmitArea">  
                                            <div class="rsAdvButtonWrapper">  
                                                <asp:Button ForeColor="#FFFFFF" Text="Save" ID="btnSave" runat="server" Width="80px" CommandName="Insert"></asp:Button>
                                                    &nbsp;    
                                                <asp:Button ForeColor="#FFFFFF" Text="Cancel" ID="btnCancel" runat="server" Width="80px" CommandName="Cancel"></asp:Button>
                                            </div> 
                                        </asp:Panel> 
                                    </div> 
                                    </div> 
                                </AdvancedEditTemplate>
        
                                <AppointmentContextMenuSettings EnableDefault="true" />

                                <MultiDayView UserSelectable="false" />
                                <DayView UserSelectable="false"  />
                               
                                <MonthView UserSelectable="false" />
                            </telerik:RadScheduler>
                                   
        </asp:Panel>  
    
    
        <asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="pnlHeader">
            <ProgressTemplate>
                <div style="text-align: center;"><img style="margin: auto;" src="../../Images/processingbar.gif" alt="" /></div>
            </ProgressTemplate>
        </asp:UpdateProgress>

</asp:Content>
