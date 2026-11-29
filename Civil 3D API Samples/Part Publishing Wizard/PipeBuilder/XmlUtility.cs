/*
* Copyright (C) 2011 by Autodesk, Inc. All Rights Reserved.
*
* By using this code, you are agreeing to the terms and conditions of
* the License Agreement included in the documentation for this code.
*
* AUTODESK MAKES NO WARRANTIES, EXPRESS OR IMPLIED, AS TO THE
* CORRECTNESS OF THIS CODE OR ANY DERIVATIVE WORKS WHICH INCORPORATE
* IT. AUTODESK PROVIDES THE CODE ON AN "AS-IS" BASIS AND EXPLICITLY
* DISCLAIMS ANY LIABILITY, INCLUDING CONSEQUENTIAL AND INCIDENTAL
* DAMAGES FOR ERRORS, OMISSIONS, AND OTHER PROBLEMS IN THE CODE.
*
* Use, duplication, or disclosure by the U.S. Government is subject
* to restrictions set forth in FAR 52.227-19 (Commercial Computer
* Software Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
* (Rights in Technical Data and Computer Software), as applicable.
*/
using System;
using System.Diagnostics;
using System.IO;
using System.Xml.Serialization;

using AeccPartPublishingWizard;

namespace AeccPartPublishingWizard
{
    public class XmlUtility<T> where T:class
    {
        /// <summary>
        /// Serialize a RootDocument to a output xml file
        /// </summary>
        /// <param name="rootDocument">RootDocument instance</param>
        /// <param name="outputXmlFileName">output xml file</param>
        public static void Serialize(T rootDocument, string outputXmlFileName)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(T));

                using (StreamWriter writer = new StreamWriter(outputXmlFileName))
                {
                    serializer.Serialize(writer, rootDocument);
                }
            }
            catch (Exception exp)
            {
                Debug.Print("Exception: {0}\r\nStack Trace: {1}", exp.Message, exp.StackTrace);
            }
        }

        /// <summary>
        /// De-serialize the giving xml file to a c# RootDocument object.
        /// </summary>
        /// <param name="inputXmlFileName">a giving xml name</param>
        /// <returns>RootDocument instance</returns>
        public static T Deserialize(string inputXmlFileName)
        {
            try
            {
                T rootDocument;
                XmlSerializer serializer = new XmlSerializer(typeof(T));

                using (FileStream stream = new FileStream(inputXmlFileName, FileMode.Open))
                {
                    rootDocument = (T)serializer.Deserialize(stream);
                }

                return rootDocument;
            }
            catch (Exception exp)
            {
                Debug.Print("Exception: {0}\r\nStack Trace: {1}", exp.Message, exp.StackTrace);
            }

            return null;
        }
    }
}
