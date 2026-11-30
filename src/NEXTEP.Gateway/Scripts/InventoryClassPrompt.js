var _currentId = '';

function icp_HideCombos() {
	var cat = $find("ICPcmbCat");
	cat.hideDropDown();
	var sub = $find("ICPcmbSub");
	sub.hideDropDown();
}

function icp_newCat() {
	icp_HideCombos();
	radprompt('Enter Name for New Category:', icp_newCatCallBack, 330, 160, null, 'New Category', '');

	return false;
}

function icp_newSub() {
	icp_HideCombos();
	radprompt('Enter Name for New Sub Category:', icp_newSubCallBack, 330, 160, null, 'New Sub Category', '');

	return false;
}

function icp_newCatCallBack(arg) {
	//need to post back
	if (arg != null) {
		__doPostBack("ICPbtnSaveNew", arg);
	}
}

function icp_newSubCallBack(arg) {
	//need to post back
	if (arg != null) {
		__doPostBack("ICPbtnSaveNewSub", arg);
	}
}

function icp_edit(id, name) {

	_currentId = id;
	icp_HideCombos();
	radprompt('Rename Item Class:', icp_editCallBack, 330, 160, null, 'New Item Class', name);

	return false;
}

function icp_editCallBack(arg) {
	if (arg != null) {
		__doPostBack("ICPbtnSaveEdit", _currentId + arg);
	}
}

function icp_delete(id, name) {
	icp_HideCombos();
	_currentId = id;
	radconfirm('Delete ' + name + '?', icp_deleteCallBack, 330, 100, null, 'Confirm Delete');

	return false;
}

function icp_deleteCallBack(arg) {
	if (arg != null && arg != false && arg != "false") {
		__doPostBack("ICPbtnSaveDelete", _currentId);
	}
}

function icp_loadSub(combo, eventArqs) {
}

function icp_itemsLoaded(combo, eventArqs) {
	combo.set_text("");
	icp_showHideSub();
}

function icp_catChanged(combo, eventArqs) {
	var item = eventArqs.get_item();
	var sub = $find("ICPcmbSub");
	sub.set_text("Loading...");
	icp_showHideSub();
	if (combo.get_selectedIndex() != null && combo.get_selectedIndex() > 0) {
		sub.requestItems(item.get_value(), false);
	}
}

//hide sub if no cat selected
function icp_showHideSub() {
	var cat = $find("ICPcmbCat");
	var ele = document.getElementById("ICPpnlSub");

	if (cat.get_selectedIndex() == null || cat.get_selectedIndex() == 0) {
		ele.style.display = "none";
	}
	else {
		ele.style.display = "block";
	}
}