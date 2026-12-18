using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;

using AxSftMaskLib80;
using SftMaskLib80;
using Softelvdm.OLEConvert;

namespace Sample3
{
	/// <summary>
	/// Summary description for Form1.
	/// </summary>
	public class Form1 : System.Windows.Forms.Form
	{
        private AxSftMaskLib80.AxSftMask SftMaskDate;
        private AxSftMaskLib80.AxSftMask SftMaskCapt;
        private AxSftMaskLib80.AxSftMask SftMaskB;
        private AxSftMaskLib80.AxSftMask SftMaskT;
        private AxSftMaskLib80.AxSftMask SftMaskR;
        private AxSftMaskLib80.AxSftMask SftMaskL;
        public System.Windows.Forms.Button Command1;
        public System.Windows.Forms.Label Label3;
        public System.Windows.Forms.Label Label2;
        public System.Windows.Forms.Label Label1;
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
            this.SftMaskDate = new AxSftMaskLib80.AxSftMask();
            this.SftMaskCapt = new AxSftMaskLib80.AxSftMask();
            this.SftMaskB = new AxSftMaskLib80.AxSftMask();
            this.SftMaskT = new AxSftMaskLib80.AxSftMask();
            this.SftMaskR = new AxSftMaskLib80.AxSftMask();
            this.SftMaskL = new AxSftMaskLib80.AxSftMask();
            this.Command1 = new System.Windows.Forms.Button();
            this.Label3 = new System.Windows.Forms.Label();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.sftHelperComponent1 = new Softelvdm.OCXHelper.SftHelperComponent(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskCapt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskB)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskT)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskL)).BeginInit();
            this.SuspendLayout();
            // 
            // SftMaskDate
            // 
            this.SftMaskDate.Location = new System.Drawing.Point(158, 359);
            this.SftMaskDate.Name = "SftMaskDate";
            this.SftMaskDate.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMaskDate.OcxState")));
            this.SftMaskDate.Size = new System.Drawing.Size(188, 37);
            this.SftMaskDate.TabIndex = 29;
            // 
            // SftMaskCapt
            // 
            this.SftMaskCapt.Location = new System.Drawing.Point(8, 271);
            this.SftMaskCapt.Name = "SftMaskCapt";
            this.SftMaskCapt.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMaskCapt.OcxState")));
            this.SftMaskCapt.Size = new System.Drawing.Size(330, 23);
            this.SftMaskCapt.TabIndex = 27;
            // 
            // SftMaskB
            // 
            this.SftMaskB.Location = new System.Drawing.Point(236, 149);
            this.SftMaskB.Name = "SftMaskB";
            this.SftMaskB.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMaskB.OcxState")));
            this.SftMaskB.Size = new System.Drawing.Size(134, 34);
            this.SftMaskB.TabIndex = 25;
            // 
            // SftMaskT
            // 
            this.SftMaskT.Location = new System.Drawing.Point(26, 149);
            this.SftMaskT.Name = "SftMaskT";
            this.SftMaskT.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMaskT.OcxState")));
            this.SftMaskT.Size = new System.Drawing.Size(132, 34);
            this.SftMaskT.TabIndex = 24;
            // 
            // SftMaskR
            // 
            this.SftMaskR.Location = new System.Drawing.Point(210, 96);
            this.SftMaskR.Name = "SftMaskR";
            this.SftMaskR.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMaskR.OcxState")));
            this.SftMaskR.Size = new System.Drawing.Size(176, 20);
            this.SftMaskR.TabIndex = 23;
            // 
            // SftMaskL
            // 
            this.SftMaskL.Location = new System.Drawing.Point(8, 96);
            this.SftMaskL.Name = "SftMaskL";
            this.SftMaskL.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMaskL.OcxState")));
            this.SftMaskL.Size = new System.Drawing.Size(177, 20);
            this.SftMaskL.TabIndex = 21;
            // 
            // Command1
            // 
            this.Command1.BackColor = System.Drawing.SystemColors.Control;
            this.Command1.Cursor = System.Windows.Forms.Cursors.Default;
            this.Command1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Command1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.Command1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Command1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Command1.Location = new System.Drawing.Point(464, 9);
            this.Command1.Name = "Command1";
            this.Command1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Command1.Size = new System.Drawing.Size(100, 28);
            this.Command1.TabIndex = 20;
            this.Command1.Text = "Close";
            this.Command1.UseVisualStyleBackColor = false;
            this.Command1.Click += new System.EventHandler(this.Command1_Click);
            // 
            // Label3
            // 
            this.Label3.BackColor = System.Drawing.SystemColors.Control;
            this.Label3.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label3.Location = new System.Drawing.Point(8, 323);
            this.Label3.Name = "Label3";
            this.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label3.Size = new System.Drawing.Size(561, 27);
            this.Label3.TabIndex = 28;
            this.Label3.Text = "And you can use the caption to draw attention to an input field.";
            // 
            // Label2
            // 
            this.Label2.BackColor = System.Drawing.SystemColors.Control;
            this.Label2.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label2.Location = new System.Drawing.Point(8, 210);
            this.Label2.Name = "Label2";
            this.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label2.Size = new System.Drawing.Size(561, 51);
            this.Label2.TabIndex = 26;
            this.Label2.Text = "The caption and edit control can use different fonts.  The control automatically " +
    "aligns the caption and the edit control.";
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.SystemColors.Control;
            this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label1.Location = new System.Drawing.Point(8, 9);
            this.Label1.Name = "Label1";
            this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label1.Size = new System.Drawing.Size(452, 64);
            this.Label1.TabIndex = 22;
            this.Label1.Text = "Each SftMask/OCX control has a built-in caption, which is automatically available" +
    ".  Of course you can turn it off if you don\'t need a caption.";
            // 
            // Form1
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(6, 15);
            this.ClientSize = new System.Drawing.Size(580, 414);
            this.Controls.Add(this.SftMaskDate);
            this.Controls.Add(this.SftMaskCapt);
            this.Controls.Add(this.SftMaskB);
            this.Controls.Add(this.SftMaskT);
            this.Controls.Add(this.SftMaskR);
            this.Controls.Add(this.SftMaskL);
            this.Controls.Add(this.Command1);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.Label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Text = "Softel vdm, Inc. - Sample 3";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskCapt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskB)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskT)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMaskL)).EndInit();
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

        private void Command1_Click(object sender, System.EventArgs e)
        {
            Application.Exit();
        }

        private void Form1_Load(object sender, System.EventArgs e)
        {
            foreach (Control c in Controls) {
                AxSftMaskLib80.AxSftMask mask = c as AxSftMaskLib80.AxSftMask;
                if (mask != null) {
                    mask.DarkMode = SftMaskLib80.SftMaskDarkModeConstants.darkSftMaskAuto; // follow the Windows dark mode setting
                    mask.HighContrastMode = SftMaskLib80.SftMaskHighContrastConstants.highContrastSftMaskAuto; // follow the Windows High Contrast setting
                }
            }

        
        }
	}
}
