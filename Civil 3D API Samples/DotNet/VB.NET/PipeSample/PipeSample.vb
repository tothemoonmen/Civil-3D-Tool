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
'

Option Explicit On
Option Strict Off

Imports Autodesk.Civil.ApplicationServices
Imports Autodesk.AutoCAD.Runtime
Imports Autodesk.AutoCAD.EditorInput
Imports Autodesk.AutoCAD.DatabaseServices
Imports Autodesk.Civil.DatabaseServices.Styles
Imports Autodesk.Civil.DatabaseServices
Imports Autodesk.AutoCAD.Geometry
Imports Autodesk.AutoCAD.Colors


<Assembly: CommandClass(GetType(PipeSample))> 

Public Class PipeSample
    Implements IExtensionApplication

    '
    ' Global constants used throughout the application.
    '
    Const IMPERIAL_MODE = "Imperial"
    Const METRIC_MODE = "Metric"
    Const SURFACE_STYLE_NAME As String = "Surface style 01"
    Const PIPE_STYLE_NAME As String = "Pipe style 01"
    Const STRUCTURE_STYLE_NAME As String = "Structure style 01"
    Const NETWORK_NAME As String = "Pipe Network 01"
    Const INTERFERENCE_STYLE_NAME As String = "Interference Style 01"
    Const PARTS_LIST_NAME As String = "Parts List 01"
    '
    ' Global objects used throughout the application.
    '
    Private m_oDocument As CivilDocument
    Private m_docCol As Autodesk.AutoCAD.ApplicationServices.DocumentCollection
    Private m_doc As Autodesk.AutoCAD.ApplicationServices.Document
    Private m_tm As TransactionManager
    Private m_ed As Editor
    Private m_sMode As String = IMPERIAL_MODE ' m_sMode default
    Private m_bIsCreated As Boolean = False ' default value
    Private m_bIsBroke As Boolean = False ' default value

#Region "IExtensionApplication Members"

    Public Sub Initialize() Implements IExtensionApplication.Initialize

    End Sub

    Public Sub Terminate() Implements IExtensionApplication.Terminate

    End Sub

#End Region

    <CommandMethod("PipeSample")> _
Public Sub CommandPipeSample()
        If m_bIsCreated = False Then
            GetBaseObjects()
            CreatePipeStyle(PIPE_STYLE_NAME)
            CreateStructureStyle(STRUCTURE_STYLE_NAME)
            CreateInterferenceStyle(INTERFERENCE_STYLE_NAME)
            CreatePartsList(PARTS_LIST_NAME)
            CreatePipeNetwork(NETWORK_NAME)
        ElseIf m_bIsCreated Then
            MsgBox("Please zoom to the network with the name of " + NETWORK_NAME)
        End If
    End Sub

    <CommandMethod("PrintPartsList")> _
Public Sub CommandPrintPartsList()
        GetBaseObjects()
        PrintPartsList()
    End Sub

    <CommandMethod("PrintObjectsOfNetwork")> _
Public Sub CommandPrintObjectsOfNetwork()
        If m_bIsCreated Then
            PrintObjectsOfNetwork()
        ElseIf m_bIsCreated = False Then
            MsgBox("Create a pipe network first, please enter 'PipeSample'.")
        End If
    End Sub

    <CommandMethod("BreakPipe")> _
Public Sub CommandBreakPipe()
        If m_bIsCreated And m_bIsBroke = False Then
            BreakPipe()
        ElseIf m_bIsCreated = False Then
            MsgBox("Create a pipe network first, please enter 'PipeSample'.")
        ElseIf m_bIsBroke Then
            MsgBox("PipeNetwork has been broken.")
        End If
    End Sub

    ''' <summary>
    ''' Function to set up the Civil 3D Pipe ActiveDocument,
    ''' TransactionManager, and Editor.
    ''' </summary>
    Public Function GetBaseObjects() As Boolean
        m_oDocument = CivilApplication.ActiveDocument()
        m_docCol = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager
        m_doc = m_docCol.MdiActiveDocument
        m_tm = m_doc.Database.TransactionManager
        m_ed = m_doc.Editor
        Return True
    End Function

#Region "Styles Creation"

    ''' <summary>
    ''' Create a pipe style
    ''' </summary>
    ''' <param name="sStyleName">
    ''' Specifies the name of the pipe style to be created.
    ''' </param>
    ''' <remarks>
    ''' If a pipe style with the name sStyleName does not exist, create it. 
    ''' If it does exist, edit it using new settings.  
    ''' </remarks>
    Public Function CreatePipeStyle(ByVal sStyleName As String) As Boolean
        Dim oPipeStyleId As ObjectId
        Dim oPipeStyle As PipeStyle
        Dim trans As Transaction = m_tm.StartTransaction()

        Try
            oPipeStyleId = m_oDocument.Styles.PipeStyles.Add(sStyleName)
        Catch
            Try
                oPipeStyleId = m_oDocument.Styles.PipeStyles.Item(sStyleName)
            Catch
                'MsgBox("@PipeSample: Could not create or use a pipe style with the name:" & sStyleName)
                Return False
                Exit Function
            End Try
        End Try

        Try
            oPipeStyle = trans.GetObject(oPipeStyleId, OpenMode.ForWrite)
        Catch ex As Exception
            'MsgBox("@PipeSample: " + ex.Message)
            Return False
            Exit Function
        End Try

        ' Set the display size of the pipes in plan view.  We will
        ' use absolute drawing units for the inside, outside, and
        ' ends of each pipe.
        ' enter a value greater than or equal to 0.000mm and less than or equal to 1000.000mm
        oPipeStyle.PlanOption.InnerDiameter = 0.0021
        oPipeStyle.PlanOption.OuterDiameter = 0.0024
        ' Indicate that we will use our own measurements for the inside
        ' and outside of the pipe, and not base drawing on the actual
        ' type of pipe.
        oPipeStyle.PlanOption.WallSizeType = PipeWallSizeType.UserDefinedWallSize
        ' Indicate what kind of custom sizing to use.
        oPipeStyle.PlanOption.WallSizeOptions = PipeUserDefinedType.UseDrawingScale
        oPipeStyle.PlanOption.EndLineSize = 0.0021
        ' Indicate that we will use our own measurements for the end 
        ' line of the pipe, and not base drawing on the actual type
        ' of pipe.
        oPipeStyle.PlanOption.EndSizeType = PipeEndSizeType.UserDefinedEndSize
        ' Indicate what kind of custom sizing to use.
        oPipeStyle.PlanOption.EndSizeOptions = PipeUserDefinedType.UseDrawingScale
        '
        ' Modify the colors of pipes using this style, as shown 
        ' in plan view.
        oPipeStyle.GetDisplayStylePlan(PipeDisplayStylePlanType.OutsideWalls).Color = Color.FromRgb(255, 191, 0)  ' orange, ColorIndex = 40
        oPipeStyle.GetDisplayStylePlan(PipeDisplayStylePlanType.InsideWalls).Color = Color.FromRgb(191, 0, 255) ' violet, ColorIndex = 200
        oPipeStyle.GetDisplayStylePlan(PipeDisplayStylePlanType.EndLine).Color = Color.FromRgb(191, 0, 255) ' violet, ColorIndex = 200
        '
        ' Set the hatch style for pipes using this style, as shown 
        ' in plan view.
        oPipeStyle.GetHatchStylePlan().Pattern = "DOTS"
        oPipeStyle.GetHatchStylePlan().HatchType = Autodesk.Civil.DatabaseServices.Styles.HatchType.PreDefined
        oPipeStyle.GetHatchStylePlan().UseAngleOfObject = False
        oPipeStyle.GetHatchStylePlan().ScaleFactor = 9.0#
        oPipeStyle.GetDisplayStylePlan(PipeDisplayStylePlanType.Hatch).Color = Color.FromRgb(0, 255, 191) ' turquose, ColorIndex = 120
        oPipeStyle.GetDisplayStylePlan(PipeDisplayStylePlanType.Hatch).Visible = True
        oPipeStyle.PlanOption.HatchOptions = PipeHatchType.HatchToInnerWalls

        trans.Commit()
        m_ed.WriteMessage("@PipeSample: Create PipeStyle Successfully!" + Convert.ToChar(10))
        Return True
    End Function

    ''' <summary>
    ''' Create a structure style
    ''' </summary>
    ''' <param name="sStyleName">
    ''' Specifies the name of the structure style to be created.
    ''' </param>
    ''' <remarks>
    ''' If a structure style with the name sStyleName does not exist, create
    ''' it. If it does exist, edit it using new settings. 
    ''' </remarks>
    Public Function CreateStructureStyle(ByVal sStyleName As String) As Boolean
        Dim oStructureStyle As StructureStyle
        Dim oStructureStyleId As ObjectId
        Dim trans As Transaction = m_tm.StartTransaction()

        Try
            oStructureStyleId = m_oDocument.Styles.StructureStyles.Add(sStyleName)
        Catch
            Try
                oStructureStyleId = m_oDocument.Styles.StructureStyles.Item(sStyleName)
            Catch
                'MsgBox("@PipeSample: Could not create or use a structure style with the name:" & sStyleName)
                Return False
                Exit Function
            End Try
        End Try

        Try
            oStructureStyle = trans.GetObject(oStructureStyleId, OpenMode.ForWrite)
        Catch ex As Exception
            'MsgBox("@PipeSample: " + ex.Message)
            Return False
            Exit Function
        End Try
        '
        ' Set the display style of the structure in plan view. 
        oStructureStyle.GetDisplayStylePlan(StructureDisplayStylePlanType.Structure).Color = Color.FromRgb(255, 191, 0) ' orange
        oStructureStyle.GetDisplayStylePlan(StructureDisplayStylePlanType.Structure).Visible = True
        oStructureStyle.PlanOption.MaskConnectedObjects = False
        oStructureStyle.PlanOption.SizeType = StructureSizeOptionsType.UseDrawingScale
        oStructureStyle.PlanOption.Size = 0.0035
        oStructureStyle.GetDisplayStyleSection(StructureDisplayStylePlanType.Structure).Visible = False
        oStructureStyle.GetDisplayStyleSection(StructureDisplayStylePlanType.StructureHatch).Visible = False
        oStructureStyle.GetDisplayStylePlan(StructureDisplayStylePlanType.StructureHatch).Visible = False
        oStructureStyle.GetDisplayStyleProfile(StructureDisplayStylePlanType.Structure).Visible = False
        oStructureStyle.GetDisplayStyleProfile(StructureDisplayStylePlanType.StructureHatch).Visible = False

        trans.Commit()
        m_ed.WriteMessage("@PipeSample: Create StructureStyle Successfully!" + Convert.ToChar(10))
        Return True
    End Function

    ''' <summary>
    ''' Create a interferences style
    ''' </summary>
    ''' <param name="sStyleName">
    ''' Specifies the name of the interferences style to be created.
    ''' </param>
    ''' <remarks>
    ''' Create a style for the display of interferences found
    ''' during an interference check of the pipe networks.
    ''' </remarks>
    Public Function CreateInterferenceStyle(ByVal sStyleName As String) As Boolean
        Dim oInterferenceStyle As InterferenceStyle
        Dim oInterferenceStyleId As ObjectId
        Dim trans As Transaction = m_tm.StartTransaction()

        Try
            oInterferenceStyleId = m_oDocument.Styles.InterferenceStyles.Add(sStyleName)
        Catch
            Try
                oInterferenceStyleId = m_oDocument.Styles.InterferenceStyles.Item(sStyleName)
            Catch
                'MsgBox("@PipeSample: Could not create or use an interference style with the name:" & sStyleName)
                Return False
                Exit Function
            End Try
        End Try

        Try
            oInterferenceStyle = trans.GetObject(oInterferenceStyleId, OpenMode.ForWrite)
        Catch ex As Exception
            'MsgBox("@PipeSample: " + ex.Message)
            Return False
            Exit Function
        End Try

        ' Draw a 3D red sphere which just circumscribes the 
        ' region of intersection.
        oInterferenceStyle.ModelOptions = InterferenceModelType.Sphere
        oInterferenceStyle.GetDisplayStyleModel(InterferenceDisplayStyleType.Solid).Color = Color.FromRgb(255, 0, 0) ' red, ColorIndex = 10
        oInterferenceStyle.GetDisplayStyleModel(InterferenceDisplayStyleType.Solid).Visible = True
        oInterferenceStyle.ModelSizeType = InterferenceModelSizeType.SolidExtents
        oInterferenceStyle.GetDisplayStylePlan(InterferenceDisplayStyleType.Symbol).Visible = False

        trans.Commit()
        m_ed.WriteMessage("@PipeSample: Create InterferenceStyle Successfully!" + Convert.ToChar(10))
        Return True
    End Function

#End Region

    ''' <summary>
    ''' Create a parts list
    ''' </summary>
    ''' <param name="sPartsListName">
    ''' Specifies the name of the parts list to be created.
    ''' </param>
    ''' <remarks>
    ''' If parts list with sPartsListName does not exist,create it. 
    ''' If it does exist, get it. And then in the parts list, add some part 
    ''' families, in each part family add part size, and edit a part size
    ''' The description of part family between Metric mode and and Imperial mode is different.
    ''' </remarks>
    Public Function CreatePartsList(ByVal sPartsListName As String) As Boolean
        Dim oPartsList As PartsList
        Dim oPartsListId As ObjectId
        Dim oPartsListCollection As PartsListCollection
        Dim oPartFamily As PartFamily
        Dim oPartFamilyId As ObjectId
        Dim oPartSize As PartSize
        Dim oPartSizeId As ObjectId
        Dim oPipeStyleId As ObjectId
        Dim opfPipeId As ObjectId
        Dim opfPipe As PartFamily
        Dim osfrPipe As SizeFilterRecord
        Dim opfStructureId As ObjectId
        Dim opfStructure As PartFamily
        Dim osfrStructure As SizeFilterRecord
        Dim trans As Transaction = m_tm.StartTransaction()

        oPartsListCollection = m_oDocument.Styles.PartsListSet
        Try
            oPartsListId = oPartsListCollection.Add(sPartsListName)
        Catch
            Try
                oPartsListId = oPartsListCollection.Item(sPartsListName)
                oPartsList = trans.GetObject(oPartsListId, OpenMode.ForWrite)
                m_ed.WriteMessage("@PipeSample: Create PartsList Successfully!" + Convert.ToChar(10))
                Return True
                Exit Function
            Catch
                'MsgBox("@PipeSample: Could not create or use an interference style with the name:" & sPartsListName)
                Return False
                Exit Function
            End Try
        End Try
        oPartsList = trans.GetObject(oPartsListId, OpenMode.ForWrite)

        ' Add PartFamily
        Try
            oPartsList.AddPartFamilyByDescription(DomainType.Pipe, "Concrete Pipe")
            oPartsList.AddPartFamilyByDescription(DomainType.Pipe, "PVC Pipe")
            oPartsList.AddPartFamilyByDescription(DomainType.Pipe, "HDPE Pipe")
            oPartsList.AddPartFamilyByDescription(DomainType.Structure, "CMP Rectangular End Section")
        Catch ex As ArgumentException
            'MsgBox("@PipeSample: " + ex.Message + Convert.ToChar(10) + "@PipeSample: OK, I know you open Civil3D in Metric mode!")
            m_sMode = METRIC_MODE 'open Civil3D in Metric mode
            oPartsList.AddPartFamilyByDescription(DomainType.Pipe, "Concrete Pipe SI")
            oPartsList.AddPartFamilyByDescription(DomainType.Pipe, "PVC Pipe SI")
            oPartsList.AddPartFamilyByDescription(DomainType.Pipe, "HDPE Pipe SI")
            oPartsList.AddPartFamilyByDescription(DomainType.Structure, "CMP Rectangular End Section SI")
        End Try

        ' Add PartSize
        If m_sMode = IMPERIAL_MODE Then
            opfPipeId = oPartsList("Concrete Pipe")
        ElseIf m_sMode = METRIC_MODE Then
            opfPipeId = oPartsList("Concrete Pipe SI")
        End If
        opfPipe = trans.GetObject(opfPipeId, OpenMode.ForWrite)
        osfrPipe = New SizeFilterRecord(opfPipe)
        Try
            opfPipe.AddPartSize(osfrPipe)
        Catch
        End Try

        If m_sMode = IMPERIAL_MODE Then
            opfStructureId = oPartsList("CMP Rectangular End Section")
        ElseIf m_sMode = METRIC_MODE Then
            opfStructureId = oPartsList("CMP Rectangular End Section SI")
        End If
        opfStructure = trans.GetObject(opfStructureId, OpenMode.ForWrite)
        osfrStructure = New SizeFilterRecord(opfStructure)
        Try
            opfStructure.AddPartSize(osfrStructure)
        Catch
        End Try

        ' Edit PartSize
        If m_sMode = IMPERIAL_MODE Then
            oPartFamilyId = oPartsList("CMP Rectangular End Section")
        ElseIf m_sMode = METRIC_MODE Then
            oPartFamilyId = oPartsList("CMP Rectangular End Section SI")
        End If
        If (oPartFamilyId = ObjectId.Null) Then
            'MsgBox("@PipeSample: Couldn't get PartFamily!")
            Return False
            Exit Function
        ElseIf (oPartFamilyId <> ObjectId.Null) Then
            oPartFamily = trans.GetObject(oPartFamilyId, OpenMode.ForWrite)
            Try
                oPartSizeId = oPartFamily(0)
            Catch
            End Try
            If (oPartSizeId = ObjectId.Null) Then
                'MsgBox("@PipeSample: Couldn't get PartSize!" + Convert.ToChar(10))
                Return False
                Exit Function
            ElseIf (oPartSizeId <> ObjectId.Null) Then
                oPartSize = trans.GetObject(oPartSizeId, OpenMode.ForWrite)
                oPipeStyleId = m_oDocument.Styles.StructureStyles.Item(STRUCTURE_STYLE_NAME)
                If (oPipeStyleId = ObjectId.Null) Then
                    oPipeStyleId = m_oDocument.Styles.StructureStyles.Add(STRUCTURE_STYLE_NAME)
                End If
                oPartSize.PartStyleId = oPipeStyleId
            End If
        End If

        trans.Commit()
        m_ed.WriteMessage("@PipeSample: Create PartsList Successfully!" + Convert.ToChar(10))
        Return True
    End Function

    ''' <summary>
    ''' Create a pipe network
    ''' </summary>
    ''' <param name="sNetworkName">
    ''' Specifies the name of the pipe network to be created.
    ''' </param>
    ''' <remarks>
    ''' Add pipes and Structures in this pipe network
    ''' </remarks>
    Public Function CreatePipeNetwork(ByVal sNetworkName As String) As Boolean
        Dim trans As Transaction = m_tm.StartTransaction()
        Dim oPipeNetworkIds As ObjectIdCollection
        Dim oNetworkId As ObjectId
        Dim oNetwork As Network

        oNetworkId = Network.Create(m_oDocument, sNetworkName)
        ' Get the network
        Try
            oNetwork = trans.GetObject(oNetworkId, OpenMode.ForWrite)
        Catch
            Return False
            Exit Function
        End Try
        '
        ' Add pipes and Structures
        ' Get the Networks collections
        oPipeNetworkIds = m_oDocument.GetPipeNetworkIds()
        If (oPipeNetworkIds Is Nothing) Then
            'MsgBox("@PipeSample: There is no PipeNetwork Collection." + Convert.ToChar(10))
            Return False
            Exit Function
        End If
        Dim oPartsListId As ObjectId = m_oDocument.Styles.PartsListSet(PARTS_LIST_NAME)
        Dim oPartsList As PartsList = trans.GetObject(oPartsListId, OpenMode.ForWrite)
        ' Add a line pipe between start point and end point
        Dim oidPipe As ObjectId
        If m_sMode = METRIC_MODE Then
            oidPipe = oPartsList("Concrete Pipe SI")
        ElseIf m_sMode = IMPERIAL_MODE Then
            oidPipe = oPartsList("Concrete Pipe")
        End If
        Dim opfPipe As PartFamily = trans.GetObject(oidPipe, OpenMode.ForWrite)
        Dim psizePipe As ObjectId = opfPipe(0)
        Dim startPoint As Point3d = New Point3d(30, 9, 0)
        Dim endPoint As Point3d = New Point3d(30, 3, 0)
        Dim line As LineSegment3d = New LineSegment3d(startPoint, endPoint)
        Dim oidNewPipe As ObjectId = ObjectId.Null
        oNetwork.AddLinePipe(oidPipe, psizePipe, line, oidNewPipe, True)
        ' Add two structures on start point and end point respectively
        Dim oidStructure As ObjectId
        If m_sMode = METRIC_MODE Then
            oidStructure = oPartsList("CMP Rectangular End Section SI")
        ElseIf m_sMode = IMPERIAL_MODE Then
            oidStructure = oPartsList("CMP Rectangular End Section")
        End If
        Dim opfStructure As PartFamily = trans.GetObject(oidStructure, OpenMode.ForWrite)
        Dim psizeStructure As ObjectId = opfStructure(0)
        Dim oidNewStructure As ObjectId = ObjectId.Null
        oNetwork.AddStructure(oidStructure, psizeStructure, startPoint, 0, oidNewStructure, True)
        oNetwork.AddStructure(oidStructure, psizeStructure, endPoint, 0, oidNewStructure, True)

        trans.Commit()
        m_ed.WriteMessage("@PipeSample: Create PipeNetwork Successfully!" + Convert.ToChar(10))
        ''' comment out the msg box so this command can be run on Forge Design Automation
        ''' MsgBox("Please zoom to the network with the name of " + sNetworkName) 
        m_bIsCreated = True
        Return True
    End Function

    ''' <summary>
    ''' Break the pipe which need to be broken
    ''' </summary>
    Public Function BreakPipe() As Boolean
        Dim trans As Transaction = m_tm.StartTransaction()
        Dim oPipeNetworkIds As ObjectIdCollection
        Dim oNetworkId As ObjectId
        Dim oNetwork As Network

        ' Get the network
        oPipeNetworkIds = m_oDocument.GetPipeNetworkIds()
        If (oPipeNetworkIds Is Nothing) Then
            'MsgBox("@PipeSample: There is no PipeNetwork Collection." + Convert.ToChar(10))
            Return False
            Exit Function
        End If

        oNetworkId = oPipeNetworkIds(0)
        Try
            oNetwork = trans.GetObject(oNetworkId, OpenMode.ForWrite)
        Catch ex As Exception
            'MsgBox("@PipeSample: " + ex.Message)
            Return False
            Exit Function
        End Try
        '
        ' Break the pipe
        Dim oPipeIds As ObjectIdCollection = oNetwork.GetPipeIds()
        ' Get the pipe which needs to be broken
        Dim oPipeToBreakId As ObjectId = oPipeIds(0)
        ' Break point should be in the pipe
        Dim breakPoint As Point3d = New Point3d(30, 6, 0)
        ' Add a structure on the break point
        Dim oPartsListId As ObjectId = m_oDocument.Styles.PartsListSet(PARTS_LIST_NAME)
        Dim oPartsList As PartsList = trans.GetObject(oPartsListId, OpenMode.ForWrite)
        Dim oStructureIds As ObjectIdCollection = oNetwork.GetStructureIds()
        Dim oStructureId As ObjectId = oStructureIds(0)
        Dim newid As ObjectId = ObjectId.Null
        oNetwork.BreakPipe(oPipeToBreakId, breakPoint, oStructureId, newid)
        ' Because the structure on the start point of the network has
        ' been moved, add another one
        Dim oidStructure As ObjectId
        If m_sMode = METRIC_MODE Then
            oidStructure = oPartsList("CMP Rectangular End Section SI")
        ElseIf m_sMode = IMPERIAL_MODE Then
            oidStructure = oPartsList("CMP Rectangular End Section")
        End If
        Dim opfStructure As PartFamily = trans.GetObject(oidStructure, OpenMode.ForWrite)
        Dim psizeStructure As ObjectId = opfStructure(0)
        Dim startPoint As Point3d = New Point3d(30, 9, 0)
        Dim oidNewStructure As ObjectId = ObjectId.Null
        oNetwork.AddStructure(oidStructure, psizeStructure, startPoint, 0, oidNewStructure, True)

        trans.Commit()
        m_ed.WriteMessage("@PipeSample: Break PipeNetwork Successfully!" + Convert.ToChar(10))
        m_bIsBroke = True
        Return True
    End Function

    ''' <summary>
    ''' Print the parts list collection
    ''' </summary>
    ''' <remarks>
    ''' Print out the hierarchy of part types available in this
    ''' document, separated into pipe and structure domains.
    ''' </remarks>
    Public Function PrintPartsList() As Boolean
        Dim trans As Transaction = m_tm.StartTransaction()
        Dim oPartListCollection As PartsListCollection = m_oDocument.Styles.PartsListSet
        m_ed.WriteMessage("@PipeSample: PrintPartsList Start" + Convert.ToChar(10) + "======== Number of parts lists in document: " + oPartListCollection.Count.ToString() + " ========" + Convert.ToChar(10))

        For Each objId As ObjectId In oPartListCollection
            Dim oPartsList As PartsList = trans.GetObject(objId, OpenMode.ForRead)
            m_ed.WriteMessage(Convert.ToChar(10) + "----------------" + Convert.ToChar(10) + "PARTS LIST: " + oPartsList.Name + Convert.ToChar(10) + "----------------" + Convert.ToChar(10))
            '
            ' From the part list, looking at only those part families
            ' that are pipes, print all the individual parts.
            Dim pipeFamilyCollection As ObjectIdCollection = oPartsList.GetPartFamilyIdsByDomain(DomainType.Pipe)
            m_ed.WriteMessage(Convert.ToChar(10) + "  =====" + Convert.ToChar(10) + "  Pipes" + Convert.ToChar(10) + "  =====" + Convert.ToChar(10))
            For Each objIdPfa As ObjectId In pipeFamilyCollection
                Dim oPartFamily As PartFamily = trans.GetObject(objIdPfa, OpenMode.ForRead)
                m_ed.WriteMessage("    Family: " + oPartFamily.Name + Convert.ToChar(10))
                'Go through each part in this family
                Try
                    Dim oSizeFilterRecord As SizeFilterRecord = New SizeFilterRecord(oPartFamily)
                    Dim SweptShape As SizeFilterField = oSizeFilterRecord.GetParamByContextAndIndex(PartContextType.SweptShape, 0)
                    Dim MinCurveRadius As SizeFilterField = oSizeFilterRecord.GetParamByContextAndIndex(PartContextType.MinCurveRadius, 0)
                    'SizeFilterField StructPipeWallThickness
                    Dim FlowAnalysisManning As SizeFilterField = oSizeFilterRecord.GetParamByContextAndIndex(PartContextType.FlowAnalysisManning, 0)
                    Dim m_Material As SizeFilterField = oSizeFilterRecord.GetParamByContextAndIndex(PartContextType.Material, 0)
                    Dim PipeInnerDiameter As SizeFilterField = oSizeFilterRecord.GetParamByContextAndIndex(PartContextType.PipeInnerDiameter, 0)
                    m_ed.WriteMessage("    Swept Shape: " + SweptShape.Name + ", Min Curve Radius: " + MinCurveRadius.Name + ", Flow Analysis Manning: " + FlowAnalysisManning.Name + Convert.ToChar(10))
                Catch ex As ArgumentException
                    'MsgBox("@PipeSample: " + ex.Message)
                End Try
            Next
            If pipeFamilyCollection.Count = 0 Then
                m_ed.WriteMessage("    ***There is no Pipe Family***" + Convert.ToChar(10))
            End If
            Dim structureFamilyCollection As ObjectIdCollection = oPartsList.GetPartFamilyIdsByDomain(DomainType.Structure)
            m_ed.WriteMessage(Convert.ToChar(10) + "  =====" + Convert.ToChar(10) + "  Structure" + Convert.ToChar(10) + "  =====" + Convert.ToChar(10))
            For Each objIdPfa As ObjectId In structureFamilyCollection
                Dim oPartFamily As PartFamily = trans.GetObject(objIdPfa, OpenMode.ForRead)
                m_ed.WriteMessage("    Family: " + oPartFamily.Name + Convert.ToChar(10))
            Next
            If structureFamilyCollection.Count = 0 Then
                m_ed.WriteMessage("    ***There is no Structure Family***" + Convert.ToChar(10))
            End If
        Next
        m_ed.WriteMessage("======== Number of parts lists in document: " + oPartListCollection.Count.ToString() + " ========" + Convert.ToChar(10) + "@PipeSample: PrintPartsList End" + Convert.ToChar(10))

        trans.Commit()
        Return True
    End Function

    ''' <summary>
    ''' Print out all the objects of a network, separated into pipe 
    ''' and structure domains.
    ''' </summary>
    Public Function PrintObjectsOfNetwork() As Boolean
        Dim trans As Transaction = m_tm.StartTransaction()
        Dim oPipeNetworkIds As ObjectIdCollection
        Dim oNetworkId As ObjectId
        Dim oNetwork As Network
        ' Get the specified network
        oPipeNetworkIds = m_oDocument.GetPipeNetworkIds()
        If (oPipeNetworkIds Is Nothing) Then
            'MsgBox("@PipeSample: There is no PipeNetwork Collection." + Convert.ToChar(10))
            Return False
            Exit Function
        End If
        oNetworkId = oPipeNetworkIds(0)
        Try
            oNetwork = trans.GetObject(oNetworkId, OpenMode.ForWrite)
        Catch ex As Exception
            'MsgBox("@PipeSample: " + ex.Message)
            PrintObjectsOfNetwork = False
            Exit Function
        End Try
        m_ed.WriteMessage("@PipeSample: PrintObjects Start" + Convert.ToChar(10) + "======== Objects in " + oNetwork.Name + " ========" + Convert.ToChar(10))
        'Print out all pipes of the network
        Dim oPipeIds As ObjectIdCollection = oNetwork.GetPipeIds()
        m_ed.WriteMessage("  =====" + Convert.ToChar(10) + "  Pipe.Count = " + oPipeIds.Count.ToString() + Convert.ToChar(10) + "  =====" + Convert.ToChar(10))
        For Each oid As ObjectId In oPipeIds
            Dim oPipe As Pipe = trans.GetObject(oid, OpenMode.ForRead)
            m_ed.WriteMessage("    " + oPipe.Name + Convert.ToChar(10))
        Next
        'Print out all structures of the network
        Dim oStructureIds As ObjectIdCollection = oNetwork.GetStructureIds()
        m_ed.WriteMessage("  =====" + Convert.ToChar(10) + "  Structure.Count = " + oStructureIds.Count.ToString() + Convert.ToChar(10) + "  =====" + Convert.ToChar(10))
        For Each oid As ObjectId In oStructureIds
            Dim oStructure As Autodesk.Civil.DatabaseServices.Structure = trans.GetObject(oid, OpenMode.ForRead)
            m_ed.WriteMessage("    " + oStructure.Name + Convert.ToChar(10))
        Next
        m_ed.WriteMessage("======== Objects in " + oNetwork.Name + " ========" + Convert.ToChar(10) + "@PipeSample: PrintObjects End" + Convert.ToChar(10))
        Return True
    End Function

End Class