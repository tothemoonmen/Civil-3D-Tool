' Copyright {2025} by Autodesk, Inc.
'
' Permission to use, copy, modify, and distribute this software for
' any purpose and without fee is hereby granted, provided that the
' above copyright notice appears in all copies and  that both that
' copyright notice and the limited warranty and  restricted rights
' notice below appear in all supporting  documentation.
'
' AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS.
' AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
' MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE. AUTODESK, INC.
' DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
' UNINTERRUPTED OR ERROR FREE.
'
' Use, duplication, or disclosure by the U.S. Government is subject to
' restrictions set forth in FAR 52.227-19 (Commercial Computer
' Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
' (Rights in Technical Data and Computer Software), as applicable.
'
'


Option Explicit On
Option Strict Off

Imports System
Imports Autodesk.AutoCAD.Runtime
Imports Autodesk.AutoCAD.ApplicationServices
Imports Autodesk.AutoCAD.DatabaseServices
Imports Autodesk.AutoCAD.EditorInput
Imports Autodesk.AutoCAD.Geometry
Imports Autodesk.Civil.DatabaseServices.Styles
Imports Autodesk.Civil.ApplicationServices
Imports Autodesk.Civil.DatabaseServices

<Assembly: CommandClass(GetType(AlignmentSample))> 
<Assembly: ExtensionApplication(GetType(AlignmentSample))> 

Module AlignmentCreation
    Public Class AlignmentSample
        Implements Autodesk.AutoCAD.Runtime.IExtensionApplication

        Const ALIGNMENT_NAME As String = "Sample alignment"
        Const ALIGNMENT_NAME_POLINE As String = "Sample alignment polyline"
        Const ALIGNMENT_STYLE_NAME As String = "Sample style"
        Const ALIGNMENT_LABEL_STYLE_SET_NAME As String = "Sample label style set"
        Const SITE_NAME As String = "Sample Site"

        Private m_doc As CivilDocument = Nothing
        Private m_trans As Transaction = Nothing
        Private m_Database As Database = Nothing
        Private m_Editor As Editor = Nothing

        Private m_AlignmentLabelStyleSetId As ObjectId = ObjectId.Null
        Private m_AligmentStyleId As ObjectId = ObjectId.Null
        Private m_SiteId As ObjectId = ObjectId.Null
        Private m_Alignment As Alignment = Nothing


        ''' <summary>
        ''' Implement Initialize of IExtensionApplication
        ''' </summary>
        ''' <remarks></remarks>
        Sub Initialize() Implements Autodesk.AutoCAD.Runtime.IExtensionApplication.Initialize

        End Sub



        ''' <summary>
        ''' Implement Terminate of IExtensionApplication
        ''' </summary>
        ''' <remarks></remarks>
        Sub Terminate() Implements Autodesk.AutoCAD.Runtime.IExtensionApplication.Terminate

        End Sub



        ''' <summary>
        ''' Initialize variables
        ''' </summary>
        ''' <remarks></remarks>
        Public Sub GetCivilObject()
            Dim docCol As Autodesk.AutoCAD.ApplicationServices.DocumentCollection = Application.DocumentManager
            m_Database = docCol.MdiActiveDocument.Database
            m_Editor = docCol.MdiActiveDocument.Editor
            m_doc = Autodesk.Civil.ApplicationServices.CivilApplication.ActiveDocument()
        End Sub



        ''' <summary>
        ''' Command Method attribute CreateAlignmentsByLayout
        ''' </summary>
        ''' <remarks></remarks>
        <CommandMethod("CreateAlignmentsByLayout")> _
    Public Sub AlignmentsByLayoutCreation()
            Try
                GetCivilObject()
                m_trans = m_Database.TransactionManager.StartTransaction()
                If (CreateAlignmentsByLayout() = False) Then
                    m_Editor.WriteMessage("Sample Alignment:  Error when creating alignment object by layout." + Convert.ToChar(10))
                End If
                m_trans.Commit()

            Catch ex As System.Exception

                If m_trans IsNot Nothing Then m_trans.Abort()
            Finally

                If m_trans IsNot Nothing Then m_trans.Dispose()
            End Try

        End Sub



        ''' <summary>
        ''' Command Method attribute CreateAlignmentsByLWPolyline
        ''' </summary>
        ''' <remarks></remarks>
        <CommandMethod("CreateAlignmentsByLWPolyline")> _
    Public Sub AlignmentsByLWPolylineCreation()
            Try
                GetCivilObject()
                m_trans = m_Database.TransactionManager.StartTransaction()
                If (CreateAlignmentsByLWPolyline() = False) Then
                    m_Editor.WriteMessage("Sample Alignment:  Error when creating alignment object from polyline." + Convert.ToChar(10))
                End If
                m_trans.Commit()

            Catch ex As System.Exception

                If m_trans IsNot Nothing Then m_trans.Abort()
            Finally

                If m_trans IsNot Nothing Then m_trans.Dispose()
            End Try

        End Sub



        ''' <summary>
        ''' Creates an alignment based on the coordinates of a polyline
        ''' </summary>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function CreateAlignmentsByLWPolyline() As Boolean
            ' Alignments must be placed in a site, so we need to create a
            ' site first.
            CreateSite()

            Dim oAlignments As ObjectIdCollection
            oAlignments = GetSite().GetAlignmentIds
            For i = 0 To oAlignments.Count - 1
                Dim oCurAlignment As Alignment = m_trans.GetObject(oAlignments(i), OpenMode.ForWrite)
                If (oCurAlignment.Name.Equals(ALIGNMENT_NAME_POLINE)) Then
                    oCurAlignment.Erase()
                End If
            Next i

            ' This alignment will be based on a lightweight (2D) polyline
            ' entity.  Make a polyline and get its object ID.
            Dim dObjId As ObjectId
            dObjId = CreatePolyline()
            If (dObjId.IsNull) Then
                m_Editor.WriteMessage("Sample Alignment:  Error creating a polyline." + Convert.ToChar(10))
                Return False
            End If

            Dim plops As PolylineOptions = New PolylineOptions()
            plops.AddCurvesBetweenTangents = True
            plops.EraseExistingEntities = True
            plops.PlineId = dObjId

            ' Create a new alignment style.  We need one before we
            ' create an alignment.
            CreateAlignmentStyle(ALIGNMENT_STYLE_NAME)

            ' An alignment also needs an alignment label style set.
            ' We will call a function that creates a new one and
            ' returns its name.
            CreateAlignmentLabelStyleSet(ALIGNMENT_LABEL_STYLE_SET_NAME)

            ' collection of alignments.
            Dim oAlignmentId As ObjectId = Nothing

            Try
                oAlignmentId = Alignment.Create(m_doc, plops, ALIGNMENT_NAME_POLINE, SITE_NAME, "0", ALIGNMENT_STYLE_NAME, ALIGNMENT_LABEL_STYLE_SET_NAME)
            Catch ex As System.Exception
                MsgBox("Error when creating alignment from polyline")
                Return False
            End Try

            If (oAlignmentId.IsNull) Then
                m_Editor.WriteMessage("Sample Alignment:  Error creating alignment: " & Err.Description & " - " & Err.Number & Convert.ToChar(10))
                Return False
            End If


            Dim aligment As Alignment = m_trans.GetObject(oAlignmentId, OpenMode.ForWrite)

            ' Get station information
            Dim oAlignmentStations() As Station
            oAlignmentStations = aligment.GetStationSet(StationTypes.All, 30.0#, 10.0#)
            m_Editor.WriteMessage("Sample Alignment:  count of stations: " & oAlignmentStations.Count)

            Return True

        End Function



        ''' <summary>
        ''' Creates an alignment by layout
        ''' </summary>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function CreateAlignmentsByLayout() As Boolean
            Dim oAlignments As ObjectIdCollection
            oAlignments = m_doc.GetAlignmentIds
            For i = 0 To oAlignments.Count - 1
                Dim oCurAlignment As Alignment = m_trans.GetObject(oAlignments(i), OpenMode.ForWrite)
                If (oCurAlignment.Name.Equals(ALIGNMENT_NAME)) Then
                    oCurAlignment.Erase()
                End If
            Next i


            ' Alignments must be placed in a site, so we need to create a
            ' site first.
            CreateSite()

            ' Create a new alignment style.  We need one before we
            ' create an alignment.
            CreateAlignmentStyle(ALIGNMENT_STYLE_NAME)

            ' An alignment also needs an alignment label style set.
            ' We will call a function that creates a new one and
            ' returns its name.
            CreateAlignmentLabelStyleSet(ALIGNMENT_LABEL_STYLE_SET_NAME)

            ' Add a blank alignment with our style sets to the
            ' collection of alignments.
            Dim oAlignmentId As ObjectId = ObjectId.Null

            Try
                oAlignmentId = Alignment.Create(m_doc, ALIGNMENT_NAME, SITE_NAME, "0", ALIGNMENT_STYLE_NAME, ALIGNMENT_LABEL_STYLE_SET_NAME)
            Catch ex As System.Exception
                m_Editor.WriteMessage(ex.Message + Convert.ToChar(10))
                Return False
            End Try

            If (oAlignmentId.IsNull) Then
                m_Editor.WriteMessage("Sample Alignment:  Error creating alignment: " & Err.Description & " - " & Err.Number & Convert.ToChar(10))
                Return False
            End If

            m_Alignment = m_trans.GetObject(oAlignmentId, OpenMode.ForWrite)

            Try
                AlignmentEntity()
                AligmentStation()
            Catch ex As System.Exception
                Return False
            End Try

            Return True

        End Function



        ''' <summary>
        ''' Add alignment entities
        ''' </summary>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function AlignmentEntity() As Boolean
            If m_Alignment Is Nothing Then
                Return False
            End If

            ' Add layout entities to the currently empty alignment.

            Dim point1 As Point3d = New Point3d(200, 800, 0.0)
            Dim point2 As Point3d = New Point3d(600, 400, 0.0)
            Dim point3 As Point3d = New Point3d(1000, 800, 0.0)

            Try
                Dim oAlignmentTangent As AlignmentLine
                oAlignmentTangent = m_Alignment.Entities.AddFixedLine(point1, point2)
                Dim oAlignmentArc As AlignmentArc
                oAlignmentArc = m_Alignment.Entities.AddFloatingCurve(oAlignmentTangent.EntityId, point3)
            Catch ex As System.Exception
                m_Editor.WriteMessage(ex.Message + Convert.ToChar(10))
                Return False
            End Try

            ' See how many entities are in the alignment.
            m_Editor.WriteMessage("Sample Alignment:  Number of Entities: " & m_Alignment.Entities.Count & Convert.ToChar(10))

            ' Demonstration of looping through all
            ' alignment entities and getting a
            ' reference to each one using the correct
            ' type.
            For i = 0 To m_Alignment.Entities.Count - 1
                Select Case (m_Alignment.Entities.Item(i).EntityType)
                    Case AlignmentEntityType.Line
                        Dim oTangent As AlignmentLine
                        oTangent = m_Alignment.Entities.Item(i)
                    Case AlignmentEntityType.Arc
                        Dim oArc As AlignmentArc
                        oArc = m_Alignment.Entities.Item(i)
                End Select
            Next i

            Return True

        End Function



        ''' <summary>
        ''' Set Alignment DesignSpeeds and get alignmnet stations
        ''' Adjust how the station equations are numbered and the super elevation settings
        ''' </summary>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function AligmentStation() As Boolean
            If m_Alignment Is Nothing Then
                Return False
            End If

            ' Set the speeds at certain stations.
            Dim oDesignSpeed As DesignSpeed
            oDesignSpeed = m_Alignment.DesignSpeeds.Add(0.0#, 45) ' Station 0 + 00.00
            oDesignSpeed.Comment = "Straightaway"
            oDesignSpeed = m_Alignment.DesignSpeeds.Add(430.0#, 30) ' Station 4 + 30.00
            oDesignSpeed.Comment = "Start of curve"
            oDesignSpeed = m_Alignment.DesignSpeeds.Add(1427.131, 35) ' Station 14 + 27.131
            oDesignSpeed.Comment = "End of curve"

            ' If we were to label major stations placed every 100 units
            ' and minor stations placed every 20, how many labels would
            ' this alignment have?
            Dim oAlignmentStations() As Station
            oAlignmentStations = m_Alignment.GetStationSet(StationTypes.All, 100.0#, 20.0#)
            m_Editor.WriteMessage("Sample Alignment:  ---------------" + Convert.ToChar(10))
            m_Editor.WriteMessage("Sample Alignment:  number of labels: " & oAlignmentStations.Count & Convert.ToChar(10))

            ' Report on the location of all major stations, using
            ' the displacement we used to create the station labels.
            For i = 0 To oAlignmentStations.Count - 1
                If (oAlignmentStations(i).StationType = StationTypes.Major) Then
                    Dim j As Integer
                    Dim x As Integer
                    Dim y As Integer
                    j = oAlignmentStations(i).RawStation
                    x = oAlignmentStations(i).Location.X
                    y = oAlignmentStations(i).Location.Y
                    m_Editor.WriteMessage("Sample Alignment: Major Station " & j & " is at: " & x & ", " & y & Convert.ToChar(10))
                End If
            Next i

            ' Adjust how the station equations are numbered
            Dim oStationEquation As StationEquation
            ' The "720" is the station value of the first station labeled
            ' The "80" is the distance along the alignment that the first new-equation station is placed
            '   up until this point, the stations are numbered zero based from the initial point.
            ' The second parameter is not used currently.

            oStationEquation = m_Alignment.StationEquations.Add(80, 720, StationEquationType.Increasing)
            oAlignmentStations = m_Alignment.GetStationSet(StationTypes.All, 180.0#, 0.0#)
            m_Editor.WriteMessage("Sample Alignment:  ---" + Convert.ToChar(10))
            For i = 0 To oAlignmentStations.Count - 1
                m_Editor.WriteMessage("Sample Alignment:  Station " & oAlignmentStations(i).RawStation & " is at: " & oAlignmentStations(i).Location.X & ", " & oAlignmentStations(i).Location.Y & Convert.ToChar(10))
            Next i


            ' Given a distance along the alignment, give the station equation.
            m_Editor.WriteMessage("Sample Alignment:  Station 540 units from the start of the alignment is : " & m_Alignment.GetStationStringWithEquations(540) + Convert.ToChar(10))

            ' Given an easting and northing, give the station closest to
            ' that point and the offset from the station to that point.
            ' Then draw a line from the location to that station.
            Dim dStation As Double
            Dim dOffset As Double
            Dim dNorth As Double
            Dim dEast As Double
            m_Alignment.StationOffset(600, 600, dStation, dOffset)
            m_Editor.WriteMessage("Sample Alignment:  The station closest to 600,600 is : " & dStation & " with an offset of: " & dOffset & Convert.ToChar(10))

            m_Alignment.PointLocation(dStation, 0.0#, dEast, dNorth)
            Call CreateLine(600, 600, 0.0#, dEast, dNorth, 0.0#)

            ' Add offset alignments to either side of the original
            ' alignment.

            Try
                m_Alignment.CreateOffsetAlignment(10.5)
                m_Alignment.CreateOffsetAlignment(-10.5)
            Catch ex As System.Exception
                m_Editor.WriteMessage(ex.Message + Convert.ToChar(10))
            End Try

            ' Get distance between main alignment and all other
            ' alignments.
            Dim oCurAlignment As Alignment
            Dim dDist As Double
            Dim dSourceStation As Double
            Dim dDestStation As Double
            dSourceStation = 216.0#

            ' Now that we added new alignments to the site, we
            ' have to re-get the collection of alignments.
            Dim oAlignments As ObjectIdCollection
            oAlignments = GetSite().GetAlignmentIds

            m_Editor.WriteMessage("Sample Alignment:  Measuring from station :" & dSourceStation & Convert.ToChar(10))
            ' Loop through all the alignments in the collection.
            For i = 0 To oAlignments.Count - 1
                oCurAlignment = m_trans.GetObject(oAlignments(i), OpenMode.ForWrite)
                m_Alignment.DistanceToAlignment(dSourceStation, oCurAlignment, dDist, dDestStation)
                ' The distance is 0 if we get the distance of an alignment
                ' to itself.
                If (dDist <> 0) Then
                    m_Editor.WriteMessage(oCurAlignment.Name & " - dist" & dDist & " at station: " & dDestStation & Convert.ToChar(10))
                End If
            Next i

           
            ' Get all superelevation data.

            m_Editor.WriteMessage("Sample Alignment:  Superelevations" + Convert.ToChar(10))
            m_Editor.WriteMessage("Sample Alignment:  ---------------" + Convert.ToChar(10))

            For Each oSuperElevationCurve In m_Alignment.SuperelevationCurves
                m_Editor.WriteMessage("Sample Alignment:  At station: " & oSuperElevationCurve.StartStation & Convert.ToChar(10))
                For Each oSuperElevationCriticalStation In oSuperElevationCurve.CriticalStations
                    m_Editor.WriteMessage("Sample Alignment:    Right Out Shoulder Slope :" & oSuperElevationCriticalStation.GetSlope(Autodesk.Civil.SuperelevationCrossSegmentType.RightOutShoulderCrossSlope) & Convert.ToChar(10))
                    m_Editor.WriteMessage("Sample Alignment:    Right Out Lane Slope     :" & oSuperElevationCriticalStation.GetSlope(Autodesk.Civil.SuperelevationCrossSegmentType.RightOutLaneCrossSlope) & Convert.ToChar(10))
                    m_Editor.WriteMessage("Sample Alignment:    Right In Lane Slope      :" & oSuperElevationCriticalStation.GetSlope(Autodesk.Civil.SuperelevationCrossSegmentType.RightInShoulderCrossSlope) & Convert.ToChar(10))
                    m_Editor.WriteMessage("Sample Alignment:    Right In Shoulder Slope  :" & oSuperElevationCriticalStation.GetSlope(Autodesk.Civil.SuperelevationCrossSegmentType.RightInLaneCrossSlope) & Convert.ToChar(10))
                    m_Editor.WriteMessage("Sample Alignment:    Left In Shoulder Slope   :" & oSuperElevationCriticalStation.GetSlope(Autodesk.Civil.SuperelevationCrossSegmentType.LeftInShoulderCrossSlope) & Convert.ToChar(10))
                    m_Editor.WriteMessage("Sample Alignment:    Left In Lane Slope       :" & oSuperElevationCriticalStation.GetSlope(Autodesk.Civil.SuperelevationCrossSegmentType.LeftInLaneCrossSlope) & Convert.ToChar(10))
                    m_Editor.WriteMessage("Sample Alignment:    Left Out Lane Slope      :" & oSuperElevationCriticalStation.GetSlope(Autodesk.Civil.SuperelevationCrossSegmentType.LeftOutLaneCrossSlope) & Convert.ToChar(10))
                    m_Editor.WriteMessage("Sample Alignment:    Left Out Shoulder Slope  :" & oSuperElevationCriticalStation.GetSlope(Autodesk.Civil.SuperelevationCrossSegmentType.LeftOutShoulderCrossSlope) & Convert.ToChar(10))
                Next

            Next

            Return True

        End Function



        ''' <summary>
        ''' Create a style set for the alignment station labels, add
        ''' it to the drawings list of style sets, and return its name
        ''' so it can be used in creating a new alignment.  This style
        ''' set will only modify the Major Station points.
        ''' </summary>
        ''' <param name="sLabelStyleSetName"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function CreateAlignmentLabelStyleSet(ByVal sLabelStyleSetName As String) As Boolean

            ' Add a new AlignmentLabelStyleSet in the document's
            ' collection of AlignmentStyleSet objects, after first
            ' deleting any older version of the style set that might
            ' exist.
            Dim oAlignmentLabelStyleSet As AlignmentLabelSetStyle = Nothing


            Try
                m_AlignmentLabelStyleSetId = m_doc.Styles.LabelSetStyles.AlignmentLabelSetStyles.Item(sLabelStyleSetName)
            Catch
                m_AlignmentLabelStyleSetId = ObjectId.Null
            End Try
            ' If there is an object using this style set, then it cannot
            ' be removed.  To cover those cases, we will just try using
            ' that style.

            If (m_AlignmentLabelStyleSetId.IsNull) Then
                m_AlignmentLabelStyleSetId = m_doc.Styles.LabelSetStyles.AlignmentLabelSetStyles.Add(sLabelStyleSetName)
            Else
                ' Using the old style.  No need to make a new one.
                Return True
            End If

            oAlignmentLabelStyleSet = m_trans.GetObject(m_AlignmentLabelStyleSetId, OpenMode.ForWrite)

            ' Assign some alignment label styles.
            oAlignmentLabelStyleSet.Description = "This demonstrates many design elements."

            ' -------------------------------------------------------
            ' This section demonstrates how to set the major station
            ' label styles.  Minor station labels and geometry point
            ' labels are similarly structured.

            Dim oMajorStationStyle As AlignmentLabelSetItem
            Dim oLabelStyleId As ObjectId
            Dim oLabelStyle As LabelStyle
            Dim oLabelStyleTickComponent As LabelStyleTickComponent = Nothing
            Dim oLabelStyleLineComponent As LabelStyleLineComponent = Nothing
            Dim oLabelStyleTextComponent As LabelStyleTextComponent = Nothing
            Dim oLabelStyleBlockComponent As LabelStyleBlockComponent = Nothing

            ' Add to the document a generic AeccLabelStyle object for
            ' managing the style of major station labels.
            Try
                oLabelStyleId = m_doc.Styles.LabelStyles.AlignmentLabelStyles.MajorStationLabelStyles.Item("Parallel with Line Tick and Speed")
            Catch
                oLabelStyleId = ObjectId.Null
            End Try

            If (oLabelStyleId.IsNull) Then
                oLabelStyleId = m_doc.Styles.LabelStyles.AlignmentLabelStyles.MajorStationLabelStyles.Add("Parallel with Line Tick and Speed")
            End If

            oLabelStyle = m_trans.GetObject(oLabelStyleId, OpenMode.ForWrite)
            ' Add to the LabelStyle object an object for managing
            ' the style of label ticks.  This style governs the
            ' properties of the tick mark placed at regular intervals
            ' (in this case, at every station).

            Try
                oLabelStyle.RemoveComponent("New Tick")
            Catch
            End Try
            oLabelStyle.AddComponent("New Tick", LabelStyleComponentType.Tick)

            Dim tickObjectIds As ObjectIdCollection = oLabelStyle.GetComponents(LabelStyleComponentType.Tick)
            For Each id As ObjectId In tickObjectIds
                Dim temp As LabelStyleTickComponent = m_trans.GetObject(id, OpenMode.ForWrite)
                If (temp.Name.Equals("New Tick")) Then
                    oLabelStyleTickComponent = temp
                    Exit For
                End If
            Next
            If (oLabelStyleTickComponent IsNot Nothing) Then
                ' Specify what kind of symbol is used for the tick.
                oLabelStyleTickComponent.Tick.Lineweight.Value = 60 ' .60 mm
                oLabelStyleTickComponent.Tick.AlignWithObject.Value = True ' perpendicular to alignment
                oLabelStyleTickComponent.Tick.RotationAngle.Value = 0.0# ' in degrees
                oLabelStyleTickComponent.General.Visible.Value = True
            End If

            ' Add to the AeccLabelStyle object an object for managing
            ' the style of label blocks.  This style governs arbitrary
            ' symbols.  We will use this to add a circular tick mark
            ' around the current line tick mark.

            Try
                oLabelStyle.RemoveComponent("New Block")
            Catch
            End Try

            oLabelStyle.AddComponent("New Block", LabelStyleComponentType.Block)

            Dim BlockObjectIds As ObjectIdCollection = oLabelStyle.GetComponents(LabelStyleComponentType.Block)
            For Each id As ObjectId In BlockObjectIds

                Dim temp As LabelStyleBlockComponent = m_trans.GetObject(id, OpenMode.ForWrite)
                If (temp.Name.Equals("New Block")) Then
                    oLabelStyleBlockComponent = temp
                End If
            Next

            oLabelStyleBlockComponent.General.Visible.Value = True


            ' Add to the LabelStyle object an object for managing
            ' the style of label lines.  This style governs lines placed
            ' at each station.  We will use this to point out which
            ' station each distantly located text label belongs to.

            Try
                oLabelStyle.RemoveComponent("New Line")
            Catch
            End Try

            oLabelStyle.AddComponent("New Line", LabelStyleComponentType.Line)

            Dim LineObjectIds As ObjectIdCollection = oLabelStyle.GetComponents(LabelStyleComponentType.Line)
            For Each id As ObjectId In LineObjectIds
                Dim temp As LabelStyleLineComponent = m_trans.GetObject(id, OpenMode.ForWrite)
                If (temp.Name.Equals("New Line")) Then
                    oLabelStyleLineComponent = temp
                End If
            Next

            oLabelStyleLineComponent.Line.Color.Value = Autodesk.AutoCAD.Colors.Color.FromRgb(255, 127, 0) ' orange-yellow
            oLabelStyleLineComponent.Line.Angle.Value = 2.094 ' radians, = 120 degrees
            oLabelStyleLineComponent.Line.Length.Value = 0.015 ' in whatever units are used in the drawing
            oLabelStyleLineComponent.Line.StartPointXOffset.Value = 0.005
            oLabelStyleLineComponent.Line.StartPointYOffset.Value = -0.005
            oLabelStyleLineComponent.General.Visible.Value = True

            ' Text componets specify what text is displayed at each station
            ' and managing how that text looks.  We will change what text is
            ' displayed, and move it under and to the side of each station
            ' anchor.

            ' Try using an already existing text component, as default
            ' label styles usually have one.
            Try
                oLabelStyle.RemoveComponent("New Text")
            Catch
            End Try
            oLabelStyle.AddComponent("New Text", LabelStyleComponentType.Text)

            Dim TextObjectIds As ObjectIdCollection = oLabelStyle.GetComponents(LabelStyleComponentType.Text)
            For Each id As ObjectId In TextObjectIds

                Dim temp As LabelStyleTextComponent = m_trans.GetObject(id, OpenMode.ForWrite)
                If (temp.Name.Equals("New Text")) Then
                    oLabelStyleTextComponent = temp
                End If
            Next


            oLabelStyleTextComponent.Text.XOffset.Value = 0.01
            oLabelStyleTextComponent.Text.YOffset.Value = -0.025 - oLabelStyleTextComponent.Text.Height.Value
            oLabelStyleTextComponent.Text.Contents.Value = "SPD=<[Design Speed(P0|RN|AP|Sn|OF)]>  STA=<[Station Value(Uft|FS|P2|RN|AP|Sn|TP|B2|EN|W0|OF)]>"
            oLabelStyleTextComponent.Text.Color.Value = Autodesk.AutoCAD.Colors.Color.FromRgb(0, 255, 0) ' light grey


            ' We have just finished adding a tick, a block, and a line
            ' to the AeccLabelStyle object, as well as modifying its
            ' text.  Now we will add the AeccLabelStyle object to the
            ' MajorStationLabelStyleSet, which is one of the style sets
            ' governing how the alignment is labeled.

            oAlignmentLabelStyleSet.Add(oLabelStyle.ObjectId)

            'get item by index
            oMajorStationStyle = oAlignmentLabelStyleSet.Item(oAlignmentLabelStyleSet.Count - 1)


            ' This specifies the distance along the alignment (in whatever
            ' units the drawing is using) to place each station.
            Dim dIncrement As Double
            dIncrement = 260.0#
            oMajorStationStyle.Increment = dIncrement

            ' End of setting the major station label style.
            ' -------------------------------------------------------

            Return True

        End Function



        ''' <summary>
        ''' Create an alignment style with the given name,if no such style already exists.
        ''' </summary>
        ''' <param name="sStyleName"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function CreateAlignmentStyle(ByVal sStyleName As String) As Boolean
            ' Make a new alignment style for our alignment if it
            ' has not been made already.  If there is a problem
            ' making the new style there is an error, so we trap
            ' that.

            Dim oAlignmentStyle As Styles.AlignmentStyle

            ' See if a style by this name already exists.  If it
            ' does, we will use that style.
            Try
                m_AligmentStyleId = m_doc.Styles.AlignmentStyles.Item(sStyleName)
            Catch
                m_AligmentStyleId = ObjectId.Null
            End Try

            ' If it does not, create a new alignment style by
            ' that name.
            If (m_AligmentStyleId.IsNull) Then

                m_AligmentStyleId = m_doc.Styles.AlignmentStyles.Add(sStyleName)

                If (m_AligmentStyleId = Nothing) Then
                    MsgBox("Error setting an Alignment Style: " & Err.Description)
                    Return False
                End If
            End If

            oAlignmentStyle = m_trans.GetObject(m_AligmentStyleId, OpenMode.ForWrite)

            ' Do not show direction arrows.  Styles do not govern
            ' the size of direction arrows - that is done in the
            ' ambient settings.
            oAlignmentStyle.GetDisplayStyleModel(AlignmentDisplayStyleType.Arrow).Visible = False
            oAlignmentStyle.GetDisplayStylePlan(AlignmentDisplayStyleType.Arrow).Visible = False
            ' Display curves using violet.
            oAlignmentStyle.GetDisplayStyleModel(AlignmentDisplayStyleType.Curve).Color = Autodesk.AutoCAD.Colors.Color.FromRgb(191, 0, 255) ' violet
            oAlignmentStyle.GetDisplayStylePlan(AlignmentDisplayStyleType.Curve).Color = Autodesk.AutoCAD.Colors.Color.FromRgb(191, 0, 255) ' violet
            oAlignmentStyle.GetDisplayStyleModel(AlignmentDisplayStyleType.Curve).Visible = True
            oAlignmentStyle.GetDisplayStylePlan(AlignmentDisplayStyleType.Curve).Visible = True
            ' Display straight sections in blue.
            oAlignmentStyle.GetDisplayStyleModel(AlignmentDisplayStyleType.Line).Color = Autodesk.AutoCAD.Colors.Color.FromRgb(0, 0, 255) ' blue
            oAlignmentStyle.GetDisplayStylePlan(AlignmentDisplayStyleType.Line).Color = Autodesk.AutoCAD.Colors.Color.FromRgb(0, 0, 255) ' blue
            oAlignmentStyle.GetDisplayStyleModel(AlignmentDisplayStyleType.Line).Visible = True
            oAlignmentStyle.GetDisplayStylePlan(AlignmentDisplayStyleType.Line).Visible = True

            oAlignmentStyle.EnableRadiusSnap = True

            Return True

        End Function



        ''' <summary>
        ''' Return the a site object with the name that we use for all
        ''' sites in this application.  If such a site does not exist,
        ''' return Nothing.
        ''' </summary>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function GetSite() As Site
            Dim site As Site = Nothing
            For i = 0 To m_doc.GetSiteIds.Count - 1
                Dim temp As Site = m_trans.GetObject(m_doc.GetSiteIds.Item(i), OpenMode.ForWrite)
                If (temp.Name.Equals(SITE_NAME)) Then
                    site = temp
                End If
            Next

            GetSite = site
            If (site Is Nothing) Then
                m_Editor.WriteMessage("Sample Alignment:  Error accessing site '" & SITE_NAME & "'." + Convert.ToChar(10))
                Exit Function
            End If

        End Function



        ''' <summary>
        ''' Create an site for the alignments.
        ''' </summary>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function CreateSite() As Boolean
            m_SiteId = Nothing
            Dim oSites As ObjectIdCollection
            oSites = m_doc.GetSiteIds

            ' See if a site with the name SITE_NAME already exists.  If it
            ' does, use it.  If not, create a new site with that name.
            For i = 0 To m_doc.GetSiteIds.Count - 1
                Dim id As ObjectId = m_doc.GetSiteIds.Item(i)
                Dim si As Site = m_trans.GetObject(id, OpenMode.ForWrite)
                If (si.Name.Equals(SITE_NAME)) Then
                    m_SiteId = id
                End If
            Next

            If (m_SiteId.IsNull) Then
                m_SiteId = Site.Create(m_doc, SITE_NAME)
                If (m_SiteId.IsNull) Then
                    m_Editor.WriteMessage("Sample Alignment:  Error creating Site." + Convert.ToChar(10))
                    Return False
                End If
            End If

            Return True

        End Function



        ''' <summary>
        ''' Create a polyline using some arbitrary coordinates.
        ''' Add the line to the drawing and return the id of the line.
        ''' </summary>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function CreatePolyline() As ObjectId
            Dim oPoly As ObjectId = Nothing
            Dim point1 As Point3d = New Point3d(0, 600, 0)
            Dim point2 As Point3d = New Point3d(600, 0, 0)
            Dim point3 As Point3d = New Point3d(1200, 600, 0)
            Dim pcol As Point3dCollection = New Point3dCollection(New Point3d() {point1, point2, point3})
            Dim pl2d As Polyline2d = New Polyline2d(Poly2dType.SimplePoly, pcol, 0, True, 0, 0, Nothing)
            'Dim pl2d1 As Polyline2d = New Polyline2d()
           
            Try
                Dim bt As BlockTable = m_trans.GetObject(m_Database.BlockTableId, OpenMode.ForRead, False)
                Dim btr As BlockTableRecord = m_trans.GetObject(bt(BlockTableRecord.ModelSpace), OpenMode.ForWrite, False)
                oPoly = btr.AppendEntity(pl2d)
                m_trans.AddNewlyCreatedDBObject(pl2d, True)

            Catch ex As System.Exception
                MsgBox(ex.Message)
                Exit Function
            End Try

            Return oPoly
        End Function



        ''' <summary>
        ''' Create a line using coordinates passed as parameters.  Add
        ''' the line to the drawing and return the id of the line.
        ''' </summary>
        ''' <param name="x1"></param>
        ''' <param name="y1"></param>
        ''' <param name="z1"></param>
        ''' <param name="x2"></param>
        ''' <param name="y2"></param>
        ''' <param name="z2"></param>
        ''' <returns></returns>
        ''' <remarks></remarks>
        Public Function CreateLine(ByVal x1 As Double, ByVal y1 As Double, ByVal z1 As Double, ByVal x2 As Double, ByVal y2 As Double, ByVal z2 As Double) As ObjectId
            Dim lobjectId As ObjectId = Nothing
            Dim point1 As Point3d = New Point3d(x1, y1, z1)
            Dim point2 As Point3d = New Point3d(x2, y2, z2)
            Dim oLine As Line = New Line(point1, point2)

            Try
                Dim bt As BlockTable = m_trans.GetObject(m_Database.BlockTableId, OpenMode.ForRead, False)
                Dim btr As BlockTableRecord = m_trans.GetObject(bt(BlockTableRecord.ModelSpace), OpenMode.ForWrite, False)
                lobjectId = btr.AppendEntity(oLine)
                m_trans.AddNewlyCreatedDBObject(oLine, True)

            Catch e As System.Exception
                MsgBox(e.Message)
                Exit Function
            End Try

            Return lobjectId

        End Function


    End Class


End Module



