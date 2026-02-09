<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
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
        Dim Appearance2 As Infragistics.Win.Appearance = New Infragistics.Win.Appearance()
        Me.lstReports = New System.Windows.Forms.ListBox()
        Me.SplitContainer1 = New System.Windows.Forms.SplitContainer()
        Me.btnOpen = New Infragistics.Win.Misc.UltraButton()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.cryViewer = New CrystalDecisions.Windows.Forms.CrystalReportViewer()
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SplitContainer1.Panel1.SuspendLayout()
        Me.SplitContainer1.Panel2.SuspendLayout()
        Me.SplitContainer1.SuspendLayout()
        Me.SuspendLayout()
        '
        'lstReports
        '
        Me.lstReports.Dock = System.Windows.Forms.DockStyle.Fill
        Me.lstReports.FormattingEnabled = True
        Me.lstReports.Location = New System.Drawing.Point(0, 0)
        Me.lstReports.Name = "lstReports"
        Me.lstReports.Size = New System.Drawing.Size(1084, 178)
        Me.lstReports.TabIndex = 0
        '
        'SplitContainer1
        '
        Me.SplitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.SplitContainer1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.SplitContainer1.Location = New System.Drawing.Point(0, 0)
        Me.SplitContainer1.Name = "SplitContainer1"
        Me.SplitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal
        '
        'SplitContainer1.Panel1
        '
        Me.SplitContainer1.Panel1.Controls.Add(Me.lstReports)
        '
        'SplitContainer1.Panel2
        '
        Me.SplitContainer1.Panel2.Controls.Add(Me.btnOpen)
        Me.SplitContainer1.Panel2.Controls.Add(Me.Label2)
        Me.SplitContainer1.Panel2.Controls.Add(Me.cryViewer)
        Me.SplitContainer1.Size = New System.Drawing.Size(1088, 839)
        Me.SplitContainer1.SplitterDistance = 182
        Me.SplitContainer1.TabIndex = 6
        '
        'btnOpen
        '
        Me.btnOpen.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Appearance2.ImageHAlign = Infragistics.Win.HAlign.Left
        Me.btnOpen.Appearance = Appearance2
        Me.btnOpen.Location = New System.Drawing.Point(1010, 1)
        Me.btnOpen.Name = "btnOpen"
        Me.btnOpen.Size = New System.Drawing.Size(68, 24)
        Me.btnOpen.TabIndex = 384
        Me.btnOpen.Text = "Open"
        '
        'Label2
        '
        Me.Label2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Label2.Location = New System.Drawing.Point(908, 5)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(103, 18)
        Me.Label2.TabIndex = 383
        Me.Label2.Text = "Policies Documents"
        Me.Label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight
        '
        'cryViewer
        '
        Me.cryViewer.ActiveViewIndex = -1
        Me.cryViewer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.cryViewer.Cursor = System.Windows.Forms.Cursors.Default
        Me.cryViewer.Dock = System.Windows.Forms.DockStyle.Fill
        Me.cryViewer.Location = New System.Drawing.Point(0, 0)
        Me.cryViewer.Name = "cryViewer"
        Me.cryViewer.SelectionFormula = ""
        Me.cryViewer.Size = New System.Drawing.Size(1084, 649)
        Me.cryViewer.TabIndex = 0
        Me.cryViewer.ViewTimeSelectionFormula = ""
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1088, 839)
        Me.Controls.Add(Me.SplitContainer1)
        Me.Name = "Form1"
        Me.Text = "Form1"
        Me.SplitContainer1.Panel1.ResumeLayout(False)
        Me.SplitContainer1.Panel2.ResumeLayout(False)
        CType(Me.SplitContainer1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SplitContainer1.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents lstReports As ListBox
    Friend WithEvents SplitContainer1 As SplitContainer
    Friend WithEvents btnOpen As Infragistics.Win.Misc.UltraButton
    Friend WithEvents Label2 As Label
    Friend WithEvents cryViewer As CrystalDecisions.Windows.Forms.CrystalReportViewer
End Class
