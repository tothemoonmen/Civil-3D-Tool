// $Header: //depot/Plant/Develop/Piping/3rdParty/$(Configuration)/AdskConnectionPointMgd/ConnectionPointReferenceUtil.cs#1 $ $Change: 225702 $ $DateTime: 2010/10/29 12:10:30 $ $Author: lopezjo $
// $NoKeywords: $
//
// (C) Copyright 2010 by Autodesk, Inc.
//
// The information contained herein is confidential, proprietary
// to Autodesk, Inc., and considered a trade secret as defined
// in section 499C of the penal code of the State of California.
// Use of this information by anyone other than authorized
// employees of Autodesk, Inc. is granted only under a written
// non-disclosure agreement, expressly prescribing the scope
// and manner of such use.
//

#region Namespaces

using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Reflection;

using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using AcRx = Autodesk.AutoCAD.Runtime;

#endregion

namespace AeccPartPublishingWizard
{
    /// <summary>
    /// This class is used to work with a connection point. A connection point
    /// is a block reference that uses "ADSK_CONNECTION_POINT" as it's block 
    /// definition and has necessary XDATA needed to drive functionality.
    /// </summary>
    /// <seealso cref="ConnectionPointManager"/>
    public class ConnectionPointReferenceUtil
    {
        protected BlockReference m_blkRef = null;

        internal static string strRegApp     = /*NOXLATE*/"RegAppName";      // xml only
        internal static string strGuid       = /*NOXLATE*/"GUID";
        //internal static string strAttachedTo = /*NOXLATE*/"AttachedTo";
        internal static string strDwgHandle = /*NOXLATE*/"DWG Handle";
        internal static string strLocation   = /*NOXLATE*/"Location";        // xml only
        internal static string strDirection  = /*NOXLATE*/"Direction";       // xml only

        /// <summary>
        /// Private constructor; disallow external use
        /// </summary>
        private ConnectionPointReferenceUtil()
        {
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="blkRef">Connection point block reference to use.</param>
        public ConnectionPointReferenceUtil(BlockReference blkRef)
        {
            m_blkRef = blkRef;
        }

        #region Properties

        /// <summary>
        /// This property inspects the block reference to see if it is a valid
        /// connection point.
        /// </summary>
        public bool IsValid
        {
            get 
            {
                try
                {
                    Database db = m_blkRef.Database;
                    // Name of block may include XREF path information
                    //
                    using (Transaction tr = db.TransactionManager.StartTransaction())
                    {
                        ObjectId oid = m_blkRef.BlockTableRecord;
                        BlockTableRecord btr = (BlockTableRecord)tr.GetObject(oid, OpenMode.ForRead);
                        if (!btr.Name.Contains(PartPublishingWizard.BlockConnectorName))
                        {
                            return false;
                        }
                        tr.Commit();
                    }
                    Dictionary<string, string> props = GetProperties();
                    if (!props.ContainsKey(strGuid) ||
                        !props.ContainsKey(strDwgHandle))
                    {
                        return false;
                    }
                }
                catch
                {
                    // Any error results in the connection point
                    // being considered invalid.
                    return false;
                }
                return true;
            }
        }

        /// <summary>
        /// This property provides the block reference that represents the 
        /// connection point.
        /// </summary>
        public BlockReference BlockReference
        {
            get { return m_blkRef; }
        }

        /// <summary>
        /// This property is a helper to quickly get or set the block 
        /// reference's position.
        /// </summary>
        public Point3d Position
        {
            get
            {
                return m_blkRef.Position;
            }
            set
            {
                m_blkRef.Position = value;
            }
        }

        /// <summary>
        /// This property is a helper to quickly get or set the block
        /// reference's direction.
        /// </summary>
        /// <remarks>
        /// The direction is not the block's rotation but rather
        /// it's normal. 
        /// </remarks>
        public Vector3d Direction
        {
            get
            {
                return m_blkRef.Normal;
            }
            set
            {
                m_blkRef.Normal = value;
            }
        }

        /// <summary>
        /// This property returns the block reference's block name.
        /// </summary>
        /// <remarks>
        /// This method does not catch exceptions that may be triggered by ObjectARX's
        /// managed APIs. The method starts a transaction to open up a block table 
        /// record in read mode to obtain its name.
        /// Call this function within a try / catch block.
        /// </remarks>
        public string Name
        {
            get
            {
                string strBlockName = string.Empty;
                Database dwg = m_blkRef.Database;
                ObjectId oid = ObjectId.Null;
                using (Transaction tr = dwg.TransactionManager.StartTransaction())
                {
                    BlockTableRecord btr = (BlockTableRecord)tr.GetObject(
                        m_blkRef.BlockTableRecord, OpenMode.ForRead);
                    strBlockName = btr.Name;
                    tr.Commit();
                }
                return strBlockName;
            }
        }

        /// <summary>
        /// This property gets or sets the connection point's unique identifier.
        /// </summary>
        /// <remarks>
        /// This property will throw an exception in case of error.
        /// Call this method within a try / catch block.
        /// </remarks>
        public Guid Guid
        {
            get
            {
                string strValue = GetProperty(strGuid);
                return new Guid(strValue);
            }
            set
            {
                SetProperty(strGuid, value.ToString());
            }
        }

        /// <summary>
        /// This property gets or sets the entity the connection point 
        /// is attached to.
        /// </summary>
        /// <remarks>
        /// This property will throw an exception in case of error.
        /// Call this method within a try / catch block.
        /// </remarks>
        public Handle AttachedTo
        {
            get
            {
                string strValue = GetProperty(strDwgHandle);
                long ln = Convert.ToInt64(strValue, 16);
                return new Handle(ln);
            }
            set
            {
                SetProperty(strDwgHandle, value.ToString());
            }
        }

        #endregion
        #region Methods

        /// <summary>
        /// This method returns all the properties stored in XDATA
        /// for the RegAppName of ADSK_CONNECTION_POINT.
        /// </summary>
        /// <returns>Dictionary of property name, value pairs.</returns>
        /// <remarks>
        /// This method will throw an exception if the block reference
        /// does not contain the expected XDATA.
        /// Call this method within a try / catch block.
        /// </remarks>
        public Dictionary<string, string> GetProperties()
        {
            Dictionary<string, string> props = new Dictionary<string, string>();
            using (ResultBuffer rb = 
                m_blkRef.GetXDataForApplication( PartPublishingWizard.BlockConnectorName))
            {
                if (rb != null)
                {
                    bool bIsPropertyName = true;
                    string pn = string.Empty;
                    foreach (TypedValue tv in rb)
                    {
                        if (tv.TypeCode == (short)DxfCode.ExtendedDataRegAppName)
                        {
                            continue;   // skip 
                        }
                        if (tv.TypeCode != (short)DxfCode.ExtendedDataAsciiString)
                        {
                            throw new AcRx.Exception(AcRx.ErrorStatus.InvalidDxfCode);
                        }
                        if (bIsPropertyName)
                        {
                            pn = tv.Value.ToString();
                        }
                        else
                        {
                            props.Add(pn, tv.Value.ToString());
                        }
                        bIsPropertyName = !bIsPropertyName;
                    }
                }
            }
            return props;
        }

        /// <summary>
        /// This method saves all the property name / value pairs to
        /// the connection point's XDATA.
        /// </summary>
        /// <param name="props">Dictionary of property name/value pairs.</param>
        /// <remarks>
        /// Any error setting the XDATA may trigger an exception.
        /// Call this method within a try / catch block.
        /// </remarks>
        public void SetProperties(Dictionary<string, string> props)
        {
            using (ResultBuffer rb = new ResultBuffer())
            {
                rb.Add(new TypedValue((int)DxfCode.ExtendedDataRegAppName,
                    PartPublishingWizard.BlockConnectorName));

                foreach (KeyValuePair<string, string> kvp in props)
                {
                    rb.Add(new TypedValue((int)DxfCode.ExtendedDataAsciiString, kvp.Key));
                    rb.Add(new TypedValue((int)DxfCode.ExtendedDataAsciiString, kvp.Value));
                }

                m_blkRef.XData = rb;
            }
        }

        /// <summary>
        /// This method returns a specific property value.
        /// </summary>
        /// <returns>Property value as a string.</returns>
        /// <param name="propName">The property name.</param>
        /// <remarks>
        /// This method will throw an exception if the block reference
        /// does not contain the expected XDATA or if the requested 
        /// property is missing. It is more efficient to use GetProperties()
        /// and reuse the dictionary of property name / value pairs.
        /// Call this method within a try / catch block.
        /// </remarks>
        /// <seealso cref="GetProperties"/>
        public string GetProperty(string propName)
        {
            Dictionary<string, string> props = GetProperties();
            return props[propName];
        }

        /// <summary>
        /// This method assigns property name and value pair.
        /// </summary>
        /// <param name="propName">The property name.</param>
        /// <param name="propValue">The property value.</param>
        /// <remarks>
        /// This method will throw an exception if the block reference
        /// does not contain the expected XDATA. It is more efficient 
        /// to use SetProperties() to set multiple properties.
        /// Call this method within a try / catch block.
        /// </remarks>
        /// <seealso cref="GetProperties"/>
        public void SetProperty(string propName, string propValue)
        {
            Dictionary<string, string> props = GetProperties();
            props[propName] = propValue;
            SetProperties(props);
        }

        /// <summary>
        /// This method save to XML all the connection point properties.
        /// </summary>
        /// <param name="strXmlFileName">The XML file name to save to.</param>
        /// <remarks>
        /// This method will throw an exception if an error is encountered.
        /// Call this method within a try / catch block.
        /// </remarks>
        public void SaveToXml(string strXmlFileName)
        {
            if (!IsValid)
            {
                throw new AcRx.Exception(AcRx.ErrorStatus.WrongObjectType);
            }
            Dictionary<string, string> props = new Dictionary<string, string>();

            // Add non-XDATA properties first
            //
            props[strRegApp] = PartPublishingWizard.BlockConnectorName;
            props[strLocation] = Position.ToString();
            props[strDirection] = Direction.ToString();

            foreach (KeyValuePair<string, string> kvp in GetProperties())
            {
                props[kvp.Key] = kvp.Value;
            }

//            ConnectionPointManager.SaveProperties(strXmlFileName, props);
        }

        #endregion
    }
}
