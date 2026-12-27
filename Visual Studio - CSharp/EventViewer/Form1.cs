// SftMask/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftMask-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftMask-OCX-8.0-reference.txt - see AGENTS.md.

using System;
using System.Drawing;
using System.Windows.Forms;

using AxSftMaskLib80;
using SftMaskLib80;

namespace EventViewer
{
    public class Form1 : System.Windows.Forms.Form
    {
        private AxSftMaskLib80.AxSftMask maskAmount;
        private AxSftMaskLib80.AxSftMask maskDate;
        private AxSftMaskLib80.AxSftMask maskPart;
        private System.Windows.Forms.Label labelHelp;
        private System.Windows.Forms.CheckBox checkMouseMove;
        private System.Windows.Forms.CheckBox checkCalculator;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.ListView listEvents;
        private System.Windows.Forms.ColumnHeader columnEvent;
        private System.Windows.Forms.ColumnHeader columnData;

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
            this.maskAmount = new AxSftMaskLib80.AxSftMask();
            this.maskDate = new AxSftMaskLib80.AxSftMask();
            this.maskPart = new AxSftMaskLib80.AxSftMask();
            this.labelHelp = new System.Windows.Forms.Label();
            this.checkMouseMove = new System.Windows.Forms.CheckBox();
            this.checkCalculator = new System.Windows.Forms.CheckBox();
            this.buttonClear = new System.Windows.Forms.Button();
            this.listEvents = new System.Windows.Forms.ListView();
            this.columnEvent = new System.Windows.Forms.ColumnHeader();
            this.columnData = new System.Windows.Forms.ColumnHeader();
            ((System.ComponentModel.ISupportInitialize)(this.maskAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskPart)).BeginInit();
            this.SuspendLayout();
            //
            // maskAmount
            //
            this.maskAmount.Location = new System.Drawing.Point(12, 12);
            this.maskAmount.Name = "maskAmount";
            this.maskAmount.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskAmount.OcxState")));
            this.maskAmount.Size = new System.Drawing.Size(340, 22);
            this.maskAmount.TabIndex = 0;
            this.maskAmount.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskAmount.FocusOut += new System.EventHandler(this.mask_FocusOut);
            this.maskAmount.Change += new System.EventHandler(this.mask_Change);
            this.maskAmount.ValidationError += new AxSftMaskLib80._ISftMaskEvents_ValidationErrorEventHandler(this.mask_ValidationError);
            this.maskAmount.CustomValidation += new AxSftMaskLib80._ISftMaskEvents_CustomValidationEventHandler(this.mask_CustomValidation);
            this.maskAmount.UpDownPress += new AxSftMaskLib80._ISftMaskEvents_UpDownPressEventHandler(this.mask_UpDownPress);
            this.maskAmount.UpDownHandled += new AxSftMaskLib80._ISftMaskEvents_UpDownHandledEventHandler(this.mask_UpDownHandled);
            this.maskAmount.InvokingCalculator += new AxSftMaskLib80._ISftMaskEvents_InvokingCalculatorEventHandler(this.mask_InvokingCalculator);
            this.maskAmount.DropDown += new AxSftMaskLib80._ISftMaskEvents_DropDownEventHandler(this.mask_DropDown);
            this.maskAmount.UpdateMonth += new AxSftMaskLib80._ISftMaskEvents_UpdateMonthEventHandler(this.mask_UpdateMonth);
            this.maskAmount.CalendarKeyDown += new AxSftMaskLib80._ISftMaskEvents_CalendarKeyDownEventHandler(this.mask_CalendarKeyDown);
            this.maskAmount.CalendarKeyPress += new AxSftMaskLib80._ISftMaskEvents_CalendarKeyPressEventHandler(this.mask_CalendarKeyPress);
            this.maskAmount.CalendarKeyUp += new AxSftMaskLib80._ISftMaskEvents_CalendarKeyUpEventHandler(this.mask_CalendarKeyUp);
            this.maskAmount.CalculatorKeyDown += new AxSftMaskLib80._ISftMaskEvents_CalculatorKeyDownEventHandler(this.mask_CalculatorKeyDown);
            this.maskAmount.CalculatorKeyPress += new AxSftMaskLib80._ISftMaskEvents_CalculatorKeyPressEventHandler(this.mask_CalculatorKeyPress);
            this.maskAmount.CalculatorKeyUp += new AxSftMaskLib80._ISftMaskEvents_CalculatorKeyUpEventHandler(this.mask_CalculatorKeyUp);
            this.maskAmount.Matching += new AxSftMaskLib80._ISftMaskEvents_MatchingEventHandler(this.mask_Matching);
            this.maskAmount.MatchAddCustomItems += new AxSftMaskLib80._ISftMaskEvents_MatchAddCustomItemsEventHandler(this.mask_MatchAddCustomItems);
            this.maskAmount.MatchAccept += new AxSftMaskLib80._ISftMaskEvents_MatchAcceptEventHandler(this.mask_MatchAccept);
            this.maskAmount.MatchCustom += new AxSftMaskLib80._ISftMaskEvents_MatchCustomEventHandler(this.mask_MatchCustom);
            this.maskAmount.EllipseClicked += new System.EventHandler(this.mask_EllipseClicked);
            this.maskAmount.PrePaste += new AxSftMaskLib80._ISftMaskEvents_PrePasteEventHandler(this.mask_PrePaste);
            this.maskAmount.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            this.maskAmount.KeyDownEvent += new AxSftMaskLib80._ISftMaskEvents_KeyDownEventHandler(this.mask_KeyDownEvent);
            this.maskAmount.KeyPressEvent += new AxSftMaskLib80._ISftMaskEvents_KeyPressEventHandler(this.mask_KeyPressEvent);
            this.maskAmount.KeyUpEvent += new AxSftMaskLib80._ISftMaskEvents_KeyUpEventHandler(this.mask_KeyUpEvent);
            this.maskAmount.MouseDownEvent += new AxSftMaskLib80._ISftMaskEvents_MouseDownEventHandler(this.mask_MouseDownEvent);
            this.maskAmount.MouseUpEvent += new AxSftMaskLib80._ISftMaskEvents_MouseUpEventHandler(this.mask_MouseUpEvent);
            this.maskAmount.MouseDblClk += new AxSftMaskLib80._ISftMaskEvents_MouseDblClkEventHandler(this.mask_MouseDblClk);
            this.maskAmount.MouseMoveEvent += new AxSftMaskLib80._ISftMaskEvents_MouseMoveEventHandler(this.mask_MouseMoveEvent);
            this.maskAmount.SizeChange += new System.EventHandler(this.mask_SizeChange);
            this.maskAmount.DarkModeChange += new AxSftMaskLib80._ISftMaskEvents_DarkModeChangeEventHandler(this.mask_DarkModeChange);
            this.maskAmount.HighContrastChange += new AxSftMaskLib80._ISftMaskEvents_HighContrastChangeEventHandler(this.mask_HighContrastChange);
            this.maskAmount.DPIChanged += new AxSftMaskLib80._ISftMaskEvents_DPIChangedEventHandler(this.mask_DPIChanged);
            //
            // maskDate
            //
            this.maskDate.Location = new System.Drawing.Point(12, 42);
            this.maskDate.Name = "maskDate";
            this.maskDate.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskDate.OcxState")));
            this.maskDate.Size = new System.Drawing.Size(340, 22);
            this.maskDate.TabIndex = 1;
            this.maskDate.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskDate.FocusOut += new System.EventHandler(this.mask_FocusOut);
            this.maskDate.Change += new System.EventHandler(this.mask_Change);
            this.maskDate.ValidationError += new AxSftMaskLib80._ISftMaskEvents_ValidationErrorEventHandler(this.mask_ValidationError);
            this.maskDate.CustomValidation += new AxSftMaskLib80._ISftMaskEvents_CustomValidationEventHandler(this.mask_CustomValidation);
            this.maskDate.UpDownPress += new AxSftMaskLib80._ISftMaskEvents_UpDownPressEventHandler(this.mask_UpDownPress);
            this.maskDate.UpDownHandled += new AxSftMaskLib80._ISftMaskEvents_UpDownHandledEventHandler(this.mask_UpDownHandled);
            this.maskDate.InvokingCalculator += new AxSftMaskLib80._ISftMaskEvents_InvokingCalculatorEventHandler(this.mask_InvokingCalculator);
            this.maskDate.DropDown += new AxSftMaskLib80._ISftMaskEvents_DropDownEventHandler(this.mask_DropDown);
            this.maskDate.UpdateMonth += new AxSftMaskLib80._ISftMaskEvents_UpdateMonthEventHandler(this.mask_UpdateMonth);
            this.maskDate.CalendarKeyDown += new AxSftMaskLib80._ISftMaskEvents_CalendarKeyDownEventHandler(this.mask_CalendarKeyDown);
            this.maskDate.CalendarKeyPress += new AxSftMaskLib80._ISftMaskEvents_CalendarKeyPressEventHandler(this.mask_CalendarKeyPress);
            this.maskDate.CalendarKeyUp += new AxSftMaskLib80._ISftMaskEvents_CalendarKeyUpEventHandler(this.mask_CalendarKeyUp);
            this.maskDate.CalculatorKeyDown += new AxSftMaskLib80._ISftMaskEvents_CalculatorKeyDownEventHandler(this.mask_CalculatorKeyDown);
            this.maskDate.CalculatorKeyPress += new AxSftMaskLib80._ISftMaskEvents_CalculatorKeyPressEventHandler(this.mask_CalculatorKeyPress);
            this.maskDate.CalculatorKeyUp += new AxSftMaskLib80._ISftMaskEvents_CalculatorKeyUpEventHandler(this.mask_CalculatorKeyUp);
            this.maskDate.Matching += new AxSftMaskLib80._ISftMaskEvents_MatchingEventHandler(this.mask_Matching);
            this.maskDate.MatchAddCustomItems += new AxSftMaskLib80._ISftMaskEvents_MatchAddCustomItemsEventHandler(this.mask_MatchAddCustomItems);
            this.maskDate.MatchAccept += new AxSftMaskLib80._ISftMaskEvents_MatchAcceptEventHandler(this.mask_MatchAccept);
            this.maskDate.MatchCustom += new AxSftMaskLib80._ISftMaskEvents_MatchCustomEventHandler(this.mask_MatchCustom);
            this.maskDate.EllipseClicked += new System.EventHandler(this.mask_EllipseClicked);
            this.maskDate.PrePaste += new AxSftMaskLib80._ISftMaskEvents_PrePasteEventHandler(this.mask_PrePaste);
            this.maskDate.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            this.maskDate.KeyDownEvent += new AxSftMaskLib80._ISftMaskEvents_KeyDownEventHandler(this.mask_KeyDownEvent);
            this.maskDate.KeyPressEvent += new AxSftMaskLib80._ISftMaskEvents_KeyPressEventHandler(this.mask_KeyPressEvent);
            this.maskDate.KeyUpEvent += new AxSftMaskLib80._ISftMaskEvents_KeyUpEventHandler(this.mask_KeyUpEvent);
            this.maskDate.MouseDownEvent += new AxSftMaskLib80._ISftMaskEvents_MouseDownEventHandler(this.mask_MouseDownEvent);
            this.maskDate.MouseUpEvent += new AxSftMaskLib80._ISftMaskEvents_MouseUpEventHandler(this.mask_MouseUpEvent);
            this.maskDate.MouseDblClk += new AxSftMaskLib80._ISftMaskEvents_MouseDblClkEventHandler(this.mask_MouseDblClk);
            this.maskDate.MouseMoveEvent += new AxSftMaskLib80._ISftMaskEvents_MouseMoveEventHandler(this.mask_MouseMoveEvent);
            this.maskDate.SizeChange += new System.EventHandler(this.mask_SizeChange);
            this.maskDate.DarkModeChange += new AxSftMaskLib80._ISftMaskEvents_DarkModeChangeEventHandler(this.mask_DarkModeChange);
            this.maskDate.HighContrastChange += new AxSftMaskLib80._ISftMaskEvents_HighContrastChangeEventHandler(this.mask_HighContrastChange);
            this.maskDate.DPIChanged += new AxSftMaskLib80._ISftMaskEvents_DPIChangedEventHandler(this.mask_DPIChanged);
            //
            // maskPart
            //
            this.maskPart.Location = new System.Drawing.Point(12, 72);
            this.maskPart.Name = "maskPart";
            this.maskPart.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskPart.OcxState")));
            this.maskPart.Size = new System.Drawing.Size(340, 22);
            this.maskPart.TabIndex = 2;
            this.maskPart.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskPart.FocusOut += new System.EventHandler(this.mask_FocusOut);
            this.maskPart.Change += new System.EventHandler(this.mask_Change);
            this.maskPart.ValidationError += new AxSftMaskLib80._ISftMaskEvents_ValidationErrorEventHandler(this.mask_ValidationError);
            this.maskPart.CustomValidation += new AxSftMaskLib80._ISftMaskEvents_CustomValidationEventHandler(this.mask_CustomValidation);
            this.maskPart.UpDownPress += new AxSftMaskLib80._ISftMaskEvents_UpDownPressEventHandler(this.mask_UpDownPress);
            this.maskPart.UpDownHandled += new AxSftMaskLib80._ISftMaskEvents_UpDownHandledEventHandler(this.mask_UpDownHandled);
            this.maskPart.InvokingCalculator += new AxSftMaskLib80._ISftMaskEvents_InvokingCalculatorEventHandler(this.mask_InvokingCalculator);
            this.maskPart.DropDown += new AxSftMaskLib80._ISftMaskEvents_DropDownEventHandler(this.mask_DropDown);
            this.maskPart.UpdateMonth += new AxSftMaskLib80._ISftMaskEvents_UpdateMonthEventHandler(this.mask_UpdateMonth);
            this.maskPart.CalendarKeyDown += new AxSftMaskLib80._ISftMaskEvents_CalendarKeyDownEventHandler(this.mask_CalendarKeyDown);
            this.maskPart.CalendarKeyPress += new AxSftMaskLib80._ISftMaskEvents_CalendarKeyPressEventHandler(this.mask_CalendarKeyPress);
            this.maskPart.CalendarKeyUp += new AxSftMaskLib80._ISftMaskEvents_CalendarKeyUpEventHandler(this.mask_CalendarKeyUp);
            this.maskPart.CalculatorKeyDown += new AxSftMaskLib80._ISftMaskEvents_CalculatorKeyDownEventHandler(this.mask_CalculatorKeyDown);
            this.maskPart.CalculatorKeyPress += new AxSftMaskLib80._ISftMaskEvents_CalculatorKeyPressEventHandler(this.mask_CalculatorKeyPress);
            this.maskPart.CalculatorKeyUp += new AxSftMaskLib80._ISftMaskEvents_CalculatorKeyUpEventHandler(this.mask_CalculatorKeyUp);
            this.maskPart.Matching += new AxSftMaskLib80._ISftMaskEvents_MatchingEventHandler(this.mask_Matching);
            this.maskPart.MatchAddCustomItems += new AxSftMaskLib80._ISftMaskEvents_MatchAddCustomItemsEventHandler(this.mask_MatchAddCustomItems);
            this.maskPart.MatchAccept += new AxSftMaskLib80._ISftMaskEvents_MatchAcceptEventHandler(this.mask_MatchAccept);
            this.maskPart.MatchCustom += new AxSftMaskLib80._ISftMaskEvents_MatchCustomEventHandler(this.mask_MatchCustom);
            this.maskPart.EllipseClicked += new System.EventHandler(this.mask_EllipseClicked);
            this.maskPart.PrePaste += new AxSftMaskLib80._ISftMaskEvents_PrePasteEventHandler(this.mask_PrePaste);
            this.maskPart.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            this.maskPart.KeyDownEvent += new AxSftMaskLib80._ISftMaskEvents_KeyDownEventHandler(this.mask_KeyDownEvent);
            this.maskPart.KeyPressEvent += new AxSftMaskLib80._ISftMaskEvents_KeyPressEventHandler(this.mask_KeyPressEvent);
            this.maskPart.KeyUpEvent += new AxSftMaskLib80._ISftMaskEvents_KeyUpEventHandler(this.mask_KeyUpEvent);
            this.maskPart.MouseDownEvent += new AxSftMaskLib80._ISftMaskEvents_MouseDownEventHandler(this.mask_MouseDownEvent);
            this.maskPart.MouseUpEvent += new AxSftMaskLib80._ISftMaskEvents_MouseUpEventHandler(this.mask_MouseUpEvent);
            this.maskPart.MouseDblClk += new AxSftMaskLib80._ISftMaskEvents_MouseDblClkEventHandler(this.mask_MouseDblClk);
            this.maskPart.MouseMoveEvent += new AxSftMaskLib80._ISftMaskEvents_MouseMoveEventHandler(this.mask_MouseMoveEvent);
            this.maskPart.SizeChange += new System.EventHandler(this.mask_SizeChange);
            this.maskPart.DarkModeChange += new AxSftMaskLib80._ISftMaskEvents_DarkModeChangeEventHandler(this.mask_DarkModeChange);
            this.maskPart.HighContrastChange += new AxSftMaskLib80._ISftMaskEvents_HighContrastChangeEventHandler(this.mask_HighContrastChange);
            this.maskPart.DPIChanged += new AxSftMaskLib80._ISftMaskEvents_DPIChangedEventHandler(this.mask_DPIChanged);
            //
            // labelHelp
            //
            this.labelHelp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.labelHelp.Location = new System.Drawing.Point(12, 104);
            this.labelHelp.Name = "labelHelp";
            this.labelHelp.Size = new System.Drawing.Size(530, 84);
            this.labelHelp.TabIndex = 3;
            this.labelHelp.Text = "";
            //
            // checkMouseMove
            //
            this.checkMouseMove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkMouseMove.Location = new System.Drawing.Point(558, 14);
            this.checkMouseMove.Name = "checkMouseMove";
            this.checkMouseMove.Size = new System.Drawing.Size(230, 17);
            this.checkMouseMove.TabIndex = 4;
            this.checkMouseMove.Text = "Log &mouse movement";
            this.checkMouseMove.UseVisualStyleBackColor = true;
            //
            // checkCalculator
            //
            this.checkCalculator.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkCalculator.Location = new System.Drawing.Point(558, 36);
            this.checkCalculator.Name = "checkCalculator";
            this.checkCalculator.Size = new System.Drawing.Size(230, 17);
            this.checkCalculator.TabIndex = 5;
            this.checkCalculator.Text = "&Keep the calculator closed";
            this.checkCalculator.UseVisualStyleBackColor = true;
            //
            // buttonClear
            //
            this.buttonClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClear.Location = new System.Drawing.Point(558, 64);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(92, 25);
            this.buttonClear.TabIndex = 6;
            this.buttonClear.Text = "&Clear Events";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            //
            // listEvents
            //
            this.listEvents.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.listEvents.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {this.columnEvent, this.columnData});
            this.listEvents.FullRowSelect = true;
            this.listEvents.HideSelection = false;
            this.listEvents.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listEvents.Location = new System.Drawing.Point(12, 196);
            this.listEvents.Name = "listEvents";
            this.listEvents.Size = new System.Drawing.Size(776, 302);
            this.listEvents.TabIndex = 7;
            this.listEvents.UseCompatibleStateImageBehavior = false;
            this.listEvents.View = System.Windows.Forms.View.Details;
            this.listEvents.Resize += new System.EventHandler(this.listEvents_Resize);
            //
            // columnEvent
            //
            this.columnEvent.Text = "Event";
            this.columnEvent.Width = 340;
            //
            // columnData
            //
            this.columnData.Text = "Event Data";
            this.columnData.Width = 415;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 510);
            this.Controls.Add(this.maskAmount);
            this.Controls.Add(this.maskDate);
            this.Controls.Add(this.maskPart);
            this.Controls.Add(this.labelHelp);
            this.Controls.Add(this.checkMouseMove);
            this.Controls.Add(this.checkCalculator);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.listEvents);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SftMask/OCX - Event Viewer";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.maskAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskPart)).EndInit();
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

        private static readonly string[] partNumbers = { "AB-1001", "AB-1002", "AC-2040", "BX-0815", "BX-0900", "CD-3141" };

        private string lastEvent = "";              // the last event logged, so repeated events are collapsed
        private bool lastEventRepeated;
        private int newPart = 9000;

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
            foreach (AxSftMask field in new AxSftMask[] { maskAmount, maskDate, maskPart }) {
                field.DarkMode = SftMaskDarkModeConstants.darkSftMaskAuto;
                field.HighContrastMode = SftMaskHighContrastConstants.highContrastSftMaskAuto;
                field.PromptUnderline = true;
                // the form doesn't have a dark mode, so the captions keep its text color
                field.Caption.ForeColor = (uint)ColorTranslator.ToWin32(ForeColor);
            }
            maskAmount.Text = 125.5.ToString("0.00");
            maskDate.Contents.DateTime = DateTime.Today;
            maskPart.Text = "BX-0815";
            // The entries are saved in a file in the user's application data folder.
            maskPart.AutoComplete.File = "-\\Softelvdm\\Samples\\SftMask OCX\\Parts";
            maskPart.AutoComplete.Seed(partNumbers);

            SizeColumns();
            labelHelp.Text = "The events of the three fields are listed below with their arguments.\n" +
                "- Type +, -, * or / in the amount to open the calculator. Amounts over 10,000 are refused.\n" +
                "- Press Alt+Down in the date to open the calendar, and go to other months.\n" +
                "- Type a letter in the part number for suggestions. The last one and the button enter a new number.\n" +
                "- Type characters that a field doesn't accept, and paste text.";
            ClearEvents();
        }

        // The control asks for the next amount because its mask has no limits. The counter grows while the button or key is held.
        private string NextAmount(string text, bool up, int counter) {
            double amount = 0;
            if (counter > 0 && counter < 5)
                return text;
            if (!double.TryParse(text, out amount))
                amount = 0;
            double increment = counter > 40 ? 100 : counter > 20 ? 10 : 1;
            return (up ? amount + increment : amount - increment).ToString("0.00");
        }

        private void SetNewPartNumber() {
            ++newPart;
            maskPart.Text = "ZZ-" + newPart.ToString();
        }

        private void SizeColumns() {
            columnEvent.Width = listEvents.ClientSize.Width * 45 / 100;
            columnData.Width = listEvents.ClientSize.Width - columnEvent.Width;
        }

        private void listEvents_Resize(object sender, EventArgs e) {
            if (listEvents.IsHandleCreated)
                listEvents.BeginInvoke(new MethodInvoker(SizeColumns));    // once the list has its new size
        }

        private void AddEvent(string title, string data) {
            if (!listEvents.IsHandleCreated)
                return;                         // while the form is created
            if (lastEvent == title) {
                if (lastEventRepeated)
                    return;
                lastEventRepeated = true;
                data = "Additional " + title + " events ... now suppressed";
            } else {
                lastEvent = title;
                lastEventRepeated = false;
            }
            ListViewItem item = listEvents.Items.Add(title);
            item.SubItems.Add(data);
            listEvents.SelectedItems.Clear();
            item.Selected = true;
            item.EnsureVisible();
        }

        // Lists an event of a field with its arguments, the text of the field and what this sample does about it.
        private void LogEvent(object sender, string name, string data = "", string text = "", string note = "") {
            string title = (sender == maskAmount ? "Amount." : sender == maskDate ? "Date." : "Part Number.") + name;
            if (text.Length > 0)
                title += " (" + text + ")";
            if (note.Length > 0)
                title += " - " + note;
            AddEvent(title, data);
        }

        private void ClearEvents() {
            listEvents.Items.Clear();
            lastEvent = "";
            lastEventRepeated = false;
        }

        private void buttonClear_Click(object sender, EventArgs e) {
            ClearEvents();
        }

        // The events left out here are for OLE drag & drop.

private void mask_FocusIn(object sender, EventArgs e) {
            LogEvent(sender, "FocusIn");
        }

        private void mask_FocusOut(object sender, EventArgs e) {
            LogEvent(sender, "FocusOut");
        }

        private void mask_Change(object sender, EventArgs e) {
            LogEvent(sender, "Change", "", ((AxSftMask)sender).Text);
        }

        private void mask_ValidationError(object sender, _ISftMaskEvents_ValidationErrorEvent e) {
            LogEvent(sender, "ValidationError", "Text=" + e.text + " Failure=" + ((SftMaskFailureConstants)e.failure).ToString() + " KeyAscii=" + e.keyAscii + " InvalidPos=" + e.invalidPos);
        }

        private void mask_CustomValidation(object sender, _ISftMaskEvents_CustomValidationEvent e) {
            double amount = 0;
            if (sender == maskAmount && double.TryParse(maskAmount.Text, out amount))
                e.cancel = amount > 10000;
            LogEvent(sender, "CustomValidation", "Cancel=" + e.cancel, "", e.cancel ? "over 10,000, refused" : "");
        }

        private void mask_UpDownPress(object sender, _ISftMaskEvents_UpDownPressEvent e) {
            LogEvent(sender, "UpDownPress", "Up=" + e.up + " FieldStart=" + e.fieldStart + " FieldEnd=" + e.fieldEnd + " Counter=" + e.counter + " Field=" + e.field);
            e.field = NextAmount(e.field, e.up, e.counter);
        }

        private void mask_UpDownHandled(object sender, _ISftMaskEvents_UpDownHandledEvent e) {
            LogEvent(sender, "UpDownHandled", "Up=" + e.up);
        }

        private void mask_InvokingCalculator(object sender, _ISftMaskEvents_InvokingCalculatorEvent e) {
            LogEvent(sender, "InvokingCalculator", "KeyAscii=" + e.keyAscii, "", checkCalculator.Checked ? "refused" : "");
            if (checkCalculator.Checked)
                e.keyAscii = 0;
        }

        private void mask_DropDown(object sender, _ISftMaskEvents_DropDownEvent e) {
            LogEvent(sender, "DropDown", "Status=" + ((SftMaskDropDownConstants)e.status).ToString());
        }

        private void mask_UpdateMonth(object sender, _ISftMaskEvents_UpdateMonthEvent e) {
            LogEvent(sender, "UpdateMonth", "Dt=" + e.dt.ToShortDateString());
            // the last days of the months are bold
            DateTime month = new DateTime(e.dt.Year, e.dt.Month, 1);
            for (int i = 1; i <= 3; ++i)
                maskDate.Calendar.BoldDate = month.AddMonths(i).AddDays(-1);
        }

        private void mask_CalendarKeyDown(object sender, _ISftMaskEvents_CalendarKeyDownEvent e) {
            LogEvent(sender, "CalendarKeyDown", "KeyCode=0x" + e.keyCode.ToString("X2") + " Shift=" + e.shift);
        }

        private void mask_CalendarKeyPress(object sender, _ISftMaskEvents_CalendarKeyPressEvent e) {
            LogEvent(sender, "CalendarKeyPress", "KeyAscii=" + e.keyAscii);
        }

        private void mask_CalendarKeyUp(object sender, _ISftMaskEvents_CalendarKeyUpEvent e) {
            LogEvent(sender, "CalendarKeyUp", "KeyCode=0x" + e.keyCode.ToString("X2") + " Shift=" + e.shift);
        }

        private void mask_CalculatorKeyDown(object sender, _ISftMaskEvents_CalculatorKeyDownEvent e) {
            LogEvent(sender, "CalculatorKeyDown", "KeyCode=0x" + e.keyCode.ToString("X2") + " Shift=" + e.shift);
        }

        private void mask_CalculatorKeyPress(object sender, _ISftMaskEvents_CalculatorKeyPressEvent e) {
            LogEvent(sender, "CalculatorKeyPress", "KeyAscii=" + e.keyAscii);
        }

        private void mask_CalculatorKeyUp(object sender, _ISftMaskEvents_CalculatorKeyUpEvent e) {
            LogEvent(sender, "CalculatorKeyUp", "KeyCode=0x" + e.keyCode.ToString("X2") + " Shift=" + e.shift);
        }

        private void mask_Matching(object sender, _ISftMaskEvents_MatchingEvent e) {
            LogEvent(sender, "Matching", "Text=" + e.text + " EntryText=" + e.entryText + " Accept=" + e.accept);
        }

        private void mask_MatchAddCustomItems(object sender, _ISftMaskEvents_MatchAddCustomItemsEvent e) {
            LogEvent(sender, "MatchAddCustomItems", "Count=" + e.count);
            if (sender == maskPart)
                maskPart.AutoComplete.AddBottom("New part number", 1);
        }

        private void mask_MatchAccept(object sender, _ISftMaskEvents_MatchAcceptEvent e) {
            LogEvent(sender, "MatchAccept", "Text=" + e.text + " EntryText=" + e.entryText + " Accept=" + e.accept);
        }

        private void mask_MatchCustom(object sender, _ISftMaskEvents_MatchCustomEvent e) {
            LogEvent(sender, "MatchCustom", "Text=" + e.text + " EntryText=" + e.entryText + " EntryType=" + e.entryType);
            SetNewPartNumber();
        }

        private void mask_EllipseClicked(object sender, EventArgs e) {
            LogEvent(sender, "EllipseClicked");
            SetNewPartNumber();
        }

        private void mask_PrePaste(object sender, _ISftMaskEvents_PrePasteEvent e) {
            LogEvent(sender, "PrePaste", "Text=" + e.text);
        }

        private void mask_InputModeUpdate(object sender, _ISftMaskEvents_InputModeUpdateEvent e) {
            LogEvent(sender, "InputModeUpdate", "InsertMode=" + e.insertMode);
        }

        private void mask_KeyDownEvent(object sender, _ISftMaskEvents_KeyDownEvent e) {
            LogEvent(sender, "KeyDown", "KeyCode=0x" + e.keyCode.ToString("X2") + " Shift=" + e.shift);
        }

        private void mask_KeyPressEvent(object sender, _ISftMaskEvents_KeyPressEvent e) {
            LogEvent(sender, "KeyPress", "KeyAscii=" + e.keyAscii);
        }

        private void mask_KeyUpEvent(object sender, _ISftMaskEvents_KeyUpEvent e) {
            LogEvent(sender, "KeyUp", "KeyCode=0x" + e.keyCode.ToString("X2") + " Shift=" + e.shift);
        }

        private void mask_MouseDownEvent(object sender, _ISftMaskEvents_MouseDownEvent e) {
            LogEvent(sender, "MouseDown", "Button=" + e.button + " Shift=" + e.shift + " xPos=" + e.xPos + " yPos=" + e.yPos);
        }

        private void mask_MouseUpEvent(object sender, _ISftMaskEvents_MouseUpEvent e) {
            LogEvent(sender, "MouseUp", "Button=" + e.button + " Shift=" + e.shift + " xPos=" + e.xPos + " yPos=" + e.yPos);
        }

        private void mask_MouseDblClk(object sender, _ISftMaskEvents_MouseDblClkEvent e) {
            LogEvent(sender, "MouseDblClk", "Button=" + e.button + " Shift=" + e.shift + " xPos=" + e.xPos + " yPos=" + e.yPos);
        }

        private void mask_MouseMoveEvent(object sender, _ISftMaskEvents_MouseMoveEvent e) {
            if (!checkMouseMove.Checked)
                return;
            LogEvent(sender, "MouseMove", "Button=" + e.button + " Shift=" + e.shift + " xPos=" + e.xPos + " yPos=" + e.yPos);
        }

        private void mask_SizeChange(object sender, EventArgs e) {
            LogEvent(sender, "SizeChange");
        }

        private void mask_DarkModeChange(object sender, _ISftMaskEvents_DarkModeChangeEvent e) {
            LogEvent(sender, "DarkModeChange", "Active=" + e.active);
        }

        private void mask_HighContrastChange(object sender, _ISftMaskEvents_HighContrastChangeEvent e) {
            LogEvent(sender, "HighContrastChange", "Active=" + e.active);
        }

        private void mask_DPIChanged(object sender, _ISftMaskEvents_DPIChangedEvent e) {
            LogEvent(sender, "DPIChanged", "DPI=" + e.dPI);
        }
    }
}
