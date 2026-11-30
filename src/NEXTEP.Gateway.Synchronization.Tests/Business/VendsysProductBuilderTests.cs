using NEXTEP.Gateway.Synchronization.Business;
using NEXTEP.Gateway.Synchronization.Model;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Xunit;
using static Xunit.Assert;

namespace NEXTEP.Gateway.Synchronization.Tests
{
    public class VendsysProductBuilderTests
    {
        private VendsysProductBuilder _vendsysProductBuilder;

        [Fact]
        public void Build_NoDataForMarket_NoSynchronizationItemsReturned()
        {
            XDocument vendsysProducts = XDocument.Parse(ReadResource("mms-products.xml"));

            string marketId = "16";

            _vendsysProductBuilder = new VendsysProductBuilder();
            List<SynchronizationItem> synchronizationItems = _vendsysProductBuilder.Build(vendsysProducts, marketId);
            True(synchronizationItems.Count == 0);
        }

        [Fact]
        public void Build_DataForMarket_CorrectSynchronizationItemReturned()
        {
            XDocument vendsysProducts = XDocument.Parse(ReadResource("mms-products.xml"));

            _vendsysProductBuilder = new VendsysProductBuilder();
            List<SynchronizationItem> synchronizationItems = _vendsysProductBuilder.Build(vendsysProducts, "999");
            True(synchronizationItems.Count == 1);
            True(synchronizationItems[0].POSID == "3445");
            True(synchronizationItems[0].Price == 1.29m);
            True(synchronizationItems[0].Text == "Host Vanilla Zinger");
            True(synchronizationItems[0].UPC == "888109010119");
        }

        [Fact]
        public void Build_DataForMarket_MultipleUPCReturnedCorrectly()
        {
            XDocument vendsysProducts = XDocument.Parse(ReadResource("mms-products.xml"));

            _vendsysProductBuilder = new VendsysProductBuilder();
            List<SynchronizationItem> synchronizationItems = _vendsysProductBuilder.Build(vendsysProducts, "14");
            True(synchronizationItems.Count == 505);
            SynchronizationItem synchronizationItem = synchronizationItems.Where(x => x.POSID == "1088").FirstOrDefault();
            True(synchronizationItem.UPC == "652888315921|049200007006|652888200043|10086631908844");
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
