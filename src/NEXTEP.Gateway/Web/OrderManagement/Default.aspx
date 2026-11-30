<%@ Page Language="C#" MasterPageFile="~/MynextepPage.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="NEXTEP.Gateway.Web.OrderManagement.Default" Title="OrderHistory" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="ajaxToolkit" %>
<%@ Register Src="../../WebControls/LocationSupportLevel.ascx" TagName="LocationSupportLevel" TagPrefix="uc1" %>
<%@ Register Assembly="System.Web.Extensions, Version=1.0.61025.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"Namespace="System.Web.UI" TagPrefix="asp" %>
<%@ Register TagPrefix="telerik" Namespace="Telerik.Web.UI" Assembly="Telerik.Web.UI" %>

<asp:Content ID="Script" ContentPlaceHolderID="head" runat="server">
<style>
    .progress {
        float: right !important;
        height: 15px;
    }
</style>
<script type="text/javascript" language="javascript">
    function pageLoad() {
        swapSearch(parseInt($('#<%= SearchMode.ClientID %>')[0].value));
    }

    _resizeGrid = '<%= grdOrders.ClientID %>';
    _resizeGridOffset = 50;

    _ph_offset = 45;

    var OrderIndex = 0;


    function DownloadScript() {
        __doPostBack();
        //alert('download export');
    }
    function LoadConfirmVoid(oi){
        var res = confirm('Are you sure you want to void this order? An email confirmation will be sent when the void completes.');
        var url = "";
        var locationGuid = '<%= LocationId %>';
        var orderNumberVal =$("#<%=hiddenOrderNum.ClientID %>").val()
        var postData = JSON.stringify({ locationGuid: locationGuid, orderNumberVal: orderNumberVal, companyId: '<%= CurrentCompany.CompanyId %>', orderId: oi.attributes.orderid.value })
        if (res) {
            $.ajax({
                type: "POST",
                url: 'Default.aspx/RemoteVoidOrder',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                data: postData,
                success: function (data) {
                    console.log(data.d);
                },
                error: function (jqXHR, textStatus, errorThrown) {
                  console.log(jqXHR, textStatus, errorThrown);
                }
            });
        }
 
    }
    function HandleScrolling(e) {
        var grid = $find("<%=grdOrders.ClientID %>");

        var scrollArea = document.getElementById("<%= grdOrders.ClientID %>" + "_GridData");

        if (IsScrolledToBottom(scrollArea)) {

            var currentlyDisplayedRecords = grid.get_masterTableView().get_pageSize() * (grid.get_masterTableView().get_currentPageIndex() + 1);
            var totalRecords = parseInt($("#<%= TotalItems.ClientID %>").val());

            if (currentlyDisplayedRecords < totalRecords) {
                $('#<%=OrdersIncreasePageSize.ClientID%>').click();
            }
        }
    }

    //this method calculates whether you have reached the bottom when dragging the vertical grid scroll
    function IsScrolledToBottom(scrollArea) {
        var currentPosition = scrollArea.scrollTop + scrollArea.clientHeight;
        if ((scrollArea.scrollHeight - currentPosition) < 100) {
            return true;
        }
        return false;
    }
      function getSelectedRow(lnk, rowNumber) {
        $("#<%=btnVoidOrder.ClientID %>").hide()
        var grid = $find("<%= grdOrders.ClientID %>");
        if (grid) {
            var row;
            var rowIndex;
            if (lnk != null) {
                row = lnk.parentNode.parentNode;
                rowIndex = row.rowIndex - 1;
            }
            else {
                rowIndex = rowNumber;
                row = $("#<%= grdOrders.ClientID %>_ctl00__" + rowIndex)[0];
            }

            OrderIndex = rowIndex;
            var MasterTable = grid.get_masterTableView();
            var data = MasterTable.get_dataItems();
            var rows = data[rowIndex];

            var orderId = MasterTable.getCellByColumnUniqueName(rows, "OrderId").innerText;

            var isNewAddedOrder = MasterTable.getCellByColumnUniqueName(rows, "IsNewAddedOrder").innerText;
            var headerOrderNumber = $("#headerOrderNumber");
            if (isNewAddedOrder.toLowerCase() == "true") {
                headerOrderNumber[0].innerText = "Voided Order #: ";
            }
            else {
                headerOrderNumber[0].innerText = "Order #: ";
            }

            var locationOrderId = $("#<%= lblLocationOrderId.ClientID %>");
            locationOrderId[0].innerText = MasterTable.getCellByColumnUniqueName(rows, "LocationOrderId").innerText;                      
            var orderNumber = $("#<%= lblOrderNumber.ClientID %>");
            orderNumber[0].innerText = MasterTable.getCellByColumnUniqueName(rows, "OrderNumber").innerText;
            var orderDate = $("#<%= lblOrderDate.ClientID %>");
            orderDate[0].innerText = MasterTable.getCellByColumnUniqueName(rows, "OrderDate").innerText;
            var orderStatus = $("#<%= lblOrderStatus.ClientID %>");
            orderStatus[0].innerText = MasterTable.getCellByColumnUniqueName(rows, "OrderStatus").innerText;
            var paymentType = $("#<%= lblPaymentType.ClientID %>");
            paymentType[0].innerText = MasterTable.getCellByColumnUniqueName(rows, "PaymentType").innerText;
            var orderTotal = $("#<%= lblTotal.ClientID %>");
            orderTotal[0].innerText = MasterTable.getCellByColumnUniqueName(rows, "OrderTotal").innerText;
            var pnlDetails = $("#<%= pnlDetails.ClientID %>");
            var pnlOrders = $("#<%= pnlOrders.ClientID %>")
            getReceiptsAndSignature('<%= CurrentCompany.CompanyId %>', orderId);
            $(".signature").each(function () {
                $(this).hide();
            });
           orderNumberVal = MasterTable.getCellByColumnUniqueName(rows, "OrderNumberFull").innerText
        
            $("#<%= hiddenOrderNum.ClientID %>").val(orderNumberVal);
            $(".sig-order-" + orderNumberVal).each(function () {
                $(this).show();
            });

            canOrderBeRemoteVoided(orderId, orderDate[0].innerText, paymentType[0].innerText, '<%= CurrentCompany.CompanyId %>');

            pnlDetails.show();
            pnlOrders.hide();
            $("#btnNext").prop('disabled', ((OrderIndex + 1) == parseInt($("#ctl00_cph_DisplayedItems")[0].value)));
            $("#btnPrev").prop('disabled', (OrderIndex == 0));
        }
        return false;
    }

    function canOrderBeRemoteVoided(orderId, orderDate, paymentType, companyId) {
        var checkVoidRequirements = JSON.stringify({ orderId: orderId, orderDate: orderDate, paymentType: paymentType, companyId: companyId });
        $.ajax({
            type: "POST",
            url: 'Default.aspx/CanOrderBeRemoteVoided',
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            data: checkVoidRequirements,
            success: function (data) {
                if (data.d) {
                    $("#<%=btnVoidOrder.ClientID %>").show().attr("orderId", orderId);
                }
            },
            error: function (jqXHR, textStatus, errorThrown) {
                console.log("canOrderBeRemoteVoided(): Threw an error.");
            }
        });
    }

 
    function hideDetails() {
        var pnlDetails = $("#<%= pnlDetails.ClientID %>");
        var pnlOrders = $("#<%= pnlOrders.ClientID %>");
        pnlDetails.hide();
        pnlOrders.show();
    }

    function swapReceipts(ddlReceiptType) {
        if (ddlReceiptType.value == "Kitchen") {
            $("#divKitchenReceiptText").show();
            $("#divCustomerReceiptText").hide();
        }
        else {
            $("#divKitchenReceiptText").hide();
            $("#divCustomerReceiptText").show();
        }
    }

    function swapSearch(SearchType) {
        if (SearchType == 0) {
            $("#<%= txtSearch.ClientID %>").hide();
            $("#<%= txtStartDate.ClientID %>").show();
            $("#<%= imgStartDate.ClientID %>").show();
            $("#<%= txtEndDate.ClientID %>").show();
            $("#<%= imgEndDate.ClientID %>").show();
            $("#<%= lblStartDate.ClientID %>").show();
            $("#<%= lblEndDate.ClientID %>").show();
            $("#<%= SearchMode.ClientID %>")[0].value="0";
        }
        else {
            $("#<%= txtSearch.ClientID %>").show();
            $("#<%= txtStartDate.ClientID %>").hide();
            $("#<%= imgStartDate.ClientID %>").hide();
            $("#<%= txtEndDate.ClientID %>").hide();
            $("#<%= imgEndDate.ClientID %>").hide();
            $("#<%= lblStartDate.ClientID %>").hide();
            $("#<%= lblEndDate.ClientID %>").hide();
            $("#<%= txtSearch.ClientID %>").focus();
            $("#<%= SearchMode.ClientID %>")[0].value="1";
            $("#btnNext").prop('disabled', true);
            $("#btnPrev").prop('disabled', true);
        }
    }

    function changeOrder(direction) {
        window.resetTimeOut();
        if (direction == "NEXT") {
            OrderIndex += 1
        }
        else {
            OrderIndex -= 1
        }

        getSelectedRow(null, OrderIndex);
    }

    function getReceiptsAndSignature(companyIdentifier, orderId) {
        var url = "";
        orderId = orderId.split("-").join("");
        companyIdentifier = companyIdentifier.split("-").join("");
        var postData = JSON.stringify({ companyIdentifier: companyIdentifier, orderId: orderId })
        $.ajax({
            type: "POST",
            url: "Default.aspx/GetReceiptsAndSignatures",
            data: postData,
            contentType: "application/json; charset=utf-8",
            dataType: "json",
            success: function(response){
                var obj = JSON.parse(response.d);
                var kitchenReceiptText = obj.KitchenReceipt;
                var customerReceiptText = obj.CustomerReceipt;
                var signatures = obj.Signatures;
                $("#divKitchenReceiptText").html(kitchenReceiptText);
                $("#divCustomerReceiptText").html(customerReceiptText);
                $("#signatureSpace").empty();
                for(var i=0; i < signatures.length; i++)
                {
                    var sig = signatures[i];
                    var html = "";
                    html += "<table>";
                    html += "<tr><td>Card Type:</td><td>" + sig.CardType + "</td></tr>";
                    html += "<tr><td>Card Number:</td><td>" + sig.CardNumber + "</td></tr>";
                    html += "<tr><td>Amount:</td><td>" + sig.Amount + "</td></tr>";
                    html += "<tr><td colspan='2'>Signature:</td></tr>";
                    html += "<tr><td colspan='2'><img width='300px' src='data:image/jpeg;base64," + sig.Base64EncodedSignatureData + "' style='border: 1px solid #000000' /></td></tr>";
                    html += "</table>";
                    $("#signatureSpace").append(html);
                }
            }
        });
    }

    function printReceipt() {
        var grid = $find("<%= grdOrders.ClientID %>");
        if (grid) {
            var MasterTable = grid.get_masterTableView();
            var url;
            var orderId = MasterTable.get_dataItems()[OrderIndex].getDataKeyValue("OrderId");
            if ($("#<%=ReceiptTypeDropdown.ClientID %>")[0].value == "Customer") {
                url = "PrintReceipt.aspx?receipttype=customer&orderid=" + orderId;
            }
            else {
                url = "PrintReceipt.aspx?receipttype=kitchen&orderid=" + orderId;
            }
            window.open(url, 'Receipt', 'menubar=1,toolbar=0,status=0,directories=1');
        }
        return false;
    }
</script>
</asp:Content>

<asp:Content ID="Content1" ContentPlaceHolderID="cph" runat="server">
    <asp:UpdatePanel ID="updatepnlOrders" runat="server" UpdateMode="Conditional">
	    <ContentTemplate>
            <asp:Panel ID="pnlOrders" runat="server" style="display:inline">
                <table width="100%" class="pageToolbar" >
                <tr>
                    <td style="height:36px">
                        &nbsp;<asp:Label ID="lblOrderLookup" runat="server" Text="Lookup:" CssClass="toolbarText" />&nbsp;
                        <asp:DropDownList ID="ddlSearchBy" runat="server" AutoPostBack="false" CssClass="labelText" onchange="swapSearch(this.selectedIndex);">
                            <asp:ListItem Selected="True" Value="0">By Date</asp:ListItem>
                            <asp:ListItem Value="1">By Order ID</asp:ListItem>
                        </asp:DropDownList>
                        <asp:Label ID="lblStartDate" runat="server" Text="Start Date:" CssClass="toolbarText" /> &nbsp;
                        <asp:TextBox ID="txtStartDate" runat="server" CssClass="dataText" Width="70px"></asp:TextBox>
                        <asp:Image ID="imgStartDate" runat="server" ImageUrl="~/Images/calendar.jpg" /><ajaxToolkit:CalendarExtender ID="ceStartDate" runat="server" PopupButtonID="imgStartDate" TargetControlID="txtStartDate"/>
                        <asp:RequiredFieldValidator ID="validStartDate1" runat="server" ControlToValidate="txtStartDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" />
                        <asp:CompareValidator ID="validStartDate2" runat="server" ControlToValidate="txtStartDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" Operator="DataTypeCheck" Type="Date" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate1" runat="server" TargetControlID="validStartDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceStartDate2" runat="server" TargetControlID="validStartDate2" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                         <asp:Label ID="lblEndDate" runat="server" Text="End Date:" CssClass="toolbarText" /> &nbsp;

                        <asp:TextBox ID="txtEndDate" runat="server" CssClass="dataText" Width="70px"></asp:TextBox>
                        <asp:Image ID="imgEndDate" runat="server" ImageUrl="~/Images/calendar.jpg" />
                        <ajaxToolkit:CalendarExtender ID="ceEndDate" runat="server" PopupButtonID="imgEndDate" TargetControlID="txtEndDate"/>
                        <asp:RequiredFieldValidator ID="validEndDate1" runat="server" ControlToValidate="txtEndDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" />
                        <asp:CompareValidator ID="validEndDate2" runat="server" ControlToValidate="txtEndDate" Display="None" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy" Operator="DataTypeCheck" Type="Date" />
                        <asp:CompareValidator ID="validEndDate3" runat="server" ControlToCompare="txtStartDate" ControlToValidate="txtEndDate" Display="Dynamic" ErrorMessage="Please enter a valid date in the format:  mm/dd/yyyy that is greater than or equal to Start Date." Operator="GreaterThanEqual" Type="Date">*</asp:CompareValidator>

                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate1" runat="server" TargetControlID="validEndDate1" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate2" runat="server" TargetControlID="validEndDate2" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />
                        <ajaxToolkit:ValidatorCalloutExtender ID="vceEndDate3" runat="server" TargetControlID="validEndDate3" CloseImageUrl="~\Images\close.gif" WarningIconImageUrl="~\Images\warning.gif" />


                        <asp:TextBox ID="txtSearch" runat="server" CssClass="dataText" Width="59px" Style="display:none;"/>
                        <asp:Button id="btnSelect" runat="server" Text="Search"  OnClick="btnSelect_Click"></asp:Button>
                        <asp:Button ID="btnPrintGrid" runat="server" Text="Print" OnClick="btnPrintGrid_Click" />
                        <asp:Button ID="BtnRecreateSAFile" runat="server"  UseSubmitBehavior="false" Text="Recreate SA File" OnClick="BtnRecreateSAFile_Click" OnClientClick="ShowLoading('Recreating SA Files, Please wait', 0, this);"  />
                        <asp:UpdateProgress ID="OrdersProg" runat="server" AssociatedUpdatePanelID="updatepnlOrders" class="progress">
		                    <ProgressTemplate>
			                    <div style="text-align: center;">
				                    <img style="margin: auto;" src="../../Images/processingbar.gif" alt="" />
			                    </div>
		                    </ProgressTemplate>
	                    </asp:UpdateProgress>
                 </td>
                </tr>
            </table>
            <telerik:RadGrid ID="grdOrders" runat="server" OnNeedDataSource="grdOrders_NeedDataSource"  OnItemCommand="grdOrders_ItemCommand"
                PageSize="100" AllowMultiRowSelection ="true" AllowPaging="true" AllowCustomPaging="true" VirtualItemCount="50000"
                PagerStyle-ShowPagerText="false" OnPreRender="grdOrders_PreRender" >

                <ClientSettings AllowRowsDragDrop="true" Selecting-AllowRowSelect="true" >
                    <Scrolling AllowScroll="True" UseStaticHeaders="True" SaveScrollPosition="True" ScrollHeight="500px" />
                        <Selecting AllowRowSelect="true" EnableDragToSelectRows="true" />
                    <ClientEvents OnGridCreated="SetGridSize" OnScroll="HandleScrolling"/>
                </ClientSettings>

                <ExportSettings IgnorePaging="true" OpenInNewWindow="true" FileName="Orders List"  >
                    <Pdf PageHeight="8.5in" PageWidth="11in" PageTitle="Orders List" DefaultFontFamily="'Roboto'" Title="Orders List"
                        PageBottomMargin=".25in" PageTopMargin=".25in" PageLeftMargin=".25in" PageRightMargin=".25in"  />
                </ExportSettings>

                <MasterTableView AutoGenerateColumns="False" DataKeyNames="OrderId" TableLayout="Fixed" ClientDataKeyNames="OrderId"
                    NoMasterRecordsText="No Orders Found!" AllowSorting="true">
                    <Columns>
                        <telerik:GridClientSelectColumn UniqueName="selectOrder">
                            <HeaderStyle HorizontalAlign="Center" Width="70px" />
                            <ItemStyle HorizontalAlign="Center" Width="70px" />
                        </telerik:GridClientSelectColumn>

                        <telerik:GridBoundColumn DataField="IsVoid" Display="false">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="IsVoidOrder" Display="false">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="IsNewAddedOrder" Display="false">
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="LocationOrderId" Display="false">
                        </telerik:GridBoundColumn>

                        <telerik:GridTemplateColumn HeaderText="Order ID" UniqueName="OrderId" >
                            <ItemStyle Width="100px" HorizontalAlign="Center" VerticalAlign="Middle" />
                            <HeaderStyle Width="100px" HorizontalAlign="Center" />
                            <ItemTemplate>
                                <asp:LinkButton runat="server" ID="lnkOrderId" Text='<%# Eval("LocationOrderId") %>' CommandName="SelectOrder" CommandArgument='<%# Eval("OrderId") %>' OnClientClick='getSelectedRow(this); return false'  />
                            </ItemTemplate>
                        </telerik:GridTemplateColumn>

                        <telerik:GridBoundColumn DataField="OrderNumber" HeaderText="Order #" UniqueName="OrderNumber">
                            <HeaderStyle HorizontalAlign="Center" Width="70px" />
                            <ItemStyle HorizontalAlign="Center" Width="70px" />
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="OrderId" HeaderText="OrderId" UniqueName="OrderId" Display="false">
                            <HeaderStyle HorizontalAlign="Center" Width="70px" />
                            <ItemStyle HorizontalAlign="Center" Width="70px" />
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="OrderNumberFull" HeaderText="Order #" UniqueName="OrderNumberFull">
                            <HeaderStyle HorizontalAlign="Center" Width="70px" />
                            <ItemStyle HorizontalAlign="Center" Width="70px" />
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="FulfillmentDate"  HeaderText="Date"  DataFormatString="{0:MM/dd/yyyy hh:mm tt}" HtmlEncode="False" UniqueName="OrderDate">
                            <ItemStyle Width="160px" HorizontalAlign="Left" />
                            <HeaderStyle Width="160px" HorizontalAlign="Left" />
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="Total" HeaderText="Total" SortExpression="Total" DataFormatString="{0:C}" HtmlEncode="False" UniqueName="OrderTotal">
                            <ItemStyle Width="110px" HorizontalAlign="Right"  Wrap="false" />
                            <HeaderStyle Width="110px" HorizontalAlign="Right" Wrap="false" />
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="TenderType" HeaderText="Payment Type" SortExpression="TenderType" UniqueName="PaymentType">
                            <ItemStyle Width="110px" HorizontalAlign="Left" />
                            <HeaderStyle Width="110px" HorizontalAlign="Left" />
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="PcId" HeaderText="Device" SortExpression="PcId">
                            <HeaderStyle HorizontalAlign="Left" Width="120px" Wrap="false" />
                            <ItemStyle HorizontalAlign="Left"  Width="120px" Wrap="False" />
                        </telerik:GridBoundColumn>

                        <telerik:GridBoundColumn DataField="Status" HeaderText="Status" SortExpression="Status" UniqueName="OrderStatus">
                            <ItemStyle Width="110px" HorizontalAlign="Left" />
                            <HeaderStyle Width="110px" HorizontalAlign="Left" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="CustomerReceipt" HeaderText="" Display="false" UniqueName="CustomerReceipt">
                            <ItemStyle Width="110px" HorizontalAlign="Left" />
                            <HeaderStyle Width="110px" HorizontalAlign="Left" />
                        </telerik:GridBoundColumn>
                        <telerik:GridBoundColumn DataField="KitchenReceipt" HeaderText="" Display="false" UniqueName="KitchenReceipt">
                            <ItemStyle Width="110px" HorizontalAlign="Left" />
                            <HeaderStyle Width="110px" HorizontalAlign="Left" />
                        </telerik:GridBoundColumn>
                    </Columns>
                </MasterTableView>
            </telerik:RadGrid>
            <asp:HiddenField ID="TotalItems" runat="server"  />
            <asp:HiddenField ID="DisplayedItems" runat="server" value="" />
            <asp:HiddenField ID="SearchMode" runat="server" value="0" />
		    <div style="display: none">
			    <asp:Button ID="OrdersIncreasePageSize" OnClick="OrdersIncreasePageSize_Click" runat="server" />
		    </div>
        </asp:Panel>

            <asp:Panel ID="pnlDetails" runat="server" style="display:none;">
                <div class="col-md-12">
                    <table class="editorContainer" style="width:100%">
                        <tr class="editorTitle"><td colspan="6"><asp:Label ID="lblTitle" runat="server" Text="Order Details" CsOrderNumbersClass="editorTitleText"></asp:Label></td></tr>                      
                        <tr>
                            <th align="left" class="labelText"><b>Order ID: </b></th>
                            <td align="left"><asp:Label runat="server" id="lblLocationOrderId" Text="" CssClass="labelText"></asp:Label></td>
                        </tr>
                        <tr>                            
                            <th align="left" class="labelText"><b id="headerOrderNumber">Order #: </b></th>
                            <td align="left"><asp:Label runat="server" id="lblOrderNumber" Text="" CssClass="labelText"></asp:Label></td>
                            <th align="left" class="labelText"><b>Order Date: </b></th>
                            <td align="left"><asp:Label runat="server" id="lblOrderDate" Text="" CssClass="labelText"></asp:Label></td>
                            <th align="left" class="labelText"><b>Order Status: </b></th>
                            <td align="left"><asp:Label runat="server" id="lblOrderStatus" Text="" CssClass="labelText"></asp:Label></td>
                        </tr>
                        <tr>
                            <th align="left" class="labelText"><b>Payment Type: </b></th>
                            <td align="left"><asp:Label runat="server" id="lblPaymentType" Text="" CssClass="labelText"></asp:Label></td>
                            <td align="left" style="display:none;"><asp:Label runat="server" ID="lblOrderNumberFull" Text="" CssClass="labelText"></asp:Label></td>
                            <th id="thTotal" align="left" class="labelText">
                                <B>Total:</B></th>
                            <td align="left"><asp:Label id="lblTotal" runat="server" CssClass="labelText"></asp:Label></td>
                            <th id="thRecieptType" align="left" class="labelText">
                                <B>Receipt Type:</B>
                            </th>
                            <td>
                                <asp:DropDownList ID="ReceiptTypeDropdown" runat="server" AutoPostBack="False" onchange="swapReceipts(this);">

                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="3"">
                                <div id="divCustomerReceiptText" style="OVERFLOW:auto; WIDTH:400px; HEIGHT:450px; background-color: White; border: solid 1px #000; font-family: Lucida Console; font-size: 10pt" /></div>
                                <div id="divKitchenReceiptText" style="OVERFLOW:auto; WIDTH:400px; HEIGHT:450px; background-color: White; border: solid 1px #000; font-family: Lucida Console; font-size: 10pt; display:none;" /></div>
                            </td>
                            <td colspan="3" id="signatureSpace">

                            </td>
                        </tr>
                        <tr>
                            <td colspan="6" class="emptySeperator"></td>
                            </tr>
                        <tr>
                            <td colspan="3" style="text-align:left">
                                <input type="button" id="btnPrev" value="Prev" class="normalButton" onclick="changeOrder('PREV');return false;"/>
                                <input type="button" id="btnNext" value="Next" class="normalButton" onclick="changeOrder('NEXT');return false;"/>

                            </td>
                                <td colspan="3" style="text-align:right">
                                <asp:HiddenField ID="hiddenOrderNum" runat="server"></asp:HiddenField>
                                <asp:Button ID="btnVoidOrder"  runat="server"  Text="Void Order" OnClientClick="LoadConfirmVoid(this)" />
                                <input type="button" id="btnPrint" value="Print" class="normalButton" onclick="printReceipt(); return false;"/>
                                &nbsp;
                                <input type="button" id="btnOK" value="OK" class="normalButton" onclick="hideDetails(); return false;"/>
                            </td>
                        </tr>
                    </table>
                </div>
            </asp:Panel>
        </ContentTemplate>
    <triggers>
        <asp:PostBackTrigger ControlID="btnPrintGrid" />
    </triggers>
</asp:UpdatePanel>
</asp:Content>