<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        SplitContainer1 = New SplitContainer()
        Launch_Civil_3D_btn = New Button()
        Project_Statistics_Btn = New Button()
        CType(SplitContainer1, ComponentModel.ISupportInitialize).BeginInit()
        SplitContainer1.Panel1.SuspendLayout()
        SplitContainer1.Panel2.SuspendLayout()
        SplitContainer1.SuspendLayout()
        SuspendLayout()
        ' 
        ' SplitContainer1
        ' 
        SplitContainer1.Dock = DockStyle.Fill
        SplitContainer1.IsSplitterFixed = True
        SplitContainer1.Location = New Point(0, 0)
        SplitContainer1.Margin = New Padding(2, 2, 2, 2)
        SplitContainer1.Name = "SplitContainer1"
        SplitContainer1.Orientation = Orientation.Horizontal
        ' 
        ' SplitContainer1.Panel1
        ' 
        SplitContainer1.Panel1.Controls.Add(Launch_Civil_3D_btn)
        ' 
        ' SplitContainer1.Panel2
        ' 
        SplitContainer1.Panel2.Controls.Add(Project_Statistics_Btn)
        SplitContainer1.Size = New Size(491, 274)
        SplitContainer1.SplitterDistance = 146
        SplitContainer1.SplitterWidth = 2
        SplitContainer1.TabIndex = 0
        ' 
        ' Launch_Civil_3D_btn
        ' 
        Launch_Civil_3D_btn.Dock = DockStyle.Fill
        Launch_Civil_3D_btn.Location = New Point(0, 0)
        Launch_Civil_3D_btn.Margin = New Padding(2, 2, 2, 2)
        Launch_Civil_3D_btn.Name = "Launch_Civil_3D_btn"
        Launch_Civil_3D_btn.Size = New Size(491, 146)
        Launch_Civil_3D_btn.TabIndex = 0
        Launch_Civil_3D_btn.Text = "Launch Autodesk Civil 3D"
        Launch_Civil_3D_btn.UseVisualStyleBackColor = True
        ' 
        ' Project_Statistics_Btn
        ' 
        Project_Statistics_Btn.Dock = DockStyle.Fill
        Project_Statistics_Btn.Enabled = False
        Project_Statistics_Btn.Location = New Point(0, 0)
        Project_Statistics_Btn.Margin = New Padding(2, 2, 2, 2)
        Project_Statistics_Btn.Name = "Project_Statistics_Btn"
        Project_Statistics_Btn.Size = New Size(491, 126)
        Project_Statistics_Btn.TabIndex = 0
        Project_Statistics_Btn.Text = "Project Details"
        Project_Statistics_Btn.UseVisualStyleBackColor = True
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(10F, 25F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(491, 274)
        Controls.Add(SplitContainer1)
        Margin = New Padding(2, 2, 2, 2)
        Name = "Form1"
        Text = "Form1"
        SplitContainer1.Panel1.ResumeLayout(False)
        SplitContainer1.Panel2.ResumeLayout(False)
        CType(SplitContainer1, ComponentModel.ISupportInitialize).EndInit()
        SplitContainer1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents Launch_Civil_3D_btn As Button
    Friend WithEvents Project_Statistics_Btn As Button

End Class
