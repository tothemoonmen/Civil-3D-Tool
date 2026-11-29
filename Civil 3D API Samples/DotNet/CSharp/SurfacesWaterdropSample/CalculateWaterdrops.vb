Imports Autodesk.AutoCAD.Colors
Imports Autodesk.AutoCAD.ApplicationServices
Imports Autodesk.AutoCAD.DatabaseServices
Imports Autodesk.AutoCAD.EditorInput
Imports Autodesk.AutoCAD.Geometry
Imports Autodesk.AutoCAD.Runtime
Imports Autodesk.Civil.ApplicationServices
Imports Autodesk.Civil.DatabaseServices
Imports Autodesk.Civil

<Assembly: CommandClass(GetType(Autodesk.CivilizedDevelopment.CalculateWaterdrops))> 

Namespace Autodesk.CivilizedDevelopment
    Public Class CalculateWaterdrops
        <CommandMethod("CDS_CalculateWaterdrops")> _
        Public Sub CDS_CalculateWaterdrops()
            Dim acDoc As Document = Application.DocumentManager.MdiActiveDocument
            Using ts As Transaction = startTransaction()
                Dim surfaceId As ObjectId = promptForTinSurface()
                Dim surface As TinSurface = TryCast(surfaceId.GetObject(OpenMode.ForWrite), TinSurface)


                Dim drops As New ObjectIdCollection()
                For Each triangle As TinSurfaceTriangle In surface.Triangles
                    Dim centroid As Point2d = getTriangleCentroid(triangle)
                    ' calculate water-drop for the centroid
                    Dim oid As ObjectIdCollection = surface.Analysis.CreateWaterdrop(centroid, WaterdropObjectType.Polyline3D)
                    ' Save all the water-drops
                    For Each id As ObjectId In oid
                        drops.Add(id)
                    Next
                Next

                ' calculate the longest waterdrop, then filter out 
                ' anything that is 25% the longest or less. Those
                ' are the sinks.
                Dim longest As Double = calculateLongestWaterDrop(drops)

                ' Filter out the sinks
                Dim sinks As Point3dCollection = filterSinks(drops, longest)
                markSinks(ts, sinks)

                ts.Commit()
            End Using

        End Sub

        Private Function getTriangleCentroid(triangle As TinSurfaceTriangle) As Point2d
            ' The centroid is calculated from the cx and cy being:
            ' cx = (v1x + v2x + v3x) / 3
            ' cy = (v1y + v2y + v3y) / 3
            Dim cx As Double = (triangle.Vertex1.Location.X + triangle.Vertex2.Location.X + triangle.Vertex3.Location.X) / 3
            Dim cy As Double = (triangle.Vertex1.Location.Y + triangle.Vertex2.Location.Y + triangle.Vertex3.Location.Y) / 3
            Return New Point2d(cx, cy)
        End Function

        Private Function calculateLongestWaterDrop(drops As ObjectIdCollection) As Double
            Dim longest As Double = 0
            For Each id As ObjectId In drops
                Dim drop As Polyline3d = TryCast(id.GetObject(OpenMode.ForRead), Polyline3d)
                longest = If(drop.Length > longest, drop.Length, longest)
            Next
            Return longest
        End Function

        Private Function filterSinks(drops As ObjectIdCollection, longest As Double) As Point3dCollection
            Dim sinks As New Point3dCollection()
            For Each id As ObjectId In drops
                Dim drop As Polyline3d = TryCast(id.GetObject(OpenMode.ForRead), Polyline3d)
                If drop.Length > (longest * 0.25) Then
                    sinks.Add(drop.EndPoint)
                    Dim msg As String = [String].Format("Sink located at: ({0},{1})" & vbLf, drop.EndPoint.X, drop.EndPoint.Y)
                    write(msg)
                End If
            Next

            Return sinks
        End Function

        Private Sub markSinks(ts As Transaction, sinks As Point3dCollection)
            ' now lets mark each endpoint
            Dim acBlkTbl As BlockTable = TryCast(_currentDb.BlockTableId.GetObject(OpenMode.ForRead), BlockTable)
            Dim acBlkTblRec As BlockTableRecord = TryCast(acBlkTbl(BlockTableRecord.ModelSpace).GetObject(OpenMode.ForWrite), BlockTableRecord)
            ' set the point style
            _currentDoc.Database.Pdmode = 35
            _currentDoc.Database.Pdsize = 10
            For Each sink As Point3d In sinks
                Dim sinkPoint As New DBPoint(sink)
                sinkPoint.Color = Color.FromRgb(0, 255, 255)
                sinkPoint.SetDatabaseDefaults()
                acBlkTblRec.AppendEntity(sinkPoint)
                ts.AddNewlyCreatedDBObject(sinkPoint, True)
            Next
        End Sub

        Private ReadOnly Property _civilDoc() As CivilDocument
            Get
                Return CivilApplication.ActiveDocument
            End Get
        End Property

        Private ReadOnly Property _currentDoc() As Document
            Get
                Return Application.DocumentManager.MdiActiveDocument
            End Get
        End Property

        Private ReadOnly Property _currentDb() As Database
            Get
                Return _currentDoc.Database
            End Get
        End Property

        Private ReadOnly Property _editor() As Editor
            Get
                Return _currentDoc.Editor
            End Get
        End Property

        Private Function startTransaction() As Transaction
            Return _currentDb.TransactionManager.StartTransaction()
        End Function

        Private Sub write(message As String)
            _editor.WriteMessage(message)
        End Sub

        Private Function promptForTinSurface() As ObjectId
            Dim promptMsg As String = vbLf & "Select TIN Surface: "
            Dim rejectMsg As String = vbLf & "Selected entity is not a TIN Surface."
            Dim opts As New PromptEntityOptions(promptMsg)
            opts.SetRejectMessage(rejectMsg)
            opts.AddAllowedClass(GetType(TinSurface), False)
            Dim result As PromptEntityResult = _editor.GetEntity(opts)
            If result.Status = PromptStatus.OK Then
                Return result.ObjectId
            End If
            Return ObjectId.Null
        End Function
    End Class
End Namespace
