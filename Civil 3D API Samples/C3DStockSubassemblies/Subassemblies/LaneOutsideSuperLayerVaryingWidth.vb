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

Option Explicit On
Option Strict Off






Imports System.Math
Imports DBTransactionManager = Autodesk.AutoCAD.DatabaseServices.TransactionManager
' *************************************************************************
' *************************************************************************
' *************************************************************************
'          Name: LaneOutsideSuperLayerVaryingWidth
'
'    Description:    This subassembly creates a cross-sectional representation 
'of a lane comprised of multiple layers. The layers can be of varying widths.. 
'It also applies the Inside Lane superelevation slope value for the corridor 
'model¡¯s baseline alignment.



'Logical Names: Name                    Type            Optional    Default value       Description
'                -----------------------------------------------------------------------------------
'               LaneWidth               Alignment       Yes         none                May be used to override the fixed Width and tie the edge-of-shape to an offset alignment.
'               OutsideElevation        Profile         Yes         none                May be used to override the normal lane slope and tie the outer edge of the travel lane to the elevation of a profile.


'   Parameters: Name                            Type    Optional    Default Value           Description
'                ---------------------------------------------------------------------------------------------------------------------------------------
'               Side                            Long    no          k_iRight                Right=0, Left=1
'               CrownPtOnInside                 Long    no          g_iTrue                 Specifies that inside edge of travelway to be coded as Crown
'               LaneWidth                       Double  no          12.0                    Width of the lane from the offset of the inside edge to the offset of the outside edge
'               DefaultSlope                    Double  no          -0.02                   Default % Slope of the lane, to be used when the superelevation slope of the alignment is not defined.
'               Pave1Name                       String  no          "BC"                    Name of the Pave1 layer
'               Pave1Depth                      Double  no          0.083                   Thickness of the Pave1 layer (zero to omit).
'               Pave2Name                       String  no          "WMM"                   Name of the Pave2 layer
'               Pave2Depth                      Double  no          0.083                   Thickness of the Pave2 layer (zero to omit).
'               Pave2WidthSpecification         Long    no         MatchHigherPavementLayer Specifies how the width of Pave2 layer will be specified
'               Pave2InsideExtendedWidth        Double  no          0                       Specifies the Pave2 layer inside extension width 
'               Pave2OutsideExtendedWidth       Double  no          0                       Specifies the Pave2 layer outside extension width
'               Pave3Name                       String  no          "WMM"                   Name of the Pave3 layer
'               Pave3Depth                      Double  no          0.083                   Thickness of the Pave3 layer (zero to omit).
'               Pave3WidthSpecification         Long    no         MatchHigherPavementLayer Specifies how the width of Pave3 layer will be specified
'               Pave3InsideExtendedWidth        Double  no          0                       Specifies the Pave3 layer inside extension width 
'               Pave3OutsideExtendedWidth       Double  no          0                       Specifies the Pave3 layer outside extension width
'               Pave4Name                       String  no          "WMM"                   Name of the Pave4 layer
'               Pave4Depth                      Double  no          0.083                   Thickness of the Pave4 layer (zero to omit).
'               Pave4WidthSpecification         Long    no         MatchHigherPavementLayer Specifies how the width of Pave4 layer will be specified
'               Pave4InsideExtendedWidth        Double  no          0                       Specifies the Pave4 layer inside extension width 
'               Pave4OutsideExtendedWidth       Double  no          0                       Specifies the Pave4 layer outside extension width
'               Pave5Name                       String  no          "WMM"                   Name of the Pave5 layer
'               Pave5Depth                      Double  no          0.083                   Thickness of the Pave5 layer (zero to omit).
'               Pave5WidthSpecification         Long    no         MatchHigherPavementLayer Specifies how the width of Pave5 layer will be specified
'               Pave5InsideExtendedWidth        Double  no          0                       Specifies the Pave5 layer inside extension width 
'               Pave5OutsideExtendedWidth       Double  no          0                       Specifies the Pave5 layer outside extension width
'               Pave6Name                       String  no          "SUBBASE"               Name of the Pave6 layer
'               Pave6Depth                      Double  no          0.083                   Thickness of the Pave6 layer (zero to omit).
'               Pave6WidthSpecification         Long    no         MatchHigherPavementLayer Specifies how the width of Pave6 layer will be specified
'               Pave6InsideExtendedWidth        Double  no          0                       Specifies the Pave6 layer inside extension width 
'               Pave6OutsideExtendedWidth       Double  no          0                       Specifies the Pave6 layer outside extension width
'               Pave7Name                       String  no          "SUBBASE"               Name of the Pave7 layer
'               Pave7Depth                      Double  no          0.083                   Thickness of the Pave7 layer (zero to omit).
'               Pave7WidthSpecification         Long    no         MatchHigherPavementLayer Specifies how the width of Pave7 layer will be specified
'               Pave7InsideExtendedWidth        Double  no          0                       Specifies the Pave7 layer inside extension width 
'               Pave7OutsideExtendedWidth       Double  no          0                       Specifies the Pave7 layer outside extension width
'               Pave8Name                       String  no          ""                      Name of the Pave8 layer
'               Pave8Depth                      Double  no          0.083                   Thickness of the Pave8 layer (zero to omit).
'               Pave8WidthSpecification         Long    no         MatchHigherPavementLayer Specifies how the width of Pave8 layer will be specified
'               Pave8InsideExtendedWidth        Double  no          0                       Specifies the Pave8 layer inside extension width 
'               Pave8OutsideExtendedWidth       Double  no          0                       Specifies the Pave8 layer outside extension width
'               Pave9Name                       String  no          ""                      Name of the Pave9 layer
'               Pave9Depth                      Double  no          0.083                   Thickness of the Pave9 layer (zero to omit).
'               Pave9WidthSpecification         Long    no         MatchHigherPavementLayer Specifies how the width of Pave9 layer will be specified
'               Pave9InsideExtendedWidth        Double  no          0                       Specifies the Pave9 layer inside extension width 
'               Pave9OutsideExtendedWidth       Double  no          0                       Specifies the Pave9 layer outside extension width
'               Pave10Name                       String  no          ""                     Name of the Pave10 layer
'               Pave10Depth                      Double  no          0.083                   Thickness of the Pave10 layer (zero to omit).
'               Pave10WidthSpecification         Long    no         MatchHigherPavementLayer Specifies how the width of Pave10 layer will be specified
'               Pave10InsideExtendedWidth        Double  no          0                       Specifies the Pave10 layer inside extension width 
'               Pave10OutsideExtendedWidth       Double  no          0                       Specifies the Pave10 layer outside extension width

Public Class LaneOutsideSuperLayerVaryingWidth
    Inherits SATemplate

    Private Enum WidthSpecificationTypes 'Width Specification types supported
        kMatchHigherPavementLayer = 0
        kWidth = 1
        kInsideOffsetOutsideOffset = 2
        kInsideOffsetWidth = 3
    End Enum
    Private Const SideDefault = Utilities.Right
    Private Const LaneWidthDefault = 12.0#
    Private Const DefaultSlopeDefault = -0.02
    Private Const Pave1NameDefault = "BC"
    Private Const Pave1DepthDefault = 0.083
    Private Const Pave2NameDefault = "WMM"
    Private Const Pave2DepthDefault = 0.083
    Private Const Pave2WidthSpecificationDefault = WidthSpecificationTypes.kMatchHigherPavementLayer
    Private Const Pave2InsideExtendedWidthDefault = 0
    Private Const Pave2OutsideExtendedWidthDefault = 0
    Private Const Pave3NameDefault = "WMM"
    Private Const Pave3DepthDefault = 0.083
    Private Const Pave3WidthSpecificationDefault = WidthSpecificationTypes.kMatchHigherPavementLayer
    Private Const Pave3InsideExtendedWidthDefault = 0
    Private Const Pave3OutsideExtendedWidthDefault = 0
    Private Const Pave4NameDefault = "WMM"
    Private Const Pave4DepthDefault = 0.083
    Private Const Pave4WidthSpecificationDefault = WidthSpecificationTypes.kMatchHigherPavementLayer
    Private Const Pave4InsideExtendedWidthDefault = 0
    Private Const Pave4OutsideExtendedWidthDefault = 0
    Private Const Pave5NameDefault = "WMM"
    Private Const Pave5DepthDefault = 0.083
    Private Const Pave5WidthSpecificationDefault = WidthSpecificationTypes.kMatchHigherPavementLayer
    Private Const Pave5InsideExtendedWidthDefault = 0
    Private Const Pave5OutsideExtendedWidthDefault = 0
    Private Const Pave6NameDefault = "SUBBASE"
    Private Const Pave6DepthDefault = 0.083
    Private Const Pave6WidthSpecificationDefault = WidthSpecificationTypes.kMatchHigherPavementLayer
    Private Const Pave6InsideExtendedWidthDefault = 0
    Private Const Pave6OutsideExtendedWidthDefault = 0
    Private Const Pave7NameDefault = "SUBBASE"
    Private Const Pave7DepthDefault = 0.083
    Private Const Pave7WidthSpecificationDefault = WidthSpecificationTypes.kMatchHigherPavementLayer
    Private Const Pave7InsideExtendedWidthDefault = 0
    Private Const Pave7OutsideExtendedWidthDefault = 0
    Private Const Pave8NameDefault = ""
    Private Const Pave8DepthDefault = 0.083
    Private Const Pave8WidthSpecificationDefault = WidthSpecificationTypes.kMatchHigherPavementLayer
    Private Const Pave8InsideExtendedWidthDefault = 0
    Private Const Pave8OutsideExtendedWidthDefault = 0
    Private Const Pave9NameDefault = ""
    Private Const Pave9DepthDefault = 0.083
    Private Const Pave9WidthSpecificationDefault = WidthSpecificationTypes.kMatchHigherPavementLayer
    Private Const Pave9InsideExtendedWidthDefault = 0
    Private Const Pave9OutsideExtendedWidthDefault = 0
    Private Const Pave10NameDefault = ""
    Private Const Pave10DepthDefault = 0.083
    Private Const Pave10WidthSpecificationDefault = WidthSpecificationTypes.kMatchHigherPavementLayer
    Private Const Pave10InsideExtendedWidthDefault = 0
    Private Const Pave10OutsideExtendedWidthDefault = 0
    Private Const CrownPtOnInside = Utilities.IFalse

    Private Const SumOfPoints = 40
    Private Const SumOfLinks = 40
    Private Const SumOfShapes = 10

    Protected Overrides Sub GetLogicalNamesImplement(ByVal corridorState As CorridorState)
        MyBase.GetLogicalNamesImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        ' Add the logical names we use in this script
        Dim oParamLong As ParamLong
        oParamLong = oParamsLong.Add("LaneWidth", ParamLogicalNameType.OffsetTarget)
        oParamLong.DisplayName = "10990"

        oParamLong = oParamsLong.Add("Outside Elevation", ParamLogicalNameType.ElevationTarget)
        oParamLong.DisplayName = "10991"
    End Sub
    Protected Overrides Sub GetInputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetInputParametersImplement(corridorState)
        ' Retrieve parameter buckets from the corridor state
        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString

        ' Add the input parameters we use in this script
        oParamsLong.Add(Utilities.Side, SideDefault)
        oParamsLong.Add("CrownPointonInside", CrownPtOnInside)
        oParamsDouble.Add("LaneWidth", LaneWidthDefault)
        oParamsDouble.Add("DefaultSlope", DefaultSlopeDefault)

        oParamsString.Add("Pave1Name", Pave1NameDefault)
        oParamsDouble.Add("Pave1Depth", Pave1DepthDefault)

        oParamsString.Add("Pave2Name", Pave2NameDefault)
        oParamsDouble.Add("Pave2Depth", Pave2DepthDefault)
        oParamsLong.Add("Pave2WidthSpecification", Pave2WidthSpecificationDefault)
        oParamsDouble.Add("Pave2InsideExtendedWidth", Pave2InsideExtendedWidthDefault)
        oParamsDouble.Add("Pave2OutsideExtendedWidth", Pave2OutsideExtendedWidthDefault)

        oParamsString.Add("Pave3Name", Pave3NameDefault)
        oParamsDouble.Add("Pave3Depth", Pave3DepthDefault)
        oParamsLong.Add("Pave3WidthSpecification", Pave3WidthSpecificationDefault)
        oParamsDouble.Add("Pave3InsideExtendedWidth", Pave3InsideExtendedWidthDefault)
        oParamsDouble.Add("Pave3OutsideExtendedWidth", Pave3OutsideExtendedWidthDefault)

        oParamsString.Add("Pave4Name", Pave4NameDefault)
        oParamsDouble.Add("Pave4Depth", Pave4DepthDefault)
        oParamsLong.Add("Pave4WidthSpecification", Pave4WidthSpecificationDefault)
        oParamsDouble.Add("Pave4InsideExtendedWidth", Pave4InsideExtendedWidthDefault)
        oParamsDouble.Add("Pave4OutsideExtendedWidth", Pave4OutsideExtendedWidthDefault)

        oParamsString.Add("Pave5Name", Pave5NameDefault)
        oParamsDouble.Add("Pave5Depth", Pave5DepthDefault)
        oParamsLong.Add("Pave5WidthSpecification", Pave5WidthSpecificationDefault)
        oParamsDouble.Add("Pave5InsideExtendedWidth", Pave5InsideExtendedWidthDefault)
        oParamsDouble.Add("Pave5OutsideExtendedWidth", Pave5OutsideExtendedWidthDefault)

        oParamsString.Add("Pave6Name", Pave6NameDefault)
        oParamsDouble.Add("Pave6Depth", Pave6DepthDefault)
        oParamsLong.Add("Pave6WidthSpecification", Pave6WidthSpecificationDefault)
        oParamsDouble.Add("Pave6InsideExtendedWidth", Pave6InsideExtendedWidthDefault)
        oParamsDouble.Add("Pave6OutsideExtendedWidth", Pave6OutsideExtendedWidthDefault)

        oParamsString.Add("Pave7Name", Pave7NameDefault)
        oParamsDouble.Add("Pave7Depth", Pave7DepthDefault)
        oParamsLong.Add("Pave7WidthSpecification", Pave7WidthSpecificationDefault)
        oParamsDouble.Add("Pave7InsideExtendedWidth", Pave7InsideExtendedWidthDefault)
        oParamsDouble.Add("Pave7OutsideExtendedWidth", Pave7OutsideExtendedWidthDefault)

        oParamsString.Add("Pave8Name", Pave8NameDefault)
        oParamsDouble.Add("Pave8Depth", Pave8DepthDefault)
        oParamsLong.Add("Pave8WidthSpecification", Pave8WidthSpecificationDefault)
        oParamsDouble.Add("Pave8InsideExtendedWidth", Pave8InsideExtendedWidthDefault)
        oParamsDouble.Add("Pave8OutsideExtendedWidth", Pave8OutsideExtendedWidthDefault)

        oParamsString.Add("Pave9Name", Pave9NameDefault)
        oParamsDouble.Add("Pave9Depth", Pave9DepthDefault)
        oParamsLong.Add("Pave9WidthSpecification", Pave9WidthSpecificationDefault)
        oParamsDouble.Add("Pave9InsideExtendedWidth", Pave9InsideExtendedWidthDefault)
        oParamsDouble.Add("Pave9OutsideExtendedWidth", Pave9OutsideExtendedWidthDefault)

        oParamsString.Add("Pave10Name", Pave10NameDefault)
        oParamsDouble.Add("Pave10Depth", Pave10DepthDefault)
        oParamsLong.Add("Pave10WidthSpecification", Pave10WidthSpecificationDefault)
        oParamsDouble.Add("Pave10InsideExtendedWidth", Pave10InsideExtendedWidthDefault)
        oParamsDouble.Add("Pave10OutsideExtendedWidth", Pave10OutsideExtendedWidthDefault)

    End Sub
    Protected Overrides Sub GetOutputParametersImplement(ByVal corridorState As CorridorState)
        MyBase.GetOutputParametersImplement(corridorState)
        ' '*********************************************************
        'On Error GoTo ErrorHandler


        ' Retrieve parameter buckets from the corridor state
        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        ' Add the output parameters we use in this script
        Dim oParam As IParam
        oParam = oParamsDouble.Add("Lane Width", LaneWidthDefault)
        oParam.DisplayName = "11313"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output

        oParam = oParamsDouble.Add("Lane Slope", DefaultSlopeDefault)
        oParam.DisplayName = "10980"
        If Not oParam Is Nothing Then oParam.Access = ParamAccessType.Output
    End Sub
    Protected Overrides Sub DrawImplement(ByVal corridorState As CorridorState)
        Dim tm As DBTransactionManager = HostApplicationServices.WorkingDatabase.TransactionManager
        Dim oParamsOffsetTarget As ParamOffsetTargetCollection
        oParamsOffsetTarget = corridorState.ParamsOffsetTarget

        Dim oParamsElevationTarget As ParamElevationTargetCollection
        oParamsElevationTarget = corridorState.ParamsElevationTarget

        Dim oParamsLong As ParamLongCollection
        oParamsLong = corridorState.ParamsLong
        ' Retrieve parameter buckets from the corridor state

        Dim oParamsDouble As ParamDoubleCollection
        oParamsDouble = corridorState.ParamsDouble

        Dim oParamsString As ParamStringCollection
        oParamsString = corridorState.ParamsString


        '---------------------------------------------------------
        ' now fetch a few parameters we're interested in

        'On Error Resume Next

        Dim vSide As Long
        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try


        Dim dFlip As Double
        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If

        Dim vLaneWidth As Double
        Try
            vLaneWidth = oParamsDouble.Value("LaneWidth")
        Catch
            vLaneWidth = LaneWidthDefault
        End Try


        Dim vDefaultSlope As Double
        Try
            vDefaultSlope = oParamsDouble.Value("DefaultSlope")
        Catch
            vDefaultSlope = DefaultSlopeDefault
        End Try

        'Pave1
        Dim Pave1Name As String
        Try
            Pave1Name = oParamsString.Value("Pave1Name")
        Catch
            Pave1Name = Pave1NameDefault
        End Try

        Dim Pave1Depth As Double
        Try
            Pave1Depth = oParamsDouble.Value("Pave1Depth")
        Catch
            Pave1Depth = Pave1DepthDefault
        End Try

        'Pave2
        Dim Pave2Name As String
        Try
            Pave2Name = oParamsString.Value("Pave2Name")
        Catch
            Pave2Name = Pave2NameDefault
        End Try

        Dim Pave2Depth As Double
        Try
            Pave2Depth = oParamsDouble.Value("Pave2Depth")
        Catch
            Pave2Depth = Pave2DepthDefault
        End Try

        Dim Pave2WidthSpecification As Long
        Try
            Pave2WidthSpecification = oParamsLong.Value("Pave2WidthSpecification")
        Catch
            Pave2WidthSpecification = Pave2WidthSpecificationDefault
        End Try

        Dim Pave2InsideExtendedWidth As Double
        Try
            Pave2InsideExtendedWidth = oParamsDouble.Value("Pave2InsideExtendedWidth")
        Catch
            Pave2InsideExtendedWidth = Pave2InsideExtendedWidthDefault
        End Try

        Dim Pave2OutsideExtendedWidth As Double
        Try
            Pave2OutsideExtendedWidth = oParamsDouble.Value("Pave2OutsideExtendedWidth")
        Catch
            Pave2OutsideExtendedWidth = Pave2OutsideExtendedWidthDefault
        End Try

        'Pave3
        Dim Pave3Name As String
        Try
            Pave3Name = oParamsString.Value("Pave3Name")
        Catch
            Pave3Name = Pave3NameDefault
        End Try

        Dim Pave3Depth As Double
        Try
            Pave3Depth = oParamsDouble.Value("Pave3Depth")
        Catch
            Pave3Depth = Pave3DepthDefault
        End Try

        Dim Pave3WidthSpecification As Long
        Try
            Pave3WidthSpecification = oParamsLong.Value("Pave3WidthSpecification")
        Catch
            Pave3WidthSpecification = Pave3WidthSpecificationDefault
        End Try

        Dim Pave3InsideExtendedWidth As Double
        Try
            Pave3InsideExtendedWidth = oParamsDouble.Value("Pave3InsideExtendedWidth")
        Catch
            Pave3InsideExtendedWidth = Pave3InsideExtendedWidthDefault
        End Try

        Dim Pave3OutsideExtendedWidth As Double
        Try
            Pave3OutsideExtendedWidth = oParamsDouble.Value("Pave3OutsideExtendedWidth")
        Catch
            Pave3OutsideExtendedWidth = Pave3OutsideExtendedWidthDefault
        End Try

        'Pave4
        Dim Pave4Name As String
        Try
            Pave4Name = oParamsString.Value("Pave4Name")
        Catch
            Pave4Name = Pave4NameDefault
        End Try

        Dim Pave4Depth As Double
        Try
            Pave4Depth = oParamsDouble.Value("Pave4Depth")
        Catch
            Pave4Depth = Pave4DepthDefault
        End Try

        Dim Pave4WidthSpecification As Long
        Try
            Pave4WidthSpecification = oParamsLong.Value("Pave4WidthSpecification")
        Catch
            Pave4WidthSpecification = Pave4WidthSpecificationDefault
        End Try

        Dim Pave4InsideExtendedWidth As Double
        Try
            Pave4InsideExtendedWidth = oParamsDouble.Value("Pave4InsideExtendedWidth")
        Catch
            Pave4InsideExtendedWidth = Pave4InsideExtendedWidthDefault
        End Try

        Dim Pave4OutsideExtendedWidth As Double
        Try
            Pave4OutsideExtendedWidth = oParamsDouble.Value("Pave4OutsideExtendedWidth")
        Catch
            Pave4OutsideExtendedWidth = Pave4OutsideExtendedWidthDefault
        End Try

        'Pave5
        Dim Pave5Name As String
        Try
            Pave5Name = oParamsString.Value("Pave5Name")
        Catch
            Pave5Name = Pave5NameDefault
        End Try

        Dim Pave5Depth As Double
        Try
            Pave5Depth = oParamsDouble.Value("Pave5Depth")
        Catch
            Pave5Depth = Pave5DepthDefault
        End Try

        Dim Pave5WidthSpecification As Long
        Try
            Pave5WidthSpecification = oParamsLong.Value("Pave5WidthSpecification")
        Catch
            Pave5WidthSpecification = Pave5WidthSpecificationDefault
        End Try

        Dim Pave5InsideExtendedWidth As Double
        Try
            Pave5InsideExtendedWidth = oParamsDouble.Value("Pave5InsideExtendedWidth")
        Catch
            Pave5InsideExtendedWidth = Pave5InsideExtendedWidthDefault
        End Try

        Dim Pave5OutsideExtendedWidth As Double
        Try
            Pave5OutsideExtendedWidth = oParamsDouble.Value("Pave5OutsideExtendedWidth")
        Catch
            Pave5OutsideExtendedWidth = Pave5OutsideExtendedWidthDefault
        End Try

        'Pave6
        Dim Pave6Name As String
        Try
            Pave6Name = oParamsString.Value("Pave6Name")
        Catch
            Pave6Name = Pave6NameDefault
        End Try

        Dim Pave6Depth As Double
        Try
            Pave6Depth = oParamsDouble.Value("Pave6Depth")
        Catch
            Pave6Depth = Pave6DepthDefault
        End Try

        Dim Pave6WidthSpecification As Long
        Try
            Pave6WidthSpecification = oParamsLong.Value("Pave6WidthSpecification")
        Catch
            Pave6WidthSpecification = Pave6WidthSpecificationDefault
        End Try

        Dim Pave6InsideExtendedWidth As Double
        Try
            Pave6InsideExtendedWidth = oParamsDouble.Value("Pave6InsideExtendedWidth")
        Catch
            Pave6InsideExtendedWidth = Pave6InsideExtendedWidthDefault
        End Try

        Dim Pave6OutsideExtendedWidth As Double
        Try
            Pave6OutsideExtendedWidth = oParamsDouble.Value("Pave6OutsideExtendedWidth")
        Catch
            Pave6OutsideExtendedWidth = Pave6OutsideExtendedWidthDefault
        End Try

        'Pave7
        Dim Pave7Name As String
        Try
            Pave7Name = oParamsString.Value("Pave7Name")
        Catch
            Pave7Name = Pave7NameDefault
        End Try

        Dim Pave7Depth As Double
        Try
            Pave7Depth = oParamsDouble.Value("Pave7Depth")
        Catch
            Pave7Depth = Pave7DepthDefault
        End Try

        Dim Pave7WidthSpecification As Long
        Try
            Pave7WidthSpecification = oParamsLong.Value("Pave7WidthSpecification")
        Catch
            Pave7WidthSpecification = Pave7WidthSpecificationDefault
        End Try

        Dim Pave7InsideExtendedWidth As Double
        Try
            Pave7InsideExtendedWidth = oParamsDouble.Value("Pave7InsideExtendedWidth")
        Catch
            Pave7InsideExtendedWidth = Pave7InsideExtendedWidthDefault
        End Try

        Dim Pave7OutsideExtendedWidth As Double
        Try
            Pave7OutsideExtendedWidth = oParamsDouble.Value("Pave7OutsideExtendedWidth")
        Catch
            Pave7OutsideExtendedWidth = Pave7OutsideExtendedWidthDefault
        End Try

        'Pave8
        Dim Pave8Name As String
        Try
            Pave8Name = oParamsString.Value("Pave8Name")
        Catch
            Pave8Name = Pave8NameDefault
        End Try

        Dim Pave8Depth As Double
        Try
            Pave8Depth = oParamsDouble.Value("Pave8Depth")
        Catch
            Pave8Depth = Pave8DepthDefault
        End Try

        Dim Pave8WidthSpecification As Long
        Try
            Pave8WidthSpecification = oParamsLong.Value("Pave8WidthSpecification")
        Catch
            Pave8WidthSpecification = Pave8WidthSpecificationDefault
        End Try

        Dim Pave8InsideExtendedWidth As Double
        Try
            Pave8InsideExtendedWidth = oParamsDouble.Value("Pave8InsideExtendedWidth")
        Catch
            Pave8InsideExtendedWidth = Pave8InsideExtendedWidthDefault
        End Try

        Dim Pave8OutsideExtendedWidth As Double
        Try
            Pave8OutsideExtendedWidth = oParamsDouble.Value("Pave8OutsideExtendedWidth")
        Catch
            Pave8OutsideExtendedWidth = Pave8OutsideExtendedWidthDefault
        End Try

        'Pave9
        Dim Pave9Name As String
        Try
            Pave9Name = oParamsString.Value("Pave9Name")
        Catch
            Pave9Name = Pave9NameDefault
        End Try

        Dim Pave9Depth As Double
        Try
            Pave9Depth = oParamsDouble.Value("Pave9Depth")
        Catch
            Pave9Depth = Pave9DepthDefault
        End Try

        Dim Pave9WidthSpecification As Long
        Try
            Pave9WidthSpecification = oParamsLong.Value("Pave9WidthSpecification")
        Catch
            Pave9WidthSpecification = Pave9WidthSpecificationDefault
        End Try

        Dim Pave9InsideExtendedWidth As Double
        Try
            Pave9InsideExtendedWidth = oParamsDouble.Value("Pave9InsideExtendedWidth")
        Catch
            Pave9InsideExtendedWidth = Pave9InsideExtendedWidthDefault
        End Try

        Dim Pave9OutsideExtendedWidth As Double
        Try
            Pave9OutsideExtendedWidth = oParamsDouble.Value("Pave9OutsideExtendedWidth")
        Catch
            Pave9OutsideExtendedWidth = Pave9OutsideExtendedWidthDefault
        End Try

        'Pave10
        Dim Pave10Name As String
        Try
            Pave10Name = oParamsString.Value("Pave10Name")
        Catch
            Pave10Name = Pave10NameDefault
        End Try

        Dim Pave10Depth As Double
        Try
            Pave10Depth = oParamsDouble.Value("Pave10Depth")
        Catch
            Pave10Depth = Pave10DepthDefault
        End Try

        Dim Pave10WidthSpecification As Long
        Try
            Pave10WidthSpecification = oParamsLong.Value("Pave10WidthSpecification")
        Catch
            Pave10WidthSpecification = Pave10WidthSpecificationDefault
        End Try

        Dim Pave10InsideExtendedWidth As Double
        Try
            Pave10InsideExtendedWidth = oParamsDouble.Value("Pave10InsideExtendedWidth")
        Catch
            Pave10InsideExtendedWidth = Pave10InsideExtendedWidthDefault
        End Try

        Dim Pave10OutsideExtendedWidth As Double
        Try
            Pave10OutsideExtendedWidth = oParamsDouble.Value("Pave10OutsideExtendedWidth")
        Catch
            Pave10OutsideExtendedWidth = Pave10OutsideExtendedWidthDefault
        End Try

        Dim vCrownPtOnInside As Long
        Try
            vCrownPtOnInside = oParamsLong.Value("CrownPointonInside")
        Catch
            vCrownPtOnInside = CrownPtOnInside
        End Try

        '-------------------------------------------------------
        ' Get version, and convert values if necessary
        Dim sVersion As String
        sVersion = Utilities.GetVersion(corridorState)
        If sVersion <> Utilities.R2005 Then
            'need not change
        Else
            'R2005
            'convert %slope to tangent value
            vDefaultSlope = vDefaultSlope / 100
        End If

        '------------------------------------------------------------------------
        'Check user input
        If vLaneWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "LaneWidth", "LaneOutsideSuperLayerVaryingWidth")
            vLaneWidth = LaneWidthDefault
        End If


        'Pave1 
        If Pave1Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave1Depth", "LaneOutsideSuperLayerVaryingWidth")
            Pave1Depth = Pave1DepthDefault
        End If

        'Pave2 
        If Pave2Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2Depth", "LaneOutsideSuperLayerVaryingWidth")
            Pave2Depth = Pave2DepthDefault
        End If

        If Pave2InsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2InsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave2InsideExtendedWidth = Pave2InsideExtendedWidthDefault
        End If

        If Pave2OutsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave2OutsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave2OutsideExtendedWidth = Pave2OutsideExtendedWidthDefault
        End If

        'Pave3 
        If Pave3Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave3Depth", "LaneOutsideSuperLayerVaryingWidth")
            Pave3Depth = Pave3DepthDefault
        End If

        If Pave3InsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave3InsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave3InsideExtendedWidth = Pave3InsideExtendedWidthDefault
        End If

        If Pave3OutsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave3OutsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave3OutsideExtendedWidth = Pave3OutsideExtendedWidthDefault
        End If

        'Pave4 
        If Pave4Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave4Depth", "LaneOutsideSuperLayerVaryingWidth")
            Pave4Depth = Pave4DepthDefault
        End If

        If Pave4InsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave4InsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave4InsideExtendedWidth = Pave4InsideExtendedWidthDefault
        End If

        If Pave4OutsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave4OutsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave4OutsideExtendedWidth = Pave4OutsideExtendedWidthDefault
        End If

        'Pave5 
        If Pave5Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave5Depth", "LaneOutsideSuperLayerVaryingWidth")
            Pave5Depth = Pave5DepthDefault
        End If

        If Pave5InsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave5InsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave5InsideExtendedWidth = Pave5InsideExtendedWidthDefault
        End If

        If Pave5OutsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave5OutsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave5OutsideExtendedWidth = Pave5OutsideExtendedWidthDefault
        End If

        'Pave6 
        If Pave6Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave6Depth", "LaneOutsideSuperLayerVaryingWidth")
            Pave6Depth = Pave6DepthDefault
        End If

        If Pave6InsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave6InsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave6InsideExtendedWidth = Pave6InsideExtendedWidthDefault
        End If

        If Pave6OutsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave6OutsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave6OutsideExtendedWidth = Pave6OutsideExtendedWidthDefault
        End If

        'Pave7 
        If Pave7Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave7Depth", "LaneOutsideSuperLayerVaryingWidth")
            Pave7Depth = Pave7DepthDefault
        End If

        If Pave7InsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave7InsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave7InsideExtendedWidth = Pave7InsideExtendedWidthDefault
        End If

        If Pave7OutsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave7OutsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave7OutsideExtendedWidth = Pave7OutsideExtendedWidthDefault
        End If

        'Pave8 
        If Pave8Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave8Depth", "LaneOutsideSuperLayerVaryingWidth")
            Pave8Depth = Pave8DepthDefault
        End If

        If Pave8InsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave8InsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave8InsideExtendedWidth = Pave8InsideExtendedWidthDefault
        End If

        If Pave8OutsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave8OutsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave8OutsideExtendedWidth = Pave8OutsideExtendedWidthDefault
        End If

        'Pave9 
        If Pave9Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave9Depth", "LaneOutsideSuperLayerVaryingWidth")
            Pave9Depth = Pave9DepthDefault
        End If

        If Pave9InsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave9InsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave9InsideExtendedWidth = Pave9InsideExtendedWidthDefault
        End If

        If Pave9OutsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave9OutsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave9OutsideExtendedWidth = Pave9OutsideExtendedWidthDefault
        End If

        'Pave10 
        If Pave10Depth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave10Depth", "LaneOutsideSuperLayerVaryingWidth")
            Pave10Depth = Pave10DepthDefault
        End If

        If Pave10InsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave10InsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave10InsideExtendedWidth = Pave10InsideExtendedWidthDefault
        End If

        If Pave10OutsideExtendedWidth < 0 Then
            Utilities.RecordError(corridorState, CorridorError.ValueShouldNotBeLessThanZero, "Pave10OutsideExtendedWidth", "LaneOutsideSuperLayerVaryingWidth")
            Pave10OutsideExtendedWidth = Pave10OutsideExtendedWidthDefault
        End If


        'user input check finished
        '------------------------------------------------------------------------

        'Dim oParam As IParam
        Dim bNumericWidth As Boolean
        bNumericWidth = True

        Dim offsetTarget As WidthOffsetTarget 'width or offset target
        offsetTarget = Nothing
        Dim dXOnTarget As Double
        Dim dYOnTarget As Double

        If (corridorState.Mode <> CorridorMode.Layout) Then

            '---------------------------------------------------------
            ' Get alignment we're currently working from           

            Try
                offsetTarget = oParamsOffsetTarget.Value("LaneWidth")
                bNumericWidth = False
            Catch
            End Try
        End If


        '---------------------------------------------------------
        ' flip about Y-axis


        Try
            vSide = oParamsLong.Value(Utilities.Side)
        Catch
            vSide = SideDefault
        End Try



        dFlip = 1.0#
        If vSide = Utilities.Left Then
            dFlip = -1.0#
        End If




        '---------------------------------------------------------
        ' Get alignment we're currently working from
        Dim oAlignment As Alignment = Nothing
        Dim oAlignmentId As ObjectId

        '---------------------------------------------------------
        ' Set up projection ray origin
        Dim oOrigin As New PointInMem
        ' get current alignment and adjusted origin point
        Utilities.GetAlignmentAndOrigin(corridorState, oAlignmentId, oOrigin)


        Dim dSlope As Double
        'AOR Information
        Dim supportAOR As Boolean = False
        Dim slopeForAOR As Double = 0.0
        Dim slopeType As SuperelevationCrossSegmentType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope

        If (corridorState.Mode <> CorridorMode.Layout) Then

            '---------------------------------------------------------
            ' try to compute the distance from the current station on the current alignment
            oAlignment = tm.GetObject(oAlignmentId, Autodesk.AutoCAD.DatabaseServices.OpenMode.ForRead, False)
            If Not bNumericWidth Then

                Dim dTempOffset As Double
                ' change corridorState.CurrentAlignment --> oAlignment
                ' change corridorState.CurrentStation   --> oOrigin.Station
                If True = Utilities.CalcAlignmentOffsetToThisAlignment(oAlignmentId, _
                                                             oOrigin.Station, _
                                                             offsetTarget, _
                                                             Utilities.GetSide(vSide), _
                                                             dTempOffset, _
                                                             dXOnTarget, dYOnTarget) Then
                    If ((dTempOffset > oOrigin.Offset) And (vSide = Utilities.Left)) Or _
                        ((dTempOffset < oOrigin.Offset) And (vSide = Utilities.Right)) Then

                        Utilities.RecordError(corridorState, CorridorError.ValueInABadPosition, "Width alignment", "LaneOutsideSuperLayerVaryingWidth")
                        Exit Sub
                    ElseIf (dTempOffset = oOrigin.Offset) Then
                        Exit Sub
                    Else
                        vLaneWidth = Abs(dTempOffset - oOrigin.Offset)
                    End If
                Else
                    'recordwarning
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Lane Width", "LaneOutsideSuperLayerVaryingWidth")
                    'leave the current value
                End If
            End If

            'to get current alignment superelevation slope value, or default slope if not define

            dSlope = vDefaultSlope

            Try
                If (vSide = Utilities.Left) Then
                    dSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.LeftOutLaneCrossSlope, True)
                    slopeType = SuperelevationCrossSegmentType.LeftOutLaneCrossSlope
                Else
                    dSlope = oAlignment.GetCrossSlopeAtStation(oOrigin.Station, SuperelevationCrossSegmentType.RightOutLaneCrossSlope, True)
                    slopeType = SuperelevationCrossSegmentType.RightOutLaneCrossSlope
                End If
                slopeForAOR = dSlope
                supportAOR = True
            Catch
            End Try

        Else
            dSlope = vDefaultSlope
        End If

        ' -------------------------------------------------------------------------------
        ' see if a profile was given for the Outside Elevation

        Dim elevationTarget As SlopeElevationTarget 'slope or elvation target
        elevationTarget = Nothing
        Dim dOutsideElevation As Double

        If corridorState.Mode <> CorridorMode.Layout Then
            '*********************************************************
            'On Error Resume Next
            'Err.Clear()
            Try
                elevationTarget = oParamsElevationTarget.Value("Outside Elevation")
            Catch
                elevationTarget = Nothing
            End Try

            If Not elevationTarget Is Nothing Then
                Try
                    dOutsideElevation = elevationTarget.GetElevation(oAlignmentId, oOrigin.Station, Utilities.GetSide(vSide))
                    dSlope = (dOutsideElevation - oOrigin.Elevation) / vLaneWidth
                    supportAOR = False
                Catch
                    Utilities.RecordWarning(corridorState, CorridorError.LogicalNameNotFound, "Outside Elevation", "LaneOutsideSuperLayerVaryingWidth")
                End Try
            End If
        End If

        Dim oParamDouble As ParamDouble
        oParamDouble = oParamsDouble.Add("Lane Width", vLaneWidth)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "11313"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.Double
        End If

        oParamDouble = oParamsDouble.Add("Lane Slope", dSlope)
        If Not oParamDouble Is Nothing Then
            oParamDouble.DisplayName = "10980"
            oParamDouble.Access = ParamAccessType.Output
            oParamDouble.TypeInfo = TypeInfoDouble.TransparentCmdGrade
        End If

        'On Error GoTo ErrorHandler
        '---------------------------------------------------------------------
        ' compute all points' coordinate

        Dim dPointOffsetHorizontalArray(0 To SumOfPoints) As Double
        Dim dPointOffsetVerticalArray(0 To SumOfPoints) As Double

        'If Pave1WidthSpecification = WidthSpecificationTypes.kMatchHigherPavementLayer Then
        '    dPointOffsetHorizontalArray(1) = oOrigin.Offset - oOrigin.Offset
        '    dPointOffsetVerticalArray(1) = oOrigin.Elevation - oOrigin.Elevation
        'ElseIf Pave1WidthSpecification = WidthSpecificationTypes.kWidth Then
        'ElseIf Pave1WidthSpecification = WidthSpecificationTypes.kInsideOffsetOutsideOffset Then
        'ElseIf Pave1WidthSpecification = WidthSpecificationTypes.kInsideOffsetWidth Then
        'End If

        'from 1 to 10 corresponding to P1 to P10

        Dim BasePointHorizontal As Double = 0
        Dim BasePointVertical As Double = 0

        'Pave1         

        dPointOffsetHorizontalArray(1) = oOrigin.Offset - oOrigin.Offset
        dPointOffsetVerticalArray(1) = oOrigin.Elevation - oOrigin.Elevation

        dPointOffsetHorizontalArray(2) = dFlip * vLaneWidth
        dPointOffsetVerticalArray(2) = vLaneWidth * dSlope

        BasePointHorizontal = 0
        BasePointVertical = 0


        dPointOffsetHorizontalArray(30) = dPointOffsetHorizontalArray(1)
        dPointOffsetVerticalArray(30) = dPointOffsetVerticalArray(1) - Pave1Depth

        dPointOffsetHorizontalArray(31) = dPointOffsetHorizontalArray(2)
        dPointOffsetVerticalArray(31) = dPointOffsetVerticalArray(2) - Pave1Depth

        'Pave2
        If Pave2WidthSpecification = WidthSpecificationTypes.kMatchHigherPavementLayer Then
            dPointOffsetHorizontalArray(3) = dPointOffsetHorizontalArray(30)
            dPointOffsetVerticalArray(3) = dPointOffsetVerticalArray(30)

            dPointOffsetHorizontalArray(4) = dPointOffsetHorizontalArray(31)
            dPointOffsetVerticalArray(4) = dPointOffsetVerticalArray(31)

        ElseIf Pave2WidthSpecification = WidthSpecificationTypes.kWidth Then
            dPointOffsetHorizontalArray(3) = BasePointHorizontal
            dPointOffsetVerticalArray(3) = BasePointVertical - Pave1Depth

            dPointOffsetHorizontalArray(4) = dPointOffsetHorizontalArray(3) + vLaneWidth * dFlip
            dPointOffsetVerticalArray(4) = dPointOffsetVerticalArray(3) + vLaneWidth * dSlope
        ElseIf Pave2WidthSpecification = WidthSpecificationTypes.kInsideOffsetOutsideOffset Then
            dPointOffsetHorizontalArray(3) = dPointOffsetHorizontalArray(30) - dFlip * Pave2InsideExtendedWidth
            dPointOffsetVerticalArray(3) = dPointOffsetVerticalArray(30) - Pave2InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(4) = dPointOffsetHorizontalArray(31) + dFlip * Pave2OutsideExtendedWidth
            dPointOffsetVerticalArray(4) = dPointOffsetVerticalArray(31) + Pave2OutsideExtendedWidth * dSlope
        ElseIf Pave2WidthSpecification = WidthSpecificationTypes.kInsideOffsetWidth Then

            dPointOffsetHorizontalArray(3) = dPointOffsetHorizontalArray(30) - dFlip * Pave2InsideExtendedWidth
            dPointOffsetVerticalArray(3) = dPointOffsetVerticalArray(30) - Pave2InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(4) = dPointOffsetHorizontalArray(31)
            dPointOffsetVerticalArray(4) = dPointOffsetVerticalArray(31)
        End If

        dPointOffsetHorizontalArray(32) = dPointOffsetHorizontalArray(3)
        dPointOffsetVerticalArray(32) = dPointOffsetVerticalArray(3) - Pave2Depth

        dPointOffsetHorizontalArray(33) = dPointOffsetHorizontalArray(4)
        dPointOffsetVerticalArray(33) = dPointOffsetVerticalArray(4) - Pave2Depth

        'Pave3
        If Pave3WidthSpecification = WidthSpecificationTypes.kMatchHigherPavementLayer Then
            dPointOffsetHorizontalArray(5) = dPointOffsetHorizontalArray(32)
            dPointOffsetVerticalArray(5) = dPointOffsetVerticalArray(32)

            dPointOffsetHorizontalArray(6) = dPointOffsetHorizontalArray(33)
            dPointOffsetVerticalArray(6) = dPointOffsetVerticalArray(33)

        ElseIf Pave3WidthSpecification = WidthSpecificationTypes.kWidth Then
            dPointOffsetHorizontalArray(5) = BasePointHorizontal
            dPointOffsetVerticalArray(5) = BasePointVertical - Pave1Depth - Pave2Depth

            dPointOffsetHorizontalArray(6) = dPointOffsetHorizontalArray(5) + vLaneWidth * dFlip
            dPointOffsetVerticalArray(6) = dPointOffsetVerticalArray(5) + vLaneWidth * dSlope
        ElseIf Pave3WidthSpecification = WidthSpecificationTypes.kInsideOffsetOutsideOffset Then
            dPointOffsetHorizontalArray(5) = dPointOffsetHorizontalArray(32) - dFlip * Pave3InsideExtendedWidth
            dPointOffsetVerticalArray(5) = dPointOffsetVerticalArray(32) - Pave3InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(6) = dPointOffsetHorizontalArray(33) + dFlip * Pave3OutsideExtendedWidth
            dPointOffsetVerticalArray(6) = dPointOffsetVerticalArray(33) + Pave3OutsideExtendedWidth * dSlope
        ElseIf Pave3WidthSpecification = WidthSpecificationTypes.kInsideOffsetWidth Then
            dPointOffsetHorizontalArray(5) = dPointOffsetHorizontalArray(32) - dFlip * Pave3InsideExtendedWidth
            dPointOffsetVerticalArray(5) = dPointOffsetVerticalArray(32) - Pave3InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(6) = dPointOffsetHorizontalArray(33)
            dPointOffsetVerticalArray(6) = dPointOffsetVerticalArray(33)
        End If

        dPointOffsetHorizontalArray(8) = dPointOffsetHorizontalArray(5)
        dPointOffsetVerticalArray(8) = dPointOffsetVerticalArray(5) - Pave3Depth

        dPointOffsetHorizontalArray(34) = dPointOffsetHorizontalArray(6)
        dPointOffsetVerticalArray(34) = dPointOffsetVerticalArray(6) - Pave3Depth

        'Pave4
        If Pave4WidthSpecification = WidthSpecificationTypes.kMatchHigherPavementLayer Then
            dPointOffsetHorizontalArray(7) = dPointOffsetHorizontalArray(8)
            dPointOffsetVerticalArray(7) = dPointOffsetVerticalArray(8)

            dPointOffsetHorizontalArray(9) = dPointOffsetHorizontalArray(34)
            dPointOffsetVerticalArray(9) = dPointOffsetVerticalArray(34)

        ElseIf Pave4WidthSpecification = WidthSpecificationTypes.kWidth Then
            dPointOffsetHorizontalArray(7) = BasePointHorizontal
            dPointOffsetVerticalArray(7) = BasePointVertical - Pave1Depth - Pave2Depth - Pave3Depth

            dPointOffsetHorizontalArray(9) = dPointOffsetHorizontalArray(7) + vLaneWidth * dFlip
            dPointOffsetVerticalArray(9) = dPointOffsetVerticalArray(7) + vLaneWidth * dSlope
        ElseIf Pave4WidthSpecification = WidthSpecificationTypes.kInsideOffsetOutsideOffset Then
            dPointOffsetHorizontalArray(7) = dPointOffsetHorizontalArray(8) - dFlip * Pave4InsideExtendedWidth
            dPointOffsetVerticalArray(7) = dPointOffsetVerticalArray(8) - Pave4InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(9) = dPointOffsetHorizontalArray(34) + dFlip * Pave4OutsideExtendedWidth
            dPointOffsetVerticalArray(9) = dPointOffsetVerticalArray(34) + Pave4OutsideExtendedWidth * dSlope
        ElseIf Pave4WidthSpecification = WidthSpecificationTypes.kInsideOffsetWidth Then
            dPointOffsetHorizontalArray(7) = dPointOffsetHorizontalArray(8) - dFlip * Pave4InsideExtendedWidth
            dPointOffsetVerticalArray(7) = dPointOffsetVerticalArray(8) - Pave4InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(9) = dPointOffsetHorizontalArray(34)
            dPointOffsetVerticalArray(9) = dPointOffsetVerticalArray(34)
        End If

        dPointOffsetHorizontalArray(11) = dPointOffsetHorizontalArray(7)
        dPointOffsetVerticalArray(11) = dPointOffsetVerticalArray(7) - Pave4Depth

        dPointOffsetHorizontalArray(35) = dPointOffsetHorizontalArray(9)
        dPointOffsetVerticalArray(35) = dPointOffsetVerticalArray(9) - Pave4Depth

        'Pave5
        If Pave5WidthSpecification = WidthSpecificationTypes.kMatchHigherPavementLayer Then
            dPointOffsetHorizontalArray(10) = dPointOffsetHorizontalArray(11)
            dPointOffsetVerticalArray(10) = dPointOffsetVerticalArray(11)

            dPointOffsetHorizontalArray(12) = dPointOffsetHorizontalArray(35)
            dPointOffsetVerticalArray(12) = dPointOffsetVerticalArray(35)

        ElseIf Pave5WidthSpecification = WidthSpecificationTypes.kWidth Then
            dPointOffsetHorizontalArray(10) = BasePointHorizontal
            dPointOffsetVerticalArray(10) = BasePointVertical - Pave1Depth - Pave2Depth - Pave3Depth - Pave4Depth

            dPointOffsetHorizontalArray(12) = dPointOffsetHorizontalArray(10) + vLaneWidth * dFlip
            dPointOffsetVerticalArray(12) = dPointOffsetVerticalArray(10) + vLaneWidth * dSlope
        ElseIf Pave5WidthSpecification = WidthSpecificationTypes.kInsideOffsetOutsideOffset Then
            dPointOffsetHorizontalArray(10) = dPointOffsetHorizontalArray(11) - dFlip * Pave5InsideExtendedWidth
            dPointOffsetVerticalArray(10) = dPointOffsetVerticalArray(11) - Pave5InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(12) = dPointOffsetHorizontalArray(35) + dFlip * Pave5OutsideExtendedWidth
            dPointOffsetVerticalArray(12) = dPointOffsetVerticalArray(35) + Pave5OutsideExtendedWidth * dSlope
        ElseIf Pave5WidthSpecification = WidthSpecificationTypes.kInsideOffsetWidth Then
            dPointOffsetHorizontalArray(10) = dPointOffsetHorizontalArray(11) - dFlip * Pave5InsideExtendedWidth
            dPointOffsetVerticalArray(10) = dPointOffsetVerticalArray(11) - Pave5InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(12) = dPointOffsetHorizontalArray(35)
            dPointOffsetVerticalArray(12) = dPointOffsetVerticalArray(35)
        End If

        dPointOffsetHorizontalArray(14) = dPointOffsetHorizontalArray(10)
        dPointOffsetVerticalArray(14) = dPointOffsetVerticalArray(10) - Pave5Depth

        dPointOffsetHorizontalArray(36) = dPointOffsetHorizontalArray(12)
        dPointOffsetVerticalArray(36) = dPointOffsetVerticalArray(12) - Pave5Depth

        'Pave6
        If Pave6WidthSpecification = WidthSpecificationTypes.kMatchHigherPavementLayer Then
            dPointOffsetHorizontalArray(13) = dPointOffsetHorizontalArray(14)
            dPointOffsetVerticalArray(13) = dPointOffsetVerticalArray(14)

            dPointOffsetHorizontalArray(15) = dPointOffsetHorizontalArray(36)
            dPointOffsetVerticalArray(15) = dPointOffsetVerticalArray(36)

        ElseIf Pave6WidthSpecification = WidthSpecificationTypes.kWidth Then
            dPointOffsetHorizontalArray(13) = BasePointHorizontal
            dPointOffsetVerticalArray(13) = BasePointVertical - Pave1Depth - Pave2Depth - Pave3Depth - Pave4Depth - Pave5Depth

            dPointOffsetHorizontalArray(15) = dPointOffsetHorizontalArray(13) + vLaneWidth * dFlip
            dPointOffsetVerticalArray(15) = dPointOffsetVerticalArray(13) + vLaneWidth * dSlope
        ElseIf Pave6WidthSpecification = WidthSpecificationTypes.kInsideOffsetOutsideOffset Then
            dPointOffsetHorizontalArray(13) = dPointOffsetHorizontalArray(14) - dFlip * Pave6InsideExtendedWidth
            dPointOffsetVerticalArray(13) = dPointOffsetVerticalArray(14) - Pave6InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(15) = dPointOffsetHorizontalArray(36) + dFlip * Pave6OutsideExtendedWidth
            dPointOffsetVerticalArray(15) = dPointOffsetVerticalArray(36) + Pave6OutsideExtendedWidth * dSlope
        ElseIf Pave6WidthSpecification = WidthSpecificationTypes.kInsideOffsetWidth Then
            dPointOffsetHorizontalArray(13) = dPointOffsetHorizontalArray(14) - dFlip * Pave6InsideExtendedWidth
            dPointOffsetVerticalArray(13) = dPointOffsetVerticalArray(14) - Pave6InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(15) = dPointOffsetHorizontalArray(36)
            dPointOffsetVerticalArray(15) = dPointOffsetVerticalArray(36)
        End If

        dPointOffsetHorizontalArray(17) = dPointOffsetHorizontalArray(13)
        dPointOffsetVerticalArray(17) = dPointOffsetVerticalArray(13) - Pave6Depth

        dPointOffsetHorizontalArray(37) = dPointOffsetHorizontalArray(15)
        dPointOffsetVerticalArray(37) = dPointOffsetVerticalArray(15) - Pave6Depth

        'Pave7
        If Pave7WidthSpecification = WidthSpecificationTypes.kMatchHigherPavementLayer Then
            dPointOffsetHorizontalArray(16) = dPointOffsetHorizontalArray(17)
            dPointOffsetVerticalArray(16) = dPointOffsetVerticalArray(17)

            dPointOffsetHorizontalArray(18) = dPointOffsetHorizontalArray(37)
            dPointOffsetVerticalArray(18) = dPointOffsetVerticalArray(37)

        ElseIf Pave7WidthSpecification = WidthSpecificationTypes.kWidth Then
            dPointOffsetHorizontalArray(16) = BasePointHorizontal
            dPointOffsetVerticalArray(16) = BasePointVertical - Pave1Depth - Pave2Depth - Pave3Depth - Pave4Depth - Pave5Depth - Pave6Depth

            dPointOffsetHorizontalArray(18) = dPointOffsetHorizontalArray(16) + vLaneWidth * dFlip
            dPointOffsetVerticalArray(18) = dPointOffsetVerticalArray(16) + vLaneWidth * dSlope
        ElseIf Pave7WidthSpecification = WidthSpecificationTypes.kInsideOffsetOutsideOffset Then
            dPointOffsetHorizontalArray(16) = dPointOffsetHorizontalArray(17) - dFlip * Pave7InsideExtendedWidth
            dPointOffsetVerticalArray(16) = dPointOffsetVerticalArray(17) - Pave7InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(18) = dPointOffsetHorizontalArray(37) + dFlip * Pave7OutsideExtendedWidth
            dPointOffsetVerticalArray(18) = dPointOffsetVerticalArray(37) + Pave7OutsideExtendedWidth * dSlope
        ElseIf Pave7WidthSpecification = WidthSpecificationTypes.kInsideOffsetWidth Then
            dPointOffsetHorizontalArray(16) = dPointOffsetHorizontalArray(17) - dFlip * Pave7InsideExtendedWidth
            dPointOffsetVerticalArray(16) = dPointOffsetVerticalArray(17) - Pave7InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(18) = dPointOffsetHorizontalArray(37)
            dPointOffsetVerticalArray(18) = dPointOffsetVerticalArray(37)
        End If

        dPointOffsetHorizontalArray(20) = dPointOffsetHorizontalArray(16)
        dPointOffsetVerticalArray(20) = dPointOffsetVerticalArray(16) - Pave7Depth

        dPointOffsetHorizontalArray(38) = dPointOffsetHorizontalArray(18)
        dPointOffsetVerticalArray(38) = dPointOffsetVerticalArray(18) - Pave7Depth

        'Pave8
        If Pave8WidthSpecification = WidthSpecificationTypes.kMatchHigherPavementLayer Then
            dPointOffsetHorizontalArray(19) = dPointOffsetHorizontalArray(20)
            dPointOffsetVerticalArray(19) = dPointOffsetVerticalArray(20)

            dPointOffsetHorizontalArray(21) = dPointOffsetHorizontalArray(38)
            dPointOffsetVerticalArray(21) = dPointOffsetVerticalArray(38)

        ElseIf Pave8WidthSpecification = WidthSpecificationTypes.kWidth Then
            dPointOffsetHorizontalArray(19) = BasePointHorizontal
            dPointOffsetVerticalArray(19) = BasePointVertical - Pave1Depth - Pave2Depth - Pave3Depth - Pave4Depth - Pave5Depth - Pave6Depth - Pave7Depth

            dPointOffsetHorizontalArray(21) = dPointOffsetHorizontalArray(19) + vLaneWidth * dFlip
            dPointOffsetVerticalArray(21) = dPointOffsetVerticalArray(19) + vLaneWidth * dSlope
        ElseIf Pave8WidthSpecification = WidthSpecificationTypes.kInsideOffsetOutsideOffset Then
            dPointOffsetHorizontalArray(19) = dPointOffsetHorizontalArray(20) - dFlip * Pave8InsideExtendedWidth
            dPointOffsetVerticalArray(19) = dPointOffsetVerticalArray(20) - Pave8InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(21) = dPointOffsetHorizontalArray(38) + dFlip * Pave8OutsideExtendedWidth
            dPointOffsetVerticalArray(21) = dPointOffsetVerticalArray(38) + Pave8OutsideExtendedWidth * dSlope
        ElseIf Pave8WidthSpecification = WidthSpecificationTypes.kInsideOffsetWidth Then
            dPointOffsetHorizontalArray(19) = dPointOffsetHorizontalArray(20) - dFlip * Pave8InsideExtendedWidth
            dPointOffsetVerticalArray(19) = dPointOffsetVerticalArray(20) - Pave8InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(21) = dPointOffsetHorizontalArray(38)
            dPointOffsetVerticalArray(21) = dPointOffsetVerticalArray(38)
        End If

        dPointOffsetHorizontalArray(23) = dPointOffsetHorizontalArray(19)
        dPointOffsetVerticalArray(23) = dPointOffsetVerticalArray(19) - Pave8Depth

        dPointOffsetHorizontalArray(39) = dPointOffsetHorizontalArray(21)
        dPointOffsetVerticalArray(39) = dPointOffsetVerticalArray(21) - Pave8Depth

        'Pave9
        If Pave9WidthSpecification = WidthSpecificationTypes.kMatchHigherPavementLayer Then
            dPointOffsetHorizontalArray(22) = dPointOffsetHorizontalArray(23)
            dPointOffsetVerticalArray(22) = dPointOffsetVerticalArray(23)

            dPointOffsetHorizontalArray(24) = dPointOffsetHorizontalArray(39)
            dPointOffsetVerticalArray(24) = dPointOffsetVerticalArray(39)

        ElseIf Pave9WidthSpecification = WidthSpecificationTypes.kWidth Then
            dPointOffsetHorizontalArray(22) = BasePointHorizontal
            dPointOffsetVerticalArray(22) = BasePointVertical - Pave1Depth - Pave2Depth - Pave3Depth - Pave4Depth - Pave5Depth - Pave6Depth - Pave7Depth - Pave8Depth

            dPointOffsetHorizontalArray(24) = dPointOffsetHorizontalArray(22) + vLaneWidth * dFlip
            dPointOffsetVerticalArray(24) = dPointOffsetVerticalArray(22) + vLaneWidth * dSlope
        ElseIf Pave9WidthSpecification = WidthSpecificationTypes.kInsideOffsetOutsideOffset Then
            dPointOffsetHorizontalArray(22) = dPointOffsetHorizontalArray(23) - dFlip * Pave9InsideExtendedWidth
            dPointOffsetVerticalArray(22) = dPointOffsetVerticalArray(23) - Pave9InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(24) = dPointOffsetHorizontalArray(39) + dFlip * Pave9OutsideExtendedWidth
            dPointOffsetVerticalArray(24) = dPointOffsetVerticalArray(39) + Pave9OutsideExtendedWidth * dSlope
        ElseIf Pave9WidthSpecification = WidthSpecificationTypes.kInsideOffsetWidth Then
            dPointOffsetHorizontalArray(22) = dPointOffsetHorizontalArray(23) - dFlip * Pave9InsideExtendedWidth
            dPointOffsetVerticalArray(22) = dPointOffsetVerticalArray(23) - Pave9InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(24) = dPointOffsetHorizontalArray(39)
            dPointOffsetVerticalArray(24) = dPointOffsetVerticalArray(39)
        End If

        dPointOffsetHorizontalArray(26) = dPointOffsetHorizontalArray(22)
        dPointOffsetVerticalArray(26) = dPointOffsetVerticalArray(22) - Pave9Depth

        dPointOffsetHorizontalArray(40) = dPointOffsetHorizontalArray(24)
        dPointOffsetVerticalArray(40) = dPointOffsetVerticalArray(24) - Pave9Depth

        'Pave10
        If Pave10WidthSpecification = WidthSpecificationTypes.kMatchHigherPavementLayer Then
            dPointOffsetHorizontalArray(25) = dPointOffsetHorizontalArray(26)
            dPointOffsetVerticalArray(25) = dPointOffsetVerticalArray(26)

            dPointOffsetHorizontalArray(27) = dPointOffsetHorizontalArray(40)
            dPointOffsetVerticalArray(27) = dPointOffsetVerticalArray(40)

        ElseIf Pave10WidthSpecification = WidthSpecificationTypes.kWidth Then
            dPointOffsetHorizontalArray(25) = BasePointHorizontal
            dPointOffsetVerticalArray(25) = BasePointVertical - Pave1Depth - Pave2Depth - Pave3Depth - Pave4Depth - Pave5Depth - Pave6Depth - Pave7Depth - Pave8Depth - Pave9Depth

            dPointOffsetHorizontalArray(27) = dPointOffsetHorizontalArray(25) + vLaneWidth * dFlip
            dPointOffsetVerticalArray(27) = dPointOffsetVerticalArray(25) + vLaneWidth * dSlope
        ElseIf Pave10WidthSpecification = WidthSpecificationTypes.kInsideOffsetOutsideOffset Then
            dPointOffsetHorizontalArray(25) = dPointOffsetHorizontalArray(26) - dFlip * Pave10InsideExtendedWidth
            dPointOffsetVerticalArray(25) = dPointOffsetVerticalArray(26) - Pave10InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(27) = dPointOffsetHorizontalArray(40) + dFlip * Pave10OutsideExtendedWidth
            dPointOffsetVerticalArray(27) = dPointOffsetVerticalArray(40) + Pave10OutsideExtendedWidth * dSlope

        ElseIf Pave10WidthSpecification = WidthSpecificationTypes.kInsideOffsetWidth Then
            dPointOffsetHorizontalArray(25) = dPointOffsetHorizontalArray(26) - dFlip * Pave10InsideExtendedWidth
            dPointOffsetVerticalArray(25) = dPointOffsetVerticalArray(26) - Pave10InsideExtendedWidth * dSlope

            dPointOffsetHorizontalArray(27) = dPointOffsetHorizontalArray(40)
            dPointOffsetVerticalArray(27) = dPointOffsetVerticalArray(40)
        End If

        dPointOffsetHorizontalArray(28) = dPointOffsetHorizontalArray(25)
        dPointOffsetVerticalArray(28) = dPointOffsetVerticalArray(25) - Pave10Depth

        dPointOffsetHorizontalArray(29) = dPointOffsetHorizontalArray(27)
        dPointOffsetVerticalArray(29) = dPointOffsetVerticalArray(27) - Pave10Depth

        '------------------------------------------------------------------------------
        'Get Collection of points, links, shapes from corridorState

        Dim corridorPoints As PointCollection
        corridorPoints = corridorState.Points

        Dim oCorridorLinks As LinkCollection
        oCorridorLinks = corridorState.Links

        Dim corridorShapes As ShapeCollection
        corridorShapes = corridorState.Shapes



        '-------------------------------------------------------------------------------
        'declare arrays to hold all points, links, shapes

        Dim oCorridorPointArray(0 To SumOfPoints) As Point
        Dim oCorridorLinkArray(0 To SumOfLinks) As Link
        Dim oCorridorShapeArray(0 To SumOfShapes) As Autodesk.Civil.DatabaseServices.Shape

        '-------------------------------------------------------------------------------
        '-------------------------------------------------------
        ' Points
        oCorridorPointArray(1) = corridorPoints.Add(dPointOffsetHorizontalArray(1), dPointOffsetVerticalArray(1), Codes.ETW.Code)
        If vCrownPtOnInside = Utilities.ITrue Then oCorridorPointArray(1).Codes.TryAdd(Codes.Crown.Code)
        oCorridorPointArray(2) = corridorPoints.Add(dPointOffsetHorizontalArray(2), dPointOffsetVerticalArray(2), Codes.Lane.Code)

        oCorridorPointArray(3) = corridorPoints.Add(dPointOffsetHorizontalArray(3), dPointOffsetVerticalArray(3), Codes.ETWPave1.Code)
        If vCrownPtOnInside = Utilities.ITrue Then oCorridorPointArray(3).Codes.TryAdd(Codes.CrownPave1.Code)
        oCorridorPointArray(4) = corridorPoints.Add(dPointOffsetHorizontalArray(4), dPointOffsetVerticalArray(4), Codes.LanePave1.Code)

        oCorridorPointArray(5) = corridorPoints.Add(dPointOffsetHorizontalArray(5), dPointOffsetVerticalArray(5), Codes.ETWPave2.Code)
        If vCrownPtOnInside = Utilities.ITrue Then oCorridorPointArray(5).Codes.TryAdd(Codes.CrownPave2.Code)
        oCorridorPointArray(6) = corridorPoints.Add(dPointOffsetHorizontalArray(6), dPointOffsetVerticalArray(6), Codes.LanePave2.Code)

        oCorridorPointArray(7) = corridorPoints.Add(dPointOffsetHorizontalArray(7), dPointOffsetVerticalArray(7), Codes.ETWPave3.Code)
        If vCrownPtOnInside = Utilities.ITrue Then oCorridorPointArray(7).Codes.TryAdd(Codes.CrownBase.Code)
        oCorridorPointArray(8) = corridorPoints.Add(dPointOffsetHorizontalArray(8), dPointOffsetVerticalArray(8), "")
        oCorridorPointArray(9) = corridorPoints.Add(dPointOffsetHorizontalArray(9), dPointOffsetVerticalArray(9), Codes.LanePave3.Code)

        oCorridorPointArray(10) = corridorPoints.Add(dPointOffsetHorizontalArray(10), dPointOffsetVerticalArray(10), Codes.ETWSub.Code)
        If vCrownPtOnInside = Utilities.ITrue Then oCorridorPointArray(10).Codes.TryAdd(Codes.CrownSub.Code)
        oCorridorPointArray(12) = corridorPoints.Add(dPointOffsetHorizontalArray(12), dPointOffsetVerticalArray(12), Codes.LaneSub.Code)

        Dim i As Integer
        For i = 11 To SumOfPoints
            oCorridorPointArray(i) = corridorPoints.Add(dPointOffsetHorizontalArray(i), dPointOffsetVerticalArray(i), "")
        Next
        '-------------------------------------------------------------------
        'Links
        Dim oTempCorridorPointArray(0 To 1) As Point

        oTempCorridorPointArray(0) = oCorridorPointArray(1)
        oTempCorridorPointArray(1) = oCorridorPointArray(2)
        oCorridorLinkArray(1) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Top.Code)
        oCorridorLinkArray(1).Codes.TryAdd(Codes.Pave.Code)

        oTempCorridorPointArray(0) = oCorridorPointArray(3)
        oTempCorridorPointArray(1) = oCorridorPointArray(4)
        oCorridorLinkArray(2) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave1.Code)

        oTempCorridorPointArray(0) = oCorridorPointArray(5)
        oTempCorridorPointArray(1) = oCorridorPointArray(6)
        oCorridorLinkArray(3) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Pave2.Code)

        oTempCorridorPointArray(0) = oCorridorPointArray(7)
        oTempCorridorPointArray(1) = oCorridorPointArray(9)
        oCorridorLinkArray(4) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Base.Code)

        oTempCorridorPointArray(0) = oCorridorPointArray(10)
        oTempCorridorPointArray(1) = oCorridorPointArray(12)
        oCorridorLinkArray(5) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.SubBase.Code)

        oTempCorridorPointArray(0) = oCorridorPointArray(13)
        oTempCorridorPointArray(1) = oCorridorPointArray(15)
        oCorridorLinkArray(6) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(16)
        oTempCorridorPointArray(1) = oCorridorPointArray(18)
        oCorridorLinkArray(7) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(19)
        oTempCorridorPointArray(1) = oCorridorPointArray(21)
        oCorridorLinkArray(8) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(22)
        oTempCorridorPointArray(1) = oCorridorPointArray(24)
        oCorridorLinkArray(9) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(25)
        oTempCorridorPointArray(1) = oCorridorPointArray(27)
        oCorridorLinkArray(10) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(1)
        oTempCorridorPointArray(1) = oCorridorPointArray(30)
        oCorridorLinkArray(11) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(3)
        oTempCorridorPointArray(1) = oCorridorPointArray(32)
        oCorridorLinkArray(12) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(5)
        oTempCorridorPointArray(1) = oCorridorPointArray(8)
        oCorridorLinkArray(13) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(7)
        oTempCorridorPointArray(1) = oCorridorPointArray(11)
        oCorridorLinkArray(14) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(10)
        oTempCorridorPointArray(1) = oCorridorPointArray(14)
        oCorridorLinkArray(15) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(13)
        oTempCorridorPointArray(1) = oCorridorPointArray(17)
        oCorridorLinkArray(16) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(16)
        oTempCorridorPointArray(1) = oCorridorPointArray(20)
        oCorridorLinkArray(17) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(19)
        oTempCorridorPointArray(1) = oCorridorPointArray(23)
        oCorridorLinkArray(18) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(22)
        oTempCorridorPointArray(1) = oCorridorPointArray(26)
        oCorridorLinkArray(19) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(25)
        oTempCorridorPointArray(1) = oCorridorPointArray(28)
        oCorridorLinkArray(20) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(2)
        oTempCorridorPointArray(1) = oCorridorPointArray(31)
        oCorridorLinkArray(21) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(4)
        oTempCorridorPointArray(1) = oCorridorPointArray(33)
        oCorridorLinkArray(22) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(6)
        oTempCorridorPointArray(1) = oCorridorPointArray(34)
        oCorridorLinkArray(23) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(9)
        oTempCorridorPointArray(1) = oCorridorPointArray(35)
        oCorridorLinkArray(24) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(12)
        oTempCorridorPointArray(1) = oCorridorPointArray(36)
        oCorridorLinkArray(25) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(15)
        oTempCorridorPointArray(1) = oCorridorPointArray(37)
        oCorridorLinkArray(26) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(18)
        oTempCorridorPointArray(1) = oCorridorPointArray(38)
        oCorridorLinkArray(27) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(21)
        oTempCorridorPointArray(1) = oCorridorPointArray(39)
        oCorridorLinkArray(28) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(24)
        oTempCorridorPointArray(1) = oCorridorPointArray(40)
        oCorridorLinkArray(29) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(27)
        oTempCorridorPointArray(1) = oCorridorPointArray(29)
        oCorridorLinkArray(30) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(30)
        oTempCorridorPointArray(1) = oCorridorPointArray(31)
        oCorridorLinkArray(31) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(32)
        oTempCorridorPointArray(1) = oCorridorPointArray(33)
        oCorridorLinkArray(32) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(8)
        oTempCorridorPointArray(1) = oCorridorPointArray(34)
        oCorridorLinkArray(33) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(11)
        oTempCorridorPointArray(1) = oCorridorPointArray(35)
        oCorridorLinkArray(34) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(14)
        oTempCorridorPointArray(1) = oCorridorPointArray(36)
        oCorridorLinkArray(35) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(17)
        oTempCorridorPointArray(1) = oCorridorPointArray(37)
        oCorridorLinkArray(36) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(20)
        oTempCorridorPointArray(1) = oCorridorPointArray(38)
        oCorridorLinkArray(37) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(23)
        oTempCorridorPointArray(1) = oCorridorPointArray(39)
        oCorridorLinkArray(38) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(26)
        oTempCorridorPointArray(1) = oCorridorPointArray(40)
        oCorridorLinkArray(39) = oCorridorLinks.Add(oTempCorridorPointArray, "")

        oTempCorridorPointArray(0) = oCorridorPointArray(28)
        oTempCorridorPointArray(1) = oCorridorPointArray(29)
        oCorridorLinkArray(40) = oCorridorLinks.Add(oTempCorridorPointArray, Codes.Datum.Code)
        '-----------------------------------------------------------------------
        'Shapes
        Dim oTempCorridorLinkArray(0 To 3) As Link
        oTempCorridorLinkArray(0) = oCorridorLinkArray(1)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(21)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(31)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(11)
        oCorridorShapeArray(1) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave1.Code)

        oTempCorridorLinkArray(0) = oCorridorLinkArray(2)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(22)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(32)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(12)
        oCorridorShapeArray(2) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Pave2.Code)

        oTempCorridorLinkArray(0) = oCorridorLinkArray(3)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(23)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(33)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(13)
        oCorridorShapeArray(3) = corridorShapes.Add(oTempCorridorLinkArray, Codes.Base.Code)

        oTempCorridorLinkArray(0) = oCorridorLinkArray(4)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(24)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(34)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(14)
        oCorridorShapeArray(4) = corridorShapes.Add(oTempCorridorLinkArray, Codes.SubBase.Code)

        oTempCorridorLinkArray(0) = oCorridorLinkArray(5)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(25)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(35)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(15)
        oCorridorShapeArray(5) = corridorShapes.Add(oTempCorridorLinkArray, "")

        oTempCorridorLinkArray(0) = oCorridorLinkArray(6)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(26)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(36)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(16)
        oCorridorShapeArray(6) = corridorShapes.Add(oTempCorridorLinkArray, "")

        oTempCorridorLinkArray(0) = oCorridorLinkArray(7)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(27)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(37)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(17)
        oCorridorShapeArray(7) = corridorShapes.Add(oTempCorridorLinkArray, "")

        oTempCorridorLinkArray(0) = oCorridorLinkArray(8)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(28)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(38)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(18)
        oCorridorShapeArray(8) = corridorShapes.Add(oTempCorridorLinkArray, "")

        oTempCorridorLinkArray(0) = oCorridorLinkArray(9)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(29)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(39)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(19)
        oCorridorShapeArray(9) = corridorShapes.Add(oTempCorridorLinkArray, "")

        oTempCorridorLinkArray(0) = oCorridorLinkArray(10)
        oTempCorridorLinkArray(1) = oCorridorLinkArray(30)
        oTempCorridorLinkArray(2) = oCorridorLinkArray(40)
        oTempCorridorLinkArray(3) = oCorridorLinkArray(20)
        oCorridorShapeArray(5) = corridorShapes.Add(oTempCorridorLinkArray, "")

        'save AOR(Axis of Rotation) information to CorridorState
        If (supportAOR) Then
            corridorState.SetAxisOfRotationInformation(False, slopeForAOR, slopeType, False)
        End If

        '---------------------------------------------------------
        '---------------------------------------------------------
        ' Write back all the Calculated values of the input parameters into the RoadwayState object.
        ' Because they may be different from the default design values,
        ' we should write them back to make sure that the RoadwayState object
        ' contains the Actual information of the parameters.
        oParamsLong.Add(Utilities.Side, vSide)
        oParamsDouble.Add("LaneWidth", vLaneWidth) ' Not "vWidth"
        oParamsDouble.Add("DefaultSlope", vDefaultSlope) ' Not "vSlope"
        oParamsString.Add("Pave1Name", Pave1Name)
        oParamsDouble.Add("Pave1Depth", Pave1Depth)
        oParamsString.Add("Pave2Name", Pave2Name)
        oParamsDouble.Add("Pave2Depth", Pave2Depth)
        oParamsLong.Add("Pave2WidthSpecification", Pave2WidthSpecification)
        oParamsDouble.Add("Pave2InsideExtendedWidth", Pave2InsideExtendedWidth)
        oParamsDouble.Add("Pave2OutsideExtendedWidth", Pave2OutsideExtendedWidth)
        oParamsString.Add("Pave3Name", Pave3Name)
        oParamsDouble.Add("Pave3Depth", Pave3Depth)
        oParamsLong.Add("Pave3WidthSpecification", Pave3WidthSpecification)
        oParamsDouble.Add("Pave3InsideExtendedWidth", Pave3InsideExtendedWidth)
        oParamsDouble.Add("Pave3OutsideExtendedWidth", Pave3OutsideExtendedWidth)
        oParamsString.Add("Pave4Name", Pave4Name)
        oParamsDouble.Add("Pave4Depth", Pave4Depth)
        oParamsLong.Add("Pave4WidthSpecification", Pave4WidthSpecification)
        oParamsDouble.Add("Pave4InsideExtendedWidth", Pave4InsideExtendedWidth)
        oParamsDouble.Add("Pave4OutsideExtendedWidth", Pave4OutsideExtendedWidth)
        oParamsString.Add("Pave5Name", Pave5Name)
        oParamsDouble.Add("Pave5Depth", Pave5Depth)
        oParamsLong.Add("Pave5WidthSpecification", Pave5WidthSpecification)
        oParamsDouble.Add("Pave5InsideExtendedWidth", Pave5InsideExtendedWidth)
        oParamsDouble.Add("Pave5OutsideExtendedWidth", Pave5OutsideExtendedWidth)
        oParamsString.Add("Pave6Name", Pave6Name)
        oParamsDouble.Add("Pave6Depth", Pave6Depth)
        oParamsLong.Add("Pave6WidthSpecification", Pave6WidthSpecification)
        oParamsDouble.Add("Pave6InsideExtendedWidth", Pave6InsideExtendedWidth)
        oParamsDouble.Add("Pave6OutsideExtendedWidth", Pave6OutsideExtendedWidth)
        oParamsString.Add("Pave7Name", Pave7Name)
        oParamsDouble.Add("Pave7Depth", Pave7Depth)
        oParamsLong.Add("Pave7WidthSpecification", Pave7WidthSpecification)
        oParamsDouble.Add("Pave7InsideExtendedWidth", Pave7InsideExtendedWidth)
        oParamsDouble.Add("Pave7OutsideExtendedWidth", Pave7OutsideExtendedWidth)
        oParamsString.Add("Pave8Name", Pave8Name)
        oParamsDouble.Add("Pave8Depth", Pave8Depth)
        oParamsLong.Add("Pave8WidthSpecification", Pave8WidthSpecification)
        oParamsDouble.Add("Pave8InsideExtendedWidth", Pave8InsideExtendedWidth)
        oParamsDouble.Add("Pave8OutsideExtendedWidth", Pave8OutsideExtendedWidth)
        oParamsString.Add("Pave9Name", Pave9Name)
        oParamsDouble.Add("Pave9Depth", Pave9Depth)
        oParamsLong.Add("Pave9WidthSpecification", Pave9WidthSpecification)
        oParamsDouble.Add("Pave9InsideExtendedWidth", Pave9InsideExtendedWidth)
        oParamsDouble.Add("Pave9OutsideExtendedWidth", Pave9OutsideExtendedWidth)
        oParamsString.Add("Pave10Name", Pave10Name)
        oParamsDouble.Add("Pave10Depth", Pave10Depth)
        oParamsLong.Add("Pave10WidthSpecification", Pave10WidthSpecification)
        oParamsDouble.Add("Pave10InsideExtendedWidth", Pave10InsideExtendedWidth)
        oParamsDouble.Add("Pave10OutsideExtendedWidth", Pave10OutsideExtendedWidth)
        oParamsLong.Add("CrownPointonInside", vCrownPtOnInside)

    End Sub


End Class
