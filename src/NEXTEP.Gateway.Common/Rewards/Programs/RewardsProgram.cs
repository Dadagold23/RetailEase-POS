using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;

namespace NEXTEP.Gateway.Common.Rewards.Programs
{
    public class RewardsProgram
    {
        public int RewardsProgramId { get; set; }
        public string Name { get; set; }
        public XElement DefaultSettings { get; set; }
    }
}
