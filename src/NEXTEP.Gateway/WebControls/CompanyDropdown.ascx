<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="CompanyDropdown.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.CompanyDropdown" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Label ID="lblCompanySelector" runat="server" Text="" SkinID="header" />&nbsp;
<asp:TextBox ID="txtCompany" onFocus="javascript:CompanyDropDown_Focus(this);" autocomplete="off" onFocusOut="javascript:CompanyDropDown_FocusOut(this);" 
onkeydown="javascript:CompanyDropDown_KeyDown()"  runat="Server" CssClass="toolbarText customerText" spellcheck="false"></asp:TextBox>
<asp:Button ID="btnSelect"  runat="server" Width="50px" OnClick="btnSelect_Click" Text="Go"  CssClass="customerButton"/>
<cc1:AutoCompleteExtender ID="extCompany" runat="server" 
     ServicePath="~/WebServices/AutoComplete.asmx" ServiceMethod="GetCompanies"
     TargetControlID="txtCompany"
     CompletionSetCount="100" MinimumPrefixLength="0" 
     CompletionInterval="200" 
     CompletionListCssClass="autoListContainer ZIndex"
     CompletionListItemCssClass="autoList" 
     CompletionListHighlightedItemCssClass="autoListSelected"
     OnClientItemSelected="CompanyDropDown_CompanySelected"
     OnClientPopulating="CompanyDropDown_CompanyPop"
     OnClientPopulated="CompanyDropDown_CompanyPopDone"
     OnClientShown="CompanyDropDown_CompanyPopDone"
     OnClientItemOver="CompanyDropDown_CompanyItemOver"
     FirstRowSelected="True" ></cc1:AutoCompleteExtender> 

