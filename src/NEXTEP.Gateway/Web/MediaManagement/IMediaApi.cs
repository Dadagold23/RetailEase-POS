using System.IO;
using System.ServiceModel;
using System.ServiceModel.Activation;

namespace NEXTEP.Gateway.Web.MediaManagement
{
    [ServiceContract]
    public interface IMediaApi
    {
        [OperationContract]
        Stream GetImage(string fileName, string themeName, string customerId, string mediaType, string shared);
    }
}