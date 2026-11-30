<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Items.aspx.cs" Inherits="NEXTEP.Gateway.Web.MenuManagement.Items" Title="Items"  %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register Src="../../WebControls/ImagePopUpPreview.ascx" TagName="ImagePopUpPreview" TagPrefix="uc1" %>
<%@ Register Assembly="FlashControl" Namespace="Bewise.Web.UI.WebControls" TagPrefix="Bewise" %>
<%@ Register Src="ItemOverrides.ascx" TagName="ItemOverrides" TagPrefix="uc1" %>
<%@ Register Src="ItemPrice.ascx" TagName="ItemPrice" TagPrefix="uc1" %>


<%@ Register Src="../../WebControls/ItemClassPrompt.ascx" TagName="ItemClassPrompt" TagPrefix="uc1" %>
<%@ Register Src="../../WebControls/InventoryClassPrompt.ascx" TagName="InventoryClassPrompt" TagPrefix="uc1" %>
<%@ Register Src="CorporateItemOverrides.ascx" TagName="CorporateItemOverrides" TagPrefix="uc1" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Src="~/Web/MenuManagement/ItemPrompt.ascx" TagPrefix="uc1" TagName="ItemPrompt" %>

<asp:Content ID="Content" ContentPlaceHolderID="cph" runat="server">
    <link href="//netdna.bootstrapcdn.com/font-awesome/4.0.3/css/font-awesome.css" rel="stylesheet"/>
    <style type="text/css">
    .popover {
        z-index: 9999;
        position: fixed;
    }

    .componentWrapper {
      border: 1px solid #002454;
      border-radius: 10px;
      padding: 0px 10px 10px 10px;
      width: 99%;
      margin-top: 15px;
    }

    .componentTitle {
        font-size: 16px;
        background-color: white;
        display: flex;
        padding: .5em .3em;
        margin-top: -16px;        
        height: 0px;
    }

    .btn-group{
        margin-top: 3px !important;
        margin-bottom: 3px !important;
    }

    .itemEditRad .rgDataDiv{
        height:100% !important;
    }

     .rgPrice .rgDataDiv{
        height:100% !important;
    }

    .RadGrid_NEXTEP{
        border-radius:4px;
    }

    .secInventory{
        display:inline-block;
        vertical-align: top;
        min-width: 370px;
    }
    
    .autoListContainer{
        max-height: 75%;
    }

    </style>
    <script type="text/javascript" src="../../Scripts/InventoryClassPrompt.js"></script>
	<script type="text/javascript">

		function PopulateIdentifierText() {
			try {
				var posidText = document.getElementById('ctl00_cph_txtPOSId');
				var expectedText = document.getElementById('ctl00_cph_lblIdenfierLabel');

				if (posidText.value === expectedText.textContent.toString()) {
					document.getElementById('ctl00_cph_btnItemNext').disabled = false;
					document.getElementById('ctl00_cph_btnItemPrev').disabled = false;
				}
				else {
					document.getElementById('ctl00_cph_btnItemNext').disabled = true;
					document.getElementById('ctl00_cph_btnItemPrev').disabled = true;
				}

				var identifierText = document.getElementById('ctl00_cph_txtIdentifier');
				if (identifierText.value == '') {
					identifierText.value = posidText.value;
				}
			}
			catch (e) {
			}
		}

		function isEditItemMode() {

		    var buttonTextElem = document.getElementById('ctl00_cph_txtButtonText');

		    if (buttonTextElem)
		    {
		        var originalText = buttonTextElem.value;

		        if (originalText == '') {
		            $('#ctl00_cph_txtButtonText').attr('isEdit', false);
		        }
		        else {
		            $('#ctl00_cph_txtButtonText').attr('isEdit', true);
		        }
		    }

		}

		function PopulateText() {

		    try {

		        var buttonTextElem      = document.getElementById('ctl00_cph_txtButtonText');
		        var posTextElem         = document.getElementById('ctl00_cph_txtPosText');
		        var menuBoardTextElem   = document.getElementById('ctl00_cph_txtMenuBoardText');
		        var receiptTextElem     = document.getElementById('ctl00_cph_txtReceiptText');
		        var kitchenTextElem     = document.getElementById('ctl00_cph_txtKitchenText');

		        var itemText = buttonTextElem.value;
		        var isEdit = buttonTextElem.getAttribute("isEdit");

		        if (itemText.length > 50)
		            itemText = buttonText.value.substring(0, 50);
                

		        if (isEdit === 'true') {

		            if (confirm('Button Text has been edited for this item. Auto populate remaining text fields?')) {

		                    posTextElem.value = itemText;
		                    menuBoardTextElem.value = itemText;
		                    receiptTextElem.value = itemText;
		                    kitchenTextElem.value = itemText;
		            }
		        }
		        else {

		            posTextElem.value = itemText;
		            menuBoardTextElem.value = itemText;
		            receiptTextElem.value = itemText;
		            kitchenTextElem.value = itemText;
		        }
		        
		    }
		    catch (e) {
		        window.console && console.log(e.Message);
		    }
		}

			function AttributeNameSelected(sender, ev) {
				try {
					var extValue = $find('extValue');
					extValue.set_contextKey(ev.get_text());
					extValue.get_element().value = '';
				} catch (e) {
					window.console && console.log(e.Message);
				}
			}

			function AttributeValueFocus(txt) {
				try {
					var extName = $find('extName');
					var extValue = $find('extValue');
					extValue.set_contextKey(extName.get_element().value);
				} catch (e) {
					window.console && console.log(e.Message);
				}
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

			function GetAttributeValues(sender, eventArgs)
			{
				var item = eventArgs.get_item();

				$.ajax({
					type: "POST",
					contentType: "application/json; charset=utf-8",
					url: "Items.aspx/GetAttributeValues",
					data: "{'attributeName': '" + item.get_value() + "'}",
					dataType: "json"
				}).done(function (data, textStatus, jqXHR) {
					var cbValue = $find("<%= cbAttributeValueSearch.ClientID %>");
					cbValue.trackChanges();
					cbValue.clearSelection();
					var items = cbValue.get_items();
					items.clear();
					var emptyItem = new Telerik.Web.UI.RadComboBoxItem();
					emptyItem.set_text("*");
					emptyItem.set_value("*");
					items.add(emptyItem);

					$.each(data.d, function (index, value) {
						var comboItem = new Telerik.Web.UI.RadComboBoxItem();
						comboItem.set_text(value);
						comboItem.set_value(value);
						items.add(comboItem);
					});

					cbValue.commitChanges();
					cbValue.set_value("*")

				}).fail(function (jqXHR, textStatus, errorThrown) {
					var cbValue = $find("<%= cbAttributeValueSearch.ClientID %>");
					cbValue.trackChanges();
					cbValue.clearSelection();
					var items = cbValue.get_items();
					items.clear();
					var emptyItem = new Telerik.Web.UI.RadComboBoxItem();
					emptyItem.set_text("*");
					emptyItem.set_value("*");
					items.add(emptyItem);
					cbValue.commitChanges();
					cbValue.set_value("*")
				});

				//var cbName = $find("<%= cbAttributeNameSearch.ClientID %>");
				//var cbValue = $find("<%= cbAttributeValueSearch.ClientID %>");
			}

			_resizeGrid = '<%= rgItems.ClientID %>';
		_resizeGridOffset = 50;


		function PreviewClick()
		{
			$.post('./Items.aspx/SetupPreview')
			.done(function () {
				PreviewMenu();
			})
			.fail(function (jqXHR, textStatus, errorThrown) {
				window.console && console.log(textStatus + ' ' + errorThrown)
			});
			return false;
		}

		function ConfirmSave() {
		    if (confirm('Save changes? Clicking OK will immediately update all changed items and send the item updates to the <%= RevenueCenterLabeltext %>.')) {
		        CheckForMyMenusWait('Items.aspx', '<%= (NEXTEP.Gateway.Web.MenuManagement.CurrentMenuValues.ItemEditMode == NEXTEP.Gateway.Web.MenuManagement.CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit) ? "Default.aspx" : "Menu.aspx" %>');
				ShowLoading('Saving, Please Wait.', 0, this)
				return true;
			}
			return false;
		}

		function ConfirmSaveAllMenus() {
			if ($('#<%= radSaveToAll.ClientID %>').is(':checked')) {
			    if (confirm('Are you sure you want to save the item list to all menus?')) {
			        CheckForMyMenusWait('Items.aspx', '<%= (NEXTEP.Gateway.Web.MenuManagement.CurrentMenuValues.ItemEditMode == NEXTEP.Gateway.Web.MenuManagement.CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit) ? "Default.aspx" : "Menu.aspx" %>');
				    ShowLoading('Saving Items', 0, this);
					return true;
				}
				return false;
			} else {
			    CheckForMyMenusWait('Items.aspx', '<%= (NEXTEP.Gateway.Web.MenuManagement.CurrentMenuValues.ItemEditMode == NEXTEP.Gateway.Web.MenuManagement.CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit) ? "Default.aspx" : "Menu.aspx" %>');
                ShowLoading('Saving Items', 0, this);
				return true;
			}
		}

		function saveItems(publishSave) {
			$('#<%= radSaveCurrent.ClientID %>').prop('checked', true)

		    var r = false;
		    var itemSaveTypeCtrl = $("#hdnItemSaveType");

		    if (publishSave) {
		        r = confirm('Save and publish changes to current menu?');
		        itemSaveTypeCtrl.val("publish");
		    }
		    else {
		        r = confirm('Save changes and return to the main menu?');
		        itemSaveTypeCtrl.val("save");
		    }

		    if (r === true)
		    {
                //if there are more than one menus then
		        var hf = document.getElementById('<%= areMoreMenus.ClientID%>').value;
		        if (hf === 'true') {
			        $find('itemSaveBehavior').show();
			        return false;
		        }
		        else
		        {
		            if (publishSave) {
                        CheckForMyMenusWait('Items.aspx', '<%= (NEXTEP.Gateway.Web.MenuManagement.CurrentMenuValues.ItemEditMode == NEXTEP.Gateway.Web.MenuManagement.CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit) ? "PublishCorporateItems.aspx" : "Publish.aspx" %>');
		            }
		            else {
                        CheckForMyMenusWait('Items.aspx', '<%= (NEXTEP.Gateway.Web.MenuManagement.CurrentMenuValues.ItemEditMode == NEXTEP.Gateway.Web.MenuManagement.CurrentMenuValues.ItemEditModeEnum.CorporateItemEdit) ? "Default.aspx" : "Menu.aspx" %>');
		            }
		            ShowLoading('Saving, Please Wait.')
				    return true;
		        }
		    }

		    return false;
	   }

        function addNewPriceLevel() {
            var newPriceLevel = document.getElementById('<%= txtNewPriceLevel.ClientID%>').value;
            var patt = /^[a-z0-9- ]+$/i;
            if (patt.test(newPriceLevel)) {
                var postData = {};
                postData.newPriceLevel = newPriceLevel;
                postData.currentMenuItemKey = "<% = currentMenuItemIdentifier  %>"
                $.ajax({
                    url: "Items.aspx/AddNewPriceLevel",
                    data: JSON.stringify({ 'newPriceLevel': postData }),
                    type: "POST",
                    contentType: "application/json", // posting JSON content
                    dataType: "json",  // type of data is JSON
                    timeout: 10000,
                    success: function (result) {
                        if (result.d.length == 0) {
                            alert("The Price Level that you entered already exists.");
                        }
                        else {
                            var gridPriceLevels = $find("<%= dgAvailablePriceLevels.ClientID %>");
                            var gridPriceLevelsMTV = gridPriceLevels.get_masterTableView();

                        gridPriceLevelsMTV.set_dataSource(result.d);
                        gridPriceLevelsMTV.dataBind();
                        document.getElementById('<%= txtNewPriceLevel.ClientID%>').value = "";
                        }
                    },
                    error: function (xhr, status) {
                        alert("Unable to add new Price Level");
                    }
                });
            }
            else
            {
                alert("Invalid character in new Price Level");
            }
        }

        function addPriceLevelstoItem() {
            var gridPriceLevels = $find("<%= dgAvailablePriceLevels.ClientID %>");
            var gridPriceLevelsMTV = gridPriceLevels.get_masterTableView();
            var itemsToBindTo = [];
            var dataItems = gridPriceLevelsMTV.get_dataItems();
            for (var i = 0; i < dataItems.length; i++) {
                var currentItem = dataItems[i];
                var existingPriceLevel = {};
                var itemChecked = dataItems[i].get_cell("chkInclude").getElementsByTagName('input')[0].checked;
                if (itemChecked) {
                    existingPriceLevel.IncludedOnItem = true
                    existingPriceLevel.PriceLevel = dataItems[i].get_cell("PriceLevelName").textContent;
                    itemsToBindTo.push(existingPriceLevel);
                }
            }
            var jsonPostData = JSON.stringify(itemsToBindTo);
            $.ajax({
                url: "Items.aspx/AssignPriceLevelstoItem",
                data: "{'PriceLevels':'" + jsonPostData + "'}",
                type: "POST",
                contentType: "application/json", // posting JSON content
                dataType: "json",  // type of data is JSON
                timeout: 10000,
                success: function (result) {
                    return true;
                },
                error: function (xhr, status) {
                    alert("Failed to add Price Level to item");
                }
            });
        }


        function OnRowDataBound(sender, args) {
            var cb = args.get_item().get_cell("chkInclude").getElementsByTagName('input')[0];
            cb.disabled = false;
            cb.setAttribute("onclick", "addPriceLevelstoItem();");
        }

        $(document).ready(function () {
            $('[data-toggle="popover"]').popover();

			$("#<%=txtPOSId.ClientID%>").on('change keyup paste', function () {
				var str = $("#<%=txtPOSId.ClientID%>").val();
				$("#<%=txtPOSId.ClientID%>").val(str.replace(/[^0-9a-zA-Z\-\_]/g, ''));
			});

			$("#<%=txtUPC.ClientID%>").on('change keyup paste', function () {
				var str = $("#<%=txtUPC.ClientID%>").val();
				$("#<%=txtUPC.ClientID%>").val(str.replace(/\D/g, ''));
			});

			jQuery.fn.exists = function () { return this.length > 0; }

			isEditItemMode();

		});

		// rebind the events for the update panel
		var prm = Sys.WebForms.PageRequestManager.getInstance();

		prm.add_endRequest(function () {
		   $("#<%=txtPOSId.ClientID%>").on('change keyup paste', function () {
				var str = $("#<%=txtPOSId.ClientID%>").val();
				$("#<%=txtPOSId.ClientID%>").val(str.replace(/[^0-9a-zA-Z\-\_]/g, ''));
			});

			$("#<%=txtUPC.ClientID%>").on('change keyup paste', function () {
				var str = $("#<%=txtUPC.ClientID%>").val();
				$("#<%=txtUPC.ClientID%>").val(str.replace(/\D/g, ''));
			});

			jQuery.fn.exists = function () { return this.length > 0; }

		    $('[data-toggle="popover"]').popover();
		});

	    function confirmRemoveItem(message, buttonId) {
		    if (confirm(message)) {
		        $("#" + buttonId).trigger("click");
		    }
		}

        function checkTextAreaMaxLength(textBox, e, length) {
            var mLen = textBox["MaxLength"];
            if (null == mLen) {
                mLen = length;
            }

            var maxLength = parseInt(mLen);
            if (!checkSpecialKeys(e)) {
                if (textBox.value.length > maxLength - 1) {
                    if (window.event) { //IE
                        e.returnValue = false;
                    }
                    else { //Firefox
                        e.preventDefault();
                    }
                }
            }
            textBox.value = textBox.value.substring(0, length);
        }

        function checkSpecialKeys(e) {
            if (e.keyCode != 8 && e.keyCode != 46 && e.keyCode != 37 && e.keyCode != 38 && e.keyCode != 39 && e.keyCode != 40) {
                return false;
            }
            else {
                return true;
            }
        }
    </script>
	  <asp:HiddenField runat="server" ID="areMoreMenus" value ="true"  />
      <asp:HiddenField runat="server" ID="importChangedPOSID" value ="false"  />
	  <asp:SqlDataSource ID="dsBuildGroups" runat="server" SelectCommand="Company_GetBuildGroups"
		SelectCommandType="StoredProcedure">
		<SelectParameters>
			<asp:SessionParameter Name="companyId" SessionField="CompanyId" Type="String" />
		</SelectParameters>
	</asp:SqlDataSource>

	<asp:ObjectDataSource ID="LanguageDataSource" runat="server" SelectMethod="GetLanguages"
		TypeName="NEXTEP.Gateway.Common.API.Collections.SystemXml" EnableViewState="True">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedSystemXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<asp:ObjectDataSource ID="CouponDataSource" runat="server" SelectMethod="GetMedia"
		TypeName="NEXTEP.Gateway.Common.API.MediaManagement" EnableViewState="True">
		<SelectParameters>
			<asp:SessionParameter Name="companyId" SessionField="CompanyId" Type="String" />
			<asp:SessionParameter Name="themeName" SessionField="ThemeName" Type="String" />
			<asp:Parameter Name="mediaType" DefaultValue="Coupons" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<asp:ObjectDataSource ID="DayPartsDataSource" runat="server" SelectMethod="GetDayPartsList"
		TypeName="NEXTEP.Gateway.Common.API.Collections.DayPartsXml" EnableViewState="False">
		<SelectParameters>
			<asp:SessionParameter Name="xml" SessionField="LoadedDayPartsXml" Type="String" />
		</SelectParameters>
	</asp:ObjectDataSource>

	<script type="text/javascript">

		function HandleScrolling(e) {
			var grid = $find("<%=rgItems.ClientID %>");

			var scrollArea = document.getElementById("<%= rgItems.ClientID %>" + "_GridData");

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
			return currentPosition + 5 >= scrollArea.scrollHeight;
		}
	</script>

	<asp:UpdatePanel ID="pnlList" runat="server" UpdateMode="Conditional">
		<ContentTemplate>
			<asp:label runat="server" id="lblImportWarning" cssclass="warning" visible="False"></asp:label>
			<div id="searchCriteria" class="pageToolbar" style="width:100%">
				<table>
					<tr>
						<td>
							<asp:Label ID="lblSearch" runat="server" CssClass="toolbarText" Text="Search:" />
							&nbsp;
						<asp:DropDownList ID="ddlItemStatusFilter" CssClass="dataText" runat="server">
							<asp:ListItem Text="All Items" Value="0" Selected="true"></asp:ListItem>
							<asp:ListItem Text="Active" Value="1"></asp:ListItem>
							<asp:ListItem Text="Inactive" Value="2"></asp:ListItem>
						</asp:DropDownList>
							&nbsp;
						<asp:TextBox ID="txtSearch" runat="server" CssClass="toolbarText" Width="150px" Height="22px" />
							&nbsp;
						<asp:Label ID="lblPriceSearch" runat="server" CssClass="toolbarText" Text="Price:" />
							&nbsp;
						<telerik:RadNumericTextBox ID="txtPriceSearch" runat="server" Type="Currency" NumberFormat-DecimalDigits="2"
							NumberFormat-KeepTrailingZerosOnFocus="false" MinValue="-9999" MaxValue="9999"
							EnableEmbeddedSkins="false" Skin="NEXTEP" MaxLength="8" Width="50px" Height="20px" />
						   &nbsp;
						</td>

						<td>
							<uc1:ItemClassPrompt ID="icpSearch" runat="server" ReadOnly="true" TextColWidth="50" ></uc1:ItemClassPrompt>
						</td>

                        <td>
                            <asp:Label ID="lblOverride" runat="server" CssClass="toolbarText" Text="Corporate Item:" />
                            &nbsp;
                            <asp:DropDownList ID="ddlOverride" CssClass="dataText" runat="server">
							    <asp:ListItem Text="All Items" Value="-1" Selected="true"></asp:ListItem>
                                <asp:ListItem Text="Local" Value="0"></asp:ListItem>
							    <asp:ListItem Text="Corporate" Value="1"></asp:ListItem>
							    <asp:ListItem Text="Override" Value="2"></asp:ListItem>
						    </asp:DropDownList>
                        </td>

						</tr>

					<tr>
						<td colspan="3" style="padding-top:8px;padding-bottom:8px;">

						 <%--<label class="toolbarText">Attribute Name: </label>--%>

						 <asp:Label runat="server" CssClass="toolbarText" Text="Attribute Name:" />

							 &nbsp;
							 <telerik:RadComboBox ID="cbAttributeNameSearch" runat="server" onclientselectedindexchanged="GetAttributeValues" Width="100px">
							 </telerik:RadComboBox>
							 &nbsp; &nbsp; <%--<label class="toolbarText">Attribute Value: </label>--%>
							 <asp:Label runat="server" CssClass="toolbarText" Text="Attribute Value:" />
							 &nbsp;
							 <telerik:RadComboBox ID="cbAttributeValueSearch" runat="server" AllowCustomText="true" Filter="Contains" ChangeTextOnKeyBoardNavigation="true" EnableTextSelection="True" markfirstmatch="True" Sort="Ascending" Width="100px">
							 </telerik:RadComboBox>
							 &nbsp; &nbsp;
							 <asp:Button ID="btnSearch" runat="server" OnClick="btnSearch_Click" Text="Search" />

					</table>
			</div>

			<div class="editor">
				<telerik:RadGrid ID="rgItems" runat="server"
					OnItemCommand="rgItems_ItemCommand" OnPreRender="rgItems_PreRender" AllowSorting="true" OnSortCommand="rgItems_SortCommand"
					OnNeedDataSource="rgItems_NeedDataSource"
					PageSize="100" AllowPaging="true" AllowCustomPaging="true" VirtualItemCount="50000">
					<ClientSettings>
						<Scrolling AllowScroll="true" ScrollHeight="500px" SaveScrollPosition="true" UseStaticHeaders="true" />
						<ClientEvents OnScroll="HandleScrolling" OnGridCreated="SetGridSize"></ClientEvents>
					</ClientSettings>
					<MasterTableView DataKeyNames="ItemId,enabled" AllowNaturalSort="true">
						<SortExpressions>
							<telerik:GridSortExpression FieldName="buttontext" SortOrder="Ascending" />
						</SortExpressions>
						<Columns>

							<telerik:GridTemplateColumn UniqueName="EnableCol" HeaderText="Off/On">
								<ItemTemplate>
									<asp:ImageButton ID="lnkEnable" runat="server" CausesValidation="false" CommandName="Enable" AlternateText='<%# Eval("enabled") %>'
										CommandArgument='<%# Eval("Identifier")%>'></asp:ImageButton>
								</ItemTemplate>
								<ItemStyle HorizontalAlign="Center" Width="60px" />
								<HeaderStyle HorizontalAlign="Center" Width="60px" />
							</telerik:GridTemplateColumn>

							<telerik:GridTemplateColumn UniqueName="ButtonText" DataField="buttontext" HeaderText="Button Text" SortExpression="buttontext">
								<ItemTemplate>
									<asp:LinkButton ID="lnkItemEdit" runat="server" CausesValidation="false" CommandName="EditItem"
										Text='<%# string.IsNullOrEmpty(Eval("ButtonText").ToString()) ? "[blank]" : Eval("ButtonText")  %>' CommandArgument='<%# Eval("Identifier")%>'></asp:LinkButton>
								</ItemTemplate>
								<ItemStyle HorizontalAlign="Left" />
								<HeaderStyle HorizontalAlign="Left" />
							</telerik:GridTemplateColumn>

                            <telerik:GridBoundColumn UniqueName="ReceiptText" DataField="receipttext" HeaderText="Receipt Text" Visible="true"></telerik:GridBoundColumn>

							<telerik:GridBoundColumn UniqueName="ItemId" DataField="ItemId" HeaderText="ItemId" Visible="false"></telerik:GridBoundColumn>

							<telerik:GridBoundColumn UniqueName="POSID" DataField="posid" HeaderText="POSID" SortExpression="posid"></telerik:GridBoundColumn>
                            <telerik:GridBoundColumn UniqueName="ItemOrModifier" DataField="itemormodifier" HeaderText="Type" SortExpression="itemormodifier"></telerik:GridBoundColumn>


							<telerik:GridTemplateColumn UniqueName="Price" HeaderText="Price" SortExpression="Price" DataField="Price" DataType="System.Decimal" AllowSorting="true" >
								<ItemTemplate>

									<asp:TextBox ID="dgtxtPrice" runat="server" Text='<%# "$" + decimal.Parse(Eval("price").ToString(), System.Globalization.NumberStyles.Currency) %>'
										MaxLength="8" onkeypress="return DecimalOnly(event);" onblur="formatCurrency(this);" CssClass="dataText"
										Width="50px" OnTextChanged="dgtxtPrice_TextChanged" style="text-align: right;" />


									<div style="display: none">
										<asp:Label ID="lblid" runat="server" Text='<%# Eval("Identifier")%>'></asp:Label>
									</div>
								</ItemTemplate>
								<ItemStyle HorizontalAlign="right" Width="75px" />
								<HeaderStyle HorizontalAlign="right" Width="75px" />
							</telerik:GridTemplateColumn>

							<telerik:GridTemplateColumn UniqueName="PromotionCol" HeaderText="Promotion" Visible="true">
								<ItemTemplate>
									<asp:Image ID="imgPromotion" runat="server"></asp:Image>
								</ItemTemplate>
								<ItemStyle HorizontalAlign="Center" Width="60px" />
								<HeaderStyle HorizontalAlign="Center" Width="60px" />
							</telerik:GridTemplateColumn>

							<telerik:GridTemplateColumn UniqueName="CopyCol">
								<ItemTemplate>
									<asp:LinkButton ID="lnkItemCopy" runat="server" CausesValidation="false" CommandName="CopyItem"
										Text='Copy' CommandArgument='<%# Eval("Identifier")%>'></asp:LinkButton>
								</ItemTemplate>
								<ItemStyle HorizontalAlign="Right" Width="75px" />
								<HeaderStyle HorizontalAlign="Right" Width="75px" />
							</telerik:GridTemplateColumn>

							<telerik:GridTemplateColumn UniqueName="DelCol">
								<ItemTemplate>
								    <asp:ImageButton ID="lnkItemDeleteConfirm" OnClientClick="ShowLoading('Preparing Delete, Please Wait.', 0, this);" runat="server" CausesValidation="false" CommandName="RemoveItemConfirm"
										AlternateText='Remove' CommandArgument='<%# Eval("Identifier")%>' ImageUrl="~/Images/Delete.png" ></asp:ImageButton>
									<asp:Button ID="lnkItemDelete" runat="server" CausesValidation="false" CommandName="RemoveItem" Style="display: none;"
										CommandArgument='<%# Eval("Identifier")%>'></asp:Button>
								</ItemTemplate>
								<ItemStyle HorizontalAlign="Right" Width="75px" />
								<HeaderStyle HorizontalAlign="Right" Width="75px" />
							</telerik:GridTemplateColumn>
                             <telerik:GridTemplateColumn UniqueName="OverrideCol" HeaderText="Corp Item" Visible="true">
								<ItemTemplate>
									<asp:Image ID="imgCorp" runat="server" ImageUrl="~/Images/Checked-Blue.png" ToolTip="This item has corprate overrides."></asp:Image>
								</ItemTemplate>
								<ItemStyle HorizontalAlign="Left" Width="40px" />
								<HeaderStyle HorizontalAlign="left" Width="40px" />
							</telerik:GridTemplateColumn>
						</Columns>
						<PagerStyle Visible="false"></PagerStyle>
					</MasterTableView>
				</telerik:RadGrid>
			</div>

			<div class="editorfooter">
				<asp:Button ID="btnAddItem" runat="server" Text="Add Item" OnClick="btnAddItem_Click" />
					&nbsp;&nbsp;
				<asp:Button ID="btnPreview" runat="server" Text="Preview" OnClientClick="PreviewClick(); return false;" CausesValidation="false" UseSubmitBehavior="false" />
					&nbsp;&nbsp;
				<asp:Button ID="btnPublish" runat="server" Text="Publish" OnClick="btnPublish_Click" OnClientClick="return saveItems(true)" />
				&nbsp;&nbsp;
				<asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" OnClientClick="return saveItems(false)"  />
					&nbsp;&nbsp;
				<asp:Button ID="btnCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click"  OnClientClick ="return confirm('Cancel changes and return to the main menu without saving?');"  />
					&nbsp;&nbsp;
				<asp:Button ID="btnImportCorp" runat="server" Text="Import Corporate" OnClick="btnImportCorp_Click" />
                	&nbsp;&nbsp;
				<asp:Button ID="btnComboManagement" runat="server" Text="Combo Management" OnClick="btnComboManagement_Click" />
                    &nbsp;&nbsp;
				<asp:Button ID="btnDeleteCorpOverrides" runat="server" Text="Delete Corporate Overrides" OnClick="btnRevertCorporateOverrides_Click" OnClientClick ="return confirm('Are you sure you want to revert all corporate overrides?');"  />

				</div>
			<asp:HiddenField ID="itemSave" runat="server" />
          <asp:HiddenField ClientIDMode="Static" ID="hdnItemSaveType" runat="server"  />

			<asp:Panel ID="pnlPopUpSaveItemsContainer" runat="server" >
			   <cc1:ModalPopupExtender ID="mpeSaveItems" runat="server" PopupControlID="pnlPopUpSaveItems"
				BackgroundCssClass="modalBackground" OkControlID="btnItemSave" Drag="true" PopupDragHandleControlID="tritemsavePopupTitle"
				 BehaviorID ="itemSaveBehavior"  TargetControlID="itemSave" CancelControlID ="btnItemCancel">
			   </cc1:ModalPopupExtender>

				<asp:Panel ID ="pnlPopUpSaveItems" runat="server" Style="display:none;">
				 <table class="editorContainer"  style="text-align: left; vertical-align:middle">
					<tr id="tritemsavePopupTitle">
						<td style="text-align:center" class="editorTitle">
							<asp:Label CssClass="editorTitleText" ID="lblSaveItemPrompt" runat="server" Text="What menus are the edited items being saved to?"></asp:Label>
						</td>
					</tr>
					<tr>
						<td>
							<asp:RadioButton Text="Only Saved Edited Items to the Current Menu" CssClass="labelText" runat="server" ID="radSaveCurrent" GroupName="menus" Checked="true" />
                            <br />
                            <asp:Label CssClass="labelText" ID="lblCurrentMenuHelp" runat="server" Text="Items will only be updated in this saved menu."></asp:Label>
                            <br />
                            <br />
                        </td>
					</tr>
					<tr>
						<td>
							<asp:RadioButton Text="Only Save Edited Items to ALL Menus" CssClass="labelText" runat="server" ID="radSaveChangedItems" GroupName="menus" />
                            <br />
                            <asp:Label CssClass="labelText" ID="lblSaveChangedHelp" runat="server" Text="Items edited since the last publish will be copied to all saved menus."></asp:Label>
                            <br />
                            <br />
                        </td>
					</tr>
                     <tr>
						<td>
							<asp:RadioButton Text="Save ALL Items to ALL Menus" CssClass="labelText" runat="server" ID="radSaveToAll" GroupName="menus" />
                            <br />
                            <asp:Image ImageUrl="~/Images/warning_small.gif" ID="imgSaveWarning" runat="server" />
                            &nbsp;
                            <asp:Label CssClass="labelText" ID="lblSaveAllHelp" runat="server" Text="ALL items in ALL saved menus will be replaced with an exact copy of the items from this saved menu."></asp:Label>
                        </td>
					</tr>
					<tr>
					   <td>
					        <div class="fr" style="padding-top: 8px">
					            <asp:Button ID="btnItemSave" runat="server" UseSubmitBehavior="false" Text="Save" OnClick="btnItemSave_Click" OnClientClick="if (!ConfirmSaveAllMenus()) return false;"  ></asp:Button>&nbsp;
					            <asp:Button ID="btnItemCancel" runat="server" Text="Cancel" OnClick="btnCancel_Click"/>
					        </div>
						</td>
					</tr>
				</table>
		   </asp:Panel>
		   </asp:Panel>

			<asp:Panel ID="pnlPopupOverridesContainer" runat="server" Visible="false">
				<div style="display: none">
					<asp:Button ID="btnPopup" runat="server" />
				</div>

			   <cc1:ModalPopupExtender ID="mpeViewOverrides" runat="server" PopupControlID="pnlPopupOverrides"
					BackgroundCssClass="modalBackground" OkControlID="btnPopupOverridesOK" Drag="true"
					PopupDragHandleControlID="trOverridePopupTitle" TargetControlID="btnPopup">
				</cc1:ModalPopupExtender>
				<asp:Panel ID="pnlPopupOverrides" runat="server" Style="display: none">
					<table class="editorContainer" style="text-align: left">
						<tr>
							<td>
								<table width="400px">
									<tr class="editorTitle" id="trOverridePopupTitle">
										<td>
											<asp:Label ID="lblLocalOverridesTitle" runat="server" Text="Local Overrides:" CssClass="editorTitleText"></asp:Label>
										</td>
									</tr>
									<tr>
										<td class="emptySeperator"></td>
									</tr>
								</table>
							</td>
						</tr>
						<tr>
							<td style="padding-bottom: 15px">
								<asp:Label ID="lblLocalOverrideWarning" runat="server" Text="The following have a local override for this item:"
									CssClass="labelText"></asp:Label>
							</td>
						</tr>
						<tr>
							<td style="padding-left: 10px">
								<uc1:ItemOverrides ID="ioItemOverrides" runat="server" Visible="true" />
							</td>
						</tr>
						<tr>
							<td>
								<table width="400px">
									<tr>
										<td align="right">
											<asp:Button ID="btnPopupOverridesOK" UseSubmitBehavior="False" runat="server"
												Text="OK" Width="60px" OnClick="btnPopMenuOK_Click" />
										</td>
									</tr>
								</table>
							</td>
						</tr>
					</table>
				</asp:Panel>
			</asp:Panel>
			<asp:HiddenField ID="TotalItems" runat="server"  />
			<div style="display: none">
				<asp:Button ID="ItemsIncreasePageSize" OnClick="ItemsIncreasePageSize_Click" runat="server" />
			</div>
		</ContentTemplate>
		<Triggers>
			<asp:PostBackTrigger ControlID="btnAddItem" />
			<asp:PostBackTrigger ControlID="btnItemSave" />
		</Triggers>
	</asp:UpdatePanel>
    <asp:Panel ID="pnlEditor" runat="server" Visible="False">
        <div id="standardNav" runat="server" class="row">
			<div class="col-sm-12 btn-group" >
					<asp:Button ID="btnBasic" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="BASIC" OnClick="btnBasic_Click" />
					<asp:Button ID="btnAdvance" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="ADVANCED" OnClick="btnAdvance_Click" />
			</div>
		</div>
        <div id="advanceNav" runat="server" class="row">
			<div class="col-sm-12 btn-group" >
				<asp:Button ID="btnGeneral" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="GENERAL" OnClick="btnGeneral_Click" />
                <asp:Button ID="btnAllergies" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="ALLERGENS & DIETARY" OnClick="btnAllergies_Click" />
				<asp:Button ID="btnRecipe" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="RECIPE" OnClick="btnRecipe_Click" />
                <asp:Button ID="btnOrdering" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="ORDERING" OnClick="btnOrdering_Click" />
                <asp:Button ID="btnNutrtionalInfo" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="NUTRITION" OnClick="btnNutrtionalInfo_Click" />
                <asp:LinkButton ID="btnCorporateOveride" runat="server" SkinID="tabButtonSkinLink" CssClass="btn" OnClick="btnCorporateOveride_Click" Height="29px"></asp:LinkButton>
                <asp:Button ID="btnOverrides" runat="server" SkinID="tabButtonSkin" CssClass="btn" OnClick="btnOverrides_Click" Text="OVERRIDES" />
                <asp:Button ID="btnAutoModifiers" runat="server" CssClass="btn" SkinID="tabButtonSkin" Text="AUTO MODIFIERS" OnClick="btnAutoModifiers_Click" />
				<asp:Button ID="btnTaxation" runat="server" SkinID="tabButtonSkin" CssClass="btn" Text="TAXATION" OnClick="btnTaxation_Click" />
			</div>
		</div>
		<div class="row">
            <div class="col-sm-12" >
			    <div class="editorContainer">
					<div class="editorTitle">
						<asp:Label ID="lblTitle" runat="server" Text="TEXT" CssClass="editorTitleText"></asp:Label>
					</div>
                    <div>
						<asp:Label ID="lblError" runat="server" CssClass="dataText Red" Text=""></asp:Label>
                    </div>
                    <div class="editor">
                        <asp:Panel ID="tabMain" runat="server" Visible="true">
                            <asp:Panel ID="tabGeneral" runat="server" Visible="false">
                                <div style="vertical-align:top;">
                                <table style="display: inline-block; min-width: 530px;">
									<colgroup>
										<col style="width: 125px" />
										<col style="width: 225px" />
									</colgroup>
                                    <tr id="trPosId" runat="server">
									    <td>
										    <asp:Label ID="lblPOSId" runat="server" Text="POSID:" CssClass="labelText"></asp:Label>
									    </td>
									    <td>
										    <asp:TextBox ID="txtPOSId" runat="server" CssClass="dataText" MaxLength="16" Width="120px"
											    onchange="PopulateIdentifierText();"></asp:TextBox>&nbsp;&nbsp;<asp:Label ID="lblIdenfierLabel"
												    runat="server" Visible="false" CssClass="labelText"></asp:Label>

										    <asp:RegularExpressionValidator ID="reloc" runat="server"
										    ControlToValidate="txtPOSId" CssClass="labelText" Display="None" ErrorMessage="Invalid POSID. Only letters, numbers, underscore, or a dash are allowed"
										    ValidationExpression="[a-zA-Z0-9-_ ]*" ></asp:RegularExpressionValidator>
											    <cc1:ValidatorCalloutExtender ID="ValidatorCalloutExtender1" runat="server" CloseImageUrl="../../Images/close.gif"
											    WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="reloc" />

                                            <asp:RegularExpressionValidator
                                                ID="numericValidator"
                                                runat="server"
											    ControlToValidate="txtPOSId"
                                                CssClass="labelText"
                                                Display="None"
                                                ErrorMessage="Invalid POSID. Only Numbers are allowed."
											    ValidationExpression="[0-9]*" >
                                            </asp:RegularExpressionValidator>
											    <cc1:ValidatorCalloutExtender ID="NumericValidatorExtender" runat="server" CloseImageUrl="../../Images/close.gif"
											    WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="numericValidator" />
									    </td>
								    </tr>
									<tr id="trIdentifier" runat="server">
										<td>
											<asp:Label ID="lblIdentifier" runat="server" Text="Identifier:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtIdentifier" runat="server" CssClass="dataText" MaxLength="32"
												Columns="16"></asp:TextBox>
										</td>
									</tr>
                                   <tr id="trSinglePrice" runat="server">
                                    <td class="auto-style1">
										<asp:Label ID="lblPrice" runat="server" Text="Price:" CssClass="labelText"></asp:Label>
									</td>
                                    <td class="auto-style1">
										<telerik:RadNumericTextBox ID="txtPrice" runat="server" Value="0" Type="Currency"
											NumberFormat-DecimalDigits="2" NumberFormat-KeepTrailingZerosOnFocus="false"
											MinValue="-9999" MaxValue="9999" EnableEmbeddedSkins="false" Skin="NEXTEP" MaxLength="8"
											Width="75px" />
										<asp:RequiredFieldValidator ID="rfvPrice" runat="server" ControlToValidate="txtPrice"
											Display="None" ErrorMessage="Price is required." Enabled="False" />
										<cc1:ValidatorCalloutExtender ID="vcePrice2" runat="server" CloseImageUrl="../../Images/close.gif"
											WarningIconImageUrl="../../Images/warning_small.gif" TargetControlID="rfvPrice" />
                                    </td>
                                    </tr>
                                    <tr id="trAddPriceButton" runat="server">
                                        <td colspan="3" style="padding-bottom: 5px; padding-top: 5px; padding-left: 10px">
                                            <asp:Button ID="btnAddPrice" runat="server" Text="Add Price Level" OnClick="btnAddPrice_Click" />
									    </td>
								    </tr>
								    <tr id="trMultiPrice" runat="server" visible="false">
									    <td colspan="3" style="padding-bottom: 10px; padding-top: 10px; padding-left: 10px">
										    <telerik:RadGrid ID="rgPrices" runat="server" OnItemCommand="rgPrices_ItemCommand" OnPreRender="rgPrices_PreRender" CssClass="rgPrice">
											    <ClientSettings>
												    <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" ScrollHeight="250px" />
											    </ClientSettings>
											    <MasterTableView>
												    <Columns>
													    <telerik:GridBoundColumn DataField="Name" HeaderText="Level">
														    <ItemStyle HorizontalAlign="Left" Width="50px" />
														    <HeaderStyle HorizontalAlign="Left" />
													    </telerik:GridBoundColumn>

													    <telerik:GridTemplateColumn HeaderText="Price">
														    <ItemTemplate>
															    <telerik:RadNumericTextBox ID="dgItemtxtPrice" runat="server" Text='<%# Eval("price") %>'
																    Value="0" Type="Currency" NumberFormat-DecimalDigits="2" NumberFormat-KeepTrailingZerosOnFocus="false"
																    MinValue="-9999" MaxValue="9999" EnableEmbeddedSkins="false" Skin="NEXTEP" MaxLength="8"
																    Width="50px" OnTextChanged="dgItemtxtPrice_TextChanged" />
															    <div style="display: none">
																    <asp:Label ID="lblid1" runat="server" Text='<%# Eval("Name")%>'></asp:Label>
															    </div>
														    </ItemTemplate>
														    <ItemStyle HorizontalAlign="Right" Width="25px" />
													    </telerik:GridTemplateColumn>

													    <telerik:GridTemplateColumn HeaderText="Upsell">
														    <ItemTemplate>
															    <asp:CheckBox ID="dgItemchkUpsell" runat="server" Checked='<%# bool.Parse(Eval("Upsell").ToString()) %>'
																    OnCheckedChanged="dgItemchkUpsell_Changed" AutoPostBack="False" CssClass="dataText" 
																    CausesValidation="true" />
															    <div style="display: none">
																    <asp:Label ID="lblid2" runat="server" Text='<%# Eval("Name")%>'></asp:Label>
															    </div>
														    </ItemTemplate>
														    <ItemStyle HorizontalAlign="Center" Width="20px" />
													    </telerik:GridTemplateColumn>

													    <telerik:GridTemplateColumn HeaderText="Text">
														    <ItemTemplate>
															    <asp:TextBox ID="dgItemtxtText" runat="server" Text='<%# Eval("Text") %>' Width="100px"
																    MaxLength="32" OnTextChanged="dgItemtxtText_TextChanged" AutoPostBack="False"
																    CssClass="dataText" CausesValidation="true" />
															    <div style="display: none">
																    <asp:Label ID="lblid3" runat="server" Text='<%# Eval("Name")%>'></asp:Label>
															    </div>
														    </ItemTemplate>
														    <ItemStyle HorizontalAlign="Left" Width="100px" />
														    <HeaderStyle HorizontalAlign="Left" />
													    </telerik:GridTemplateColumn>

													    <telerik:GridTemplateColumn HeaderText="Image">
														    <ItemTemplate>
															    <asp:DropDownList ID="dgItemddlImage" runat="server" CssClass="dataText" DataTextField="FileName"
																    DataValueField="FileName" Width="200px" AutoPostBack="False" OnSelectedIndexChanged="dgItemddlImage_SelectedIndexChanged" />
															    <div style="display: none">
																    <asp:Label ID="lblid4" runat="server" Text='<%# Eval("Name")%>'></asp:Label>
															    </div>
														    </ItemTemplate>
														    <ItemStyle HorizontalAlign="Left" Width="200px" />
														    <HeaderStyle HorizontalAlign="Left" />
													    </telerik:GridTemplateColumn>

													    <telerik:GridTemplateColumn Visible="true" >
														    <ItemTemplate>
															    <asp:ImageButton ID="dgItemlnkRemove" runat="server" CausesValidation="False" CommandName="Remove"
																    AlternateText='Remove' CommandArgument='<%# Eval("Name")%>'
																    OnClientClick="return confirm('Remove this price level?');"
																    ImageUrl="~/Images/Delete.png"></asp:ImageButton>
														    </ItemTemplate>
														    <ItemStyle HorizontalAlign="Right" Width="25px" />
													    </telerik:GridTemplateColumn>
												    </Columns>
											    </MasterTableView>
										    </telerik:RadGrid>
									    </td>
								    </tr>
									<tr id="trImage" runat="server">
										<td>
											<asp:Label ID="lblImage" runat="server" Text="Image:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:DropDownList ID="ddlImage" runat="server" CssClass="dataText" DataTextField="FileName"
												DataValueField="FileName" Width="248px" AutoPostBack="True" OnSelectedIndexChanged="ddlImage_SelectedIndexChanged" />
											<uc1:ImagePopUpPreview ID="ImagePopUpPreview1" runat="server" Visible="true" />
											&nbsp;
										</td>
									</tr>
									<tr valign="top" id="trMenuBoardImage" runat="server">
										<td width="120">
											<asp:Label ID="Label6" runat="server" Text="Menu Board Image:" CssClass="labelText"></asp:Label>
										</td>
										<td style="width:304px;">
											<asp:DropDownList ID="ddlMenuBoardImage" runat="server" CssClass="dataText" DataTextField="FileName"
												DataValueField="FileName" Width="248px" AutoPostBack="True" OnSelectedIndexChanged="ddlMenuBoardImage_SelectedIndexChanged" />
											<uc1:ImagePopUpPreview ID="ImagePopUpPreview2" runat="server" Visible="true" />
											&nbsp;
										</td>
									</tr>
									<tr id="trCoupon" runat="server">
										<td>
											<asp:Label ID="lblCoupon" runat="server" Text="Coupon:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:DropDownList ID="ddlCoupon" runat="server" CssClass="dataText" DataSourceID="CouponDataSource"
												DataTextField="FileName" DataValueField="FileName" Width="248px" />
										</td>
									</tr>
                                    <tr id="trItemType" runat="server">
									    <td>
										    <asp:Label ID="lblItemType" runat="server" Text="Item Type:" CssClass="labelText"></asp:Label>
									    </td>
									    <td>
										    <asp:DropDownList ID="ddlItemType" runat="server" CssClass="dataText" AutoPostBack="True"
											    OnSelectedIndexChanged="ddlItemType_SelectedIndexChanged">
											    <asp:ListItem>Item</asp:ListItem>
											    <asp:ListItem>Modifier</asp:ListItem>
										    </asp:DropDownList>
									    </td>
								    </tr>
                                    <tr id="trDayPart" runat="server">                             
									    <td>
										    <asp:Label ID="lblDayPart" runat="server" Text="Day Part:" CssClass="labelText"></asp:Label>
									    </td>
									    <td>
										    <asp:DropDownList ID="ddlDayPart" runat="server" CssClass="dataText" DataSourceID="DayPartsDataSource"
											    DataTextField="name" DataValueField="name" />
									    </td>
								    </tr>
									<tr id="trBuildGroup" runat="server">
										<td>
											<asp:Label ID="lblBuildGroup" runat="server" Text="Build Group:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:DropDownList ID="ddlBuildGroup" runat="server" CssClass="dataText" DataSourceID="dsBuildGroups"
												DataTextField="Description" DataValueField="BuildGroup">
											</asp:DropDownList>
										</td>
									</tr>
									<tr id="trIcp" runat="server">
										<td colspan="2">
											<uc1:ItemClassPrompt ID="icp" runat="server" TextColWidth="122"></uc1:ItemClassPrompt>
										</td>
									</tr>
									<tr id="trPrep" runat="server">
										<td>
											<asp:Label ID="lblPrepTime" runat="server" Text="Prep Time:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtPrepTime" runat="server" CssClass="dataText" MaxLength="4" Rows="1"
												Columns="8"></asp:TextBox>
                                            <asp:CompareValidator runat="server" Operator="DataTypeCheck" Type="Integer" 
                                                ControlToValidate="txtPrepTime" ErrorMessage="Value must be a whole number" />
										</td>
									</tr>
									<tr>
										<td></td>
									</tr>
									<tr id="trUpsell" runat="server">
										<td colspan="2">
											<div class="row">
												<div class="col-sm-4">
													<asp:Label ID="lblUpsell" runat="server" Text="Upsell:" CssClass="labelText" />
													&nbsp;
													<asp:CheckBox ID="chkUpsell" runat="server" />
												</div>
												  <div class="col-sm-4">
													<asp:Label ID="lblEmployee" runat="server" Text="Employee Only:" CssClass="labelText" />
													&nbsp;
													<asp:CheckBox ID="chkEmployee" runat="server" />
												  </div>
												  <div class="col-sm-4">
													<asp:Label ID="lblDiscount" runat="server" Text="Discount:" CssClass="labelText" />
													&nbsp;
													<asp:CheckBox ID="chkDiscount" runat="server" />
												  </div>
											</div>
										</td>
									</tr>
									<tr id="trAlcohol" runat="server">
										<td colspan="2">
											<div class="row">
												<div class="col-sm-4">
													<asp:Label ID="lblAlcohol" runat="server" Text="Alcohol:" CssClass="labelText" />
													&nbsp;
													<asp:CheckBox ID="chkAlcohol" runat="server" />
												</div>
												  <div class="col-sm-4">
													<asp:Label ID="lblUnit" runat="server" Text="Unit:" CssClass="labelText" />
													&nbsp;
													<asp:CheckBox ID="chkUnit" runat="server" />
												  </div>
												  <div class="col-sm-4">
													<asp:Label ID="lblLookupOnly" runat="server" Text="Lookup Only:" CssClass="labelText" />
													&nbsp;
													<asp:CheckBox ID="chkLookupOnly" runat="server" ToolTip="If checked this item cannot be added to any menu and can only be added to an order via an item lookup from the POS or Kiosk" />
												  </div>
											</div>
										</td>
									</tr>
									<tr id="trSplash" runat="server">
										<td colspan="2">
											<div class="row">
												<div class="col-sm-4">
													<asp:Label ID="lblHighlight" runat="server" Text="Highlight:" CssClass="labelText" />
													&nbsp;
													<asp:CheckBox ID="chkHighlight" runat="server" />
												</div>
												<div class="col-sm-5">
													<asp:Label ID="lblAllergy" runat="server" Text="Allergen Warning:" CssClass="labelText" />
													&nbsp;
													<asp:CheckBox ID="chkAllergy" runat="server" />
												</div>
											</div>
										</td>
									</tr>
									<tr id="trDeliOnly1" runat="server">
										<td>
											<asp:Label ID="lblPound" runat="server" Text="Pound:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<table  >
												<tr>
													<td style="width: 45px">
														<asp:CheckBox ID="chkPound" runat="server" />
													</td>
													<td style="width: 125px;">
														<asp:Label ID="lblSlice" runat="server" Text="Slice:" CssClass="labelText" />
														&nbsp;<asp:CheckBox ID="chkSlice" runat="server" />
													</td>
													<td style="width: 125px;">
														<asp:Label ID="lblQuantity" runat="server" Text="Quantity:" CssClass="labelText" />
														&nbsp;<asp:CheckBox ID="chkQuantity" runat="server" />
													</td>
													<td style="width: 125px; padding-right: 5px">
														<asp:Label ID="lblContainer" runat="server" Text="Container:" CssClass="labelText"></asp:Label>
														&nbsp;<asp:CheckBox ID="chkContainer" runat="server" />
													</td>
												</tr>
											</table>
										</td>
									</tr>
									<tr id="trDeliOnly2" runat="server">
										<td>
											<asp:Label ID="Label11" runat="server" Text="Sale:" CssClass="labelText" />
										</td>
										<td>
											<table  >
												<tr>
													<td style="width: 45px">
														<asp:CheckBox ID="chkSale" runat="server" />
													</td>
													<td style="width: 125px;">&nbsp;
																<asp:Label ID="Label12" runat="server" Text="New:" CssClass="labelText" />
														&nbsp;
														<asp:CheckBox ID="chkNew" runat="server" />
													</td>
													<td style="width: 125px;">
														<asp:Label ID="Label13" runat="server" Text="Sample Slice:" CssClass="labelText" Visible="false"></asp:Label>
														<asp:CheckBox ID="chkSampleSlice" runat="server" Visible="false" />
													</td>
												</tr>
											</table>
										</td>
									</tr>
									<tr id="trDeliOnly3" runat="server">
										<td colspan="2"></td>
									</tr>
								</table>
                                <table id="textFields" runat="server" style="width: 350px; display: block; vertical-align:top;">
									<colgroup>
										<col style="width: 125px" />
										<col style="width: 225px" />
									</colgroup>
									<tr id="trLangSelect" runat="server">
										<td>
											<asp:Label ID="lblLanguage" runat="server" Text="Language:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:DropDownList ID="ddlLanguage" runat="server" CssClass="dataText" DataSourceID="LanguageDataSource"
												DataTextField="Name" DataValueField="Name" AutoPostBack="True" OnSelectedIndexChanged="ddlLanguage_SelectedIndexChanged">
											</asp:DropDownList>
										</td>
									</tr>
                                    <tr id="trButtonText" runat="server">
									    <td>
										    <asp:Label ID="lblButtonText" runat="server" Text="Button Text:" CssClass="labelText" Width="122px"></asp:Label>
									    </td>
									    <td>
										    <asp:TextBox ID="txtButtonText" runat="server" CssClass="dataText" MaxLength="50"
											    Columns="32" onchange="PopulateText();"></asp:TextBox>
									    </td>
								    </tr>
									<tr id="trPosText" runat="server">
										<td>
											<asp:Label ID="lblPosText" runat="server" Text="POS Text:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtPosText" runat="server" CssClass="dataText" MaxLength="50"
												Columns="32"></asp:TextBox>
										</td>
									</tr>
									<tr id="trMenuBoardText" runat="server">
										<td>
											<asp:Label ID="Label2" runat="server" Text="Menu Board Text:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtMenuBoardText" runat="server" CssClass="dataText" MaxLength="50"
												Columns="32"></asp:TextBox>
										</td>
									</tr>
									<tr id="trReceiptText" runat="server">
										<td>
											<asp:Label ID="lblReceiptText" runat="server" Text="Receipt Text:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtReceiptText" runat="server" CssClass="dataText" MaxLength="25"
												Columns="32"></asp:TextBox>
										</td>
									</tr>
									<tr id="trKitchenText" runat="server">
										<td>
											<asp:Label ID="lblKitchenText" runat="server" Text="Kitchen Text:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtKitchenText" runat="server" CssClass="dataText" MaxLength="25"
												Columns="32"></asp:TextBox>
										</td>
									</tr>
									<tr id="trDescription" runat="server">
										<td>
											<asp:Label ID="lblDescription" runat="server" Text="Description:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtDescription" runat="server" CssClass="dataText" MaxLength="200"
												Rows="3" TextMode="MultiLine" Columns="32"></asp:TextBox>
										</td>
									</tr>
									<tr id="trMenuBoardDescription" runat="server">
										<td>
											<asp:Label ID="Label3" runat="server" Text="Menu Board Description:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtMenuBoardDescription" runat="server" CssClass="dataText" MaxLength="200"
												Rows="3" TextMode="MultiLine" Columns="32"></asp:TextBox>
										</td>
									</tr>
									<tr id="trLTOText" runat="server">
										<td>
											<asp:Label ID="lblLTO" runat="server" Text="Promoted Items Text:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtLTOText" runat="server" CssClass="dataText" MaxLength="100"
												Rows="3" TextMode="MultiLine" Columns="32" onblur="checkTextAreaMaxLength(this,event,'100');"
												onkeyDown="checkTextAreaMaxLength(this,event,'100');"></asp:TextBox>
										</td>
									</tr>
								</table>
                                <div id="trUPC" runat="server" style="width: 500px; display:inline-block;">
                                    <div class="componentWrapper ">
                                        <div class="componentTitle" style="width: 41px;">UPC</div>
                                        <br />
                                        <div>
									        <asp:Label ID="lblUPC" runat="server" Text="UPC:" CssClass="labelText" />
									        &nbsp;
									        <asp:TextBox ID="txtUPC" runat="server" CssClass="labelText" ontextchanged="txtUpc_TextChanged" autopostback="True" />
									        &nbsp;
									        <asp:Button ID="btnAddUPC" runat="server" Text="Add UPC" Width="100px" OnClick="btnAddUpc_Click" />
								        </div>

								        <div>
									        <asp:label runat="server" id="lblUPCError" text="" forecolor="Red" visible="False"/>
								        </div>
								        <div class="editor">
									        <telerik:RadGrid ID="rgUPC" runat="server" OnPreRender="rgUPC_PreRender" OnItemCommand="rgUPC_ItemCommand" CssClass="itemEditRad">
										        <ClientSettings>
											        <Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" />
										        </ClientSettings>
										        <MasterTableView DataKeyNames="" NoMasterRecordsText="No UPCs Found!">
											        <Columns>
												        <telerik:GridBoundColumn DataField="" HeaderText="UPC" >
													        <ItemStyle HorizontalAlign="Left" Width="175px" />
													        <HeaderStyle HorizontalAlign="Left" Width="175px" />
												        </telerik:GridBoundColumn>
												        <telerik:GridTemplateColumn>
													        <ItemTemplate>
														        <asp:ImageButton ID="lnkUPCDelete" runat="server" CausesValidation="false"
															        CommandName="DeleteUPC" AlternateText='Remove'
															        CommandArgument='' ImageUrl="~/Images/Delete.png"></asp:ImageButton>
													        </ItemTemplate>
													        <ItemStyle HorizontalAlign="Right" Width="50px" />
													        <HeaderStyle Width="50px" />
												        </telerik:GridTemplateColumn>
											        </Columns>
										        </MasterTableView>
									        </telerik:RadGrid>
								        </div>
                                    </div>
                                </div>
                                <asp:Panel ID="secInventory" OnPreRender="tabInventory_PreRender" runat="server" Visible="false" CssClass="secInventory">
                                    <div class="componentWrapper ">
                                        <div class="componentTitle" style="width: 80px;">Inventory</div>
                                        <table style="width: 370px; margin-top: 10px;">
									        <tr>
										        <td>
											        <table>
												        <tr>
													        <td>
														        <asp:Label ID="lblInventoryClass" runat="server" Text="Inventory Class" CssClass="labelText"></asp:Label>
													        </td>
													        <td style="padding-left: 4px">
														        <uc1:InventoryClassPrompt runat="server" ID="icpInventory" />
													        </td>
												        </tr>
												        <tr id="trSingleUseQuantity" runat="server">
													        <td>
														        <asp:Label ID="lblUseQuantity" runat="server" Text="Use Quantity" CssClass="labelText"></asp:Label>
													        </td>
													        <td style="padding-left: 4px">
														        <table  >
															        <tr>
																        <td>
																	        <span onkeypress="return DecimalOnly(event);">
																		        <asp:TextBox ID="txtUseQuantity" runat="server" CssClass="dataTextNumber" MaxLength="6"
																			        Columns="10" CausesValidation="true"></asp:TextBox></span>
																        </td>
																        <td style="padding-left: 4px">
																	        <asp:Label ID="lblSingleUseUnitName" runat="server" CssClass="labelText"></asp:Label>
																        </td>
															        </tr>
														        </table>
													        </td>
												        </tr>
											        </table>
										        </td>
									        </tr>
									        <tr>
										        <td align="left">
											        <table  >
												        <tr id="trMultiUseQuantity" runat="server">
													        <td style="padding-top: 10px">
														        <telerik:RadGrid ID="rgUseQuantity" runat="server" OnPreRender="rgUseQuantity_PreRender" EnableViewState="True" CssClass="itemEditRad">
															        <ClientSettings>
																        <Scrolling AllowScroll="true" ScrollHeight="250px" UseStaticHeaders="true" />
															        </ClientSettings>
															        <MasterTableView DataKeyNames="Name">
																        <Columns>
																	        <telerik:GridBoundColumn DataField="Name" HeaderText="Price Level">
																		        <ItemStyle HorizontalAlign="Left" Width="70px" />
																		        <HeaderStyle HorizontalAlign="Left" />
																	        </telerik:GridBoundColumn>
																	        <telerik:GridTemplateColumn HeaderText="Use Quantity">
																		        <ItemTemplate>
																			        <table  >
																				        <tr>
																					        <td>
																						        <span onkeypress="return DecimalOnly(event);">
																							        <asp:TextBox ID="dgtxtUseQuantity" runat="server" Text='<%# Eval("UseQuantity") %>'
																								        Width="50" MaxLength="6" OnTextChanged="dgtxtUseQuantity_TextChanged" AutoPostBack="False"
																								        CssClass="dataTextNumber" CausesValidation="true" /></span>
																					        </td>
																					        <td style="padding-left: 4px">
																						        <asp:Label ID="lblMultiUseUnitName" runat="server" CssClass="labelText"></asp:Label>
																					        </td>
																				        </tr>
																			        </table>
																			        <div style="display: none">
																				        <asp:Label ID="lblid1" runat="server" Text='<%# Eval("Name")%>'></asp:Label>
																			        </div>
																		        </ItemTemplate>
																		        <ItemStyle HorizontalAlign="Left" />
																		        <HeaderStyle HorizontalAlign="Left" />
																	        </telerik:GridTemplateColumn>
																        </Columns>
																        <FooterStyle Height="1px" />
																        <HeaderStyle BackColor="#F0F0F0" Font-Bold="True" BorderColor="#F0F0F0" ForeColor="Black" Height="16px" Wrap="False" />
																        <ItemStyle BackColor="#E9E9E9" ForeColor="Black" />
																        <AlternatingItemStyle BackColor="#E9E9E9" ForeColor="Black" />
															        </MasterTableView>
														        </telerik:RadGrid>
													        </td>
												        </tr>
											        </table>
										        </td>
									        </tr>
								        </table>                                                                            
                                    </div>
                                </asp:Panel>
                                <div id="trAttributes" runat="server" style="width: 99%; display:inline-block; position:relative;">
                                    <div class="componentWrapper ">
                                        <div class="componentTitle" style="width: 80px;">Attributes</div>
                                        <br />
                                        <div>
									        <asp:Label ID="Label7" runat="server" Text="Name:" CssClass="labelText" />
									        &nbsp;
													        <asp:TextBox ID="txtAttributeNAme" runat="server" CssClass="dataText" MaxLength="32"
														        Rows="1" Columns="25"></asp:TextBox>
									        &nbsp;
													        <asp:Label ID="Label8" runat="server" Text="Value:" CssClass="labelText" />
									        &nbsp;
													        <asp:TextBox ID="txtAttributeValue" onFocus="javascript:AttributeValueFocus(this);"
														        runat="server" CssClass="dataText" MaxLength="32" Rows="1" Columns="25"></asp:TextBox>
									        &nbsp;
													        <asp:Button ID="btnAddAttribute" runat="server" Text="Add Attribute"
														        Width="100px" OnClick="btnAddAttribute_Click" />
									        <cc1:AutoCompleteExtender ID="extName" runat="server" BehaviorID="extName" ServicePath="MenuManagement.asmx"
										        ServiceMethod="GetItemAttributeNames" TargetControlID="txtAttributeNAme" CompletionSetCount="100"
										        MinimumPrefixLength="0" CompletionInterval="150" CompletionListCssClass="autoListContainer"
										        CompletionListItemCssClass="autoList" CompletionListHighlightedItemCssClass="autoListSelected"
										        FirstRowSelected="True" OnClientItemSelected="AttributeNameSelected" UseContextKey="true"
										        ContextKey="false">
									        </cc1:AutoCompleteExtender>
									        <cc1:AutoCompleteExtender ID="extValue" runat="server" BehaviorID="extValue" ServicePath="MenuManagement.asmx"
										        ServiceMethod="GetItemAttributeValues" TargetControlID="txtAttributeValue" CompletionSetCount="100"
										        MinimumPrefixLength="0" CompletionInterval="150" CompletionListCssClass="autoListContainer"
										        CompletionListItemCssClass="autoList" CompletionListHighlightedItemCssClass="autoListSelected"
										        FirstRowSelected="True" UseContextKey="true" ContextKey="">
									        </cc1:AutoCompleteExtender>
								        </div>
								        <div class="editor">
									        <telerik:RadGrid ID="rgAttributes" runat="server" OnItemCommand="rgAttributes_ItemCommand" CssClass="itemEditRad" >
										        <ClientSettings>
											        <Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="250px" />
										        </ClientSettings>
										        <MasterTableView NoMasterRecordsText="No Attributes Found!" DataKeyNames="Name">
											        <Columns>
												        <telerik:GridBoundColumn DataField="Name" HeaderText="Name" ItemStyle-Width="100px">
													        <ItemStyle HorizontalAlign="Left"  />
													        <HeaderStyle HorizontalAlign="Left"  Width="1px"/>
												        </telerik:GridBoundColumn>

												        <telerik:GridTemplateColumn ItemStyle-Width="200px">
													        <ItemTemplate>
														        <asp:TextBox ID="txtAttrValue" runat="server" OnTextChanged="txtAttrValue_TextChanged" autopostback="True" Text='<%# Eval("Value")%>' CssClass="dataText" MaxLength="64" ></asp:TextBox>
													        </ItemTemplate>
													        <ItemStyle HorizontalAlign="Left" />
													        <HeaderStyle HorizontalAlign="Left"  Width="1px"/>
												        </telerik:GridTemplateColumn>


												        <telerik:GridTemplateColumn ItemStyle-Width="50px">
													        <ItemTemplate>
														        <asp:ImageButton ID="lnkAttributeDelete" runat="server" CausesValidation="false" CommandName="DeleteAttribute"
															        AlternateText='Remove' CommandArgument='<%# Eval("Name")%>'
															         ImageUrl="~/Images/Delete.png"></asp:ImageButton>
													        </ItemTemplate>
													        <ItemStyle HorizontalAlign="Right" />
													        <HeaderStyle HorizontalAlign="Left"  Width="1px"/>
												        </telerik:GridTemplateColumn>
											        </Columns>
										        </MasterTableView>
									        </telerik:RadGrid>
								        </div>
                                    </div>
                                </div>

                                </div>
                            </asp:Panel>
                            <asp:Panel ID="tabAllergies" runat="server" Visible="false">
                                <div style="vertical-align:top;">
                                <div id="Div2" runat="server" style="width: 99%; display:inline-block; position:relative;">
									<div class="allergy-dietary-container">
										<div class="componentWrapper" style="margin-right: 8px;">
											<div class="componentTitle" style="width: 80px;">Allergens</div>
											<br />
												<div class="editor" style="margin-right: 5px;">
													<telerik:RadGrid ID="rgAllergies" runat="server" OnItemCommand="rgAllergies_ItemCommand" CssClass="itemEditRad" >
														<ClientSettings>
															<Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="250px" />
														</ClientSettings>
														<MasterTableView NoMasterRecordsText="No Allergens Found!" DataKeyNames="Attribute">
															<Columns>
																<telerik:GridBoundColumn DataField="Name" HeaderText="Name" UniqueName="Name" ItemStyle-Width="100px">
																	<ItemStyle HorizontalAlign="Left"  />
																	<HeaderStyle HorizontalAlign="Left"  Width="1px"/>
																</telerik:GridBoundColumn>

																<telerik:GridTemplateColumn UniqueName="Value" ItemStyle-Width="200px">
																	<ItemTemplate>
																		<asp:CheckBox ID="cbxAllergyValue" runat="server" />
																	</ItemTemplate>
																	<ItemStyle HorizontalAlign="Left" />
																	<HeaderStyle HorizontalAlign="Left"  Width="1px"/>
																</telerik:GridTemplateColumn>
															</Columns>
														</MasterTableView>
													</telerik:RadGrid>
												</div>
										</div>
										<div class="componentWrapper ">
                                        <div class="componentTitle" style="width: 63px;">Dietary</div>
                                        <br />
											<div class="editor">
												<telerik:RadGrid ID="rgDietary" runat="server" OnItemCommand="rgDietary_ItemCommand" CssClass="itemEditRad" >
													<ClientSettings>
														<Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="250px" />
													</ClientSettings>
													<MasterTableView NoMasterRecordsText="No Dietary Found!" DataKeyNames="Attribute">
														<Columns>
															<telerik:GridBoundColumn DataField="Name" HeaderText="Name" UniqueName="Name" ItemStyle-Width="100px">
																<ItemStyle HorizontalAlign="Left"  />
																<HeaderStyle HorizontalAlign="Left"  Width="1px"/>
															</telerik:GridBoundColumn>

															<telerik:GridTemplateColumn UniqueName="Value" ItemStyle-Width="200px">
																<ItemTemplate>
																	<asp:CheckBox ID="cbxDietaryValue" runat="server" />
																</ItemTemplate>
																<ItemStyle HorizontalAlign="Left" />
																<HeaderStyle HorizontalAlign="Left"  Width="1px"/>
															</telerik:GridTemplateColumn>
														</Columns>
													</MasterTableView>
												</telerik:RadGrid>
											</div>
										</div>
									</div>
                                </div>
                                </div>
                            </asp:Panel>
                            <asp:Panel ID="tabRecipe" runat="server" Visible="false">
								<div style="margin-top: 1px; margin-bottom: 1px;">
									<asp:Label ID="lblItem" runat="server" Text="Item:" CssClass="labelText" />
									&nbsp;
									<uc1:ItemPrompt runat="server" id="ddlItem" ShowLookupOnlyItems="false" AutoPostBacK="false"
										LoadEmptyRow="false" ErrorMessage="" IsRequired="false"  />
									&nbsp;
									<asp:Button ID="btnAddItemToRecipe" runat="server" Text="Add Item" Width="100px" OnClick="btnAddItemToRecipe_Click" />
								</div>
								<div class="editor">
									<telerik:RadGrid ID="rgRecipe" runat="server" OnPreRender="rgRecipe_PreRender" OnItemCommand="rgRecipe_ItemCommand" CssClass="itemEditRad">
										<ClientSettings>
											<Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" />
										</ClientSettings>
										<MasterTableView DataKeyNames="posid" NoMasterRecordsText="No Recipe Items Found!">
											<Columns>
												<telerik:GridBoundColumn DataField="posid" HeaderText="Item" UniqueName="posid">
													<ItemStyle HorizontalAlign="Left" Width="75px" />
													<HeaderStyle HorizontalAlign="Left" Width="75px" />
												</telerik:GridBoundColumn>

												<telerik:GridBoundColumn DataField="name" HeaderText=""></telerik:GridBoundColumn>

												<telerik:GridTemplateColumn HeaderText="Use Quantity">
													<ItemTemplate>
														<span onkeypress="return DecimalOnly(event);">
															<asp:TextBox ID="txtRecipeUseQuantity" runat="server" CssClass="dataTextNumber" MaxLength="6"
																Columns="10" CausesValidation="true" Text='<%# Eval("UseQuantity")%>' OnTextChanged="txtRecipeUseQuantity_TextChanged"></asp:TextBox>
														</span>
													</ItemTemplate>
													<ItemStyle Width="100px" />
													<HeaderStyle Width="100px" />
												</telerik:GridTemplateColumn>

												<telerik:GridBoundColumn UniqueName="InventoryClassId" DataField="InventoryClassId" HeaderText="Units">
													<ItemStyle HorizontalAlign="Left" Width="75px" />
													<HeaderStyle HorizontalAlign="Left" Width="75px" />
												</telerik:GridBoundColumn>

												<telerik:GridTemplateColumn>
													<ItemTemplate>
														<asp:ImageButton ID="lnkRecipeItemDelete" runat="server" CausesValidation="false"
															CommandName="DeleteItem" AlternateText='Remove' CommandArgument='<%# Eval("Identifier")%>' ImageUrl="~/Images/Delete.png"></asp:ImageButton>
													</ItemTemplate>
													<ItemStyle HorizontalAlign="Right" Width="50px" />
													<HeaderStyle Width="50px" />
												</telerik:GridTemplateColumn>
											</Columns>
										</MasterTableView>
									</telerik:RadGrid>
								</div>
							</asp:Panel>
                            <asp:Panel ID="tabNutritionalInfo" runat="server" Visible="false">
								<div class="clearfix" style="width: 550px">
									<div class="fl" style="width: 50%;">
										<table>
											<colgroup>
												<col style="width: 175px" />
												<col />
											</colgroup>
											<tr>
												<td>
													<asp:Label ID="lblNI0" runat="server" Text="Serving Size:" CssClass="labelText"></asp:Label>
												</td>
												<td>
													<asp:TextBox ID="txtNI0" runat="server" CssClass="dataTextNumber" MaxLength="20" Columns="8"></asp:TextBox>
                                                    <a href="#" id="helpServingSize" data-toggle="popover" title="" data-html="true" data-placement="bottom"
                                                        data-content="
                                                            <strong>Important</strong><br />
                                                                <ul>
                                                                    <li>A &ldquo;Serving Size&rdquo; is typically listed with the general value first (item quantity, cups, size, or pieces)
                                                                        followed by the metric amount, e.g., grams(g).
                                                                        ounces(oz.).</li><li>When entering an item's &ldquo;Serving Size&rdquo; pay close attention to
                                                                        the item's unit(s) of measure because it influences the number of calories
                                                                        and all the nutrient amounts listed for that item. 
                                                                    </li>
                                                                    </ul>        
                                                            <strong>Examples: *</strong>
                                                            <em>The following examples are suggestions and not required by NEXTEP SYSTEMS.</em>
                                                            <br />
                                                            <br />
                                                            Menu Item - Hamburger Patty 
                                                            <br />
                                                            <strong>Serving Size: 1 Patty (113.5g)</strong>
                                                            <br />
                                                            <br />
                                                            Menu Item - Chicken Breast Tenders 
                                                            <br />
                                                            <strong>Serving Size: 2 pieces (4oz.)</strong>
                                                            <br />
                                                            <br />
                                                            Menu Item - Small French Vanilla Cappuccino 
                                                            <br />
                                                            <strong>Serving Size: Small (12oz.)</strong>
                                                            <br />
                                                            <br />
                                                            Menu Item - Peanut Butter 
                                                            <br />
                                                            <strong>Serving Size: 2 Tb (32g)</strong>"
                                                                data-original-title="Serving Size Help" aria-describedby="popover687953">
                                                            <i class="fa fa-question fa-lg"></i>
                                                    </a>
												</td>
											</tr>
											<tr>
												<td>
													<asp:Label ID="lblNI1" runat="server" Text="Calories Per Serving:" CssClass="labelText"></asp:Label>
												</td>
												<td>
													<asp:TextBox ID="txtNI1" runat="server" CssClass="dataTextNumber" MaxLength="11" Columns="8"
														onkeypress="return DecimalOnlyNutrition(event, true);"></asp:TextBox>
												</td>
											</tr>
											<tr>
												<td>
													<asp:Label ID="lblNI2" runat="server" Text="Total Fat(g):" CssClass="labelText"></asp:Label>
												</td>
												<td>
													<asp:TextBox ID="txtNI2" runat="server" CssClass="dataTextNumber" MaxLength="11" Columns="8"
														onkeypress="return DecimalOnlyNutrition(event, true);"></asp:TextBox>
												</td>
											</tr>
											<tr>
												<td>
													<asp:Label ID="lblNI3" runat="server" Text="Sodium(mg):" CssClass="labelText"></asp:Label>
												</td>
												<td>
													<asp:TextBox ID="txtNI3" runat="server" CssClass="dataTextNumber" MaxLength="11" Columns="8"
														onkeypress="return DecimalOnlyNutrition(event, true);"></asp:TextBox>
												</td>
											</tr>
											<tr>
												<td>
													<asp:Label ID="lblNI4" runat="server" Text="Total Carbohydrates(g):" CssClass="labelText"></asp:Label>
												</td>
												<td>
													<asp:TextBox ID="txtNI4" runat="server" CssClass="dataTextNumber" MaxLength="11" Columns="8"
														onkeypress="return DecimalOnlyNutrition(event, true);"></asp:TextBox>
												</td>
											</tr>
											<tr>
												<td>
													<asp:Label ID="lblNI10" runat="server" Text="Fiber(g):" CssClass="labelText"></asp:Label>
												</td>
												<td>
													<asp:TextBox ID="txtNI10" runat="server" CssClass="dataTextNumber" MaxLength="11" Columns="8"
														onkeypress="return DecimalOnlyNutrition(event, true);"></asp:TextBox>
												</td>
											</tr>
										</table>
									</div>
									<div class="fr" style="width: 50%;">
										<table>
											<colgroup>
												<col style="width: 175px" />
												<col />
											</colgroup>
											<tr>
												<td>
													<asp:Label ID="lblNI5" runat="server" Text="Sugar(g):" CssClass="labelText"></asp:Label>
												</td>
												<td>
													<asp:TextBox ID="txtNI5" runat="server" CssClass="dataTextNumber" MaxLength="11" Columns="8"
														onkeypress="return DecimalOnlyNutrition(event, true);"></asp:TextBox>
												</td>
											</tr>
											<tr>
												<td>
													<asp:Label ID="lblNI6" runat="server" Text="Protein(g):" CssClass="labelText"></asp:Label>
												</td>
												<td>
													<asp:TextBox ID="txtNI6" runat="server" CssClass="dataTextNumber" MaxLength="11" Columns="8"
														onkeypress="return DecimalOnlyNutrition(event, true);"></asp:TextBox>
												</td>
											</tr>
											<tr>
												<td>
													<asp:Label ID="lblNI7" runat="server" Text="Saturated Fat(g):" CssClass="labelText"></asp:Label>
												</td>
												<td>
													<asp:TextBox ID="txtNI7" runat="server" CssClass="dataTextNumber" MaxLength="11" Columns="8"
														onkeypress="return DecimalOnlyNutrition(event, true);"></asp:TextBox>
												</td>
											</tr>
											<tr>
												<td>
													<asp:Label ID="lblNI8" runat="server" Text="Trans Fat(g):" CssClass="labelText"></asp:Label>
												</td>
												<td>
													<asp:TextBox ID="txtNI8" runat="server" CssClass="dataTextNumber" MaxLength="11" Columns="8"
														onkeypress="return DecimalOnlyNutrition(event, true);"></asp:TextBox>
												</td>
											</tr>
											<tr>
												<td>
													<asp:Label ID="lblNI9" runat="server" Text="Cholesterol(mg):" CssClass="labelText"></asp:Label>
												</td>
												<td>
													<asp:TextBox ID="txtNI9" runat="server" CssClass="dataTextNumber" MaxLength="11" Columns="8"
														onkeypress="return DecimalOnlyNutrition(event, true);"></asp:TextBox>
												</td>
											</tr>
											<tr>
												<td>
													<asp:Label ID="lblNI11" runat="server" Text="Wellness" CssClass="labelText"></asp:Label>
												</td>
												<td>
													<asp:TextBox ID="txtNI11" runat="server" CssClass="dataText" MaxLength="32"
														Rows="1" Columns="25"></asp:TextBox>
												</td>
											</tr>
											<cc1:AutoCompleteExtender ID="AutoCompleteExt" runat="server" BehaviorID="extName" ServicePath="MenuManagement.asmx"
												ServiceMethod="GetItemAttributeValues" TargetControlID="txtNI11" CompletionSetCount="100"
												MinimumPrefixLength="0" CompletionInterval="150" CompletionListCssClass="autoListContainer"
												CompletionListItemCssClass="autoList" CompletionListHighlightedItemCssClass="autoListSelected"
												FirstRowSelected="True" OnClientItemSelected="AttributeNameSelected" UseContextKey="true"
												ContextKey="Wellness">
											</cc1:AutoCompleteExtender>
										</table>
									</div>
								</div>
							</asp:Panel>
                            <asp:Panel ID="tabOrdering" runat="server" Visible="false">
                                <div class="componentWrapper ">
                                    <div class="componentTitle" style="width: 60px;">Upsells</div>
                                    <br />
								    <div style="margin-bottom:2px;">
									    <asp:Label ID="Label21" runat="server" Text="Item:" CssClass="labelText" />
									    &nbsp;
									    <uc1:ItemPrompt runat="server" id="ddlUpsellItem" ShowLookupOnlyItems="false" AutoPostBacK="false" LoadEmptyRow="false" ErrorMessage="" IsRequired="false"  />									&nbsp;
									    <asp:Button ID="btnAddUpsellItem" runat="server" Text="Add Upsell" OnClick="btnAddItemToUpsell_Click" />
								    </div>
								    <div class="editor">
									    <telerik:RadGrid ID="rgUpsell" runat="server" OnItemCommand="rgUpsell_ItemCommand" CssClass="itemEditRad">
										    <ClientSettings>
											    <Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="250px" />
										    </ClientSettings>
										    <MasterTableView NoMasterRecordsText="No Upsell Items Found!" DataKeyNames="posid">
											    <Columns>
												    <telerik:GridBoundColumn DataField="posid">
													    <ItemStyle HorizontalAlign="Left" Width="125px" />
													    <HeaderStyle HorizontalAlign="Left" />
												    </telerik:GridBoundColumn>
												    <telerik:GridBoundColumn DataField="name">
													    <ItemStyle HorizontalAlign="Left" Width="325px" />
													    <HeaderStyle HorizontalAlign="Left" />
												    </telerik:GridBoundColumn>

												    <telerik:GridTemplateColumn>
													    <ItemTemplate>
														    <asp:ImageButton ID="lnkUpsellItemDelete" runat="server" CausesValidation="false"
															    CommandName="DeleteItem" AlternateText='Remove' CommandArgument='<%# Eval("Identifier")%>' ImageUrl="~/Images/Delete.png"></asp:ImageButton>
													    </ItemTemplate>
													    <ItemStyle HorizontalAlign="Right" Width="50px" />
												    </telerik:GridTemplateColumn>
											    </Columns>
										    </MasterTableView>
									    </telerik:RadGrid>
								    </div>
                               </div>
                              <div class="componentWrapper ">
                                    <div class="componentTitle" style="width: 162px;">Suggested Modifiers</div>
                                    <br />
                                    <div style="margin-bottom: 2px;">
									    <asp:Label ID="Label14" runat="server" Text="Item:" CssClass="labelText" />
									    &nbsp;
									    <uc1:ItemPrompt runat="server" id="ddlSuggestedModItem" ShowLookupOnlyItems="false" AutoPostBacK="false"
										    LoadEmptyRow="false" ErrorMessage="" IsRequired="false" />
									    &nbsp;
									    <asp:Button ID="btnAddSuggestedMod" runat="server" Text="Add Suggested" OnClick="btnAddItemToSuggestedMods_Click" />
								    </div>
								    <div class="editor">
									    <telerik:RadGrid ID="rgSuggestedMods" runat="server" OnItemCommand="rgSuggestedMods_ItemCommand" CssClass="itemEditRad">
										    <ClientSettings>
											    <Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="250px" />
										    </ClientSettings>
										    <MasterTableView NoMasterRecordsText="No Suggested Modifiers Found!" DataKeyNames="posid">
											    <Columns>
												    <telerik:GridBoundColumn DataField="posid" HeaderText="Item" >
													    <ItemStyle HorizontalAlign="Left" Width="125px" />
													    <HeaderStyle HorizontalAlign="Left" />
												    </telerik:GridBoundColumn>

												    <telerik:GridBoundColumn DataField="name">
													    <ItemStyle HorizontalAlign="Left" Width="325px" />
													    <HeaderStyle HorizontalAlign="Left" />
												    </telerik:GridBoundColumn>

												    <telerik:GridTemplateColumn>
													    <ItemTemplate>
														    <asp:ImageButton ID="lnkSuggestedModDelete" runat="server" CausesValidation="false"
															    CommandName="DeleteItem" AlternateText='Remove' CommandArgument='<%# Eval("Identifier")%>' ImageUrl="~/Images/Delete.png"></asp:ImageButton>
													    </ItemTemplate>
													    <ItemStyle HorizontalAlign="Right" Width="50px" />
												    </telerik:GridTemplateColumn>
											    </Columns>
										    </MasterTableView>
									    </telerik:RadGrid>
								    </div>
                                </div>
                                <div class="componentWrapper ">
                                    <div class="componentTitle" style="width: 63px;">Overlay</div>
                                    <br />
                                    <div style="margin-bottom:2px;">
									    <asp:DropDownList ID="ddoverlayselect" OnDataBinding="ddoverlayselect_DataBinding" runat="server" DataValueField="FileName" DataTextField="FileName" AppendDataBoundItems="true" >
										    <asp:ListItem Text="" Value=""></asp:ListItem>
									    </asp:DropDownList>

									    <asp:Button runat="server" ID="btnAddOverlay" OnClick="btnAddOverlay_Click" Text="Add Overlay" />
								    </div>
								    <div>
									    <telerik:RadGrid ID="rgOverlayImages" runat="server" OnItemCommand="rgOverlayImages_ItemCommand" 
											OnNeedDataSource="rgOverlayImages_NeedDataSource" CssClass="itemEditRad">
										    <ClientSettings>
											    <Scrolling AllowScroll="true" UseStaticHeaders="true" ScrollHeight="250px" />
										    </ClientSettings>
										    <MasterTableView AllowSorting="false" NoMasterRecordsText="No Overlay Images Found!" AutoGenerateColumns="false">
											    <Columns>
												    <telerik:GridBoundColumn DataField="Overlay" HeaderText="Overlay Image" UniqueName="Overlay">
													    <ItemStyle HorizontalAlign="Left" Width="150px" />
													    <HeaderStyle HorizontalAlign="Left" />
												    </telerik:GridBoundColumn>
																										
													  <telerik:GridTemplateColumn AllowSorting="True" HeaderText="Product Theme" UniqueName="ProductThemeImage" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
														<ItemTemplate>
															<asp:Image ID="imgOLPT" runat="server" visible='<%# Eval("ProductTheme").ToString().ToLower() == "true" %>' ForeColor="#1B3E91" ImageUrl="~/Images/Checked.png" AlternateText="PT"></asp:Image>
														</ItemTemplate>
													</telerik:GridTemplateColumn>

												    <telerik:GridTemplateColumn UniqueName="Command">
													    <ItemTemplate>
														    <asp:ImageButton ID="lnkOverlayDelete" runat="server" CausesValidation="false" CommandName="DeleteOverlay"
														    AlternateText='Remove' CommandArgument='<%# Eval("ProductTheme").ToString() %>' ImageUrl="~/Images/Delete.png"></asp:ImageButton>
													    </ItemTemplate>
													    <ItemStyle HorizontalAlign="Right" Width="50px" />
												    </telerik:GridTemplateColumn>
											    </Columns>
										    </MasterTableView>
									    </telerik:RadGrid>
								    </div>
                                </div>
                                <div class="componentWrapper ">
                                    <div class="componentTitle" style="width: 99px;">Assigned To</div>
                                    <br />
                                    <asp:Panel ID="pnlAssignTo" runat="server" Visible ="false">
                                        <div>
                                            <telerik:RadGrid ID="rgAssignedTo" runat="server"
									            OnNeedDataSource="rgAssignedTo_NeedDataSource"
									            OnDeleteCommand="rgAssignedTo_DeleteCommand"
									            OnInsertCommand="rgAssignedTo_InsertCommand"
									            OnUpdateCommand="rgAssignedTo_UpdateCommand"
                                                CssClass="itemEditRad" >

									            <ClientSettings>
										            <Scrolling AllowScroll="true" ScrollHeight="250px" UseStaticHeaders="true" />
									            </ClientSettings>

									             <MasterTableView CommandItemDisplay="Bottom" CommandItemSettings-ShowAddNewRecordButton="true"

											            AutoGenerateColumns="false" DataKeyNames="id" BorderStyle="None"
											            InsertItemPageIndexAction="ShowItemOnCurrentPage" EditMode="EditForms">
										            <Columns>

										               <telerik:GridBoundColumn DataField="source" HeaderText="Source">
												            <ItemStyle HorizontalAlign="Left" Width="125px" />
												            <HeaderStyle HorizontalAlign="Left" Width="125px"/>
											            </telerik:GridBoundColumn>

											            <telerik:GridBoundColumn DataField="id" HeaderText="ID">
												            <ItemStyle HorizontalAlign="Left" Width="65px" />
												            <HeaderStyle HorizontalAlign="Left" Width="65px"  />
											            </telerik:GridBoundColumn>

											            <telerik:GridBoundColumn DataField="title" HeaderText="Name">
												            <ItemStyle HorizontalAlign="Left"  />
												            <HeaderStyle HorizontalAlign="Left" />
											            </telerik:GridBoundColumn>

											            <telerik:GridBoundColumn DataField="tag" HeaderText="">
												            <ItemStyle HorizontalAlign="Left"  />
												            <HeaderStyle HorizontalAlign="Left" />
											            </telerik:GridBoundColumn>

											              <telerik:GridTemplateColumn HeaderText="">
													            <ItemTemplate>
														            <asp:ImageButton ID="imgRemove" runat="server" Visible='<%# Eval("allowdelete").ToString() == "true" %>' ImageUrl="~/Images/Delete.png" AlternateText="Remove" ToolTip="Remove"
															            CommandArgument='<%# Eval("source").ToString() + "_" + Eval("id").ToString() %>' CommandName="Delete" OnClientClick="return confirm('Remove this association?');"  />
													            </ItemTemplate>
													            <ItemStyle HorizontalAlign="Center" />
													            <ItemStyle Width="60px" />
													            <HeaderStyle Width="60px" />

												            </telerik:GridTemplateColumn>
										            </Columns>

										            <CommandItemSettings AddNewRecordText="Add To..."
											            ShowAddNewRecordButton="true"
											            ShowRefreshButton="false" AddNewRecordImageUrl="~/Images/Add.png"
											            CancelChangesText="" SaveChangesText="" RefreshText=""  />

										            <EditFormSettings UserControlName="ItemAssociatedIdEdit.ascx" EditFormType="WebUserControl">
											            <EditColumn UniqueName="id"></EditColumn>
										            </EditFormSettings>

									            </MasterTableView>
								            </telerik:RadGrid>
                                        </div>
                                    </asp:Panel>
                                </div>
							</asp:Panel>
                            <asp:Panel ID="tabCorporateOverrides" runat="server" OnPreRender="tabCorporateOverrides_PreRender" Visible="false">
								<table style="width: 100%">
									<tr>
										<td style="padding: 20px;">
											<asp:Label ID="lblCorporateOverrideNoDifferences" runat="server" Text="This item is controlled by a parent corporate item list. Any changes made will override the values of the parent corporate item." CssClass="labelText"></asp:Label>
											<asp:Label ID="lblCorporateOverrideDifferences" runat="server" Text="This item has differences from the parent corporate item." CssClass="headerText"></asp:Label>
                                            <br />
											<br />
                                            <uc1:CorporateItemOverrides runat="server" ID="ucCorporateItemOverrides" />
											<br />
											<br />
											<asp:LinkButton ID="lnkRevertLocalChange" Font-Size="9pt"
												ToolTip="Click here to revert the item back to match the parent corporate item. The revert will be complete when changes are published."
												runat="server" Text="Revert All Local Changes" OnClick="lnkRevertLocalChange_Click"></asp:LinkButton>
										</td>
									</tr>
								</table>
							</asp:Panel>
                            <asp:Panel ID="tabUDF" runat="server" Visible="false">
								<table style="width: 550px">
									<colgroup>
										<col style="width: 150px" />
										<col style="width: 375px" />
									</colgroup>
									<tr>
										<td>
											<asp:Label ID="lblUDF1" runat="server" Text="UDF 1:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtUDF1" runat="server" CssClass="dataText" MaxLength="32" Columns="60"></asp:TextBox>
										</td>
									</tr>
									<tr>
										<td>
											<asp:Label ID="lblUDF2" runat="server" Text="UDF 2:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtUDF2" runat="server" CssClass="dataText" MaxLength="32" Columns="60"></asp:TextBox>
										</td>
									</tr>
									<tr>
										<td>
											<asp:Label ID="lblUDF3" runat="server" Text="UDF 3:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtUDF3" runat="server" CssClass="dataText" MaxLength="32" Columns="60"></asp:TextBox>
										</td>
									</tr>
									<tr>
										<td>
											<asp:Label ID="lblUDF4" runat="server" Text="UDF 4:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtUDF4" runat="server" CssClass="dataText" MaxLength="32" Columns="60"></asp:TextBox>
										</td>
									</tr>
									<tr>
										<td>
											<asp:Label ID="lblUDF5" runat="server" Text="UDF 5:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtUDF5" runat="server" CssClass="dataText" MaxLength="32" Columns="60"></asp:TextBox>
										</td>
									</tr>
									<tr>
										<td>
											<asp:Label ID="lblUDF6" runat="server" Text="UDF 6:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtUDF6" runat="server" CssClass="dataText" MaxLength="32" Columns="60"></asp:TextBox>
										</td>
									</tr>
									<tr>
										<td>
											<asp:Label ID="lblUDF7" runat="server" Text="UDF 7:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtUDF7" runat="server" CssClass="dataText" MaxLength="32" Columns="60"></asp:TextBox>
										</td>
									</tr>
									<tr>
										<td>
											<asp:Label ID="lblUDF8" runat="server" Text="UDF 8:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtUDF8" runat="server" CssClass="dataText" MaxLength="32" Columns="60"></asp:TextBox>
										</td>
									</tr>
									<tr>
										<td>
											<asp:Label ID="lblUDF9" runat="server" Text="UDF 9:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtUDF9" runat="server" CssClass="dataText" MaxLength="32" Columns="60"></asp:TextBox>
										</td>
									</tr>
									<tr>
										<td>
											<asp:Label ID="lblUDF10" runat="server" Text="UDF 10:" CssClass="labelText"></asp:Label>
										</td>
										<td>
											<asp:TextBox ID="txtUDF10" runat="server" CssClass="dataText" MaxLength="32" Columns="60"></asp:TextBox>
										</td>
									</tr>
								</table>
							</asp:Panel>
                            <asp:Panel ID="tabAutoModifiers" runat="server" Visible="false">
								<div style="margin-bottom:2px; margin-top:2px;">
									<asp:Label ID="lblAutoModifier" runat="server" Text="Auto Modifier:" CssClass="labelText" />
									&nbsp;
									<uc1:ItemPrompt runat="server" id="ddlAutoModItem" ShowLookupOnlyItems="false" AutoPostBacK="false"
										LoadEmptyRow="false" ErrorMessage="" IsRequired="false" FilterOnItemType="Modifier" />
									&nbsp;
									<asp:Button ID="btnAddAutoModifier" runat="server" Text="Add Auto Modifier" Width="130px" OnClick="btnAddAutoModifier_Click" />
								</div>

								<div class="editor">
									<telerik:RadGrid ID="rgAutoModifiers" runat="server" OnItemCommand="rgAutoModifiers_ItemCommand" CssClass="itemEditRad">
										<ClientSettings>
											<Scrolling AllowScroll="true" UseStaticHeaders="true" SaveScrollPosition="true" />
										</ClientSettings>
										<MasterTableView DataKeyNames="POSId" NoMasterRecordsText="No Auto Modifiers Found!">
											<Columns>
												<telerik:GridBoundColumn DataField="POSId" HeaderText="Item" UniqueName="posid">
													<ItemStyle HorizontalAlign="Left" Width="75px" />
													<HeaderStyle HorizontalAlign="Left" Width="75px" />
												</telerik:GridBoundColumn>

												<telerik:GridBoundColumn DataField="Name" HeaderText=""></telerik:GridBoundColumn>
												<telerik:GridTemplateColumn>
													<ItemTemplate>
														<asp:ImageButton ID="lnkAutoModifierDelete" runat="server" CausesValidation="false"
															CommandName="DeleteAutoModifier" AlternateText='Remove'
															CommandArgument='<%# Eval("POSId")%>' ImageUrl="~/Images/Delete.png"></asp:ImageButton>
													</ItemTemplate>
													<ItemStyle HorizontalAlign="Right" Width="50px" />
													<HeaderStyle Width="50px" />
												</telerik:GridTemplateColumn>
											</Columns>
										</MasterTableView>
									</telerik:RadGrid>
								</div>
							</asp:Panel>
                            <asp:Panel ID="tabOverrides" OnPreRender="tabOverrides_PreRender" runat="server"
								Visible="false">
								<table style="width: 550px">
									<tr>
										<td>
											<asp:Label ID="lblWarningMsg" runat="server" Text="The following have a local override for this item:"
												CssClass="labelText"></asp:Label>
										</td>
									</tr>
									<tr>
										<td style="padding-left: 10px; padding-top: 20px">
											<uc1:ItemOverrides ID="ioItemOverridesOnTab" runat="server" Visible="true" />
										</td>
									</tr>
								</table>
							</asp:Panel>
							<asp:Panel ID="tabTaxation" runat="server" Visible="false">
								<div class="componentWrapper ">
                                    <div class="componentTitle" style="width: 60px;">General</div>
									<br />
									<asp:Label ID="taxationGeneralAlwaysExemptLabel" runat="server" Text="Always Tax Exempt" CssClass="labelText" />
									<asp:CheckBox ID="taxationAlwaysTaxExemptchk" runat="server"  style="margin-left: 5px;" />
									<br /><br />
									<asp:Label ID="taxationGeneralUnitQtyLabel" runat="server" Text="Unit Quantity" CssClass="labelText" />
									<asp:TextBox ID="taxationGeneralUnitQty" runat="server" CssClass="dataText" MaxLength="2" Text="1" style="width: 30px; margin-left: 25px; text-align:center"></asp:TextBox>
                                    <asp:RangeValidator Type="Integer" MinimumValue="1" MaximumValue="99" ErrorMessage="Enter only whole numbers between 1 and 99" ControlToValidate="taxationGeneralUnitQty" runat="server" />
								</div>
								<div id="tabTaxationCanadaDiv" runat="server" class="componentWrapper" Visible="false">
                                    <div class="componentTitle" style="width: 60px;">Canada</div>
                                    <br />
									<asp:Label ID="taxationCanadaTaxProfileLabel" runat="server" Text="Tax Profile" CssClass="labelText" />
                                    <asp:DropDownList ID="ddlTaxationCanadaTaxProfile" CssClass="dataText" style="margin-left: 30px;" runat="server">
                                        <asp:ListItem Text="" Value="-1" Selected="true"></asp:ListItem>
                                        <asp:ListItem Text="Baked Good" Value="BakedGood"></asp:ListItem>
                                        <asp:ListItem Text="Carbonated" Value="Carbonated"></asp:ListItem>
                                        <asp:ListItem Text="Non-Food" Value="NonFood"></asp:ListItem>
                                        <asp:ListItem Text="Not Qualified" Value="NotQualified"></asp:ListItem>
                                    </asp:DropDownList>
									<br />
								</div>
							</asp:Panel>
						</asp:Panel>
                    </div>

                    <div class="clearfix editorfooter">
						<div class="fl">
							<asp:Button ID="btnItemPrev" runat="server" Text="Prev" EnableViewState="False" OnClick="btnItemPrev_Click" />
							&nbsp;
							<asp:Button ID="btnItemNext" runat="server" Text="Next" EnableViewState="False" OnClick="btnItemNext_Click" />
							&nbsp;
												<asp:Label ID="lblItemPageNumber" runat="server" Text="X of Y" CssClass="labelPagerText" />
						</div>

						<div class="fr">
							<asp:Button ID="btnOK" runat="server" Text="OK" OnClick="btnOK_Click" />
							&nbsp;
							<asp:Button ID="btnCancelEdit" runat="server" Text="Cancel" OnClick="btnCancelEdit_Click" OnClientClick="return confirm('Continue without saving?');" />
						</div>
					</div>
                </div>
            </div>
        </div>            
    </asp:Panel>

    <asp:Panel ID="pnlAddPricePopupContainer" runat="server" Visible="false">
	<cc1:ModalPopupExtender ID="mpeAddPrice" runat="server" PopupControlID="pnlAddPrice"
		BackgroundCssClass="modalBackground" OkControlID="btnAddPriceOk" CancelControlID="btnAddPriceCancel"
		Drag="true" PopupDragHandleControlID="trAddPriceTitle" TargetControlID="btnAddBlankPrice">
	</cc1:ModalPopupExtender>

	<div style="display: none">
		<asp:Button ID="btnAddBlankPrice" runat="server" />
	</div>

	<asp:Panel ID="pnlAddPrice" runat="server" Style="display: none">
		<div class="editorContainer">
			<div class="editorTitle" id="trAddPriceTitle">
				<asp:Label ID="lblAddPriceLevel" runat="server" Text="Add Price Level" CssClass="editorTitleText"></asp:Label>
			</div>

			<div class="editor">
                <div id="divAddNewPriceLevel" runat="server" visible="false">
					<asp:Label ID="lblAddNewPriceLevel" runat="server" Text="Add New Price Level:" CssClass="labelText"></asp:Label>
				&nbsp;
                    <asp:TextBox ID="txtNewPriceLevel" Width="200px" runat="server" CssClass="dataText" AutoPostBack="False" MaxLength="15"/>
                    <asp:Button ID="btnAddNewPriceLevel" runat="server" OnClientClick="addNewPriceLevel();return false;" CssClass="rlLinkNormal" Text="Add"/>
                    <br />
                    <asp:Label ID="lblNewPriceLevelLength" runat="server" Text="Maximum 15 characters." CssClass="labelText"></asp:Label>
                    <br />
                    <asp:Label ID="lblNewPriceLevelRule" runat="server" Text="No special characters, only letters, numbers, or dashes are allowed" CssClass="labelText"></asp:Label>
                    &nbsp;
                    <br /><br />
                    <asp:Label ID="lblCurrentPriceLevels" runat="server" Text="Price levels not on current item:" CssClass="labelText"></asp:Label>
                </div>
                <telerik:RadGrid ID="dgAvailablePriceLevels" runat="server" AllowPaging="false" Width="360" OnItemCreated="dgAvailablePriceLevels_ItemCreated" CssClass="itemEditRad">
			        <ClientSettings>
				        <Scrolling AllowScroll="true" SaveScrollPosition="true"  UseStaticHeaders="true" ScrollHeight="250px" />
                        <ClientEvents OnCommand="function(){}" OnRowDataBound="OnRowDataBound" />
			        </ClientSettings>
                    <MasterTableView NoMasterRecordsText="No price levels defined" DataKeyNames="PriceLevel">
				        <Columns>
                            <telerik:GridCheckBoxColumn UniqueName="chkInclude" HeaderText="Include" DataField="IncludedOnItem" AllowSorting="false"  >
                            </telerik:GridCheckBoxColumn>
                            <telerik:GridBoundColumn UniqueName="PriceLevelName" DataField="PriceLevel" HeaderText="Price Level" SortExpression="">
						        <ItemStyle HorizontalAlign="Left"  />
						        <HeaderStyle HorizontalAlign="Left" />
					        </telerik:GridBoundColumn>
				        </Columns>
			        </MasterTableView>
		        </telerik:RadGrid>
			</div>

			<div class="editorfooter clearfix">
				<div class="fr">
					<asp:Button ID="btnAddPriceOk" UseSubmitBehavior="False" runat="server" Text="OK" OnClick="btnAddPriceOk_Click" />
					&nbsp;
					<asp:Button ID="btnAddPriceCancel" runat="server" Text="Cancel" />
				</div>
			</div>
		</div>
	</asp:Panel>
</asp:Panel>

</asp:Content>
<asp:Content ID="Content1" runat="server" contentplaceholderid="head">
    <style type="text/css">
		.dataTextNumber {}
        .auto-style1 {
            height: 25px;
        }
	</style>
</asp:Content>

