// SftMask/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftMask-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftMask-OCX-8.0-reference.txt - see AGENTS.md.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

using AxSftMaskLib80;
using SftMaskLib80;

namespace DataEntry
{
    public class Form1 : System.Windows.Forms.Form
    {
        private System.Windows.Forms.ListView listCustomers;
        private System.Windows.Forms.ColumnHeader columnName;
        private System.Windows.Forms.ColumnHeader columnCity;
        private System.Windows.Forms.ColumnHeader columnCredit;
        private AxSftMaskLib80.AxSftMask maskName;
        private AxSftMaskLib80.AxSftMask maskPhone;
        private AxSftMaskLib80.AxSftMask maskEmail;
        private AxSftMaskLib80.AxSftMask maskCity;
        private AxSftMaskLib80.AxSftMask maskState;
        private AxSftMaskLib80.AxSftMask maskZip;
        private AxSftMaskLib80.AxSftMask maskSince;
        private AxSftMaskLib80.AxSftMask maskCredit;
        private AxSftMaskLib80.AxSftMask maskDiscount;
        private System.Windows.Forms.Label labelMessage;
        private System.Windows.Forms.Button buttonNew;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonUndo;
        private System.Windows.Forms.GroupBox groupCustomer;

        public Form1()
        {
            InitializeComponent();
        }

        #region Windows Form Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.listCustomers = new System.Windows.Forms.ListView();
            this.columnName = new System.Windows.Forms.ColumnHeader();
            this.columnCity = new System.Windows.Forms.ColumnHeader();
            this.columnCredit = new System.Windows.Forms.ColumnHeader();
            this.maskName = new AxSftMaskLib80.AxSftMask();
            this.maskPhone = new AxSftMaskLib80.AxSftMask();
            this.maskEmail = new AxSftMaskLib80.AxSftMask();
            this.maskCity = new AxSftMaskLib80.AxSftMask();
            this.maskState = new AxSftMaskLib80.AxSftMask();
            this.maskZip = new AxSftMaskLib80.AxSftMask();
            this.maskSince = new AxSftMaskLib80.AxSftMask();
            this.maskCredit = new AxSftMaskLib80.AxSftMask();
            this.maskDiscount = new AxSftMaskLib80.AxSftMask();
            this.labelMessage = new System.Windows.Forms.Label();
            this.buttonNew = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonUndo = new System.Windows.Forms.Button();
            this.groupCustomer = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.maskName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskPhone)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskEmail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskCity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskState)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskZip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskSince)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskCredit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskDiscount)).BeginInit();
            this.SuspendLayout();
            //
            // listCustomers
            //
            this.listCustomers.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {this.columnName, this.columnCity, this.columnCredit});
            this.listCustomers.FullRowSelect = true;
            this.listCustomers.HideSelection = false;
            this.listCustomers.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listCustomers.Location = new System.Drawing.Point(12, 12);
            this.listCustomers.Name = "listCustomers";
            this.listCustomers.Size = new System.Drawing.Size(330, 322);
            this.listCustomers.TabIndex = 0;
            this.listCustomers.UseCompatibleStateImageBehavior = false;
            this.listCustomers.View = System.Windows.Forms.View.Details;
            this.listCustomers.SelectedIndexChanged += new System.EventHandler(this.listCustomers_SelectedIndexChanged);
            //
            // columnName
            //
            this.columnName.Text = "Name";
            this.columnName.Width = 120;
            //
            // columnCity
            //
            this.columnCity.Text = "City";
            this.columnCity.Width = 100;
            //
            // columnCredit
            //
            this.columnCredit.Text = "Credit Limit";
            this.columnCredit.Width = 90;
            //
            // maskName
            //
            this.maskName.Location = new System.Drawing.Point(380, 28);
            this.maskName.Name = "maskName";
            this.maskName.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskName.OcxState")));
            this.maskName.Size = new System.Drawing.Size(350, 22);
            this.maskName.TabIndex = 1;
            this.maskName.FocusOut += new System.EventHandler(this.mask_FocusOut);
            this.maskName.Change += new System.EventHandler(this.mask_Change);
            this.maskName.CustomValidation += new AxSftMaskLib80._ISftMaskEvents_CustomValidationEventHandler(this.mask_CustomValidation);
            //
            // maskPhone
            //
            this.maskPhone.Location = new System.Drawing.Point(380, 57);
            this.maskPhone.Name = "maskPhone";
            this.maskPhone.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskPhone.OcxState")));
            this.maskPhone.Size = new System.Drawing.Size(350, 22);
            this.maskPhone.TabIndex = 2;
            this.maskPhone.FocusOut += new System.EventHandler(this.mask_FocusOut);
            this.maskPhone.Change += new System.EventHandler(this.mask_Change);
            this.maskPhone.CustomValidation += new AxSftMaskLib80._ISftMaskEvents_CustomValidationEventHandler(this.mask_CustomValidation);
            this.maskPhone.PrePaste += new AxSftMaskLib80._ISftMaskEvents_PrePasteEventHandler(this.maskPhone_PrePaste);
            //
            // maskEmail
            //
            this.maskEmail.Location = new System.Drawing.Point(380, 86);
            this.maskEmail.Name = "maskEmail";
            this.maskEmail.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskEmail.OcxState")));
            this.maskEmail.Size = new System.Drawing.Size(350, 22);
            this.maskEmail.TabIndex = 3;
            this.maskEmail.FocusOut += new System.EventHandler(this.mask_FocusOut);
            this.maskEmail.Change += new System.EventHandler(this.mask_Change);
            this.maskEmail.CustomValidation += new AxSftMaskLib80._ISftMaskEvents_CustomValidationEventHandler(this.mask_CustomValidation);
            //
            // maskCity
            //
            this.maskCity.Location = new System.Drawing.Point(380, 115);
            this.maskCity.Name = "maskCity";
            this.maskCity.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskCity.OcxState")));
            this.maskCity.Size = new System.Drawing.Size(350, 22);
            this.maskCity.TabIndex = 4;
            this.maskCity.FocusOut += new System.EventHandler(this.mask_FocusOut);
            this.maskCity.Change += new System.EventHandler(this.mask_Change);
            this.maskCity.CustomValidation += new AxSftMaskLib80._ISftMaskEvents_CustomValidationEventHandler(this.mask_CustomValidation);
            //
            // maskState
            //
            this.maskState.Location = new System.Drawing.Point(380, 144);
            this.maskState.Name = "maskState";
            this.maskState.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskState.OcxState")));
            this.maskState.Size = new System.Drawing.Size(350, 22);
            this.maskState.TabIndex = 5;
            this.maskState.FocusOut += new System.EventHandler(this.mask_FocusOut);
            this.maskState.Change += new System.EventHandler(this.mask_Change);
            this.maskState.CustomValidation += new AxSftMaskLib80._ISftMaskEvents_CustomValidationEventHandler(this.mask_CustomValidation);
            //
            // maskZip
            //
            this.maskZip.Location = new System.Drawing.Point(380, 173);
            this.maskZip.Name = "maskZip";
            this.maskZip.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskZip.OcxState")));
            this.maskZip.Size = new System.Drawing.Size(350, 22);
            this.maskZip.TabIndex = 6;
            this.maskZip.FocusOut += new System.EventHandler(this.mask_FocusOut);
            this.maskZip.Change += new System.EventHandler(this.mask_Change);
            this.maskZip.CustomValidation += new AxSftMaskLib80._ISftMaskEvents_CustomValidationEventHandler(this.mask_CustomValidation);
            //
            // maskSince
            //
            this.maskSince.Location = new System.Drawing.Point(380, 202);
            this.maskSince.Name = "maskSince";
            this.maskSince.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskSince.OcxState")));
            this.maskSince.Size = new System.Drawing.Size(350, 22);
            this.maskSince.TabIndex = 7;
            this.maskSince.FocusOut += new System.EventHandler(this.mask_FocusOut);
            this.maskSince.Change += new System.EventHandler(this.mask_Change);
            this.maskSince.CustomValidation += new AxSftMaskLib80._ISftMaskEvents_CustomValidationEventHandler(this.mask_CustomValidation);
            //
            // maskCredit
            //
            this.maskCredit.Location = new System.Drawing.Point(380, 231);
            this.maskCredit.Name = "maskCredit";
            this.maskCredit.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskCredit.OcxState")));
            this.maskCredit.Size = new System.Drawing.Size(350, 22);
            this.maskCredit.TabIndex = 8;
            this.maskCredit.FocusOut += new System.EventHandler(this.mask_FocusOut);
            this.maskCredit.Change += new System.EventHandler(this.mask_Change);
            this.maskCredit.CustomValidation += new AxSftMaskLib80._ISftMaskEvents_CustomValidationEventHandler(this.mask_CustomValidation);
            //
            // maskDiscount
            //
            this.maskDiscount.Location = new System.Drawing.Point(380, 260);
            this.maskDiscount.Name = "maskDiscount";
            this.maskDiscount.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskDiscount.OcxState")));
            this.maskDiscount.Size = new System.Drawing.Size(350, 22);
            this.maskDiscount.TabIndex = 9;
            this.maskDiscount.FocusOut += new System.EventHandler(this.mask_FocusOut);
            this.maskDiscount.Change += new System.EventHandler(this.mask_Change);
            this.maskDiscount.CustomValidation += new AxSftMaskLib80._ISftMaskEvents_CustomValidationEventHandler(this.mask_CustomValidation);
            //
            // labelMessage
            //
            this.labelMessage.Location = new System.Drawing.Point(380, 294);
            this.labelMessage.Name = "labelMessage";
            this.labelMessage.Size = new System.Drawing.Size(372, 30);
            this.labelMessage.TabIndex = 10;
            this.labelMessage.Text = "";
            this.labelMessage.UseMnemonic = false;
            //
            // buttonNew
            //
            this.buttonNew.Location = new System.Drawing.Point(12, 346);
            this.buttonNew.Name = "buttonNew";
            this.buttonNew.Size = new System.Drawing.Size(92, 25);
            this.buttonNew.TabIndex = 11;
            this.buttonNew.Text = "Ne&w";
            this.buttonNew.UseVisualStyleBackColor = true;
            this.buttonNew.Click += new System.EventHandler(this.buttonNew_Click);
            //
            // buttonDelete
            //
            this.buttonDelete.Location = new System.Drawing.Point(112, 346);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(92, 25);
            this.buttonDelete.TabIndex = 12;
            this.buttonDelete.Text = "&Delete";
            this.buttonDelete.UseVisualStyleBackColor = true;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            //
            // buttonSave
            //
            this.buttonSave.Location = new System.Drawing.Point(576, 346);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(92, 25);
            this.buttonSave.TabIndex = 13;
            this.buttonSave.Text = "&Save";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            //
            // buttonUndo
            //
            this.buttonUndo.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonUndo.Location = new System.Drawing.Point(676, 346);
            this.buttonUndo.Name = "buttonUndo";
            this.buttonUndo.Size = new System.Drawing.Size(92, 25);
            this.buttonUndo.TabIndex = 14;
            this.buttonUndo.Text = "&Undo";
            this.buttonUndo.UseVisualStyleBackColor = true;
            this.buttonUndo.Click += new System.EventHandler(this.buttonUndo_Click);
            //
            // groupCustomer
            //
            this.groupCustomer.Location = new System.Drawing.Point(358, 6);
            this.groupCustomer.Name = "groupCustomer";
            this.groupCustomer.Size = new System.Drawing.Size(410, 328);
            this.groupCustomer.TabIndex = 15;
            this.groupCustomer.TabStop = false;
            this.groupCustomer.Text = "Customer";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.buttonSave;
            this.CancelButton = this.buttonUndo;
            this.ClientSize = new System.Drawing.Size(780, 383);
            this.Controls.Add(this.listCustomers);
            this.Controls.Add(this.maskName);
            this.Controls.Add(this.maskPhone);
            this.Controls.Add(this.maskEmail);
            this.Controls.Add(this.maskCity);
            this.Controls.Add(this.maskState);
            this.Controls.Add(this.maskZip);
            this.Controls.Add(this.maskSince);
            this.Controls.Add(this.maskCredit);
            this.Controls.Add(this.maskDiscount);
            this.Controls.Add(this.labelMessage);
            this.Controls.Add(this.buttonNew);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonUndo);
            this.Controls.Add(this.groupCustomer);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SftMask/OCX - Data Entry";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.maskName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskPhone)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskEmail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskCity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskState)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskZip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskSince)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskCredit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskDiscount)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new Form1());
        }
        //--locate-marker--

        private const int NameField = 0, CityField = 3, SinceField = 6, CreditField = 7, DiscountField = 8, FieldCount = 9;

        private class Customer {
            public string[] Values;             // the text of each field, except the date
            public DateTime Since;
            public Customer(string[] texts, DateTime date) {
                Values = texts;
                Since = date;
            }
        }

        private readonly List<Customer> customers = new List<Customer> {
            new Customer(new string[] { "Anna Berg", "4075550142", "anna.berg@contoso.com", "Orlando", "FL", "32801", "", "25000", "5" }, new DateTime(2014, 3, 17)),
            new Customer(new string[] { "Joan Keller", "3125550177", "joan.keller@contoso.com", "Chicago", "IL", "606111203", "", "40000", "10" }, new DateTime(2009, 10, 1)),
            new Customer(new string[] { "Li Wei", "4155550109", "li.wei@fabrikam.com", "San Francisco", "CA", "94105", "", "15000", "0" }, new DateTime(2021, 6, 8)),
            new Customer(new string[] { "Marco Silva", "3055550166", "marco.silva@fabrikam.com", "Miami", "FL", "33130", "", "8000", "0" }, new DateTime(2023, 1, 23)),
            new Customer(new string[] { "Maria Rossi", "6175550121", "maria.rossi@northwind.com", "Boston", "MA", "021103007", "", "60000", "12" }, new DateTime(2006, 5, 30)),
            new Customer(new string[] { "Omar Haddad", "3135550188", "omar.haddad@northwind.com", "Detroit", "MI", "48226", "", "12000", "3" }, new DateTime(2018, 11, 12)),
            new Customer(new string[] { "Priya Nair", "2065550134", "priya.nair@contoso.com", "Seattle", "WA", "98101", "", "30000", "8" }, new DateTime(2016, 8, 4)),
            new Customer(new string[] { "Tom Becker", "5125550155", "tom.becker@contoso.com", "Austin", "TX", "78701", "", "5000", "0" }, new DateTime(2025, 2, 14)),
        };

        // the messages for fields that are empty and for fields with wrong input
        private static readonly string[] emptyMessages = {
            "Enter the name of the customer.", "Enter a phone number.", "Enter an e-mail address.", "", "", "",
            "Enter the date of the first order.", "Enter a credit limit.", "Enter a discount, or 0 for none.",
        };
        private static readonly string[] invalidMessages = {
            "", "A phone number has ten digits.", "An e-mail address looks like name@example.com.", "", "Enter the two letters of a state, such as FL.",
            "A ZIP code has five or nine digits.", "Enter a date that isn't in the future.", "The credit limit can be up to 100,000.", "The discount can be up to 25 percent.",
        };

        private static readonly string[] cities = {
            "Atlanta", "Austin", "Baltimore", "Boston", "Charlotte", "Chicago", "Cleveland", "Columbus", "Dallas", "Denver", "Detroit", "El Paso",
            "Fort Worth", "Houston", "Jacksonville", "Las Vegas", "Los Angeles", "Miami", "Milwaukee", "Minneapolis", "Nashville", "New Orleans",
            "New York", "Oklahoma City", "Orlando", "Philadelphia", "Phoenix", "Pittsburgh", "Portland", "Sacramento", "Salt Lake City",
            "San Antonio", "San Diego", "San Francisco", "San Jose", "Seattle", "St. Louis", "Tampa", "Washington",
        };

        private const string States = " AL AK AZ AR CA CO CT DE DC FL GA HI ID IL IN IA KS KY LA ME MD MA MI MN MS MO MT NE NV NH NJ NM NY NC ND OH OK OR PA RI SC SD TN TX UT VT VA WA WV WI WY ";

        private AxSftMask[] fields;
        private Icon required, missing, wrong;
        private int current = -1;               // the customer shown, or -1 for a new one
        private bool changed;
        private bool loading;                   // true while the sample fills the fields

        // Windows Forms doesn't scale ActiveX controls. Their width comes from the design-time state, where it is saved in units
        // that don't depend on the scaling, so it is right for the monitor, but not for the form's font.
        protected override void ScaleControl(SizeF factor, BoundsSpecified specified) {
            base.ScaleControl(factor, specified);
            float toFont;
            using (Graphics graphics = CreateGraphics())
                toFont = 96f / graphics.DpiX;
            foreach (Control c in Controls)
                if (c is AxHost)
                    c.SetBounds((int)Math.Round(c.Left * factor.Width), (int)Math.Round(c.Top * factor.Height), (int)Math.Round(c.Width * factor.Width * toFont), (int)Math.Round(c.Height * factor.Height));
        }

        private void Form1_Load(object sender, EventArgs e) {
            fields = new AxSftMask[] { maskName, maskPhone, maskEmail, maskCity, maskState, maskZip, maskSince, maskCredit, maskDiscount };
            int size = 16 * maskName.DPI / 96;
            required = StockIcon.Load(StockIcon.Information, size);
            missing = StockIcon.Load(StockIcon.Warning, size);
            wrong = StockIcon.Load(StockIcon.Error, size);
            loading = true;
            for (int i = 0; i < FieldCount; ++i) {
                AxSftMask field = fields[i];
                field.DarkMode = SftMaskDarkModeConstants.darkSftMaskAuto;
                field.HighContrastMode = SftMaskHighContrastConstants.highContrastSftMaskAuto;
                // the form doesn't have a dark mode, so the captions keep its text color
                field.Caption.ForeColor = (uint)ColorTranslator.ToWin32(ForeColor);

                // the control shows one of these pictures while something is wrong, and its message as a tooltip
                field.ImageRequired.IconHandle = (int)required.Handle;
                field.MessageRequired = emptyMessages[i];
                field.ImageEmpty.IconHandle = (int)missing.Handle;
                field.MessageEmpty = emptyMessages[i];
                field.ImageInvalid.IconHandle = (int)wrong.Handle;
                field.MessageInvalid = invalidMessages[i];
            }
            maskSince.Calendar.FirstDate = new DateTime(1990, 1, 1);
            maskSince.Calendar.LastDate = DateTime.Today;
            // The entries are saved in a file in the user's application data folder.
            maskCity.AutoComplete.File = "-\\Softelvdm\\Samples\\SftMask OCX\\Customer Cities";
            maskCity.AutoComplete.Seed(cities);

            int width = listCustomers.ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
            columnName.Width = width * 38 / 100;
            columnCity.Width = width * 34 / 100;
            columnCredit.Width = width - columnName.Width - columnCity.Width;
            columnCredit.TextAlign = HorizontalAlignment.Right;
            foreach (Customer customer in customers) {
                ListViewItem item = listCustomers.Items.Add("");
                item.SubItems.Add("");
                item.SubItems.Add("");
                ShowInList(item, customer);
            }
            loading = false;
            SelectInList(0);
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e) {
            required.Dispose();
            missing.Dispose();
            wrong.Dispose();
        }

        private void ShowInList(ListViewItem item, Customer customer) {
            item.Text = customer.Values[NameField];
            item.SubItems[1].Text = customer.Values[CityField];
            item.SubItems[2].Text = NumberIn(customer.Values[CreditField]).ToString("C0");
        }

        private void SelectInList(int index) {
            ListViewItem item = listCustomers.Items[index];
            item.Selected = true;
            item.Focused = true;
            item.EnsureVisible();
        }

        private static double NumberIn(string text) {
            double number = 0;
            double.TryParse(text, out number);
            return number;
        }

        // Shows a customer, or empty fields for a new one.
        private void ShowCustomer(int index) {
            loading = true;
            current = index;
            for (int i = 0; i < FieldCount; ++i)
                if (i != SinceField)
                    fields[i].Text = index >= 0 ? customers[index].Values[i] : i == CreditField || i == DiscountField ? "0" : "";
            if (index >= 0)
                maskSince.Contents.DateTime = customers[index].Since;
            else
                maskSince.Text = "";
            ShowDate();
            loading = false;
            SetChanged(false);
        }

        // While the date doesn't have the input focus, it is shown in the long format.
        private void ShowDate() {
            maskSince.FormattedText = maskSince.Contents.Valid ? maskSince.Contents.DateTime.ToLongDateString() : "";
        }

        // The customer that is changed has to be saved before another one can be chosen.
        private void SetChanged(bool value) {
            changed = value;
            buttonSave.Enabled = changed;
            buttonUndo.Enabled = changed;
            listCustomers.Enabled = !changed;
            buttonNew.Enabled = !changed;
            buttonDelete.Enabled = !changed && current >= 0;
            labelMessage.Text = changed ? "Save or undo the changes to choose another customer." : "";
        }

        private string ProblemOf(AxSftMask field) {
            return field.Contents.Empty ? field.MessageEmpty : field.MessageInvalid;
        }

        private void listCustomers_SelectedIndexChanged(object sender, EventArgs e) {
            if (!loading && listCustomers.SelectedIndices.Count > 0)
                ShowCustomer(listCustomers.SelectedIndices[0]);
        }

        private void buttonNew_Click(object sender, EventArgs e) {
            loading = true;
            listCustomers.SelectedItems.Clear();
            loading = false;
            ShowCustomer(-1);
            maskName.Focus();
            labelMessage.Text = "Enter the new customer. Fields with the blue picture are required.";
        }

        private void buttonDelete_Click(object sender, EventArgs e) {
            int index = current;
            string question = "Delete " + customers[index].Values[NameField] + "?";
            if (MessageBox.Show(this, question, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            customers.RemoveAt(index);
            listCustomers.Items.RemoveAt(index);
            if (customers.Count > 0)
                SelectInList(Math.Min(index, customers.Count - 1));
            else
                ShowCustomer(-1);
        }

        private void buttonSave_Click(object sender, EventArgs e) {
            // go to the first field that isn't right
            foreach (AxSftMask field in fields) {
                if (!field.Contents.Valid) {
                    field.Focus();
                    labelMessage.Text = ProblemOf(field);
                    return;
                }
            }

            string[] values = new string[FieldCount];
            for (int i = 0; i < FieldCount; ++i)
                values[i] = fields[i].Text;
            Customer customer = new Customer(values, maskSince.Contents.DateTime);
            loading = true;
            if (current < 0) {
                current = customers.Count;
                customers.Add(customer);
                ListViewItem line = listCustomers.Items.Add("");
                line.SubItems.Add("");
                line.SubItems.Add("");
            } else {
                customers[current] = customer;
            }
            ShowInList(listCustomers.Items[current], customer);
            SelectInList(current);
            loading = false;
            SetChanged(false);
            labelMessage.Text = values[NameField] + " was saved.";
            listCustomers.Focus();
        }

        private void buttonUndo_Click(object sender, EventArgs e) {
            ShowCustomer(current);
            if (current >= 0)
                listCustomers.Focus();
            else
                maskName.Focus();
        }

        private void mask_Change(object sender, EventArgs e) {
            if (!loading && !changed)
                SetChanged(true);
        }

        // With delayed error handling, the control shows a picture for wrong input as soon as the application asks whether it is valid.
        private void mask_FocusOut(object sender, EventArgs e) {
            AxSftMask field = (AxSftMask)sender;

            if (loading || !changed)
                return;
            labelMessage.Text = field.Contents.Valid ? "" : ProblemOf(field);
            if (field == maskSince)
                ShowDate();
        }

        // What the masks can't check
        private void mask_CustomValidation(object sender, _ISftMaskEvents_CustomValidationEvent e) {
            if (sender == maskEmail)
                e.cancel = !IsEmail(maskEmail.Text);
            else if (sender == maskState)
                e.cancel = !maskState.Contents.Empty && !States.Contains(" " + maskState.Text + " ");
        }

        private static bool IsEmail(string text) {
            int at = text.IndexOf('@');
            return at > 0 && text.IndexOf('.', at) > at + 1 && !text.EndsWith(".") && !text.Contains(" ") && text.IndexOf('@', at + 1) < 0;
        }

        // Phone numbers can be pasted in any format, such as +1 407-555-0142.
        private void maskPhone_PrePaste(object sender, _ISftMaskEvents_PrePasteEvent e) {
            string digits = "";
            foreach (char c in e.text)
                if (char.IsDigit(c))
                    digits += c;
            e.text = digits.Length == 11 && digits.StartsWith("1") ? digits.Substring(1) : digits;
        }
    }
}
