' SftMask/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftMask-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftMask-OCX-8.0-reference.txt - see AGENTS.md.

Option Explicit On

Imports AxSftMaskLib80
Imports SftMaskLib80

Public Class Form1
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    Friend WithEvents maskName As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskPhone As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskZip As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskDate As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskAmount As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskPercent As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskQuantity As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskAddress As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskSerial As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskPin As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskCity As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskFile As AxSftMaskLib80.AxSftMask
    Friend WithEvents labelInputMode As System.Windows.Forms.Label
    Friend WithEvents comboInputMode As System.Windows.Forms.ComboBox
    Friend WithEvents labelEntrySelect As System.Windows.Forms.Label
    Friend WithEvents comboEntrySelect As System.Windows.Forms.ComboBox
    Friend WithEvents labelPrompt As System.Windows.Forms.Label
    Friend WithEvents comboPrompt As System.Windows.Forms.ComboBox
    Friend WithEvents labelAlignment As System.Windows.Forms.Label
    Friend WithEvents comboAlignment As System.Windows.Forms.ComboBox
    Friend WithEvents labelDarkMode As System.Windows.Forms.Label
    Friend WithEvents comboDarkMode As System.Windows.Forms.ComboBox
    Friend WithEvents labelHighContrast As System.Windows.Forms.Label
    Friend WithEvents comboHighContrast As System.Windows.Forms.ComboBox
    Friend WithEvents checkUnderline As System.Windows.Forms.CheckBox
    Friend WithEvents checkInvalidColor As System.Windows.Forms.CheckBox
    Friend WithEvents checkPictures As System.Windows.Forms.CheckBox
    Friend WithEvents checkTabParts As System.Windows.Forms.CheckBox
    Friend WithEvents checkAutoTab As System.Windows.Forms.CheckBox
    Friend WithEvents checkLocked As System.Windows.Forms.CheckBox
    Friend WithEvents checkThemes As System.Windows.Forms.CheckBox
    Friend WithEvents labelHint As System.Windows.Forms.Label
    Friend WithEvents labelValues As System.Windows.Forms.Label
    Friend WithEvents buttonClose As System.Windows.Forms.Button
    Friend WithEvents groupFields As System.Windows.Forms.GroupBox
    Friend WithEvents groupOptions As System.Windows.Forms.GroupBox
    Friend WithEvents groupFocus As System.Windows.Forms.GroupBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.maskName = New AxSftMaskLib80.AxSftMask()
        Me.maskPhone = New AxSftMaskLib80.AxSftMask()
        Me.maskZip = New AxSftMaskLib80.AxSftMask()
        Me.maskDate = New AxSftMaskLib80.AxSftMask()
        Me.maskAmount = New AxSftMaskLib80.AxSftMask()
        Me.maskPercent = New AxSftMaskLib80.AxSftMask()
        Me.maskQuantity = New AxSftMaskLib80.AxSftMask()
        Me.maskAddress = New AxSftMaskLib80.AxSftMask()
        Me.maskSerial = New AxSftMaskLib80.AxSftMask()
        Me.maskPin = New AxSftMaskLib80.AxSftMask()
        Me.maskCity = New AxSftMaskLib80.AxSftMask()
        Me.maskFile = New AxSftMaskLib80.AxSftMask()
        Me.labelInputMode = New System.Windows.Forms.Label()
        Me.comboInputMode = New System.Windows.Forms.ComboBox()
        Me.labelEntrySelect = New System.Windows.Forms.Label()
        Me.comboEntrySelect = New System.Windows.Forms.ComboBox()
        Me.labelPrompt = New System.Windows.Forms.Label()
        Me.comboPrompt = New System.Windows.Forms.ComboBox()
        Me.labelAlignment = New System.Windows.Forms.Label()
        Me.comboAlignment = New System.Windows.Forms.ComboBox()
        Me.labelDarkMode = New System.Windows.Forms.Label()
        Me.comboDarkMode = New System.Windows.Forms.ComboBox()
        Me.labelHighContrast = New System.Windows.Forms.Label()
        Me.comboHighContrast = New System.Windows.Forms.ComboBox()
        Me.checkUnderline = New System.Windows.Forms.CheckBox()
        Me.checkInvalidColor = New System.Windows.Forms.CheckBox()
        Me.checkPictures = New System.Windows.Forms.CheckBox()
        Me.checkTabParts = New System.Windows.Forms.CheckBox()
        Me.checkAutoTab = New System.Windows.Forms.CheckBox()
        Me.checkLocked = New System.Windows.Forms.CheckBox()
        Me.checkThemes = New System.Windows.Forms.CheckBox()
        Me.labelHint = New System.Windows.Forms.Label()
        Me.labelValues = New System.Windows.Forms.Label()
        Me.buttonClose = New System.Windows.Forms.Button()
        Me.groupFields = New System.Windows.Forms.GroupBox()
        Me.groupOptions = New System.Windows.Forms.GroupBox()
        Me.groupFocus = New System.Windows.Forms.GroupBox()
        CType(Me.maskName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskPhone, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskZip, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskAmount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskPercent, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskQuantity, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskAddress, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskSerial, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskPin, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskCity, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskFile, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'maskName
        '
        Me.maskName.Location = New System.Drawing.Point(24, 26)
        Me.maskName.Name = "maskName"
        Me.maskName.OcxState = CType(resources.GetObject("maskName.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskName.Size = New System.Drawing.Size(340, 22)
        Me.maskName.TabIndex = 0
        '
        'maskPhone
        '
        Me.maskPhone.Location = New System.Drawing.Point(24, 54)
        Me.maskPhone.Name = "maskPhone"
        Me.maskPhone.OcxState = CType(resources.GetObject("maskPhone.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskPhone.Size = New System.Drawing.Size(340, 22)
        Me.maskPhone.TabIndex = 1
        '
        'maskZip
        '
        Me.maskZip.Location = New System.Drawing.Point(24, 82)
        Me.maskZip.Name = "maskZip"
        Me.maskZip.OcxState = CType(resources.GetObject("maskZip.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskZip.Size = New System.Drawing.Size(340, 22)
        Me.maskZip.TabIndex = 2
        '
        'maskDate
        '
        Me.maskDate.Location = New System.Drawing.Point(24, 110)
        Me.maskDate.Name = "maskDate"
        Me.maskDate.OcxState = CType(resources.GetObject("maskDate.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskDate.Size = New System.Drawing.Size(340, 22)
        Me.maskDate.TabIndex = 3
        '
        'maskAmount
        '
        Me.maskAmount.Location = New System.Drawing.Point(24, 138)
        Me.maskAmount.Name = "maskAmount"
        Me.maskAmount.OcxState = CType(resources.GetObject("maskAmount.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskAmount.Size = New System.Drawing.Size(340, 22)
        Me.maskAmount.TabIndex = 4
        '
        'maskPercent
        '
        Me.maskPercent.Location = New System.Drawing.Point(24, 166)
        Me.maskPercent.Name = "maskPercent"
        Me.maskPercent.OcxState = CType(resources.GetObject("maskPercent.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskPercent.Size = New System.Drawing.Size(340, 22)
        Me.maskPercent.TabIndex = 5
        '
        'maskQuantity
        '
        Me.maskQuantity.Location = New System.Drawing.Point(24, 194)
        Me.maskQuantity.Name = "maskQuantity"
        Me.maskQuantity.OcxState = CType(resources.GetObject("maskQuantity.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskQuantity.Size = New System.Drawing.Size(340, 22)
        Me.maskQuantity.TabIndex = 6
        '
        'maskAddress
        '
        Me.maskAddress.Location = New System.Drawing.Point(24, 222)
        Me.maskAddress.Name = "maskAddress"
        Me.maskAddress.OcxState = CType(resources.GetObject("maskAddress.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskAddress.Size = New System.Drawing.Size(340, 22)
        Me.maskAddress.TabIndex = 7
        '
        'maskSerial
        '
        Me.maskSerial.Location = New System.Drawing.Point(24, 250)
        Me.maskSerial.Name = "maskSerial"
        Me.maskSerial.OcxState = CType(resources.GetObject("maskSerial.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskSerial.Size = New System.Drawing.Size(340, 22)
        Me.maskSerial.TabIndex = 8
        '
        'maskPin
        '
        Me.maskPin.Location = New System.Drawing.Point(24, 278)
        Me.maskPin.Name = "maskPin"
        Me.maskPin.OcxState = CType(resources.GetObject("maskPin.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskPin.Size = New System.Drawing.Size(340, 22)
        Me.maskPin.TabIndex = 9
        '
        'maskCity
        '
        Me.maskCity.Location = New System.Drawing.Point(24, 306)
        Me.maskCity.Name = "maskCity"
        Me.maskCity.OcxState = CType(resources.GetObject("maskCity.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskCity.Size = New System.Drawing.Size(340, 22)
        Me.maskCity.TabIndex = 10
        '
        'maskFile
        '
        Me.maskFile.Location = New System.Drawing.Point(24, 334)
        Me.maskFile.Name = "maskFile"
        Me.maskFile.OcxState = CType(resources.GetObject("maskFile.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskFile.Size = New System.Drawing.Size(340, 22)
        Me.maskFile.TabIndex = 11
        '
        'labelInputMode
        '
        Me.labelInputMode.Location = New System.Drawing.Point(404, 29)
        Me.labelInputMode.Name = "labelInputMode"
        Me.labelInputMode.Size = New System.Drawing.Size(116, 13)
        Me.labelInputMode.TabIndex = 12
        Me.labelInputMode.Text = "&Edit mode:"
        '
        'comboInputMode
        '
        Me.comboInputMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboInputMode.FormattingEnabled = True
        Me.comboInputMode.Location = New System.Drawing.Point(524, 26)
        Me.comboInputMode.Name = "comboInputMode"
        Me.comboInputMode.Size = New System.Drawing.Size(150, 21)
        Me.comboInputMode.TabIndex = 13
        '
        'labelEntrySelect
        '
        Me.labelEntrySelect.Location = New System.Drawing.Point(404, 55)
        Me.labelEntrySelect.Name = "labelEntrySelect"
        Me.labelEntrySelect.Size = New System.Drawing.Size(116, 13)
        Me.labelEntrySelect.TabIndex = 14
        Me.labelEntrySelect.Text = "Select on entr&y:"
        '
        'comboEntrySelect
        '
        Me.comboEntrySelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboEntrySelect.FormattingEnabled = True
        Me.comboEntrySelect.Location = New System.Drawing.Point(524, 52)
        Me.comboEntrySelect.Name = "comboEntrySelect"
        Me.comboEntrySelect.Size = New System.Drawing.Size(150, 21)
        Me.comboEntrySelect.TabIndex = 15
        '
        'labelPrompt
        '
        Me.labelPrompt.Location = New System.Drawing.Point(404, 81)
        Me.labelPrompt.Name = "labelPrompt"
        Me.labelPrompt.Size = New System.Drawing.Size(116, 13)
        Me.labelPrompt.TabIndex = 16
        Me.labelPrompt.Text = "Promp&t character:"
        '
        'comboPrompt
        '
        Me.comboPrompt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboPrompt.FormattingEnabled = True
        Me.comboPrompt.Location = New System.Drawing.Point(524, 78)
        Me.comboPrompt.Name = "comboPrompt"
        Me.comboPrompt.Size = New System.Drawing.Size(150, 21)
        Me.comboPrompt.TabIndex = 17
        '
        'labelAlignment
        '
        Me.labelAlignment.Location = New System.Drawing.Point(404, 107)
        Me.labelAlignment.Name = "labelAlignment"
        Me.labelAlignment.Size = New System.Drawing.Size(116, 13)
        Me.labelAlignment.TabIndex = 18
        Me.labelAlignment.Text = "Caption ali&gnment:"
        '
        'comboAlignment
        '
        Me.comboAlignment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboAlignment.FormattingEnabled = True
        Me.comboAlignment.Location = New System.Drawing.Point(524, 104)
        Me.comboAlignment.Name = "comboAlignment"
        Me.comboAlignment.Size = New System.Drawing.Size(150, 21)
        Me.comboAlignment.TabIndex = 19
        '
        'labelDarkMode
        '
        Me.labelDarkMode.Location = New System.Drawing.Point(404, 133)
        Me.labelDarkMode.Name = "labelDarkMode"
        Me.labelDarkMode.Size = New System.Drawing.Size(116, 13)
        Me.labelDarkMode.TabIndex = 20
        Me.labelDarkMode.Text = "Dark &mode:"
        '
        'comboDarkMode
        '
        Me.comboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboDarkMode.FormattingEnabled = True
        Me.comboDarkMode.Location = New System.Drawing.Point(524, 130)
        Me.comboDarkMode.Name = "comboDarkMode"
        Me.comboDarkMode.Size = New System.Drawing.Size(150, 21)
        Me.comboDarkMode.TabIndex = 21
        '
        'labelHighContrast
        '
        Me.labelHighContrast.Location = New System.Drawing.Point(404, 159)
        Me.labelHighContrast.Name = "labelHighContrast"
        Me.labelHighContrast.Size = New System.Drawing.Size(116, 13)
        Me.labelHighContrast.TabIndex = 22
        Me.labelHighContrast.Text = "&High contrast:"
        '
        'comboHighContrast
        '
        Me.comboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboHighContrast.FormattingEnabled = True
        Me.comboHighContrast.Location = New System.Drawing.Point(524, 156)
        Me.comboHighContrast.Name = "comboHighContrast"
        Me.comboHighContrast.Size = New System.Drawing.Size(150, 21)
        Me.comboHighContrast.TabIndex = 23
        '
        'checkUnderline
        '
        Me.checkUnderline.Location = New System.Drawing.Point(404, 186)
        Me.checkUnderline.Name = "checkUnderline"
        Me.checkUnderline.Size = New System.Drawing.Size(270, 17)
        Me.checkUnderline.TabIndex = 24
        Me.checkUnderline.Text = "&Underline what can be typed"
        Me.checkUnderline.UseVisualStyleBackColor = True
        '
        'checkInvalidColor
        '
        Me.checkInvalidColor.Location = New System.Drawing.Point(404, 208)
        Me.checkInvalidColor.Name = "checkInvalidColor"
        Me.checkInvalidColor.Size = New System.Drawing.Size(270, 17)
        Me.checkInvalidColor.TabIndex = 25
        Me.checkInvalidColor.Text = "Color for in&valid input"
        Me.checkInvalidColor.UseVisualStyleBackColor = True
        '
        'checkPictures
        '
        Me.checkPictures.Location = New System.Drawing.Point(404, 230)
        Me.checkPictures.Name = "checkPictures"
        Me.checkPictures.Size = New System.Drawing.Size(270, 17)
        Me.checkPictures.TabIndex = 26
        Me.checkPictures.Text = "Pictures &beside invalid input"
        Me.checkPictures.UseVisualStyleBackColor = True
        '
        'checkTabParts
        '
        Me.checkTabParts.Location = New System.Drawing.Point(404, 252)
        Me.checkTabParts.Name = "checkTabParts"
        Me.checkTabParts.Size = New System.Drawing.Size(270, 17)
        Me.checkTabParts.TabIndex = 27
        Me.checkTabParts.Text = "Tab moves bet&ween the parts of a field"
        Me.checkTabParts.UseVisualStyleBackColor = True
        '
        'checkAutoTab
        '
        Me.checkAutoTab.Location = New System.Drawing.Point(404, 274)
        Me.checkAutoTab.Name = "checkAutoTab"
        Me.checkAutoTab.Size = New System.Drawing.Size(270, 17)
        Me.checkAutoTab.TabIndex = 28
        Me.checkAutoTab.Text = "Ne&xt field when a field is complete"
        Me.checkAutoTab.UseVisualStyleBackColor = True
        '
        'checkLocked
        '
        Me.checkLocked.Location = New System.Drawing.Point(404, 296)
        Me.checkLocked.Name = "checkLocked"
        Me.checkLocked.Size = New System.Drawing.Size(270, 17)
        Me.checkLocked.TabIndex = 29
        Me.checkLocked.Text = "&Locked fields"
        Me.checkLocked.UseVisualStyleBackColor = True
        '
        'checkThemes
        '
        Me.checkThemes.Location = New System.Drawing.Point(404, 318)
        Me.checkThemes.Name = "checkThemes"
        Me.checkThemes.Size = New System.Drawing.Size(270, 17)
        Me.checkThemes.TabIndex = 30
        Me.checkThemes.Text = "Windows themes"
        Me.checkThemes.UseVisualStyleBackColor = True
        '
        'labelHint
        '
        Me.labelHint.Location = New System.Drawing.Point(24, 404)
        Me.labelHint.Name = "labelHint"
        Me.labelHint.Size = New System.Drawing.Size(650, 30)
        Me.labelHint.TabIndex = 31
        Me.labelHint.Text = ""
        Me.labelHint.UseMnemonic = False
        '
        'labelValues
        '
        Me.labelValues.Location = New System.Drawing.Point(24, 438)
        Me.labelValues.Name = "labelValues"
        Me.labelValues.Size = New System.Drawing.Size(650, 30)
        Me.labelValues.TabIndex = 32
        Me.labelValues.Text = ""
        Me.labelValues.UseMnemonic = False
        '
        'buttonClose
        '
        Me.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.buttonClose.Location = New System.Drawing.Point(604, 488)
        Me.buttonClose.Name = "buttonClose"
        Me.buttonClose.Size = New System.Drawing.Size(82, 25)
        Me.buttonClose.TabIndex = 33
        Me.buttonClose.Text = "Close"
        Me.buttonClose.UseVisualStyleBackColor = True
        '
        'groupFields
        '
        Me.groupFields.Location = New System.Drawing.Point(12, 6)
        Me.groupFields.Name = "groupFields"
        Me.groupFields.Size = New System.Drawing.Size(364, 364)
        Me.groupFields.TabIndex = 34
        Me.groupFields.TabStop = False
        Me.groupFields.Text = "Fields"
        '
        'groupOptions
        '
        Me.groupOptions.Location = New System.Drawing.Point(388, 6)
        Me.groupOptions.Name = "groupOptions"
        Me.groupOptions.Size = New System.Drawing.Size(298, 364)
        Me.groupOptions.TabIndex = 35
        Me.groupOptions.TabStop = False
        Me.groupOptions.Text = "Options"
        '
        'groupFocus
        '
        Me.groupFocus.Location = New System.Drawing.Point(12, 380)
        Me.groupFocus.Name = "groupFocus"
        Me.groupFocus.Size = New System.Drawing.Size(674, 98)
        Me.groupFocus.TabIndex = 36
        Me.groupFocus.TabStop = False
        Me.groupFocus.Text = "Field with the focus"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.buttonClose
        Me.ClientSize = New System.Drawing.Size(698, 525)
        Me.Controls.Add(Me.maskName)
        Me.Controls.Add(Me.maskPhone)
        Me.Controls.Add(Me.maskZip)
        Me.Controls.Add(Me.maskDate)
        Me.Controls.Add(Me.maskAmount)
        Me.Controls.Add(Me.maskPercent)
        Me.Controls.Add(Me.maskQuantity)
        Me.Controls.Add(Me.maskAddress)
        Me.Controls.Add(Me.maskSerial)
        Me.Controls.Add(Me.maskPin)
        Me.Controls.Add(Me.maskCity)
        Me.Controls.Add(Me.maskFile)
        Me.Controls.Add(Me.labelInputMode)
        Me.Controls.Add(Me.comboInputMode)
        Me.Controls.Add(Me.labelEntrySelect)
        Me.Controls.Add(Me.comboEntrySelect)
        Me.Controls.Add(Me.labelPrompt)
        Me.Controls.Add(Me.comboPrompt)
        Me.Controls.Add(Me.labelAlignment)
        Me.Controls.Add(Me.comboAlignment)
        Me.Controls.Add(Me.labelDarkMode)
        Me.Controls.Add(Me.comboDarkMode)
        Me.Controls.Add(Me.labelHighContrast)
        Me.Controls.Add(Me.comboHighContrast)
        Me.Controls.Add(Me.checkUnderline)
        Me.Controls.Add(Me.checkInvalidColor)
        Me.Controls.Add(Me.checkPictures)
        Me.Controls.Add(Me.checkTabParts)
        Me.Controls.Add(Me.checkAutoTab)
        Me.Controls.Add(Me.checkLocked)
        Me.Controls.Add(Me.checkThemes)
        Me.Controls.Add(Me.labelHint)
        Me.Controls.Add(Me.labelValues)
        Me.Controls.Add(Me.buttonClose)
        Me.Controls.Add(Me.groupFields)
        Me.Controls.Add(Me.groupOptions)
        Me.Controls.Add(Me.groupFocus)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SftMask/OCX - Demo Sample"
        CType(Me.maskName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskPhone, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskZip, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskAmount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskPercent, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskQuantity, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskAddress, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskSerial, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskPin, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskCity, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskFile, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

#End Region

    <STAThread()> Shared Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New Form1())
    End Sub

    '--locate-marker--

    ' what is special about each field, in the order of the fields
    Private Shared ReadOnly hints As String() = {
        "Without a mask, the control is a text box with a built-in caption. The name can have up to 40 characters.",
        "The mask has places for the digits. The area code can't start with 0 or 1.",
        "The last four digits are optional.",
        "Alt+Down or the button opens the calendar. The Tab key moves from the date to the time.",
        "Type +, -, * or / to open the calculator. The up and down arrow keys and buttons change the amount, and faster the longer they are held.",
        "A number from 0 to 100. The control itself keeps the up and down buttons within these limits.",
        "A number from 1 to 5,000 with the group separator of the Windows settings.",
        "Four numbers from 0 to 255. Type a period or press the Tab key to go to the next one.",
        "Letters are turned into capital letters as you type.",
        "Four digits that are not shown.",
        "Type the first letters of a city. The control suggests what was entered before, also in earlier runs of this sample.",
        "Type a folder, such as C:\, to choose from its files and folders, or click the button."
    }

    Private Shared ReadOnly cities As String() = {
        "Amsterdam", "Athens", "Barcelona", "Berlin", "Boston", "Chicago", "Copenhagen", "Dublin", "Hamburg", "Lisbon", "London",
        "Madrid",
        "Melbourne", "Miami", "Milan", "Montreal", "Munich", "New Orleans", "New York", "Oslo", "Paris", "Prague", "Rome", "San Diego",
        "San Francisco", "Seattle", "Stockholm", "Sydney", "Tokyo", "Toronto", "Vancouver", "Vienna", "Zurich"
    }

    Private Const Prompts As String = " _#*"

    Private fields As AxSftMask()
    Private current As AxSftMask        ' the field with the input focus
    Private initialized As Boolean
    Private warning As Icon

    ' Windows Forms doesn't scale ActiveX controls. Their width comes from the design-time state, where it is saved in units
    ' that don't depend on the scaling, so it is right for the monitor, but not for the form's font.
    Protected Overrides Sub ScaleControl(ByVal factor As SizeF, ByVal specified As BoundsSpecified)
        MyBase.ScaleControl(factor, specified)
        Dim toFont As Single
        Using graphics As Graphics = CreateGraphics()
            toFont = 96F / graphics.DpiX
        End Using
        For Each c As Control In Controls
            If TypeOf c Is AxHost Then
                c.SetBounds(CInt(Math.Round(c.Left * factor.Width)), CInt(Math.Round(c.Top * factor.Height)),
                    CInt(Math.Round(c.Width * factor.Width * toFont)), CInt(Math.Round(c.Height * factor.Height)))
            End If
        Next
    End Sub

    Private Sub Form1_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        fields = New AxSftMask() {maskName, maskPhone, maskZip, maskDate, maskAmount, maskPercent, maskQuantity, maskAddress,
            maskSerial, maskPin, maskCity, maskFile}
        For Each field As AxSftMask In fields
            field.DarkMode = SftMaskDarkModeConstants.darkSftMaskAuto
            field.HighContrastMode = SftMaskHighContrastConstants.highContrastSftMaskAuto
            field.ErrorHandling = SftMaskErrorHandlingConstants.errorHandlingSftMaskImmediate
            field.MessageInvalid = "The input is not complete."
            ' the form doesn't have a dark mode, so the captions keep its text color
            field.Caption.ForeColor = CUInt(ColorTranslator.ToWin32(ForeColor))
        Next
        warning = StockIcon.Load(StockIcon.Warning, 16 * maskName.DPI \ 96)

        maskName.Text = "Anna Berg"
        maskPhone.Text = "4075550142"
        maskZip.Text = "32801"
        maskDate.Contents.DateTime = DateTime.Today.AddDays(1).AddHours(9)
        maskAmount.Text = 1234.5.ToString("0.00")
        maskPercent.Text = "25"
        maskQuantity.Text = "10"
        maskAddress.Text = "192168001010"
        maskSerial.Text = "7K2M9"
        ' The entries are saved in a file in the user's application data folder.
        maskCity.AutoComplete.File = "-\Softelvdm\Samples\SftMask OCX\Cities"
        maskCity.AutoComplete.Seed(cities)
        InitOptions()
        maskName.Select()
    End Sub

    Private Sub Form1_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        warning.Dispose()
    End Sub

    Private Sub InitOptions()
        comboInputMode.Items.AddRange(New Object() {"Insert only", "Insert", "Overtype", "Insert on entry", "Overtype on entry",
            "Insert, all fields"})
        comboInputMode.SelectedIndex = CInt(maskName.InputMode)
        comboEntrySelect.Items.AddRange(New Object() {"Unchanged", "Everything", "Input, caret first", "Input, caret last",
            "None, caret first", "None, caret last"})
        comboEntrySelect.SelectedIndex = CInt(SftMaskEntrySelectConstants.entrySftMaskSelectHomeEnd)
        comboPrompt.Items.AddRange(New Object() {"(space)", "_", "#", "*"})
        comboPrompt.SelectedIndex = 1
        comboAlignment.Items.AddRange(New Object() {"Left", "Center", "Right"})
        comboAlignment.SelectedIndex = 0
        comboDarkMode.Items.AddRange(New Object() {"Off", "On", "Auto"})
        comboDarkMode.SelectedIndex = CInt(maskName.DarkMode)
        comboHighContrast.Items.AddRange(New Object() {"Off", "On", "Auto"})
        comboHighContrast.SelectedIndex = CInt(maskName.HighContrastMode)
        checkUnderline.Checked = maskName.PromptUnderline
        checkPictures.Checked = True
        checkTabParts.Checked = True
        checkThemes.Checked = True

        initialized = True
        For Each c As Control In Controls
            If TypeOf c Is ComboBox OrElse TypeOf c Is CheckBox Then
                ApplyOption(c)
            End If
        Next
    End Sub

    Private Sub Option_Changed(ByVal sender As Object, ByVal e As EventArgs) Handles comboInputMode.SelectedIndexChanged,
        comboEntrySelect.SelectedIndexChanged, comboPrompt.SelectedIndexChanged, comboAlignment.SelectedIndexChanged,
        comboDarkMode.SelectedIndexChanged, comboHighContrast.SelectedIndexChanged, checkUnderline.CheckedChanged,
        checkInvalidColor.CheckedChanged, checkPictures.CheckedChanged, checkTabParts.CheckedChanged, checkAutoTab.CheckedChanged,
        checkLocked.CheckedChanged, checkThemes.CheckedChanged
        If initialized Then
            ApplyOption(sender)
        End If
    End Sub

    Private Sub ApplyOption(ByVal [option] As Object)
        For Each field As AxSftMask In fields
            If [option] Is comboInputMode Then
                field.InputMode = CType(comboInputMode.SelectedIndex, SftMaskInputModeConstants)
            ElseIf [option] Is comboEntrySelect Then
                field.EntrySelect = CType(comboEntrySelect.SelectedIndex, SftMaskEntrySelectConstants)
            ElseIf [option] Is comboPrompt Then
                field.PromptChar = Prompts.Substring(comboPrompt.SelectedIndex, 1)
            ElseIf [option] Is comboAlignment Then
                field.Caption.Alignment = CType(comboAlignment.SelectedIndex, SftMaskAlignConstants)
            ElseIf [option] Is comboDarkMode Then
                field.DarkMode = CType(comboDarkMode.SelectedIndex, SftMaskDarkModeConstants)
            ElseIf [option] Is comboHighContrast Then
                field.HighContrastMode = CType(comboHighContrast.SelectedIndex, SftMaskHighContrastConstants)
            ElseIf [option] Is checkUnderline Then
                field.PromptUnderline = checkUnderline.Checked
            ElseIf [option] Is checkPictures Then
                ShowPicture(field, checkPictures.Checked)
            ElseIf [option] Is checkAutoTab Then
                field.AutoTab = checkAutoTab.Checked
            ElseIf [option] Is checkLocked Then
                field.Locked = checkLocked.Checked
            ElseIf [option] Is checkThemes Then
                field.UseThemes = checkThemes.Checked
            End If
            If [option] Is checkInvalidColor OrElse [option] Is comboDarkMode OrElse [option] Is comboHighContrast Then
                SetInvalidColors(field, checkInvalidColor.Checked)
            End If
        Next
        If [option] Is checkTabParts Then
            maskDate.TabAdvance = checkTabParts.Checked
            maskAddress.TabAdvance = checkTabParts.Checked
        End If
    End Sub

    ' The control shows the picture while its contents don't fit the mask.
    Private Sub ShowPicture(ByVal field As AxSftMask, ByVal show As Boolean)
        field.ImageInvalid.Clear()
        If show Then
            field.ImageInvalid.IconHandle = CInt(warning.Handle)
        End If
    End Sub

    ' Colors set by the application are used as given in dark mode too, so there are two for each mode.
    Private Shared Sub SetInvalidColors(ByVal field As AxSftMask, ByVal show As Boolean)
        If Not show Then
            field.BackColorInvalid = field.CtlBackColor
            field.ForeColorInvalid = field.CtlForeColor
        ElseIf field.DarkModeActive Then
            field.BackColorInvalid = Color.FromArgb(84, 32, 32)
            field.ForeColorInvalid = Color.FromArgb(255, 200, 200)
        Else
            field.BackColorInvalid = Color.MistyRose
            field.ForeColorInvalid = Color.DarkRed
        End If
    End Sub

    Private Sub ShowField()
        If current Is Nothing Then
            Return
        End If
        Dim text As String = If(current Is maskPin, "(not shown)", """" & current.TextDisplay & """")
        Dim noLiterals As String = If(current Is maskPin, "(not shown)", """" & current.TextDisplayNoLiterals & """")
        labelHint.Text = hints(Array.IndexOf(fields, current))
        labelValues.Text = "Text: " & text & "    without literals: " & noLiterals & vbLf & If(current.Contents.Valid,
            "The input is valid. ", "The input is not valid. ") & If(current.Insert, "Insert mode.", "Overtype mode.")
    End Sub

    Private Sub buttonClose_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonClose.Click
        Close()
    End Sub

    Private Sub mask_FocusIn(ByVal sender As Object, ByVal e As EventArgs) Handles maskName.FocusIn, maskPhone.FocusIn,
        maskZip.FocusIn, maskDate.FocusIn, maskAmount.FocusIn, maskPercent.FocusIn, maskQuantity.FocusIn, maskAddress.FocusIn,
        maskSerial.FocusIn, maskPin.FocusIn, maskCity.FocusIn, maskFile.FocusIn
        current = CType(sender, AxSftMask)
        ShowField()
    End Sub

    Private Sub mask_Change(ByVal sender As Object, ByVal e As EventArgs) Handles maskName.Change, maskPhone.Change, maskZip.Change,
        maskDate.Change, maskAmount.Change, maskPercent.Change, maskQuantity.Change, maskAddress.Change, maskSerial.Change,
        maskPin.Change, maskCity.Change, maskFile.Change
        If sender Is current Then
            ShowField()
        End If
    End Sub

    Private Sub mask_InputModeUpdate(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_InputModeUpdateEvent) Handles maskName.InputModeUpdate, maskPhone.InputModeUpdate,
        maskZip.InputModeUpdate, maskDate.InputModeUpdate, maskAmount.InputModeUpdate, maskPercent.InputModeUpdate,
        maskQuantity.InputModeUpdate, maskAddress.InputModeUpdate, maskSerial.InputModeUpdate, maskPin.InputModeUpdate,
        maskCity.InputModeUpdate, maskFile.InputModeUpdate
        If sender Is current Then
            ShowField()
        End If
    End Sub

    ' The event is needed only for numbers whose mask has no limits. The counter grows while the button or key is held.
    Private Sub maskAmount_UpDownPress(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_UpDownPressEvent) Handles maskAmount.UpDownPress
        Dim amount As Double

        If e.counter > 0 AndAlso e.counter < 5 Then
            Return
        End If
        If Not Double.TryParse(e.field, amount) Then
            amount = 0
        End If
        Dim increment As Double = If(e.counter > 40, 100, If(e.counter > 20, 10, 1))
        e.field = If(e.up, amount + increment, amount - increment).ToString("0.00")
    End Sub

    Private Sub maskFile_EllipseClicked(ByVal sender As Object, ByVal e As EventArgs) Handles maskFile.EllipseClicked
        Using dialog As OpenFileDialog = New OpenFileDialog()
            If dialog.ShowDialog(Me) = DialogResult.OK Then
                maskFile.Text = dialog.FileName
            End If
        End Using
    End Sub
End Class
