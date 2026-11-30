using NEXTEP.Gateway.Common.Rewards.Programs;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using Xunit;
using static NEXTEP.Gateway.Common.Rewards.Programs.SuperRewardsProgram;
using static Xunit.Assert;
namespace NEXTEP.Gateway.Common.Tests.Rewards
{
	public class SuperRewardsProgramTests
    {
        private readonly SuperRewardsProgram _srp;
        private XmlWriter _writer;
        private StringBuilder _builder;
        private List<RewardOfferData> _offersList;
        private List<OrderItemData> _itemList;

        private void SetupXmlWriter()
        {
            _builder = new StringBuilder();
			XmlWriterSettings settings = new XmlWriterSettings
			{
				OmitXmlDeclaration = true
			};
			_writer = XmlWriter.Create(_builder, settings);
        }
        private List<RewardOfferData> CreateRewardOfferList(int count)
        {
            List<RewardOfferData> list = new List<RewardOfferData>();
            for (int i = 0; i < count; i++)
            {
                int c = i + 1;
				RewardOfferData rewardOffer = new RewardOfferData
				{
					id = c.ToString(),
					dollars = c,
					points = c,
					title = "Test offer",
					type = c
				};
				list.Add(rewardOffer);
            }
            return list;
        }

        private List<OrderItemData> CreateOrderItemList(int count)
        {
            List<OrderItemData> list = new List<OrderItemData>();
            List<string> rewardIdList = new List<string>();
            for(int i = 0; i < count; i++)
            {
                int c = i + 1;
                rewardIdList.Add(c.ToString());
				OrderItemData item = new OrderItemData
				{
					rewardIdList = rewardIdList,
					price = 5.00m
				};
				list.Add(item);
            }
            return list;
        }

        public SuperRewardsProgramTests()
        {
            _srp = new SuperRewardsProgram();
            SetupXmlWriter();
            _offersList = new List<RewardOfferData>();
        }
        
        [Theory(DisplayName = "GetRequiredPointsValue():")]
        [InlineData(1, 1, 0, 0)]
        [InlineData(1, 0, 1, 0)]
        [InlineData(0, 1, 1, 0)]
        [InlineData(1, 1, 1, 1)]
        [InlineData(1, 1, 2, 2)]
        public void RequiredRewardsPointsWillBeBasedOn_RewardsPointsDividedByDollars_MulitpliedByPrice(decimal rewardPoints, decimal rewardDollars, decimal itemPrice, decimal result)   
        {
            Equal(result, _srp.GetRequiredPointValue(rewardPoints, rewardDollars, itemPrice));
        }

        [Fact(DisplayName = "WriteRewardOffersToXml(): Given no offers and no points. Returns empty xml string.")]
        public void ThereAreNoOFfersOrAccruedPoints_ReturnEmptyString()
        {
            decimal currentPoints = 0;
            _offersList = CreateRewardOfferList(0);
            _itemList = CreateOrderItemList(0);
            _srp.ProcessOrderItemData(_writer, false, currentPoints, _offersList, _itemList);
            _writer.Close();
            Empty(_builder.ToString());
        }
        [Fact(DisplayName = "WriteRewardOffersToXml(): Has points but no offers. Returns emptry string ")]
        public void HasPointsButNoOffers_ReturnsEmptyString()
        {
            decimal currentPoints = 500;
            _offersList = CreateRewardOfferList(0);
            _itemList = CreateOrderItemList(1);
            _srp.ProcessOrderItemData(_writer, false, currentPoints, _offersList, _itemList);
            _writer.Close();

            Empty(_builder.ToString());
        }
        [Fact(DisplayName = "WriteRewardOffersToXml(): Has one offer and points. Not enough to redeem. Returns empty string.")]
        public void HasOneOfferButNotEnoughPointsToRedeem_ReturnEmptyString()
        {
            decimal currentPoints = 3;
            _offersList = CreateRewardOfferList(1);
            _itemList = CreateOrderItemList(1);
            _srp.ProcessOrderItemData(_writer, false, currentPoints, _offersList, _itemList);
            _writer.Close();

            Empty(_builder.ToString());
        }
        [Fact(DisplayName = "WriteRewardOffersToXml(): Has one offer and points to redeem. Return OFFER Xml.")]
        public void HasOneOffer_HasPointsToRedeemOffer_ReturnsOfferXml()
        {
            decimal currentPoints = 500;
            _offersList = CreateRewardOfferList(1);
            _itemList = CreateOrderItemList(1);
            
            _srp.ProcessOrderItemData(_writer, false, currentPoints, _offersList, _itemList);
            _writer.Close();

            Equal("<OFFER id=\"1\" istaxexempt=\"true\" name=\"Test offer\" value=\"5.00\" dollarvalue=\"\" points=\"500.00\" type=\"1\" />", _builder.ToString());
        }
    }
}