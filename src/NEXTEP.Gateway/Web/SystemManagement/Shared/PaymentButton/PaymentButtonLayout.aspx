<%@ Page Language="C#"
    MasterPageFile="~/MynextepPage.Master"
    AutoEventWireup="true"
    CodeBehind="PaymentButtonLayout.aspx.cs"
    Inherits="NEXTEP.Gateway.Web.SystemManagement.Shared.PaymentButton.PaymentButtonLayout"
    Title="POS Button Layout" %>

<%@ Register Assembly="Telerik.Web.UI" Namespace="Telerik.Web.UI" TagPrefix="telerik" %>
<asp:Content ID="ContentStyleScript" runat="server" ContentPlaceHolderID="head">
    <!-- Include related stylesheet for the payment button layout page. -->
    <link href="../../NSM/css/shared.css" rel="stylesheet"/>
    <link href="css/PaymentButton.css" rel="stylesheet" />
    <!-- Douglas Crockford's JSON.stringify for browsers that don't support it. -->
    <script type="text/javascript" src="js/lib/json2.js"></script>

    <!-- JavaScript files for this page. -->
    <script type="text/javascript" src="js/app.js"></script>
    <script type="text/javascript" src="js/salebutton.js"></script>
    <script type="text/javascript" src="js/salebuttons.js"></script>
    <script type="text/javascript" src="js/buttonlayout.js"></script>
    <script type="text/javascript" src="js/buttoninterface.js"></script>
    <script type="text/javascript" src="js/buttoncontroller.js"></script>
    <script type="text/javascript" src="js/discountmodal.js"></script>
    <script type="text/javascript" src="js/discountcontroller.js"></script>
    <script type="text/javascript" src="js/main.js"></script>


    <script>
        // Tell users to upgrade their browsers for older versions.
        var $buoop = { c: 2 };
        function $buo_f() {
            var e = document.createElement("script");
            e.src = "js/lib/update.min.js";
            document.body.appendChild(e);
        };
        try { document.addEventListener("DOMContentLoaded", $buo_f, false) }
        catch (e) { window.attachEvent("onload", $buo_f) }
    </script>
</asp:Content>
<asp:Content ID="Content" ContentPlaceHolderID="cphu" runat="server">
    <div class="editorContainer">
        <div class="row">
            <div class="col-md-12">
                <div class="editorTitle">
                    <span id="ctl00_cphu_lblTitle" class="editorTitleText">Update Panel</span>
                </div>
            </div>
        </div>

        <div class="row editor">
            <div class="col-md-12">
                <div class="content" id="topContent">
                    <table class="groupx">
                        <tr>
                            <td>
                                <label id="labelForColorPicker" style="font-weight: normal;"><span class="labelText">Color:</span></label>
                            </td>
                            <td>
                                <input type="hidden" id="colorSelected" />
                                <script>
                                    // This will store the color chosen in a hidden input.
                                    function colorChange(sender, eventArgs) {
                                        document.getElementById('colorSelected').value = sender.get_selectedColor();
                                    }
                                </script>
                                <telerik:RadColorPicker runat="server" ID="RadColorPicker1" PaletteModes="All" CssClass="ColorPickerPreview" KeepInScreenBounds="true" OnClientColorChange="colorChange" ShowIcon="True"></telerik:RadColorPicker>
                                <button type="button" class="normalButton" id="commitColorChanges">Apply</button>
                                <button type="button" class="normalButton" id="clear">Unselect all</button>
                            </td>
                            <td style="width: 50px;"></td>
                            <td style="width: 50px;">
                                <label style="font-weight: normal;"><span class="labelText">Default:</span></label>
                            </td>
                            <td>
                                <asp:DropDownList ID="selectDefaultButton" runat="server"></asp:DropDownList>
                            </td>
                        </tr>
                    </table>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-3">
                <div class="content" id="columnA">
                    <div class="panelx panelx-default">
                        <div class="panelx-heading"></div>
                        <div class="panelx-body">
                            <span class="labelHeaderText">Available Buttons</span>
                            <ol class="listGroup" id="list0"></ol>
                        </div>
                    </div>
                </div>
            </div>

            <div class="col-md-6" style="width: 420px;">
                <div class="content" id="columnB">
                    <div class="panelx panelx-default">
                        <div class="panelx-heading"></div>
                        <div class="panelx-body">
                            <table class="group">
                                <tbody>
                                    <tr>
                                        <td></td>
                                        <td><span class="labelHeaderText">Row 1</span></td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td>

                                            <input type="button" name="btnRight1" value="&gt;" id="btnRight1" class="normalButton " style="color: #284775; background-color: #FFFBFF; border-color: #CCCCCC; border-width: 1px; border-style: Solid; font-size: 8pt; width: 50px;" /><br />
                                            <input type="button" name="btnLeft1" value="&lt;" id="btnLeft1" class="normalButton " style="color: #284775; background-color: #FFFBFF; border-color: #CCCCCC; border-width: 1px; border-style: Solid; font-size: 8pt; width: 50px;" />
                                        </td>
                                        <td>
                                            <ol class="listGroup" id="list1" multiple></ol>
                                        </td>
                                        <td>
                                            <input type="button" name="btnUp1" value="Up" id="btnUp1" class="normalButton " style="color: #284775; background-color: #FFFBFF; border-color: #CCCCCC; border-width: 1px; border-style: Solid; font-size: 8pt; width: 50px;" /><br />
                                            <input type="button" name="btnDown1" value="Down" id="btnDown1" class="normalButton " style="color: #284775; background-color: #FFFBFF; border-color: #CCCCCC; border-width: 1px; border-style: Solid; font-size: 8pt; width: 50px;" />
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                    <br />
                    <div class="panelx panelx-default">
                        <div class="panelx-heading"></div>
                        <div class="panelx-body">
                            <table class="group">
                                <tbody>
                                    <tr>
                                        <td></td>
                                        <td><span class="labelHeaderText">Row 2</span></td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <input type="button" name="btnRight2" value="&gt;" id="btnRight2" class="normalButton" style="color: #284775; background-color: #FFFBFF; border-color: #CCCCCC; border-width: 1px; border-style: Solid; font-size: 8pt; width: 50px;" /><br />
                                            <input type="button" name="btnLeft2" value="&lt;" id="btnLeft2" class="normalButton" style="color: #284775; background-color: #FFFBFF; border-color: #CCCCCC; border-width: 1px; border-style: Solid; font-size: 8pt; width: 50px;" />
                                        </td>
                                        <td>
                                            <ol class="listGroup" id="list2" multiple></ol>
                                        </td>
                                        <td>
                                            <input type="button" name="btnUp2" value="Up" id="btnUp2" class="normalButton " style="color: #284775; background-color: #FFFBFF; border-color: #CCCCCC; border-width: 1px; border-style: Solid; font-size: 8pt; width: 50px;" /><br />
                                            <input type="button" name="btnDown21" value="Down" id="btnDown2" class="normalButton " style="color: #284775; background-color: #FFFBFF; border-color: #CCCCCC; border-width: 1px; border-style: Solid; font-size: 8pt; width: 50px;" />
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                    <br />
                    <div class="panelx panelx-default">
                        <div class="panelx-heading"></div>
                        <div class="panelx-body">
                            <table class="group">
                                <tbody>
                                    <tr>
                                        <td></td>
                                        <td><span class="labelHeaderText">Row 3</span></td>
                                        <td></td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <input type="button" name="btnRight3" value="&gt;" id="btnRight3" class="normalButton " style="color: #284775; background-color: #FFFBFF; border-color: #CCCCCC; border-width: 1px; border-style: Solid; font-size: 8pt; width: 50px;" /><br />
                                            <input type="button" name="btnLeft3" value="&lt;" id="btnLeft3" class="normalButton " style="color: #284775; background-color: #FFFBFF; border-color: #CCCCCC; border-width: 1px; border-style: Solid; font-size: 8pt; width: 50px;" />
                                        </td>
                                        <td>
                                            <ol class="listGroup" id="list3"></ol>
                                        </td>
                                        <td>
                                            <input type="button" name="btnUp3" value="Up" id="btnUp3" class="normalButton " style="color: #284775; background-color: #FFFBFF; border-color: #CCCCCC; border-width: 1px; border-style: Solid; font-size: 8pt; width: 50px;" /><br />
                                            <input type="button" name="btnDown3" value="Down" id="btnDown3" class="normalButton " style="color: #284775; background-color: #FFFBFF; border-color: #CCCCCC; border-width: 1px; border-style: Solid; font-size: 8pt; width: 50px;" />
                                        </td>
                                    </tr>
                                </tbody>
                            </table>
                        </div>
                    </div>
                </div>
            </div>
            <div class="col-md-3">
                <div class="content" id="columnC" style="text-align: left;">
                    <div class="panelx panelx-default">
                        <div class="labelHeaderText">Speed Pay</div>
                        <div class="panelx-body">
                            <asp:Label runat="server" ID="lblError" CssClass="errorText" Visible="False"></asp:Label>
                            <script>
                                // This will store the color chosen in a hidden input
                                function colorPicked(sender, eventArgs) {
                                    document.getElementById("hfSpeedPayColor").value = sender.get_selectedColor();
                                }
                            </script>
                            <div>
                                <table class="group">
                                    <tbody>
                                        <tr>
                                            <td valign="top">
                                                <asp:Label runat="server" ID="lblSpeedPay" Text="Button:" CssClass="labelText"></asp:Label><asp:DropDownList runat="server" ID="ddlSpeedPay" CssClass="labelText" />
                                            </td>
                                            <td valign="top" style="padding-top: 6px;">
                                                <telerik:RadColorPicker runat="server" ID="rcpSpeedPay" PaletteModes="All" CssClass="ColorPickerPreview inline" KeepInScreenBounds="true" OnClientColorChange="colorPicked" ShowIcon="True"></telerik:RadColorPicker>
                                            </td>
                                            <td valign="top">
                                                <asp:Button runat="server" ID="btnAddSpeedPay" OnClick="btnAddSpeedPay_Click" Text="Add" />
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                                <asp:HiddenField runat="server" ID="hfSpeedPayColor" ClientIDMode="Static" />
                            </div>
                            <div class="SpeedPayRepeat">
                                <asp:Repeater runat="server" ID="rptSpeedPay"  OnItemCommand="rptSpeedPay_ItemCommand" EnableViewState="True" OnItemDataBound="rptSpeedPay_ItemDataBound">
                                    <HeaderTemplate>
                                        <div>
                                    </HeaderTemplate>
                                    <ItemTemplate>
                                        <%--<div runat="server" id="itemdiv1">--%>
                                            <div class="labelText speedpayrepeateritem" style="display: inline-block; width: 200px;">
                                                <%# Eval("id") %>&nbsp;<div class="colorswatch" style='background-color: #<%# Eval("color") %>'></div>
                                            </div>
                                            &nbsp;<asp:LinkButton runat="server"  ID="lbDelete" CssClass="removeBtn" Text="X" CommandName="Delete" CommandArgument="id" ToolTip="Delete" />
                                        <%--</div>--%>
                                        <asp:HiddenField runat="server" ID="hfSpeedPay" Value='<%# Eval("id") %>' />
                                    </ItemTemplate>
                                    <FooterTemplate>
                                        </div>
                                    </FooterTemplate>
                                </asp:Repeater>
                            </div>
                        </div>
                    </div>
                    <div class="panelx panelx-default">
                        <br />
                        <div class="labelHeaderText">Cash Buttons</div>

                        <div class="panelx-body">
                            <table class="group">
                                    <tbody>
                                        <tr>
                                            <td valign="top">
                                                <asp:Label runat="server" ID="Label1" Text="Button 1:" CssClass="labelText"></asp:Label><asp:DropDownList runat="server" ID="DropDownCashChoices1" CssClass="labelText" />
                                            </td>
                                        </tr>
                                                                  <tr>
                                            <td valign="top">
                                                <asp:Label runat="server" ID="Label2" Text="Button 2:" CssClass="labelText"></asp:Label><asp:DropDownList runat="server" ID="DropDownCashChoices2" CssClass="labelText" />
                                            </td>
                                        </tr>
                                                                  <tr>
                                            <td valign="top">
                                                <asp:Label runat="server" ID="Label3" Text="Button 3:" CssClass="labelText"></asp:Label><asp:DropDownList runat="server" ID="DropDownCashChoices3" CssClass="labelText" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td valign="top">
                                                <asp:Label runat="server" ID="Label5" Text="Auto Apply:" CssClass="labelText"></asp:Label>&nbsp;<asp:CheckBox runat="server" ID="CheckBoxAutoApply"  />
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-md-12">
                <!-- Editor Footer -->
                <div class="editorFooter">
                    <div class="fl">
                        <!-- Save -->
                        <asp:Button ID="btnSave" runat="server" CssClass="normalButton" OnClick="btnSave_Click" Text="Save" />
                        <asp:Button ID="btnCancel" runat="server" CssClass="normalButton" OnClick="btnCancel_Click" Text="Cancel" />
                        &nbsp;
								<!-- Return to System Management -->
                        <asp:Button ID="btnReturnToSystemManagment" runat="server" CssClass="normalButton" OnClick="btnCancel_Click" Text="Return to System Management" />
                        <!-- Hidden controls for transfering data between the page and the server on page load and form posts. -->
                        <div style="display: none;">
                            <asp:TextBox ID="txtInputEnum" runat="server" TextMode="MultiLine"></asp:TextBox>
                            <asp:TextBox ID="txtInput" runat="server" TextMode="MultiLine"></asp:TextBox>
                            <asp:TextBox ID="txtOutput" runat="server" TextMode="MultiLine"></asp:TextBox>
                            <asp:TextBox ID="txtDiscountChoices" runat="server" TextMode="MultiLine"></asp:TextBox>
                        </div>

                    </div>
                </div>
            </div>
        </div>
    </div>



    <!-- Small modal (move to partial view) -->
    <!--<button type="button" class="btn btn-primary" data-toggle="modal" data-target="#discountModal" keyboard="true" backdrop="static">Small modal</button>-->
    <div class="modal fade" id="discountModal" tabindex="-1" role="dialog" aria-labelledby="mySmallModalLabel">
        <div class="modal-dialog modal-sm" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close"><span aria-hidden="true">&times;</span></button>
                    <h4 class="modal-title" id="exampleModalLabel">Select a discount</h4>
                </div>
                <div class="modal-body">
                        <div class="form-group">
                            <!--<label for="discount-id" class="control-label">Discount:</label>-->
                            <!-- options will be appended within the select with JavaScript -->
                            <select class="form-control" id="discountSelect">
                                
                            </select>
                        </div>
                </div>
                <div class="modal-footer">
                    <button type="button" id="discountSave" class="normalButton">Save</button>
                    <button type="button" id="discountClose" class="normalButton" data-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    </div>
</asp:Content>


