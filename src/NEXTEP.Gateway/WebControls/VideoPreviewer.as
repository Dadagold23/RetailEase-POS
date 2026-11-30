package
{
	import flash.display.DisplayObject;
	import flash.display.MovieClip;
	import flash.events.*;
	import flash.media.Video;
	import flash.net.NetConnection;
	import flash.net.NetStream;
	import flash.events.EventDispatcher;
	
	/**
	 * ...
	 * @author NEXTEP
	 */
	public class VideoPreviewer extends EventDispatcher
	{		
		private var _videoFile:String;
		private var _parent:MovieClip;
		private var _frame:DisplayObject;
		private var _video:Video;
		private var _nc:NetConnection;
		private var _ns:NetStream;
		private var _x:Number;
		private var _y:Number;
		private var _repeat:Boolean = true;
		
		public function VideoPreviewer(file:String, parent:MovieClip, frame:DisplayObject, x:Number=0, y:Number=0)
		{
			trace("load video");
			trace("_frame.width: " + frame.width);
			trace("_frame.height: " + frame.height);
			
			_videoFile = file;
			_parent = parent;
			_frame = frame;
			_x = x;
			_y = y;
			_repeat = true;
			
			CreateVideo();
		}	
	
		private function CreateVideo()
		{
			var height:Number = (_frame != null) ? _frame.height : _parent.height;
			var width:Number = (_frame != null) ? _frame.width : _parent.width;
			trace("width: " + width);
			trace("height: " + height);
			
			_video = new Video(width, height);
			_video.x = _x;
			_video.y = _y;
		
			
			_parent.addChild(_video);

			_nc = new NetConnection();
			_nc.connect(null);
			
			_ns = new NetStream(_nc);
		
			_ns.addEventListener(flash.events.NetStatusEvent.NET_STATUS, NetStatusHandler);

			var listener:Object = new Object(  );
			listener.onMetaData = onMetaData;
			
			_ns.client = listener;
			_ns.bufferTime = 20;
			
			_video.scaleX = _video.scaleY = Math.min(_video.scaleX, _video.scaleY);
			_video.x = _frame.width/2 - _video.width/2;
			_video.y = _frame.height/2 - _video.height/2;


			Play();
		}

		public function Play():void
		{
			_ns.play(_videoFile);
			_ns.pause();
						
			_parent.addEventListener(flash.events.Event.ENTER_FRAME, Buffering);
		}
		
		private function onMetaData(data:Object):void 
		{
			trace(data);
		}
		
		private function Buffering(e:Event):void
		{
			var perc:Number = (_ns.bytesLoaded / _ns.bytesTotal) * 100;
			if(perc == 100)
			{
				_video.attachNetStream(_ns);
				_ns.seek(0);
				_ns.resume();
				_parent.removeEventListener(flash.events.Event.ENTER_FRAME, Buffering);
			}
		}

		public function NetStatusHandler(evt:NetStatusEvent)
		{
			if(evt.info.code == "NetStream.Play.Stop")
			{
				this.dispatchEvent(new Event(Event.COMPLETE));
				
				if(_repeat == true)
				{
					_video.attachNetStream(null);
					Play();
				}
			}
		}		
		
		/*public function Dispose():void
		{
			try
			{
				if (_parent != null)
				{
					_parent.removeEventListener(flash.events.Event.ENTER_FRAME, Buffering);
					_parent.removeChild(_video);
					_parent = null;
				}
			
				if (_video != null)
				{
					_video.attachNetStream(null);
					_video.clear();
					_video = null;
				}
				
				if (_frame != null)
				{
					_frame = null;
				}
				
				if (_ns != null)
				{
					_ns.removeEventListener(flash.events.NetStatusEvent.NET_STATUS, NetStatusHandler);
					_ns.close();
					_ns = null;
				}
				
				if (_nc != null)
				{
					_nc.close();
					_nc = null;
				}
			}
			catch(e:Error)
			{
				Logger.PublishError(e);
			}
			
		}
		*/
	}
}
