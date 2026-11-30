<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" EnableEventValidation="false" EnableViewStateMac="false" ValidateRequest="false"  CodeBehind="Availability.aspx.cs" Inherits="NEXTEP.Gateway.Web.PromotionManagement.Availability" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
     <script type="text/javascript">

         _resizeGrid = '<%= availabilityGrid.ClientID %>';
         _resizeGridOffset = 100;

         </script>
     <table id="tbAvailabilityCreator" runat="server" class="editorContainer"  width="100%">
         <tr id="rowName" runat="server">
             <td style="width:100px" >
                 <asp:Label ID="lblAvailabilityName" runat="server" CssClass="labelText" Text="Availability Name:" />&nbsp;
             </td>
             <td style="width:100px" >
                 <asp:TextBox ID="txtAvailabilityName" runat="server" CssClass="labelText" />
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
        <tr id="dateAddButtonRow" runat="server">
            <td style="width:100px">
                <asp:Button ID="btnAvailabilityAdd" runat="server" OnClick="btnAvailabilityAdd_Click" Text="Add Availability Range" />
            </td>
        </tr>
          <tr id="availabilityGridRow" runat="server">
              <td colspan="2">
                  <telerik:RadGrid ID="availabilityGrid" runat="server" GridLines="Horizontal" OnInsertCommand="availabilityGrid_InsertCommand"
                       OnCancelCommand="availabilityGrid_CancelCommand" OnItemCommand="availabilityGrid_ItemCommand" 
                      OnDeleteCommand="availabilityGrid_DeleteCommand" EnableEmbeddedSkins="false" Skin="NEXTEP" Height="300px">
        
        <ClientSettings>
		    <Scrolling AllowScroll="true" SaveScrollPosition="true"  UseStaticHeaders="true" ScrollHeight="300px" />
		    <ClientEvents OnGridCreated="SetGridSize" />
	    </ClientSettings>
        <MasterTableView CommandItemDisplay="None" CommandItemSettings-ShowAddNewRecordButton="false"
                                AutoGenerateColumns="false" DataKeyNames="ID" BorderStyle="None"
                                InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms">
                                <Columns>
                                    <telerik:GridBoundColumn DataField="ID" ReadOnly="true" Visible="false"/>

                                    <telerik:GridBoundColumn DataField="Text" ReadOnly="true" Visible="True"/>

                                    <telerik:GridBoundColumn DataField="From" ReadOnly="true" Visible="True"/>
                                    <telerik:GridBoundColumn DataField="To" ReadOnly="true" Visible="True"/>

   							<telerik:GridTemplateColumn>
								<ItemTemplate>
									<asp:ImageButton ID="btnAvailRemove" runat="server" ImageUrl="~/Images/delete.png" Height="16px" Width="16px" OnClick="btnAvailRemove_Click" ToolTip="Remove Availability" CommandArgument='<%# Eval("ID")%>' />
								</ItemTemplate>
								<HeaderStyle Width="75px" HorizontalAlign="Right" />
								<ItemStyle Width="75px" HorizontalAlign="Right" />
							</telerik:GridTemplateColumn>
                                </Columns>
            <CommandItemSettings AddNewRecordText="Add Availability" ShowAddNewRecordButton="true" ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png"  />
            </MasterTableView>
    </telerik:RadGrid>
              </td>
          </tr>
         <tr>
             <td>
                <asp:Button ID="okButton" runat="server" Text="OK" OnClick="okButton_Click" />
                 </td>
         </tr>
      </table>
</asp:Content>