using NEXTEP.Gateway.Web.MenuManagement;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml.Linq;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Tests.Web.MenuManagement
{
    public class SplashMenuTests
    {
		const string layoutWithOneDisplay = "c8040c91-2146-4584-a554-8ffd048d4c16";
		const string layoutWithMultipleDisplays = "c8040c91-2146-4584-a554-8ffd048d4c17";
		const string layoutWithNoDisplays = "999";
		const string splashLayoutWithOneDisplayBeforeInitialPlaylistSave = "7ee4b126-83d8-41d9-8267-da9fb0c4a4350";
		const string nonSplashLayoutWithOneDisplayBeforeInitialPlaylistSave = "7ee4b126-83d8-41d9-8267-da9fb0c4a4351";
		const string nonSplashLayoutAfterPlaylistSave = "c8040c91-2146-4584-a554-8ffd048d4c19";

		[Fact]
        public void VerifyValueWhenOnlyOneDisplay()
        {
			var displaysXml = XElement.Parse(ReadResource("displays.xml"));
			var result = SplashMenu.ShouldAllowEditPlaylist(displaysXml.ToString(), layoutWithOneDisplay);
			True(result == true);
        }

		[Fact]
		public void VerifyValueWhenMultipleDisplays()
		{
			var displaysXml = XElement.Parse(ReadResource("displays.xml"));
			var result = SplashMenu.ShouldAllowEditPlaylist(displaysXml.ToString(), layoutWithMultipleDisplays);
			True(result == false);
		}

		[Fact]
		public void VerifyValueWhenNoDisplays()
		{
			var displaysXml = XElement.Parse(ReadResource("displays.xml"));
			var result = SplashMenu.ShouldAllowEditPlaylist(displaysXml.ToString(), layoutWithNoDisplays);
			True(result == false);
		}

		[Fact]
		public void VerifyValueWhenSplashLayoutAddedButPlaylistNotSavedYet()
		{
			var displaysXml = XElement.Parse(ReadResource("displays.xml"));
			var result = SplashMenu.ShouldAllowEditPlaylist(displaysXml.ToString(), splashLayoutWithOneDisplayBeforeInitialPlaylistSave);
			True(result == true);
		}

		[Fact]
		public void VerifyValueWhenNonSplashLayoutAddedButPlaylistNotSavedYet()
		{
			var displaysXml = XElement.Parse(ReadResource("displays.xml"));
			var result = SplashMenu.ShouldAllowEditPlaylist(displaysXml.ToString(), nonSplashLayoutWithOneDisplayBeforeInitialPlaylistSave);
			True(result == false);
		}

		[Fact]
		public void VerifyValueWhenNonSplashLayout()
		{
			var displaysXml = XElement.Parse(ReadResource("displays.xml"));
			var result = SplashMenu.ShouldAllowEditPlaylist(displaysXml.ToString(), nonSplashLayoutAfterPlaylistSave);
			True(result == false);
		}

		[Fact]
		public void VerifyKioskAssignmentListWhenLessThan200Characters()
		{
			var assignedKiosks = new List<string>();
            assignedKiosks.Add(new string('a', 10));
			assignedKiosks.Add(new string('b', 10));

			var result = SplashMenu.GetAssignedKioskDescription(assignedKiosks);
			True(result == "aaaaaaaaaa, bbbbbbbbbb");
		}

		[Fact]
		public void VerifyKioskAssignmentListWhenMoreThan200Characters()
		{
			var assignedKiosks = new List<string>();
			var builder = new StringBuilder();
			var firstAssignedKiosk = new string('a', 195);
			assignedKiosks.Add(firstAssignedKiosk);
			assignedKiosks.Add(new string('b', 10));
			
			var result = SplashMenu.GetAssignedKioskDescription(assignedKiosks);

			builder.Append(firstAssignedKiosk);
			builder.Append(", ");
			//we are only supposed to show the first 200 characters. 195 for 'a' + ' ,' + 'bbb' is 200. After that we show ellipsis.
			builder.Append("bbb...");

			True(result == builder.ToString());
		}

		private string ReadResource(string name)
		{
			var assembly = Assembly.GetExecutingAssembly();
			string resourcePath = name;

			resourcePath = assembly.GetManifestResourceNames()
				.Single(str => str.EndsWith(name));

			using (Stream stream = assembly.GetManifestResourceStream(resourcePath))
			using (StreamReader reader = new StreamReader(stream))
			{
				return reader.ReadToEnd();
			}
		}
	}
}
