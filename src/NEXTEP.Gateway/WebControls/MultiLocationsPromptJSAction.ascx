<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="MultiLocationsPromptJSAction.ascx.cs" Inherits="NEXTEP.Gateway.WebControls.MultiLocationsPromptJSAction" %>

 <table style="width: 536px; height: 288px; vertical-align:top" >
    <tr>
        <td style="text-align:left; vertical-align:top" >
            <asp:Label ID="lblAvailableLocations" runat="server" Text="Available Locations" style="font-weight: 600;color: #0A2351;" CssClass="labelText"></asp:Label>
            <br />
            <asp:ListBox ID="lbAvailableLocations" runat="server" Width="214px" Height="260px" SelectionMode="Multiple" style="overflow:auto;" CssClass="dataText"></asp:ListBox>
        </td>
        <td style="width:72px;">
            <input type="button" name="ctl00$cph$mlpLocs$btnAddAll" value=">>" id="btnAddAll" class="multiLocationsButton" onclick="btnAddAll_Click();" />

            <input type="button" name="ctl00$cph$mlpLocs$btnAdd" value=">" id="btnAdd" class="multiLocationsButton" onclick="btnAdd_Click();" />
            
            <input type="button" name="ctl00$cph$mlpLocs$btnRemove" value="<" id="btnRemove" class="multiLocationsButton" onclick="btnRemove_Click();" />
            
            <input type="button" name="ctl00$cph$mlpLocs$btnRemoveAll" value="<<" id="btnRemoveAll" class="multiLocationsButton" onclick="btnRemoveAll_Click();" />
        </td>
        <td style="text-align:left; vertical-align:top" >
            <asp:Label ID="lblSelectedLocations" runat="server" style="font-weight: 600;color: #0A2351;" CssClass="labelText" Text="Selected Locations"></asp:Label>
            <br />
            <asp:ListBox ID="lbSelectedLocations" runat="server" Width="214px" Height="260px" SelectionMode="Multiple" style="overflow:auto;" CssClass="dataText"></asp:ListBox>
        </td>
    </tr>
</table>
<script>
    var all_revenue_list = $('#ctl00_cph_mlpLocs_lbAvailableLocations').find('option');
    function btnAddAll_Click() {
        moveOperation('ctl00_cph_mlpLocs_lbAvailableLocations option', 'ctl00_cph_mlpLocs_lbSelectedLocations');
        alphabetizeList('#ctl00_cph_mlpLocs_lbSelectedLocations');
    }

    function btnAdd_Click() {
        moveOperation('ctl00_cph_mlpLocs_lbAvailableLocations option:selected', 'ctl00_cph_mlpLocs_lbSelectedLocations');
        alphabetizeList('#ctl00_cph_mlpLocs_lbSelectedLocations');
    }

    function btnRemove_Click() {
        moveOperation('ctl00_cph_mlpLocs_lbSelectedLocations option:selected', 'ctl00_cph_mlpLocs_lbAvailableLocations');
        alphabetizeList('#ctl00_cph_mlpLocs_lbAvailableLocations');
    }

    function btnRemoveAll_Click() {
        moveOperation('ctl00_cph_mlpLocs_lbSelectedLocations option','ctl00_cph_mlpLocs_lbAvailableLocations');
        alphabetizeList('#ctl00_cph_mlpLocs_lbAvailableLocations');
    }

    function moveOperation(from, to) {
        $('#' + from).each(function () {
            var text = $(this).text();
            var value = $(this).val();
            $('#' + to).append("<option value=" + value + ">" + text + "</option>");
            $(this).remove();
        });
    }

    function alphabetizeList(listField) {
        var sel = $(listField);
        var selected = sel.val();
        var opts_list = sel.find('option');
        opts_list.sort(function (a, b) {
            return $(a).text().toLowerCase() > $(b).text().toLowerCase() ? 1 : -1;
        });
        sel.html('').append(opts_list);
        sel.val(selected);
    }
</script>