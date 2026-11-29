// (C) Copyright 2025 Autodesk, Inc.  All rights reserved.
//
// Permission to use, copy, modify, and distribute these source code samples is
// hereby granted, provided that (i) you must clearly identify any modified 
// source code files and any resulting binary files as works developed by you,
// and not by Autodesk;  and (ii) you may distribute the resulting binary files
// of the source code samples in works that are commercially distributed 
// software applications only if:  (a) such applications require an Autodesk
// product to operate; and (b) such applications contain, subject to Autodesk's
// sole discretion, significant features and functionality in addition to the 
// source code samples so that the source code samples are not the primary
// source of value.  In any copy of the source code samples, derivative works,
// and resulting binary files, you must include the copyright notices of 
// Autodesk, Inc., the limited warranty and restricted rights notice below, and
// (if modified) the following statement: "This software contains copyrighted 
// code owned by Autodesk but has been modified and is not endorsed by Autodesk
// in its modified form".
//
// AUTODESK PROVIDES THIS SOFTWARE "AS IS" AND WITH ALL FAULTS.  AUTODESK MAKES
// NO WARRANTIES, EXPRESS OR IMPLIED, AS TO NONINFRINGEMENT OF THIRD PARTY
// RIGHTS, MERCHANTABILITY, OR FITNESS FOR ANY PARTICULAR PURPOSE. IN NO EVENT
// WILL AUTODESK BE LIABLE TO YOU FOR ANY CONSEQUENTIAL, INCIDENTAL OR SPECIAL
// DAMAGES, INCLUDING ANY LOST PROFITS OR LOST SAVINGS, EVEN IF AUTODESK HAS
// BEEN ADVISED OF THE POSSIBILITY OF SUCH DAMAGES, OR FOR ANY CLAIM BY ANY
// THIRD PARTY. AUTODESK DOES NOT WARRANT THAT THE OPERATION OF THE SOFTWARE
// WILL BE UNINTERRUPTED OR ERROR FREE.
//
// Use, duplication, or disclosure by the U.S. Government is subject to 
// restrictions set forth in FAR 52.227-19 (Commercial ComputerSoftware -
// Restricted Rights) and DFAR 252.227-7013(c)(1)(ii) (Rights in Technical Data
// and Computer Software), as applicable.
//
// You may not export the source code samples or any derivative works, 
// resulting binaries, or any related technical documentation,  in violation of
// U.S. or other applicable export control laws.
//
using System;

// AutoCAD References
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
// Civil 3D References
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;


namespace Autodesk.Civil.Samples
{
    /// <summary>
    /// Base class for all sample command extensions.
    /// </summary>
    public class ExampleBase
    {
        #region Documents and Database Access

        /// <summary>
        /// Returns instance to active AutoCAD document.
        /// </summary>
        protected Document _acaddoc
        {
            get
            {
                if (null == m_AcadDocument)
                {
                    m_AcadDocument =
                        Application.DocumentManager.MdiActiveDocument;
                }
                return m_AcadDocument;
            }
        }

        /// <summary>
        /// Returns instance to active Civil 3D document.
        /// </summary>
        protected CivilDocument _civildoc
        {
            get
            {
                if (null == m_CivilDocument)
                {
                    m_CivilDocument = CivilApplication.ActiveDocument;
                }
                return m_CivilDocument;
            }
        }

        /// <summary>
        /// Returns the document's editor instance.
        /// </summary>
        protected Editor _editor
        {
            get
            {
                return _acaddoc.Editor;
            }
        }

        #endregion

        #region Civil 3D Objects Access

        protected CogoPointCollection _cogopoints
        {
            get
            {
                return _civildoc.CogoPoints;
            }
        }

        #endregion

        /// <summary>
        /// Creates a new database transaction that allows to open,
        /// read, and modified objects in the database.
        /// </summary>
        /// <returns>Returns a new database transaction.</returns>
        protected Transaction startTransaction()
        {
            return _acaddoc.TransactionManager.StartTransaction();
        }

        /// <summary>
        /// Writes the specified message to the AutoCAD command-line
        /// output.
        /// </summary>
        /// <param name="msg">String output.</param>
        protected void write(string msg)
        {
            _editor.WriteMessage(msg);
        }

        /// <summary>
        /// Prompts user to select an entity of a specific type.
        /// </summary>
        /// <param name="promptMsg">Prompt message.</param>
        /// <param name="entType">Entity type.</param>
        /// <returns>ObjectId for the selected entity.</returns>
        protected ObjectId promptForEntity(string promptMsg, Type entType)
        {
            string rejectMsg = "\nSelected entity is not a " + entType.Name;
            PromptEntityOptions opts = new PromptEntityOptions(promptMsg);
            opts.SetRejectMessage(rejectMsg);
            opts.AddAllowedClass(entType, false);
            PromptEntityResult result = _editor.GetEntity(opts);
            if (result.Status == PromptStatus.OK)
            {
                return result.ObjectId;
            }
            return ObjectId.Null;
        }

        private Document m_AcadDocument = null;
        private CivilDocument m_CivilDocument = null;

    }

}
