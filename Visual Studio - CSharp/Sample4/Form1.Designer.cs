namespace Sample4
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.sftHelperComponent1 = new Softelvdm.OCXHelper.SftHelperComponent(this.components);
            this.axSftMaskName = new AxSftMaskLib80.AxSftMask();
            this.axSftMaskCompany = new AxSftMaskLib80.AxSftMask();
            this.axSftMaskZIP = new AxSftMaskLib80.AxSftMask();
            this.axSftMaskDate = new AxSftMaskLib80.AxSftMask();
            this.axSftMaskTelephone = new AxSftMaskLib80.AxSftMask();
            this.axSftMaskAmount = new AxSftMaskLib80.AxSftMask();
            this.buttonOK = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.axSftMaskName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.axSftMaskCompany)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.axSftMaskZIP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.axSftMaskDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.axSftMaskTelephone)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.axSftMaskAmount)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(9, 7);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(276, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Powerful Forms with Easy Validation (No Code!)";
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(8, 31);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(476, 46);
            this.label2.TabIndex = 1;
            this.label2.Text = resources.GetString("label2.Text");
            // 
            // axSftMaskName
            // 
            this.axSftMaskName.Location = new System.Drawing.Point(12, 88);
            this.axSftMaskName.Name = "axSftMaskName";
            this.axSftMaskName.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axSftMaskName.OcxState")));
            this.axSftMaskName.Size = new System.Drawing.Size(440, 19);
            this.axSftMaskName.TabIndex = 2;
            // 
            // axSftMaskCompany
            // 
            this.axSftMaskCompany.Location = new System.Drawing.Point(12, 113);
            this.axSftMaskCompany.Name = "axSftMaskCompany";
            this.axSftMaskCompany.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axSftMaskCompany.OcxState")));
            this.axSftMaskCompany.Size = new System.Drawing.Size(440, 19);
            this.axSftMaskCompany.TabIndex = 3;
            // 
            // axSftMaskZIP
            // 
            this.axSftMaskZIP.Location = new System.Drawing.Point(12, 144);
            this.axSftMaskZIP.Name = "axSftMaskZIP";
            this.axSftMaskZIP.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axSftMaskZIP.OcxState")));
            this.axSftMaskZIP.Size = new System.Drawing.Size(179, 19);
            this.axSftMaskZIP.TabIndex = 4;
            this.axSftMaskZIP.CustomValidation += new AxSftMaskLib80._ISftMaskEvents_CustomValidationEventHandler(this.axSftMaskZIP_CustomValidation);
            // 
            // axSftMaskDate
            // 
            this.axSftMaskDate.Location = new System.Drawing.Point(240, 144);
            this.axSftMaskDate.Name = "axSftMaskDate";
            this.axSftMaskDate.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axSftMaskDate.OcxState")));
            this.axSftMaskDate.Size = new System.Drawing.Size(212, 19);
            this.axSftMaskDate.TabIndex = 5;
            // 
            // axSftMaskTelephone
            // 
            this.axSftMaskTelephone.Location = new System.Drawing.Point(12, 173);
            this.axSftMaskTelephone.Name = "axSftMaskTelephone";
            this.axSftMaskTelephone.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axSftMaskTelephone.OcxState")));
            this.axSftMaskTelephone.Size = new System.Drawing.Size(212, 19);
            this.axSftMaskTelephone.TabIndex = 6;
            // 
            // axSftMaskAmount
            // 
            this.axSftMaskAmount.Location = new System.Drawing.Point(12, 202);
            this.axSftMaskAmount.Name = "axSftMaskAmount";
            this.axSftMaskAmount.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axSftMaskAmount.OcxState")));
            this.axSftMaskAmount.Size = new System.Drawing.Size(212, 19);
            this.axSftMaskAmount.TabIndex = 7;
            // 
            // buttonOK
            // 
            this.buttonOK.Location = new System.Drawing.Point(282, 269);
            this.buttonOK.Name = "buttonOK";
            this.buttonOK.Size = new System.Drawing.Size(96, 28);
            this.buttonOK.TabIndex = 8;
            this.buttonOK.Text = "Save";
            this.buttonOK.UseVisualStyleBackColor = true;
            this.buttonOK.Click += new System.EventHandler(this.buttonOK_Click);
            // 
            // buttonCancel
            // 
            this.buttonCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonCancel.Location = new System.Drawing.Point(386, 269);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(96, 28);
            this.buttonCancel.TabIndex = 9;
            this.buttonCancel.Text = "Cancel";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.buttonCancel_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonCancel;
            this.ClientSize = new System.Drawing.Size(494, 308);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonOK);
            this.Controls.Add(this.axSftMaskAmount);
            this.Controls.Add(this.axSftMaskTelephone);
            this.Controls.Add(this.axSftMaskDate);
            this.Controls.Add(this.axSftMaskZIP);
            this.Controls.Add(this.axSftMaskCompany);
            this.Controls.Add(this.axSftMaskName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Softel vdm, Inc. - Sample 4";
            ((System.ComponentModel.ISupportInitialize)(this.axSftMaskName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.axSftMaskCompany)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.axSftMaskZIP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.axSftMaskDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.axSftMaskTelephone)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.axSftMaskAmount)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private Softelvdm.OCXHelper.SftHelperComponent sftHelperComponent1;
        private AxSftMaskLib80.AxSftMask axSftMaskName;
        private AxSftMaskLib80.AxSftMask axSftMaskCompany;
        private AxSftMaskLib80.AxSftMask axSftMaskZIP;
        private AxSftMaskLib80.AxSftMask axSftMaskDate;
        private AxSftMaskLib80.AxSftMask axSftMaskTelephone;
        private AxSftMaskLib80.AxSftMask axSftMaskAmount;
        private System.Windows.Forms.Button buttonOK;
        private System.Windows.Forms.Button buttonCancel;
    }
}

