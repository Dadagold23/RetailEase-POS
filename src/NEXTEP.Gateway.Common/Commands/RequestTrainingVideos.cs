using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace NEXTEP.Gateway.Common.Commands
{
    class RequestTrainingVideos : BaseCommand
    {
        public override void Parse()
        {
            string results = NEXTEP.Gateway.Common.API.TrainingVideos.GetTrainingVideos(CompanyIdentifier);
            ResultsWriter.WriteRaw(results);
        }
    }
}
