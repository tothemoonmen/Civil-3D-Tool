using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// General Information about an assembly is controlled through the following 
// set of attributes. Change these attribute values to modify the information
// associated with an assembly.
[assembly: AssemblyTitle("AeccPartPublishingWizard")]
[assembly: AssemblyDescription("")]
#if DEBUG
[assembly: AssemblyConfiguration("NonProduction")]
#else
[assembly: AssemblyConfiguration("Production")]
#endif
//// Get this information from Autodesk.Aecc.AssemblyInformation
//[assembly: AssemblyCompany(Autodesk.Civil.AssemblyInformation.CompanyName)]
//[assembly: AssemblyProduct(Autodesk.Aecc.AssemblyInformation.ProductName)]
//[assembly: AssemblyCopyright(Autodesk.Aecc.AssemblyInformation.CopyrightNotice)]
//[assembly: AssemblyTrademark(Autodesk.Aecc.AssemblyInformation.LegalTrademarks)]
//[assembly: AssemblyFileVersion(Autodesk.Aecc.AssemblyInformation.FileVersion)]
//[assembly: AssemblyVersion(Autodesk.Aecc.AssemblyInformation.ProductVersion)]
//[assembly: AssemblyInformationalVersion(Autodesk.Aecc.AssemblyInformation.ProductVersion)]
// 
[assembly: AssemblyCulture("")]
// Setting ComVisible to false makes the types in this assembly not visible 
// to COM components.  If you need to access a type in this assembly from 
// COM, set the ComVisible attribute to true on that type.
[assembly: ComVisible(false)]
// The following GUID is for the ID of the typelib if this project is exposed to COM
[assembly: Guid("A7A1EF50-C5C0-4AA8-ABBD-8BB81209EF81")]

// avoid scanning public types
[assembly: Autodesk.AutoCAD.Runtime.CommandClass(typeof(AeccPartPublishingWizard.PartPublishingWizard))]
[assembly: Autodesk.AutoCAD.Runtime.ExtensionApplication(null)]


