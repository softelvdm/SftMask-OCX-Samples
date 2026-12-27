' SftMask/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftMask-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftMask-OCX-8.0-reference.txt - see AGENTS.md.

Option Explicit On

Imports System.Collections.Generic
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
    Friend WithEvents listCustomers As System.Windows.Forms.ListView
    Friend WithEvents columnName As System.Windows.Forms.ColumnHeader
    Friend WithEvents columnCity As System.Windows.Forms.ColumnHeader
    Friend WithEvents columnCredit As System.Windows.Forms.ColumnHeader
    Friend WithEvents maskName As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskPhone As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskEmail As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskCity As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskState As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskZip As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskSince As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskCredit As AxSftMaskLib80.AxSftMask
    Friend WithEvents maskDiscount As AxSftMaskLib80.AxSftMask
    Friend WithEvents labelMessage As System.Windows.Forms.Label
    Friend WithEvents buttonNew As System.Windows.Forms.Button
    Friend WithEvents buttonDelete As System.Windows.Forms.Button
    Friend WithEvents buttonSave As System.Windows.Forms.Button
    Friend WithEvents buttonUndo As System.Windows.Forms.Button
    Friend WithEvents groupCustomer As System.Windows.Forms.GroupBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.listCustomers = New System.Windows.Forms.ListView()
        Me.columnName = New System.Windows.Forms.ColumnHeader()
        Me.columnCity = New System.Windows.Forms.ColumnHeader()
        Me.columnCredit = New System.Windows.Forms.ColumnHeader()
        Me.maskName = New AxSftMaskLib80.AxSftMask()
        Me.maskPhone = New AxSftMaskLib80.AxSftMask()
        Me.maskEmail = New AxSftMaskLib80.AxSftMask()
        Me.maskCity = New AxSftMaskLib80.AxSftMask()
        Me.maskState = New AxSftMaskLib80.AxSftMask()
        Me.maskZip = New AxSftMaskLib80.AxSftMask()
        Me.maskSince = New AxSftMaskLib80.AxSftMask()
        Me.maskCredit = New AxSftMaskLib80.AxSftMask()
        Me.maskDiscount = New AxSftMaskLib80.AxSftMask()
        Me.labelMessage = New System.Windows.Forms.Label()
        Me.buttonNew = New System.Windows.Forms.Button()
        Me.buttonDelete = New System.Windows.Forms.Button()
        Me.buttonSave = New System.Windows.Forms.Button()
        Me.buttonUndo = New System.Windows.Forms.Button()
        Me.groupCustomer = New System.Windows.Forms.GroupBox()
        CType(Me.maskName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskPhone, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskEmail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskCity, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskState, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskZip, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskSince, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskCredit, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.maskDiscount, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'listCustomers
        '
        Me.listCustomers.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.columnName, Me.columnCity, Me.columnCredit})
        Me.listCustomers.FullRowSelect = True
        Me.listCustomers.HideSelection = False
        Me.listCustomers.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable
        Me.listCustomers.Location = New System.Drawing.Point(12, 12)
        Me.listCustomers.Name = "listCustomers"
        Me.listCustomers.Size = New System.Drawing.Size(330, 322)
        Me.listCustomers.TabIndex = 0
        Me.listCustomers.UseCompatibleStateImageBehavior = False
        Me.listCustomers.View = System.Windows.Forms.View.Details
        '
        'columnName
        '
        Me.columnName.Text = "Name"
        Me.columnName.Width = 120
        '
        'columnCity
        '
        Me.columnCity.Text = "City"
        Me.columnCity.Width = 100
        '
        'columnCredit
        '
        Me.columnCredit.Text = "Credit Limit"
        Me.columnCredit.Width = 90
        '
        'maskName
        '
        Me.maskName.Location = New System.Drawing.Point(380, 28)
        Me.maskName.Name = "maskName"
        Me.maskName.OcxState = CType(resources.GetObject("maskName.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskName.Size = New System.Drawing.Size(350, 22)
        Me.maskName.TabIndex = 1
        '
        'maskPhone
        '
        Me.maskPhone.Location = New System.Drawing.Point(380, 57)
        Me.maskPhone.Name = "maskPhone"
        Me.maskPhone.OcxState = CType(resources.GetObject("maskPhone.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskPhone.Size = New System.Drawing.Size(350, 22)
        Me.maskPhone.TabIndex = 2
        '
        'maskEmail
        '
        Me.maskEmail.Location = New System.Drawing.Point(380, 86)
        Me.maskEmail.Name = "maskEmail"
        Me.maskEmail.OcxState = CType(resources.GetObject("maskEmail.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskEmail.Size = New System.Drawing.Size(350, 22)
        Me.maskEmail.TabIndex = 3
        '
        'maskCity
        '
        Me.maskCity.Location = New System.Drawing.Point(380, 115)
        Me.maskCity.Name = "maskCity"
        Me.maskCity.OcxState = CType(resources.GetObject("maskCity.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskCity.Size = New System.Drawing.Size(350, 22)
        Me.maskCity.TabIndex = 4
        '
        'maskState
        '
        Me.maskState.Location = New System.Drawing.Point(380, 144)
        Me.maskState.Name = "maskState"
        Me.maskState.OcxState = CType(resources.GetObject("maskState.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskState.Size = New System.Drawing.Size(350, 22)
        Me.maskState.TabIndex = 5
        '
        'maskZip
        '
        Me.maskZip.Location = New System.Drawing.Point(380, 173)
        Me.maskZip.Name = "maskZip"
        Me.maskZip.OcxState = CType(resources.GetObject("maskZip.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskZip.Size = New System.Drawing.Size(350, 22)
        Me.maskZip.TabIndex = 6
        '
        'maskSince
        '
        Me.maskSince.Location = New System.Drawing.Point(380, 202)
        Me.maskSince.Name = "maskSince"
        Me.maskSince.OcxState = CType(resources.GetObject("maskSince.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskSince.Size = New System.Drawing.Size(350, 22)
        Me.maskSince.TabIndex = 7
        '
        'maskCredit
        '
        Me.maskCredit.Location = New System.Drawing.Point(380, 231)
        Me.maskCredit.Name = "maskCredit"
        Me.maskCredit.OcxState = CType(resources.GetObject("maskCredit.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskCredit.Size = New System.Drawing.Size(350, 22)
        Me.maskCredit.TabIndex = 8
        '
        'maskDiscount
        '
        Me.maskDiscount.Location = New System.Drawing.Point(380, 260)
        Me.maskDiscount.Name = "maskDiscount"
        Me.maskDiscount.OcxState = CType(resources.GetObject("maskDiscount.OcxState"), System.Windows.Forms.AxHost.State)
        Me.maskDiscount.Size = New System.Drawing.Size(350, 22)
        Me.maskDiscount.TabIndex = 9
        '
        'labelMessage
        '
        Me.labelMessage.Location = New System.Drawing.Point(380, 294)
        Me.labelMessage.Name = "labelMessage"
        Me.labelMessage.Size = New System.Drawing.Size(372, 30)
        Me.labelMessage.TabIndex = 10
        Me.labelMessage.Text = ""
        Me.labelMessage.UseMnemonic = False
        '
        'buttonNew
        '
        Me.buttonNew.Location = New System.Drawing.Point(12, 346)
        Me.buttonNew.Name = "buttonNew"
        Me.buttonNew.Size = New System.Drawing.Size(92, 25)
        Me.buttonNew.TabIndex = 11
        Me.buttonNew.Text = "Ne&w"
        Me.buttonNew.UseVisualStyleBackColor = True
        '
        'buttonDelete
        '
        Me.buttonDelete.Location = New System.Drawing.Point(112, 346)
        Me.buttonDelete.Name = "buttonDelete"
        Me.buttonDelete.Size = New System.Drawing.Size(92, 25)
        Me.buttonDelete.TabIndex = 12
        Me.buttonDelete.Text = "&Delete"
        Me.buttonDelete.UseVisualStyleBackColor = True
        '
        'buttonSave
        '
        Me.buttonSave.Location = New System.Drawing.Point(576, 346)
        Me.buttonSave.Name = "buttonSave"
        Me.buttonSave.Size = New System.Drawing.Size(92, 25)
        Me.buttonSave.TabIndex = 13
        Me.buttonSave.Text = "&Save"
        Me.buttonSave.UseVisualStyleBackColor = True
        '
        'buttonUndo
        '
        Me.buttonUndo.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.buttonUndo.Location = New System.Drawing.Point(676, 346)
        Me.buttonUndo.Name = "buttonUndo"
        Me.buttonUndo.Size = New System.Drawing.Size(92, 25)
        Me.buttonUndo.TabIndex = 14
        Me.buttonUndo.Text = "&Undo"
        Me.buttonUndo.UseVisualStyleBackColor = True
        '
        'groupCustomer
        '
        Me.groupCustomer.Location = New System.Drawing.Point(358, 6)
        Me.groupCustomer.Name = "groupCustomer"
        Me.groupCustomer.Size = New System.Drawing.Size(410, 328)
        Me.groupCustomer.TabIndex = 15
        Me.groupCustomer.TabStop = False
        Me.groupCustomer.Text = "Customer"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AcceptButton = Me.buttonSave
        Me.CancelButton = Me.buttonUndo
        Me.ClientSize = New System.Drawing.Size(780, 383)
        Me.Controls.Add(Me.listCustomers)
        Me.Controls.Add(Me.maskName)
        Me.Controls.Add(Me.maskPhone)
        Me.Controls.Add(Me.maskEmail)
        Me.Controls.Add(Me.maskCity)
        Me.Controls.Add(Me.maskState)
        Me.Controls.Add(Me.maskZip)
        Me.Controls.Add(Me.maskSince)
        Me.Controls.Add(Me.maskCredit)
        Me.Controls.Add(Me.maskDiscount)
        Me.Controls.Add(Me.labelMessage)
        Me.Controls.Add(Me.buttonNew)
        Me.Controls.Add(Me.buttonDelete)
        Me.Controls.Add(Me.buttonSave)
        Me.Controls.Add(Me.buttonUndo)
        Me.Controls.Add(Me.groupCustomer)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.MaximizeBox = False
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SftMask/OCX - Data Entry"
        CType(Me.maskName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskPhone, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskEmail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskCity, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskState, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskZip, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskSince, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskCredit, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.maskDiscount, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

#End Region

    <STAThread()> Shared Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New Form1())
    End Sub

    '--locate-marker--

    Private Const NameField As Integer = 0, CityField As Integer = 3, SinceField As Integer = 6, CreditField As Integer = 7,
        DiscountField As Integer = 8, FieldCount As Integer = 9

    Private Class Customer
        Public Values As String()        ' the text of each field, except the date
        Public Since As DateTime
        Public Sub New(ByVal texts As String(), ByVal [date] As DateTime)
            Values = texts
            Since = [date]
        End Sub
    End Class

    Private ReadOnly customers As List(Of Customer) = New List(Of Customer) From {
        New Customer(New String() {"Anna Berg", "4075550142", "anna.berg@contoso.com", "Orlando", "FL", "32801", "", "25000", "5"},
        New DateTime(2014, 3, 17)),
        New Customer(New String() {"Joan Keller", "3125550177", "joan.keller@contoso.com", "Chicago", "IL", "606111203", "", "40000",
        "10"}, New DateTime(2009, 10, 1)),
        New Customer(New String() {"Li Wei", "4155550109", "li.wei@fabrikam.com", "San Francisco", "CA", "94105", "", "15000", "0"},
        New DateTime(2021, 6, 8)),
        New Customer(New String() {"Marco Silva", "3055550166", "marco.silva@fabrikam.com", "Miami", "FL", "33130", "", "8000", "0"},
        New DateTime(2023, 1, 23)),
        New Customer(New String() {"Maria Rossi", "6175550121", "maria.rossi@northwind.com", "Boston", "MA", "021103007", "", "60000",
        "12"}, New DateTime(2006, 5, 30)),
        New Customer(New String() {"Omar Haddad", "3135550188", "omar.haddad@northwind.com", "Detroit", "MI", "48226", "", "12000",
        "3"}, New DateTime(2018, 11, 12)),
        New Customer(New String() {"Priya Nair", "2065550134", "priya.nair@contoso.com", "Seattle", "WA", "98101", "", "30000", "8"},
        New DateTime(2016, 8, 4)),
        New Customer(New String() {"Tom Becker", "5125550155", "tom.becker@contoso.com", "Austin", "TX", "78701", "", "5000", "0"},
        New DateTime(2025, 2, 14))
    }

    ' the messages for fields that are empty and for fields with wrong input
    Private Shared ReadOnly emptyMessages As String() = {
        "Enter the name of the customer.", "Enter a phone number.", "Enter an e-mail address.", "", "", "",
        "Enter the date of the first order.", "Enter a credit limit.", "Enter a discount, or 0 for none."
    }
    Private Shared ReadOnly invalidMessages As String() = {
        "", "A phone number has ten digits.", "An e-mail address looks like name@example.com.", "",
        "Enter the two letters of a state, such as FL.",
        "A ZIP code has five or nine digits.", "Enter a date that isn't in the future.", "The credit limit can be up to 100,000.",
        "The discount can be up to 25 percent."
    }

    Private Shared ReadOnly cities As String() = {
        "Atlanta", "Austin", "Baltimore", "Boston", "Charlotte", "Chicago", "Cleveland", "Columbus", "Dallas", "Denver", "Detroit",
        "El Paso",
        "Fort Worth", "Houston", "Jacksonville", "Las Vegas", "Los Angeles", "Miami", "Milwaukee", "Minneapolis", "Nashville",
        "New Orleans",
        "New York", "Oklahoma City", "Orlando", "Philadelphia", "Phoenix", "Pittsburgh", "Portland", "Sacramento", "Salt Lake City",
        "San Antonio", "San Diego", "San Francisco", "San Jose", "Seattle", "St. Louis", "Tampa", "Washington"
    }

    Private Const States As String = " AL AK AZ AR CA CO CT DE DC FL GA HI ID IL IN IA KS KY LA ME MD MA MI MN MS MO MT NE NV NH NJ NM NY NC ND OH OK OR PA RI SC SD TN TX UT VT VA WA WV WI WY "

    Private fields As AxSftMask()
    Private required As Icon, missing As Icon, wrong As Icon
    Private current As Integer = -1        ' the customer shown, or -1 for a new one
    Private changed As Boolean
    Private loading As Boolean        ' true while the sample fills the fields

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
        fields = New AxSftMask() {maskName, maskPhone, maskEmail, maskCity, maskState, maskZip, maskSince, maskCredit, maskDiscount}
        Dim size As Integer = 16 * maskName.DPI \ 96
        required = StockIcon.Load(StockIcon.Information, size)
        missing = StockIcon.Load(StockIcon.Warning, size)
        wrong = StockIcon.Load(StockIcon.Error, size)
        loading = True
        For i As Integer = 0 To FieldCount - 1
            Dim field As AxSftMask = fields(i)
            field.DarkMode = SftMaskDarkModeConstants.darkSftMaskAuto
            field.HighContrastMode = SftMaskHighContrastConstants.highContrastSftMaskAuto
            ' the form doesn't have a dark mode, so the captions keep its text color
            field.Caption.ForeColor = CUInt(ColorTranslator.ToWin32(ForeColor))

            ' the control shows one of these pictures while something is wrong, and its message as a tooltip
            field.ImageRequired.IconHandle = CInt(required.Handle)
            field.MessageRequired = emptyMessages(i)
            field.ImageEmpty.IconHandle = CInt(missing.Handle)
            field.MessageEmpty = emptyMessages(i)
            field.ImageInvalid.IconHandle = CInt(wrong.Handle)
            field.MessageInvalid = invalidMessages(i)
        Next
        maskSince.Calendar.FirstDate = New DateTime(1990, 1, 1)
        maskSince.Calendar.LastDate = DateTime.Today
        ' The entries are saved in a file in the user's application data folder.
        maskCity.AutoComplete.File = "-\Softelvdm\Samples\SftMask OCX\Customer Cities"
        maskCity.AutoComplete.Seed(cities)

        Dim width As Integer = listCustomers.ClientSize.Width - SystemInformation.VerticalScrollBarWidth
        columnName.Width = width * 38 \ 100
        columnCity.Width = width * 34 \ 100
        columnCredit.Width = width - columnName.Width - columnCity.Width
        columnCredit.TextAlign = HorizontalAlignment.Right
        For Each customer As Customer In customers
            Dim item As ListViewItem = listCustomers.Items.Add("")
            item.SubItems.Add("")
            item.SubItems.Add("")
            ShowInList(item, customer)
        Next
        loading = False
        SelectInList(0)
    End Sub

    Private Sub Form1_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        required.Dispose()
        missing.Dispose()
        wrong.Dispose()
    End Sub

    Private Sub ShowInList(ByVal item As ListViewItem, ByVal customer As Customer)
        item.Text = customer.Values(NameField)
        item.SubItems(1).Text = customer.Values(CityField)
        item.SubItems(2).Text = NumberIn(customer.Values(CreditField)).ToString("C0")
    End Sub

    Private Sub SelectInList(ByVal index As Integer)
        Dim item As ListViewItem = listCustomers.Items(index)
        item.Selected = True
        item.Focused = True
        item.EnsureVisible()
    End Sub

    Private Shared Function NumberIn(ByVal text As String) As Double
        Dim number As Double = 0
        Double.TryParse(text, number)
        Return number
    End Function

    ' Shows a customer, or empty fields for a new one.
    Private Sub ShowCustomer(ByVal index As Integer)
        loading = True
        current = index
        For i As Integer = 0 To FieldCount - 1
            If i <> SinceField Then
                fields(i).Text = If(index >= 0, customers(index).Values(i), If(i = CreditField OrElse i = DiscountField, "0", ""))
            End If
        Next
        If index >= 0 Then
            maskSince.Contents.DateTime = customers(index).Since
        Else
            maskSince.Text = ""
        End If
        ShowDate()
        loading = False
        SetChanged(False)
    End Sub

    ' While the date doesn't have the input focus, it is shown in the long format.
    Private Sub ShowDate()
        maskSince.FormattedText = If(maskSince.Contents.Valid, maskSince.Contents.DateTime.ToLongDateString(), "")
    End Sub

    ' The customer that is changed has to be saved before another one can be chosen.
    Private Sub SetChanged(ByVal value As Boolean)
        changed = value
        buttonSave.Enabled = changed
        buttonUndo.Enabled = changed
        listCustomers.Enabled = Not changed
        buttonNew.Enabled = Not changed
        buttonDelete.Enabled = Not changed AndAlso current >= 0
        labelMessage.Text = If(changed, "Save or undo the changes to choose another customer.", "")
    End Sub

    Private Function ProblemOf(ByVal field As AxSftMask) As String
        Return If(field.Contents.Empty, field.MessageEmpty, field.MessageInvalid)
    End Function

    Private Sub listCustomers_SelectedIndexChanged(ByVal sender As Object,
        ByVal e As EventArgs) Handles listCustomers.SelectedIndexChanged
        If Not loading AndAlso listCustomers.SelectedIndices.Count > 0 Then
            ShowCustomer(listCustomers.SelectedIndices(0))
        End If
    End Sub

    Private Sub buttonNew_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonNew.Click
        loading = True
        listCustomers.SelectedItems.Clear()
        loading = False
        ShowCustomer(-1)
        maskName.Focus()
        labelMessage.Text = "Enter the new customer. Fields with the blue picture are required."
    End Sub

    Private Sub buttonDelete_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonDelete.Click
        Dim index As Integer = current
        Dim question As String = "Delete " & customers(index).Values(NameField) & "?"
        If MessageBox.Show(Me, question, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) <> DialogResult.Yes Then
            Return
        End If
        customers.RemoveAt(index)
        listCustomers.Items.RemoveAt(index)
        If customers.Count > 0 Then
            SelectInList(Math.Min(index, customers.Count - 1))
        Else
            ShowCustomer(-1)
        End If
    End Sub

    Private Sub buttonSave_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonSave.Click
        ' go to the first field that isn't right
        For Each field As AxSftMask In fields
            If Not field.Contents.Valid Then
                field.Focus()
                labelMessage.Text = ProblemOf(field)
                Return
            End If
        Next

        Dim values As String() = New String(FieldCount - 1) {}
        For i As Integer = 0 To FieldCount - 1
            values(i) = fields(i).Text
        Next
        Dim customer As Customer = New Customer(values, maskSince.Contents.DateTime)
        loading = True
        If current < 0 Then
            current = customers.Count
            customers.Add(customer)
            Dim line As ListViewItem = listCustomers.Items.Add("")
            line.SubItems.Add("")
            line.SubItems.Add("")
        Else
            customers(current) = customer
        End If
        ShowInList(listCustomers.Items(current), customer)
        SelectInList(current)
        loading = False
        SetChanged(False)
        labelMessage.Text = values(NameField) & " was saved."
        listCustomers.Focus()
    End Sub

    Private Sub buttonUndo_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonUndo.Click
        ShowCustomer(current)
        If current >= 0 Then
            listCustomers.Focus()
        Else
            maskName.Focus()
        End If
    End Sub

    Private Sub mask_Change(ByVal sender As Object, ByVal e As EventArgs) Handles maskName.Change, maskPhone.Change, maskEmail.Change,
        maskCity.Change, maskState.Change, maskZip.Change, maskSince.Change, maskCredit.Change, maskDiscount.Change
        If Not loading AndAlso Not changed Then
            SetChanged(True)
        End If
    End Sub

    ' With delayed error handling, the control shows a picture for wrong input as soon as the application asks whether it is valid.
    Private Sub mask_FocusOut(ByVal sender As Object, ByVal e As EventArgs) Handles maskName.FocusOut, maskPhone.FocusOut,
        maskEmail.FocusOut, maskCity.FocusOut, maskState.FocusOut, maskZip.FocusOut, maskSince.FocusOut, maskCredit.FocusOut,
        maskDiscount.FocusOut
        Dim field As AxSftMask = CType(sender, AxSftMask)

        If loading OrElse Not changed Then
            Return
        End If
        labelMessage.Text = If(field.Contents.Valid, "", ProblemOf(field))
        If field Is maskSince Then
            ShowDate()
        End If
    End Sub

    ' What the masks can't check
    Private Sub mask_CustomValidation(ByVal sender As Object,
        ByVal e As _ISftMaskEvents_CustomValidationEvent) Handles maskName.CustomValidation, maskPhone.CustomValidation,
        maskEmail.CustomValidation, maskCity.CustomValidation, maskState.CustomValidation, maskZip.CustomValidation,
        maskSince.CustomValidation, maskCredit.CustomValidation, maskDiscount.CustomValidation
        If sender Is maskEmail Then
            e.cancel = Not IsEmail(maskEmail.Text)
        ElseIf sender Is maskState Then
            e.cancel = Not maskState.Contents.Empty AndAlso Not States.Contains(" " & maskState.Text & " ")
        End If
    End Sub

    Private Shared Function IsEmail(ByVal text As String) As Boolean
        Dim at As Integer = text.IndexOf("@"c)
        Return at > 0 AndAlso text.IndexOf("."c, at) > at + 1 AndAlso Not text.EndsWith(".") AndAlso Not text.Contains(" ") AndAlso
            text.IndexOf("@"c, at + 1) < 0
    End Function

    ' Phone numbers can be pasted in any format, such as +1 407-555-0142.
    Private Sub maskPhone_PrePaste(ByVal sender As Object, ByVal e As _ISftMaskEvents_PrePasteEvent) Handles maskPhone.PrePaste
        Dim digits As String = ""
        For Each c As Char In e.text
            If Char.IsDigit(c) Then
                digits &= c
            End If
        Next
        e.text = If(digits.Length = 11 AndAlso digits.StartsWith("1"), digits.Substring(1), digits)
    End Sub
End Class
