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

import mx.utils.Delegate;
import flash.net.*;
import mx.events.*;
import mx.controls.Alert;
import flash.external.ExternalInterface;
import main
class UploadQueue 
{
	public static var symbolName:String = "UploadQueue";
	static private var classRegistered = EventDispatcher.initialize (UploadQueue.prototype);

	private var files:Array = null;
	private var currentFile:Number = null;
	private var totalSize:Number = null;
	private var uploadedBytes:Number = null;
	private var	currentFileUploadedBytes:Number = null;
	private var uploadedFiles:Number = null;
	private var prevUploadedBytes:Number = null;
	private var type:String = null;
	private var fileReference:FileReference;
	public var url = "";
	private var startTime:Date = null;
	// EventDispatcher mixin methods
	public var addEventListener:Function;
	public var removeEventListener:Function;
	public var dispatchEvent:Function;
	private var lastPerUploaded:Number;
	private var cancelImmidiate:Boolean = false;
	private var uploadCompleteTimer:Number;
	private var retry:Number = 0;
	private var uploadTimeoutId:Number = null;
	private var listener:Object = new Object();

	public function UploadQueue (url:String) 
	{
		super ();
		this.url = url;		
	};

	public function toString ():String 
	{
		return "[object UploadQueue]";
	};
	
	//For Matt Williams
	public function cancel()
	{
		if(fileReference != null && _global.tocancel==true)
		{
			cancelImmidiate = true;
			fileReference.cancel();		
			dispatchEvent ({type:"complete",proctype:this.type, isabs:false, isclosed:true, percent:lastPerUploaded, uploadedFiles: uploadedFiles});
		}
	}

	public function listWasModifed()
	{		
		var i,totsize:Number;
		totsize = 0;
		for(i=0; i<_root.uploadFilesList.dataProvider.length; i++)
		{
			totsize += _root.uploadFilesList.dataProvider[i].size;
			if(fileReference==_root.uploadFilesList.dataProvider[i])
			{
				currentFile = i;				
			}
		}
		this.files = _root.uploadFilesList.dataProvider;
		totalSize = totsize;

	};
	
	private function removeListeners()
	{
		if (fileReference != null) 
		{
			fileReference.removeListener(listener); //(this);
			//if (fileReference != null)
				//fileReference.onComplete = null;
		};		
	};
	
	public function start (files:Array, type:String):Void
	{		
		this.files = files;
		this.type = type;
		startTime = new Date();
		totalSize = 0;
		uploadedBytes = 0;
		uploadedFiles = 0;
		prevUploadedBytes = 0;
		currentFile = 0;
		currentFileUploadedBytes = 0;
		retry = 0;
		_global.unsendedFiles = Array();
		
		listener.onCancel = Delegate.create(this, onCancel);
		listener.onComplete = Delegate.create(this, onComplete);
		listener.onProgress = Delegate.create(this, onProgress);
		listener.onHTTPError = Delegate.create(this, onHTTPError);
		listener.onIOError = Delegate.create(this, onIOError);
		listener.onSecurityError = Delegate.create(this, onSecurityError);
		
		var i:Number;
		//onError(files.length.toString());
		for(i=0; i<files.length; i++)
		{
			totalSize += files[i].size;
		}
		dispatchEvent ({type:"start",proctype:this.type});
		uploadNext ();
	};

	private function uploadNext (finish:Boolean):Void
	{		
	    if(uploadTimeoutId != null)	clearInterval(uploadTimeoutId);
		if (currentFile < files.length && (finish==false || finish==undefined)) 
		{
			prevUploadedBytes = 0;
			currentFileUploadedBytes = 0;
			if(this.type=="upload")
			{
				if(this.url=="" || this.url==null)
					onError("Upload script URL (uploadUrl parameter) is empty!");
				if(_global.useExternalInterface && ExternalInterface.available)
					ExternalInterface.call(_global.funcPrefix + "_onStart", this.type, currentFile);
				
				removeListeners();					
				fileReference = files [currentFile];		
				fileReference.addListener(listener);//(this);							
				
				fileReference.upload (url);							
			}
			if(this.type=="download")
			{				
				if(_global.useExternalInterface && ExternalInterface.available)
					ExternalInterface.call(_global.funcPrefix + "_onStart", this.type, currentFile);
				//onError(files[currentFile].name);
				removeListeners();
				fileReference = new FileReference ();		
				fileReference.addListener(listener);// (this);
				this.url = files[currentFile].URL;
				if(files[currentFile].name!=undefined && files[currentFile].name!=null)
					fileReference.download(this.url, files[currentFile].name);
				else
					fileReference.download(this.url);
			}
		} 
		else 
		{
			removeListeners();
			if(finish==false || finish==undefined)
			{
				if(_global.useExternalInterface && ExternalInterface.available)
					ExternalInterface.call(_global.funcPrefix + "_onCompleteAbsolute", this.type, uploadedBytes);				
				dispatchEvent ({type:"complete",proctype:this.type, isabs:true, filesList: this.files, uploadedFiles: uploadedFiles});				
			}
			else
			{
				dispatchEvent ({type:"complete",proctype:this.type, isabs:false, isclosed:true, percent:lastPerUploaded, uploadedFiles: uploadedFiles});
			}
		};
	};

	private function onProgress (fileRef:FileReference, bytesLoaded:Number, bytesTotal:Number):Void
	{		
		if(_global.listchanged==true)
		{
			listWasModifed();
			_global.listchanged = false;
		}
		uploadedBytes += bytesLoaded - prevUploadedBytes;
		currentFileUploadedBytes += bytesLoaded - prevUploadedBytes;
		if(_global.useExternalInterface && ExternalInterface.available)
			ExternalInterface.call(_global.funcPrefix + "_onProgress", this.type, currentFile, bytesLoaded, bytesTotal, uploadedBytes, totalSize);
		var currentDate:Date = new Date();	
		if(totalSize<=0) /*defence from devision by zero*/
			totalSize = 1;
		var currentPercentTotal:Number = uploadedBytes/totalSize*100;
		if(currentPercentTotal >= 100)
			currentPercentTotal = 99.9;
		var timedif:Number = currentDate.getTime()-this.startTime.getTime();
		if(timedif<=0)  /*defence from devision by zero*/
			timedif = 1;
		var overageTransferRate: Number = (uploadedBytes/(timedif/1000))/1024;
		if(overageTransferRate<=0) /*defence from devision by zero*/
			overageTransferRate = 1;
		var overageTimeLeft: Number = (totalSize-uploadedBytes)/(overageTransferRate*1024);
		prevUploadedBytes = bytesLoaded;
		lastPerUploaded = currentPercentTotal;
		dispatchEvent ({type:"progress", proctype:this.type, uploadedFiles: this.uploadedFiles, percent:currentPercentTotal, transferRate:overageTransferRate, timeLeft:overageTimeLeft});
	};
	
	private function onCancel (file:FileReference):Void
	{
		//onError ("Upload was cancelled" );
	};

	private function onComplete (fileRef:FileReference):Void
	{			    
		if(_global.useExternalInterface && ExternalInterface.available)
			ExternalInterface.call(_global.funcPrefix + "_onComplete", this.type, currentFile);		
		dispatchEvent ({type:"complete",proctype:this.type, index:currentFile});
		uploadedFiles++;		
		_global.sendedFiles.push(fileRef);
		removeFromUnuploaded(fileRef);
		if(cancelImmidiate==false)
			if(_global.tocancel==true)
			{			
				uploadNext(true);
			}
			else
			{
				currentFile++;
				uploadNext ();
			}
	};

	private function onSecurityError (fileRef:FileReference, errorString:String):Void
	{
		onError (strReplace(_global.SecurityErrorMessage,"<ERRORMESSAGE>",errorString));
	};
	

	private function onIOError (fileRef:FileReference):Void
	{				
		if(cancelImmidiate==false)
		{
			if(retry >= _global.numberRetry)
			{
				retry = 0;			
				if(_global.showIOError == true)
				{
					onError (_global.IOErrorMessage);
				}
				else			
				{		
					//trace("go to next file");
					currentFile++;
					_global.unsendedFiles.push(fileRef);
					uploadTimeoutId = setInterval(this, "uploadNext", 50);
					//uploadNext ();
				}			
			}
			else
			{			
				//trace("retry");
				retry++;
				uploadedBytes -= currentFileUploadedBytes;			
				uploadTimeoutId = setInterval(this, "uploadNext", 50);			
			}	
		}
	};

	private function onHTTPError (fileRef:FileReference, httpError:String):Void
	{
		var erMessage:String = "";
		var erCode:Number = Number(httpError);
		var w3wLink:String = "http://www.w3.org/Protocols/rfc2616/rfc2616-sec10.html";

		if( erCode >= 400 && erCode < 500)
			w3wLink = w3wLink+"#sec10.4."+String(erCode-400+1);
		if( erCode >= 500)
			w3wLink = w3wLink+"#sec10.5."+String(erCode-500+1);
		switch(erCode)
		{		
			case 400:
				erMessage = " Bad Request. Server can't understand request! Please contact Element-IT support team in this case.";
				break;
			case 401:
				erMessage = " Unauthorized. User authentication required!";
				break;
			case 402:
				erMessage = " Payment Required. Reserved code!";
				break;
			case 403:
				erMessage = " Forbidden. The server understood the request, but is refusing to fulfill it!<br>"+
				"For apache servers: This happens because you have enabled an Apache module named mod_security on server which blocks the headers sent by Flash.<br>"+
				"For IIS with ASP servers: This issue occurs if a Content-Length header is present and if the Content-Length header specifies an amount of data that is larger than the value of the AspMaxRequestEntityAllowed property in the IIS metabase.<br>"+
				"The default value for the AspMaxRequestEntityAllowed property is 204,800 bytes.";
				break;
			case 404:
				erMessage = " Page not found. Can't find '" + this.url + "' page on server!";
				break;
			case 405:
				erMessage = " Post method not allowed for this page "+ this.url + "! Please try to change server settings to allow post method for recieving script.";
				break;
			case 406:
				erMessage = " Not Acceptable. This mean that server can't generate response entities which have content characteristics not acceptable according to the accept headers sent in the request. "+
				"Flash accept header is 'text/*'.";
				break;
			case 407:
				erMessage = " Proxy Authentication Required.";
				break;
			case 408:
				erMessage = " Request Timeout.";
				break;
			case 409:
				erMessage = " Conflict.";
				break;
			case 410:
				erMessage = " Gone. The requested resource is no longer available at the server and no forwarding address is known.";
				break;
			case 411:
				erMessage = " Length Required.";
				break;
			case 412:
				erMessage = " Precondition Failed.";
				break;
		    case 413:
				erMessage = " Request Entity Too Large.<br>"+
				"For IIS servers: 1. Try to increase UploadReadAheadSize metabase property.<br>"+
				"2. Try to increase MaxRequestEntityAllowed property value in IIS config.<br>"+
				"For apache servers: Try to increase  LimitRequestBody  parameter in httpd.conf.";
				break;
			case 414:
				erMessage = " Request-URI Too Long.";
				break;
			case 415:
				erMessage = " Unsupported Media Type.";
				break;
			case 416:
				erMessage = " Requested Range Not Satisfiable.";
				break;
			case 417:
				erMessage = " Expectation Failed.";
				break;
			case 500:
				erMessage = " Internal Server Error. Usually it means that receiving script have errors.";
				break;
			case 501:
				erMessage = " Not Implemented. Server does not support POST method.";
				break;
			case 502:
				erMessage = " Bad Gateway.";
				break;
			case 503:
				erMessage = " 503 Service Unavailable. The server is currently unable to handle the request due to a temporary overloading or maintenance of the server.";
				break;
			case 504:
				erMessage = " Gateway Timeout.";
				break;
			case 505:
				erMessage = " HTTP Version Not Supported. Server does not support HTTP 1.1.";
				break;
		}
		onError(strReplace(strReplace(strReplace(_global.HttpErrorMessage,"<ERRORCODE>",httpError),"<DESCRIPTION>",erMessage),"<W3WLINK>",w3wLink));
		/*onError ("<center>HTTP Error, '" + httpError + "' occurred." + erMessage + 
				 "<br> Please see <font color='#0000FF'><a title='Error description' target='_blank' href='"+
				 w3wLink+"'>"+w3wLink+"</a></font> error code definitions for more information. </center>");*/
				//The HTTP error that caused this upload/download to fail. For example, an httpError of 404 indicates that a page is not found. HTTP error values can be found in sections 10.4 and 10.5 of the HTTP specification at ftp://ftp.isi.edu/in-notes/rfc2616.txt.
	};

	private function onError (errorString:String):Void
	{
		removeListeners();
		if(_global.useExternalInterface && ExternalInterface.available)
			ExternalInterface.call(_global.funcPrefix + "_onError", this.type, currentFile, cutHtmlTags(errorString));
		dispatchEvent ({type:"error", info:errorString});
	};
	
	private function cutHtmlTags(htmlStr:String):String
	{
		var textStr = "";
		var openTag = false;
		for(var i = 0; i < htmlStr.length; i++)
		{
			if(htmlStr.charAt(i) == "<")			
				openTag = true;
			if(htmlStr.charAt(i) == ">")			
			{
				openTag = false;
				continue;
			}
			if(openTag == true)
				continue;
			else
				textStr += htmlStr.charAt(i);
		}
		return textStr;
	}
	
	function removeFromUnuploaded(fileRef:FileReference):Void
	{
		if(_global.unsendedFiles!=null)
		{
				var i:Number;
				for(i=0; i<_global.unsendedFiles.length; i++)				
					if(_global.unsendedFiles[i] == fileRef)
						_global.unsendedFiles.splice(i,1);		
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


};