//**************************************************************************************************
// You are permited to modify the code of this Flash movie for your own use and use it in your applications.
// Use modifed code for your own risk and do not mention Element-IT in this case. 
//**************************************************************************************************

//**************************************************************************************************
// We recommend to use Element-IT PowUpload control on the Windows server side to receive uploaded files. 
// PowUpload is an ASP.Net control that enables an ASP.NET application to capture and save files 
// uploaded to the web server by a browser. PowUpload is fully compatible with the standard files 
// upload protocol defined in RFC1867 for the HTML POST Form with the <INPUT TYPE=FILE> tags and
// Flash files upload. 
// PowUpload handles and stores the contents of the POST request to a file on the server hard 
// disk rather than loading it into memory as the built-in ASP.NET upload support does.
// Element-IT PowUpload web-site: http://www.powupload.com
//**************************************************************************************************
 
 /*
 For trial version Set isCommercial=false, hasLink=true, isTrial=true
 For version without limitations but always visible link Set isCommercial=false, hasLink=true, isTrial=false
 For commercial version (without limitation with link that can be hide by showLink=true param) Set isCommercial=true, hasLink=true, isTrial=false
 */
 
_global.isCommercial = true; 
_global.hasLink = true;
_global.isTrial = false; 

_global.AssemblyID = "5362355686219";

import mx.controls.*;
import mx.utils.Delegate;
import flash.net.*;
import UploadQueue;
import mx.styles.CSSStyleDeclaration;
import flash.external.ExternalInterface;
import com.oinam.controls.*;
import mx.containers.Window;


uploadFilesList.visible=false;
uploadProgressBar.visible=false;
cancelButton.visible=false;

_global.funcPrefix = "MultiPowUpload";
_global.tocancel = false;
_global.listchanged = false;
_global.useExternalInterface = false;
_global.numberRetry = 3;
_global.showIOError = false;
_global.unsendedFiles = Array();
_global.sendedFiles = Array();
_global.IOErrorMessage = "";
_global.SecurityErrorMessage = "";
_global.HttpErrorMessage = "";

var globalUploadQueue:UploadQueue;
var browseLabel:Label;
var percentLabel:Label;
var browseButton:Button;
var clearListButton:Button;
var uploadFilesList:List;
var uploadButton:Button;
var cancelButton:Button;
var removeButton:Button;
var uploadProgressBar:ProgressBar;
var uploadRefList:FileReferenceList;
var progressBarVis:Boolean;
var showDownload:Boolean;
var showUpload:Boolean = true; 
var progressMainText:String;
var progressUpDownCompleteText:String;
var progressUpDownloadingText:String;	
var userFriendlyTypes:String = "";
var allTypes:Array = [
		{description:"All files", extension:"*.*"}		
	];

var redirectUrl:String = null;
var newUploadQueue:Object;
var progressmode:Boolean =false;

var sortMenu:ContextMenu;
var validParams:Array = new Array("alertAboutOldversion","useExternalInterface","fontFamily","fontSize",
"listUseRollOver","labelUploadVisible","browseButtonVisible","removeButtonVisible","clearButtonVisible",
"uploadButtonVisible","progressBarVisible","uploadUrl","redirectUploadUrl","fileTypes","maxFileSize",
"maxFileCount","maxFileSizeTotal","downloadMode","filesToDownload",
"loaderMode","imageToLoad","backgroundColor","textColor","buttonTextColor","buttonBackgroundColor",
"buttonBorderColor","buttonDisabledTextColor","buttonDisabledBackgroundColor","buttonDisabledBorderColor",
"buttonRollOverBorderColor","listTextColor","listTextSelectedColor","listTextRollOverColor","listBackgroundColor",
"listSelectionColor","listRollOverColor","listUploadedColor","progressBarColor","labelUploadText",
"uploadButtonText","browseButtonText","removeButtonText","clearListButtonText","cancelButtonText",
"totalSizeText","progressUploadCompleteText","progressUploadingText","progressUploadCanceledText",
"progressUploadStoppedText","progressMainText","labelDownloadText","downloadButtonText",
"progressDownloadCompleteText","progressDownloadingText","progressDownloadCanceledText",
"progressDownloadStoppedText","labelUploadWidth","labelUploadHeight","labelUploadX","labelUploadY",
"browseButtonWidth","browseButtonHeight","browseButtonX","browseButtonY","removeButtonWidth","removeButtonHeight",
"removeButtonX","removeButtonY","clearListButtonWidth","clearListButtonHeight","clearListButtonX",
"clearListButtonY","filesListWidth","filesListHeight","filesListX","filesListY","uploadButtonWidth",
"uploadButtonHeight","uploadButtonX","uploadButtonY","labelInfoWidth","labelInfoHeight","labelInfoX",
"labelInfoY","progressBarWidth","progressBarX","progressBarY", "fileSizeExceedMessage", 
"fileSizeTotalExceedMessage", "filesCountExceedMessage", "zeroSizeMessage", "fileTypeWrongMessage",
"showIOError", "numberRetry", "retryDialogCaption", "retryDialogMessage", "retryDialogYesLabel",
"retryDialogNoLabel", "showLink", "redirectTarget", "sortAscLabel", "sortDescLabel", "sortByNameLabel",
"sortBySizeLabel", "sortByDateLabel", "fileListPattern", "dateFormatString", "javaScriptEventsPrefix", 
"removeUploadedFilesOnCancel", "cancelImmediately");

function myVersion():Number
{
	return 1.7;
}

function DetectFlashVer(reqMajorVer, reqMinorVer, reqRevision):Boolean 
{ 
	var flashVersion:String = getVersion();

	i = 1;
	playerOS_str = "";
	while (substring(flashVersion, i, 1) != " ") {
		playerOS_str = playerOS_str + substring(flashVersion, i, 1);
		i++;
	}
	playerVersion = "";
	i++;
	while (substring(flashVersion, i, 1) != ",") {
		playerVersion = playerVersion + Number(substring(flashVersion, i, 1));
		i++;
	}
	playerMajorRevision = "";
	i++;
	while (substring(flashVersion, i, 1) != ",") {
		playerMajorRevision = playerMajorRevision + Number(substring(flashVersion, i, 1));
		i++;
	}
	playerMinorRevision = "";
	i++;
	while (substring(flashVersion, i, 1) != ",") {
		playerMinorRevision = playerMinorRevision + Number(substring(flashVersion, i, 1));
		i++;
	}
	if (playerVersion > parseFloat(reqMajorVer)) 	 
 		return true; 
	else if (playerVersion == parseFloat(reqMajorVer)) 	 
  		if (playerMajorRevision > parseFloat(reqMinorVer)) 
  			return true; 
  		else if (playerMajorRevision == parseFloat(reqMinorVer))
  			if (playerMinorRevision >= parseFloat(reqRevision)) 
   				return true; 
 	 
	return false; 
} 

function cloneFileReference(sourceObj:Object):Object
{
	var retval:Object = new Object;
	retval.URL = sourceObj.URL;
	retval.name = sourceObj.name;
	retval.creationDate = sourceObj.creationDate.getTime();
	retval.creator = sourceObj.creator;
	retval.modificationDate = sourceObj.modificationDate.getTime();
	retval.size = sourceObj.size;
	retval.type = sourceObj.type;
	return retval;
}

function fileList():Object
{
	//Po normalnomu t.e "return uploadFilesList.dataProvider" zdes' ne rabotaet!
	var retval:Array = new Array(uploadFilesList.dataProvider.length);
	var i:Number;
	for(i=0; i<uploadFilesList.dataProvider.length; i++)
		retval[i] = cloneFileReference(uploadFilesList.getItemAt(i));
	return retval;
}

function browseFiles(fileTypes: Array)
{
	browseButton.dispatchEvent ({type:"click", fileTypes:fileTypes});
}

function addFileToDownload(URL: String, name:String, size:Number)
{
	var newfile:Object = new Object();
	newfile.URL = URL;
	newfile.name = name;
	var convsize:Number = Number(size);
	if(!(isNaN(convsize)))
		newfile.size = convsize;
	else
		newfile.size = 1;
	uploadFilesList.dataProvider = uploadFilesList.dataProvider.concat(newfile);
	uploadFilesList.dispatchEvent ({type:"change"});
}

function downloadFiles(indeces:Array)
{	
	uploadButton.dispatchEvent ({type:"click", indeces:indeces});
}

function downloadAll()
{	
	uploadButton.dispatchEvent ({type:"click"});
}

function uploadFiles(indeces:Array, URL: String)
{
	uploadButton.dispatchEvent ({type:"click", URL:URL, indeces:indeces});	
}

function uploadAll(URL: String)
{
	uploadButton.dispatchEvent ({type:"click", URL:URL});
}

function cancelUploadDownload()
{
	cancelButton.dispatchEvent ({type:"click"});
}

function download(URL: String, defaultFileName:String, size:Number)
{	
	var newfile:Object = new Object();
	newfile.URL = URL;
	newfile.name = defaultFileName;
	var convsize:Number = Number(size);
	if(!(isNaN(convsize)))
		newfile.size = convsize;
	else
		newfile.size = 1;		
	var newArray:Array =  new Array(newfile);
	_global.tocancel=false;
	var newUploadQueue = newUploadQueueClass('');
	newUploadQueue.start (newArray, "download");
}

function removeItemAt(index:Number)
{
	removeButton.dispatchEvent ({type:"click", index:index});
}

function removeAll()
{
	clearListButton.dispatchEvent ({type:"click"});
}

function selectedIndices()
{
	if(uploadFilesList.selectedIndices==undefined)
		return null;
	else
		return uploadFilesList.selectedIndices;
}

function selectedItems()
{
	if(uploadFilesList.selectedItems==null)
		return null;
	//Po normalnomu t.e "return uploadFilesList.selectedItems" zdes' ne rabotaet!
	var retval:Array = new Array(uploadFilesList.selectedItems.length);
	var i:Number;
	for(i=0; i<uploadFilesList.selectedItems.length; i++)
		retval[i] = cloneFileReference(uploadFilesList.selectedItems[i]);
	return retval;
}

function sendAndLoadVars(varKeys:Array, varValues:Array, URL:String, method:String)
{
	var result_lv:LoadVars = new LoadVars();
    var retval:String="";
	result_lv.onLoad = function(success:Boolean) {
    	if (success)
		{
			if(_global.useExternalInterface && ExternalInterface.available)
				ExternalInterface.call(funcPrefix + "_onLoadVars", result_lv.toString());	
		}
		else
		{
       		if(_global.useExternalInterface && ExternalInterface.available)
				ExternalInterface.call(funcPrefix + "_onLoadVars", "Error");
		}
	};
	var i:Number;
	var send_lv:LoadVars = new LoadVars();
    for(i=0; i < varKeys.length;i++)
	{
		send_lv[varKeys[i]]=varValues[i];
	}
    send_lv.sendAndLoad(URL, result_lv, method);
}

function loadImage(URL:String, width:Number, height:Number)
{
	var w, h, sx, sy:Number;
	if(width!=null)
		w = width;
	else
		w = Stage.width;
	if(height!=null)
		h = height;
	else
		h = Stage.height;
		/*
	if(scrollx!=null)
		sx = scrollx;
	else
		sx = 0;
	if(scrolly!=null)
		sy = scrolly;
	else
		sy = 0;*/
	photoPane.setSize (w, h);
	photoPane.move (0, 0);
	photoPane.url = URL;	
}

function runLoaderInterface()
{
	if(photoPane == null)		
			attachMovie (PhotoPane.symbolName, "photoPane", this.getNextHighestDepth());				
	else
			photoPane.visible = true;
	photoPane.setSize (Stage.width, Stage.height);
	photoPane.move (0, 0);
	browseButton.visible=false;
	removeButton.visible=false;
	clearListButton.visible=false;
	uploadButton.visible=false;
	cancelButton.visible=false;
	uploadFilesList.visible=false;
	browseLabel.visible=false;
	percentLabel.visible=false;
	uploadProgressBar.visible=false;
	if(imageToLoad!=null && imageToLoad!="" )
		loadImage(trim(imageToLoad));
		
}

function runDownloadInterface()
{
	var i:Number;
	if(filesToDownload!=null && filesToDownload!="")
	{
		
		var convfileTypes:String = trim(filesToDownload);
		convfileTypes = convfileTypes.replace("\\\\","\\");
		convfileTypes = convfileTypes.replace("\\;","%SERGEPRUNS%");
		var filesToDownload:Array = convfileTypes.split(";");
		var fileDetails:Array;
		uploadFilesList.dataProvider = [];
		for(i=0; i< filesToDownload.length; i++)
		{
			fileDetails = filesToDownload[i].replace("%SERGEPRUNS%",";").split("|");
			addFileToDownload(fileDetails[0], fileDetails[1], fileDetails[2]);
		}
		uploadButton.enabled = true;
		cancelButton.enabled = true;
	}
	else
	{
		uploadButton.enabled = false;
		cancelButton.enabled = false;
	}
	browseButton.visible=false;
	removeButton.visible=false;
	clearListButton.visible=false;	
}

var uploadListListener:Object = new Object();
uploadListListener.change = function(eventObject:Object) {
	if(_global.useExternalInterface && ExternalInterface.available)
		ExternalInterface.call(funcPrefix + "_onListChange");	
	if(uploadFilesList.dataProvider.length > 0)
	{
		//Siroshka - if added
		//if(cancelButton.visible == false)
		//{
		uploadButton.enabled = true;
		clearListButton.enabled = true;
		if(uploadFilesList.selectedIndices!=null)
			removeButton.enabled = true;
		else
			removeButton.enabled = false;
		//}
		
			
		if(progressmode==false)
		{
			var datasize:Number=0;
			var i:Number;
			for(i=0; i<uploadFilesList.dataProvider.length; i++)
				datasize +=uploadFilesList.getItemAt(i).size;
			percentLabel.text = strReplace(TotalSizeUpDownText, '<SIZE>',  Math.round (datasize/1024) + "KB");
			percentLabel.visible = true;
		}
	}
	else
	{
		uploadButton.enabled = false;
		removeButton.enabled = false;
		clearListButton.enabled = false;
		if(progressmode==false)
		{
			percentLabel.visible = false;
		}
	}	
};
	

function newUploadQueueClass(url:String):UploadQueue
{
	var newUploadQueue:UploadQueue = new UploadQueue (url);
	var uploadDelegate:Function = Delegate.create (this, uploadQueueChanged);
	newUploadQueue.addEventListener ("start", uploadDelegate);
	newUploadQueue.addEventListener ("progress", uploadDelegate);
	newUploadQueue.addEventListener ("error", uploadDelegate);
	newUploadQueue.addEventListener ("complete", uploadDelegate);
	return newUploadQueue;
}

String.prototype.replace = function(pattern, replacement)
{
    return this.split(pattern).join(replacement);
}



function parseFileTypes()
{	
	if(fileTypes!=null && fileTypes!="")
	{
		var convfileTypes:String = fileTypes;
		convfileTypes = convfileTypes.replace("\\\\","\\");
		convfileTypes = convfileTypes.replace("\\;","%SERGEPRUNS%");
		allTypes = new Array();
		var types:Array = convfileTypes.split(";");
		var newType:Array;
		for(i=0; i< types.length; i++)
		{
			newType = types[i].split("|");
			var addType:Object = new Object();
			addType.description = newType[0].replace("%SERGEPRUNS%",";");
			addType.extension = newType[1].replace("%SERGEPRUNS%",";");			
			if(newType[2] != null)
				addType.macType = newType[2].replace("%SERGEPRUNS%",";");
			allTypes.push(addType);
		}
	}	
	generateUserFriendlyFileTypesString();
}

function testFlashVersion():Boolean
{
	if(FileReference==undefined)
	{
		if(alertAboutOldversion)
			getURL("javascript:alert('Your Macromedia Flash Player is too old! You need at least 8 version. Download last version at http://www.adobe.com/shockwave/download/alternates/')");
		showAlert("Error", "Your Macromedia Flash Player is too old! You need at least 8 version. Download last version at http://www.adobe.com/shockwave/download/alternates/");
		return true;
	}
	return false;
}

function FilesListLabelFunction(data:Object):String 
{
	var shownname:String;
	var dtf:DateTimeFormatter = new DateTimeFormatter();
	if(data.name!=undefined && data.name!=null)
		shownname = data.name;
	else
		shownname = data.URL;	
	dtf.newDate(data.creationDate);	
	if(showDownload==false)
		return strReplace(strReplace(strReplace(fileListPattern, '<FILENAME>', shownname), '<SIZE>', Math.round (data.size/1024) + " kb"), '<DATE>', dtf.formatString(dateFormatString));
	else
		return strReplace(strReplace(strReplace(fileListPattern, '<FILENAME>', shownname), '<SIZE>', Math.round (data.size/1024) + " kb"), '<DATE>', '');
	//return (shownname + " (" + Math.round (data.size/1024) + "kb)");
};
		
function checkSubmitFlash():Void
{
	try
	{ 			
		if (SubmitFlash!=undefined) 
		{			
		
			var newUploadURl = uploadUrl;
			if(uploadUrl=="" || uploadUrl==undefined || uploadUrl==null)
		    {
				showAlert ("Error", "Upload script URL (uploadUrl parameter) is empty!");
				SubmitFlash =undefined;
		    }
		    else
		    {
				if( SubmitFlash != "")
				{
					if(newUploadURl.indexOf("?")==-1)
						newUploadURl += '?';
					else
						newUploadURl += '&';					
					newUploadURl += SubmitFlash;
				}
				SubmitFlash =undefined;
				uploadButton.dispatchEvent ({type:"click", URL: newUploadURl});
			}
		}		
	} 
	catch (myError:Error)
	{ 

	} 	
}

function InitExternalInterface():Void
{
	if(_global.useExternalInterface && ExternalInterface.available)
	{
		ExternalInterface.addCallback("myVersion", this, myVersion);	
		ExternalInterface.addCallback("loadImage", this, loadImage);	
		ExternalInterface.addCallback("fileList", this, fileList);	
		ExternalInterface.addCallback("browseFiles", this, browseFiles);
		ExternalInterface.addCallback("uploadAll", this, uploadAll);
		ExternalInterface.addCallback("uploadFiles", this, uploadFiles);
		ExternalInterface.addCallback("download", this, download);
		ExternalInterface.addCallback("removeItemAt", this, removeItemAt);
		ExternalInterface.addCallback("removeAll", this, removeAll);
		ExternalInterface.addCallback("selectedIndices", this, selectedIndices);
		ExternalInterface.addCallback("selectedItems", this, selectedItems);
		ExternalInterface.addCallback("sendAndLoadVars", this, sendAndLoadVars);
		ExternalInterface.addCallback("addFileToDownload", this, addFileToDownload);
		ExternalInterface.addCallback("downloadAll", this, downloadAll);
		ExternalInterface.addCallback("downloadFiles", this, downloadFiles);
		ExternalInterface.addCallback("cancelUploadDownload", this, cancelUploadDownload);
		ExternalInterface.addCallback('setParameter', this, _set);
		ExternalInterface.addCallback('sortFileList', this, sortFileListJS);		
	}
}

//Sort logic BEGIN
function fileListSortOrderAsc()
{		
		sortMenu.customItems[0].enabled = false;
		sortMenu.customItems[1].enabled = true;
		fileListSort();
}

function fileListSortOrderDesc()
{		
		sortMenu.customItems[0].enabled = true;
		sortMenu.customItems[1].enabled = false;
		fileListSort();
}

function fileListSortByName()
{		
		sortMenu.customItems[2].enabled = false;
		sortMenu.customItems[3].enabled = true;
		sortMenu.customItems[4].enabled = true;
		fileListSort();
}

function fileListSortBySize()
{		
		sortMenu.customItems[2].enabled = true;
		sortMenu.customItems[3].enabled = false;
		sortMenu.customItems[4].enabled = true;
		fileListSort();
}

function fileListSortByDate()
{		
		sortMenu.customItems[2].enabled = true;
		sortMenu.customItems[3].enabled = true;
		sortMenu.customItems[4].enabled = false;
		fileListSort();
}

function sortBySize(a,b)
{
	if (a.size<b.size) {
	return -1;
	} else if (a.size>b.size) {
	return 1;
	} else {
	return 0;
	}
}

function sortByName(a,b)
{
	var name1:String = a.split(":")[0];
	var name2:String = b.split(":")[0];

	if (a.name.toUpperCase()<b.name.toUpperCase()) {
	return -1;
	} else if (a.name.toUpperCase()>b.name.toUpperCase()) {
	return 1;
	} else {
	return 0;
	}
}

function sortByDate(a,b)
{				
	if (a.creationDate.valueOf()<b.creationDate.valueOf()) {		
	return -1;
	} else if (a.creationDate.valueOf()>b.creationDate.valueOf()) {		
	return 1;
	} else {		
	return 0;
	}
}

function sortFileListJS(field, option)
{
	if(option=="ASC")
		fileListSortOrderAsc();
	else
		fileListSortOrderDesc();
	switch(field)
	{
		case "NAME":
					fileListSortByName();
					break;
		case "SIZE":
					fileListSortBySize();
					break;
		case "DATE":
		 			fileListSortByDate();
					break;
	}
}
		
function fileListSort()
{
		//var fieldNames:Array = ["sortByName", "sortBySize", "creationDate"];
		var i:Number = 0;
		var par:Number = Array.DESCENDING;
		
		if(sortMenu.customItems[0].enabled == true && sortMenu.customItems[1].enabled == true)
		{
			sortMenu.customItems[0].enabled = false;
			sortMenu.customItems[1].enabled = true;
		}
		
		for(i=2; i<sortMenu.customItems.length; i++)					
			if(sortMenu.customItems[i].enabled == false)			
				break;
		
		if(sortMenu.customItems[0].enabled == false)		
			par = 0;					
		
		//showAlert(fieldNames[i-2],uploadFilesList.dataProvider[0].creationDate);
		if(i==2)
			uploadFilesList.dataProvider.sortItems(sortByName, par);
		else if(i==3)
			uploadFilesList.dataProvider.sortItems(sortBySize, par);
		else if(i==4)
			uploadFilesList.dataProvider.sortItems(sortByDate, par);
}

function aboutDialog()
{
	showAlert('MultiPowUpload 1.7.2','Visit <a title="Element-IT Software" target="_blank" href="http://www.element-it.com"><b>Element-IT</b></a> web site for more information about <br> <a title="Multiple files upload component" target="_blank" href="http://www.element-it.com/MultiPowUpload.aspx"><font color="' + textColor + '" face="Verdana">&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<b>MultiPowUpload 1.7.2</b></font></a>');
}

function createContextMenu()
{
	//Create context menu
	sortMenu = new ContextMenu();
	sortMenu.hideBuiltInItems();
	var menuSortAsc = new ContextMenuItem (sortAscLabel, fileListSortOrderAsc);
	var menuSortDesc = new ContextMenuItem (sortDescLabel, fileListSortOrderDesc);
	var menuSortByName = new ContextMenuItem (sortByNameLabel, fileListSortByName, true);
	var menuSortBySize = new ContextMenuItem (sortBySizeLabel, fileListSortBySize);
	var menuSortByDate = new ContextMenuItem (sortByDateLabel, fileListSortByDate);
	var menuAbout = new ContextMenuItem ('About MultiPowUpload...', aboutDialog, true);
	
	sortMenu.customItems.push(menuSortAsc);//0
	sortMenu.customItems.push(menuSortDesc);//1
	sortMenu.customItems.push(menuSortByName);//2
	sortMenu.customItems.push(menuSortBySize);//3
	sortMenu.customItems.push(menuSortByDate);//4	
	sortMenu.customItems.push(menuAbout);//5	
    _root.menu = sortMenu;
	//END create menu
}

//Sort logic END

function main () 
{	
	//appUrl = _url.substring (0, _url.lastIndexOf ("/")); 	
	//uploadUrl = "http://192.168.0.10/MultiPowUpload/FileProcessingScripts/PHP/uploadfiles.php";
	_global.useExternalInterface = trimbool(useExternalInterface, false);
	_global.showIOError = trimbool(showIOError, false);
	_global.numberRetry = triminteger(numberRetry, 3);
	 	
	Stage.scaleMode = "noScale";	
	Stage.align = "TL";
	stop ();
	
	_global.style.modalTransparency  = 50;
	
	alertAboutOldversion = trimbool(alertAboutOldversion, true);
	if(testFlashVersion())
		return;
			
	setInterval(this, "checkSubmitFlash", 100);	
	InitExternalInterface();

	showLoader = trimbool(loaderMode, false);
	showDownload = trimbool(downloadMode, false);	
	if(_global.isCommercial)
		_global.hasLink = trimbool(showLink, _global.hasLink);	
	
	runInterafce(true);	
	createContextMenu();
	if(_global.useExternalInterface && ExternalInterface.available)
		ExternalInterface.call(funcPrefix + "_onMovieLoad");

};

function runInterafce(firstTime:Boolean)
{
	if(showLoader==true || showDownload==true)
		showUpload=false;
	else
		showUpload=true;
		
	if(showLoader == false && photoPane != null)
	{					
		photoPane.url = null;					
		photoPane.visible = false;					
	}
		
	if(showDownload || showUpload)
	{	
		uploadFilesList.visible=true;
		uploadProgressBar.visible=true;

		setParams();
		
		if(showUpload)
			parseFileTypes();		
	
		browseButton.enabled = true;
		uploadButton.enabled = false;
		removeButton.enabled = false;
		clearListButton.enabled = false;
		uploadProgressBar.visible = false;
		percentLabel.visible = false;
		//percentLabel.html = true;

		uploadFilesList.dataProvider = [];
		if(firstTime == true)
		{
			uploadFilesList.labelFunction = FilesListLabelFunction;
			uploadFilesList.addEventListener("change", uploadListListener);
			
			var buttonDelegate:Function = Delegate.create (this, buttonChanged);
			browseButton.addEventListener ("click", buttonDelegate);
			clearListButton.addEventListener ("click", buttonDelegate);
			uploadButton.addEventListener ("click", buttonDelegate);
			cancelButton.addEventListener ("click", buttonDelegate);
			removeButton.addEventListener ("click", buttonDelegate);
	
			uploadRefList = new FileReferenceList ();
			uploadRefListener = new Object ();
			uploadRefListener.onSelect = onSelectFiles;
			uploadRefList.addListener (uploadRefListener);		
		}
	}
	
	if(showLoader == true)
		runLoaderInterface();
	if(showDownload==true)
		runDownloadInterface();
}

function onSelectFiles(refList:FileReferenceList) 
{		
		var maxSizeInvalidFiles:Number = 0;
		var trialSizeInvalidFiles:Number = 0;
		var trialCountInvalidFiles:Number = 0;
		var zeroSizeInvalidFiles:Number = 0;
		var countInvalidFiles:Number = 0;
		var totalsizeInvalidFiles:Number = 0;
		var extensionInvalidFiles:Number = 0;
		var totalsize:Number = 0;
		var file:FileReference;
		var i:Number = 0;
		refList.fileList.reverse();
		//allTypes
		for (i=0; i<uploadFilesList.dataProvider.length; i++)
		{
			totalsize += uploadFilesList.dataProvider[i].size;
		}
		i=0;
		
		while (i < refList.fileList.length) 
		{
			
			file = refList.fileList [i];
			totalsize += file.size;
			/*if(checkDuplicates(refList.fileList [i]))
			{
				refList.fileList.splice (i, 1);
				totalsize -= file.size;
			}			
			else*/  if (maxFileCount != -1 && (uploadFilesList.dataProvider.length + i +1) > maxFileCount) 
			{
				refList.fileList.splice (i, 1);
				countInvalidFiles++;
				totalsize -= file.size;
			}
			else if (_global.isTrial && (uploadFilesList.dataProvider.length + i +1) > 10)
			{
				refList.fileList.splice (i, 1);
				trialCountInvalidFiles++;
				totalsize -= file.size;				
			}
			else if (maxFileSize != -1 && file.size > maxFileSize) 
			{
				refList.fileList.splice (i, 1);
				maxSizeInvalidFiles++;
				totalsize -= file.size;
			}
			else if (_global.isTrial && file.size > 52428800)
			{
				refList.fileList.splice (i, 1);
				trialSizeInvalidFiles++;
				totalsize -= file.size;				
			}
			else if (file.size==0) 
			{
				refList.fileList.splice (i, 1);
				zeroSizeInvalidFiles++;
				totalsize -= file.size;
			}
			else if (maxFileSizeTotal != -1 && totalsize > maxFileSizeTotal) 
			{
				refList.fileList.splice (i, 1);
				totalsizeInvalidFiles++;
				totalsize -= file.size;
			}		
			else if (!checkFileExtension(file.name)) 
			{
				refList.fileList.splice (i, 1);
				extensionInvalidFiles++;
				totalsize -= file.size;
			}				
			else
			{				
				i++;
			};
		};

		//showAlert ("Warning", "Only files less than " + maxFileSize/1024 + "Kb are allowed. " + maxSizeInvalidFiles + " files were ignored!");
		//showAlert ("Warning", "Total files size should be less than " + maxFileSizeTotal/1024 + "Kb. " + totalsizeInvalidFiles + " files were ignored!");
		//showAlert ("Warning", zeroSizeInvalidFiles + " files with zero size were ignored!");
		//showAlert ("Warning", "Only " + maxFileCount + " files allowed to upload! " + countInvalidFiles + " files were ignored!");
		if (maxSizeInvalidFiles > 0) 			
			showAlert ("Warning", strReplace(strReplace(fileSizeExceedMessage,"<MAXFILESIZE>", NumberRound(maxFileSize/1024,1).toString()),"<COUNTINVALIDFILES>",maxSizeInvalidFiles.toString()));
		if (trialSizeInvalidFiles > 0) 			
			showAlert ("Warning", "In trial version you can upload only files less than 50 MB!");
		if (trialCountInvalidFiles > 0) 			
			showAlert ("Warning", "In trial version you can upload maximum 10 files at once!");
		if (totalsizeInvalidFiles > 0) 
		    showAlert ("Warning", strReplace(strReplace(fileSizeTotalExceedMessage,"<MAXFILESIZETOTAL>",NumberRound(maxFileSizeTotal/1024,1).toString()),"<COUNTINVALIDFILES>",totalsizeInvalidFiles.toString()));			
		if (zeroSizeInvalidFiles > 0) 
			showAlert ("Warning", strReplace(zeroSizeMessage,"<COUNTINVALIDFILES>",zeroSizeInvalidFiles.toString()));						
		if (countInvalidFiles > 0) 
			showAlert ("Warning", strReplace(strReplace(filesCountExceedMessage,"<MAXFILECOUNT>",maxFileCount.toString()),"<COUNTINVALIDFILES>",countInvalidFiles.toString()));			
			
		if (extensionInvalidFiles > 0) 
			showAlert ("Warning", strReplace(strReplace(fileTypeWrongMessage,"<FILETYPES>",userFriendlyTypes),"<COUNTINVALIDFILES>",extensionInvalidFiles.toString()));			
			
			
		uploadFilesList.dataProvider = uploadFilesList.dataProvider.concat (refList.fileList);
		if(_global.useExternalInterface && ExternalInterface.available)
			ExternalInterface.call(funcPrefix + "_onSelect");
		uploadFilesList.dispatchEvent ({type:"change"});
		fileListSort();
};	

function checkDuplicates(fileRef:FileReference):Boolean
{
	var i:Number = 0;	
	trace(uploadFilesList.dataProvider.length);
	for (i=0; i<uploadFilesList.dataProvider.length; i++)
	{		
			if(uploadFilesList.dataProvider[i].size == fileRef.size && 
 				uploadFilesList.dataProvider[i].name == fileRef.name &&
				//uploadFilesList.dataProvider[i].creationDate == fileRef.creationDate &&
				uploadFilesList.dataProvider[i].modificationDate == fileRef.modificationDate)
				//uploadFilesList.dataProvider[i].type == fileRef.type &&
				//uploadFilesList.dataProvider[i].creator == fileRef.creator)
				return true;
	}
	return false;
}


function checkFileExtension(fileName:String):Boolean
{
	var dotIndex:Number = 0;
	var questionIndex:Number = 0;
	var ext:String = "";
	var ext2:String = "";	
	var oneChar:String = "";
	var i:Number = 0;	
	var typesInArray:Array;
	typesInArray = getFileTypesAsArray();
	dotIndex = fileName.lastIndexOf(".");
	if(dotIndex > 0)
	{
		ext = fileName.substring(dotIndex);
		ext = ext.toLowerCase();
		for(i = 0; i < typesInArray.length; i++)
		{
			dotIndex = typesInArray[i].lastIndexOf(".");
			if(dotIndex > 0)
			{
				ext2 = typesInArray[i].substring(dotIndex);
				ext2 = ext2.toLowerCase();
				if(ext == ext2 || ext2 == ".*")
					return true;
				else if(ext2.indexOf("?",0) > 0 && (ext.length == ext2.length))
				{					
					questionIndex = ext2.indexOf("?",0);			
					var ext3:String = "";
					var ext4:String = ext2;
					var j:Number = 0;
					while(questionIndex > 0)
					{						
						oneChar = ext.charAt(questionIndex);						
						ext3 = "";
						for(j = 0; j < ext.length; j++)
							if(j != questionIndex)
								ext3 += ext4.charAt(j);
							else
								ext3 += ext.charAt(j);
						ext4 = ext3;
						questionIndex = ext4.indexOf("?",questionIndex+1);
					}	
					if(ext == ext3.toLowerCase())
						return true;
				}
			}
		}
		return false;
	}
	return true;
}

function getFileTypesAsArray():Array
{
	var i:Number = 0;
	var j:Number = 0;
	var newType:Array;
	var retArray:Array = new Array();	
	for(i = 0; i < allTypes.length; i++)
	{
		newType = new Array();
		if(allTypes[i].extension != undefined)
		{
			newType = allTypes[i].extension.split(";");
			for(j = 0; j < newType.length; j++)
				retArray.push(newType[j]);				
		}
	}
	return retArray;
}

function generateUserFriendlyFileTypesString():Void
{
	var i:Number = 0;	
	var typesInArray:Array;
	userFriendlyTypes = "";
	typesInArray = getFileTypesAsArray();
	for(i = 0; i < typesInArray.length; i++)
	{		
		userFriendlyTypes += typesInArray[i];
		if(i != (typesInArray.length-1))
			userFriendlyTypes += ', ';	
	}
}

//Function like String.Replace in VB.
function strReplace(str, search:String, toreplace:String)
{
	if(str==undefined)
		return null;
	var upSearch:String = search.toUpperCase();
	var upStr:String = str.toUpperCase();
	var pos:Number;
	var retval:String=str;
	while((pos=upStr.lastIndexOf(upSearch))!=-1)
	{
		retval = retval.substr(0,pos) + toreplace + retval.substring(pos+search.length,retval.length);
		upStr = retval.toUpperCase();
	}
	return retval;
}

//Function removes carriage returns in begin and end of string.
function trim(str, defvalue:String)
{ 
	var defretvalue:String = defvalue;
	if(defvalue==undefined)
		defretvalue = null;
	if(str==null)
		return strReplace(defretvalue,"<br>",newline);
	str = strReplace(str,"lt;","<");
	str = strReplace(str,"qt;",">");
	var code =0;
	var st, end;
	st=0;
	end=str.length;
	for(var i = 0; i < str.length; i++)
	{
		code =str.charCodeAt(i);
		if(code != 13 && code != 9 && code != 32 && code != 10) 
			break;
		st = i+1;
	}
	for(var i = str.length-1; i >= 0; i--)
	{
		code =str.charCodeAt(i);
		if(code != 13 && code != 9 && code != 32 && code != 10) 
			break;
		end = i;
	}
	if(str.substring(st, end)=="")		
		return strReplace(defretvalue,"<br>",newline);	
	return strReplace(str.substring(st, end),"<br>",newline);
}

function trimbool(val: Object, defvalue:Boolean):Boolean
{
	var defretvalue:Boolean = defvalue;
	if(defvalue==undefined)
		defretvalue = false;
	if(val==undefined) 
		return defretvalue;
	var trval:String = trim(val.toString()).toUpperCase();
	if(trval=="YES" || trval=="TRUE")
		return true;
	if(trval=="NO" || trval=="FALSE")
		return false;
	return defretvalue;	
}

function triminteger(val: Object, defvalue:Number):Number
{
	var defretvalue:Number = defvalue;
	if(defvalue==undefined)
		defretvalue = -1;
	if(val==undefined) 
		return defretvalue;	
	var trval:String = trim(val.toString());
	if(trval=="")
		return -1;
	var retval:Number = Number(trval);
	if(retval==NaN)
		return -1;
	return retval;	
}

function setColor(color:String, defaultColor:String):String
{	
	colorVal = trim(color, defaultColor);
	if(colorVal.indexOf("#")!=-1)
	  colorVal = strReplace(colorVal, "#", "0x");
	return colorVal;
}

function SetColors()
{
	var new_style:Object = new CSSStyleDeclaration();	
	_global.styles.myStyle = new_style;
	backgroundColor = setColor(backgroundColor,"#F8F6E6");
	mytextColor = setColor(textColor,"#000000");
	fontFamily = trim(fontFamily, "_sans");	
	fontSize = triminteger(fontSize, 12);	
	
	buttonDisabledTextColor = setColor(buttonDisabledTextColor, "#848384");
	buttonDisabledBackgroundColor = setColor(buttonDisabledBackgroundColor, "#f2f2f2");
	buttonBorderColor = setColor(buttonBorderColor, "#919999");
	buttonTextColor = setColor(buttonTextColor, "#0B333C");
	buttonBackgroundColor = setColor(buttonBackgroundColor, "#EFEBEF");
	buttonRollOverBorderColor = setColor(buttonRollOverBorderColor, buttonBorderColor);
	buttonDisabledBorderColor = setColor(buttonDisabledBorderColor, buttonBorderColor);
	
	listBackgroundColor = setColor(listBackgroundColor, backgroundColor);
	listTextColor = setColor(listTextColor, "#000000");
	listTextSelectedColor = setColor(listTextSelectedColor, "#005F33");
	listTextRollOverColor = setColor(listTextRollOverColor, "#2B333C");
	listSelectionColor = setColor(listSelectionColor, "#CDFFC1");
	listRollOverColor = setColor(listRollOverColor, "#E3FFD6");
	listUseRollOver = trimbool(listUseRollOver, true);
	listUploadedColor =  setColor(listUploadedColor, "#F0ECC8");
	progressBarColor = setColor(progressBarColor, "#00ff00");
	
	_root.opaqueBackground = parseInt(backgroundColor,16);	
	_global.styles.myStyle.setStyle("color", mytextColor);
	_global.styles.myStyle.setStyle("fontFamily", fontFamily); 
	_global.styles.myStyle.setStyle("fontSize", fontSize);
	_global.styles.myStyle.setStyle("disabledColor", buttonDisabledTextColor);
	_global.styles.myStyle.setStyle("backgroundColor", buttonBackgroundColor);
	_global.styles.myStyle.setStyle("buttonBorderColor", buttonBorderColor);
	_global.styles.myStyle.setStyle("buttonDisabledColor", buttonDisabledBackgroundColor);
	_global.styles.myStyle.setStyle("buttonDisabledBorderColor", buttonDisabledBorderColor);
	_global.styles.myStyle.setStyle("buttonRollOverBorderColor", buttonRollOverBorderColor);
	
	applyStyle(true);
	applyButtonTextColor();
	
	uploadFilesList.setStyle("backgroundColor", listBackgroundColor);	
	uploadFilesList.setStyle("color", listTextColor);
	uploadFilesList.setStyle("textSelectedColor", listTextSelectedColor);
	uploadFilesList.setStyle("textRollOverColor", listTextRollOverColor);
	uploadFilesList.setStyle("selectionColor", listSelectionColor);
	uploadFilesList.setStyle("rollOverColor", listRollOverColor);
	uploadFilesList.setStyle("useRollOver", listUseRollOver);
		
	uploadProgressBar.setStyle("fontWeight", "normal");
	uploadProgressBar.setStyle("themeColor", progressBarColor);		
}

function applyStyle(toButtons:Boolean)
{	
	browseLabel.setStyle("styleName", "myStyle");
	percentLabel.setStyle("styleName", "myStyle");	
	uploadFilesList.setStyle("styleName", "myStyle");	
	uploadProgressBar.setStyle("styleName", "myStyle");		 
	if(toButtons)
	{		
		browseButton.setStyle("styleName", "myStyle");
		clearListButton.setStyle("styleName", "myStyle");
		uploadButton.setStyle("styleName", "myStyle");	
		cancelButton.setStyle("styleName", "myStyle");	
		removeButton.setStyle("styleName", "myStyle");			
	}
}

function applyButtonTextColor()
{
	browseButton.setStyle("color", buttonTextColor);
	clearListButton.setStyle("color", buttonTextColor);
	uploadButton.setStyle("color", buttonTextColor);	
	cancelButton.setStyle("color", buttonTextColor);
	removeButton.setStyle("color", buttonTextColor);	
}

function setParams()
{		
	SetColors();
	
	maxFileCount = Number(trim(maxFileCount, "-1"));
	maxFileSize = Number(trim(maxFileSize, "-1"));
	maxFileSizeTotal = Number(trim(maxFileSizeTotal, "-1"));
	uploadUrl = trim(uploadUrl, "");
	filesToDownload = trim(filesToDownload, "");
	redirectTarget = trim(redirectTarget,"_self");
	redirectUrl = trim(redirectUploadUrl, "");
	fileTypes = trim(fileTypes, "");
	removeUploadedFilesOnCancel = trimbool(removeUploadedFilesOnCancel, false);
	cancelImmediately = trimbool(cancelImmediately, false);
	
	_global.funcPrefix = trim(javaScriptEventsPrefix, "MultiPowUpload");
	_global.IOErrorMessage = trim(ioErrorMessage, "An IO Error occurred. May be you running MultiPowUpload locally (you need to open HTML file from web server i.e http://www.yourserver.com/example.html!) or if you trying to use HTTPS (SSL) you need to use \"uploadUrl\" parameter format like \"http://www.yoursite.com:443/uploadfiles.aspx\"");
	_global.SecurityErrorMessage = trim(securityErrorMessage, "An Security Error, '<ERRORMESSAGE>' occurred. May be you trying to upload/download files outside current domain (See \"Cross Domain Security\" section in manual)" );
	_global.HttpErrorMessage = trim(httpErrorMessage, "<center>HTTP Error, '<ERRORCODE>' occurred. <DESCRIPTION> <br> Please see <font color='#0000FF'><a title='Error description' target='_blank' href='<W3WLINK>'><W3WLINK></a></font> error code definitions for more information. </center>");
	fileListPattern = trim(fileListPattern, "<FILENAME> (<SIZE>)");
	dateFormatString = trim(dateFormatString, "d.m.Y H:i");
	//ADDED 08.05.2007 BEGIN
	fileSizeExceedMessage = trim(fileSizeExceedMessage,"Only files less than <MAXFILESIZE> Kb are allowed. <COUNTINVALIDFILES> files were ignored!");
	fileSizeTotalExceedMessage = trim(fileSizeTotalExceedMessage,"Total files size should be less than <MAXFILESIZETOTAL> Kb. <COUNTINVALIDFILES> files were ignored!");
	filesCountExceedMessage = trim(filesCountExceedMessage,"Only <MAXFILECOUNT> files allowed to upload! <COUNTINVALIDFILES> files were ignored!");
	zeroSizeMessage = trim(zeroSizeMessage,"<COUNTINVALIDFILES> files with zero size were ignored!");
	fileTypeWrongMessage = trim(fileTypeWrongMessage,"Only files with following type: <FILETYPES> allowed to upload! <COUNTINVALIDFILES> files were ignored!");
	//ADDED 08.05.2007 END
	//ADDED 03.06.2007 BEGIN
	sortAscLabel = trim(sortAscLabel, "Sort Asc");			
	sortDescLabel = trim(sortDescLabel, "Sort Desc");			
	sortBySizeLabel = trim(sortBySizeLabel, "Sort by size");			
	sortByNameLabel = trim(sortByNameLabel, "Sort by name");			
	sortByDateLabel = trim(sortByDateLabel, "Sort by date");
	//ADDED 03.06.2007 END
	retryDialogCaption = trim(retryDialogCaption, "Retry upload?");
	retryDialogMessage = trim(retryDialogMessage, "Some files was not uploaded. Do you want to try upload again?");
	retryDialogYesLabel = trim(retryDialogYesLabel, "Yes");
	retryDialogNoLabel = trim(retryDialogNoLabel, "No");
	
	progressBarVis =trimbool(progressBarVisible, true);

	labelUploadVis = trimbool(labelUploadVisible, true);
	browseLabel._visible=labelUploadVis;
	//browseLabel.html = true;
	
	browseButtonVis = trimbool(browseButtonVisible, true);
	browseButton._visible=browseButtonVis;
	
	removeButtonVis = trimbool(removeButtonVisible, true);
	removeButton._visible=removeButtonVis;
	
	clearButtonVis = trimbool(clearButtonVisible, true);
	clearListButton._visible=clearButtonVis;
	
	uploadButtonVis = trimbool(uploadButtonVisible, true);
	uploadButton._visible=uploadButtonVis;
	
	browseButtonText = trim(browseButtonText, "Browse...");
	browseButton.label = browseButtonText;	
	
	clearListButtonText = trim(clearListButtonText, "Clear list");
	clearListButton.label = clearListButtonText;
	
	removeButtonText = trim(removeButtonText, "Remove");
	removeButton.label = removeButtonText;		
	
	cancelButtonText = trim(cancelButtonText, "Cancel");
	cancelButton.label = cancelButtonText;
	
	if(showUpload)
		upDownloadStoppedText = trim(progressUploadStoppedText, "Upload stopped");
	else
		upDownloadStoppedText = trim(progressDownloadStoppedText, "Download stopped");
	
	if(showUpload)
		upDownloadCanceledText = trim(progressUploadCanceledText, "Next files upload canceled. Wait...");
	else
		upDownloadCanceledText = trim(progressDownloadCanceledText, "Next files download canceled. Wait...");

	if(showUpload)
		upDownloadButtonText = trim(uploadButtonText, "Upload");
	else
		upDownloadButtonText = trim(downloadButtonText, "Download");
	uploadButton.label = upDownloadButtonText;	
	
	progressMainText = trim(progressMainText, "<PERCENT>% Uploaded (<FILESNUM> files)<PART2DIV><BR>Transfer rate: <RATEVALUE>/sec<BR>Time left: <LEFTMIN> min <LEFTSEC> sec");
	
	if(showUpload)
		labelText = trim(labelUploadText, "Select Files to upload");
	else
		labelText = trim(labelDownloadText, "Select Files to download");
	browseLabel.text = labelText;	
		
	if(showUpload)
		progressUpDownloadingText = trim(progressUploadingText, "Uploading files...");
	else
		progressUpDownloadingText = trim(progressDownloadingText, "Downloading files...");
		
	if(showUpload)
		progressUpDownCompleteText = trim(progressUploadCompleteText, "Upload complete");
	else
		progressUpDownCompleteText = trim(progressDownloadCompleteText, "Download complete");
		
	TotalSizeUpDownText = trim(totalSizeText, "Total files size <SIZE>");

	
	if((showDownload==true) || (browseButtonVis==false && removeButtonVis==false && clearButtonVis==false))	
	{
		var ListHeight:Number=triminteger(filesListHeight,Stage.height-90);
		uploadFilesList.rowHeight = fontSize+6;
		uploadFilesList.rowCount = (ListHeight/uploadFilesList.rowHeight)-1;
		uploadFilesList.setSize(triminteger(filesListWidth,Stage.width-5), ListHeight);
		uploadFilesList._x = triminteger(filesListX,uploadFilesList._x);
		uploadFilesList._y = triminteger(filesListY, 30);
	}
	else
	{
		var ListHeight:Number=triminteger(filesListHeight,Stage.height-120);
		uploadFilesList.rowHeight = fontSize+6;
		uploadFilesList.rowCount = (ListHeight/uploadFilesList.rowHeight)-1;
		uploadFilesList.setSize(triminteger(filesListWidth,Stage.width-5), ListHeight);
		uploadFilesList._x = triminteger(filesListX,uploadFilesList._x);
		uploadFilesList._y = triminteger(filesListY, 61); //uploadFilesList._y
	}
	
	if(labelUploadVis)
	{
		browseLabel.setSize(400,22); //strange but it should be;
		browseLabel.setSize(triminteger(labelUploadWidth,browseLabel._width),triminteger(labelUploadHeight,browseLabel._height));
		browseLabel._x = triminteger(labelUploadX,browseLabel._x);
		browseLabel._y = triminteger(labelUploadY,browseLabel._y);
	}
	
	if(browseButtonVis)
	{
		browseButton.setSize(triminteger(browseButtonWidth,browseButton._width),triminteger(browseButtonHeight,browseButton._height));
		browseButton._x = triminteger(browseButtonX,browseButton._x);
		browseButton._y = triminteger(browseButtonY,browseButton._y);
	}
	
	if(removeButtonVis)
	{
		removeButton.setSize(triminteger(removeButtonWidth,removeButton._width),triminteger(removeButtonHeight,removeButton._height));
		removeButton._x = triminteger(removeButtonX,removeButton._x);
		removeButton._y = triminteger(removeButtonY,removeButton._y);
	}
	
	if(clearButtonVis)
	{
		clearListButton._width = triminteger(clearListButtonWidth,clearListButton._width);
		clearListButton._height = triminteger(clearListButtonHeight,clearListButton._height);
		clearListButton._x = triminteger(clearListButtonX,Stage.width-105);
		clearListButton._y = triminteger(clearListButtonY,clearListButton._y);
	}
	
	if(uploadButtonVis)
	{
		uploadButton.setSize(triminteger(uploadButtonWidth,uploadButton._width),triminteger(uploadButtonHeight,uploadButton._height));
		uploadButton._x = triminteger(uploadButtonX,uploadButton._x);
		uploadButton._y = triminteger(uploadButtonY,Stage.height-45);
	
		cancelButton.setSize(uploadButton._width, uploadButton._height);
		cancelButton._x = uploadButton._x;
		cancelButton._y = uploadButton._y;
	}
	
	if(progressBarVis)
	{
		uploadProgressBar._x = triminteger(progressBarX,uploadProgressBar._x);
		uploadProgressBar.setSize(triminteger(progressBarWidth, Stage.width-uploadProgressBar._x-12),uploadProgressBar._height);
		uploadProgressBar._y = triminteger(progressBarY,Stage.height-55);
	}
	
	percentLabel.setSize(330,60); //strange but it should be;	
	percentLabel.setSize(triminteger(labelInfoWidth,percentLabel._width),triminteger(labelInfoHeight,percentLabel._height));
	percentLabel._x = triminteger(labelInfoX,percentLabel._x);
	percentLabel._y = triminteger(labelInfoY,Stage.height-50);
	//percentLabel.html = true;

	setLink();
}

function setLink():Void
{
	if(_global.isCommercial==false)
	{
		if(_global.hasLink && _global.isTrial)
		{
			PowLink._x = Stage.width-180;
			PowLink._y = Stage.height-20; 
			PowLink.text = '<a title="Multiple files upload component" target="_blank" href="http://www.element-it.com/MultiPowUpload.aspx?CustomerID=trial"><font color="' + textColor + '" face="Verdana"><b>MultiPowUpload 1.7.3 trial</b></font></a>';
		}
		else if(_global.hasLink && !_global.isTrial)
		{
			PowLink._x = Stage.width-160;
			PowLink._y = Stage.height-20; 
			PowLink.text = '<a title="Multiple files upload component" target="_blank" href="http://www.element-it.com/MultiPowUpload.aspx"><font color="' + textColor + '" face="Verdana"><b>MultiPowUpload 1.7.3</b></font></a>';
		}
		else
		{
			PowLink.text = '';
		}
	}
	else
	{
		PowLink._x = Stage.width-160;
		PowLink._y = Stage.height-20; 
		if(_global.hasLink)		
		{
			PowLink.setSize(160,20);
			PowLink.text = '<a title="Multiple files upload component" target="_blank" href="http://www.element-it.com/MultiPowUpload.aspx"><font color="' + textColor + '" face="Verdana"><b>MultiPowUpload 1.7.3</b></font></a>';
		}
		else
		{
			PowLink.setSize(10,10);
			PowLink.text = '<a href="javascript:window.alert(\'Assembly ID is ' + _global.AssemblyID + '\')" >&nbsp;&nbsp;</a>';
			PowLink._x = Stage.width-10;
			PowLink._y = Stage.height-10; 		
		}		
	}
}

function _set(myVar:String, myValue:String) 
{	
	if(isValidParam(trim(myVar)) == true)
	{
		this[myVar] = myValue;	
		SetRuntimeParam(myVar);
	}	
}

function isValidParam(paramName:String):Boolean
{
	for (var i in validParams)
	{		
    	if(validParams[i] == paramName)
			return true;		
	}
	return false;
}

function SetRuntimeParam(param:String)
{
	switch(param)
	{
		//VISIBILITY section begin
		case "labelUploadVisible":
			labelUploadVis = trimbool(labelUploadVisible, true);
			browseLabel._visible=labelUploadVis;	
	 		break;
		case "browseButtonVisible":
			browseButtonVis = trimbool(browseButtonVisible, true);
			browseButton._visible=browseButtonVis;
	 		break;
		case "removeButtonVisible":			
			removeButtonVis = trimbool(removeButtonVisible, true);
			removeButton._visible=removeButtonVis;
	 		break;
		case "clearButtonVisible":
			clearButtonVis = trimbool(clearButtonVisible, true);
			clearListButton._visible=clearButtonVis;
	 		break;
		case "uploadButtonVisible":
			uploadButtonVis = trimbool(uploadButtonVisible, true);
			uploadButton._visible=uploadButtonVis;
	 		break;	
		case "progressBarVisible":
			progressBarVis =trimbool(progressBarVisible, true);
			if(uploadProgressBar.visible == true && progressBarVis == false)
				uploadProgressBar.visible = progressBarVis;
	 		break;	
		//VISIBILITY section end
		//COLORS section begin
		case "backgroundColor":
			backgroundColor = setColor(backgroundColor,"#F8F6E6");		
			_root.opaqueBackground = parseInt(backgroundColor,16);
			break;
		case "textColor":
			mytextColor = setColor(textColor,"#000000");
			_global.styles.myStyle.setStyle("color", mytextColor);
			applyStyle(false);
			break;
		case "buttonTextColor":
			buttonTextColor = setColor(buttonTextColor, "#0B333C");
			applyButtonTextColor();
			break;	
		case "buttonDisabledTextColor":
			buttonDisabledTextColor = setColor(buttonDisabledTextColor, "#848384");
			_global.styles.myStyle.setStyle("disabledColor", buttonDisabledTextColor);
			applyStyle(true);
			break;
		case "buttonDisabledBackgroundColor":
			buttonDisabledBackgroundColor = setColor(buttonDisabledBackgroundColor, "#f2f2f2");
			_global.styles.myStyle.setStyle("buttonDisabledColor", buttonDisabledBackgroundColor);
			applyStyle(true);
			break;
		case "buttonBorderColor":
			buttonBorderColor = setColor(buttonBorderColor, "#919999");
			_global.styles.myStyle.setStyle("buttonBorderColor", buttonBorderColor);
			applyStyle(true);
			break;
		case "buttonBackgroundColor":
			buttonBackgroundColor = setColor(buttonBackgroundColor, "#EFEBEF");
			_global.styles.myStyle.setStyle("backgroundColor", buttonBackgroundColor);
			applyStyle(true);
			break;
		case "buttonRollOverBorderColor":
			buttonRollOverBorderColor = setColor(buttonRollOverBorderColor, buttonBorderColor);
			_global.styles.myStyle.setStyle("buttonRollOverBorderColor", buttonRollOverBorderColor);
			applyStyle(true);
			break;
		case "buttonDisabledBorderColor":
			buttonDisabledBorderColor = setColor(buttonDisabledBorderColor, buttonBorderColor);
			_global.styles.myStyle.setStyle("buttonDisabledBorderColor", buttonDisabledBorderColor);
			applyStyle(true);
			break;
		case "listBackgroundColor":
			listBackgroundColor = setColor(listBackgroundColor, backgroundColor);
			uploadFilesList.setStyle("backgroundColor", listBackgroundColor);
			break;
		case "listTextColor":
			listTextColor = setColor(listTextColor, "#000000");
			uploadFilesList.setStyle("color", listTextColor);
			break;
		case "listTextSelectedColor":
			listTextSelectedColor = setColor(listTextSelectedColor, "#005F33");
			uploadFilesList.setStyle("textSelectedColor", listTextSelectedColor);
			break;
		case "listTextRollOverColor":
			listTextRollOverColor = setColor(listTextRollOverColor, "#2B333C");
			uploadFilesList.setStyle("textRollOverColor", listTextRollOverColor);
			break;
		case "listSelectionColor":
			listSelectionColor = setColor(listSelectionColor, "#CDFFC1");
			uploadFilesList.setStyle("selectionColor", listSelectionColor);
			break;
		case "listRollOverColor":
			listRollOverColor = setColor(listRollOverColor, "#E3FFD6");
			uploadFilesList.setStyle("rollOverColor", listRollOverColor);
			break;
		case "listUploadedColor":
			listUploadedColor =  setColor(listUploadedColor, "#F0ECC8");
			break;
		case "progressBarColor":
			progressBarColor = setColor(progressBarColor, "#00ff00");
			uploadProgressBar.setStyle("themeColor", progressBarColor);	
			break;	
		//COLORS section end
		//TEXT section begin
		case "labelUploadText":
		case "labelDownloadText":
			if(showUpload)
				labelText = trim(labelUploadText, "Select Files to upload");
			else
				labelText = trim(labelDownloadText, "Select Files to download");
			browseLabel.text = labelText;	
			break;	
		case "browseButtonText":
			browseButtonText = trim(browseButtonText, "Browse...");
			browseButton.label = browseButtonText;
			break;	
		case "clearListButtonText":
			clearListButtonText = trim(clearListButtonText, "Clear list");
			clearListButton.label = clearListButtonText;
			break;	
		case "removeButtonText":
			removeButtonText = trim(removeButtonText, "Remove");
			removeButton.label = removeButtonText;		
			break;	
		case "cancelButtonText":
			cancelButtonText = trim(cancelButtonText, "Cancel");
			cancelButton.label = cancelButtonText;
			break;	
		case "progressUploadStoppedText":
		case "progressDownloadStoppedText":
			if(showUpload)
				upDownloadStoppedText = trim(progressUploadStoppedText, "Upload stopped");
			else
				upDownloadStoppedText = trim(progressDownloadStoppedText, "Download stopped");
			break;	
		case "progressUploadCanceledText":
		case "progressDownloadCanceledText":
			if(showUpload)
				upDownloadCanceledText = trim(progressUploadCanceledText, "Next files upload canceled. Wait...");
			else
				upDownloadCanceledText = trim(progressDownloadCanceledText, "Next files download canceled. Wait...");
			break;	
		case "uploadButtonText":
		case "downloadButtonText":
			if(showUpload)
				upDownloadButtonText = trim(uploadButtonText, "Upload");
			else
				upDownloadButtonText = trim(downloadButtonText, "Download");
			uploadButton.label = upDownloadButtonText;				
			break;	
		case "progressMainText":
			progressMainText = trim(progressMainText, "<PERCENT>% Uploaded (<FILESNUM> files)<PART2DIV><BR>Transfer rate: <RATEVALUE>/sec<BR>Time left: <LEFTMIN> min <LEFTSEC> sec");	
			break;
		case "progressUploadingText":
		case "progressDownloadingText":
			if(showUpload)
				progressUpDownloadingText = trim(progressUploadingText, "Uploading files...");
			else
				progressUpDownloadingText = trim(progressDownloadingText, "Downloading files...");
			break;
		case "progressUploadCompleteText":
		case "progressDownloadCompleteText":
			if(showUpload)
				progressUpDownCompleteText = trim(progressUploadCompleteText, "Upload complete");
			else
				progressUpDownCompleteText = trim(progressDownloadCompleteText, "Download complete");
			break;
		case "totalSizeText":
			TotalSizeUpDownText = trim(totalSizeText, "Total files size <SIZE>");
			uploadFilesList.dispatchEvent ({type:"change"});
			break;
		case "sortAscLabel":
			sortAscLabel = trim(sortAscLabel, "Sort Asc");
			sortMenu.customItems[0].caption = sortAscLabel;
			break;
		case "sortDescLabel":
			sortDescLabel = trim(sortDescLabel, "Sort Desc");
			sortMenu.customItems[1].caption = sortAscLabel;
			break;
		case "sortByNameLabel":
			sortByNameLabel = trim(sortByNameLabel, "Sort by name");
			sortMenu.customItems[2].caption = sortByNameLabel;
			break;
		case "sortBySizeLabel":
			sortBySizeLabel = trim(sortBySizeLabel, "Sort by size");
			sortMenu.customItems[3].caption = sortBySizeLabel;
			break;		
		case "sortByDateLabel":
			sortByDateLabel = trim(sortByDateLabel, "Sort by date");
			sortMenu.customItems[4].caption = sortByDateLabel;
			break;		
		//TEXT section end		
		//SIZES and position section begin
		case "labelUploadWidth":
		case "labelUploadHeight":
			browseLabel.setSize(400,22); //strange but it should be;
			browseLabel.setSize(triminteger(labelUploadWidth,browseLabel._width),triminteger(labelUploadHeight,browseLabel._height));
			break;
		case "labelUploadX":
			browseLabel._x = triminteger(labelUploadX,browseLabel._x);
			break;
		case "labelUploadY":
			browseLabel._y = triminteger(labelUploadY,browseLabel._y);
			break;
		case "browseButtonWidth":
		case "browseButtonHeight":
			browseButton.setSize(triminteger(browseButtonWidth,browseButton._width),triminteger(browseButtonHeight,browseButton._height));
			break;
		case "browseButtonX":
			browseButton._x = triminteger(browseButtonX,browseButton._x);
			break;
		case "browseButtonY":
			browseButton._y = triminteger(browseButtonY,browseButton._y);
			break;			
		case "removeButtonWidth":
		case "removeButtonHeight":
			removeButton.setSize(triminteger(removeButtonWidth,removeButton._width),triminteger(removeButtonHeight,removeButton._height));
			break;
		case "removeButtonX":
			removeButton._x = triminteger(removeButtonX,removeButton._x);
			break;
		case "removeButtonY":
			removeButton._y = triminteger(removeButtonY,removeButton._y);
			break;
		case "clearListButtonWidth":
			clearListButton._width = triminteger(clearListButtonWidth,clearListButton._width);
			break;
		case "clearListButtonHeight":
			clearListButton._height = triminteger(clearListButtonHeight,clearListButton._height);
			break;
		case "clearListButtonX":
			clearListButton._x = triminteger(clearListButtonX,Stage.width-105);
			break;
		case "clearListButtonY":
			clearListButton._y = triminteger(clearListButtonY,clearListButton._y);
			break;
		case "uploadButtonWidth":
		case "uploadButtonHeight":
			uploadButton.setSize(triminteger(uploadButtonWidth,uploadButton._width),triminteger(uploadButtonHeight,uploadButton._height));
			cancelButton.setSize(uploadButton._width, uploadButton._height);
			break;
		case "uploadButtonX":
			uploadButton._x = triminteger(uploadButtonX,uploadButton._x);
			cancelButton._x = uploadButton._x;
			break;
		case "uploadButtonY":
			uploadButton._y = triminteger(uploadButtonY,Stage.height-45);
			cancelButton._y = uploadButton._y;
			break;
		case "filesListHeight":
		case "filesListWidth":
			if((showDownload==true) || (browseButtonVis==false && removeButtonVis==false && clearButtonVis==false))	
			{
				var ListHeight:Number=triminteger(filesListHeight,Stage.height-90);
				uploadFilesList.rowHeight = fontSize+6;
				uploadFilesList.rowCount = (ListHeight/uploadFilesList.rowHeight)-1;
				uploadFilesList.setSize(triminteger(filesListWidth,Stage.width-5), ListHeight);
				uploadFilesList._x = triminteger(filesListX,uploadFilesList._x);
				uploadFilesList._y = triminteger(filesListY, 30);
			}
			else
			{
				var ListHeight:Number=triminteger(filesListHeight,Stage.height-120);
				uploadFilesList.rowHeight = fontSize+6;
				uploadFilesList.rowCount = (ListHeight/uploadFilesList.rowHeight)-1;
				uploadFilesList.setSize(triminteger(filesListWidth,Stage.width-5), ListHeight);
			}
			break;
		case "filesListX":
			uploadFilesList._x = triminteger(filesListX,uploadFilesList._x);
			break;
		case "filesListY":
			if((showDownload==true) || (browseButtonVis==false && removeButtonVis==false && clearButtonVis==false))	
				uploadFilesList._y = triminteger(filesListY, 30);
			else
				uploadFilesList._y = triminteger(filesListY, uploadFilesList._y);
			break;
		case "progressBarWidth":
			uploadProgressBar.setSize(triminteger(progressBarWidth, Stage.width-uploadProgressBar._x-12),uploadProgressBar._height);
			break;
		case "progressBarX":
			uploadProgressBar._x = triminteger(progressBarX,uploadProgressBar._x);
			break;
		case "progressBarY":
			uploadProgressBar._y = triminteger(progressBarY,Stage.height-55);
			break;
		case "labelInfoWidth":
		case "labelInfoHeight":
			percentLabel.setSize(330,60); //strange but it should be;	
			percentLabel.setSize(triminteger(labelInfoWidth,percentLabel._width),triminteger(labelInfoHeight,percentLabel._height));
			break;
		case "labelInfoX":
			percentLabel._x = triminteger(labelInfoX,percentLabel._x);
			break;
		case "labelInfoY":
			percentLabel._y = triminteger(labelInfoY,Stage.height-50);
			break;	
		//SIZES and position section end
		//FUNCTION section begin
		case "alertAboutOldversion":
			alertAboutOldversion = trimbool(alertAboutOldversion, true);
			if(testFlashVersion())
				return;
			break;
		case "useExternalInterface":
			//Never fires!
			_global.useExternalInterface = trimbool(useExternalInterface, false);
			break;
		case "fontFamily":
			fontFamily = trim(fontFamily, "_sans");	
			_global.styles.myStyle.setStyle("fontFamily", fontFamily); 				
			applyStyle(false);
			break;
		case "fontSize":
			fontSize = triminteger(fontSize, 12);	
			_global.styles.myStyle.setStyle("fontSize", fontSize);
			applyStyle(false);
			break;
		case "listUseRollOver":
			listUseRollOver = trimbool(listUseRollOver, true);
			uploadFilesList.setStyle("useRollOver", listUseRollOver);
			break;
		case "uploadUrl":
			uploadUrl = trim(uploadUrl, "");
			checkSubmitFlash();
			break;
		case "redirectUploadUrl":
			redirectUrl = trim(redirectUploadUrl, "");
			break;
		case "fileTypes":
			fileTypes = trim(fileTypes, "");
			if(showUpload)
				parseFileTypes();					
			break;
		case "maxFileSize":
			maxFileSize = Number(trim(maxFileSize, "-1"));
			break;
		case "maxFileCount":
			maxFileCount = Number(trim(maxFileCount, "-1"));
			break;
		case "maxFileSizeTotal":
			maxFileSizeTotal = Number(trim(maxFileSizeTotal, "-1"));
			break;
		case "filesToDownload":
			filesToDownload = trim(filesToDownload, "");
			if(showDownload)
				runDownloadInterface()
			break;
		case "imageToLoad":
			if(showLoader)
				runLoaderInterface();
			break;
		case "downloadMode":			
			if(trimbool(downloadMode, false) != showDownload)
			{
				showDownload = trimbool(downloadMode, false);	
				if(showDownload == true)
				{					
					showLoader = false;
					loaderMode = false;				
				}
				runInterafce(false);
			}
			break;
		case "loaderMode":
			if(showLoader != trimbool(loaderMode, false))
			{				
				showLoader = trimbool(loaderMode, false);
				if(showLoader == true)				
				{
					showDownload = false;
					downloadMode = false;
				}
				runInterafce(false);
			}
			break;
		//FUNCTION section end
		//MESSAGES section begin
		//ADDED 08.05.2007 BEGIN
		case "fileSizeExceedMessage":
			fileSizeExceedMessage = trim(fileSizeExceedMessage,"Only files less than <MAXFILESIZE> Kb are allowed. <COUNTINVALIDFILES> files were ignored!");
			break;
		case "fileSizeTotalExceedMessage":
			fileSizeTotalExceedMessage = trim(fileSizeTotalExceedMessage,"Total files size should be less than <MAXFILESIZETOTAL> Kb. <COUNTINVALIDFILES> files were ignored!");
			break;
		case "filesCountExceedMessage":
			filesCountExceedMessage = trim(filesCountExceedMessage,"Only <MAXFILECOUNT> files allowed to upload! <COUNTINVALIDFILES> files were ignored!");
			break;
		case "zeroSizeMessage":
			zeroSizeMessage = trim(zeroSizeMessage,"<COUNTINVALIDFILES> files with zero size were ignored!");
			break;	
		case "fileTypeWrongMessage":
			fileTypeWrongMessage = trim(fileTypeWrongMessage,"Only files with following type: <FILETYPES> allowed to upload! <COUNTINVALIDFILES> files were ignored!");
			break;	
		//ADDED 08.05.2007 END	
		//MESSAGES section end
		//ADDED 07.06.2007 BEGIN
		case "showIOError":
			_global.showIOError = trimbool(showIOError, false);
			break;
		case "numberRetry":
			_global.numberRetry = triminteger(numberRetry, 3);
			break;	
		//ADDED 07.06.2007 END
		//ADDED 14.06.2007 BEGIN
		case "retryDialogCaption":
			retryDialogCaption = trim(retryDialogCaption, "Retry upload?");
			break;	
		case "retryDialogMessage":
			retryDialogMessage = trim(retryDialogMessage, "Some files was not uploaded. Do you want to try upload again?");
			break;	
		case "retryDialogYesLabel":
			retryDialogYesLabel = trim(retryDialogYesLabel, "Yes");
			break;	
		case "retryDialogNoLabel":
			retryDialogNoLabel = trim(retryDialogNoLabel, "No");
			break;		
		//ADDED 14.06.2007 END
		case "showLink":
			if(_global.isCommercial)
				_global.hasLink = trimbool(showLink, _global.hasLink);
			setLink();
			break;	
		case "redirectTarget":
			redirectTarget = trim(redirectTarget,"_self");
			break;	
		case "fileListPattern":
			fileListPattern = trim(fileListPattern, "<FILENAME> (<SIZE>)");
			uploadFilesList.dispatchEvent ({type:"change"});
			break;
		case "dateFormatString":
			dateFormatString = trim(dateFormatString, "d.m.Y H:i");
			uploadFilesList.dispatchEvent ({type:"change"});
			break;
		case "javaScriptEventsPrefix":
			_global.funcPrefix = trim(javaScriptEventsPrefix, "MultiPowUpload");
			break;
		case "removeUploadedFilesOnCancel":
			removeUploadedFilesOnCancel = trimbool(removeUploadedFilesOnCancel, false);
			break;
		case "removeUploadedFilesOnCancel":
			cancelImmediately = trimbool(cancelImmediately, false);
			break;
	}
}

function showAlert (titleStr:String, messageStr:String, isQuestion:Boolean):Void
{
	messageStr += "\t\r\r\r";	
	/*Alert.yesLabel = "Ok";		
	Alert.show (messageStr, titleStr, Alert.OK,null,null,null, Alert.OK);*/
	if(myWindow == null)
	{	
	   myWindow = mx.managers.PopUpManager.createPopUp(this, Window, false, {title:titleStr, closeButton:true});
	   myWindow.setSize(2*Stage.width/3, 2*Stage.height/3);
	   myWindow.move(Stage.width/2-myWindow.width/2, Stage.height/2-myWindow.height/2);   
	   //myWindow.setStyle("backgroundColor","0xFF0000");
	   txt = myWindow.createClassObject(TextArea, "txt",-1);	   
	   txt.html = true;	 
	   txt.hScrollPolicy = "off";
	   txt.wordWrap = true;
	   txt.text = messageStr;	   
	   txt.editable = false;
	   txt._y = 30;
	   txt._x = 3;
	   txt.setSize(myWindow.width-6, myWindow.height-65);
	  	  	 	   
	   btn = myWindow.createClassObject(Button, "btn",-2);
	   if(isQuestion == true)
	   {
	  	   btn._x = myWindow.width/2- btn.width-5;
		    btn.label = retryDialogYesLabel;
	   }
	   else
	   {
		   btn._x = myWindow.width/2- btn.width/2;
		   btn.label = "OK";
	   }
	   btn._y = myWindow.height-30;
	   
	   if(isQuestion == true)
	   {
		    btnNo = myWindow.createClassObject(Button, "btnNo",-3);
	   		btnNo._x = myWindow.width/2+5;
	   		btnNo._y = myWindow.height-30;
	  		btnNo.label = retryDialogNoLabel;
	   }
	   	  
	   eventListener=new Object();	  
	   eventListener.click= function(evt) 
	   {		   	   
		   myWindow.deletePopUp();
		   myWindow.destroyObject();
		   myWindow = null;
	       if(isQuestion == true)
		   	 Redirect();
	   }	
	   
	   okListener=new Object();	  
	   okListener.click= function(evt) 
	   {		   	   
		   myWindow.deletePopUp();
		   myWindow.destroyObject();
		   myWindow = null;
		   if(isQuestion == true)
		   	 uploadButton.dispatchEvent ({type:"click"});
	   }	
	   
	   myWindow.addEventListener("click",eventListener);
	   if(isQuestion == true)
		   btnNo.addEventListener("click",eventListener);
	   btn.addEventListener("click",okListener);
	}	
}
/*
var askForContinueClickHandler:Function = function (evt_obj:Object)
{
	if (evt_obj.detail == Alert.OK)
	 	showAlert("hi", "ok");
	else if (evt_obj.detail == Alert.NO)
		showAlert("hi", "no");
};
function askForContinueUpload () 
{
	var message:String = "Whould you like to continue upload unuploaded \t\rfiles or upload all files again?\t\r\r\r";
	Alert.buttonWidth = 100;
	Alert.yesLabel = "Continue";	
	Alert.noLabel = "Start again";
	Alert.show (message, "Alert", Alert.OK | Alert.NO,null, askForContinueClickHandler, null, Alert.OK)

};
*/
function mytrace () 
{
	Alert.show(arguments.join (" : "));
};

function buttonChanged (eventObj:Object) 
{
	switch (eventObj.target) 
	{
	
		case browseButton:			   
			clearbackgroundlist();
			testFlashVersion();
			var res:Boolean=null;
			if(eventObj.fileTypes!=null)
				res = uploadRefList.browse (eventObj.fileTypes);
			else
				res = uploadRefList.browse (allTypes);
			if(res==false)
					showAlert ("Error", "Dialog box is not displayed due to another browse session is already in progress, or if you use the typelist parameter but fail to provide a description or extension string in any element in the array.");
			uploadFilesList.dispatchEvent ({type:"change"});			   
			break;
		
		case clearListButton:			
			uploadFilesList.dataProvider = [];		
			uploadFilesList.dispatchEvent ({type:"change"});			
			//Siroshka
			//uploadProgressBar.visible = false;
			//
			break;
		case cancelButton:
			_global.tocancel = true;
			cancelButton.visible=false;
			if(uploadButtonVis)
				uploadButton.visible=true;
			//ADDED 03.04.2007 BEGIN			
			browseButton.enabled = true;
			//For Matt Williams
			if(cancelImmediately)
				globalUploadQueue.cancel();
			//ADDED 03.04.2007 END
			//Siroshka
			//removeButton.enabled = true;
			//clearListButton.enabled = true;
			//
			break;
		case uploadButton:	
			//Add event before upload start
			if(_global.useExternalInterface && ExternalInterface.available)
				if(showDownload==true)
					ExternalInterface.call(_global.funcPrefix + "_onBeforeStart", "download");					
				else
					ExternalInterface.call(_global.funcPrefix + "_onBeforeStart", "upload");
			progressmode = true;			
			if(uploadButtonVis)
				cancelButton.visible = true;
			uploadButton.visible = false;
			//ADDED 03.04.2007 BEGIN
			//browseButton.enabled = false;
			//ADDED 03.04.2007 END
			
			//Siroshka
			//removeButton.enabled = false;
			//clearListButton.enabled = false;
			//
			_global.tocancel = false;
			
			clearbackgroundlist();			
			testFlashVersion();
			var newUploadQueue;
			if(eventObj.URL!=null)
				newUploadQueue = newUploadQueueClass(eventObj.URL);
			else
				newUploadQueue = newUploadQueueClass(uploadUrl);
			globalUploadQueue = newUploadQueue;
			if(showDownload==true)
			{
				var newArray:Array =  new Array();
				if(eventObj.indeces!=null)
				{
					var i:Number;
					var item:Object;
					for(i=0; i<eventObj.indeces.length; i++)
					{
						item = uploadFilesList.getItemAt(eventObj.indeces[i]);
						if(item!=undefined)
							newArray[i] = item;
					}
					newUploadQueue.start (newArray, "download");
				}
				else
				{
					if(uploadFilesList.selectedItems!=null)
					{
						newUploadQueue.start(uploadFilesList.selectedItems, "download");
					}
					else
					{										
						newUploadQueue.start(uploadFilesList.dataProvider, "download");
					}
				}
			}
			else
			{				
				var newArray:Array =  new Array();
				if(eventObj.indeces!=null)
				{
					var i:Number;
					var item:Object;
					for(i=0; i<eventObj.indeces.length; i++)
					{
						item = uploadFilesList.getItemAt(eventObj.indeces[i]);
						if(item!=undefined)
							newArray[i] = item;
					}
					newUploadQueue.start (newArray, "upload");
				}
				else
					newUploadQueue.start (uploadFilesList.dataProvider, "upload");				
			}
			break;
		case removeButton:	
			//clearbackgroundlist();
			if(eventObj.index!=null)
			{
				uploadFilesList.removeItemAt(eventObj.index);
			}
			else
			{
				while(uploadFilesList.selectedIndices!=null)
				{
					uploadFilesList.removeItemAt(uploadFilesList.selectedIndices[0]);
				}
			}
			uploadFilesList.dispatchEvent ({type:"change"});
			_global.listchanged = true;
			//newUploadQueue.listWasModifed(uploadFilesList.dataProvider);
			break;
	};
};

function clearbackgroundlist()
{
	var i:Number;
	for(i=0;i<uploadFilesList.length; i++)
		uploadFilesList.setPropertiesAt(i, {backgroundColor: listBackgroundColor});	
}

function NumberRound(svalue:Number, pointafterdigit:Number):Number
{
	var retval, i, afterdigitpart, diff, diffafter:Number;
	if(svalue>=0)
		retval = Math.floor(svalue);
	else
		retval = Math.floor(svalue) + 1;
	afterdigitpart = svalue - retval;
	for(i=1; i<=pointafterdigit; i++)
	{		
		diff = Math.floor(afterdigitpart * Math.pow(10,i));
		diffafter = diff/Math.pow(10,i);
		retval += diffafter;
		afterdigitpart -= diffafter;
	}
	return retval;
}

function Redirect():Void
{
	var redObj = new LoadVars();	
	if(_global.sendedFiles!=null)
	{
		var i:Number;
		for(i=0; i<_global.sendedFiles.length; i++)				
		{				
				redObj["MultiPowUploadFileName_" + i] = sendedFiles[i].name;
				redObj["MultiPowUploadFileSize_" + i] = sendedFiles[i].size;	
				redObj["MultiPowUploadFileDate_" + i] = sendedFiles[i].modificationDate.getTime();	
		}
	}
	
	if(_global.unsendedFiles!=null)
	{
		var i:Number;
		for(i=0; i<_global.unsendedFiles.length; i++)				
		{
			redObj["MultiPowUploadUnuploadedFileName_" + i] = _global.unsendedFiles[i].name;	
			redObj["MultiPowUploadUnuploadedFileSize_" + i] = _global.unsendedFiles[i].size;			
			redObj["MultiPowUploadUnuploadedFileDate_" + i] = _global.unsendedFiles[i].modificationDate.getTime();
		}
	}
	//clear Files state
	_global.sendedFiles = new Array();
	_global.unsendedFiles = new Array();
	if(redirectUrl!=null && redirectUrl!="")			
		redObj.send(redirectUrl, redirectTarget, "POST");		
	
}

function onCompleteCheck():Void
{
	/*var retryUpload:Boolean = false;
	var newFilesList:Array = filesList;
	if(filesList!=null)
	{
		var i:Number;
		for(i=0; i<newFilesList.length; i++)	
			if(isUploaded(newFilesList[i]))				
				newFilesList.splice(i,1);			
	}*/
	//Build list of unuploaded files
	//uploadFilesList.dataProvider = uploadFilesList.dataProvider.concat(newFilesList);
	//If have unuploaded files, then ask to user
	if(_global.unsendedFiles!= null && _global.unsendedFiles.length>0)
	{
		uploadFilesList.dataProvider = uploadFilesList.dataProvider.concat(unsendedFiles);
		retryUpload = showAlert (retryDialogCaption, retryDialogMessage, true);
	}
	else
		Redirect();
	 
}

/*function isUploaded(fileRef:FileReference):Boolean
{
	if(_global.unsendedFiles!=null)
	{
			var i,j :Number;
			for(i=0; i<_global.unsendedFiles.length; i++)								
				if(_global.unsendedFiles[i] == fileRef)
					return false;			
	}
	return true;
}*/

//For Matt Williams 
function removeUploadedFilesFromList()
{
	if(_global.sendedFiles!=null)
		for(i=0; i<_global.sendedFiles.length; i++)				
			for(j=0; j<uploadFilesList.dataProvider.length; j++)
				if(_global.sendedFiles[i] == uploadFilesList.dataProvider[j])
					uploadFilesList.removeItemAt(j);
}

function uploadQueueChanged (eventObj:Object) 
{
	switch (eventObj.type) 
	{
	
		case "start":		
			if(progressBarVis==true)
			{
				if(!(eventObj.proctype=="download" && showDownload==false))
				{
					totalfiles = uploadFilesList.dataProvider.length;
					success = "0";
					broken = "0";
					if(_global.sendedFiles != null)
						success = _global.sendedFiles.length;
					if(_global.unsendedFiles != null)
						broken = _global.unsendedFiles.length;		
					uploadProgressBar.indeterminate = false;
					uploadProgressBar.setProgress (0, 100);		
					uploadProgressBar.visible = true;
					var pattern: String = progressMainText.substring(0, progressMainText.toUpperCase().indexOf("<PART2DIV>"));
					pattern = strReplace(pattern, "<PERCENT>", "0");
					pattern = strReplace(pattern, "<FILESNUM>", "0");
					pattern = strReplace(pattern, "<FILESTOUPLOADCOUNT>", totalfiles);
					pattern = strReplace(pattern, "<SUCCESSCOUNT>", success);
					pattern = strReplace(pattern, "<FAILCOUNT>", broken);			
					pattern = strReplace(pattern, "<BR>", newline);
					percentLabel.text = pattern + "\r" + progressUpDownloadingText;
					percentLabel.visible = true;
				}
			}
			break;
		
		case "progress":		
			if(progressBarVis==false)
				break;	
			if(eventObj.proctype=="download" && showDownload==false)
				break;			
			var rateLable, perUploaded, minLeft, secLeft, percent, speedLabel, rateLable,pattern: String;
			if(eventObj.percent>100 || eventObj.percent<0)
			{
				perUploaded = "Unknown";
				timeLeft = "Unknown";
				uploadProgressBar.indeterminate=true;
			}
			else
			{
				uploadProgressBar.indeterminate = false;								
				uploadProgressBar.setProgress (eventObj.percent, 100);				
				perUploaded = String(Math.floor(eventObj.percent));
				minLeft = String(Math.floor(eventObj.timeLeft/60));
				secLeft = String(Math.floor(eventObj.timeLeft)-Math.floor(Math.floor(eventObj.timeLeft)/60)*60);
			}
			if(eventObj.transferRate<0)
			{
			   rateLable = "Unknown";
			   speedLabel = " bytes";	
			}
			else if(eventObj.transferRate > 1024)
			{			   
			   rateLable = String(NumberRound(eventObj.transferRate/1024,2));
			   speedLabel = " MB";
			}		
			else
			{
				speedLabel = " KB";			
				rateLable = String(NumberRound(eventObj.transferRate, 2));
			}
			pattern = progressMainText;
			totalfiles = uploadFilesList.dataProvider.length;
			success = "0";
			broken = "0";
			if(_global.sendedFiles != null)
				success = _global.sendedFiles.length;
			if(_global.unsendedFiles != null)
				broken = _global.unsendedFiles.length;			
			if(_global.tocancel==false)
			{
				pattern = strReplace(pattern, "<FILESTOUPLOADCOUNT>", totalfiles);
				pattern = strReplace(pattern, "<SUCCESSCOUNT>", success);
				pattern = strReplace(pattern, "<FAILCOUNT>", broken);			
				pattern = strReplace(pattern, "<PERCENT>", perUploaded);
				pattern = strReplace(pattern, "<FILESNUM>", eventObj.uploadedFiles);
				pattern = strReplace(pattern, "<PART2DIV>", "");			
				pattern = strReplace(pattern, "<RATEVALUE>", rateLable + speedLabel);
				pattern = strReplace(pattern, "<LEFTMIN>", minLeft);
				pattern = strReplace(pattern, "<LEFTSEC>", secLeft);
				pattern = strReplace(pattern, "<BR>", newline);				
			}
			else
			{
				pattern = progressMainText.substring(0, progressMainText.toUpperCase().indexOf("<PART2DIV>"));
				pattern = strReplace(pattern, "<PERCENT>", perUploaded);
				pattern = strReplace(pattern, "<FILESNUM>", eventObj.uploadedFiles);
				pattern = strReplace(pattern, "<FILESTOUPLOADCOUNT>", totalfiles);
				pattern = strReplace(pattern, "<SUCCESSCOUNT>", success);
				pattern = strReplace(pattern, "<FAILCOUNT>", broken);			
				pattern = strReplace(pattern, "<BR>", newline);			
				pattern += "\r" + upDownloadCanceledText;
			}
			percentLabel.text = pattern;
			break; 
		case "complete":
			totalfiles = uploadFilesList.dataProvider.length;
			success = "0";
			broken = "0";
			if(_global.sendedFiles != null)
				success = _global.sendedFiles.length;
			if(_global.unsendedFiles != null)
				broken = _global.unsendedFiles.length;	
			if(eventObj.isabs==true)
			{				
				cancelButton.visible=false;
				if(uploadButtonVis)
					uploadButton.visible=true;
				
				if(progressBarVis==true)
				{
					if(!(eventObj.proctype=="download" && showDownload==false))
					{
						uploadProgressBar.indeterminate = false;
						uploadProgressBar.setProgress (100, 100);
						var pattern: String = progressMainText.substring(0, progressMainText.toUpperCase().indexOf("<PART2DIV>"));
						pattern = strReplace(pattern, "<PERCENT>", "100");
						pattern = strReplace(pattern, "<FILESNUM>", eventObj.uploadedFiles);
						pattern = strReplace(pattern, "<FILESTOUPLOADCOUNT>", totalfiles);
						pattern = strReplace(pattern, "<SUCCESSCOUNT>", success);
						pattern = strReplace(pattern, "<FAILCOUNT>", broken);			
						pattern = strReplace(pattern, "<BR>", newline);
						percentLabel.text = pattern + "\r" + progressUpDownCompleteText; 
					}
				}
				uploadButton.enabled = true;
				//ADDED 03.04.2007 BEGIN			
				browseButton.enabled = true;
				//ADDED 03.04.2007 END
				//Siroshka
				//removeButton.enabled = true;
				//clearListButton.enabled = true;
				//
				if(showDownload==false)	
					clearListButton.dispatchEvent ({type:"click"});
				//Redirect(eventObj.filesList);
				onCompleteCheck();
				progressmode = false;
			}
			else if(eventObj.isclosed==true)
			{				
				progressmode = false;
				if(progressBarVis==true)
				{
					var perUploaded:String;
					if(Math.floor(eventObj.percent)>100 || Math.floor(eventObj.percent)<0)
						perUploaded = "Unknown";
					else
						perUploaded = String(Math.floor(eventObj.percent));
					var pattern: String = progressMainText.substring(0, progressMainText.toUpperCase().indexOf("<PART2DIV>"));
					pattern = strReplace(pattern, "<PERCENT>", perUploaded);
					pattern = strReplace(pattern, "<FILESNUM>", eventObj.uploadedFiles);
					pattern = strReplace(pattern, "<FILESTOUPLOADCOUNT>", totalfiles);
					pattern = strReplace(pattern, "<SUCCESSCOUNT>", success);
					pattern = strReplace(pattern, "<FAILCOUNT>", broken);			
					pattern = strReplace(pattern, "<BR>", newline);
					percentLabel.text = pattern + "\r" + upDownloadStoppedText;	
				}
				//For Matt Williams
				if(removeUploadedFilesOnCancel)
					removeUploadedFilesFromList();
			}
			else
			{
				uploadFilesList.setPropertiesAt(eventObj.index, {backgroundColor:listUploadedColor});			
			}
			break;
		case "error":			
			cancelButton.visible = false;
			if(uploadButtonVis)
				uploadButton.visible = true;
			showAlert ("Error", eventObj.info);
			//ADDED 03.04.2007 BEGIN			
			browseButton.enabled = true;
			//ADDED 03.04.2007 END
			//Siroshka
			//removeButton.enabled = true;
			//clearListButton.enabled = true;
			//
			break;		
	};
};

main ();