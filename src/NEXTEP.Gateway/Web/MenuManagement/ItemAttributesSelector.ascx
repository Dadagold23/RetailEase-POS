<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ItemAttributesSelector.ascx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.ItemAttributesSelector" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Src="ItemsByAttribute.ascx" TagName="ItemsByAttribute"   TagPrefix="uc1" %>

<script type="text/javascript" language="javascript">
	function AttrSelector_AttributeValueFocus(txt) {
		try {
			var extName = $find('extAttrName');
			var extValue = $find('extAttrValue');
			extValue.set_contextKey(extName.get_element().value);
		} catch (e) {
			window.console && console.log(e.Message);
		}
	}
</script>

<asp:Label ID="ErrorLabel" runat="server" CssClass="dataText Red" EnableViewState="False"/>
<asp:Panel ID="pnlPopupItemTestContainer" runat="server" Visible="false">
	<cc1:ModalPopupExtender ID="mpeItemTest" runat="server" PopupControlID="pnlPopupItemTest"
	BackgroundCssClass="modalBackground" OkControlID="btnPopupItemTest_Close"
	Drag="true"  PopupDragHandleControlID="trPopupItemTestTitleBar" TargetControlID="btnTestITems" ></cc1:ModalPopupExtender>
		 
	<asp:Panel ID="pnlPopupItemTest" runat="server" style="display:none">
		<div class="editorContainer">
			<div class="editorTitle" id="trPopupItemTestTitleBar">
				<asp:Label ID="Label9" runat="server" Text="The following item(s) match the criteria" CssClass="editorTitleText"></asp:Label>
			</div>
			<div>
				<uc1:ItemsByAttribute ID="iaItemAttribute" runat="server" Visible="true" />
			</div>
			<div class="clearfix">
				<asp:Button ID="btnPopupItemTest_Close" UseSubmitBehavior="False" runat="server" CssClass="fr"  Text="OK" OnClick="btnPopupItemTest_Close_Click" />
			</div>
		</div>
	</asp:Panel> 
 </asp:Panel>

<div style="margin-top: 7px; margin-bottom: 7px;">
	<div>
		<asp:TextBox ID="txtName" runat="server" CssClass="dataText" MaxLength="32"  Columns="22" Width="125px"></asp:TextBox>
		&nbsp;
			
         <asp:DropDownList ID="txtSelectOne_AttributeOperator" runat="server"  >
            <asp:ListItem Text ="Equals"  Enabled="true"/>
            <asp:ListItem Text ="Not Equal" />
         </asp:DropDownList>
        
        &nbsp;
		<asp:TextBox ID="txtValue" onFocus="javascript:AttrSelector_AttributeValueFocus(this);" runat="server" CssClass="dataText" MaxLength="32"  Columns="22" Width="125px"></asp:TextBox>                     
		&nbsp;
		<asp:Button ID="btnAddAttribute" runat="server"  Text="Add Criteria"  OnClick="btnAddAttribute_Click" Width="98px" />

															
		<cc1:AutoCompleteExtender ID="extAttrName" runat="server"  BehaviorID="extAttrName"
			ServicePath="MenuManagement.asmx" ServiceMethod="GetItemAttributeNames"
			TargetControlID="txtName"
			CompletionSetCount="100" MinimumPrefixLength="0" 
			CompletionInterval="150" 
			CompletionListCssClass="autoListContainer"
			CompletionListItemCssClass="autoList" 
			CompletionListHighlightedItemCssClass="autoListSelected"
			FirstRowSelected="True" UseContextKey="true" ContextKey="true"></cc1:AutoCompleteExtender> 

		<cc1:AutoCompleteExtender ID="extAttrValue" runat="server"  BehaviorID="extAttrValue"
			ServicePath="MenuManagement.asmx" ServiceMethod="GetItemAttributeValues"
			TargetControlID="txtValue"
			CompletionSetCount="100" MinimumPrefixLength="0" 
			CompletionInterval="150" 
			CompletionListCssClass="autoListContainer"
			CompletionListItemCssClass="autoList" 
			CompletionListHighlightedItemCssClass="autoListSelected"
			FirstRowSelected="True" UseContextKey="true" ContextKey=""  ></cc1:AutoCompleteExtender> 
	</div>

	<asp:GridView PageSize="100000" ID="dgAttributes" runat="server" AutoGenerateColumns="False" CellPadding="2" 
		DataKeyNames="Name" EmptyDataText="No Criteria Selected!" BorderStyle="None" Width="450px" ShowHeader="True" OnRowCommand="dgAttributes_RowCommand" >
		<Columns>
			<asp:BoundField DataField="Name" HeaderText="Name">
				<ItemStyle HorizontalAlign="Left" Width="200px" />
				<HeaderStyle HorizontalAlign="Left" />
			</asp:BoundField>
		
            <asp:BoundField DataField="Operator" HeaderText="Operator">
				<ItemStyle HorizontalAlign="Left" Width="200px" />
				<HeaderStyle HorizontalAlign="Left" />
			</asp:BoundField>
		
            
            	<asp:BoundField DataField="Value" HeaderText="Value">
				<ItemStyle HorizontalAlign="Left" Width="200px" />
				<HeaderStyle HorizontalAlign="Left" />
			</asp:BoundField>
			<asp:TemplateField>
				<ItemTemplate>
					<asp:ImageButton ID="lnkAttributeDelete" runat="server" CausesValidation="false" CommandName="DeleteAttribute" 
						AlternateText='Remove' CommandArgument='<%# Eval("Name")%>' ImageUrl="~/Images/Delete.png"></asp:ImageButton>
				</ItemTemplate>
				<ItemStyle HorizontalAlign="Right" Width="50px" />
			</asp:TemplateField>
		</Columns>
	</asp:GridView>

	<br />
	<asp:Button ID="btnTestItems" runat="server" CssClass="fr" Text="Test" OnClick="btnTestItems_Click" />
   

</div>