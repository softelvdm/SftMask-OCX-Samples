Imports AxSftMaskLib80
Imports SftMaskLib80
Imports Softelvdm.OLEConvert

Public Class Form1
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()

        'Add any initialization after the InitializeComponent() call

    End Sub

    'Form overrides dispose to clean up the component list.
    Protected Overloads Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing Then
            If Not (components Is Nothing) Then
                components.Dispose()
            End If
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
Friend WithEvents SftMaskDate As AxSftMaskLib80.AxSftMask
Friend WithEvents SftMaskCapt As AxSftMaskLib80.AxSftMask
Friend WithEvents SftMaskB As AxSftMaskLib80.AxSftMask
Friend WithEvents SftMaskT As AxSftMaskLib80.AxSftMask
Friend WithEvents SftMaskR As AxSftMaskLib80.AxSftMask
Friend WithEvents SftMaskL As AxSftMaskLib80.AxSftMask
Public WithEvents Command1 As System.Windows.Forms.Button
Public WithEvents Label3 As System.Windows.Forms.Label
Public WithEvents Label2 As System.Windows.Forms.Label
Public WithEvents Label1 As System.Windows.Forms.Label
Friend WithEvents SftHelperComponent1 As Softelvdm.OCXHelper.SftHelperComponent
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.SftMaskDate = New AxSftMaskLib80.AxSftMask()
        Me.SftMaskCapt = New AxSftMaskLib80.AxSftMask()
        Me.SftMaskB = New AxSftMaskLib80.AxSftMask()
        Me.SftMaskT = New AxSftMaskLib80.AxSftMask()
        Me.SftMaskR = New AxSftMaskLib80.AxSftMask()
        Me.SftMaskL = New AxSftMaskLib80.AxSftMask()
        Me.Command1 = New System.Windows.Forms.Button()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SftHelperComponent1 = New Softelvdm.OCXHelper.SftHelperComponent(Me.components)
        CType(Me.SftMaskDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftMaskCapt, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftMaskB, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftMaskT, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftMaskR, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftMaskL, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SftMaskDate
        '
        Me.SftMaskDate.Location = New System.Drawing.Point(167, 359)
        Me.SftMaskDate.Name = "SftMaskDate"
        Me.SftMaskDate.OcxState = CType(resources.GetObject("SftMaskDate.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMaskDate.Size = New System.Drawing.Size(187, 37)
        Me.SftMaskDate.TabIndex = 19
        '
        'SftMaskCapt
        '
        Me.SftMaskCapt.Location = New System.Drawing.Point(18, 271)
        Me.SftMaskCapt.Name = "SftMaskCapt"
        Me.SftMaskCapt.OcxState = CType(resources.GetObject("SftMaskCapt.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMaskCapt.Size = New System.Drawing.Size(330, 20)
        Me.SftMaskCapt.TabIndex = 17
        '
        'SftMaskB
        '
        Me.SftMaskB.Location = New System.Drawing.Point(250, 148)
        Me.SftMaskB.Name = "SftMaskB"
        Me.SftMaskB.OcxState = CType(resources.GetObject("SftMaskB.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMaskB.Size = New System.Drawing.Size(132, 34)
        Me.SftMaskB.TabIndex = 15
        '
        'SftMaskT
        '
        Me.SftMaskT.Location = New System.Drawing.Point(35, 149)
        Me.SftMaskT.Name = "SftMaskT"
        Me.SftMaskT.OcxState = CType(resources.GetObject("SftMaskT.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMaskT.Size = New System.Drawing.Size(133, 34)
        Me.SftMaskT.TabIndex = 14
        '
        'SftMaskR
        '
        Me.SftMaskR.Location = New System.Drawing.Point(220, 96)
        Me.SftMaskR.Name = "SftMaskR"
        Me.SftMaskR.OcxState = CType(resources.GetObject("SftMaskR.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMaskR.Size = New System.Drawing.Size(176, 20)
        Me.SftMaskR.TabIndex = 13
        '
        'SftMaskL
        '
        Me.SftMaskL.Location = New System.Drawing.Point(18, 96)
        Me.SftMaskL.Name = "SftMaskL"
        Me.SftMaskL.OcxState = CType(resources.GetObject("SftMaskL.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMaskL.Size = New System.Drawing.Size(176, 20)
        Me.SftMaskL.TabIndex = 11
        '
        'Command1
        '
        Me.Command1.BackColor = System.Drawing.SystemColors.Control
        Me.Command1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Command1.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Command1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Command1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Command1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Command1.Location = New System.Drawing.Point(470, 9)
        Me.Command1.Name = "Command1"
        Me.Command1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Command1.Size = New System.Drawing.Size(100, 28)
        Me.Command1.TabIndex = 10
        Me.Command1.Text = "Close"
        Me.Command1.UseVisualStyleBackColor = False
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.Control
        Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(18, 323)
        Me.Label3.Name = "Label3"
        Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label3.Size = New System.Drawing.Size(559, 27)
        Me.Label3.TabIndex = 18
        Me.Label3.Text = "And you can use the caption to draw attention to an input field."
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.SystemColors.Control
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(18, 210)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(559, 51)
        Me.Label2.TabIndex = 16
        Me.Label2.Text = "The caption and edit control can use different fonts.  The control automatically " &
    "aligns the caption and the edit control."
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.Control
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(18, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label1.Size = New System.Drawing.Size(450, 64)
        Me.Label1.TabIndex = 12
        Me.Label1.Text = "Each SftMask/OCX control has a built-in caption, which is automatically available" &
    ".  Of course you can turn it off if you don't need a caption."
        '
        'Form1
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(6, 15)
        Me.CancelButton = Me.Command1
        Me.ClientSize = New System.Drawing.Size(587, 417)
        Me.Controls.Add(Me.SftMaskDate)
        Me.Controls.Add(Me.SftMaskCapt)
        Me.Controls.Add(Me.SftMaskB)
        Me.Controls.Add(Me.SftMaskT)
        Me.Controls.Add(Me.SftMaskR)
        Me.Controls.Add(Me.SftMaskL)
        Me.Controls.Add(Me.Command1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Form1"
        Me.Text = "Softel vdm, Inc. - Sample 3"
        CType(Me.SftMaskDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftMaskCapt, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftMaskB, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftMaskT, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftMaskR, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftMaskL, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region
    '--locate-marker--

    Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    For Each c As Control In Controls
        Dim mask As AxSftMaskLib80.AxSftMask = TryCast(c, AxSftMaskLib80.AxSftMask)
        If mask IsNot Nothing Then
            mask.DarkMode = SftMaskLib80.SftMaskDarkModeConstants.darkSftMaskAuto ' follow the Windows dark mode setting
            mask.HighContrastMode = SftMaskLib80.SftMaskHighContrastConstants.highContrastSftMaskAuto ' follow the Windows High Contrast setting
        End If
    Next

    SftMaskDate.Contents.DateTime = Now
End Sub

Private Sub Command1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Command1.Click
    End
End Sub
End Class
