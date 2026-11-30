using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace NEXTEP.Gateway.OrderProcess
{
    internal sealed class StringWriterWithEncoding : StringWriter
    {
        private Encoding myEncoding;
        public StringWriterWithEncoding(Encoding encoding)  : base()
        {
            myEncoding = encoding;
        }
        public override Encoding Encoding
        {
            get
            {
                return myEncoding;
            }
        }
    }

}
