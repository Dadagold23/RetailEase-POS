using NEXTEP.Gateway.Common.API;
using System.Xml;
using Xunit;
using static Xunit.Assert;
namespace Gateway.Common.Tests.API
{
	public class ComboTests
	{
		private const bool ISNOTCORP = false;
		private const bool ISCORP = true;
		private readonly Combo _combo;
		private readonly string _realComboXmlString = "<COMBOS><COMBO id=\"7347a741-62ae-4008-b84c-6f96318588b8\" name=\"The Ultimate Combo #100\" price=\"1.00\"><DETAIL daypart=\"Always\" image=\"Category_Sandwiches.png\" menuboardimage=\"Category_Sandwiches.png\" /><TEXT><RECEIPTTEXT languageid=\"English\" receipttext=\"Ult #100 Receipt Text\" /><MENUBOARDDESCRIPTION languageid=\"English\" menuboarddescription=\"\" /><MENUBOARDTEXT languageid=\"English\" menuboardtext=\"The Ultimate Combo\" /></TEXT><COMBOITEMS><COMBOITEM comboitemtype=\"1\" posid=\"1335\" name=\"\" category=\"\" subcategory=\"\" itemclassid=\"\" parentitemclassid=\"\" attributename=\"\" attributevalue=\"\" pricelevel=\"\" price=\"0.50\" /><COMBOITEM comboitemtype=\"1\" posid=\"1335\" name=\"\" category=\"\" subcategory=\"\" itemclassid=\"\" parentitemclassid=\"\" attributename=\"\" attributevalue=\"\" pricelevel=\"\" price=\"0.50\" /></COMBOITEMS></COMBO></COMBOS>";
		private readonly string _testComboXmlString = "<COMBO id=\"X\" name=\"ComboX\" iscorpcombo=\"Y\"></COMBO>";

		private string SetupComboXml(string id, bool isCorp)
		{
			return _testComboXmlString.Replace("X", id).Replace("Y", isCorp.ToString().ToLower());
		}

		private string GetOuterXml(string xml)
		{
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(xml);
			return doc.DocumentElement.OuterXml;
		}

		private XmlElement WriteComboXmlWithRoot(string comboXml)
		{

			XmlDocument doc = new XmlDocument();
			doc.LoadXml("<COMBOS>" + comboXml + "</COMBOS>");
			return doc.DocumentElement;
		}

		private XmlElement SetupXmlFromString(string combo1)
		{
			XmlDocument doc = new XmlDocument();
			doc.LoadXml(combo1);
			return doc.DocumentElement;
		}

		public ComboTests()
		{
			_combo = new Combo();
		}

		[Fact(DisplayName = "RetrieveEnabledCombosXml(): When no xml is provided. Return empty string.")]
		public void NoXmlIsProvided_ReturnEmptyString()
		{
			Empty(Combo.RetrieveEnabledCombosXml(null));
		}
		[Fact(DisplayName = "RetrieveEnabledCombosXml(): Xml is passed in but nothing is disabled. Return the same xml.")]
		public void XmlHasNoDisabledItems_ReturnSameXmlPassedIn()
		{
			string combosXml = "<COMBOS><COMBO enabled=\"true\"></COMBO></COMBOS>";
			Equal(combosXml, Combo.RetrieveEnabledCombosXml(combosXml));
		}
		[Fact(DisplayName = "RetrieveEnabledCombosXml(): Xml only has disabled combos. Return xml without them.")]
		public void XmlHasDisabledCombos_ReturnXmlStringWithoutThem()
		{
			string combosXml = "<COMBOS><COMBO enabled=\"false\"></COMBO></COMBOS>";
			Equal("<COMBOS></COMBOS>", Combo.RetrieveEnabledCombosXml(combosXml));
		}
		[Fact(DisplayName = "RetrieveEnabledCombosXml(): Xml has multiple combos. Some are disabled. Return only the enabled ones.")]
		public void XmlHasMultipleCombos_SomeDisabled_ReturnOnlyEnabledOnes()
		{
			string combosXml = "<COMBOS><COMBO enabled=\"false\"></COMBO><COMBO enabled=\"true\"></COMBO></COMBOS>";
			Equal("<COMBOS><COMBO enabled=\"true\"></COMBO></COMBOS>", Combo.RetrieveEnabledCombosXml(combosXml));
		}
		[Fact(DisplayName = "RetrieveEnabledCombosXml(): Xml has multiple combos. Some don't have the enabled attribute, return them.")]
		public void XmlHasMultipleCombos_SomeWithoutAttr_ReturnThemAsValidCombos()
		{
			string combosXml = "<COMBOS><COMBO id=\"test\"></COMBO><COMBO id=\"testTrue\" enabled=\"true\"></COMBO><COMBO id=\"testFalse\" enabled=\"false\"></COMBO></COMBOS>";
			Equal("<COMBOS><COMBO id=\"test\"></COMBO><COMBO id=\"testTrue\" enabled=\"true\"></COMBO></COMBOS>", Combo.RetrieveEnabledCombosXml(combosXml));
		}

		[Fact(DisplayName = "MergeCombosXml(): Given no combos xml, return and empty string.")]
		public void GivenNoCombosXml_ReturnEmptyString()
		{
			Empty(Combo.MergeCombosXml(null, null, true));
		}

		[Fact(DisplayName = "MergeCombosXml(): Given location xml, no corp xml. Return location xml.")]
		public void GivenLocCombos_NoCorpCombos_ReturnLocationCombos()
		{
			Equal(GetOuterXml(_realComboXmlString), Combo.MergeCombosXml(SetupXmlFromString(_realComboXmlString), null, true));
		}
		[Fact(DisplayName = "MergeCombosXml(): Given Corp Xml, no location xml. Return Corp Xml.")]
		public void GivenCorpCombos_NoLocCombos_ReturnCorpCombos()
		{
			Equal(GetOuterXml(_realComboXmlString), Combo.MergeCombosXml(null, SetupXmlFromString(_realComboXmlString), true));
		}
		[Fact(DisplayName = "MergeCombosXml(): Both have combos, Return list with both xmls in it.")]
		public void GivenCorpCombo_GivenLocCombo_ReturnMergedXml()
		{
			string merged = WriteComboXmlWithRoot(
										SetupComboXml("1", ISNOTCORP) + 
										SetupComboXml("2", ISCORP) +
										SetupComboXml("3", ISCORP)).OuterXml;

			Equal(merged, Combo.MergeCombosXml(
									WriteComboXmlWithRoot(
													SetupComboXml("1", ISNOTCORP)),
									WriteComboXmlWithRoot(
													SetupComboXml("2", ISCORP) +
													SetupComboXml("3", ISCORP)), true));
		}
		[Fact(DisplayName = "MergeCombosXml(): Location has a corp combo that no longer exists. Return a merged list with that one removed.")]
		public void LocationHasCorpComboThatWasDeleted_ReturnASetOfCombosWithoutThatOne()
		{
			string merged = WriteComboXmlWithRoot(SetupComboXml("1", ISNOTCORP) + SetupComboXml("2", ISCORP)).OuterXml;

			Equal(merged, Combo.MergeCombosXml(
									WriteComboXmlWithRoot(
													SetupComboXml("1", ISNOTCORP) +
													SetupComboXml("2", ISCORP) +
													SetupComboXml("3", ISCORP)),
									WriteComboXmlWithRoot(
													SetupComboXml("2", ISCORP)), true));
		}
		[Fact(DisplayName = "MergeCombosXml(): Both xml lists are from corp. Both lists share a common combo. Return a list with no duplicates.")]
		public void BothAreCorpLists_BothShareACombo_ReturnListWithNoDuplicates()
		{
			string merged = WriteComboXmlWithRoot(
										SetupComboXml("1", ISCORP) +
										SetupComboXml("2", ISCORP) +
										SetupComboXml("3", ISCORP)).OuterXml;
			Equal(merged, Combo.MergeCombosXml(
									WriteComboXmlWithRoot(
													SetupComboXml("1", ISCORP) +
													SetupComboXml("2", ISCORP)),
									WriteComboXmlWithRoot(
													SetupComboXml("2", ISCORP) +
													SetupComboXml("3", ISCORP)), false));
		}
	}
}
