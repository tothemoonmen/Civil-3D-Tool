using System;
using System.Collections.Generic;
using System.Reflection;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;

namespace Civil3DReader
{
    public sealed class PipeInfo
    {
        public ObjectId ObjectId { get; init; }
        public Dictionary<string, string?> Properties { get; } = new();
    }

    public class PipeReader : IExtensionApplication
    {
        public static IReadOnlyList<PipeInfo> Pipes { get; private set; } = Array.Empty<PipeInfo>();

        #region IExtensionApplication Members

        public void Initialize()
        {
            Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage("Program Working");
            //throw new System.Exception("The method or operation is not implemented.");
        }

        public void Terminate()
        {
            //throw new System.Exception("The method or operation is not implemented.");
        }

        [CommandMethod("HelloWorld")]
        public void HelloWorld()
        {
            Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage("\nHello World!\n");
            CivilDocument doc = Autodesk.Civil.ApplicationServices.CivilApplication.ActiveDocument;
            ObjectIdCollection alignments = doc.GetAlignmentIds();
            ObjectIdCollection sites = doc.GetSiteIds();
            String docInfo = String.Format("\nHello World!\nThis document has {0} alignments and {1} sites.\n", alignments.Count, sites.Count);
            Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage(docInfo);
        }

        [CommandMethod("GetPipeInfo")]
        public List<PipeInfo> GetPipeInfo()
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            CivilDocument civilDocument = CivilApplication.ActiveDocument;
            List<PipeInfo> pipeInfo = new();

            using (Transaction transaction =
                   document.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId networkId in civilDocument.GetPipeNetworkIds())
                {
                    Network? network =
                        transaction.GetObject(networkId, OpenMode.ForRead) as Network;

                    if (network is null)
                    {
                        continue;
                    }

                    foreach (ObjectId pipeId in network.GetPipeIds())
                    {
                        Pipe? pipe =
                            transaction.GetObject(pipeId, OpenMode.ForRead) as Pipe;

                        if (pipe is null)
                        {
                            continue;
                        }

                        PipeInfo info = new() { ObjectId = pipeId };

                        foreach (PropertyInfo property in pipe.GetType()
                                     .GetProperties(BindingFlags.Instance | BindingFlags.Public))
                        {
                            if (property.GetIndexParameters().Length != 0 ||
                                !property.CanRead)
                            {
                                continue;
                            }

                            try
                            {
                                object? value = property.GetValue(pipe);
                                info.Properties[property.Name] = value?.ToString();
                            }
                            catch
                            {
                                info.Properties[property.Name] = null;
                            }
                        }

                        pipeInfo.Add(info);
                    }
                }

                transaction.Commit();
            }

            Pipes = pipeInfo;

            document.Editor.WriteMessage(
                $"\nFound {Pipes.Count} pipe(s).\n");

            foreach (PipeInfo info in Pipes)
            {
                document.Editor.WriteMessage(
                    $"\n--- Pipe: {info.ObjectId} ---\n");

                foreach (KeyValuePair<string, string?> property in info.Properties)
                {
                    document.Editor.WriteMessage(
                        $"  {property.Key}: {property.Value ?? "<null>"}\n");
                }
            }

            document.Editor.WriteMessage("\nPipe information complete.\n");
            return pipeInfo;
        }
        #endregion
    }
}