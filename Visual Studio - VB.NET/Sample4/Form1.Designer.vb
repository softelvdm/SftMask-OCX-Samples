<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.SftHelperComponent1 = New Softelvdm.OCXHelper.SftHelperComponent(Me.components)
        Me.buttonCancel = New System.Windows.Forms.Button
        Me.buttonOK = New System.Windows.Forms.Button
        Me.axSftMaskAmount = New AxSftMaskLib80.AxSftMask
        Me.axSftMaskTelephone = New AxSftMaskLib80.AxSftMask
        Me.axSftMaskDate = New AxSftMaskLib80.AxSftMask
        Me.axSftMaskZIP = New AxSftMaskLib80.AxSftMask
        Me.axSftMaskCompany = New AxSftMaskLib80.AxSftMask
        Me.label2 = New System.Windows.Forms.Label
        Me.axSftMaskName = New AxSftMaskLib80.AxSftMask
        Me.label1 = New System.Windows.Forms.Label
        CType(Me.axSftMaskAmount, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.axSftMaskTelephone, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.axSftMaskDate, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.axSftMaskZIP, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.axSftMaskCompany, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.axSftMaskName, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'buttonCancel
        '
        Me.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.buttonCancel.Location = New System.Drawing.Point(376, 258)
        Me.buttonCancel.Name = "buttonCancel"
        Me.buttonCancel.Size = New System.Drawing.Size(96, 28)
        Me.buttonCancel.TabIndex = 19
        Me.buttonCancel.Text = "Cancel"
        Me.buttonCancel.UseVisualStyleBackColor = True
        '
        'buttonOK
        '
        Me.buttonOK.Location = New System.Drawing.Point(274, 258)
        Me.buttonOK.Name = "buttonOK"
        Me.buttonOK.Size = New System.Drawing.Size(96, 28)
        Me.buttonOK.TabIndex = 18
        Me.buttonOK.Text = "Save"
        Me.buttonOK.UseVisualStyleBackColor = True
        '
        'axSftMaskAmount
        '
        Me.axSftMaskAmount.Location = New System.Drawing.Point(8, 199)
        Me.axSftMaskAmount.Name = "axSftMaskAmount"
        Me.axSftMaskAmount.OcxState = CType(resources.GetObject("axSftMaskAmount.OcxState"), System.Windows.Forms.AxHost.State)
        Me.axSftMaskAmount.Size = New System.Drawing.Size(212, 19)
        Me.axSftMaskAmount.TabIndex = 17
        '
        'axSftMaskTelephone
        '
        Me.axSftMaskTelephone.Location = New System.Drawing.Point(8, 170)
        Me.axSftMaskTelephone.Name = "axSftMaskTelephone"
        Me.axSftMaskTelephone.OcxState = CType(resources.GetObject("axSftMaskTelephone.OcxState"), System.Windows.Forms.AxHost.State)
        Me.axSftMaskTelephone.Size = New System.Drawing.Size(212, 19)
        Me.axSftMaskTelephone.TabIndex = 16
        '
        'axSftMaskDate
        '
        Me.axSftMaskDate.Location = New System.Drawing.Point(236, 141)
        Me.axSftMaskDate.Name = "axSftMaskDate"
        Me.axSftMaskDate.OcxState = CType(resources.GetObject("axSftMaskDate.OcxState"), System.Windows.Forms.AxHost.State)
        Me.axSftMaskDate.Size = New System.Drawing.Size(212, 19)
        Me.axSftMaskDate.TabIndex = 15
        '
        'axSftMaskZIP
        '
        Me.axSftMaskZIP.Location = New System.Drawing.Point(8, 141)
        Me.axSftMaskZIP.Name = "axSftMaskZIP"
        Me.axSftMaskZIP.OcxState = CType(resources.GetObject("axSftMaskZIP.OcxState"), System.Windows.Forms.AxHost.State)
        Me.axSftMaskZIP.Size = New System.Drawing.Size(179, 19)
        Me.axSftMaskZIP.TabIndex = 14
        '
        'axSftMaskCompany
        '
        Me.axSftMaskCompany.Location = New System.Drawing.Point(8, 110)
        Me.axSftMaskCompany.Name = "axSftMaskCompany"
        Me.axSftMaskCompany.OcxState = CType(resources.GetObject("axSftMaskCompany.OcxState"), System.Windows.Forms.AxHost.State)
        Me.axSftMaskCompany.Size = New System.Drawing.Size(440, 19)
        Me.axSftMaskCompany.TabIndex = 13
        '
        'label2
        '
        Me.label2.Location = New System.Drawing.Point(4, 28)
        Me.label2.Name = "label2"
        Me.label2.Size = New System.Drawing.Size(476, 46)
        Me.label2.TabIndex = 11
        Me.label2.Text = resources.GetString("label2.Text")
        '
        'axSftMaskName
        '
        Me.axSftMaskName.Location = New System.Drawing.Point(8, 85)
        Me.axSftMaskName.Name = "axSftMaskName"
        Me.axSftMaskName.OcxState = CType(resources.GetObject("axSftMaskName.OcxState"), System.Windows.Forms.AxHost.State)
        Me.axSftMaskName.Size = New System.Drawing.Size(440, 19)
        Me.axSftMaskName.TabIndex = 12
        '
        'label1
        '
        Me.label1.AutoSize = True
        Me.label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.label1.Location = New System.Drawing.Point(5, 4)
        Me.label1.Name = "label1"
        Me.label1.Size = New System.Drawing.Size(276, 13)
        Me.label1.TabIndex = 10
        Me.label1.Text = "Powerful Forms with Easy Validation (No Code!)"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.buttonCancel
        Me.ClientSize = New System.Drawing.Size(484, 298)
        Me.Controls.Add(Me.buttonCancel)
        Me.Controls.Add(Me.buttonOK)
        Me.Controls.Add(Me.axSftMaskAmount)
        Me.Controls.Add(Me.axSftMaskTelephone)
        Me.Controls.Add(Me.axSftMaskDate)
        Me.Controls.Add(Me.axSftMaskZIP)
        Me.Controls.Add(Me.axSftMaskCompany)
        Me.Controls.Add(Me.label2)
        Me.Controls.Add(Me.axSftMaskName)
        Me.Controls.Add(Me.label1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "Softel vdm, Inc. - Sample 4"
        CType(Me.axSftMaskAmount, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.axSftMaskTelephone, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.axSftMaskDate, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.axSftMaskZIP, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.axSftMaskCompany, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.axSftMaskName, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents SftHelperComponent1 As Softelvdm.OCXHelper.SftHelperComponent
    Private WithEvents buttonCancel As System.Windows.Forms.Button
    Private WithEvents buttonOK As System.Windows.Forms.Button
    Private WithEvents axSftMaskAmount As AxSftMaskLib80.AxSftMask
    Private WithEvents axSftMaskTelephone As AxSftMaskLib80.AxSftMask
    Private WithEvents axSftMaskDate As AxSftMaskLib80.AxSftMask
    Private WithEvents axSftMaskZIP As AxSftMaskLib80.AxSftMask
    Private WithEvents axSftMaskCompany As AxSftMaskLib80.AxSftMask
    Private WithEvents label2 As System.Windows.Forms.Label
    Private WithEvents axSftMaskName As AxSftMaskLib80.AxSftMask
    Private WithEvents label1 As System.Windows.Forms.Label

End Class
