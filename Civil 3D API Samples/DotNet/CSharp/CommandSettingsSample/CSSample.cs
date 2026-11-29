using System;
using System.Text;
using Autodesk.AutoCAD.Runtime;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.Settings;
using System.Reflection;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.EditorInput;
using System.Collections;
using Autodesk.AutoCAD.Windows;
using System.IO;
using System.Xml;

namespace CommandSettingsSample;

/// <summary>
/// This sample illustrates the Civil 3D .NET Command Settings API
/// It exports a list of all command settings in one Civil document as
/// an xml document.
/// </summary>

public class CSSample : IExtensionApplication
{

    private Editor _ed;
    private XmlWriter _xml;
    private string _file;

    /// <summary>
    /// Command to export command settings.
    /// </summary>
    [CommandMethod("ExportCS")]
    public void ExportCommandSettings()
    {
        System.Windows.Forms.SaveFileDialog sfd = new();
        sfd.Filter = "XML Files (*.xml)|*.xml";
        sfd.DefaultExt = "xml";
        sfd.FileName = "cmd_settings.xml";
        sfd.Title = "Export command settings";

        if (sfd.ShowDialog() == System.Windows.Forms.DialogResult.OK)
        {
            _file = sfd.FileName;
        }
        else
        {
            return;
        }

        CivilDocument doc = Autodesk.Civil.ApplicationServices.CivilApplication.ActiveDocument;
        _ed = Application.DocumentManager.MdiActiveDocument.Editor;

        _xml = XmlWriter.Create(_file, new XmlWriterSettings
        {
            Indent = true,
            Encoding = System.Text.Encoding.UTF8,
            NewLineOnAttributes = false
        });
        _xml.WriteStartDocument();
        _xml.WriteStartElement("CommandSettings");

        // Get all the settings defined in AeccDbMgd using Reflection
        Type[] types = new Type[] { typeof(Autodesk.Civil.Settings.SettingsRoot) };
        Assembly aeccdbmgd = typeof(CivilDocument).Module.Assembly;
        Type[] types2 = aeccdbmgd.GetTypes();
        foreach (Type t in types2)
        {
            // A command setting's class name contains "SettingsCmd", and is derived from SettingsAmbient (or
            // derived from a child of SettingsAmbient)
            if (t.Name.Contains("SettingsCmd")
                && (t.BaseType.Name.Contains("SettingsAmbient")
                    || t.BaseType.BaseType.Name.Contains("SettingsAmbient")))
            {
                _ed.WriteMessage($"Command Setting found: {t.Name}\n");
                _xml.WriteStartElement("CommandSetting");
                _xml.WriteAttributeString("name", t.Name);

                try
                {
                    ConstructorInfo conInfo = t.GetConstructor(BindingFlags.NonPublic | BindingFlags.Instance, null, types, null);
                    object[] s4 = new object[] { doc.Settings };

                    SettingsAmbient settingsAmbient = (SettingsAmbient)conInfo.Invoke(s4);
                    // This gets the properties of the class and adds it to the xml string
                    GetPropsOfObj(settingsAmbient);
                }
                catch (System.Exception e)
                {
                    _ed.WriteMessage($"Error: {e.Message}\n{e.GetType()}\n");
                }

                _xml.WriteEndElement(); // CommandSetting
            }
        }
        _xml.WriteEndElement(); // CommandSettings
        _xml.Flush();
        _xml.Close();

        _ed.WriteMessage("DONE\n");
    }

    /// <summary>
    /// Gets the properites for an object using Reflection
    /// </summary>
    /// <param name="obj">The object to inspect</param>
    private void GetPropsOfObj(Object obj)
    {
        Type type = obj.GetType();
        PropertyInfo[] properties = type.GetProperties(BindingFlags.Public | BindingFlags.Instance);
        foreach (PropertyInfo propInfo in properties)
        {
            object[] obsoleteattri = propInfo.GetCustomAttributes(typeof(System.ObsoleteAttribute), true);

            if (obsoleteattri.Length > 0)
            {
                continue;
            }
            object prop = null;
            try
            {
                prop = type.InvokeMember(propInfo.Name, BindingFlags.GetProperty, null, obj, new object[0]);
            }
            catch (System.Exception e)
            {
                _ed.WriteMessage($"Error: {type.Name}.{propInfo.Name} - {e.Message}\n{e.GetType()}\n");
            }

            if (prop.GetType().Name.Contains("Settings"))
            {
                _xml.WriteStartElement("Property");
                _xml.WriteAttributeString("name", propInfo.Name);
                GetPropsOfObj(prop);
                _xml.WriteEndElement();
            }
            else if (prop.GetType().Name.Contains("Property"))
            {
                Type propType = prop.GetType();
                try
                {
                    object val = propType.InvokeMember("Value", BindingFlags.GetProperty, null, prop, new object[0]);
                    String strvalue = val.ToString();
                    if (strvalue.Contains("<") || strvalue.Contains(">"))
                    {
                        strvalue = strvalue.Replace("<", "").Replace(">", "");
                    }

                    _xml.WriteStartElement("Property");
                    _xml.WriteAttributeString("name", propInfo.Name);
                    _xml.WriteAttributeString("value", strvalue);
                    _xml.WriteEndElement();
                }
                catch (System.Exception e)
                {
                    _ed.WriteMessage($"Error: {type.Name}.{propInfo.Name}.{propType.Name}.Value - {e.Message}\n{e.GetType()}\n");
                }
            }
            else
            {
                _ed.WriteMessage("Didn't process: {0} {1}\n", propInfo.Name, propInfo.PropertyType.ToString());
            }
        }
    }

    public void Initialize()
    {
    }
    public void Terminate()
    {
    }
}

