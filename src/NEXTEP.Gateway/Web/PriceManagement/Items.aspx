<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Items.aspx.cs" Inherits="NEXTEP.Gateway.Web.PriceManagement.Items" Title="Pricing" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>

<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
	Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../../WebControls/ItemClassPrompt.ascx" TagName="ItemClassPrompt" TagPrefix="uc1" %>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
    <script type="text/javascript">

		_ph_offset = 40;
		_ph_SetMainContent = true;


		function PopulateCurrency(id, isItem) {

			var txtPrice = document.getElementById(id);
			var price = txtPrice.value;
			if (price == '' && isItem == 'True') {
				txtPrice.value = '0.00';
			}
			else {
				txtPrice.value = FormatAsDollars(price);
			}
		}

		function FormatAsDollars(amount) {
			var newAmount = '';
			var decimalFound = false;
			var decimalCount = 0;

			//if first char is decimal add a 0
			if (amount.substr(0, 1) == '.') {
				amount = '0' + amount;
			}

			for (var i = 0; i < amount.length; i++) {
				var character = amount.substr(i, 1);
				if ((character == '.') && (!decimalFound)) {
					decimalFound = true;
					newAmount += character;
				}
				else if ((character != '.') && (decimalCount < _pricePrecision)) {
					newAmount += character;
					if (decimalFound) {
						decimalCount++;
					}
				}
			}

			if (newAmount.length > 0) {
				var dotindex = 0;
				for (var p = 0; p <= newAmount.length; p++) {
					if (newAmount.substr(p, 1) == '.') {
						dotindex = p;
					}
				}

				if (dotindex == 0) {
					newAmount += '.00';
				}
				else if (dotindex == (newAmount.length - 1)) {
					newAmount += '00';
				}
				else if (dotindex == (newAmount.length - 2)) {
					newAmount += '0';
				}
			}
			return newAmount;
		}

		function ConfirmSave() {
			if (confirm('Save changes? Clicking OK will immediately update all changed items and send the item updates to the <%= this.RevenueCenterLabeltext %>.')) {
				ShowLoading('Publishing, Please Wait.', 0, this)
				return true;
			}
			return false;
		}

		_resizeGrid = '<%= dgItems.ClientID %>';
        _resizeGridOffset = 50;



        function HandleScrolling(e) {
        	var grid = $find("<%=dgItems.ClientID %>");

    		var scrollArea = document.getElementById("<%= dgItems.ClientID %>" + "_GridData");

    		if (IsScrolledToBottom(scrollArea)) {

    			var currentlyDisplayedRecords = grid.get_masterTableView().get_pageSize() * (grid.get_masterTableView().get_currentPageIndex() + 1);
    			var totalRecords = parseInt($("#<%= TotalItems.ClientID %>").val());

    			if (currentlyDisplayedRecords < totalRecords) {
    				$('#<%=ItemsIncreasePageSize.ClientID%>').click();
    			}

			}
		}

		//this method calculates whether you have reached the bottom when dragging the vertical grid scroll
		function IsScrolledToBottom(scrollArea) {
			var currentPosition = scrollArea.scrollTop + scrollArea.clientHeight;
			return currentPosition == scrollArea.scrollHeight;
		}

		function doClick(e, buttonid) {
			var evt = e ? e : window.event;
			var bt = document.getElementById(buttonid);
			if (bt) {
				if (evt.keyCode == 13) {
					bt.click();
					return false;
				}
			}
		}

		function saveItems() {

		    //if there are more than one menus then
		    var hf = document.getElementById('<%= areMoreMenus.ClientID%>').value;
		    if (hf === 'true') {
                $find('itemSavePriceBehavior').show();
                return false;
            }
		    else
		    {
		        var r = confirm('publish changes and return to the main menu?');
		        if (r == true) {
		            ShowLoading('Publishing, Please Wait.')
		            return true;
		        }
		        else
		            return false;
            }
        }

</script>
    
    <asp:HiddenField runat="server" ID="areMoreMenus" value ="true"  />
	<asp:Panel ID="pnlList" runat="server" Visible="false" Height="100%" Style="display: inline">

		<asp:UpdatePanel ID="upnlPriceManagement" runat="Server" RenderMode="Inline" UpdateMode="Conditional" >
			<ContentTemplate>
				<div id="searchCriteria" class="pageToolbar">
					<table width="100%">
						<tr>
							<td align="left" style="margin: 0; padding: 5px;">
								<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:" EnableViewState="False" />
								&nbsp;
								<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" />
								&nbsp;
								<asp:Button ID="btnSearch" runat="server" Text="Search" 
									OnClick="btnSearch_Click" EnableViewState="False" />
							</td>
						</tr>
					</table>
				</div>
				
				<div class="editor">
					<telerik:RadGrid PageSize="100" ID="dgItems" runat="server" AutoGenerateColumns="False"
						CaptionAlign="Top" DataKeyNames="posid,enabled" EmptyDataText="No Items Found!"
						AllowSorting="True" OnPreRender="dgItems_PreRender" OnItemDataBound="dgItems_ItemDataBound"
						OnNeedDataSource="dgItems_NeedDataSource"  Width="100%"
						AllowPaging="True" VirtualItemCount="50000" AllowCustomPaging="true">
						<ClientSettings>
							<Scrolling AllowScroll="true" ScrollHeight="500px" SaveScrollPosition="true" UseStaticHeaders="true" />
							<ClientEvents OnGridCreated="SetGridSize" OnScroll="HandleScrolling" ></ClientEvents>
						</ClientSettings>
						<MasterTableView >
							<Columns>
								<telerik:GridTemplateColumn HeaderText="Off/On" HeaderStyle-Width="80px" ItemStyle-Width="80px" >
									<ItemTemplate>
										<asp:ImageButton ID="lnkEnable" runat="server" CausesValidation="false" AlternateText='<%# Eval("enabled") %>'
											CommandName="Enable" CommandArgument='<%# Eval("Identifier")%>' OnClick="lnkEnable_Click" ></asp:ImageButton>
									</ItemTemplate>
									<ItemStyle HorizontalAlign="Center" Width="80px" />
								</telerik:GridTemplateColumn>
								
								<telerik:GridBoundColumn DataField="buttontext" HeaderText="Button Text" SortExpression="buttontext">
									<ItemStyle HorizontalAlign="Left" />
									<HeaderStyle HorizontalAlign="Left" />
								</telerik:GridBoundColumn>
								
								<telerik:GridBoundColumn DataField="posid" HeaderText="POSID" SortExpression="posid" >
									<ItemStyle HorizontalAlign="Left" />
									<HeaderStyle HorizontalAlign="Left" />
								</telerik:GridBoundColumn>
								
								<telerik:GridTemplateColumn HeaderText="Price" HeaderStyle-Width="85px">
									<ItemTemplate>
										<asp:TextBox ID="dgtxtPrice" runat="server" Text='<%# "$" + decimal.Parse(Eval("price").ToString(), System.Globalization.NumberStyles.Currency) %>'
										MaxLength="8" onkeypress="return DecimalOnly(event);" onblur="formatCurrency(this);" CssClass="dataText"
										Width="50px" OnTextChanged="dgtxtPrice_TextChanged" style="text-align: right;" />

										<div style="display: none">
											<asp:Label ID="lblid" runat="server" Text='<%# Eval("Identifier")%>'></asp:Label>
										</div>
									</ItemTemplate>
									<ItemStyle HorizontalAlign="Right" Width="80px" />
								</telerik:GridTemplateColumn>
							</Columns>
						</MasterTableView>
						<PagerStyle Visible="false" FirstPageImageUrl="~/Images/doublebackarrow.gif" LastPageImageUrl="~/Images/doublenextarrow.gif"
							Mode="NextPrevAndNumeric" NextPageImageUrl="~/Images/nextarrow.gif" PrevPageImageUrl="~/Images/backarrow.gif" />
					</telerik:RadGrid>
				</div>
				

				<asp:HiddenField ID="TotalItems" runat="server" />
				<div style="display: none">
					<asp:Button ID="ItemsIncreasePageSize" OnClick="ItemsIncreasePageSize_Click" runat="server" />
				</div>


				<div class="clearfix editorfooter">
					<div class="fr">
						<asp:Button ID="btnCancel" runat="server" Text="Cancel"
							OnClick="btnCancel_Click" OnClientClick="return confirm('Cancel changes and return to the main menu without saving?');" />&nbsp;&nbsp;
							<asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click"   OnClientClick="return saveItems()"  />&nbsp;&nbsp;
					
                    </div>
				</div>
			
                  <!--  Popup for publsihing itemPrice -->
         <asp:Panel ID="pnlPopUpSaveItemsPrice" runat="server" Style="display:none;">
                <table class="editorContainer" style="text-align: left;">
                    <tr  id="tritemsavePopupTitle">
                        <td>
                            <asp:Label CssClass="labelText" ID="lblItemsPriceChange" runat="server" Text="Would like the Price to these items to be published to?"></asp:Label>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:RadioButton CssClass="labelText" runat="server" ID="currentMenu" GroupName="menus" Checked ="true"/>
                        </td>
                    </tr>
                   
                    <tr>
                        <td>
                            <asp:RadioButton CssClass="labelText" runat="server" ID="savedMenus" GroupName="menus" />
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <div class="fr" style="padding-top: 8px">
                    <asp:Button ID="btnItemsPriceSave" runat="server" UseSubmitBehavior="false" Text="Publish" OnClick="btnSavePrice_Click" OnClientClick="ShowLoading('Saving Items', 0, this);"  /> &nbsp;
                    <asp:Button ID="btnItemsPriceCancel" runat="server" Text="Cancel" ></asp:Button>
                            </div>
                        </td>
                    </tr>
                </table>

            </asp:Panel>
           <asp:HiddenField ID="itemPriceSave" runat="server" />
           <cc1:ModalPopupExtender ID="mpeSaveItemsPrice" runat="server" PopupControlID="pnlPopUpSaveItemsPrice"
 		           BackgroundCssClass ="modalBackground" BehaviorID="itemSavePriceBehavior" OkControlID="btnItemsPriceSave" Drag="true" PopupDragHandleControlID="tritemsavePopupTitle" 
			    TargetControlID = "itemPriceSave" >
		  </cc1:ModalPopupExtender>
          </ContentTemplate>
			<Triggers>
				<asp:PostBackTrigger ControlID="btnSave" />
				<asp:PostBackTrigger ControlID="btnCancel" />
				<asp:PostBackTrigger ControlID="btnSearch" />
                <asp:PostBackTrigger ControlID="btnItemsPriceSave" />
			</Triggers>
		</asp:UpdatePanel>
		<asp:UpdateProgress ID="UpdateProgress1" runat="server" AssociatedUpdatePanelID="upnlPriceManagement" style="text-align: center;">
			<ProgressTemplate>
				<img src="../../Images/processingbar.gif" alt="" />
			</ProgressTemplate>
		</asp:UpdateProgress>
	</asp:Panel>
</asp:Content>
