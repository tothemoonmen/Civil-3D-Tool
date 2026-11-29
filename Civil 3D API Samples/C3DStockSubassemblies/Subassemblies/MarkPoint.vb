'(C) Copyright 2025 by Autodesk, Inc.
'
'
'By using this code, you are agreeing to the terms
'and conditions of the License Agreement that appeared
'and was accepted upon download or installation
'(or in connection with the download or installation)
'of the Autodesk software in which this code is included.
'All permissions on use of this code are as set forth
'in such License Agreement provided that the above copyright
'notice appears in all authorized copies and that both that
'copyright notice and the limited warranty and
'restricted rights notice below appear in all supporting
'documentation.
'
'AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS.
'AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
'MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC.
'DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
'UNINTERRUPTED OR ERROR FREE.
'
'Use, duplication, or disclosure by the U.S. Government is subject to
'restrictions set forth in FAR 52.227-19 (Commercial Computer
'Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
'(Rights in Technical Data and Computer Software), as applicable.


Imports System.Math




Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager

Public Class MarkPoint
    Inherits SATemplate
    ' *************************************************************************
    ' *************************************************************************
    ' *************************************************************************
    '          Name: MarkPoint
    '
    '    Description: Mark an existing point on the assembly with a name.
    '
    '    Logical Names: <none>
    '
    '    Parameters: Name             Type    Optional    Default Value   Description
    '                --------------------------------------------------------------
    '                PointName        string  yes         None            Name to mark the attachment point with.
    '                PointCodes       string  no          "MarkedPoint"   Specify point codes (comma seperated, if multiple) at this location as needed

    ' --------------------------------------------------------------------------
    ' Default values for input parameters.

    Private Const PointNameDefault = ""
    Private Const PointCodesDefault = "MarkedPoint"

    ' --------------------------------------------------------------------------
    ' Return input parameters required by this script.
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)

        '---------------------------------------------------------
        ' Get the corridor stateobject.
        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        '---------------------------------------------------------
        ' Add the input parameters we use in this script.

        paramsString.Add("PointName", PointNameDefault)
        paramsString.Add("PointCodes", PointCodesDefault)
    End Sub


    ' --------------------------------------------------------------------------
    ' Computes the MarkPoint.
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)

        '---------------------------------------------------------
        ' Retrieve parameter buckets from the corridor state.

        Dim paramsString As ParamStringCollection
        paramsString = corridorState.ParamsString

        Dim paramsPoint As ParamPointCollection
        paramsPoint = corridorState.ParamsPoint

        '---------------------------------------------------------
        ' Now fetch a few parameters we're interested in.
        '-----------------------------------------------------------------------
        'considering different kinds of alignment type, ( main baseline, fixed offset baseline, transition offset baseline)
        'we will get different working and origin point

        Dim alignmentId As ObjectId
        Dim origin As New PointInMem

        Utilities.GetAlignmentAndOrigin(corridorState, alignmentId, origin)

        '---------------------------------------------------------
        Dim pointName As String
        Try
            pointName = paramsString.Value("PointName")
        Catch
            pointName = PointNameDefault
        End Try
        pointName = UCase(pointName)

        Dim pointCodes As String
        Try
            pointCodes = paramsString.Value("PointCodes")
        Catch
            pointCodes = PointCodesDefault
        End Try

        Dim runtimePointCodeArray() As String
        runtimePointCodeArray = Split(pointCodes, ",")

        '---------------------------------------------------------
        ' Mark an existing point on the assembly with a name.
        Dim paramPoint As ParamPoint
        paramPoint = paramsPoint.Add(pointName)

        'to get origin point's world coordinate values and store into point's content (station, offset, elevation)
        Dim x As Double
        Dim y As Double
        Dim z As Double

        Dim Point1 As Point
        Dim Points As PointCollection
        Points = corridorState.Points

        Point1 = Points.Add(0, 0, "")

        Dim n As Integer
        For n = 0 To UBound(runtimePointCodeArray)
            Try
                Point1.Codes.TryAdd(runtimePointCodeArray(n))
            Catch

            End Try

        Next
        If Not (corridorState.Mode = CorridorMode.Layout) Then
            Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager
            Dim alignmentObj As Alignment
            alignmentObj = tm.GetObject(alignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead)
            alignmentObj.PointLocation(origin.Station, origin.Offset, x, y)
            z = origin.Elevation
        Else
        End If

        paramPoint.SetPoint(x, y, z)

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        paramsString.Add("PointName", pointName)
        paramsString.Add("PointCodes", pointCodes)

    End Sub

End Class
