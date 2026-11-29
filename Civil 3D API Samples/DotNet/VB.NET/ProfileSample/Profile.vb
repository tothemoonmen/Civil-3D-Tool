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

Imports Autodesk.AutoCAD.Runtime
Imports Autodesk.AutoCAD.Colors
Imports Autodesk.AutoCAD.Geometry
Imports Autodesk.AutoCAD.EditorInput
Imports Autodesk.AutoCAD.ApplicationServices
Imports Autodesk.AutoCAD.DatabaseServices
Imports Autodesk.Civil.ApplicationServices
Imports Autodesk.Civil.DatabaseServices.Styles
Imports Autodesk.Civil.DatabaseServices

<Assembly: CommandClass(GetType(ProfileSample))> 
<Assembly: ExtensionApplication(GetType(ProfileSample))> 

Public Class ProfileSample
    Implements Autodesk.AutoCAD.Runtime.IExtensionApplication

    Public Const ALIGNMENT_NAME As String = "Alignment01"
    Public Const ALIGNMENT_STYLE As String = "Basic"
    Public Const ALIGNMENT_LABELSET As String = "All Labels"
    Public Const PROFILE_NAME As String = "Sample profile01"
    Public Const PROFILE_STYLE_NAME As String = "Sample profile style 01"
    Public Const PROFILE_LabelSET_NAME As String = "Standard"
    Public Const PROFILE_VIEW_NAME As String = "Sample profile view 01"
    Public Const PROFILE_VIEW_STYLE_NAME As String = "Sample profile view style 01"
    Public Const PROFILEVIEW_BANDSET_STYLE_NAME As String = "Sample band set style 01"
    Public Const PROFILEVIEW_PROFILE_BAND_STYLE_NAME As String = "Profile Data band style 01"

    Public m_DocManager As DocumentCollection = Application.DocumentManager
    Public m_MdiActiveDoc As Document = m_DocManager.MdiActiveDocument
    Public m_Editor As Editor = m_MdiActiveDoc.Editor
    Public m_CivilDoc As CivilDocument = Autodesk.Civil.ApplicationServices.CivilApplication.ActiveDocument()
    Public m_TransactionManager As Autodesk.AutoCAD.DatabaseServices.TransactionManager = m_MdiActiveDoc.Database.TransactionManager
    Public m_SampleAlignment As Alignment

    Sub Initialize() Implements Autodesk.AutoCAD.Runtime.IExtensionApplication.Initialize

    End Sub

    Sub Terminate() Implements Autodesk.AutoCAD.Runtime.IExtensionApplication.Terminate

    End Sub

    ''' <summary>
    ''' This sample demostrates how to create an existing ground profile and profile view
    ''' </summary>
    <CommandMethod("PerformProfileDemo")> _
Public Sub ProfileDemostration()
        Dim oTransaction As Autodesk.AutoCAD.DatabaseServices.Transaction = m_TransactionManager.StartTransaction()

        Try
            'Create a sample Alignment
            If (CreateAlignment() = False) Then
                m_Editor.WriteMessage("Sample Alignment  exists!" + Convert.ToChar(10))
            End If

            'create profile style
            If (CreateProfileStyle() = False) Then
                m_Editor.WriteMessage("Sample profile style  exists!" + Convert.ToChar(10))
            End If

            'If the Profile LabelSet style does not exist, create a new one
            Dim id As ObjectId = ObjectId.Null
            Try
                id = m_CivilDoc.Styles.LabelSetStyles.ProfileLabelSetStyles(PROFILE_LabelSET_NAME)
            Catch ex As SystemException
                'ObjectId not found
                m_CivilDoc.Styles.LabelSetStyles.ProfileLabelSetStyles.Add(PROFILE_LabelSET_NAME)
            End Try


            ' Then create profile for this alignment
            Dim newProId As ObjectId = Profile.CreateByLayout(PROFILE_NAME, m_CivilDoc, ALIGNMENT_NAME, "0", PROFILE_STYLE_NAME, PROFILE_LabelSET_NAME)
            Dim oProfile As Profile = oTransaction.GetObject(newProId, OpenMode.ForWrite)

            Dim dPoint1 As Point2d = New Point2d(m_SampleAlignment.StartingStation, -40)
            Dim dPoint2 As Point2d = New Point2d(785, -70)

            Dim oProfileTangent1 As ProfileTangent = oProfile.Entities.AddFixedTangent(dPoint1, dPoint2)

            Dim dPoint3 As Point2d = New Point2d(1508.2, -60)
            Dim dPoint4 As Point2d = New Point2d(m_SampleAlignment.EndingStation, -4.0)

            Dim oProfileTangent2 As ProfileTangent = oProfile.Entities.AddFixedTangent(dPoint3, dPoint4)

            ''' <sample id="ProfileEntityCollection:AddFreeSymmetricParabolaByLength">
            Dim dCrestLen As Double
            dCrestLen = 900.1
            oProfile.Entities.AddFreeSymmetricParabolaByLength(oProfileTangent1.EntityId, oProfileTangent2.EntityId, VerticalCurveType.Sag, dCrestLen, True)
            ''' </sample>

            ''' <sample id="Profile:PVIs">
            ' Print out all the PVIs counts
            m_Editor.WriteMessage("Sample Profile created, PVI count: " + oProfile.PVIs.Count.ToString + Convert.ToChar(10))
            Dim oPVI As ProfilePVI
            ' Add another PVI 
            oPVI = oProfile.PVIs.AddPVI(607.4, -64.3)
            m_Editor.WriteMessage("New PVI count: " + oProfile.PVIs.Count.ToString + Convert.ToChar(10))
            ''' </sample>

            ' Create profile view of this alignment
            If (CreateProfileView() = False) Then
                m_Editor.WriteMessage("Sample ProfileView exists!" + Convert.ToChar(10))
            End If

            oTransaction.Commit()
            m_Editor.WriteMessage("Sample PerformProfileDemo Succeed!" + Convert.ToChar(10))

        Catch e As SystemException
            m_Editor.WriteMessage("Sample PerformProfileDemo Failed!" + Convert.ToChar(10))
            If oTransaction IsNot Nothing Then oTransaction.Abort()
        Finally
            If oTransaction IsNot Nothing Then oTransaction.Dispose()
        End Try

    End Sub

    ''' <summary>
    ''' Create a simple alignment using layout methods.
    ''' </summary>
    Public Function CreateAlignment() As Boolean
        Dim oTransaction As Transaction = m_TransactionManager.TopTransaction

        'Create the alignment only if it has not already been created
        Dim id As ObjectId = ObjectId.Null
        Try
            id = m_CivilDoc.GetSitelessAlignmentId(ALIGNMENT_NAME)
        Catch ex As SystemException
            'ObjectId not found
        End Try

        If Not (id = ObjectId.Null) Then
            m_SampleAlignment = oTransaction.GetObject(id, OpenMode.ForWrite)
            Return False
        End If

        'If the Alignment style does not exist, create a new one
        Try
            id = m_CivilDoc.Styles.AlignmentStyles(ALIGNMENT_STYLE)
        Catch ex As SystemException
            'ObjectId not found
            m_CivilDoc.Styles.AlignmentStyles.Add(ALIGNMENT_STYLE)
        End Try

        'If the Alignment LabelSet style does not exist, create a new one
        Try
            id = m_CivilDoc.Styles.LabelSetStyles.AlignmentLabelSetStyles(ALIGNMENT_LABELSET)
        Catch ex As SystemException
            'ObjectId not found
            m_CivilDoc.Styles.LabelSetStyles.AlignmentLabelSetStyles.Add(ALIGNMENT_LABELSET)
        End Try


        'Add an empty alignment
        Dim alignmentId As ObjectId = Alignment.Create(m_CivilDoc, ALIGNMENT_NAME, "", "0", ALIGNMENT_STYLE, ALIGNMENT_LABELSET)
        m_SampleAlignment = oTransaction.GetObject(alignmentId, OpenMode.ForWrite)

        'Add layout entities to the currently empty alignment.
        'The alignment will consist of a tangent and a curve.
        Dim dPoint1 As Point3d = New Point3d(3932.4, 3384.2, 0)
        Dim dPoint2 As Point3d = New Point3d(4600.2, 4150.9, 0)
        Dim dRadius As Double = 751.8#
        Dim dLength As Double = 899.9#

        Dim arc As AlignmentArc = m_SampleAlignment.Entities.AddFixedCurve(dPoint1, dPoint2, dRadius, True)
        Dim arcid As Integer = m_SampleAlignment.Entities.FirstEntity()

        Dim tangent As AlignmentLine = m_SampleAlignment.Entities.AddFloatingLine(arcid, dLength)
        m_Editor.WriteMessage("Sample Alignment Created!" + Convert.ToChar(10))

        Return True
    End Function

    ''' <summary>
    ''' Create a sample profile style for the profile.
    ''' </summary>
    ''' <sample id="StylesRoot:ProfileStyles>
    Public Function CreateProfileStyle() As Boolean
        Dim oTransaction As Transaction = m_TransactionManager.TopTransaction

        Dim oProfileStyleCol As ProfileStyleCollection = m_CivilDoc.Styles.ProfileStyles()
        Dim id As ObjectId = ObjectId.Null
        Dim oProfileStyle As ProfileStyle = Nothing

        'Check whether a profile style with our name exists
        'if it does, we use the old one
        Try
            id = oProfileStyleCol(PROFILE_STYLE_NAME)
        Catch ex As SystemException
            'ObjectId not found
        End Try

        If Not (id = ObjectId.Null) Then
            Return False
        End If

        ' Create a new style and add it to the drawing's collection of profile styles.
        id = oProfileStyleCol.Add(PROFILE_STYLE_NAME)
        oProfileStyle = oTransaction.GetObject(id, OpenMode.ForWrite)

        ' Now set the style.
        Dim displayStyle As DisplayStyle = oProfileStyle.GetDisplayStyleProfile(ProfileDisplayStyleProfileType.Arrow)
        Dim color As Color = color.FromColorIndex(ColorMethod.ByColor, 140) ' orange
        displayStyle.Color = color
        displayStyle.LinetypeScale = 200
        displayStyle.Visible = True

        displayStyle = oProfileStyle.GetDisplayStyleProfile(ProfileDisplayStyleProfileType.AsymmetricalParabola)
        color = color.FromColorIndex(ColorMethod.ByColor, 140) ' slate
        displayStyle.Color = color

        displayStyle = oProfileStyle.GetDisplayStyleProfile(ProfileDisplayStyleProfileType.Curve)
        color = color.FromColorIndex(ColorMethod.ByColor, 190) ' purple
        displayStyle.Color = color

        displayStyle = oProfileStyle.GetDisplayStyleProfile(ProfileDisplayStyleProfileType.Line)
        color = color.FromColorIndex(ColorMethod.ByColor, 210) ' pink
        displayStyle.Color = color

        displayStyle = oProfileStyle.GetDisplayStyleProfile(ProfileDisplayStyleProfileType.LineExtension)
        color = color.FromColorIndex(ColorMethod.ByColor, 50) ' yellow
        displayStyle.Color = color

        displayStyle = oProfileStyle.GetDisplayStyleProfile(ProfileDisplayStyleProfileType.ParabolicCurveExtension)
        color = color.FromColorIndex(ColorMethod.ByColor, 130) ' light blue
        displayStyle.Color = color

        displayStyle = oProfileStyle.GetDisplayStyleProfile(ProfileDisplayStyleProfileType.SymmetricalParabola)
        color = color.FromColorIndex(ColorMethod.ByColor, 110) ' turq
        displayStyle.Color = color

        m_Editor.WriteMessage("Sample Profile Style Created!" + Convert.ToChar(10))
        Return True
    End Function
    ''' </sample>

    ''' <summary>
    ''' Display a graphical representation of the profile we have
    ''' created for the sample Alignment.
    ''' </summary>
    ''' <sample id="ProfileView:Create@String@String@String@Point3d">
    Public Function CreateProfileView() As Boolean
        Dim oTransaction As Transaction = m_TransactionManager.TopTransaction

        ' Set the location to put our profile view.
        ' This is to the right of the surface
        ' and slightly higher than the surface.
        Dim position As Point3d = New Point3d(6500.0#, 4200.0#, 0.0#)

        ' Make a style for the profile view.
        If (CreateProfileViewStyle() = False) Then
            m_Editor.WriteMessage("Sample profile view style  exists!" + Convert.ToChar(10))
        End If

        ' Create a band style for the profile view.
        If (CreateBandStyleSet() = False) Then
            m_Editor.WriteMessage("Sample  profileView bandSet style  exists!" + Convert.ToChar(10))
        End If

        ' First check to see if a profile view with our name
        ' already exists.
        Dim oProfileViewIds As ObjectIdCollection = m_SampleAlignment.GetProfileViewIds()
        Dim id As ObjectId = ObjectId.Null
        Dim oProfileView As ProfileView = Nothing

        For Each id In oProfileViewIds
            oProfileView = oTransaction.GetObject(id, OpenMode.ForWrite)
            If (oProfileView.Name = PROFILE_VIEW_NAME) Then
                Exit For
            Else
                oProfileView = Nothing
            End If
        Next

        ' Create the profile view and add it to the alignment's
        ' collection of profile views.
        If oProfileView Is Nothing Then
            id = ProfileView.Create(m_CivilDoc, PROFILE_VIEW_NAME, PROFILEVIEW_BANDSET_STYLE_NAME, ALIGNMENT_NAME, position)
            oProfileView = oTransaction.GetObject(id, OpenMode.ForWrite)
        End If

        oProfileView.Description = "Profile view of alignment '" & m_SampleAlignment.Name & "'"
        oProfileView.StyleName = PROFILE_VIEW_STYLE_NAME

        m_Editor.WriteMessage("Sample Profile View Created!" + Convert.ToChar(10))

        Return True
    End Function
    ''' </sample>

    ''' <summary>
    ''' Create a style for the profile view.
    ''' This style will modify the top and bottom axes.
    ''' </summary>
    ''' <sample id="ProfileviewStyleCollection">
    Public Function CreateProfileViewStyle() As Boolean
        Dim oTransaction As Transaction = m_TransactionManager.TopTransaction

        Dim profileStyleCol As ProfileViewStyleCollection = m_CivilDoc.Styles.ProfileViewStyles()
        Dim id As ObjectId = ObjectId.Null
        Dim oProfileViewStyle As ProfileViewStyle = Nothing

        Try
            id = profileStyleCol(PROFILE_STYLE_NAME)
        Catch ex As SystemException
            'ObjectId not found
        End Try

        If Not (id = ObjectId.Null) Then
            Return False
        End If


        ' Create a new style and add it to the drawing's collection of profile styles.
        id = profileStyleCol.Add(PROFILE_VIEW_STYLE_NAME)
        oProfileViewStyle = oTransaction.GetObject(id, OpenMode.ForWrite)

        Dim axisStyle As AxisStyle = oProfileViewStyle.BottomAxis()
        axisStyle.MajorTickStyle.Size = 0.01
        ' Feet, in documents that use Imperial measures
        axisStyle.MajorTickStyle.Interval = 50
        axisStyle.TitleStyle.Text = "Stations"

        axisStyle = oProfileViewStyle.TopAxis()
        axisStyle.TitleStyle.Text = "Meters"

        m_Editor.WriteMessage("Sample Profile View Style Created!" + Convert.ToChar(10))
        m_Editor.WriteMessage(Convert.ToChar(10))
        Return True
    End Function
    ''' </sample>

    ''' <summary>
    ''' Create a band style set.  This is a set of styles that
    ''' control how the data bands are formatted.
    ''' </summary>
    Public Function CreateBandStyleSet() As Boolean
        Dim oTransaction As Transaction = m_TransactionManager.TopTransaction

        ''''''''''''''''''''''''''''''''''''''''''''''''
        ' First we check whether the style exists.
        ' If it does, we  use the old one.
        ' If not, we create a new one.
        Dim oPVBandSetStyle As ProfileViewBandSetStyle = Nothing
        Dim id As ObjectId = ObjectId.Null
        Dim oPVBandSetStyleCol As ProfileViewBandSetStyleCollection = m_CivilDoc.Styles.ProfileViewBandSetStyles

        Try
            id = oPVBandSetStyleCol(PROFILEVIEW_BANDSET_STYLE_NAME)
        Catch ex As SystemException
            'ObjectId not found
        End Try

        ' If found, return
        If Not (id = ObjectId.Null) Then
            Return False
        End If
        ' If not, create a new one
        id = m_CivilDoc.Styles.ProfileViewBandSetStyles.Add(PROFILEVIEW_BANDSET_STYLE_NAME)
        oPVBandSetStyle = oTransaction.GetObject(id, OpenMode.ForWrite)

        ''''''''''''''''''''''''''''''''''''''''''''''''
        ' Add a profile information data band

        ' We will modify the style set by adding a profile
        ' band - a band that describes basic information about
        ' profile geometry at station tick marks.
        Dim oProfileDataBandStyle As ProfileDataBandStyle = Nothing

        ' Check whether a Profile Data band style already exists with our name
        id = ObjectId.Null
        Try
            id = m_CivilDoc.Styles.BandStyles.ProfileViewProfileDataBandStyles(PROFILEVIEW_PROFILE_BAND_STYLE_NAME)
        Catch ex As SystemException
            'ObjectId not found
        End Try

        If Not (id = ObjectId.Null) Then
            Return False
        End If

        ' If none exists, we create a new one.
        id = m_CivilDoc.Styles.BandStyles.ProfileViewProfileDataBandStyles.Add(PROFILEVIEW_PROFILE_BAND_STYLE_NAME)
        oProfileDataBandStyle = oTransaction.GetObject(id, OpenMode.ForWrite)


        ' Add ticks and labels to each horizontal geography location.
        Dim oDisplayStyle As DisplayStyle = oProfileDataBandStyle.GetDisplayStylePlan(ProfileDataDisplayStyleType.LabelsAtVGP)
        oDisplayStyle.Visible = True
        Dim oColor As Color = Color.FromColorIndex(ColorMethod.ByColor, 10) ' red
        oDisplayStyle = oProfileDataBandStyle.GetDisplayStylePlan(ProfileDataDisplayStyleType.TicksAtHGP)
        oDisplayStyle.Color = oColor
        oDisplayStyle.Visible = True
        id = oProfileDataBandStyle.HGPLabelStyleId
        Dim oHGPLabelStyle As LabelStyle = oTransaction.GetObject(id, OpenMode.ForWrite)
        Dim oHGPTextLabelStyle As LabelStyleTextComponent
        Dim oidCol As ObjectIdCollection = oHGPLabelStyle.GetComponents(LabelStyleComponentType.Text)
        id = oidCol(0)
        oHGPTextLabelStyle = oTransaction.GetObject(id, OpenMode.ForWrite)
        'oHGPTextLabelStyle.Text.Contents.Value = "<[Station Value(Uft|FS|P0|RN|AP|Sn|TP|B2|EN|W0|OF)]>"
        oHGPTextLabelStyle.Text.Color.Value = Color.FromColorIndex(ColorMethod.ByColor, 11) ' light red


        ' Modify how the title is displayed.
        oDisplayStyle = oProfileDataBandStyle.GetDisplayStylePlan(ProfileDataDisplayStyleType.TitleBox)
        oDisplayStyle.Color = oColor 'red
        oDisplayStyle.Linetype = "ByBlock"
        oDisplayStyle.Visible = True
        oColor = Color.FromColorIndex(ColorMethod.ByColor, 80)
        oDisplayStyle = oProfileDataBandStyle.GetDisplayStylePlan(ProfileDataDisplayStyleType.TitleBoxText)
        oDisplayStyle.Color = oColor 'green
        oDisplayStyle.Visible = True

        id = oProfileDataBandStyle.TitleTextLabelStyleId
        Dim oTitleTextLabelStyle As LabelStyle = oTransaction.GetObject(id, OpenMode.ForWrite)
        Dim oTextLabelStyle As LabelStyleTextComponent
        oidCol = oTitleTextLabelStyle.GetComponents(LabelStyleComponentType.Text)
        id = oidCol(0)
        oTextLabelStyle = oTransaction.GetObject(id, OpenMode.ForWrite)
        oTextLabelStyle.Text.Contents.Value = "Profile Data 01"
        oTextLabelStyle.Text.Height.Value = 0.0125#


        ' Hide the rest of the information locations.
        oProfileDataBandStyle.GetDisplayStylePlan(ProfileDataDisplayStyleType.MajorStationLabel).Visible = False
        oProfileDataBandStyle.GetDisplayStylePlan(ProfileDataDisplayStyleType.MajorTicks).Visible = False
        oProfileDataBandStyle.GetDisplayStylePlan(ProfileDataDisplayStyleType.MinorStationLabel).Visible = False
        oProfileDataBandStyle.GetDisplayStylePlan(ProfileDataDisplayStyleType.MinorTicks).Visible = False
        oProfileDataBandStyle.GetDisplayStylePlan(ProfileDataDisplayStyleType.TicksAtVGP).Visible = False
        oProfileDataBandStyle.GetDisplayStylePlan(ProfileDataDisplayStyleType.TicksAtStationEquations).Visible = False
        oProfileDataBandStyle.GetDisplayStylePlan(ProfileDataDisplayStyleType.LabelsAtVGP).Visible = False
        oProfileDataBandStyle.GetDisplayStylePlan(ProfileDataDisplayStyleType.LabelsAtStationEquations).Visible = False


        ' Finally, we add the profile data style to
        ' the profile view style set we created earlier.
        oPVBandSetStyle.GetBottomBandSetItems().Add(m_MdiActiveDoc.Database, Autodesk.Civil.BandType.ProfileData, PROFILEVIEW_PROFILE_BAND_STYLE_NAME)

        m_Editor.WriteMessage("Sample Profile View Band Set Style Created!" + Convert.ToChar(10))
        Return True
    End Function

End Class
