using AutoMapper;
using System;
using NEXTEP.Gateway.Areas.DashBoard.Models;
using NEXTEP.Gateway.Common.Repository.DataTransferObjects;

namespace NEXTEP.Gateway
{
    public class AutoMapperInitializer
    {
        public static void Initialize()
        {
            Mapper.Initialize(cfg =>
            {
                cfg.AddProfiles(typeof(AutoMapperInitializer));
            });
        }
    }
}