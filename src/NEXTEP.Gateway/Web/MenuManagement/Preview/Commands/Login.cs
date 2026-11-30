using System.Xml;
using NEXTEP.Common.Ordering;
using System.Xml.Linq;
using System.Linq;
using NEXTEP.Common.Extensions;
using System;

namespace NEXTEP.Gateway.Web.MenuManagement.Preview.Commands
{
    public class Login : XmlRequestCommand
    {
        public Login(XmlDocument xml)
            : base(xml)
        {
        }

        public override string Name
        {
            get { return "LOGIN"; }
        }

        protected override string Parse()
        {
            try
            {
                string result = "";
                XmlWriterSettings settings = new XmlWriterSettings();
                settings.OmitXmlDeclaration = true;
                settings.ConformanceLevel = ConformanceLevel.Fragment;
                settings.CloseOutput = false;
                using (System.IO.StringWriter stringWriter = new System.IO.StringWriter())
                {
                    using (XmlWriter writer = XmlWriter.Create(stringWriter, settings))
                    {
                        writer.WriteRaw(@"<RESPONSE success=""true""><FUNDINGPORTAL siteisfundingportal=""false"" /><DTOSCANITEMS canscanitems=""true"" futureorderupfront=""true"" /><CUSTOMER userid=""menu@previewer.net"" firstname=""Menu"" lastname=""Previewer"" email=""menu@previewer.net"" phone="""" smsnumber="""" address1="""" address2="""" city="""" state="""" zip="""" company=""300-MACHINESHOP"" customerprofileid=""1442"" guestaccountid=""1442"" changepassword=""false"" notes="""" thirdpartyaccount="""" smsmobilenotification=""false"" emailnotification=""false"" defaultlocation=""00000000-0000-0000-0000-000000000000"" displaysavepayment=""false""><PAYMENT tendertype=""credit"" paymenttype=""creditcard"" friendlyname=""TEST"" info=""VISA"" number=""1111"" id=""276"" displayclass=""visa"" /><PAYMENT tendertype=""credit"" paymenttype=""creditcard"" friendlyname=""1111"" info=""VISA"" number=""1111"" id=""355"" displayclass=""visa"" /><PAYMENT tendertype=""credit"" paymenttype=""creditcard"" friendlyname=""1211"" info=""VISA"" number=""1111"" id=""356""
                        displayclass=""visa"" /><PAYMENT tendertype=""credit"" paymenttype=""creditcard"" friendlyname=""aaa"" info=""VISA"" number=""1111"" id=""383"" displayclass=""visa"" /><LOCALACCOUNT isintenderstack=""false"" shouldbevisibleinaccountmanagement=""true"" paymenttypeid=""51"" promptreasoncode=""false"" promptreasoncodecount=""false"" guestaccountid=""1442"" guestaccountlocalid=""70258"" accountnumber=""1111"" accountnumberdisplay=""XXXX1111"" typename=""Kevin Classic Declining "" localtypeid=""153"" usagetype=""decliningbalance"" status=""Active"" requireoptin=""false"" optedin=""false"" localtypegroupid="""" galimit=""1000.00"" limit=""1000.00"" points=""100,500"" balance=""493.02"" revenuecenter=""KJPCLAS1"" accountname=""Kevin Test1"" email=""menu@previewer.net"" name=""Kevin Classic Declining "" /><ALLLOCALACCOUNTS guestaccountid=""1442"" guestaccountlocalid=""70258"" accountnumber=""1111"" accountnumberdisplay=""XXXX1111"" typename=""Kevin Classic Declining "" localtypeid=""153"" usagetype=""decliningbalance""
                        status=""Active"" requireoptin=""false"" optedin=""false"" localtypegroupid="""" galimit=""1000.00"" limit=""1000.00"" points=""100,500"" balance=""493.02"" revenuecenter=""KJPCLAS1"" accountname=""Kevin Test1"" email=""menu@previewer.net"" name=""Kevin Classic Declining "" /><OFFER id=""0"" guestAccountLocalId=""70258"" istaxexempt=""true"" name=""Points Redemption"" value=""100.50"" dollarvalue=""$100.50"" points=""100500"" type=""0"" /><LOCALACCOUNT isintenderstack=""true"" nexttenderinstack=""6"" stackrequiredtender=""false"" shouldbevisibleinaccountmanagement=""false"" paymenttypeid=""55"" promptreasoncode=""true"" promptreasoncodecount=""true"" guestaccountid=""1442"" guestaccountlocalid=""70260"" accountnumber=""222"" accountnumberdisplay=""XXXX0222"" typename=""1 Discount Type"" localtypeid=""154"" usagetype=""incliningbalance"" status=""Active"" requireoptin=""false"" optedin=""false"" localtypegroupid="""" galimit=""500.00"" limit=""500.00"" points="""" balance=""386.76"" gadailylimit=""386.76"" 
                        revenuecenter =""KJPCLAS1"" accountname=""Kevin Test1"" email=""menu@previewer.net"" name=""1 Discount Type"" /><ALLLOCALACCOUNTS guestaccountid=""1442"" guestaccountlocalid=""70260"" accountnumber=""222"" accountnumberdisplay=""XXXX0222"" typename=""1 Discount Type"" localtypeid=""154"" usagetype=""incliningbalance"" status=""Active"" requireoptin=""false"" optedin=""false"" localtypegroupid="""" galimit=""500.00"" limit=""500.00"" points="""" balance=""386.76"" gadailylimit=""386.76"" revenuecenter=""KJPCLAS1"" accountname=""Kevin Test1"" email=""menu@previewer.net"" name=""1 Discount Type"" /><LOCALACCOUNT isintenderstack=""true"" nexttenderinstack=""7"" stackrequiredtender=""false"" shouldbevisibleinaccountmanagement=""false"" paymenttypeid=""56"" promptreasoncode=""false"" promptreasoncodecount=""false"" guestaccountid=""1442"" guestaccountlocalid=""70261"" accountnumber=""222"" accountnumberdisplay=""XXXX0222"" typename=""2 Free Meal"" localtypeid=""155"" usagetype=""incliningbalance"" status=""Active"" 
                        requireoptin=""false"" optedin=""false"" localtypegroupid="""" galimit=""100.00"" limit=""100.00"" points="""" balance=""100.00"" gadailylimit=""100.00"" revenuecenter=""KJPCLAS1"" accountname=""Kevin Test1"" email=""menu@previewer.net"" name=""2 Free Meal"" /><ALLLOCALACCOUNTS guestaccountid=""1442"" guestaccountlocalid=""70261"" accountnumber=""222"" accountnumberdisplay=""XXXX0222"" typename=""2 Free Meal"" localtypeid=""155"" usagetype=""incliningbalance"" status=""Active"" requireoptin=""false"" optedin=""false"" localtypegroupid="""" galimit=""100.00"" limit=""100.00"" points="""" balance=""100.00"" gadailylimit=""100.00"" revenuecenter=""KJPCLAS1"" accountname=""Kevin Test1"" email=""menu@previewer.net"" name=""2 Free Meal"" /><LOCALACCOUNT isintenderstack=""true"" nexttenderinstack="""" stackrequiredtender=""false"" shouldbevisibleinaccountmanagement=""true"" paymenttypeid=""57"" promptreasoncode=""false"" promptreasoncodecount=""false"" guestaccountid=""1442"" guestaccountlocalid=""70262"" accountnumber=""222"" 
                        accountnumberdisplay=""XXXX0222"" typename=""3 Declining"" localtypeid=""156"" usagetype=""decliningbalance"" status=""Active"" requireoptin=""false"" optedin=""false"" localtypegroupid="""" galimit=""500.00"" limit=""500.00"" points="""" balance=""5.00"" revenuecenter=""KJPCLAS1"" accountname=""Kevin Test1"" email=""menu@previewer.net"" name=""3 Declining"" /><ALLLOCALACCOUNTS guestaccountid=""1442"" guestaccountlocalid=""70262"" accountnumber=""222"" accountnumberdisplay=""XXXX0222"" typename=""3 Declining"" localtypeid=""156"" usagetype=""decliningbalance"" status=""Active"" requireoptin=""false"" optedin=""false"" localtypegroupid="""" galimit=""500.00"" limit=""500.00"" points="""" balance=""5.00"" revenuecenter=""KJPCLAS1"" accountname=""Kevin Test1"" email=""menu@previewer.net"" name=""3 Declining"" /><OFFER id=""0"" guestAccountLocalId=""4834"" istaxexempt=""true"" name=""Points Redemption"" value=""56.00"" dollarvalue=""$56.00"" points=""56000"" type=""0"" /><OFFER guestAccountLocalId=""70183"" id=""0"" 
                        istaxexempt =""true"" name=""1"" value=""Value Varies by Location"" dollarvalue="""" points=""999994.00"" type=""0"" /><OFFER guestAccountLocalId=""64972"" id=""0"" istaxexempt=""true"" name=""1"" value=""Value Varies by Location"" dollarvalue="""" points=""500000.00"" type=""0"" /><OFFER id=""0"" guestAccountLocalId=""4853"" istaxexempt=""true"" name=""Points Redemption"" value=""1.69"" dollarvalue=""$1.69"" points=""1690"" type=""0"" /><OFFER id=""0"" guestAccountLocalId=""4833"" istaxexempt=""true"" name=""Points Redemption"" value=""12.05"" dollarvalue=""$12.05"" points=""241"" type=""0"" /><ACCOUNTSELFMANAGEMENT accountselfmanage=""true"" /><NEXREWARDSGUESTACCOUNTLOCALTYPE localtypeid=""-1"" signonbonus="""" /></CUSTOMER></RESPONSE>");

                    }
                    result = stringWriter.ToString();
                }

                return result;
            }
            catch (Exception ex)
            {
                Log.Logger.Publish(NEXTEP.Log.LogLevel.Informational, string.Format("Login Exception - {0} ", ex));
                return null;
            }
        }
    }
}