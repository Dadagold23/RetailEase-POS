<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="LocationStatementOfWork.ascx.cs" Inherits="NEXTEP.Gateway.Web.CustomerMaintenance.LocationStatementOfWork" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<br />

<div class="pageToolbar">
<div class="editorTitle" id="trPopupTitleBar">
	<asp:Label ID="lblPopupTitle" runat="server" Text="Statement Of Work" CssClass="editorTitleText"></asp:Label>
</div>
    
 <table style="width:100%; padding:5px 0px 0px 5px"  >
     <tr>
        <td style="text-align:left; width: 150px" >
            <asp:Label ID="lblSearch" runat="server" CssClass="labelText"  Text="Statement Of Work:"/>&nbsp;
        </td>
        <td style="text-align:left">
            <asp:TextBox ID="txtSOW" runat="server" MaxLength="20" Width="100px" CssClass="dataText" ></asp:TextBox>
        </td>         
        <td>
            <asp:Label ID="lblNotes" runat="server" CssClass="labelText"  Text="Notes:"/>&nbsp;
        </td> 
        <td rowspan="5" style="vertical-align:top">
            <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine" MaxLength="2048" Width="280px" Height="100px" CssClass="dataText" ></asp:TextBox>
        </td>
         <td rowspan="5" style="vertical-align:top; width:16px">
               <asp:ImageButton ID="lnkDelete" runat="server" Width="16px" Height="16px" CommandName="Delete" ImageUrl="~/images/Delete.png" Visible="true" 
                                                                        ToolTip="Click to remove SOW" OnClientClick="return confirm('Delete this SOW?')"/>
         </td>
    </tr>
    <tr>
        <td><asp:Label ID="lblStartDate" runat="server" CssClass="labelText" Text="Effective Date:" />&nbsp;</td>
        <td>
           <telerik:RadDatePicker ID="rdpDelivery" DateFormat="MM/dd/yyyy"   runat="server"  Width="100px"
                CssClass="dataText" SkinID="NEXTEP" ></telerik:RadDatePicker>
        </td>
        <td></td>
    </tr>
    <tr>
        <td><asp:Label ID="Label2" runat="server" CssClass="labelText" Text="Software Expiration Date:" />&nbsp;</td>
        <td>
           <telerik:RadDatePicker ID="rdpSoftExp" DateFormat="MM/dd/yyyy"  runat="server" 
            Width="100px" CssClass="dataText" SkinID="NEXTEP" ></telerik:RadDatePicker>
        </td>
        <td></td>
    </tr>
    <tr>
        <td><asp:Label ID="Label1" runat="server" CssClass="labelText" Text="Hardware Expiration Date:" />&nbsp;</td>
        <td>
           <telerik:RadDatePicker ID="rdpHardwareExp" DateFormat="MM/dd/yyyy"  runat="server" 
            Width="100px" CssClass="dataText" SkinID="NEXTEP" ></telerik:RadDatePicker>
        </td>
        <td></td>
    </tr>
     <tr id="trSoftwareExempt" runat="server" visible="false"> 
        <td><asp:Label ID="Label3" runat="server" CssClass="labelText" Text="Software Exempt:" />&nbsp;</td>
        <td>
           <asp:CheckBox ID="chkSoftwareExempt" runat="server" CssClass="dataText" />
        </td>
        <td></td>
    </tr>
     <tr>
         <td colspan="4" style="padding-top:10px"></td>
     </tr>
    <tr >
        <td><asp:Label ID="Label4" runat="server" CssClass="labelText" Text="mynextep.net Fee:" />&nbsp;</td>
        <td>
            <telerik:RadNumericTextBox Width="100px" ID="rnMynextepFee" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"
                MaxValue="9999999" Type="Currency" CssClass="dataText" >
                <NumberFormat DecimalDigits="0"  />
            </telerik:RadNumericTextBox>
        </td>
        <td><asp:Label ID="Label5" runat="server" CssClass="labelText"  Text="Term:"/>&nbsp;</td> 
        <td>
            <asp:DropDownList ID="ddlMynextepTerm" runat="server" CssClass="dataText" DataTextField="termname"  DataValueField="term">
                
            </asp:DropDownList>
        </td>
    </tr>
    <tr id="trSoftSub" runat="server">
        <td><asp:Label ID="Label6" runat="server" CssClass="labelText" Text="Software Subscription Fee:" />&nbsp;</td>
        <td>
            <telerik:RadNumericTextBox Width="100px" ID="rnSoftwareSubFee" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"

                MaxValue="9999999" Type="Currency" CssClass="dataText" >
                <NumberFormat DecimalDigits="0"  />
            </telerik:RadNumericTextBox>
        </td>
        <td><asp:Label ID="Label7" runat="server" CssClass="labelText"  Text="Term:"/>&nbsp;</td> 
        <td>
            <asp:DropDownList ID="ddlSoftwareSubTerm" runat="server" CssClass="dataText" DataTextField="termname"  DataValueField="term">
                
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td><asp:Label ID="Label8" runat="server" CssClass="labelText" Text="Online Ordering Fee:" />&nbsp;</td>
        <td>
            <telerik:RadNumericTextBox Width="100px" ID="rnOOFee" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"

                MaxValue="9999999" Type="Currency" CssClass="dataText" >
                <NumberFormat DecimalDigits="0"  />
            </telerik:RadNumericTextBox>
        </td>
        <td><asp:Label ID="Label9" runat="server" CssClass="labelText"  Text="Term:"/>&nbsp;</td> 
        <td>
            <asp:DropDownList ID="ddlOOTerm" runat="server" CssClass="dataText" DataTextField="termname"  DataValueField="term">
                
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td><asp:Label ID="Label10" runat="server" CssClass="labelText" Text="Software Maintenance Fee:" />&nbsp;</td>
        <td>
            <telerik:RadNumericTextBox Width="100px" ID="rnSoftwareMaintFee" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"

                MaxValue="9999999" Type="Currency" CssClass="dataText" >
                <NumberFormat DecimalDigits="0"  />
            </telerik:RadNumericTextBox>
        </td>
        <td><asp:Label ID="Label11" runat="server" CssClass="labelText"  Text="Term:"/>&nbsp;</td> 
        <td>
            <asp:DropDownList ID="ddlSoftwareMaintTerm" runat="server" CssClass="dataText" DataTextField="termname"  DataValueField="term">
            </asp:DropDownList>
        </td>
    </tr>
    <tr>
        <td><asp:Label ID="Label12" runat="server" CssClass="labelText" Text="Hardware Maintenance Fee:" />&nbsp;</td>
        <td>
            <telerik:RadNumericTextBox Width="100px" ID="rnHardwareMaintFee" runat="server" MinValue="0" EnabledStyle-HorizontalAlign="Right"

                MaxValue="9999999" Type="Currency" CssClass="dataText" >
                <NumberFormat DecimalDigits="0"  />
            </telerik:RadNumericTextBox>
        </td>
        <td><asp:Label ID="Label13" runat="server" CssClass="labelText"  Text="Term:"/>&nbsp;</td> 
        <td>
            <asp:DropDownList ID="ddlHardwareMaintTerm" runat="server" CssClass="dataText" DataTextField="termname"  DataValueField="term">
                
            </asp:DropDownList>
        </td>
    </tr>
     <tr>
        <td colspan="4">
            <asp:Button ID="btnSave" CommandName="PerformInsert" Width="60px" 
                    Text="OK" runat="server" />
            <asp:Button ID="btnCancel" CommandName="Cancel" Width="60px" 
                   Text="Cancel" runat="server" />

        </td>
    </tr>
</table>   
    <br />

</div>                               