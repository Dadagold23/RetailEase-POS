using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;
using System.Data.SqlClient;

namespace NEXTEP.Gateway.OrderProcess
{
    internal interface ICollection
    {
        /// <summary>
        /// deserialize the collection from an xml string
        /// </summary>
        /// <param name="xml"></param>
        void Deserialize(string xml);


        /// <summary>
        /// serialze the collection into an xml document
        /// </summary>
        /// <returns></returns>
        string Serialize();


        /// <summary>
        /// Saves the contexts of the xml collection to the database
        /// </summary>
        void Save(SqlConnection connection, SqlTransaction transaction, DateTime timeStamp);

        /// <summary>
        /// Load up the collection for the passed in Order Process
        /// </summary>
        /// <param name="orderProcessId"></param>
        void Load(bool loadParents);


        void Dispose();
    }
}
