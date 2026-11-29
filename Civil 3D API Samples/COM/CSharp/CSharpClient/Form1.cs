//
// (C) Copyright 2008 by Autodesk, Inc.
//
// Permission to use, copy, modify, and distribute this software in
// object code form for any purpose and without fee is hereby granted,
// provided that the above copyright notice appears in all copies and
// that both that copyright notice and the limited warranty and
// restricted rights notice below appear in all supporting
// documentation.
//
// AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS.
// AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
// MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC.
// DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
// UNINTERRUPTED OR ERROR FREE.
//
// Use, duplication, or disclosure by the U.S. Government is subject to
// restrictions set forth in FAR 52.227-19 (Commercial Computer
// Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
// (Rights in Technical Data and Computer Software), as applicable.
// 
///////////////////////////////////////////////////////////////////////////////
using Autodesk.AECC.Interop.UiLand;
using Autodesk.AutoCAD.Interop;
using Autodesk.AutoCAD.Interop.Common;
using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CSharpClientApplication
{
    /// <summary>
    /// Summary description for Form1.
    /// </summary>
    public class Form1 : System.Windows.Forms.Form
    {
        private System.Windows.Forms.Button Launch_Civil_3D_btn;
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.Container components = null;
        private System.Windows.Forms.Button Project_Statistics_Btn;

        private Autodesk.AutoCAD.Interop.IAcadApplication m_oAcadApp = null;
        private Autodesk.AECC.Interop.UiLand.IAeccApplication m_oAeccApp = null;
        private Autodesk.AECC.Interop.UiLand.IAeccDocument m_oAeccDoc = null;
        private Autodesk.AECC.Interop.Land.IAeccDatabase m_oAeccDb = null;

        string m_sAcadProdID = "AutoCAD.Application.26";
        readonly string m_sAeccAppProgId = "AeccXUiLand.AeccApplication.13.9";
    
        private string m_sMessage="";


        public Form1()
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();

            //
            // TODO: Add any constructor code after InitializeComponent call
            //
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose( bool disposing )
        {
            if( disposing )
            {
                if (components != null) 
                {
                    components.Dispose();
                }
            }
            base.Dispose( disposing );
        }

        #region Windows Form Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Launch_Civil_3D_btn = new System.Windows.Forms.Button();
            this.Project_Statistics_Btn = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // Launch_Civil_3D_btn
            // 
            this.Launch_Civil_3D_btn.Location = new System.Drawing.Point(48, 16);
            this.Launch_Civil_3D_btn.Name = "Launch_Civil_3D_btn";
            this.Launch_Civil_3D_btn.Size = new System.Drawing.Size(208, 32);
            this.Launch_Civil_3D_btn.TabIndex = 0;
            this.Launch_Civil_3D_btn.Text = "Launch Autodesk Civil 3D";
            this.Launch_Civil_3D_btn.Click += new System.EventHandler(this.Launch_Civil_3D_btn_Click);
            // 
            // Project_Statistics_Btn
            // 
            this.Project_Statistics_Btn.Location = new System.Drawing.Point(48, 64);
            this.Project_Statistics_Btn.Name = "Project_Statistics_Btn";
            this.Project_Statistics_Btn.Size = new System.Drawing.Size(208, 32);
            this.Project_Statistics_Btn.TabIndex = 1;
            this.Project_Statistics_Btn.Text = "Project Details";
            this.Project_Statistics_Btn.Click += new System.EventHandler(this.Project_Statistics_Btn_Click);
            // 
            // Form1
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.ClientSize = new System.Drawing.Size(292, 126);
            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                                                                          this.Project_Statistics_Btn,
                                                                          this.Launch_Civil_3D_btn});
            this.Name = "Form1";
            this.Text = "C-Sharp Client Application";
            this.Closing += new System.ComponentModel.CancelEventHandler(this.Form1_Closing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }
        #endregion

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() 
        {
            Application.Run(new Form1());
        }

        [DllImport("ole32.dll")]
        public static extern int GetActiveObjectExt(ref Guid rclsid, IntPtr reserved, [MarshalAs(UnmanagedType.Interface)] out object ppunk);

        private void Launch_Civil_3D_btn_Click(object sender, System.EventArgs e)
        {
            try
            {
                object obj = null;
                var type = Type.GetTypeFromProgID(m_sAcadProdID);
                var guid = type.GUID;

                GetActiveObjectExt(ref guid, IntPtr.Zero, out obj);
                if (obj != null)
                {
                    m_oAcadApp = obj as AcadApplication;
                }
                else
                {
                    System.Type AcadProg = System.Type.GetTypeFromProgID(m_sAcadProdID);
					m_oAcadApp  = (Autodesk.AutoCAD.Interop.IAcadApplication)System.Activator.CreateInstance(AcadProg, true);
                }
            }
            catch (Exception /*ex*/)
            {
                System.Type AcadProg = System.Type.GetTypeFromProgID(m_sAcadProdID);
                m_oAcadApp  = (Autodesk.AutoCAD.Interop.IAcadApplication)System.Activator.CreateInstance(AcadProg, true);
                //Instead above two lines of code, simply use following new (). 
                //However, this always creates an instance of the 
                //AutoCAD even if it is already running.
            }

            if (m_oAcadApp != null)
            {
                m_oAcadApp.Visible = true;
                Project_Statistics_Btn.Enabled = true;
            }       
        }

        private void Project_Statistics_Btn_Click(object sender, System.EventArgs e)
        {
            //Construct AeccApplication object, Document and Database objects
            if (m_oAcadApp != null)
            {
                m_oAeccApp = (Autodesk.AECC.Interop.UiLand.IAeccApplication)m_oAcadApp.GetInterfaceObject(m_sAeccAppProgId);
                m_oAeccDoc = (Autodesk.AECC.Interop.UiLand.IAeccDocument)m_oAeccApp.ActiveDocument;
                m_oAeccDb = (Autodesk.AECC.Interop.Land.IAeccDatabase)m_oAeccApp.ActiveDocument.Database;

                long lCount = m_oAeccDb.PointGroups.Count;
                m_sMessage += "Number of PointGroups = " + lCount.ToString() +"\n";     
            
                lCount = m_oAeccDb.Surfaces.Count;
                m_sMessage += "Number of Surfaces = " + lCount.ToString() + "\n\n";
                        
                MessageBox.Show(m_sMessage);
                m_sMessage="";
            }
        }

        private void Form1_Load(object sender, System.EventArgs e)
        {
            Project_Statistics_Btn.Enabled = false;
        }

        private void Form1_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            m_oAcadApp = null;
            m_oAeccApp = null;
            m_oAeccDoc = null;
            m_oAeccDb = null;

            //If you close the AutoCAD while this application is still active,
            //AutoCAD crashes. If you close this application first and close AutoCAD no issues.     
        }

    }
}
