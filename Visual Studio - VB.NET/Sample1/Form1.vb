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
Friend WithEvents SftMaskPSWD As AxSftMaskLib80.AxSftMask
Friend WithEvents SftMaskIPAddr As AxSftMaskLib80.AxSftMask
Friend WithEvents SftMaskAmount As AxSftMaskLib80.AxSftMask
Friend WithEvents SftMaskPercent As AxSftMaskLib80.AxSftMask
Friend WithEvents SftMaskTime As AxSftMaskLib80.AxSftMask
Public WithEvents Command1 As System.Windows.Forms.Button
Friend WithEvents SftMaskSSN As AxSftMaskLib80.AxSftMask
Friend WithEvents SftMaskPhone As AxSftMaskLib80.AxSftMask
Public WithEvents Label2 As System.Windows.Forms.Label
Public WithEvents Label1 As System.Windows.Forms.Label
Friend WithEvents SftMaskToday As AxSftMaskLib80.AxSftMask
Friend WithEvents SftHelperComponent1 As Softelvdm.OCXHelper.SftHelperComponent
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.SftMaskPSWD = New AxSftMaskLib80.AxSftMask()
        Me.SftMaskIPAddr = New AxSftMaskLib80.AxSftMask()
        Me.SftMaskAmount = New AxSftMaskLib80.AxSftMask()
        Me.SftMaskPercent = New AxSftMaskLib80.AxSftMask()
        Me.SftMaskTime = New AxSftMaskLib80.AxSftMask()
        Me.Command1 = New System.Windows.Forms.Button()
        Me.SftMaskSSN = New AxSftMaskLib80.AxSftMask()
        Me.SftMaskPhone = New AxSftMaskLib80.AxSftMask()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.SftMaskToday = New AxSftMaskLib80.AxSftMask()
        Me.SftHelperComponent1 = New Softelvdm.OCXHelper.SftHelperComponent(Me.components)
        CType(Me.SftMaskPSWD, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftMaskIPAddr, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftMaskAmount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftMaskPercent, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftMaskTime, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftMaskSSN, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftMaskPhone, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftMaskToday, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SftMaskPSWD
        '
        Me.SftMaskPSWD.Location = New System.Drawing.Point(307, 235)
        Me.SftMaskPSWD.Name = "SftMaskPSWD"
        Me.SftMaskPSWD.OcxState = CType(resources.GetObject("SftMaskPSWD.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMaskPSWD.Size = New System.Drawing.Size(220, 20)
        Me.SftMaskPSWD.TabIndex = 18
        '
        'SftMaskIPAddr
        '
        Me.SftMaskIPAddr.Location = New System.Drawing.Point(307, 288)
        Me.SftMaskIPAddr.Name = "SftMaskIPAddr"
        Me.SftMaskIPAddr.OcxState = CType(resources.GetObject("SftMaskIPAddr.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMaskIPAddr.Size = New System.Drawing.Size(220, 34)
        Me.SftMaskIPAddr.TabIndex = 20
        '
        'SftMaskAmount
        '
        Me.SftMaskAmount.Location = New System.Drawing.Point(307, 88)
        Me.SftMaskAmount.Name = "SftMaskAmount"
        Me.SftMaskAmount.OcxState = CType(resources.GetObject("SftMaskAmount.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMaskAmount.Size = New System.Drawing.Size(220, 20)
        Me.SftMaskAmount.TabIndex = 13
        '
        'SftMaskPercent
        '
        Me.SftMaskPercent.Location = New System.Drawing.Point(122, 288)
        Me.SftMaskPercent.Name = "SftMaskPercent"
        Me.SftMaskPercent.OcxState = CType(resources.GetObject("SftMaskPercent.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMaskPercent.Size = New System.Drawing.Size(112, 34)
        Me.SftMaskPercent.TabIndex = 19
        '
        'SftMaskTime
        '
        Me.SftMaskTime.Location = New System.Drawing.Point(8, 235)
        Me.SftMaskTime.Name = "SftMaskTime"
        Me.SftMaskTime.OcxState = CType(resources.GetObject("SftMaskTime.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMaskTime.Size = New System.Drawing.Size(254, 20)
        Me.SftMaskTime.TabIndex = 17
        '
        'Command1
        '
        Me.Command1.BackColor = System.Drawing.SystemColors.Control
        Me.Command1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Command1.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Command1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Command1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Command1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Command1.Location = New System.Drawing.Point(474, 9)
        Me.Command1.Name = "Command1"
        Me.Command1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Command1.Size = New System.Drawing.Size(100, 28)
        Me.Command1.TabIndex = 21
        Me.Command1.Text = "Close"
        Me.Command1.UseVisualStyleBackColor = False
        '
        'SftMaskSSN
        '
        Me.SftMaskSSN.Location = New System.Drawing.Point(8, 132)
        Me.SftMaskSSN.Name = "SftMaskSSN"
        Me.SftMaskSSN.OcxState = CType(resources.GetObject("SftMaskSSN.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMaskSSN.Size = New System.Drawing.Size(254, 20)
        Me.SftMaskSSN.TabIndex = 14
        '
        'SftMaskPhone
        '
        Me.SftMaskPhone.Location = New System.Drawing.Point(8, 88)
        Me.SftMaskPhone.Name = "SftMaskPhone"
        Me.SftMaskPhone.OcxState = CType(resources.GetObject("SftMaskPhone.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMaskPhone.Size = New System.Drawing.Size(254, 20)
        Me.SftMaskPhone.TabIndex = 12
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.SystemColors.Control
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(307, 122)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(264, 102)
        Me.Label2.TabIndex = 15
        Me.Label2.Text = "You can enter signed values up to 99,999.99 in the above field.  You can access t" &
    "he popup calculator by typing +, -, * or /"
        '
        'Label1
        '
        Me.Label1.BackColor = System.Drawing.SystemColors.Control
        Me.Label1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label1.Location = New System.Drawing.Point(8, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label1.Size = New System.Drawing.Size(452, 64)
        Me.Label1.TabIndex = 11
        Me.Label1.Text = "This example shows various input fields, all created using SftMask/OCX, demonstra" &
    "ting the power and flexibility of this control."
        '
        'SftMaskToday
        '
        Me.SftMaskToday.Location = New System.Drawing.Point(8, 183)
        Me.SftMaskToday.Name = "SftMaskToday"
        Me.SftMaskToday.OcxState = CType(resources.GetObject("SftMaskToday.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMaskToday.Size = New System.Drawing.Size(254, 20)
        Me.SftMaskToday.TabIndex = 15
        '
        'Form1
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(6, 15)
        Me.CancelButton = Me.Command1
        Me.ClientSize = New System.Drawing.Size(584, 363)
        Me.Controls.Add(Me.SftMaskToday)
        Me.Controls.Add(Me.SftMaskPSWD)
        Me.Controls.Add(Me.SftMaskIPAddr)
        Me.Controls.Add(Me.SftMaskAmount)
        Me.Controls.Add(Me.SftMaskPercent)
        Me.Controls.Add(Me.SftMaskTime)
        Me.Controls.Add(Me.Command1)
        Me.Controls.Add(Me.SftMaskSSN)
        Me.Controls.Add(Me.SftMaskPhone)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Form1"
        Me.Text = "Softel vdm, Inc. - Sample 1"
        CType(Me.SftMaskPSWD, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftMaskIPAddr, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftMaskAmount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftMaskPercent, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftMaskTime, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftMaskSSN, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftMaskPhone, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftMaskToday, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region
    '--locate-marker--

    Private Sub Command1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Command1.Click
    End
End Sub

Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    For Each c As Control In Controls
        Dim mask As AxSftMaskLib80.AxSftMask = TryCast(c, AxSftMaskLib80.AxSftMask)
        If mask IsNot Nothing Then
            mask.DarkMode = SftMaskLib80.SftMaskDarkModeConstants.darkSftMaskAuto ' follow the Windows dark mode setting
            mask.HighContrastMode = SftMaskLib80.SftMaskHighContrastConstants.highContrastSftMaskAuto ' follow the Windows High Contrast setting
        End If
    Next

    SftMaskPhone.Text = "9415058600" ' our phone number
    SftMaskPhone.EntrySelect = SftMaskEntrySelectConstants.entrySftMaskSelectHome ' set the input location
    SftMaskSSN.Text = "444-12-1111" ' a social security number
    SftMaskToday.Contents.DateTime = Today ' set today's date
    SftMaskTime.Contents.DateTime = TimeOfDay
    SftMaskPercent.Contents.Value(0) = 50 ' start with 50 percent
    SftMaskAmount.Text = CStr(199)
    SftMaskIPAddr.Text = "209.61.201.49"
End Sub

Private Sub SftMaskAmount_UpDownPress(ByVal sender As Object, ByVal e As AxSftMaskLib80._ISftMaskEvents_UpDownPressEvent) Handles SftMaskAmount.UpDownPress
    Dim Amount As Double
    Dim Increment As Single
    If e.counter = 0 Or e.counter > 5 Then
        Amount = Val(e.field)
        Increment = 0.01
        If e.counter > 14 Then Increment = 0.1
        If e.counter > 23 Then Increment = 1
        If e.counter > 52 Then Increment = 10
        If e.up Then
            Amount = Amount + Increment
        Else
            Amount = Amount - Increment
        End If
        If Amount > 99999.99 Then Amount = 99999.99
        If Amount < -99999.99 Then Amount = -99999.99
        e.field = Format(Amount, "##,##0.00")
    End If
End Sub

End Class
