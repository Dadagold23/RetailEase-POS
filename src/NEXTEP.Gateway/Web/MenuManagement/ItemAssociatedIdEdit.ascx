<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ItemAssociatedIdEdit.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ItemAssociatedIdEdit" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="~/Web/MenuManagement/MenuPrompt.ascx" TagPrefix="uc1" TagName="MenuPrompt" %>
<%@ Register Src="~/Web/MenuManagement/ItemPrompt.ascx" TagPrefix="uc1" TagName="ItemPrompt" %>



<div>
<table style="text-align:left">
     <tr>
           <td colspan="2">
			    <asp:Label ID="Label9" runat="server" Text="Add this item to a menu, as a suggested modifier/recipe, or set a default" CssClass="labelHeaderText"></asp:Label>
		    </td>
		</tr>
       <tr>
           <td>
			    <asp:Label ID="Label2" runat="server" Text="I would like to" CssClass="labelText"></asp:Label>
		    </td>
		<td>
            <asp:DropDownList ID="ddlAddType" runat="server" AutoPostBack="true" OnSelectedIndexChanged="ddlAddType_SelectedIndexChanged"> 
                <asp:ListItem Value="0" Text="add this item to a POS Menu"></asp:ListItem>
                <asp:ListItem Value="1" Text="add this item to a Kiosk Menu"></asp:ListItem>
                <asp:ListItem Value="2" Text="add this item as a suggested modifier"></asp:ListItem>
                <asp:ListItem Value="3" Text="add this item as a recipe item"></asp:ListItem>
                <asp:ListItem Value="4" Text="add this item as an upsell item"></asp:ListItem>
                <asp:ListItem Value="5" Text="pick this item's default 'Less' and 'More' items"></asp:ListItem>
                <asp:ListItem Value="6" Text="pick this item's default 'None' and 'Extra' items"></asp:ListItem>
                <asp:ListItem Value="7" Text="pick this item's default 'No' item"></asp:ListItem>
            </asp:DropDownList>
		</td>
	</tr>
    <tbody id="menuEdit" runat="server">
        <tr>
            <td><asp:Label ID="Label1" runat="server" Text="Add to Menu:" CssClass="labelText"></asp:Label></td>
            <td>
                <uc1:MenuPrompt runat="server" ID="mpMenu" AutoPostBack="true" LoadEmptyRow="true"   />
            </td>
         </tr>
        <tr>
            <td>
                <asp:Label ID="Label3" runat="server" Text="Button Type:" CssClass="labelText"></asp:Label>
            </td>
            <td>
                <asp:DropDownList ID="ddlButtonType" runat="server" > 
                    <asp:ListItem Value="0" Text="SELECTONE"></asp:ListItem>
                    <asp:ListItem Value="1" Text="SELECTONEMODIFIER"></asp:ListItem>
                </asp:DropDownList>
            </td>
        </tr>
        <tr id="priceLevelRow" runat="server">
            <td><asp:Label ID="Label6" runat="server" Text="Price Level:" CssClass="labelText"></asp:Label></td>
            <td>
                <asp:DropDownList ID="ddlPriceLevel" CssClass="dataText" runat="server" Visible="false"></asp:DropDownList>
            </td>
        </tr>
        <tr id="nextMenuRow" runat="server">
            <td>
                <asp:Label ID="Label5" runat="server" Text="Next Menu:" CssClass="labelText"></asp:Label>
            </td>
            <td>
               <uc1:MenuPrompt runat="server" ID="mpNextMenu" AutoPostBack="false" LoadEmptyRow="true" />
            </td>
        </tr>
        <tr id="modifyMenuRow" runat="server">
            <td>
                <asp:Label ID="Label7" runat="server" Text="Modify Menu:" CssClass="labelText"></asp:Label>
            </td>
            <td>
               <uc1:MenuPrompt runat="server" ID="mpModifyMenu" AutoPostBack="false"  IsRequired="false" LoadEmptyRow="true"  />
            </td>
        </tr>
         <tr>
            <td>
                <asp:Label ID="Label4" runat="server" Text="Show Price:" CssClass="labelText"></asp:Label>
            </td>
            <td>
               <asp:CheckBox ID="chkShowPrice" runat="server" />
            </td>
        </tr>
    </tbody>
    <tbody id="itemEdit" runat="server">
        <tr>
            <td>
                <asp:Label ID="lblItemLabel" runat="server" Text="Target Item:" CssClass="labelText"></asp:Label>
            </td>
            <td>
               <uc1:ItemPrompt runat="server" ID="ipItem" ShowLookupOnlyItems="false" IsRequired="true" AutoPostBack="false" LoadEmptyRow="true" />
            </td>
        </tr>
    </tbody>
    <tbody id="multiItemEdit" runat="server">
        <tr>
            <td>
                <asp:Label ID="lblItem2Label" runat="server" Text="Target Item:" CssClass="labelText"></asp:Label>
            </td>
            <td>
               <uc1:ItemPrompt runat="server" ID="ipItem2" ShowLookupOnlyItems="false" IsRequired="true"  AutoPostBack="false" LoadEmptyRow="true"  />
            </td>
        </tr>
    </tbody>
 </table>
</div>
<div>
    <table>
     <tr>
        <td colspan="2">
            <asp:Button ID="btnSave" CommandName="PerformInsert" Width="80px" Text="Save" runat="server" />
            <asp:Button ID="btnCancel" CommandName="Cancel" Width="80px" Text="Cancel" runat="server" CausesValidation="false" />
        </td>
    </tr>
   </table>
 </div>