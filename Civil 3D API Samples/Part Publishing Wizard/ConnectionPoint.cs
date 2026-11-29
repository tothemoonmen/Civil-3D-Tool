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
using System.Collections.Generic;
using System.Xml.Serialization;


// Autocad
using Autodesk.AutoCAD;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;

namespace AeccPartPublishingWizard
{
    [Serializable]
    public class Property
    {
        public Property()
        {
        }

        public Property(string name, string value)
        {
            this.Name = name;
            this.Value = value;
        }

        [XmlAttribute]
        public string Name
        {
            get;
            set;
        }

        [XmlAttribute]
        public string Value
        {
            get;
            set;
        }
    }

    [Serializable]
    public class ConnectionPoint
    {
        public ConnectionPoint()
        {
            this.Properties = new List<Property>();
        }

        public ConnectionPoint(Point3d origin, Vector3d dirVector)
        {
            this.Location = origin;
            this.Direction = dirVector;
            this.Properties = new List<Property>();
        }

        [XmlAttribute]
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// Location of the connection point
        /// </summary>
        public Point3d Location
        {
            get;
            set;
        }

        /// <summary>
        /// Direction for the connection point
        /// </summary>
        public Vector3d Direction
        {
            get;
            set;
        }

        /// <summary>
        /// Owner Solid's Part ID (GUID)
        /// </summary>
        public Guid OwnerPartGuid
        {
            get;
            set;
        }

        public List<Property> Properties
        {
            get;
            set;
        }
    }
}
