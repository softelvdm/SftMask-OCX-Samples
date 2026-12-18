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
Friend WithEvents SftMask3 As AxSftMaskLib80.AxSftMask
Friend WithEvents SftMask2 As AxSftMaskLib80.AxSftMask
Friend WithEvents SftMask1 As AxSftMaskLib80.AxSftMask
Public WithEvents Command1 As System.Windows.Forms.Button
Public WithEvents Label5 As System.Windows.Forms.Label
Public WithEvents Label4 As System.Windows.Forms.Label
Public WithEvents Label3 As System.Windows.Forms.Label
Public WithEvents Label2 As System.Windows.Forms.Label
Public WithEvents Label1 As System.Windows.Forms.Label
Friend WithEvents Label6 As System.Windows.Forms.Label
Friend WithEvents Label7 As System.Windows.Forms.Label
Public WithEvents Label8 As System.Windows.Forms.Label
Friend WithEvents AxSftMaskFiles1 As AxSftMaskLib80.AxSftMask
Friend WithEvents AxSftMaskFiles2 As AxSftMaskLib80.AxSftMask
Friend WithEvents OpenFileDialog1 As System.Windows.Forms.OpenFileDialog
Friend WithEvents Label9 As System.Windows.Forms.Label
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.SftMask3 = New AxSftMaskLib80.AxSftMask()
        Me.SftMask2 = New AxSftMaskLib80.AxSftMask()
        Me.SftMask1 = New AxSftMaskLib80.AxSftMask()
        Me.Command1 = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.AxSftMaskFiles1 = New AxSftMaskLib80.AxSftMask()
        Me.AxSftMaskFiles2 = New AxSftMaskLib80.AxSftMask()
        Me.OpenFileDialog1 = New System.Windows.Forms.OpenFileDialog()
        Me.Label9 = New System.Windows.Forms.Label()
        CType(Me.SftMask3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftMask2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.SftMask1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AxSftMaskFiles1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.AxSftMaskFiles2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'SftMask3
        '
        Me.SftMask3.Location = New System.Drawing.Point(10, 397)
        Me.SftMask3.Name = "SftMask3"
        Me.SftMask3.OcxState = CType(resources.GetObject("SftMask3.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMask3.Size = New System.Drawing.Size(276, 20)
        Me.SftMask3.TabIndex = 11
        '
        'SftMask2
        '
        Me.SftMask2.Location = New System.Drawing.Point(10, 332)
        Me.SftMask2.Name = "SftMask2"
        Me.SftMask2.OcxState = CType(resources.GetObject("SftMask2.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMask2.Size = New System.Drawing.Size(276, 20)
        Me.SftMask2.TabIndex = 9
        '
        'SftMask1
        '
        Me.SftMask1.Location = New System.Drawing.Point(10, 268)
        Me.SftMask1.Name = "SftMask1"
        Me.SftMask1.OcxState = CType(resources.GetObject("SftMask1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.SftMask1.Size = New System.Drawing.Size(276, 20)
        Me.SftMask1.TabIndex = 7
        '
        'Command1
        '
        Me.Command1.BackColor = System.Drawing.SystemColors.Control
        Me.Command1.Cursor = System.Windows.Forms.Cursors.Default
        Me.Command1.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.Command1.FlatStyle = System.Windows.Forms.FlatStyle.System
        Me.Command1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Command1.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Command1.Location = New System.Drawing.Point(576, 9)
        Me.Command1.Name = "Command1"
        Me.Command1.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Command1.Size = New System.Drawing.Size(100, 28)
        Me.Command1.TabIndex = 13
        Me.Command1.Text = "Close"
        Me.Command1.UseVisualStyleBackColor = False
        '
        'Label5
        '
        Me.Label5.BackColor = System.Drawing.SystemColors.Control
        Me.Label5.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label5.Location = New System.Drawing.Point(298, 397)
        Me.Label5.Name = "Label5"
        Me.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label5.Size = New System.Drawing.Size(374, 51)
        Me.Label5.TabIndex = 12
        Me.Label5.Text = "Suggest+Append mode displays the saved entries and adds the remainder of a matchi" &
    "ng saved entry to the current input."
        '
        'Label4
        '
        Me.Label4.BackColor = System.Drawing.SystemColors.Control
        Me.Label4.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label4.Location = New System.Drawing.Point(298, 332)
        Me.Label4.Name = "Label4"
        Me.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label4.Size = New System.Drawing.Size(374, 51)
        Me.Label4.TabIndex = 10
        Me.Label4.Text = "Append mode adds the remainder of a matching saved entry to the current input."
        '
        'Label3
        '
        Me.Label3.BackColor = System.Drawing.SystemColors.Control
        Me.Label3.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label3.Location = New System.Drawing.Point(10, 231)
        Me.Label3.Name = "Label3"
        Me.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label3.Size = New System.Drawing.Size(663, 37)
        Me.Label3.TabIndex = 6
        Me.Label3.Text = "Double-click on an empty edit control below to see the list of saved autocomplete" &
    " entries or start typing ""Orlando""."
        '
        'Label2
        '
        Me.Label2.BackColor = System.Drawing.SystemColors.Control
        Me.Label2.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label2.Location = New System.Drawing.Point(298, 268)
        Me.Label2.Name = "Label2"
        Me.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label2.Size = New System.Drawing.Size(374, 50)
        Me.Label2.TabIndex = 8
        Me.Label2.Text = "Suggestion mode displays the list of saved autocomplete entries. The list can be " &
    "resized and you can select an entry."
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
        Me.Label1.Size = New System.Drawing.Size(558, 37)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "This example demonstrates the automatic use of the control's autocomplete feature" &
    ". "
        '
        'Label6
        '
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(10, 46)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(662, 28)
        Me.Label6.TabIndex = 1
        Me.Label6.Text = "AutoComplete - Files/Directories"
        '
        'Label7
        '
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(10, 194)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(662, 28)
        Me.Label7.TabIndex = 5
        Me.Label7.Text = "AutoComplete - Text (User-Entered Strings)"
        '
        'Label8
        '
        Me.Label8.BackColor = System.Drawing.SystemColors.Control
        Me.Label8.Cursor = System.Windows.Forms.Cursors.Default
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Label8.Location = New System.Drawing.Point(10, 74)
        Me.Label8.Name = "Label8"
        Me.Label8.RightToLeft = System.Windows.Forms.RightToLeft.No
        Me.Label8.Size = New System.Drawing.Size(663, 28)
        Me.Label8.TabIndex = 2
        Me.Label8.Text = "Double-click on an empty edit control below to see the list of files/directories " &
    "or start typing ""C:\""."
        '
        'AxSftMaskFiles1
        '
        Me.AxSftMaskFiles1.Location = New System.Drawing.Point(10, 111)
        Me.AxSftMaskFiles1.Name = "AxSftMaskFiles1"
        Me.AxSftMaskFiles1.OcxState = CType(resources.GetObject("AxSftMaskFiles1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.AxSftMaskFiles1.Size = New System.Drawing.Size(470, 20)
        Me.AxSftMaskFiles1.TabIndex = 3
        '
        'AxSftMaskFiles2
        '
        Me.AxSftMaskFiles2.Location = New System.Drawing.Point(10, 148)
        Me.AxSftMaskFiles2.Name = "AxSftMaskFiles2"
        Me.AxSftMaskFiles2.OcxState = CType(resources.GetObject("AxSftMaskFiles2.OcxState"), System.Windows.Forms.AxHost.State)
        Me.AxSftMaskFiles2.Size = New System.Drawing.Size(470, 20)
        Me.AxSftMaskFiles2.TabIndex = 4
        '
        'Label9
        '
        Me.Label9.Location = New System.Drawing.Point(490, 111)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(182, 74)
        Me.Label9.TabIndex = 14
        Me.Label9.Text = "The ellipse button is optional and could be used to display a File Open dialog."
        '
        'Form1
        '
        Me.AutoScaleBaseSize = New System.Drawing.Size(6, 15)
        Me.ClientSize = New System.Drawing.Size(689, 461)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.AxSftMaskFiles2)
        Me.Controls.Add(Me.AxSftMaskFiles1)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.SftMask3)
        Me.Controls.Add(Me.SftMask2)
        Me.Controls.Add(Me.SftMask1)
        Me.Controls.Add(Me.Command1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Form1"
        Me.Text = "Softel vdm, Inc. - Sample 2"
        CType(Me.SftMask3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftMask2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.SftMask1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AxSftMaskFiles1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.AxSftMaskFiles2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

#End Region
    '--locate-marker--

    Private Sub Command1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Command1.Click
  End
End Sub

Private Sub AxSftMaskFiles1_EllipseClicked(ByVal sender As Object, ByVal e As System.EventArgs) Handles AxSftMaskFiles1.EllipseClicked
    If OpenFileDialog1.ShowDialog() = DialogResult.OK Then
        AxSftMaskFiles1.Text = OpenFileDialog1.FileName
    End If
End Sub

Private Sub Form1_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    For Each c As Control In Controls
        Dim mask As AxSftMaskLib80.AxSftMask = TryCast(c, AxSftMaskLib80.AxSftMask)
        If mask IsNot Nothing Then
            mask.DarkMode = SftMaskLib80.SftMaskDarkModeConstants.darkSftMaskAuto ' follow the Windows dark mode setting
            mask.HighContrastMode = SftMaskLib80.SftMaskHighContrastConstants.highContrastSftMaskAuto ' follow the Windows High Contrast setting
        End If
    Next

    ' Offer city names the first time the sample runs. The "-" prefix stores the file in the user's application data folder.
    Dim cities() As String = {
        "Albuquerque", "Atlanta", "Austin", "Baltimore", "Boston", "Charlotte", "Chicago", "Dallas", "Denver", "Detroit",
        "Houston", "Las Vegas", "Los Angeles", "Miami", "Nashville", "New Orleans", "New York", "Oakland", "Ocala",
        "Oklahoma City", "Omaha", "Orange Park", "Oregon City", "Orlando", "Oxford", "Philadelphia", "Phoenix", "Portland",
        "San Diego", "San Francisco", "Seattle", "Tampa"
    }
    SeedCities(SftMask1, "-\Softelvdm\SftMask OCX 8.0\Sample2\Cities1.autocomplete", cities)
    SeedCities(SftMask2, "-\Softelvdm\SftMask OCX 8.0\Sample2\Cities2.autocomplete", cities)
    SeedCities(SftMask3, "-\Softelvdm\SftMask OCX 8.0\Sample2\Cities3.autocomplete", cities)
End Sub

Private Sub SeedCities(ByVal mask As AxSftMaskLib80.AxSftMask, ByVal file As String, ByVal cities() As String)
    mask.AutoComplete.File = file
    mask.AutoComplete.Seed(cities) ' entries already saved are left unchanged
End Sub
End Class
