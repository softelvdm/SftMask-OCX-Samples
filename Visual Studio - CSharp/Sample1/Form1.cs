using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;

using SftMaskLib80;
using AxSftMaskLib80;
using Softelvdm.OLEConvert;

namespace Sample1
{
	/// <summary>
	/// Summary description for Form1.
	/// </summary>
	public class Form1 : System.Windows.Forms.Form
	{
        public System.Windows.Forms.Button Command1;
        public System.Windows.Forms.Label Label2;
        public System.Windows.Forms.Label Label1;
        private AxSftMaskLib80.AxSftMask SftMaskToday;
        private AxSftMaskLib80.AxSftMask SftMaskPSWD;
        private AxSftMaskLib80.AxSftMask SftMaskIPAddr;
        private AxSftMaskLib80.AxSftMask SftMaskAmount;
        private AxSftMaskLib80.AxSftMask SftMaskPercent;
        private AxSftMaskLib80.AxSftMask SftMaskTime;
        private AxSftMaskLib80.AxSftMask SftMaskSSN;
        private AxSftMaskLib80.AxSftMask SftMaskPhone;
        private Softelvdm.OCXHelper.SftHelperComponent sftHelperComponent1;
        private System.ComponentModel.IContainer components;

		public Form1()
		{
			//
			// Required for Windows Form Designer support
			//
			InitializeComponent();

			//
			// TODO: Add any constructor code after InitializeComponent call
			//
		}

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		protected override void Dispose( bool disposing )
		{
			if( disposing )
			{
				if (components != null) 
				{
					components.Dispose();
				}
			}
			base.Dispose( disposing );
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
            this.Command1 = new System.Windows.Forms.Button();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.sftHelperComponent1 = new Softelvdm.OCXHelper.SftHelperComponent(this.components);
            this.SftMaskToday = new AxSftMaskLib80.AxSftMask();
            this.SftMaskPSWD = new AxSftMaskLib80.AxSftMask();
            this.SftMaskIPAddr = new AxSftMaskLib80.AxSftMask();
            this.SftMaskAmount = new AxSftMaskLib80.AxSftMask();
            this.SftMaskPercent = new AxSftMaskLib80.AxSftMask();
            this.SftMaskTime = new AxSftMaskLib80.AxSftMask();
            this.SftMaskSSN = new AxSftMaskLib80.AxSftMask();
            this.SftMaskPhone = new AxSftMaskLib80.AxSftMask();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskToday)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskPSWD)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskIPAddr)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskPercent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskTime)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskSSN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskPhone)).BeginInit();
            this.SuspendLayout();
            // 
            // Command1
            // 
            this.Command1.BackColor = System.Drawing.SystemColors.Control;
            this.Command1.Cursor = System.Windows.Forms.Cursors.Default;
            this.Command1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Command1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.Command1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Command1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Command1.Location = new System.Drawing.Point(563, 12);
            this.Command1.Name = "Command1";
            this.Command1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Command1.Size = new System.Drawing.Size(100, 28);
            this.Command1.TabIndex = 32;
            this.Command1.Text = "Close";
            this.Command1.UseVisualStyleBackColor = false;
            this.Command1.Click += new System.EventHandler(this.Command1_Click);
            // 
            // Label2
            // 
            this.Label2.BackColor = System.Drawing.SystemColors.Control;
            this.Label2.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label2.Location = new System.Drawing.Point(308, 122);
            this.Label2.Name = "Label2";
            this.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label2.Size = new System.Drawing.Size(264, 90);
            this.Label2.TabIndex = 27;
            this.Label2.Text = "You can enter signed values up to 99,999.99 in the above field.  You can access t" +
    "he popup calculator by typing +, -, * or /";
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.SystemColors.Control;
            this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label1.Location = new System.Drawing.Point(7, 20);
            this.Label1.Name = "Label1";
            this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label1.Size = new System.Drawing.Size(537, 56);
            this.Label1.TabIndex = 22;
            this.Label1.Text = "This example shows various input fields, all created using SftMask/OCX, demonstra" +
    "ting the power and flexibility of this control.";
            // 
            // SftMaskToday
            // 
            this.SftMaskToday.Location = new System.Drawing.Point(10, 175);
            this.SftMaskToday.Name = "SftMaskToday";
            this.SftMaskToday.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMaskToday.OcxState")));
            this.SftMaskToday.Size = new System.Drawing.Size(380, 20);
            this.SftMaskToday.TabIndex = 36;
            // 
            // SftMaskPSWD
            // 
            this.SftMaskPSWD.Location = new System.Drawing.Point(308, 231);
            this.SftMaskPSWD.Name = "SftMaskPSWD";
            this.SftMaskPSWD.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMaskPSWD.OcxState")));
            this.SftMaskPSWD.Size = new System.Drawing.Size(330, 20);
            this.SftMaskPSWD.TabIndex = 38;
            // 
            // SftMaskIPAddr
            // 
            this.SftMaskIPAddr.Location = new System.Drawing.Point(308, 277);
            this.SftMaskIPAddr.Name = "SftMaskIPAddr";
            this.SftMaskIPAddr.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMaskIPAddr.OcxState")));
            this.SftMaskIPAddr.Size = new System.Drawing.Size(330, 34);
            this.SftMaskIPAddr.TabIndex = 40;
            // 
            // SftMaskAmount
            // 
            this.SftMaskAmount.Location = new System.Drawing.Point(308, 83);
            this.SftMaskAmount.Name = "SftMaskAmount";
            this.SftMaskAmount.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMaskAmount.OcxState")));
            this.SftMaskAmount.Size = new System.Drawing.Size(330, 20);
            this.SftMaskAmount.TabIndex = 34;
            this.SftMaskAmount.UpDownPress += new AxSftMaskLib80._ISftMaskEvents_UpDownPressEventHandler(this.SftMaskAmount_UpDownPress);
            // 
            // SftMaskPercent
            // 
            this.SftMaskPercent.Location = new System.Drawing.Point(124, 277);
            this.SftMaskPercent.Name = "SftMaskPercent";
            this.SftMaskPercent.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMaskPercent.OcxState")));
            this.SftMaskPercent.Size = new System.Drawing.Size(168, 34);
            this.SftMaskPercent.TabIndex = 39;
            // 
            // SftMaskTime
            // 
            this.SftMaskTime.Location = new System.Drawing.Point(10, 231);
            this.SftMaskTime.Name = "SftMaskTime";
            this.SftMaskTime.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMaskTime.OcxState")));
            this.SftMaskTime.Size = new System.Drawing.Size(380, 20);
            this.SftMaskTime.TabIndex = 37;
            // 
            // SftMaskSSN
            // 
            this.SftMaskSSN.Location = new System.Drawing.Point(10, 120);
            this.SftMaskSSN.Name = "SftMaskSSN";
            this.SftMaskSSN.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMaskSSN.OcxState")));
            this.SftMaskSSN.Size = new System.Drawing.Size(380, 20);
            this.SftMaskSSN.TabIndex = 35;
            // 
            // SftMaskPhone
            // 
            this.SftMaskPhone.Location = new System.Drawing.Point(10, 83);
            this.SftMaskPhone.Name = "SftMaskPhone";
            this.SftMaskPhone.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMaskPhone.OcxState")));
            this.SftMaskPhone.Size = new System.Drawing.Size(380, 20);
            this.SftMaskPhone.TabIndex = 33;
            // 
            // Form1
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(6, 15);
            this.CancelButton = this.Command1;
            this.ClientSize = new System.Drawing.Size(675, 343);
            this.Controls.Add(this.SftMaskToday);
            this.Controls.Add(this.SftMaskPSWD);
            this.Controls.Add(this.SftMaskIPAddr);
            this.Controls.Add(this.SftMaskAmount);
            this.Controls.Add(this.SftMaskPercent);
            this.Controls.Add(this.SftMaskTime);
            this.Controls.Add(this.SftMaskSSN);
            this.Controls.Add(this.SftMaskPhone);
            this.Controls.Add(this.Command1);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.Label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Text = "Softel vdm, Inc. - Sample 1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskToday)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskPSWD)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskIPAddr)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskPercent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskTime)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskSSN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskPhone)).EndInit();
            this.ResumeLayout(false);

        }
		#endregion

		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main() 
		{
			Application.Run(new Form1());
		}
        //--locate-marker--

        private void Form1_Load(object sender, System.EventArgs e)
        {
            foreach (Control c in Controls) {
                AxSftMaskLib80.AxSftMask mask = c as AxSftMaskLib80.AxSftMask;
                if (mask != null) {
                    mask.DarkMode = SftMaskLib80.SftMaskDarkModeConstants.darkSftMaskAuto; // follow the Windows dark mode setting
                    mask.HighContrastMode = SftMaskLib80.SftMaskHighContrastConstants.highContrastSftMaskAuto; // follow the Windows High Contrast setting
                }
            }

            SftMaskPhone.Text = "9415058600"; // our phone number
            SftMaskPhone.EntrySelect = SftMaskEntrySelectConstants.entrySftMaskSelectHome; // set the input location
            SftMaskSSN.Text = "444-12-1111"; // a social security number
            SftMaskToday.Contents.DateTime = System.DateTime.Now; // set today's date
            SftMaskTime.Contents.DateTime = System.DateTime.Now;
            SftMaskPercent.Contents.set_Value(0, 50); // start with 50 percent
            SftMaskAmount.Text = "199";
            SftMaskIPAddr.Text = "209.61.201.49";
        }

        private void Command1_Click(object sender, System.EventArgs e)
        {
            Application.Exit();
        }

        private void SftMaskAmount_UpDownPress(object sender, AxSftMaskLib80._ISftMaskEvents_UpDownPressEvent e)
        {
            double amount;
            double increment;
            if (e.counter == 0 || e.counter > 5) {
                amount = Convert.ToDouble(e.field);
                increment = 0.01;
                if (e.counter > 14) increment = 0.1;
                if (e.counter > 23) increment = 1;
                if (e.counter > 52) increment = 10;
                if (e.up)
                    amount = amount + increment;
                else
                    amount = amount - increment;
                if (amount > 99999.99) amount = 99999.99;
                if (amount < -99999.99) amount = -99999.99;
                e.field = amount.ToString("N2");
               
            }
        }
	}
}
