'//(C) Copyright 2025 by Autodesk, Inc.
'//
'//
'//By using this code, you are agreeing to the terms
'//and conditions of the License Agreement that appeared
'//and was accepted upon download or installation
'//(or in connection with the download or installation)
'//of the Autodesk software in which this code is included.
'//All permissions on use of this code are as set forth
'//in such License Agreement provided that the above copyright
'//notice appears in all authorized copies and that both that
'//copyright notice and the limited warranty and
'//restricted rights notice below appear in all supporting 
'//documentation.
'//
'//AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
'//AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
'//MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC.
'//DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
'//UNINTERRUPTED OR ERROR FREE.
'//
'//Use, duplication, or disclosure by the U.S. Government is subject to 
'//restrictions set forth in FAR 52.227-19 (Commercial Computer
'//Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
'//(Rights in Technical Data and Computer Software), as applicable.
'//

Option Explicit On
Option Strict Off
Imports System.Math
Imports System.Linq
Imports Surface = Autodesk.Civil.DatabaseServices.Surface
Imports Entity = Autodesk.Civil.DatabaseServices.Entity
Imports OpenMode = Autodesk.AutoCAD.DatabaseServices.OpenMode
Imports Autodesk.AutoCAD.Geometry
Imports PipeNetworkRule.RuleStringResource
Imports PipeNetworkRule.PipeElevationModifer

Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager
'Imports Autodesk.AutoCAD.EditorInput

'This class is used to modify a Pipe's elevation
Public Class PipeElevationModifer
    Public Shared WriteOnly Property startElevation(ByVal c3dPipe As Pipe) As Double
        Set(ByVal newElevation As Double)
            With c3dPipe
                .StartPoint = New Autodesk.AutoCAD.Geometry.Point3d(.StartPoint.X, .StartPoint.Y, newElevation)
            End With
        End Set
    End Property
    Public Shared WriteOnly Property endElevation(ByVal c3dPipe As Pipe) As Double
        Set(ByVal newElevation As Double)
            With c3dPipe
                .EndPoint = New Autodesk.AutoCAD.Geometry.Point3d(.EndPoint.X, .EndPoint.Y, newElevation)
            End With
        End Set
    End Property
    Private Sub New()
    End Sub
End Class

Public Class Utilities
    Public Shared Function GetNetworkState() As PipeNetworkState
        GetNetworkState = CivilApplication.ActiveDocument.NetworkState
    End Function

    Private Shared Function GetTM() As DBTransactionManager
        GetTM = HostApplicationServices.WorkingDatabase.TransactionManager
    End Function

    Public Shared Function CreateReadOnlyEntity(ByVal id As ObjectId) As Entity
        Try
            CreateReadOnlyEntity = GetTM().GetObject(id, OpenMode.ForRead)
        Catch e As System.Exception ' It's workaround. Might be not proper.
            CreateReadOnlyEntity = Nothing
        End Try

    End Function

    Public Shared Function CreateWritableEntity(ByVal id As ObjectId) As Entity
        Try
            CreateWritableEntity = GetTM().GetObject(id, OpenMode.ForWrite)
        Catch ex As Exception
            CreateWritableEntity = Nothing
        End Try
    End Function

    Public Shared Function GetCurrentPipe(ByVal oNetworkState As PipeNetworkState) As Pipe
        GetCurrentPipe = CreateWritableEntity(oNetworkState.CurrentPipeId)
    End Function

    Public Shared Function GetUpstreamStructureReadOnly(ByVal oPipe As [Pipe]) As [Structure]
        Dim upstreamStructureId As ObjectId
        If oPipe.FlowDirection = FlowDirectionType.StartToEnd Then
            upstreamStructureId = oPipe.StartStructureId
        Else
            upstreamStructureId = oPipe.EndStructureId
        End If
        Return CreateReadOnlyEntity(upstreamStructureId)
    End Function

    Public Shared Function DoubleMapContainsKey(ByVal paramMap As ParamDoubleCollection, ByVal strKey As String) As Boolean
        DoubleMapContainsKey = False

        If paramMap Is Nothing Then
            Exit Function
        End If

        Try
            DoubleMapContainsKey = Not paramMap.Item(strKey) Is Nothing
        Catch e As System.Exception
            DoubleMapContainsKey = False
        End Try

    End Function

    Public Shared Function LongMapContainsKey(ByVal paramMap As ParamLongCollection, ByVal strKey As String) As Boolean
        LongMapContainsKey = False

        If paramMap Is Nothing Then
            Exit Function
        End If

        Try
            LongMapContainsKey = Not paramMap.Item(strKey) Is Nothing
        Catch e As System.Exception
            LongMapContainsKey = False
        End Try

    End Function

    Public Shared Function BoolMapContainsKey(ByVal paramMap As ParamBoolCollection, ByVal strKey As String) As Boolean
        BoolMapContainsKey = False

        If paramMap Is Nothing Then
            Exit Function
        End If

        Try
            BoolMapContainsKey = Not paramMap.Item(strKey) Is Nothing
        Catch e As System.Exception
            BoolMapContainsKey = False
        End Try

    End Function

    'Public Shared Sub RecordError(ByVal nError As Long, ByVal strDesc As String, ByVal strSource As String)
    '    ' Not used
    'End Sub

    'Public Shared Sub RecordWarning(ByVal nError As Long, ByVal strDesc As String, ByVal strSource As String)
    '    ' Not used
    'End Sub

    Public Shared Function GetRadiusOfPipe(ByVal oPipe As Pipe) As Double
        GetRadiusOfPipe = 0

        If oPipe Is Nothing Then
            Exit Function
        End If

        GetRadiusOfPipe = (oPipe.OuterHeight - (oPipe.WallThickness * 2)) / 2
    End Function

    Public Shared Function GetLowestPipe(ByVal oStructure As [Structure]) As Pipe
        Dim oLowestPipe As Pipe = Nothing

        ' Check that we have a valid structure coming in
        If oStructure Is Nothing Then
            GetLowestPipe = oLowestPipe
            Exit Function
        End If

        Dim i As Integer
        For i = 0 To oStructure.ConnectedPipesCount - 1

            Dim oConnectedPipe As Pipe
            oConnectedPipe = CreateReadOnlyEntity(oStructure.ConnectedPipe(i))

            ' Check the outer lowest elevation of the pipe.  If its lower than the previous pipe, make it our lowest pipe
            If oLowestPipe Is Nothing Then
                oLowestPipe = oConnectedPipe
            ElseIf oConnectedPipe.Position.Z - oConnectedPipe.OuterHeight \ 2 < oLowestPipe.Position.Z - oLowestPipe.OuterHeight \ 2 Then
                oLowestPipe = oConnectedPipe
            End If

        Next i

        GetLowestPipe = oLowestPipe
    End Function

    Private Shared Sub AdjustToMeetMinimalCover(ByVal oPipe As Pipe, ByVal expectdMinimumCover As Double)
        Dim actualMinimumCover = oPipe.MinimumCover
        If FuzzyLessThan(actualMinimumCover, expectdMinimumCover) Then
            Dim offset = expectdMinimumCover - actualMinimumCover
            startElevation(oPipe) = oPipe.StartPoint.Z - offset
            endElevation(oPipe) = oPipe.EndPoint.Z - offset
        End If
    End Sub

    'Assume pipe flow direction is start to end, the workflow is
    '1. cache parameter from global network state
    '2. determine start elevation:
    '    - if last elevation is set, use it
    '    - otherwise, calculate in terms of surface elevation and min cover (+ pipe half height)
    '3. if cover only, let end elevation equal to start
    '4. if cover and slope
    '    - calculate end elevation in terms of surface elevation and min cover (+ pipe half height)
    '    - clamp slope, should between min slope and max slope
    '    - if do clamp, re-calculate end elevation base on new slope
    '5. if the whole pipe violates min cover, offset it
    '6. update last elevation of network state
    '7. resize structure if need
    Public Shared Sub ApplyForSurface(ByVal oNetworkState As PipeNetworkState, ByVal oPipe As Pipe, ByVal oSurface As Surface, ByVal bCoverOnly As Boolean)
        Dim eFlowDir = oPipe.FlowDirection
        If eFlowDir <> FlowDirectionType.StartToEnd And eFlowDir <> FlowDirectionType.EndToStart Then
            Throw New System.NotImplementedException("This Flow Direction is not supported now")
        End If

        ' Now get the parameter value for the rule
        ' Must cache state before pipe & structure update
        Dim oParamsDouble = oNetworkState.ParamsDouble
        Dim dMinimumCover = oParamsDouble.Value(STR_MINIMUM_COVER)
        Dim dMinimumSlope = 0.0
        Dim dMaximumSlope = 0.0
        If Not bCoverOnly Then
            dMinimumSlope = oParamsDouble.Value(STR_MINIMUM_SLOPE) / 100.0#
            dMaximumSlope = oParamsDouble.Value(STR_MAXIMUM_SLOPE) / 100.0#
        End If

        Dim bStartToEnd = (eFlowDir = FlowDirectionType.StartToEnd)
        Dim dMinCoverOffset = dMinimumCover + oPipe.OuterHeight * 0.5

        ' First step, start(start to end)/end(end to start) point should meet minimal cover
        Dim dLastElevation = oNetworkState.LastPipeElevation
        Dim IsLastElevationValid = IsValidElevation(dLastElevation)
        If bStartToEnd Then
            Dim expectedStartElev = oSurface.FindElevationAtXY(oPipe.StartPoint.X, oPipe.StartPoint.Y) - dMinCoverOffset
            startElevation(oPipe) = If(IsLastElevationValid, Min(dLastElevation, expectedStartElev), expectedStartElev)
        Else
            Dim expectedEndElev = oSurface.FindElevationAtXY(oPipe.EndPoint.X, oPipe.EndPoint.Y) - dMinCoverOffset
            endElevation(oPipe) = If(IsLastElevationValid, Min(dLastElevation, expectedEndElev), expectedEndElev)
        End If

        ' If we are cover only, set the another side of the pipe to the same Z value
        If bCoverOnly Then
            If bStartToEnd Then
                endElevation(oPipe) = oPipe.StartPoint.Z
            Else
                startElevation(oPipe) = oPipe.EndPoint.Z
            End If
        Else
            ' Let another side meet min cover
            If bStartToEnd Then
                endElevation(oPipe) = oSurface.FindElevationAtXY(oPipe.EndPoint.X, oPipe.EndPoint.Y) - dMinCoverOffset
            Else
                startElevation(oPipe) = oSurface.FindElevationAtXY(oPipe.StartPoint.X, oPipe.StartPoint.Y) - dMinCoverOffset
            End If

            ' Clamp slope within [min slope, max slope]
            Dim slope = oPipe.Slope
            Dim clamped = False
            If oPipe.Slope < dMinimumSlope Then
                slope = dMinimumSlope
                clamped = True
            ElseIf oPipe.Slope > dMaximumSlope Then
                slope = dMaximumSlope
                clamped = True
            End If

            ' If clamp, adjust another side to match the actual slope
            If clamped Then
                If bStartToEnd Then
                    endElevation(oPipe) = oPipe.StartPoint.Z - (slope * oPipe.Length2DCenterToCenter)
                Else
                    startElevation(oPipe) = oPipe.EndPoint.Z - (slope * oPipe.Length2DCenterToCenter)
                End If
            End If
        End If

        ' Make sure meet min cover
        AdjustToMeetMinimalCover(oPipe, dMinimumCover)

        ' Set the last elevation on the state in case we have no structure rules
        ' or surface, then we can calculate we the next pipe should go. this is
        ' important for NULL structures        '
        UpdateLastPipeElevation(oNetworkState, oPipe)

        ' Now resize the structures
        ' Get the starting and ending structures.  These are resized so open for write.
        Dim oStartStructure As [Structure] = CreateWritableEntity(oPipe.StartStructureId)
        Dim oEndStructure As [Structure] = CreateWritableEntity(oPipe.EndStructureId)

        If Not oStartStructure Is Nothing Then
            oStartStructure.ResizeByPipeDepths()
        End If

        If Not oEndStructure Is Nothing Then
            oEndStructure.ResizeByPipeDepths()
        End If
    End Sub

    Public Shared Sub ApplyWithoutSurface(ByVal oNetworkState As PipeNetworkState, ByVal oPipe As Pipe, ByVal bCoverOnly As Boolean)
        'Get the double parameter collection
        Dim oParamsDouble As ParamDoubleCollection = oNetworkState.ParamsDouble

        ' Get the starting and ending structures
        Dim oStartStructure As [Structure] = CreateWritableEntity(oPipe.StartStructureId)
        Dim oEndStructure As [Structure] = CreateWritableEntity(oPipe.EndStructureId)

        ' Get the pipes length
        Dim dLength As Double = oPipe.Length2DCenterToCenter

        ' Get the last elevation from the state object
        Dim dLastElevation As Double = oNetworkState.LastPipeElevation

        ' Get the flow direction from the pipe
        Dim eFlowDir As FlowDirectionType = oPipe.FlowDirection

        ' Now get the parameter value for the rule
        '
        Dim dMinimumSlope As Double
        Dim dMinimumCover As Double
        Dim dPreferredSlope As Double

        Dim strMinSlope As String = STR_MINIMUM_SLOPE
        Dim strMinCover As String = STR_MINIMUM_COVER

        If Not bCoverOnly Then
            dMinimumSlope = oParamsDouble.Value(strMinSlope) / 100.0#
            dPreferredSlope = dMinimumSlope
        End If

        dMinimumCover = oParamsDouble.Value(strMinCover)

        Dim dNewPipeZ As Double

        ' If the last elevation is equal to our double max,
        ' then the last elevation has not been set in the network state
        ' and we will set the starting elevation to the minimum cover        '
        If IsValidElevation(dLastElevation) Then
            If eFlowDir = FlowDirectionType.StartToEnd Then
                startElevation(oPipe) = dLastElevation
            ElseIf eFlowDir = FlowDirectionType.EndToStart Then
                endElevation(oPipe) = dLastElevation
            End If
        Else
            dNewPipeZ = 0
            If eFlowDir = FlowDirectionType.StartToEnd Then
                dNewPipeZ = dNewPipeZ - dMinimumCover
                startElevation(oPipe) = (dNewPipeZ - oPipe.OuterHeight * 0.5)
            ElseIf eFlowDir = FlowDirectionType.EndToStart Then
                dNewPipeZ = dNewPipeZ - dMinimumCover
                endElevation(oPipe) = (dNewPipeZ - oPipe.OuterHeight * 0.5)
            End If
        End If


        ' If we are cover only, set the other end
        ' of the pipe to the same Z value
        If bCoverOnly Then
            If eFlowDir = FlowDirectionType.StartToEnd Then
                endElevation(oPipe) = oPipe.StartPoint.Z
            Else
                startElevation(oPipe) = oPipe.EndPoint.Z
            End If
        Else
            If eFlowDir = FlowDirectionType.StartToEnd Then
                endElevation(oPipe) = oPipe.StartPoint.Z - (dPreferredSlope * dLength)
            ElseIf eFlowDir = FlowDirectionType.EndToStart Then
                startElevation(oPipe) = oPipe.EndPoint.Z - (dPreferredSlope * dLength)
            End If
        End If


        ' Set the last elevation on the state in case we have no structure rules
        ' or surface, then we can calculate we the next pipe should go. this is
        ' important for NULL structures
        UpdateLastPipeElevation(oNetworkState, oPipe)

        ' Now resize the structures        
        If Not oStartStructure Is Nothing Then
            oStartStructure.ResizeByPipeDepths()
        End If

        If Not oEndStructure Is Nothing Then
            oEndStructure.ResizeByPipeDepths()
        End If
    End Sub
    Private Shared Sub UpdateLastPipeElevation(ByVal oNetworkState As PipeNetworkState, ByVal oPipe As Pipe)
        If oPipe.FlowDirection = FlowDirectionType.StartToEnd Then
            oNetworkState.LastPipeElevation = oPipe.EndPoint.Z
        ElseIf oPipe.FlowDirection = FlowDirectionType.EndToStart Then
            oNetworkState.LastPipeElevation = oPipe.StartPoint.Z
        End If
    End Sub

    Public Shared c_INVALID_ELEVATION = 1.79E+308
    Public Shared Function IsValidElevation(ByVal lastElevation As Double) As Boolean
        ' If the last elevation is equal to our double max,
        ' then the last elevation has not been set in the network state
        ' and we will set the starting elevation to the minimum cover

        IsValidElevation = Not (FuzzyEqualTo(lastElevation, c_INVALID_ELEVATION))
    End Function
    Public Shared Function FuzzyEqualTo(ByVal dVal As Double, ByVal dValue2 As Double) As Boolean

        Dim dTolerance As Double = 0.0001

        Dim absoluteDifference As Double
        absoluteDifference = Math.Abs(dVal - dValue2)

        FuzzyEqualTo = (absoluteDifference < dTolerance)
    End Function

    Public Shared Function FuzzyLessThan(ByVal dLeftVal As Double, ByVal dRightVal As Double) As Boolean

        Dim bRet As Boolean = False

        If ((dLeftVal < dRightVal) And Not FuzzyEqualTo(dLeftVal, dRightVal)) Then
            bRet = True
        End If

        FuzzyLessThan = bRet
    End Function

    Public Shared Function FuzzyGreaterThan(ByVal dLeftVal As Double, ByVal dRightVal As Double) As Boolean

        Dim bRet As Boolean = False

        If ((dLeftVal > dRightVal) And Not FuzzyEqualTo(dLeftVal, dRightVal)) Then
            bRet = True
        End If

        FuzzyGreaterThan = bRet
    End Function

    Public Sub TestFuzzyLogic()

        ' Do simple checks

        Dim d As Double = 4.0#
        Dim c As Double = 3.9

        If FuzzyLessThan(c, d) Then
            c = c
        End If

        If (FuzzyLessThan(d, c)) Then
            c = c
        End If

        If (FuzzyGreaterThan(c, d)) Then
            c = c
        End If

        If (FuzzyGreaterThan(d, c)) Then
            c = c
        End If

        '''''''''''''''''''''''''''''''
        ' Reassign to within the .0001 tolerance.

        c = 4.000001

        If (FuzzyLessThan(c, d)) Then
            c = c
        End If

        If (FuzzyLessThan(d, c)) Then
            c = c
        End If

        If (FuzzyGreaterThan(c, d)) Then
            c = c
        End If

        If (FuzzyGreaterThan(d, c)) Then
            c = c
        End If
    End Sub

    Private Sub New()
    End Sub
End Class

