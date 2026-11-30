<%@ Page Title="Receive Inventory" Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true"
    CodeBehind="ReceiveInventory.aspx.cs" Inherits="NEXTEP.Gateway.Web.InventoryManagement.ReceiveInventory" %>
<%@ Register Src="../../WebControls/InventoryClassPrompt.ascx" TagName="InventoryClassPrompt" TagPrefix="uc1" %>
<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
	<asp:Panel ID="pnlHeader" runat="server" Visible="true">
		<div class="pageToolbar">

            <asp:Panel ID="pnlDate" runat="server" Visible ="false">
                <!-- removing this because it is confusing. This doesn't actually change the received date
                    instead this just change the invoice received date which doesn't affect inventory -->
			    <label class="labelText">
				    Date Received:
			    </label>
			    <asp:TextBox ID="txtStartDate" runat="server" CssClass="dataText" Width="65px" AutoPostBack="false"></asp:TextBox>
			    <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/Images/calendar.jpg" /><ajaxToolkit:CalendarExtender
				    ID="ceStartDate" runat="server" Format="MM/dd/yyyy" PopupButtonID="imgStartDate"
				    TargetControlID="txtStartDate" ViewStateMode="Enabled" />
            </asp:Panel>

			<table width="100%">
				<tr>
					
					<td>
						<label class="labelText">
							Invoice Number:
						</label>
						<asp:TextBox ID="txtInvoiceNumber" runat="server" CssClass="dataText" Width="130px"
							AutoPostBack="false" MaxLength="64" Enabled='<%# !IsReadOnly %>'></asp:TextBox>
					</td>
					<td>
						<label class="labelText">
							Sales Tax:
						</label>
						<telerik:RadNumericTextBox ID="txtSalesTax" runat="server" Enabled='<%# !IsReadOnly %>'
							Text='<%# Eval("Cost") %>' Width="100px" MaxLength="10" AutoPostBack="false" CausesValidation="false"
							EnableEmbeddedSkins="false" Skin="NEXTEP" Type="Currency" ClientEvents-OnValueChanged="taxChanged" />
					</td>
					<td>
						<label class="labelText">
							Total Cost:
						</label>
						<asp:Label ID="lblTotalCost" runat="server" CssClass="dataText">$0.00</asp:Label>
					</td>
				</tr>
                <tr id="rowEditInfo" runat="server" >
                    <td colspan="3">
                        <asp:Label ID="Label2" runat="server" CssClass="dataText">Originally Received On: </asp:Label>
                        <asp:Label ID="lblOriginalReceiveDate" runat="server" CssClass="dataText"></asp:Label>
                        <br />
                        <br />
                        <asp:Label ID="lblWarning" runat="server" CssClass="dataText">
							  Click on the rows below to edit the received amounts. 
                            Received inventory values cannot be changed if there has been any activity against the inventory class (such as another receive or a reconcile) since the date of this receive.
						</asp:Label>
					</td>
                </tr>
				<tr>
					<td colspan="3">&nbsp;
					</td>
				</tr>
				<tr id="trPurchaseOrders" runat="server">
					<td colspan="3">
						<asp:CheckBox ID="chkReceiveViaPurchaseOrder" Text="Link to Purchase Order" CssClass="labelText"
							runat="server" ClientIDMode="Static" onclick="EnablePurchaseOrderControls()" />
					</td>
				</tr>
				<tr id="trPurchaseOrderChoices" clientidmode="Static" runat="server">
					<td colspan="3">
						<asp:Label ID="lblPurchaseOrder" runat="server" Text="Purchase Order:" CssClass="labelText"></asp:Label>
						<asp:DropDownList ID="ddlPurchaseOrders" runat="server" DataTextField="PurchaseOrderNumber"
							DataValueField="PurchaseOrderId" ClientIDMode="Static">
						</asp:DropDownList>
						<asp:DropDownList ID="ddlPurchaseOrdersEmpty" ClientIDMode="Static" runat="server">
						</asp:DropDownList>
						<asp:Button ID="btnReceivePurchaseOrder" runat="server" OnClick="btnReceivePurchaseOrder_Click"
							Text="Populate" ClientIDMode="Static" />
					</td>
				</tr>
			</table>
		</div>
	</asp:Panel>
	
	<asp:Panel ID="pnlList" runat="server" Visible="true">
		<telerik:RadGrid ID="dgRI" runat="server" PageSize="1000" AutoGenerateColumns="False"
			AllowSorting="false" AllowPaging="false" CaptionAlign="Top" DataKeyNames="InventoryClassId" EmptyDataText="No Receive Inventory Added"
			BorderStyle="None" Width="100%" Height="300px" GridLines="Horizontal" OnItemCommand="dgRI_ItemCommand">
			<ClientSettings>
				<Scrolling AllowScroll="true" UseStaticHeaders="true" />
				<ClientEvents OnRowClick="rowClick" OnRowCreated="rowCreated" OnRowDataBound="rowDataBound" />
			</ClientSettings>
			<MasterTableView Width="100%">
				<Columns>

					<telerik:GridBoundColumn DataField="Name" HeaderText="Inventory Class">
						<ItemStyle HorizontalAlign="Left" CssClass="Name" />
						<HeaderStyle HorizontalAlign="Left" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="ProductId" HeaderText="ID / Barcode">
						<ItemStyle HorizontalAlign="Left" Width="120px" CssClass="ProductId" />
						<HeaderStyle HorizontalAlign="Left" Width="120px" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="ReceiveQuantity" DataFormatString="{0:n2}" HeaderText="Quantity">
						<ItemStyle HorizontalAlign="Right" Width="120px" CssClass="ReceiveQuantity" />
						<HeaderStyle HorizontalAlign="Right" Width="120px" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="Units" HeaderText="Units">
						<ItemStyle HorizontalAlign="Left" Width="80px" CssClass="Units" />
						<HeaderStyle HorizontalAlign="Left" Width="80px" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="Cost" DataFormatString="{0:c}" HeaderText="Per Unit Cost">
						<ItemStyle HorizontalAlign="Right" Width="80px" CssClass="Cost" />
						<HeaderStyle HorizontalAlign="Right" Width="80px" />
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="CostForClassId" DataFormatString="{0:c}" HeaderText="Cost">
						<ItemStyle HorizontalAlign="Right" Width="80px" CssClass="CostForClassId" />
						<HeaderStyle HorizontalAlign="Right" Width="80px" />
					</telerik:GridBoundColumn>
                    
                   
				</Columns>
			</MasterTableView>
		</telerik:RadGrid>


		<table   width="100%" runat="server" id="addInventoryRecords"
			visible="true">
			<tr>
				<td align="left" style="padding-left: 8px; padding-top: 10px">
					<table>
						<tr>
							<td>
								<label class="labelText">
									Inventory Class</label>
							</td>
							<td align="right">
								<label class="labelText">
									Quantity</label>
							</td>
							<td align="right">
								<label class="labelText">
									Per Unit Cost</label>
							</td>
							<td></td>
						</tr>
						<tr>
							<td id="icptd">
								<asp:UpdatePanel ID="ICPUpdatePanel" runat="server">
									<ContentTemplate>
										<uc1:InventoryClassPrompt ID="icp" runat="server" OnClientSelectedIndexChanged="OnClientSelectedIndexChanged" AutoPostBack="False" OnError="OnInventoryPromptError"></uc1:InventoryClassPrompt>
									</ContentTemplate>
									<Triggers>
										<asp:AsyncPostBackTrigger ControlID="icp" />
									</Triggers>
								</asp:UpdatePanel>
							</td>
							<td style="padding-left: 10px">
								<telerik:RadNumericTextBox ID="txtReceiveQuantity" runat="server" Value="0" Type="Number"
									NumberFormat-DecimalDigits="2" NumberFormat-KeepTrailingZerosOnFocus="false"
									MaxLength="8" MinValue="0" Enabled='<%# !IsReadOnly %>' EnableEmbeddedSkins="false"
									Skin="NEXTEP" Width="50px" />
							</td>
							<td style="padding-left: 10px">
								<telerik:RadNumericTextBox ID="txtReceiveCost" MaxLength="10" runat="server" Value="0"
									Type="Currency" Enabled='<%# !IsReadOnly %>' EnableEmbeddedSkins="false" Skin="NEXTEP"
									Width="75px" />
							</td>
							<td style="padding-left: 10px">
								<button id="btnAddReceiveInventory" class="normalButton">Add</button>
							</td>
						</tr>
					</table>
				</td>
			</tr>
		</table>
	</asp:Panel>

	<asp:Panel ID="pnlStep2" runat="server" Visible="false" Width="100%">
		<table style="text-align: center; width: 100%; padding: 5px 0 5px 0" 
			>
			<tr>
				<td class="pageToolbar" style="height: 27px">
					<asp:Label ID="lblInfo" runat="server" CssClass="toolbarText" Text="Review the purchase order differences below. Click 'OK' to receive inventory, or click 'Back' to revise." />
				</td>
			</tr>
		</table>
		<telerik:RadGrid ID="rgConfirm" OnNeedDataSource="rgConfirm_NeedDataSource" runat="server"
			Width="100%" AllowPaging="false" GroupingEnabled="true" AllowSorting="false"
			AllowFilteringByColumn="false" ShowGroupPanel="false" OnItemCreated="rgConfirm_ItemCreated">
			<GroupingSettings ShowUnGroupButton="false" />
			<GroupPanel>
			</GroupPanel>
			<ClientSettings>
				<Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
				<ClientEvents OnGridCreated="SetGridSize" />
			</ClientSettings>
			<MasterTableView CommandItemDisplay="None" AutoGenerateColumns="false" BorderStyle="None" NoMasterRecordsText="No differences found.">
				<Columns>
					<telerik:GridBoundColumn DataField="InventoryClassId" ReadOnly="true" Visible="false">
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="InventoryLocationId" ReadOnly="true" Visible="false">
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="Name" ReadOnly="true" Visible="true" HeaderText="Inventory Class" HeaderStyle-Width="140px"
						HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left">
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="ProductId" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="65px"
						HeaderStyle-Width="65px" HeaderText="ID/Barcode" UniqueName="ProductId" />

					<telerik:GridBoundColumn DataField="PurchaseOrderQuantity" ItemStyle-HorizontalAlign="Right"
						DataFormatString="{0:#,###,###.00}" ItemStyle-Width="70px" HeaderStyle-Width="70px"
						HeaderText="Purchase Order Quantity" UniqueName="PurchaseOrderQuantity" HeaderStyle-HorizontalAlign="Right">
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="ReceiveQuantity" ItemStyle-HorizontalAlign="Right"
						DataFormatString="{0:#,###,###.00}" ItemStyle-Width="90px" HeaderStyle-Width="90px"
						HeaderText="Receive Quantity" UniqueName="ReceiveQuantity" HeaderStyle-HorizontalAlign="Right">
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="PurchaseOrderCost" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:$#,###,###.00}"
						ItemStyle-Width="90px" HeaderStyle-Width="90px" HeaderText="Purchase Order Cost" UniqueName="PurchaseOrderCost"
						HeaderStyle-HorizontalAlign="Right">
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="Cost" ItemStyle-HorizontalAlign="Right" DataFormatString="{0:$#,###,###.00}"
						ItemStyle-Width="90px" HeaderStyle-Width="90px" HeaderText="Receive Cost" UniqueName="Cost"
						HeaderStyle-HorizontalAlign="Right">
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="QuantityDifference" ItemStyle-HorizontalAlign="Right"
						DataFormatString="{0:#,###,###.00}" ItemStyle-Width="90px" HeaderStyle-Width="90px"
						HeaderText="Quantity Difference" UniqueName="QuantityDifference" HeaderStyle-HorizontalAlign="Right">
					</telerik:GridBoundColumn>

					<telerik:GridBoundColumn DataField="CostDifference" ItemStyle-HorizontalAlign="Right"
						DataFormatString="{0:$#,###,###.00}" ItemStyle-Width="90px" HeaderStyle-Width="90px"
						HeaderText="Cost Difference" UniqueName="CostDifference" HeaderStyle-HorizontalAlign="Right">
					</telerik:GridBoundColumn>
				</Columns>
			</MasterTableView>
		</telerik:RadGrid>
	</asp:Panel>
	
	<div style="float: right; padding-right: 10px">
		<asp:Button ID="btnNext" runat="server" CausesValidation="false" Text="Next" OnClick="btnNext_Click"
			Visible="false" ClientIDMode="Static" />
		<asp:Button ID="btnBack" runat="server" CausesValidation="false" Text="Back" OnClick="btnBack_Click"
			Visible="false" ClientIDMode="Static" />
		<asp:Button ID="btnOK" runat="server" CausesValidation="false" Text="OK" OnClick="btnOK_Click"
			ClientIDMode="Static" UseSubmitBehavior="false" OnClientClick="okButtonClicked();" />
		<asp:Button ID="btnCancel" runat="server" CausesValidation="false" Text="Cancel"
			OnClick="btnCancel_Click" ClientIDMode="Static" />
	</div>

	<script type="text/javascript">
		function rowCreated(grid, row) {
			var rowItem = row.get_item();


			var classcost = rowItem.get_cell('CostForClassId');
			var quant = rowItem.get_cell('ReceiveQuantity');
			var cost = rowItem.get_cell('Cost');
			
			if (classcost !== null) {
				classcost.className = 'CostForClassId';
				classcost.id = 'CostForClassId_' + row.get_itemIndexHierarchical();

             
			}

			if (quant !== null) {
				quant.className = 'ReceiveQuantity';
				quant.id = 'ReceiveQuantity_' + row.get_itemIndexHierarchical();
			}

			if (cost !== null) {
				cost.className = 'Cost';
				cost.id = 'CostId_' + row.get_itemIndexHierarchical();
			}

		}

		function promptDelete(sender)
		{
		    if (confirm("Are you sure you want to remove this receive?")) {

		        var ReceiveQuantity = $find("<%= txtReceiveQuantity.ClientID %>");
		        var ReceiveCost = $find("<%= txtReceiveCost.ClientID %>");
        	
		        PageMethods.RemoveItem(sender.id, function (data) {
		            if (data) {
		                var grid = $find("<%= dgRI.ClientID %>");

		                grid.get_masterTableView().set_dataSource(data);
		                grid.get_masterTableView().dataBind();

		                PageMethods.GetRunningTotalCostJSON(function (data) {
		                    $("#<%= lblTotalCost.ClientID %>")[0].innerText = data;
		                    ReceiveQuantity.set_value(0);
		                    clearTimeout(self.addbtntimer);
		                    $('#btnAddReceiveInventory').removeAttr('disabled');
		                });
		            } else {
		                ReceiveQuantity.set_value(0);
		                RefreshTheDataSource();
		            }
		        }
		       ,
		        function (e) {
		            ReceiveQuantity.set_value(0);
		            window.console && console.log(e.get_message());
		            RefreshTheDataSource();
		        });
		    }

		    return false;
		}

		function rowDataBound(sender, args) {
			var rowItem = args.get_item();
			var rowElem = $(rowItem.get_element());
			rowElem.addClass('NewRow');

			//args.get_item().findElement("imgRemove").innerHTML = args.get_item()._dataItem.Name + " From Client";

		}

		var oldClassCostHtml = "";
		var oldClassCost = null;

		function rowClick(grid, row) {

		    var allowEdit = Boolean.parse('<%= AllowEdit %>');
		    var recId = '<%= ReceivedInventoryId %>';
		    if (allowEdit === true) {

    			var oldQuantEditor = $('input.quantEdit');
    			if (oldQuantEditor.length !== 0) {
    				oldQuantEditor.parent().html(Number(oldQuantEditor.val()).toFixed(2));
    			}

    			var oldCostEditor = $('input.costEdit');
    			if (oldCostEditor.length !== 0) {
    				oldCostEditor.parent().html('$' + Number(oldCostEditor.val().replace('$', '')).toFixed(2));
    			}

    			if (oldClassCost != null)
    			{
    			    oldClassCost.innerHTML = oldClassCostHtml;
    			}

    			var rowItem = row.get_item();
    			var rowElem = $(rowItem.get_element());
    			var quant = rowElem.children('.ReceiveQuantity')[0];
    			var cost = rowElem.children('.Cost')[0];
    			var classcost = rowElem.children('.CostForClassId')[0];

    			if (classcost !== null) {
    			    oldClassCostHtml = classcost.innerHTML;
    			    oldClassCost = classcost;

    			    if (recId.length === 0) {
    			        classcost.innerHTML = classcost.innerHTML + '&nbsp;' +
                         '<input name="remove" id="remove_' + row.get_itemIndexHierarchical() + '" style="border-width: 0px;" onclick="return promptDelete(this)" type="image" alt="Delete" src="../../Images/delete.png">';
    			    }
    			}

    			if (quant !== null && quant.childElementCount === 0) {
    				quant.innerHTML = '<input type="text" style="width: 100%;" class="dataTextNumber quantEdit" onchange="valChanged(this, ' + row.get_itemIndexHierarchical() + ' , 1)" onkeypress="return DecimalOnly(event);" value="' + quant.innerHTML + '" />';
    				quant.children[0].focus();
    			}

    			if (cost !== null && cost.childElementCount === 0) {
    				cost.innerHTML = '<input type="text" style="width: 100%;" class="dataTextNumber costEdit" onchange="valChanged(this, ' + row.get_itemIndexHierarchical() + ' , 2)" onkeypress="return DecimalOnly(event);" value="' + cost.innerHTML + '" />';
    			}

    		}

    	}

    	function taxChanged(sender, eventargs) {
    		var tax = sender;

    		PageMethods.SalesTaxChanged(tax.get_value(), function (data) {
    			$("#<%= lblTotalCost.ClientID %>")[0].innerText = data;
    		});
    	}

		$(document).ready(function () {

    		$('#btnAddReceiveInventory').click(function (e) {
    			e.preventDefault();
    			var self = this;
    			$('#btnAddReceiveInventory').attr('disabled', 'disabled');

    			self.addbtntimer = setTimeout(function () {
    				$('#btnAddReceiveInventory').removeAttr('disabled');
    			}, 10000);

    			var ReceiveQuantity = $find("<%= txtReceiveQuantity.ClientID %>");
        		var ReceiveCost = $find("<%= txtReceiveCost.ClientID %>");
        		var ICP = $find("ctl00_cph_icp_cmbInventory");

        		$("#icptd input[type='text']").focus();

        		PageMethods.AddItem(ICP.get_value(), ReceiveQuantity.get_value(), ReceiveCost.get_value(), function (data) {
        			if (data) {
        				var grid = $find("<%= dgRI.ClientID %>");

        				grid.get_masterTableView().set_dataSource(data);
        				grid.get_masterTableView().dataBind();

        				PageMethods.GetRunningTotalCostJSON(function (data) {
        					$("#<%= lblTotalCost.ClientID %>")[0].innerText = data;
        					ReceiveQuantity.set_value(0);
        					clearTimeout(self.addbtntimer);
        					$('#btnAddReceiveInventory').removeAttr('disabled');
        				});
        			} else {
        				ReceiveQuantity.set_value(0);
        				RefreshTheDataSource();
        			}
        		},
				function (e) {
					ReceiveQuantity.set_value(0);
					window.console && console.log(e.get_message());
					RefreshTheDataSource();
				});
			});

    		EnablePurchaseOrderControls();

    		setInterval(function () {
    			$.ajax({
    				type: "POST",
    				url: "ReceiveInventory.aspx/Heartbeat",
    				contentType: "application/json; charset=utf-8",
    				dataType: "json"
    			});
    		}, 60000);

		});

		function RefreshTheDataSource() {
			var ReceiveQuantity = $find("<%= txtReceiveQuantity.ClientID %>");
			PageMethods.RefreshGrid(function (data) {
				if (data) {
					//success
					var grid = $find("<%= dgRI.ClientID %>");
					var masterTableView = grid.get_masterTableView();
					masterTableView.set_dataSource(data);
					masterTableView.dataBind();
				} else {
					alert('Error: data returned from server is null');
				}
				ReceiveQuantity.set_value(0);

			}, function (e) {
				//error
				ReceiveQuantity.set_value(0);
				window.console && console.log(e.get_message());
				alert('Error: ' + e.get_message());
			});
		}

		function valChanged(txt, rowNumber, method) {

			try {
				var costLbl = "";

				if (method == 1) {
					method = "QtyChanged";
				} else {
					method = "CostChanged";
				}

				costLbl = 'CostForClassId_' + rowNumber;

				//ctl00_cph_dgRI_ctl02_dglblCost
				$.ajax({
					url: "ReceiveInventory.aspx/" + method,
					data: "{'val':'" + txt.value + "','row':'" + rowNumber + "'}",
					type: "POST",
					contentType: "application/json", // posting JSON content      
					dataType: "json",  // type of data is JSON
					timeout: 10000,
					success: function (result) {
						var res = result.d;
						$("#<%= lblTotalCost.ClientID %>")[0].innerText = res.TotalCostString;
					    $("#" + costLbl)[0].innerText = res.ItemCostString;
					    oldClassCostHtml = $("#" + costLbl)[0].innerHTML;

					    var recId = '<%= ReceivedInventoryId %>';
					    if (recId.length === 0) {
					        $("#" + costLbl)[0].innerHTML = $("#" + costLbl)[0].innerHTML + '&nbsp;' +
                             '<input name="remove" id="remove_' + rowNumber + '" style="border-width: 0px;" onclick="return promptDelete(this)" type="image" alt="Delete" src="../../Images/delete.png">';
					    }

					},
					error: function (xhr, status) {
						//alert(status + " - " + xhr.responseText);
						window.console && console.log(status + " - " + xhr.responseText);
					}
				});

			} catch (e) {
				//alert(e.Message);
				window.console && console.log(e.Message);
			}

			return true;
		}

		//fired as inventory classes are selected, prepop the amount.
		function OnClientSelectedIndexChanged(sender, eventArgs) {
			try {
				var item = eventArgs.get_item();
				var amountBox = $find("<%= txtReceiveCost.ClientID %>");
				amountBox.disable();
				PageMethods.GetInventoryCost(item.get_value(), onSuccess);
			} catch (e) {
				window.console && console.log(e.Message);
			}
		}

		function onSuccess(resp) {
			try {
				var amountBox = $find("<%= txtReceiveCost.ClientID %>");
				amountBox.set_value(Number(resp));
				amountBox.enable();

				$find("<%= txtReceiveQuantity.ClientID %>").focus();

			} catch (e) {
				window.console && console.log(e.Message);
			}
		}


		//rebind due to update panel replacing controls
		var prm = Sys.WebForms.PageRequestManager.getInstance();
		prm.add_endRequest(function () {
			EnablePurchaseOrderControls();
		});

		function EnablePurchaseOrderControls() {

			if ($('#trPurchaseOrderChoices').attr('disabled') !== 'disabled') {

				if ($("#chkReceiveViaPurchaseOrder").is(":checked")) {
					//Enable
					$("#ddlPurchaseOrders").removeAttr("disabled");
					$("#btnReceivePurchaseOrder").removeAttr("disabled");
					$("#ddlPurchaseOrdersEmpty").hide();
					$("#ddlPurchaseOrders").show();
					if ($('#chkReceiveViaPurchaseOrder').is(':disabled')) {
						$("#btnOK").show();
					}
					else {
						$("#btnOK").hide();
					}

					PageMethods.TiedToPO("true");
				} else {
					//Disable
					$("#ddlPurchaseOrders").attr("disabled", "true");
					$("#ddlPurchaseOrdersEmpty").show();
					$("#ddlPurchaseOrders").hide();
					$("#ddlPurchaseOrdersEmpty").attr("disabled", "true");
					$("#btnReceivePurchaseOrder").attr("disabled", "true");
					//Set mode to normal, hide next, show ok.
					$("#btnNext").hide(); //button may not be shown yet
					$("#btnOK").show();

					PageMethods.TiedToPO("false");
				}
			} else {
				$("#ddlPurchaseOrdersEmpty").hide();
				$("#ddlPurchaseOrders").show();
			}
		}

		function SetButtons(show) {
			if (show) {
				$("#btnOK").show();
			}
			else {
				$("#btnOK").hide();
			}
		}

		function okButtonClicked() {
			$("#btnOK").attr('disabled', 'disabled');
			$("#btnCancel").attr('disabled', 'disabled');
			ShowLoading('Receiving Inventory...');
		}

		_resizeGrid = '<%= rgConfirm.ClientID %>';
		_resizeGridOffset = 240;

	</script>
</asp:Content>
