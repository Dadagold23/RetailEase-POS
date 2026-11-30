//****************************************************************************
//Copyright (C) 2004 flashextension.net. 
//****************************************************************************

// Flashextension.net Date/Time formatter class
// Includes date formatting capabilites
class DateTimeFormatter
{
	// VERSION 1.0.0
	// released 12/5/2004
	
	// utility
	public var dayAbbrev:Array = ["Sun", "Mon", "Tue", "Wed", "Thu", "Fri", "Sat"];
	public var fullDays:Array = ["Sunday", "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday"];
	public var monthAbbrev:Array = ["Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec"];
	public var fullMonths:Array = ["January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December"];
	private var daysInMonth:Array = [31, 28, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
	
	private static var fmtType_Unix_keys:Array = [
	{key: 'a', func: "getMeridiem", args: false},
	{key: 'A', func: "getMeridiem", args: true},
	{key: 'd', func: "getDayMonth", args: true},	// with leading zero
	{key: 'D', func: "get3LetterDay"},
	{key: 'F', func: "getFullMonth"},
	{key: 'g', func: "getHour", args: {military: false, zeroes: false}},
	{key: 'G', func: "getHour", args: {military: true, zeroes: false}},
	{key: 'h', func: "getHour", args: {military: false, zeroes: true}},
	{key: 'H', func: "getHour", args: {military: true, zeroes: true}},
	{key: 'i', func: "getMinutesFmt", args: true},		// with leading zeroes
	{key: 'I', func: "isDaylightSavings"},
	{key: 'j', func: "getDayMonth", args: false},	// without leading zero
	{key: 'l', func: "getFullDay"},
	{key: 'L', func: "isLeapYear"},
	{key: 'm', func: "getMonthFmt", args: true},		// with leading zeroes
	{key: 'M', func: "get3LetterMonth"},
	{key: 'n', func: "getMonthFmt", args: false},		// without leading zeroes
	{key: 'O', func: "getGreenwichDiffHours"},
	{key: 's', func: "getSecondsFmt", args: true},		// with leading zeroes
	{key: 't', func: "getDaysInMonth"},		
	{key: 'U', func: "getUnixSeconds"},		
	{key: 'w', func: "getDayOfWeek"},		
	{key: 'Y', func: "getFullYearFmt"},		
	{key: 'y', func: "get2DigitYear"}
	];
	
	private var fmtType_keys:Array;
	private var workDate:Date;
	private var startUserTime:Number;
	private var initialUserTime:Number;
	
	// format type
  	private var __formatType:String = "unix";
	
	// Constructor
	function DateTimeFormatter()
	{
		fmtType_keys = fmtType_Unix_keys;	// unix format as in http://us2.php.net/manual/en/function.date.php
		newDate();
	}

	function newDate(userDate:Date)
	{
		if (userDate != undefined)
		{
			workDate = userDate;
			initialUserTime = userDate.getTime();
			startUserTime = getTimer();
		}
		else
		{
			startUserTime = -1;
			workDate = new Date();
		}
	}

	function addTime()
	{
		if (startUserTime > 0)
		{
			workDate.setTime(initialUserTime + (getTimer() - startUserTime));
		}
	}
		
	function formatString(fmt:String):String 
	{
		// use the current format type to format the date
		var str:String = "";
		
		// Build the string char by char
		var skip1:Boolean = false;
		for (var i = 0; i < fmt.length; i++)
		{
			var foundKey:Boolean = false;
			var char:String = fmt.charAt(i);
						
			if (!skip1)
			{
				for (var j = 0; j < fmtType_keys.length; j++)
				{
					if (fmtType_keys[j].key == char)
					{
						str += this[fmtType_keys[j].func](fmtType_keys[j].args);
						foundKey = true;
						break;
					}
				}
			}
			
			skip1 = (!skip1 && char == "\\");
			if (!foundKey && !skip1)
			{
				str += char;
			}
		}
		
		return str;
	}
	
	function isValidKey(key:String)
	{
		for (var i = 0; i < fmtType_keys.length; i++)
		{
			if (fmtType_keys[i].key == key)
			{
				return true;
			}
		}
		return false;
		
	}
	
	// getters/setters
	function set formatType (val:String)
	{
		__formatType = val;
		if (__formatType == "unix")
		{
			fmtType_keys = fmtType_Unix_keys;
		}
	}
	
	function get formatType ():String
	{
		return __formatType;
	}

	
	// Formatting routines	
	private function getMeridiem(upper:Boolean):String
	{
		var hour:Number = workDate.getHours();
		var ampm:String = (hour < 12) ? "am" : "pm";
		return (upper) ? ampm.toUpperCase() : ampm;		
	}

	private function getDayMonth(leadz:Boolean):String
	{
		var day:Number = workDate.getDate();
		var day_str:String = day.toString();
		if (leadz && day < 10)
		{
			day_str = "0" + day_str;
		}
		
		return day_str;				
	}

	private function get3LetterDay():String
	{
		return dayAbbrev[workDate.getDay()];		
	}

	private function getFullMonth():String
	{
		return fullMonths[workDate.getMonth()];				
	}

	private function getHour(args:Object):String
	{
		var mil24 = args.military;
		var leadz = args.zeroes;
		
		var hour:Number = workDate.getHours();
		if (!mil24) 
		{
			if (hour > 12) hour -= 12;
			if (hour == 0) hour = 12;
		}
		var hour_str:String = hour.toString();
		if (leadz && hour < 10)
		{
			hour_str = "0" + hour_str;
		}
		
		return hour_str;
	}

	private function getMinutesFmt(leadz:Boolean):String
	{
		var mins:Number = workDate.getMinutes();
		var mins_str:String = mins.toString();
		if (leadz && mins < 10)
		{
			mins_str = "0" + mins_str;
		}
		
		return mins_str;		
	}

	private function isDaylightSavings():String
	{
		return "";		
	}

	private function getFullDay():String
	{		
		return fullDays[workDate.getDay()];		
	}

	private function isLeapYear():String
	{
		return (workDate.getFullYear()%4 == 0) ? "1" : "0";		
	}

	private function getMonthFmt(leadz:Boolean):String
	{
		var month:Number = workDate.getMonth()+1;
		var month_str:String = month.toString();
		if (leadz && month < 10)
		{
			month_str = "0" + month_str;
		}
		
		return month_str;				
	}

	private function get3LetterMonth():String
	{		
		return monthAbbrev[workDate.getMonth()];				
	}

	private function getGreenwichDiffHours():String
	{
		var offset:Number = workDate.getTimezoneOffset() / 60;
		return offset.toString();		
	}

	private function getSecondsFmt(leadz:Boolean):String
	{
		var secs:Number = workDate.getSeconds();
		var secs_str:String = secs.toString();
		if (leadz && secs < 10)
		{
			secs_str = "0" + secs_str;
		}
		
		return secs_str;		
	}

	private function getDaysInMonth():String
	{
		var month:Number = workDate.getMonth();
		return (isLeapYear() && month == 1) ? "29" : daysInMonth[month].toString();
	}

	private function getUnixSeconds():String
	{
		return Math.floor(workDate.getTime() / 1000).toString();		
	}

	private function getDayOfWeek():String
	{		
		return workDate.getDay().toString();		
	}

	private function getFullYearFmt():String
	{
		return workDate.getFullYear().toString();
	}

	private function get2DigitYear():String
	{
		var year:Number = workDate.getYear();
		if (year > 100) year -= 100;
		var year_str:String = year.toString();
		if (year < 10) year_str = "0" + year_str;
		
		return year_str;		
	}	
}

