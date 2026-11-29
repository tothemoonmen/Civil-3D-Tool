using System;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Security;
using System.Windows.Forms;
using Autodesk.AutoCAD.Runtime;
using Autodesk.Civil.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Interop;
using Autodesk.AECC.Interop.UiLand;
using Autodesk.AutoCAD.Interop.Common;


namespace DotNetComInterop;

public class Class1 : IExtensionApplication
{
    // COM objects:
    private Autodesk.AutoCAD.Interop.IAcadApplication m_oAcadApp = null;
    private Autodesk.AECC.Interop.UiLand.IAeccApplication m_oAeccApp = null;
    private Autodesk.AECC.Interop.Land.IAeccDatabase m_oAeccDb = null;
    string m_sAcadProdID = "AutoCAD.Application";
    string m_sAeccAppProgId = "AeccXUiLand.AeccApplication.13.9";
    private string m_sMessage = "";

    // .NET objects:
    private CivilDocument doc;
    private ObjectIdCollection alignments;
    private ObjectIdCollection sites;



    [CommandMethod("Interop")]
    public void Interop()
    {
        useNet();
        useCom();

    }

    private void useNet()
    {
        doc = Autodesk.Civil.ApplicationServices.CivilApplication.ActiveDocument;
        alignments = doc.GetAlignmentIds();
        sites = doc.GetSiteIds();
        string docInfo = $"\nHello World!\nThis document has {alignments.Count} alignments and {sites.Count} sites.\n";
        Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage(docInfo);
    }

    [DllImport("ole32.dll")]
    public static extern int GetActiveObjectExt(ref Guid rclsid, IntPtr reserved, [MarshalAs(UnmanagedType.Interface)] out object ppunk);

    private void useCom()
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
        }
        catch
        {
            MessageBox.Show("AutoCAD is not open or version is not right.");
        }
        if (m_oAcadApp != null)
        {
            m_oAeccApp = (IAeccApplication)m_oAcadApp.GetInterfaceObject(m_sAeccAppProgId);
            m_oAeccDb = (Autodesk.AECC.Interop.Land.IAeccDatabase)(m_oAeccApp.ActiveDocument.Database);

            long lCount = m_oAeccDb.PointGroups.Count;
            m_sMessage += $"Number of PointGroups = {lCount}\n";

            lCount = m_oAeccDb.Surfaces.Count;
            m_sMessage += $"Number of Surfaces = {lCount}\n\n";

            MessageBox.Show(m_sMessage);
            m_sMessage = "";

        }
    }

    #region IExtensionApplication Members

    public void Initialize() { }
    public void Terminate() { }

    #endregion
}
