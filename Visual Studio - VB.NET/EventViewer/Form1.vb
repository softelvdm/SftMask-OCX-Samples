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
    Friend WithEvents maskAmount As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskDate As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskPart As AxSftMaskLib80.AxSftMask
    Friend WithEvents labelHelp As System.Windows.Forms.Label
    Friend WithEvents checkMouseMove As System.Windows.Forms.CheckBox
    Friend WithEvents checkCalculator As System.Windows.Forms.CheckBox
    Friend WithEvents buttonClear As System.Windows.Forms.Button
    Friend WithEvents listEvents As System.Windows.Forms.ListView
    Friend WithEvents columnEvent As System.Windows.Forms.ColumnHeader
    Friend WithEvents columnData As System.Windows.Forms.ColumnHeader
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.maskAmount = New AxSftMaskLib80.AxSftMask()
        Me.maskDate = New AxSftMaskLib80.AxSftMask()
        Me.maskPart = New AxSftMaskLib80.AxSftMask()
        Me.labelHelp = New System.Windows.Forms.Label()
        Me.checkMouseMove = New System.Windows.Forms.CheckBox()
        Me.checkCalculator = New System.Windows.Forms.CheckBox()
        Me.buttonClear = New System.Windows.Forms.Button()
        Me.listEvents = New System.Windows.Forms.ListView()
        Me.columnEvent = New System.Windows.Forms.ColumnHeader()
        Me.columnData = New System.Windows.Forms.ColumnHeader()
        CType(Me.maskAmount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskPart, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'maskAmount
        '
        Me.maskAmount.Location = New System.Drawing.Point(12, 12)
        Me.maskAmount.Name = "maskAmount"
        Me.maskAmount.OcxState = CType(resources.GetObject("maskAmount.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskAmount.Size = New System.Drawing.Size(340, 22)
        Me.maskAmount.TabIndex = 0
        '
        'maskDate
        '
        Me.maskDate.Location = New System.Drawing.Point(12, 42)
        Me.maskDate.Name = "maskDate"
        Me.maskDate.OcxState = CType(resources.GetObject("maskDate.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskDate.Size = New System.Drawing.Size(340, 22)
        Me.maskDate.TabIndex = 1
        '
        'maskPart
        '
        Me.maskPart.Location = New System.Drawing.Point(12, 72)
        Me.maskPart.Name = "maskPart"
        Me.maskPart.OcxState = CType(resources.GetObject("maskPart.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskPart.Size = New System.Drawing.Size(340, 22)
        Me.maskPart.TabIndex = 2
        '
        'labelHelp
        '
        Me.labelHelp.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelHelp.Location = New System.Drawing.Point(12, 104)
        Me.labelHelp.Name = "labelHelp"
        Me.labelHelp.Size = New System.Drawing.Size(530, 84)
        Me.labelHelp.TabIndex = 3
        Me.labelHelp.Text = ""
        '
        'checkMouseMove
        '
        Me.checkMouseMove.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkMouseMove.Location = New System.Drawing.Point(558, 14)
        Me.checkMouseMove.Name = "checkMouseMove"
        Me.checkMouseMove.Size = New System.Drawing.Size(230, 17)
        Me.checkMouseMove.TabIndex = 4
        Me.checkMouseMove.Text = "Log &mouse movement"
        Me.checkMouseMove.UseVisualStyleBackColor = True
        '
        'checkCalculator
        '
        Me.checkCalculator.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkCalculator.Location = New System.Drawing.Point(558, 36)
        Me.checkCalculator.Name = "checkCalculator"
        Me.checkCalculator.Size = New System.Drawing.Size(230, 17)
        Me.checkCalculator.TabIndex = 5
        Me.checkCalculator.Text = "&Keep the calculator closed"
        Me.checkCalculator.UseVisualStyleBackColor = True
        '
        'buttonClear
        '
        Me.buttonClear.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonClear.Location = New System.Drawing.Point(558, 64)
        Me.buttonClear.Name = "buttonClear"
        Me.buttonClear.Size = New System.Drawing.Size(92, 25)
        Me.buttonClear.TabIndex = 6
        Me.buttonClear.Text = "&Clear Events"
        Me.buttonClear.UseVisualStyleBackColor = True
        '
        'listEvents
        '
        Me.listEvents.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.listEvents.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.columnEvent, Me.columnData})
        Me.listEvents.FullRowSelect = True
        Me.listEvents.HideSelection = False
        Me.listEvents.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable
        Me.listEvents.Location = New System.Drawing.Point(12, 196)
        Me.listEvents.Name = "listEvents"
        Me.listEvents.Size = New System.Drawing.Size(776, 302)
        Me.listEvents.TabIndex = 7
        Me.listEvents.UseCompatibleStateImageBehavior = False
        Me.listEvents.View = System.Windows.Forms.View.Details
        '
        'columnEvent
        '
        Me.columnEvent.Text = "Event"
        Me.columnEvent.Width = 340
        '
        'columnData
        '
        Me.columnData.Text = "Event Data"
        Me.columnData.Width = 415
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 510)
        Me.Controls.Add(Me.maskAmount)
        Me.Controls.Add(Me.maskDate)
        Me.Controls.Add(Me.maskPart)
        Me.Controls.Add(Me.labelHelp)
        Me.Controls.Add(Me.checkMouseMove)
        Me.Controls.Add(Me.checkCalculator)
        Me.Controls.Add(Me.buttonClear)
        Me.Controls.Add(Me.listEvents)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SftMask/OCX - Event Viewer"
        CType(Me.maskAmount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskPart, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

#End Region

    <STAThread()> Shared Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New Form1())
    End Sub

    '--locate-marker--

    Private Shared ReadOnly partNumbers As String() = {"AB-1001", "AB-1002", "AC-2040", "BX-0815", "BX-0900", "CD-3141"}

    Private lastEvent As String = ""        ' the last event logged, so repeated events are collapsed
    Private lastEventRepeated As Boolean
    Private newPart As Integer = 9000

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
        For Each field As AxSftMask In New AxSftMask() {maskAmount, maskDate, maskPart}
            field.DarkMode = SftMaskDarkModeConstants.darkSftMaskAuto
            field.HighContrastMode = SftMaskHighContrastConstants.highContrastSftMaskAuto
            field.PromptUnderline = True
            ' the form doesn't have a dark mode, so the captions keep its text color
            field.Caption.ForeColor = CUInt(ColorTranslator.ToWin32(ForeColor))
        Next
        maskAmount.Text = 125.5.ToString("0.00")
        maskDate.Contents.DateTime = DateTime.Today
        maskPart.Text = "BX-0815"
        ' The entries are saved in a file in the user's application data folder.
        maskPart.AutoComplete.File = "-\Softelvdm\Samples\SftMask OCX\Parts"
        maskPart.AutoComplete.Seed(partNumbers)

        SizeColumns()
        labelHelp.Text = "The events of the three fields are listed below with their arguments." & vbLf &
            ("- Type +, -, * or / in the amount to open the calculator. Amounts over 10,000 are refused." & vbLf) &
            ("- Press Alt+Down in the date to open the calendar, and go to other months." & vbLf) &
            ("- Type a letter in the part number for suggestions. The last one and the button enter a new number." & vbLf) &
            "- Type characters that a field doesn't accept, and paste text."
        ClearEvents()
    End Sub

    ' The control asks for the next amount because its mask has no limits. The counter grows while the button or key is held.
    Private Function NextAmount(ByVal text As String, ByVal up As Boolean, ByVal counter As Integer) As String
        Dim amount As Double = 0
        If counter > 0 AndAlso counter < 5 Then
            Return text
        End If
        If Not Double.TryParse(text, amount) Then
            amount = 0
        End If
        Dim increment As Double = If(counter > 40, 100, If(counter > 20, 10, 1))
        Return If(up, amount + increment, amount - increment).ToString("0.00")
    End Function

    Private Sub SetNewPartNumber()
        newPart += 1
        maskPart.Text = "ZZ-" & newPart.ToString()
    End Sub

    Private Sub SizeColumns()
        columnEvent.Width = listEvents.ClientSize.Width * 45 \ 100
        columnData.Width = listEvents.ClientSize.Width - columnEvent.Width
    End Sub

    Private Sub listEvents_Resize(ByVal sender As Object, ByVal e As EventArgs) Handles listEvents.Resize
        If listEvents.IsHandleCreated Then
            listEvents.BeginInvoke(New MethodInvoker(AddressOf SizeColumns))        ' once the list has its new size
        End If
    End Sub

    Private Sub AddEvent(ByVal title As String, ByVal data As String)
        If Not listEvents.IsHandleCreated Then
            Return        ' while the form is created
        End If
        If lastEvent = title Then
            If lastEventRepeated Then
                Return
            End If
            lastEventRepeated = True
            data = "Additional " & title & " events ... now suppressed"
        Else
            lastEvent = title
            lastEventRepeated = False
        End If
        Dim item As ListViewItem = listEvents.Items.Add(title)
        item.SubItems.Add(data)
        listEvents.SelectedItems.Clear()
        item.Selected = True
        item.EnsureVisible()
    End Sub

    ' Lists an event of a field with its arguments, the text of the field and what this sample does about it.
    Private Sub LogEvent(ByVal sender As Object, ByVal name As String, Optional ByVal data As String = "",
        Optional ByVal text As String = "", Optional ByVal note As String = "")
        Dim title As String = If(sender Is maskAmount, "Amount.", If(sender Is maskDate, "Date.", "Part Number.")) & name
        If text.Length > 0 Then
            title &= (" (" & text & ")")
        End If
        If note.Length > 0 Then
            title &= (" - " & note)
        End If
        AddEvent(title, data)
    End Sub

    Private Sub ClearEvents()
        listEvents.Items.Clear()
        lastEvent = ""
        lastEventRepeated = False
    End Sub

    Private Sub buttonClear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonClear.Click
        ClearEvents()
    End Sub

    ' The events left out here are for OLE drag & drop.

    Private Sub mask_FocusIn(ByVal sender As Object, ByVal e As EventArgs) Handles maskAmount.FocusIn, maskDate.FocusIn,
        maskPart.FocusIn
        LogEvent(sender, "FocusIn")
    End Sub

    Private Sub mask_FocusOut(ByVal sender As Object, ByVal e As EventArgs) Handles maskAmount.FocusOut, maskDate.FocusOut,
        maskPart.FocusOut
        LogEvent(sender, "FocusOut")
    End Sub

    Private Sub mask_Change(ByVal sender As Object, ByVal e As EventArgs) Handles maskAmount.Change, maskDate.Change, maskPart.Change
        LogEvent(sender, "Change", "", CType(sender, AxSftMask).Text)
    End Sub

    Private Sub mask_ValidationError(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_ValidationErrorEvent) Handles maskAmount.ValidationError, maskDate.ValidationError,
        maskPart.ValidationError
        LogEvent(sender, "ValidationError", "Text=" & e.text & " Failure=" & CType(e.failure, SftMaskFailureConstants).ToString() &
            " KeyAscii=" & e.keyAscii & " InvalidPos=" & e.invalidPos)
    End Sub

    Private Sub mask_CustomValidation(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_CustomValidationEvent) Handles maskAmount.CustomValidation, maskDate.CustomValidation,
        maskPart.CustomValidation
        Dim amount As Double = 0
        If sender Is maskAmount AndAlso Double.TryParse(maskAmount.Text, amount) Then
            e.cancel = amount > 10000
        End If
        LogEvent(sender, "CustomValidation", "Cancel=" & e.cancel, "", If(e.cancel, "over 10,000, refused", ""))
    End Sub

    Private Sub mask_UpDownPress(ByVal sender As Object, ByVal e As _ISftMaskEvents_UpDownPressEvent) Handles maskAmount.UpDownPress,
        maskDate.UpDownPress, maskPart.UpDownPress
        LogEvent(sender, "UpDownPress", "Up=" & e.up & " FieldStart=" & e.fieldStart & " FieldEnd=" & e.fieldEnd & " Counter=" &
            e.counter & " Field=" & e.field)
        e.field = NextAmount(e.field, e.up, e.counter)
    End Sub

    Private Sub mask_UpDownHandled(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_UpDownHandledEvent) Handles maskAmount.UpDownHandled, maskDate.UpDownHandled, maskPart.UpDownHandled
        LogEvent(sender, "UpDownHandled", "Up=" & e.up)
    End Sub

    Private Sub mask_InvokingCalculator(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_InvokingCalculatorEvent) Handles maskAmount.InvokingCalculator, maskDate.InvokingCalculator,
        maskPart.InvokingCalculator
        LogEvent(sender, "InvokingCalculator", "KeyAscii=" & e.keyAscii, "", If(checkCalculator.Checked, "refused", ""))
        If checkCalculator.Checked Then
            e.keyAscii = 0
        End If
    End Sub

    Private Sub mask_DropDown(ByVal sender As Object, ByVal e As _ISftMaskEvents_DropDownEvent) Handles maskAmount.DropDown,
        maskDate.DropDown, maskPart.DropDown
        LogEvent(sender, "DropDown", "Status=" & CType(e.status, SftMaskDropDownConstants).ToString())
    End Sub

    Private Sub mask_UpdateMonth(ByVal sender As Object, ByVal e As _ISftMaskEvents_UpdateMonthEvent) Handles maskAmount.UpdateMonth,
        maskDate.UpdateMonth, maskPart.UpdateMonth
        LogEvent(sender, "UpdateMonth", "Dt=" & e.dt.ToShortDateString())
        ' the last days of the months are bold
        Dim month As DateTime = New DateTime(e.dt.Year, e.dt.Month, 1)
        For i As Integer = 1 To 3
            maskDate.Calendar.BoldDate = month.AddMonths(i).AddDays(-1)
        Next
    End Sub

    Private Sub mask_CalendarKeyDown(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_CalendarKeyDownEvent) Handles maskAmount.CalendarKeyDown, maskDate.CalendarKeyDown,
        maskPart.CalendarKeyDown
        LogEvent(sender, "CalendarKeyDown", "KeyCode=0x" & e.keyCode.ToString("X2") & " Shift=" & e.shift)
    End Sub

    Private Sub mask_CalendarKeyPress(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_CalendarKeyPressEvent) Handles maskAmount.CalendarKeyPress, maskDate.CalendarKeyPress,
        maskPart.CalendarKeyPress
        LogEvent(sender, "CalendarKeyPress", "KeyAscii=" & e.keyAscii)
    End Sub

    Private Sub mask_CalendarKeyUp(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_CalendarKeyUpEvent) Handles maskAmount.CalendarKeyUp, maskDate.CalendarKeyUp, maskPart.CalendarKeyUp
        LogEvent(sender, "CalendarKeyUp", "KeyCode=0x" & e.keyCode.ToString("X2") & " Shift=" & e.shift)
    End Sub

    Private Sub mask_CalculatorKeyDown(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_CalculatorKeyDownEvent) Handles maskAmount.CalculatorKeyDown, maskDate.CalculatorKeyDown,
        maskPart.CalculatorKeyDown
        LogEvent(sender, "CalculatorKeyDown", "KeyCode=0x" & e.keyCode.ToString("X2") & " Shift=" & e.shift)
    End Sub

    Private Sub mask_CalculatorKeyPress(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_CalculatorKeyPressEvent) Handles maskAmount.CalculatorKeyPress, maskDate.CalculatorKeyPress,
        maskPart.CalculatorKeyPress
        LogEvent(sender, "CalculatorKeyPress", "KeyAscii=" & e.keyAscii)
    End Sub

    Private Sub mask_CalculatorKeyUp(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_CalculatorKeyUpEvent) Handles maskAmount.CalculatorKeyUp, maskDate.CalculatorKeyUp,
        maskPart.CalculatorKeyUp
        LogEvent(sender, "CalculatorKeyUp", "KeyCode=0x" & e.keyCode.ToString("X2") & " Shift=" & e.shift)
    End Sub

    Private Sub mask_Matching(ByVal sender As Object, ByVal e As _ISftMaskEvents_MatchingEvent) Handles maskAmount.Matching,
        maskDate.Matching, maskPart.Matching
        LogEvent(sender, "Matching", "Text=" & e.text & " EntryText=" & e.entryText & " Accept=" & e.accept)
    End Sub

    Private Sub mask_MatchAddCustomItems(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_MatchAddCustomItemsEvent) Handles maskAmount.MatchAddCustomItems, maskDate.MatchAddCustomItems,
        maskPart.MatchAddCustomItems
        LogEvent(sender, "MatchAddCustomItems", "Count=" & e.count)
        If sender Is maskPart Then
            maskPart.AutoComplete.AddBottom("New part number", 1)
        End If
    End Sub

    Private Sub mask_MatchAccept(ByVal sender As Object, ByVal e As _ISftMaskEvents_MatchAcceptEvent) Handles maskAmount.MatchAccept,
        maskDate.MatchAccept, maskPart.MatchAccept
        LogEvent(sender, "MatchAccept", "Text=" & e.text & " EntryText=" & e.entryText & " Accept=" & e.accept)
    End Sub

    Private Sub mask_MatchCustom(ByVal sender As Object, ByVal e As _ISftMaskEvents_MatchCustomEvent) Handles maskAmount.MatchCustom,
        maskDate.MatchCustom, maskPart.MatchCustom
        LogEvent(sender, "MatchCustom", "Text=" & e.text & " EntryText=" & e.entryText & " EntryType=" & e.entryType)
        SetNewPartNumber()
    End Sub

    Private Sub mask_EllipseClicked(ByVal sender As Object, ByVal e As EventArgs) Handles maskAmount.EllipseClicked,
        maskDate.EllipseClicked, maskPart.EllipseClicked
        LogEvent(sender, "EllipseClicked")
        SetNewPartNumber()
    End Sub

    Private Sub mask_PrePaste(ByVal sender As Object, ByVal e As _ISftMaskEvents_PrePasteEvent) Handles maskAmount.PrePaste,
        maskDate.PrePaste, maskPart.PrePaste
        LogEvent(sender, "PrePaste", "Text=" & e.text)
    End Sub

    Private Sub mask_InputModeUpdate(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_InputModeUpdateEvent) Handles maskAmount.InputModeUpdate, maskDate.InputModeUpdate,
        maskPart.InputModeUpdate
        LogEvent(sender, "InputModeUpdate", "InsertMode=" & e.insertMode)
    End Sub

    Private Sub mask_KeyDownEvent(ByVal sender As Object, ByVal e As _ISftMaskEvents_KeyDownEvent) Handles maskAmount.KeyDownEvent,
        maskDate.KeyDownEvent, maskPart.KeyDownEvent
        LogEvent(sender, "KeyDown", "KeyCode=0x" & e.keyCode.ToString("X2") & " Shift=" & e.shift)
    End Sub

    Private Sub mask_KeyPressEvent(ByVal sender As Object, ByVal e As _ISftMaskEvents_KeyPressEvent) Handles maskAmount.KeyPressEvent,
        maskDate.KeyPressEvent, maskPart.KeyPressEvent
        LogEvent(sender, "KeyPress", "KeyAscii=" & e.keyAscii)
    End Sub

    Private Sub mask_KeyUpEvent(ByVal sender As Object, ByVal e As _ISftMaskEvents_KeyUpEvent) Handles maskAmount.KeyUpEvent,
        maskDate.KeyUpEvent, maskPart.KeyUpEvent
        LogEvent(sender, "KeyUp", "KeyCode=0x" & e.keyCode.ToString("X2") & " Shift=" & e.shift)
    End Sub

    Private Sub mask_MouseDownEvent(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_MouseDownEvent) Handles maskAmount.MouseDownEvent, maskDate.MouseDownEvent, maskPart.MouseDownEvent
        LogEvent(sender, "MouseDown", "Button=" & e.button & " Shift=" & e.shift & " xPos=" & e.xPos & " yPos=" & e.yPos)
    End Sub

    Private Sub mask_MouseUpEvent(ByVal sender As Object, ByVal e As _ISftMaskEvents_MouseUpEvent) Handles maskAmount.MouseUpEvent,
        maskDate.MouseUpEvent, maskPart.MouseUpEvent
        LogEvent(sender, "MouseUp", "Button=" & e.button & " Shift=" & e.shift & " xPos=" & e.xPos & " yPos=" & e.yPos)
    End Sub

    Private Sub mask_MouseDblClk(ByVal sender As Object, ByVal e As _ISftMaskEvents_MouseDblClkEvent) Handles maskAmount.MouseDblClk,
        maskDate.MouseDblClk, maskPart.MouseDblClk
        LogEvent(sender, "MouseDblClk", "Button=" & e.button & " Shift=" & e.shift & " xPos=" & e.xPos & " yPos=" & e.yPos)
    End Sub

    Private Sub mask_MouseMoveEvent(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_MouseMoveEvent) Handles maskAmount.MouseMoveEvent, maskDate.MouseMoveEvent, maskPart.MouseMoveEvent
        If Not checkMouseMove.Checked Then
            Return
        End If
        LogEvent(sender, "MouseMove", "Button=" & e.button & " Shift=" & e.shift & " xPos=" & e.xPos & " yPos=" & e.yPos)
    End Sub

    Private Sub mask_SizeChange(ByVal sender As Object, ByVal e As EventArgs) Handles maskAmount.SizeChange, maskDate.SizeChange,
        maskPart.SizeChange
        LogEvent(sender, "SizeChange")
    End Sub

    Private Sub mask_DarkModeChange(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_DarkModeChangeEvent) Handles maskAmount.DarkModeChange, maskDate.DarkModeChange,
        maskPart.DarkModeChange
        LogEvent(sender, "DarkModeChange", "Active=" & e.active)
    End Sub

    Private Sub mask_HighContrastChange(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_HighContrastChangeEvent) Handles maskAmount.HighContrastChange, maskDate.HighContrastChange,
        maskPart.HighContrastChange
        LogEvent(sender, "HighContrastChange", "Active=" & e.active)
    End Sub

    Private Sub mask_DPIChanged(ByVal sender As Object, ByVal e As _ISftMaskEvents_DPIChangedEvent) Handles maskAmount.DPIChanged,
        maskDate.DPIChanged, maskPart.DPIChanged
        LogEvent(sender, "DPIChanged", "DPI=" & e.dPI)
    End Sub
End Class
