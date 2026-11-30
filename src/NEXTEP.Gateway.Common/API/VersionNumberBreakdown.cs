using System;
using System.Collections.Generic;

namespace NEXTEP.Gateway.Common.API
{
	public class VersionNumberBreakdown
	{
		private void BreakupInputString(string input)
		{
			string[] versionArray = input.Split('.');

			MajorVersion = int.Parse(versionArray[0]);

			if (versionArray.Length >= 2)
			{
				MinorVersion = int.Parse(versionArray[1]);
			}

			if (versionArray.Length >= 3)
			{
				DecadeYear = int.Parse(versionArray[2]);
			}

			if (versionArray.Length >= 4)
			{
				MonthDay = int.Parse(versionArray[3]);
			}
		}

		public int MajorVersion { get; set; }
		public int MinorVersion { get; set; }
		public int DecadeYear { get; set; }
		public int MonthDay { get; set; }

		public VersionNumberBreakdown() { }
		public VersionNumberBreakdown(string input)
		{
			if (!IsValidVersionNumber(input))
			{
				MajorVersion = -1;
				MinorVersion = -1;
				DecadeYear = -1;
				MonthDay = -1;
			}
			else
			{
				BreakupInputString(input);
			}
		}

		public bool IsValidVersionNumber(string versionNumber)
		{
			int number = -1;
			if (!int.TryParse(versionNumber.Replace(".", ""), out number))
			{
				return false;
			}
			else if (number == 0)
			{
				return false;
			}

			return true;
		}

		public int FormatAsInteger()
		{
			if (MajorVersion == -1 || MinorVersion == -1 || DecadeYear == -1 || MonthDay == -1)
				return -1;
			
			return int.Parse(MajorVersion.ToString() + MinorVersion.ToString().PadLeft(2, '0') + DecadeYear.ToString().PadLeft(2, '0') + MonthDay.ToString().PadLeft(4, '0'));
		}
	}
}
