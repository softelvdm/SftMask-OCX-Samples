// SftMask/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftMask-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftMask-OCX-8.0-reference.txt - see AGENTS.md.

using System;
using System.Drawing;
using System.Windows.Forms;

using AxSftMaskLib80;
using SftMaskLib80;

namespace DemoSample
{
    public class Form1 : System.Windows.Forms.Form
    {
        private AxSftMaskLib80.AxSftMask maskName;
        private AxSftMaskLib80.AxSftMask maskPhone;
        private AxSftMaskLib80.AxSftMask maskZip;
        private AxSftMaskLib80.AxSftMask maskDate;
        private AxSftMaskLib80.AxSftMask maskAmount;
        private AxSftMaskLib80.AxSftMask maskPercent;
        private AxSftMaskLib80.AxSftMask maskQuantity;
        private AxSftMaskLib80.AxSftMask maskAddress;
        private AxSftMaskLib80.AxSftMask maskSerial;
        private AxSftMaskLib80.AxSftMask maskPin;
        private AxSftMaskLib80.AxSftMask maskCity;
        private AxSftMaskLib80.AxSftMask maskFile;
        private System.Windows.Forms.Label labelInputMode;
        private System.Windows.Forms.ComboBox comboInputMode;
        private System.Windows.Forms.Label labelEntrySelect;
        private System.Windows.Forms.ComboBox comboEntrySelect;
        private System.Windows.Forms.Label labelPrompt;
        private System.Windows.Forms.ComboBox comboPrompt;
        private System.Windows.Forms.Label labelAlignment;
        private System.Windows.Forms.ComboBox comboAlignment;
        private System.Windows.Forms.Label labelDarkMode;
        private System.Windows.Forms.ComboBox comboDarkMode;
        private System.Windows.Forms.Label labelHighContrast;
        private System.Windows.Forms.ComboBox comboHighContrast;
        private System.Windows.Forms.CheckBox checkUnderline;
        private System.Windows.Forms.CheckBox checkInvalidColor;
        private System.Windows.Forms.CheckBox checkPictures;
        private System.Windows.Forms.CheckBox checkTabParts;
        private System.Windows.Forms.CheckBox checkAutoTab;
        private System.Windows.Forms.CheckBox checkLocked;
        private System.Windows.Forms.CheckBox checkThemes;
        private System.Windows.Forms.Label labelHint;
        private System.Windows.Forms.Label labelValues;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.GroupBox groupFields;
        private System.Windows.Forms.GroupBox groupOptions;
        private System.Windows.Forms.GroupBox groupFocus;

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
            this.maskName = new AxSftMaskLib80.AxSftMask();
            this.maskPhone = new AxSftMaskLib80.AxSftMask();
            this.maskZip = new AxSftMaskLib80.AxSftMask();
            this.maskDate = new AxSftMaskLib80.AxSftMask();
            this.maskAmount = new AxSftMaskLib80.AxSftMask();
            this.maskPercent = new AxSftMaskLib80.AxSftMask();
            this.maskQuantity = new AxSftMaskLib80.AxSftMask();
            this.maskAddress = new AxSftMaskLib80.AxSftMask();
            this.maskSerial = new AxSftMaskLib80.AxSftMask();
            this.maskPin = new AxSftMaskLib80.AxSftMask();
            this.maskCity = new AxSftMaskLib80.AxSftMask();
            this.maskFile = new AxSftMaskLib80.AxSftMask();
            this.labelInputMode = new System.Windows.Forms.Label();
            this.comboInputMode = new System.Windows.Forms.ComboBox();
            this.labelEntrySelect = new System.Windows.Forms.Label();
            this.comboEntrySelect = new System.Windows.Forms.ComboBox();
            this.labelPrompt = new System.Windows.Forms.Label();
            this.comboPrompt = new System.Windows.Forms.ComboBox();
            this.labelAlignment = new System.Windows.Forms.Label();
            this.comboAlignment = new System.Windows.Forms.ComboBox();
            this.labelDarkMode = new System.Windows.Forms.Label();
            this.comboDarkMode = new System.Windows.Forms.ComboBox();
            this.labelHighContrast = new System.Windows.Forms.Label();
            this.comboHighContrast = new System.Windows.Forms.ComboBox();
            this.checkUnderline = new System.Windows.Forms.CheckBox();
            this.checkInvalidColor = new System.Windows.Forms.CheckBox();
            this.checkPictures = new System.Windows.Forms.CheckBox();
            this.checkTabParts = new System.Windows.Forms.CheckBox();
            this.checkAutoTab = new System.Windows.Forms.CheckBox();
            this.checkLocked = new System.Windows.Forms.CheckBox();
            this.checkThemes = new System.Windows.Forms.CheckBox();
            this.labelHint = new System.Windows.Forms.Label();
            this.labelValues = new System.Windows.Forms.Label();
            this.buttonClose = new System.Windows.Forms.Button();
            this.groupFields = new System.Windows.Forms.GroupBox();
            this.groupOptions = new System.Windows.Forms.GroupBox();
            this.groupFocus = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.maskName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskPhone)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskZip)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskAmount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskPercent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskAddress)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskSerial)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskPin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskCity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskFile)).BeginInit();
            this.SuspendLayout();
            //
            // maskName
            //
            this.maskName.Location = new System.Drawing.Point(24, 26);
            this.maskName.Name = "maskName";
            this.maskName.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskName.OcxState")));
            this.maskName.Size = new System.Drawing.Size(340, 22);
            this.maskName.TabIndex = 0;
            this.maskName.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskName.Change += new System.EventHandler(this.mask_Change);
            this.maskName.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            //
            // maskPhone
            //
            this.maskPhone.Location = new System.Drawing.Point(24, 54);
            this.maskPhone.Name = "maskPhone";
            this.maskPhone.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskPhone.OcxState")));
            this.maskPhone.Size = new System.Drawing.Size(340, 22);
            this.maskPhone.TabIndex = 1;
            this.maskPhone.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskPhone.Change += new System.EventHandler(this.mask_Change);
            this.maskPhone.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            //
            // maskZip
            //
            this.maskZip.Location = new System.Drawing.Point(24, 82);
            this.maskZip.Name = "maskZip";
            this.maskZip.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskZip.OcxState")));
            this.maskZip.Size = new System.Drawing.Size(340, 22);
            this.maskZip.TabIndex = 2;
            this.maskZip.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskZip.Change += new System.EventHandler(this.mask_Change);
            this.maskZip.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            //
            // maskDate
            //
            this.maskDate.Location = new System.Drawing.Point(24, 110);
            this.maskDate.Name = "maskDate";
            this.maskDate.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskDate.OcxState")));
            this.maskDate.Size = new System.Drawing.Size(340, 22);
            this.maskDate.TabIndex = 3;
            this.maskDate.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskDate.Change += new System.EventHandler(this.mask_Change);
            this.maskDate.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            //
            // maskAmount
            //
            this.maskAmount.Location = new System.Drawing.Point(24, 138);
            this.maskAmount.Name = "maskAmount";
            this.maskAmount.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskAmount.OcxState")));
            this.maskAmount.Size = new System.Drawing.Size(340, 22);
            this.maskAmount.TabIndex = 4;
            this.maskAmount.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskAmount.Change += new System.EventHandler(this.mask_Change);
            this.maskAmount.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            this.maskAmount.UpDownPress += new AxSftMaskLib80._ISftMaskEvents_UpDownPressEventHandler(this.maskAmount_UpDownPress);
            //
            // maskPercent
            //
            this.maskPercent.Location = new System.Drawing.Point(24, 166);
            this.maskPercent.Name = "maskPercent";
            this.maskPercent.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskPercent.OcxState")));
            this.maskPercent.Size = new System.Drawing.Size(340, 22);
            this.maskPercent.TabIndex = 5;
            this.maskPercent.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskPercent.Change += new System.EventHandler(this.mask_Change);
            this.maskPercent.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            //
            // maskQuantity
            //
            this.maskQuantity.Location = new System.Drawing.Point(24, 194);
            this.maskQuantity.Name = "maskQuantity";
            this.maskQuantity.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskQuantity.OcxState")));
            this.maskQuantity.Size = new System.Drawing.Size(340, 22);
            this.maskQuantity.TabIndex = 6;
            this.maskQuantity.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskQuantity.Change += new System.EventHandler(this.mask_Change);
            this.maskQuantity.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            //
            // maskAddress
            //
            this.maskAddress.Location = new System.Drawing.Point(24, 222);
            this.maskAddress.Name = "maskAddress";
            this.maskAddress.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskAddress.OcxState")));
            this.maskAddress.Size = new System.Drawing.Size(340, 22);
            this.maskAddress.TabIndex = 7;
            this.maskAddress.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskAddress.Change += new System.EventHandler(this.mask_Change);
            this.maskAddress.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            //
            // maskSerial
            //
            this.maskSerial.Location = new System.Drawing.Point(24, 250);
            this.maskSerial.Name = "maskSerial";
            this.maskSerial.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskSerial.OcxState")));
            this.maskSerial.Size = new System.Drawing.Size(340, 22);
            this.maskSerial.TabIndex = 8;
            this.maskSerial.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskSerial.Change += new System.EventHandler(this.mask_Change);
            this.maskSerial.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            //
            // maskPin
            //
            this.maskPin.Location = new System.Drawing.Point(24, 278);
            this.maskPin.Name = "maskPin";
            this.maskPin.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskPin.OcxState")));
            this.maskPin.Size = new System.Drawing.Size(340, 22);
            this.maskPin.TabIndex = 9;
            this.maskPin.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskPin.Change += new System.EventHandler(this.mask_Change);
            this.maskPin.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            //
            // maskCity
            //
            this.maskCity.Location = new System.Drawing.Point(24, 306);
            this.maskCity.Name = "maskCity";
            this.maskCity.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskCity.OcxState")));
            this.maskCity.Size = new System.Drawing.Size(340, 22);
            this.maskCity.TabIndex = 10;
            this.maskCity.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskCity.Change += new System.EventHandler(this.mask_Change);
            this.maskCity.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            //
            // maskFile
            //
            this.maskFile.Location = new System.Drawing.Point(24, 334);
            this.maskFile.Name = "maskFile";
            this.maskFile.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("maskFile.OcxState")));
            this.maskFile.Size = new System.Drawing.Size(340, 22);
            this.maskFile.TabIndex = 11;
            this.maskFile.FocusIn += new System.EventHandler(this.mask_FocusIn);
            this.maskFile.Change += new System.EventHandler(this.mask_Change);
            this.maskFile.InputModeUpdate += new AxSftMaskLib80._ISftMaskEvents_InputModeUpdateEventHandler(this.mask_InputModeUpdate);
            this.maskFile.EllipseClicked += new System.EventHandler(this.maskFile_EllipseClicked);
            //
            // labelInputMode
            //
            this.labelInputMode.Location = new System.Drawing.Point(404, 29);
            this.labelInputMode.Name = "labelInputMode";
            this.labelInputMode.Size = new System.Drawing.Size(116, 13);
            this.labelInputMode.TabIndex = 12;
            this.labelInputMode.Text = "&Edit mode:";
            //
            // comboInputMode
            //
            this.comboInputMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboInputMode.FormattingEnabled = true;
            this.comboInputMode.Location = new System.Drawing.Point(524, 26);
            this.comboInputMode.Name = "comboInputMode";
            this.comboInputMode.Size = new System.Drawing.Size(150, 21);
            this.comboInputMode.TabIndex = 13;
            this.comboInputMode.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // labelEntrySelect
            //
            this.labelEntrySelect.Location = new System.Drawing.Point(404, 55);
            this.labelEntrySelect.Name = "labelEntrySelect";
            this.labelEntrySelect.Size = new System.Drawing.Size(116, 13);
            this.labelEntrySelect.TabIndex = 14;
            this.labelEntrySelect.Text = "Select on entr&y:";
            //
            // comboEntrySelect
            //
            this.comboEntrySelect.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboEntrySelect.FormattingEnabled = true;
            this.comboEntrySelect.Location = new System.Drawing.Point(524, 52);
            this.comboEntrySelect.Name = "comboEntrySelect";
            this.comboEntrySelect.Size = new System.Drawing.Size(150, 21);
            this.comboEntrySelect.TabIndex = 15;
            this.comboEntrySelect.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // labelPrompt
            //
            this.labelPrompt.Location = new System.Drawing.Point(404, 81);
            this.labelPrompt.Name = "labelPrompt";
            this.labelPrompt.Size = new System.Drawing.Size(116, 13);
            this.labelPrompt.TabIndex = 16;
            this.labelPrompt.Text = "Promp&t character:";
            //
            // comboPrompt
            //
            this.comboPrompt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboPrompt.FormattingEnabled = true;
            this.comboPrompt.Location = new System.Drawing.Point(524, 78);
            this.comboPrompt.Name = "comboPrompt";
            this.comboPrompt.Size = new System.Drawing.Size(150, 21);
            this.comboPrompt.TabIndex = 17;
            this.comboPrompt.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // labelAlignment
            //
            this.labelAlignment.Location = new System.Drawing.Point(404, 107);
            this.labelAlignment.Name = "labelAlignment";
            this.labelAlignment.Size = new System.Drawing.Size(116, 13);
            this.labelAlignment.TabIndex = 18;
            this.labelAlignment.Text = "Caption ali&gnment:";
            //
            // comboAlignment
            //
            this.comboAlignment.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboAlignment.FormattingEnabled = true;
            this.comboAlignment.Location = new System.Drawing.Point(524, 104);
            this.comboAlignment.Name = "comboAlignment";
            this.comboAlignment.Size = new System.Drawing.Size(150, 21);
            this.comboAlignment.TabIndex = 19;
            this.comboAlignment.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // labelDarkMode
            //
            this.labelDarkMode.Location = new System.Drawing.Point(404, 133);
            this.labelDarkMode.Name = "labelDarkMode";
            this.labelDarkMode.Size = new System.Drawing.Size(116, 13);
            this.labelDarkMode.TabIndex = 20;
            this.labelDarkMode.Text = "Dark &mode:";
            //
            // comboDarkMode
            //
            this.comboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDarkMode.FormattingEnabled = true;
            this.comboDarkMode.Location = new System.Drawing.Point(524, 130);
            this.comboDarkMode.Name = "comboDarkMode";
            this.comboDarkMode.Size = new System.Drawing.Size(150, 21);
            this.comboDarkMode.TabIndex = 21;
            this.comboDarkMode.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // labelHighContrast
            //
            this.labelHighContrast.Location = new System.Drawing.Point(404, 159);
            this.labelHighContrast.Name = "labelHighContrast";
            this.labelHighContrast.Size = new System.Drawing.Size(116, 13);
            this.labelHighContrast.TabIndex = 22;
            this.labelHighContrast.Text = "&High contrast:";
            //
            // comboHighContrast
            //
            this.comboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHighContrast.FormattingEnabled = true;
            this.comboHighContrast.Location = new System.Drawing.Point(524, 156);
            this.comboHighContrast.Name = "comboHighContrast";
            this.comboHighContrast.Size = new System.Drawing.Size(150, 21);
            this.comboHighContrast.TabIndex = 23;
            this.comboHighContrast.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkUnderline
            //
            this.checkUnderline.Location = new System.Drawing.Point(404, 186);
            this.checkUnderline.Name = "checkUnderline";
            this.checkUnderline.Size = new System.Drawing.Size(270, 17);
            this.checkUnderline.TabIndex = 24;
            this.checkUnderline.Text = "&Underline what can be typed";
            this.checkUnderline.UseVisualStyleBackColor = true;
            this.checkUnderline.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkInvalidColor
            //
            this.checkInvalidColor.Location = new System.Drawing.Point(404, 208);
            this.checkInvalidColor.Name = "checkInvalidColor";
            this.checkInvalidColor.Size = new System.Drawing.Size(270, 17);
            this.checkInvalidColor.TabIndex = 25;
            this.checkInvalidColor.Text = "Color for in&valid input";
            this.checkInvalidColor.UseVisualStyleBackColor = true;
            this.checkInvalidColor.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkPictures
            //
            this.checkPictures.Location = new System.Drawing.Point(404, 230);
            this.checkPictures.Name = "checkPictures";
            this.checkPictures.Size = new System.Drawing.Size(270, 17);
            this.checkPictures.TabIndex = 26;
            this.checkPictures.Text = "Pictures &beside invalid input";
            this.checkPictures.UseVisualStyleBackColor = true;
            this.checkPictures.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkTabParts
            //
            this.checkTabParts.Location = new System.Drawing.Point(404, 252);
            this.checkTabParts.Name = "checkTabParts";
            this.checkTabParts.Size = new System.Drawing.Size(270, 17);
            this.checkTabParts.TabIndex = 27;
            this.checkTabParts.Text = "Tab moves bet&ween the parts of a field";
            this.checkTabParts.UseVisualStyleBackColor = true;
            this.checkTabParts.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkAutoTab
            //
            this.checkAutoTab.Location = new System.Drawing.Point(404, 274);
            this.checkAutoTab.Name = "checkAutoTab";
            this.checkAutoTab.Size = new System.Drawing.Size(270, 17);
            this.checkAutoTab.TabIndex = 28;
            this.checkAutoTab.Text = "Ne&xt field when a field is complete";
            this.checkAutoTab.UseVisualStyleBackColor = true;
            this.checkAutoTab.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkLocked
            //
            this.checkLocked.Location = new System.Drawing.Point(404, 296);
            this.checkLocked.Name = "checkLocked";
            this.checkLocked.Size = new System.Drawing.Size(270, 17);
            this.checkLocked.TabIndex = 29;
            this.checkLocked.Text = "&Locked fields";
            this.checkLocked.UseVisualStyleBackColor = true;
            this.checkLocked.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkThemes
            //
            this.checkThemes.Location = new System.Drawing.Point(404, 318);
            this.checkThemes.Name = "checkThemes";
            this.checkThemes.Size = new System.Drawing.Size(270, 17);
            this.checkThemes.TabIndex = 30;
            this.checkThemes.Text = "Windows themes";
            this.checkThemes.UseVisualStyleBackColor = true;
            this.checkThemes.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // labelHint
            //
            this.labelHint.Location = new System.Drawing.Point(24, 404);
            this.labelHint.Name = "labelHint";
            this.labelHint.Size = new System.Drawing.Size(650, 30);
            this.labelHint.TabIndex = 31;
            this.labelHint.Text = "";
            this.labelHint.UseMnemonic = false;
            //
            // labelValues
            //
            this.labelValues.Location = new System.Drawing.Point(24, 438);
            this.labelValues.Name = "labelValues";
            this.labelValues.Size = new System.Drawing.Size(650, 30);
            this.labelValues.TabIndex = 32;
            this.labelValues.Text = "";
            this.labelValues.UseMnemonic = false;
            //
            // buttonClose
            //
            this.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonClose.Location = new System.Drawing.Point(604, 488);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(82, 25);
            this.buttonClose.TabIndex = 33;
            this.buttonClose.Text = "Close";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            //
            // groupFields
            //
            this.groupFields.Location = new System.Drawing.Point(12, 6);
            this.groupFields.Name = "groupFields";
            this.groupFields.Size = new System.Drawing.Size(364, 364);
            this.groupFields.TabIndex = 34;
            this.groupFields.TabStop = false;
            this.groupFields.Text = "Fields";
            //
            // groupOptions
            //
            this.groupOptions.Location = new System.Drawing.Point(388, 6);
            this.groupOptions.Name = "groupOptions";
            this.groupOptions.Size = new System.Drawing.Size(298, 364);
            this.groupOptions.TabIndex = 35;
            this.groupOptions.TabStop = false;
            this.groupOptions.Text = "Options";
            //
            // groupFocus
            //
            this.groupFocus.Location = new System.Drawing.Point(12, 380);
            this.groupFocus.Name = "groupFocus";
            this.groupFocus.Size = new System.Drawing.Size(674, 98);
            this.groupFocus.TabIndex = 36;
            this.groupFocus.TabStop = false;
            this.groupFocus.Text = "Field with the focus";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonClose;
            this.ClientSize = new System.Drawing.Size(698, 525);
            this.Controls.Add(this.maskName);
            this.Controls.Add(this.maskPhone);
            this.Controls.Add(this.maskZip);
            this.Controls.Add(this.maskDate);
            this.Controls.Add(this.maskAmount);
            this.Controls.Add(this.maskPercent);
            this.Controls.Add(this.maskQuantity);
            this.Controls.Add(this.maskAddress);
            this.Controls.Add(this.maskSerial);
            this.Controls.Add(this.maskPin);
            this.Controls.Add(this.maskCity);
            this.Controls.Add(this.maskFile);
            this.Controls.Add(this.labelInputMode);
            this.Controls.Add(this.comboInputMode);
            this.Controls.Add(this.labelEntrySelect);
            this.Controls.Add(this.comboEntrySelect);
            this.Controls.Add(this.labelPrompt);
            this.Controls.Add(this.comboPrompt);
            this.Controls.Add(this.labelAlignment);
            this.Controls.Add(this.comboAlignment);
            this.Controls.Add(this.labelDarkMode);
            this.Controls.Add(this.comboDarkMode);
            this.Controls.Add(this.labelHighContrast);
            this.Controls.Add(this.comboHighContrast);
            this.Controls.Add(this.checkUnderline);
            this.Controls.Add(this.checkInvalidColor);
            this.Controls.Add(this.checkPictures);
            this.Controls.Add(this.checkTabParts);
            this.Controls.Add(this.checkAutoTab);
            this.Controls.Add(this.checkLocked);
            this.Controls.Add(this.checkThemes);
            this.Controls.Add(this.labelHint);
            this.Controls.Add(this.labelValues);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.groupFields);
            this.Controls.Add(this.groupOptions);
            this.Controls.Add(this.groupFocus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SftMask/OCX - Demo Sample";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.maskName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskPhone)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskZip)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskAmount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskPercent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskAddress)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskSerial)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskPin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskCity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.maskFile)).EndInit();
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

        // what is special about each field, in the order of the fields
        private static readonly string[] hints = {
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
            "Type a folder, such as C:\\, to choose from its files and folders, or click the button.",
        };

        private static readonly string[] cities = {
            "Amsterdam", "Athens", "Barcelona", "Berlin", "Boston", "Chicago", "Copenhagen", "Dublin", "Hamburg", "Lisbon", "London", "Madrid",
            "Melbourne", "Miami", "Milan", "Montreal", "Munich", "New Orleans", "New York", "Oslo", "Paris", "Prague", "Rome", "San Diego",
            "San Francisco", "Seattle", "Stockholm", "Sydney", "Tokyo", "Toronto", "Vancouver", "Vienna", "Zurich",
        };

        private const string Prompts = " _#*";

        private AxSftMask[] fields;
        private AxSftMask current;                          // the field with the input focus
        private bool initialized;
        private Icon warning;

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
            fields = new AxSftMask[] { maskName, maskPhone, maskZip, maskDate, maskAmount, maskPercent, maskQuantity, maskAddress, maskSerial, maskPin,
                maskCity, maskFile };
            foreach (AxSftMask field in fields) {
                field.DarkMode = SftMaskDarkModeConstants.darkSftMaskAuto;
                field.HighContrastMode = SftMaskHighContrastConstants.highContrastSftMaskAuto;
                field.ErrorHandling = SftMaskErrorHandlingConstants.errorHandlingSftMaskImmediate;
                field.MessageInvalid = "The input is not complete.";
                // the form doesn't have a dark mode, so the captions keep its text color
                field.Caption.ForeColor = (uint)ColorTranslator.ToWin32(ForeColor);
            }
            warning = StockIcon.Load(StockIcon.Warning, 16 * maskName.DPI / 96);

            maskName.Text = "Anna Berg";
            maskPhone.Text = "4075550142";
            maskZip.Text = "32801";
            maskDate.Contents.DateTime = DateTime.Today.AddDays(1).AddHours(9);
            maskAmount.Text = 1234.5.ToString("0.00");
            maskPercent.Text = "25";
            maskQuantity.Text = "10";
            maskAddress.Text = "192168001010";
            maskSerial.Text = "7K2M9";
            // The entries are saved in a file in the user's application data folder.
            maskCity.AutoComplete.File = "-\\Softelvdm\\Samples\\SftMask OCX\\Cities";
            maskCity.AutoComplete.Seed(cities);
            InitOptions();
            maskName.Select();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e) {
            warning.Dispose();
        }

        private void InitOptions() {
            comboInputMode.Items.AddRange(new object[] { "Insert only", "Insert", "Overtype", "Insert on entry", "Overtype on entry", "Insert, all fields" });
            comboInputMode.SelectedIndex = (int)maskName.InputMode;
            comboEntrySelect.Items.AddRange(new object[] { "Unchanged", "Everything", "Input, caret first", "Input, caret last", "None, caret first", "None, caret last" });
            comboEntrySelect.SelectedIndex = (int)SftMaskEntrySelectConstants.entrySftMaskSelectHomeEnd;
            comboPrompt.Items.AddRange(new object[] { "(space)", "_", "#", "*" });
            comboPrompt.SelectedIndex = 1;
            comboAlignment.Items.AddRange(new object[] { "Left", "Center", "Right" });
            comboAlignment.SelectedIndex = 0;
            comboDarkMode.Items.AddRange(new object[] { "Off", "On", "Auto" });
            comboDarkMode.SelectedIndex = (int)maskName.DarkMode;
            comboHighContrast.Items.AddRange(new object[] { "Off", "On", "Auto" });
            comboHighContrast.SelectedIndex = (int)maskName.HighContrastMode;
            checkUnderline.Checked = maskName.PromptUnderline;
            checkPictures.Checked = true;
            checkTabParts.Checked = true;
            checkThemes.Checked = true;

            initialized = true;
            foreach (Control c in Controls)
                if (c is ComboBox || c is CheckBox)
                    ApplyOption(c);
        }

        private void Option_Changed(object sender, EventArgs e) {
            if (initialized)
                ApplyOption(sender);
        }

        private void ApplyOption(object option) {
            foreach (AxSftMask field in fields) {
                if (option == comboInputMode)
                    field.InputMode = (SftMaskInputModeConstants)comboInputMode.SelectedIndex;
                else if (option == comboEntrySelect)
                    field.EntrySelect = (SftMaskEntrySelectConstants)comboEntrySelect.SelectedIndex;
                else if (option == comboPrompt)
                    field.PromptChar = Prompts.Substring(comboPrompt.SelectedIndex, 1);
                else if (option == comboAlignment)
                    field.Caption.Alignment = (SftMaskAlignConstants)comboAlignment.SelectedIndex;
                else if (option == comboDarkMode)
                    field.DarkMode = (SftMaskDarkModeConstants)comboDarkMode.SelectedIndex;
                else if (option == comboHighContrast)
                    field.HighContrastMode = (SftMaskHighContrastConstants)comboHighContrast.SelectedIndex;
                else if (option == checkUnderline)
                    field.PromptUnderline = checkUnderline.Checked;
                else if (option == checkPictures)
                    ShowPicture(field, checkPictures.Checked);
                else if (option == checkAutoTab)
                    field.AutoTab = checkAutoTab.Checked;
                else if (option == checkLocked)
                    field.Locked = checkLocked.Checked;
                else if (option == checkThemes)
                    field.UseThemes = checkThemes.Checked;
                if (option == checkInvalidColor || option == comboDarkMode || option == comboHighContrast)
                    SetInvalidColors(field, checkInvalidColor.Checked);
            }
            if (option == checkTabParts) {
                maskDate.TabAdvance = checkTabParts.Checked;
                maskAddress.TabAdvance = checkTabParts.Checked;
            }
        }

        // The control shows the picture while its contents don't fit the mask.
        private void ShowPicture(AxSftMask field, bool show) {
            field.ImageInvalid.Clear();
            if (show)
                field.ImageInvalid.IconHandle = (int)warning.Handle;
        }

        // Colors set by the application are used as given in dark mode too, so there are two for each mode.
        private static void SetInvalidColors(AxSftMask field, bool show) {
            if (!show) {
                field.BackColorInvalid = field.CtlBackColor;
                field.ForeColorInvalid = field.CtlForeColor;
            } else if (field.DarkModeActive) {
                field.BackColorInvalid = Color.FromArgb(84, 32, 32);
                field.ForeColorInvalid = Color.FromArgb(255, 200, 200);
            } else {
                field.BackColorInvalid = Color.MistyRose;
                field.ForeColorInvalid = Color.DarkRed;
            }
        }

        private void ShowField() {
            if (current == null)
                return;
            string text = current == maskPin ? "(not shown)" : "\"" + current.TextDisplay + "\"";
            string noLiterals = current == maskPin ? "(not shown)" : "\"" + current.TextDisplayNoLiterals + "\"";
            labelHint.Text = hints[Array.IndexOf(fields, current)];
            labelValues.Text = "Text: " + text + "    without literals: " + noLiterals + "\n" +
                (current.Contents.Valid ? "The input is valid. " : "The input is not valid. ") + (current.Insert ? "Insert mode." : "Overtype mode.");
        }

        private void buttonClose_Click(object sender, EventArgs e) {
            Close();
        }

        private void mask_FocusIn(object sender, EventArgs e) {
            current = (AxSftMask)sender;
            ShowField();
        }

        private void mask_Change(object sender, EventArgs e) {
            if (sender == current)
                ShowField();
        }

        private void mask_InputModeUpdate(object sender, _ISftMaskEvents_InputModeUpdateEvent e) {
            if (sender == current)
                ShowField();
        }

        // The event is needed only for numbers whose mask has no limits. The counter grows while the button or key is held.
        private void maskAmount_UpDownPress(object sender, _ISftMaskEvents_UpDownPressEvent e) {
            double amount;

            if (e.counter > 0 && e.counter < 5)
                return;
            if (!double.TryParse(e.field, out amount))
                amount = 0;
            double increment = e.counter > 40 ? 100 : e.counter > 20 ? 10 : 1;
            e.field = (e.up ? amount + increment : amount - increment).ToString("0.00");
        }

        private void maskFile_EllipseClicked(object sender, EventArgs e) {
            using (OpenFileDialog dialog = new OpenFileDialog()) {
                if (dialog.ShowDialog(this) == DialogResult.OK)
                    maskFile.Text = dialog.FileName;
            }
        }
    }
}
