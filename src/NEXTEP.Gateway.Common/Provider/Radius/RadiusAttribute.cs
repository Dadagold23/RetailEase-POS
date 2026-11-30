using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;

namespace NEXTEP.Gateway.Common.Provider.Radius
{
    public class RadiusAttribute
    {
        public byte Index { get; set; }
        public string Name { get; set; }
        public byte[] Attribute { get; set; }
        public byte[] Packet { get; set; }

        public RadiusAttribute(byte type, string val)
        {
            AssembleAttribute(type, val);
        }

        public RadiusAttribute(byte type, byte[] val)
        {
            AssembleAttribute(type, val);
        }

        /// <summary>
        /// This Method assembles a radius Attribute                     
        /// </summary>
        public bool AssembleAttribute(byte type, string val)
        {
            bool result = false;

            if (type == 4 || type == 8) //IP Addresses
            {
                try
                {
                    Attribute = IPAddress.Parse(val).GetAddressBytes();
                    byte[] pThisPaket = new byte[Attribute.Length + 2];
                    pThisPaket[0] = type; // The Type Field
                    pThisPaket[1] = Convert.ToByte(pThisPaket.Length);
                    Array.Copy(Attribute, 0, pThisPaket, 2, Attribute.Length);
                    Packet = pThisPaket;
                    Index = type;
                    Name = RadiusUtility.TypeToString(type);
                    result = true;
                }
                catch (Exception)
                {
                    Index = 0;
                    result = false;
                }
            } 
            else
            {
                byte[] pThisPaket = new byte[val.Length + 2];
                pThisPaket[0] = type; // The Type Field
                pThisPaket[1] = Convert.ToByte(pThisPaket.Length);
                Attribute = System.Text.Encoding.ASCII.GetBytes(val);
                Array.Copy(Attribute, 0, pThisPaket, 2, val.Length);
                Packet = pThisPaket;
                Index = type;
                Name = RadiusUtility.TypeToString(type);
                result = true;
            }
            return result;
        }


        /// <summary>
        /// This Method assembles a radius Attribute                     
        /// </summary>
        private void AssembleAttribute(byte type, byte[] val)
        {
            byte[] pThisPaket = new byte[val.Length + 2];
            pThisPaket[0] = type; // The Type Field
            pThisPaket[1] = Convert.ToByte(pThisPaket.Length);

            Attribute = val;
            Array.Copy(Attribute, 0, pThisPaket, 2, val.Length);

            Packet = pThisPaket;
            Index = type;
            Name = RadiusUtility.TypeToString(type);
        }

    } 
}
