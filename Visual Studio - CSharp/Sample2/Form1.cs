using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data;

using SftMaskLib80;
using AxSftMaskLib80;
using Softelvdm.OLEConvert;

namespace Sample2
{
	/// <summary>
	/// Summary description for Form1.
	/// </summary>
	public class Form1 : System.Windows.Forms.Form
	{
        internal System.Windows.Forms.Label Label9;
        internal AxSftMaskLib80.AxSftMask AxSftMaskFiles2;
        internal AxSftMaskLib80.AxSftMask AxSftMaskFiles1;
        public System.Windows.Forms.Label Label8;
        internal System.Windows.Forms.Label Label7;
        internal System.Windows.Forms.Label Label6;
        internal AxSftMaskLib80.AxSftMask SftMask3;
        internal AxSftMaskLib80.AxSftMask SftMask2;
        internal AxSftMaskLib80.AxSftMask SftMask1;
        public System.Windows.Forms.Button Command1;
        public System.Windows.Forms.Label Label5;
        public System.Windows.Forms.Label Label4;
        public System.Windows.Forms.Label Label3;
        internal System.Windows.Forms.OpenFileDialog OpenFileDialog1;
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
            this.Label9 = new System.Windows.Forms.Label();
            this.AxSftMaskFiles2 = new AxSftMaskLib80.AxSftMask();
            this.AxSftMaskFiles1 = new AxSftMaskLib80.AxSftMask();
            this.Label8 = new System.Windows.Forms.Label();
            this.Label7 = new System.Windows.Forms.Label();
            this.Label6 = new System.Windows.Forms.Label();
            this.SftMask3 = new AxSftMaskLib80.AxSftMask();
            this.SftMask2 = new AxSftMaskLib80.AxSftMask();
            this.SftMask1 = new AxSftMaskLib80.AxSftMask();
            this.Command1 = new System.Windows.Forms.Button();
            this.Label5 = new System.Windows.Forms.Label();
            this.Label4 = new System.Windows.Forms.Label();
            this.Label3 = new System.Windows.Forms.Label();
            this.OpenFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.Label2 = new System.Windows.Forms.Label();
            this.Label1 = new System.Windows.Forms.Label();
            this.sftHelperComponent1 = new Softelvdm.OCXHelper.SftHelperComponent(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.AxSftMaskFiles2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.AxSftMaskFiles1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMask3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMask2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMask1)).BeginInit();
            this.SuspendLayout();
            // 
            // Label9
            // 
            this.Label9.Location = new System.Drawing.Point(490, 111);
            this.Label9.Name = "Label9";
            this.Label9.Size = new System.Drawing.Size(182, 74);
            this.Label9.TabIndex = 29;
            this.Label9.Text = "The ellipse button is optional and could be used to display a File Open dialog.";
            // 
            // AxSftMaskFiles2
            // 
            this.AxSftMaskFiles2.Location = new System.Drawing.Point(10, 148);
            this.AxSftMaskFiles2.Name = "AxSftMaskFiles2";
            this.AxSftMaskFiles2.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("AxSftMaskFiles2.OcxState")));
            this.AxSftMaskFiles2.Size = new System.Drawing.Size(470, 20);
            this.AxSftMaskFiles2.TabIndex = 19;
            // 
            // AxSftMaskFiles1
            // 
            this.AxSftMaskFiles1.Location = new System.Drawing.Point(10, 111);
            this.AxSftMaskFiles1.Name = "AxSftMaskFiles1";
            this.AxSftMaskFiles1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("AxSftMaskFiles1.OcxState")));
            this.AxSftMaskFiles1.Size = new System.Drawing.Size(470, 20);
            this.AxSftMaskFiles1.TabIndex = 18;
            this.AxSftMaskFiles1.EllipseClicked += new System.EventHandler(this.AxSftMaskFiles1_EllipseClicked);
            // 
            // Label8
            // 
            this.Label8.BackColor = System.Drawing.SystemColors.Control;
            this.Label8.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label8.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label8.Location = new System.Drawing.Point(10, 74);
            this.Label8.Name = "Label8";
            this.Label8.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label8.Size = new System.Drawing.Size(663, 28);
            this.Label8.TabIndex = 17;
            this.Label8.Text = "Double-click on an empty edit control below to see the list of files/directories " +
    "or start typing \"C:\\\".";
            // 
            // Label7
            // 
            this.Label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label7.Location = new System.Drawing.Point(10, 194);
            this.Label7.Name = "Label7";
            this.Label7.Size = new System.Drawing.Size(662, 28);
            this.Label7.TabIndex = 20;
            this.Label7.Text = "AutoComplete - Text (User-Entered Strings)";
            // 
            // Label6
            // 
            this.Label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label6.Location = new System.Drawing.Point(10, 46);
            this.Label6.Name = "Label6";
            this.Label6.Size = new System.Drawing.Size(662, 28);
            this.Label6.TabIndex = 16;
            this.Label6.Text = "AutoComplete - Files/Directories";
            // 
            // SftMask3
            // 
            this.SftMask3.Location = new System.Drawing.Point(10, 397);
            this.SftMask3.Name = "SftMask3";
            this.SftMask3.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMask3.OcxState")));
            this.SftMask3.Size = new System.Drawing.Size(276, 20);
            this.SftMask3.TabIndex = 26;
            // 
            // SftMask2
            // 
            this.SftMask2.Location = new System.Drawing.Point(10, 332);
            this.SftMask2.Name = "SftMask2";
            this.SftMask2.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMask2.OcxState")));
            this.SftMask2.Size = new System.Drawing.Size(276, 20);
            this.SftMask2.TabIndex = 24;
            // 
            // SftMask1
            // 
            this.SftMask1.Location = new System.Drawing.Point(10, 268);
            this.SftMask1.Name = "SftMask1";
            this.SftMask1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("SftMask1.OcxState")));
            this.SftMask1.Size = new System.Drawing.Size(276, 20);
            this.SftMask1.TabIndex = 22;
            // 
            // Command1
            // 
            this.Command1.BackColor = System.Drawing.SystemColors.Control;
            this.Command1.Cursor = System.Windows.Forms.Cursors.Default;
            this.Command1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Command1.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.Command1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Command1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Command1.Location = new System.Drawing.Point(576, 9);
            this.Command1.Name = "Command1";
            this.Command1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Command1.Size = new System.Drawing.Size(100, 28);
            this.Command1.TabIndex = 28;
            this.Command1.Text = "Close";
            this.Command1.UseVisualStyleBackColor = false;
            this.Command1.Click += new System.EventHandler(this.Command1_Click);
            // 
            // Label5
            // 
            this.Label5.BackColor = System.Drawing.SystemColors.Control;
            this.Label5.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label5.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label5.Location = new System.Drawing.Point(298, 397);
            this.Label5.Name = "Label5";
            this.Label5.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label5.Size = new System.Drawing.Size(374, 51);
            this.Label5.TabIndex = 27;
            this.Label5.Text = "Suggest+Append mode displays the saved entries and adds the remainder of a matchi" +
    "ng saved entry to the current input.";
            // 
            // Label4
            // 
            this.Label4.BackColor = System.Drawing.SystemColors.Control;
            this.Label4.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label4.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label4.Location = new System.Drawing.Point(298, 332);
            this.Label4.Name = "Label4";
            this.Label4.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label4.Size = new System.Drawing.Size(374, 51);
            this.Label4.TabIndex = 25;
            this.Label4.Text = "Append mode adds the remainder of a matching saved entry to the current input.";
            // 
            // Label3
            // 
            this.Label3.BackColor = System.Drawing.SystemColors.Control;
            this.Label3.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label3.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label3.Location = new System.Drawing.Point(10, 231);
            this.Label3.Name = "Label3";
            this.Label3.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label3.Size = new System.Drawing.Size(663, 37);
            this.Label3.TabIndex = 21;
            this.Label3.Text = "Double-click on an empty edit control below to see the list of saved autocomplete" +
    " entries or start typing \"Orlando\".";
            // 
            // Label2
            // 
            this.Label2.BackColor = System.Drawing.SystemColors.Control;
            this.Label2.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label2.Location = new System.Drawing.Point(298, 268);
            this.Label2.Name = "Label2";
            this.Label2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label2.Size = new System.Drawing.Size(374, 50);
            this.Label2.TabIndex = 23;
            this.Label2.Text = "Suggestion mode displays the list of saved autocomplete entries. The list can be " +
    "resized and you can select an entry.";
            // 
            // Label1
            // 
            this.Label1.BackColor = System.Drawing.SystemColors.Control;
            this.Label1.Cursor = System.Windows.Forms.Cursors.Default;
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Label1.Location = new System.Drawing.Point(10, 9);
            this.Label1.Name = "Label1";
            this.Label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.Label1.Size = new System.Drawing.Size(558, 37);
            this.Label1.TabIndex = 15;
            this.Label1.Text = "This example demonstrates the automatic use of the control\'s autocomplete feature" +
    ". ";
            // 
            // Form1
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(6, 15);
            this.ClientSize = new System.Drawing.Size(692, 454);
            this.Controls.Add(this.AxSftMaskFiles2);
            this.Controls.Add(this.AxSftMaskFiles1);
            this.Controls.Add(this.Label8);
            this.Controls.Add(this.Label7);
            this.Controls.Add(this.Label6);
            this.Controls.Add(this.SftMask3);
            this.Controls.Add(this.SftMask2);
            this.Controls.Add(this.SftMask1);
            this.Controls.Add(this.Command1);
            this.Controls.Add(this.Label5);
            this.Controls.Add(this.Label4);
            this.Controls.Add(this.Label3);
            this.Controls.Add(this.Label2);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.Label9);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Text = "Softel vdm, Inc. - Sample 2";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.AxSftMaskFiles2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.AxSftMaskFiles1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMask3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMask2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.SftMask1)).EndInit();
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

            // Offer city names the first time the sample runs. The "-" prefix stores the file in the user's application data folder.
            string[] cities = {
                "Albuquerque", "Atlanta", "Austin", "Baltimore", "Boston", "Charlotte", "Chicago", "Dallas", "Denver", "Detroit",
                "Houston", "Las Vegas", "Los Angeles", "Miami", "Nashville", "New Orleans", "New York", "Oakland", "Ocala",
                "Oklahoma City", "Omaha", "Orange Park", "Oregon City", "Orlando", "Oxford", "Philadelphia", "Phoenix", "Portland",
                "San Diego", "San Francisco", "Seattle", "Tampa"
            };
            SeedCities(SftMask1, @"-\Softelvdm\SftMask OCX 8.0\Sample2\Cities1.autocomplete", cities);
            SeedCities(SftMask2, @"-\Softelvdm\SftMask OCX 8.0\Sample2\Cities2.autocomplete", cities);
            SeedCities(SftMask3, @"-\Softelvdm\SftMask OCX 8.0\Sample2\Cities3.autocomplete", cities);
        }

        private void SeedCities(AxSftMaskLib80.AxSftMask mask, string file, string[] cities)
        {
            mask.AutoComplete.File = file;
            mask.AutoComplete.Seed(cities); // entries already saved are left unchanged
        }

        private void AxSftMaskFiles1_EllipseClicked(object sender, System.EventArgs e)
        {
            if (OpenFileDialog1.ShowDialog() == DialogResult.OK) {
                AxSftMaskFiles1.Text = OpenFileDialog1.FileName;
            }
        }

	}
}
