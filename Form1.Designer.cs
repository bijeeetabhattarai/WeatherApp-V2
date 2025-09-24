namespace P2_Bhattarai_Bijitaa
{
    partial class weatherForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(weatherForm));
            this.weatherPictureBox = new System.Windows.Forms.PictureBox();
            this.weatherInformationGroupBox = new System.Windows.Forms.GroupBox();
            this.cancelButton = new System.Windows.Forms.Button();
            this.stateComboBox = new System.Windows.Forms.ComboBox();
            this.dateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.tempTxt = new System.Windows.Forms.TextBox();
            this.cityTxt = new System.Windows.Forms.TextBox();
            this.addButton = new System.Windows.Forms.Button();
            this.updateButton = new System.Windows.Forms.Button();
            this.clearButton = new System.Windows.Forms.Button();
            this.dateLabel = new System.Windows.Forms.Label();
            this.tempFahrenheitLabel = new System.Windows.Forms.Label();
            this.stateLabel = new System.Windows.Forms.Label();
            this.cityLabel = new System.Windows.Forms.Label();
            this.averageTemperatureGroupBox = new System.Windows.Forms.GroupBox();
            this.regionAverageLabel = new System.Windows.Forms.Label();
            this.wiAverageLabel = new System.Windows.Forms.Label();
            this.iaAverageLabel = new System.Windows.Forms.Label();
            this.sdAverageLabel = new System.Windows.Forms.Label();
            this.ndAverageLabel = new System.Windows.Forms.Label();
            this.mnAverageLabel = new System.Windows.Forms.Label();
            this.regionPromptLabel = new System.Windows.Forms.Label();
            this.wiPromptLabel = new System.Windows.Forms.Label();
            this.iaPromptLabel = new System.Windows.Forms.Label();
            this.sdPromptLabel = new System.Windows.Forms.Label();
            this.ndPromptLabel = new System.Windows.Forms.Label();
            this.mnPromptLabel = new System.Windows.Forms.Label();
            this.outputListBox = new System.Windows.Forms.ListBox();
            this.dateallignmentLabel = new System.Windows.Forms.Label();
            this.cityAllignmentLabel = new System.Windows.Forms.Label();
            this.stateAllignmentLabel = new System.Windows.Forms.Label();
            this.tempAllignmentLabel = new System.Windows.Forms.Label();
            this.removeRecordButton = new System.Windows.Forms.Button();
            this.removeAllButton = new System.Windows.Forms.Button();
            this.highestTempButton = new System.Windows.Forms.Button();
            this.lowestTempButton = new System.Windows.Forms.Button();
            this.editButton = new System.Windows.Forms.Button();
            this.closeButton = new System.Windows.Forms.Button();
            this.searchCityTxt = new System.Windows.Forms.TextBox();
            this.searchCityPromptLabel = new System.Windows.Forms.Label();
            this.weatherForcastLabel = new System.Windows.Forms.Label();
            this.extremelyColdPictureBox = new System.Windows.Forms.PictureBox();
            this.weatherConditionLabel = new System.Windows.Forms.Label();
            this.coldpictureBox = new System.Windows.Forms.PictureBox();
            this.coolpictureBox = new System.Windows.Forms.PictureBox();
            this.sunnyPictureBox = new System.Windows.Forms.PictureBox();
            this.extremelyHotPictureBox = new System.Windows.Forms.PictureBox();
            this.snNumber = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.weatherPictureBox)).BeginInit();
            this.weatherInformationGroupBox.SuspendLayout();
            this.averageTemperatureGroupBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.extremelyColdPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coldpictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coolpictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.sunnyPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.extremelyHotPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // weatherPictureBox
            // 
            this.weatherPictureBox.BackColor = System.Drawing.SystemColors.Control;
            this.weatherPictureBox.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("weatherPictureBox.BackgroundImage")));
            this.weatherPictureBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.weatherPictureBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.weatherPictureBox.Location = new System.Drawing.Point(0, 0);
            this.weatherPictureBox.Name = "weatherPictureBox";
            this.weatherPictureBox.Size = new System.Drawing.Size(747, 796);
            this.weatherPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.weatherPictureBox.TabIndex = 0;
            this.weatherPictureBox.TabStop = false;
            this.weatherPictureBox.Click += new System.EventHandler(this.weatherPictureBox_Click_1);
            // 
            // weatherInformationGroupBox
            // 
            this.weatherInformationGroupBox.BackColor = System.Drawing.SystemColors.Control;
            this.weatherInformationGroupBox.Controls.Add(this.cancelButton);
            this.weatherInformationGroupBox.Controls.Add(this.stateComboBox);
            this.weatherInformationGroupBox.Controls.Add(this.dateTimePicker);
            this.weatherInformationGroupBox.Controls.Add(this.tempTxt);
            this.weatherInformationGroupBox.Controls.Add(this.cityTxt);
            this.weatherInformationGroupBox.Controls.Add(this.addButton);
            this.weatherInformationGroupBox.Controls.Add(this.updateButton);
            this.weatherInformationGroupBox.Controls.Add(this.clearButton);
            this.weatherInformationGroupBox.Controls.Add(this.dateLabel);
            this.weatherInformationGroupBox.Controls.Add(this.tempFahrenheitLabel);
            this.weatherInformationGroupBox.Controls.Add(this.stateLabel);
            this.weatherInformationGroupBox.Controls.Add(this.cityLabel);
            this.weatherInformationGroupBox.Location = new System.Drawing.Point(40, 109);
            this.weatherInformationGroupBox.Name = "weatherInformationGroupBox";
            this.weatherInformationGroupBox.Size = new System.Drawing.Size(316, 311);
            this.weatherInformationGroupBox.TabIndex = 1;
            this.weatherInformationGroupBox.TabStop = false;
            this.weatherInformationGroupBox.Text = "Weather Information";
            // 
            // cancelButton
            // 
            this.cancelButton.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.cancelButton.Location = new System.Drawing.Point(183, 229);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(112, 46);
            this.cancelButton.TabIndex = 7;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = false;
            this.cancelButton.Visible = false;
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            // 
            // stateComboBox
            // 
            this.stateComboBox.FormattingEnabled = true;
            this.stateComboBox.Items.AddRange(new object[] {
            "Select- State",
            "MN",
            "ND",
            "SD",
            "IA",
            "WI"});
            this.stateComboBox.Location = new System.Drawing.Point(159, 83);
            this.stateComboBox.Name = "stateComboBox";
            this.stateComboBox.Size = new System.Drawing.Size(149, 23);
            this.stateComboBox.TabIndex = 2;
            this.stateComboBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.stateComboBox_KeyDown);
            // 
            // dateTimePicker
            // 
            this.dateTimePicker.CustomFormat = "MM-dd-yyyy";
            this.dateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker.Location = new System.Drawing.Point(159, 184);
            this.dateTimePicker.Name = "dateTimePicker";
            this.dateTimePicker.Size = new System.Drawing.Size(149, 23);
            this.dateTimePicker.TabIndex = 4;
            this.dateTimePicker.Value = new System.DateTime(2024, 2, 27, 0, 0, 0, 0);
            this.dateTimePicker.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dateTimePicker_KeyDown);
            // 
            // tempTxt
            // 
            this.tempTxt.Location = new System.Drawing.Point(159, 136);
            this.tempTxt.Name = "tempTxt";
            this.tempTxt.Size = new System.Drawing.Size(149, 23);
            this.tempTxt.TabIndex = 3;
            this.tempTxt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.tempTxt_KeyDown);
            // 
            // cityTxt
            // 
            this.cityTxt.Location = new System.Drawing.Point(159, 40);
            this.cityTxt.Name = "cityTxt";
            this.cityTxt.Size = new System.Drawing.Size(149, 23);
            this.cityTxt.TabIndex = 1;
            this.cityTxt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.cityTxt_KeyDown);
            // 
            // addButton
            // 
            this.addButton.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.addButton.Location = new System.Drawing.Point(6, 229);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(115, 46);
            this.addButton.TabIndex = 4;
            this.addButton.Text = "Add Information";
            this.addButton.UseVisualStyleBackColor = false;
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // updateButton
            // 
            this.updateButton.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.updateButton.Location = new System.Drawing.Point(7, 229);
            this.updateButton.Name = "updateButton";
            this.updateButton.Size = new System.Drawing.Size(115, 46);
            this.updateButton.TabIndex = 6;
            this.updateButton.Text = "Update";
            this.updateButton.UseVisualStyleBackColor = false;
            this.updateButton.Visible = false;
            this.updateButton.Click += new System.EventHandler(this.updateButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.clearButton.Location = new System.Drawing.Point(181, 229);
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(112, 46);
            this.clearButton.TabIndex = 5;
            this.clearButton.Text = "Clear";
            this.clearButton.UseVisualStyleBackColor = false;
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // dateLabel
            // 
            this.dateLabel.Location = new System.Drawing.Point(22, 184);
            this.dateLabel.Name = "dateLabel";
            this.dateLabel.Size = new System.Drawing.Size(100, 23);
            this.dateLabel.TabIndex = 3;
            this.dateLabel.Text = "Date:";
            this.dateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tempFahrenheitLabel
            // 
            this.tempFahrenheitLabel.Location = new System.Drawing.Point(22, 136);
            this.tempFahrenheitLabel.Name = "tempFahrenheitLabel";
            this.tempFahrenheitLabel.Size = new System.Drawing.Size(131, 23);
            this.tempFahrenheitLabel.TabIndex = 2;
            this.tempFahrenheitLabel.Text = "Temp (Fahrenheit):";
            this.tempFahrenheitLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // stateLabel
            // 
            this.stateLabel.Location = new System.Drawing.Point(22, 84);
            this.stateLabel.Name = "stateLabel";
            this.stateLabel.Size = new System.Drawing.Size(100, 23);
            this.stateLabel.TabIndex = 1;
            this.stateLabel.Text = "State:";
            this.stateLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cityLabel
            // 
            this.cityLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cityLabel.Location = new System.Drawing.Point(21, 40);
            this.cityLabel.Name = "cityLabel";
            this.cityLabel.Size = new System.Drawing.Size(100, 23);
            this.cityLabel.TabIndex = 0;
            this.cityLabel.Text = "City:";
            this.cityLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // averageTemperatureGroupBox
            // 
            this.averageTemperatureGroupBox.Controls.Add(this.regionAverageLabel);
            this.averageTemperatureGroupBox.Controls.Add(this.wiAverageLabel);
            this.averageTemperatureGroupBox.Controls.Add(this.iaAverageLabel);
            this.averageTemperatureGroupBox.Controls.Add(this.sdAverageLabel);
            this.averageTemperatureGroupBox.Controls.Add(this.ndAverageLabel);
            this.averageTemperatureGroupBox.Controls.Add(this.mnAverageLabel);
            this.averageTemperatureGroupBox.Controls.Add(this.regionPromptLabel);
            this.averageTemperatureGroupBox.Controls.Add(this.wiPromptLabel);
            this.averageTemperatureGroupBox.Controls.Add(this.iaPromptLabel);
            this.averageTemperatureGroupBox.Controls.Add(this.sdPromptLabel);
            this.averageTemperatureGroupBox.Controls.Add(this.ndPromptLabel);
            this.averageTemperatureGroupBox.Controls.Add(this.mnPromptLabel);
            this.averageTemperatureGroupBox.Location = new System.Drawing.Point(406, 94);
            this.averageTemperatureGroupBox.Name = "averageTemperatureGroupBox";
            this.averageTemperatureGroupBox.Size = new System.Drawing.Size(291, 326);
            this.averageTemperatureGroupBox.TabIndex = 0;
            this.averageTemperatureGroupBox.TabStop = false;
            this.averageTemperatureGroupBox.Text = "Average Temperature";
            // 
            // regionAverageLabel
            // 
            this.regionAverageLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.regionAverageLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.regionAverageLabel.Location = new System.Drawing.Point(133, 266);
            this.regionAverageLabel.Name = "regionAverageLabel";
            this.regionAverageLabel.Size = new System.Drawing.Size(140, 45);
            this.regionAverageLabel.TabIndex = 11;
            this.regionAverageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // wiAverageLabel
            // 
            this.wiAverageLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.wiAverageLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.wiAverageLabel.Location = new System.Drawing.Point(133, 225);
            this.wiAverageLabel.Name = "wiAverageLabel";
            this.wiAverageLabel.Size = new System.Drawing.Size(140, 23);
            this.wiAverageLabel.TabIndex = 10;
            this.wiAverageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // iaAverageLabel
            // 
            this.iaAverageLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.iaAverageLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.iaAverageLabel.Location = new System.Drawing.Point(133, 180);
            this.iaAverageLabel.Name = "iaAverageLabel";
            this.iaAverageLabel.Size = new System.Drawing.Size(140, 23);
            this.iaAverageLabel.TabIndex = 9;
            this.iaAverageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // sdAverageLabel
            // 
            this.sdAverageLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.sdAverageLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.sdAverageLabel.Location = new System.Drawing.Point(133, 128);
            this.sdAverageLabel.Name = "sdAverageLabel";
            this.sdAverageLabel.Size = new System.Drawing.Size(140, 23);
            this.sdAverageLabel.TabIndex = 8;
            this.sdAverageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ndAverageLabel
            // 
            this.ndAverageLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ndAverageLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ndAverageLabel.Location = new System.Drawing.Point(133, 80);
            this.ndAverageLabel.Name = "ndAverageLabel";
            this.ndAverageLabel.Size = new System.Drawing.Size(140, 23);
            this.ndAverageLabel.TabIndex = 7;
            this.ndAverageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // mnAverageLabel
            // 
            this.mnAverageLabel.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.mnAverageLabel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.mnAverageLabel.Location = new System.Drawing.Point(133, 36);
            this.mnAverageLabel.Name = "mnAverageLabel";
            this.mnAverageLabel.Size = new System.Drawing.Size(140, 23);
            this.mnAverageLabel.TabIndex = 6;
            this.mnAverageLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // regionPromptLabel
            // 
            this.regionPromptLabel.BackColor = System.Drawing.SystemColors.Control;
            this.regionPromptLabel.Location = new System.Drawing.Point(18, 266);
            this.regionPromptLabel.Name = "regionPromptLabel";
            this.regionPromptLabel.Size = new System.Drawing.Size(88, 45);
            this.regionPromptLabel.TabIndex = 5;
            this.regionPromptLabel.Text = "Region";
            this.regionPromptLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // wiPromptLabel
            // 
            this.wiPromptLabel.AutoSize = true;
            this.wiPromptLabel.Location = new System.Drawing.Point(43, 229);
            this.wiPromptLabel.Name = "wiPromptLabel";
            this.wiPromptLabel.Size = new System.Drawing.Size(21, 15);
            this.wiPromptLabel.TabIndex = 4;
            this.wiPromptLabel.Text = "WI";
            this.wiPromptLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // iaPromptLabel
            // 
            this.iaPromptLabel.AutoSize = true;
            this.iaPromptLabel.Location = new System.Drawing.Point(43, 184);
            this.iaPromptLabel.Name = "iaPromptLabel";
            this.iaPromptLabel.Size = new System.Drawing.Size(18, 15);
            this.iaPromptLabel.TabIndex = 3;
            this.iaPromptLabel.Text = "IA";
            this.iaPromptLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // sdPromptLabel
            // 
            this.sdPromptLabel.AutoSize = true;
            this.sdPromptLabel.Location = new System.Drawing.Point(40, 136);
            this.sdPromptLabel.Name = "sdPromptLabel";
            this.sdPromptLabel.Size = new System.Drawing.Size(21, 15);
            this.sdPromptLabel.TabIndex = 2;
            this.sdPromptLabel.Text = "SD";
            this.sdPromptLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ndPromptLabel
            // 
            this.ndPromptLabel.AutoSize = true;
            this.ndPromptLabel.Location = new System.Drawing.Point(37, 88);
            this.ndPromptLabel.Name = "ndPromptLabel";
            this.ndPromptLabel.Size = new System.Drawing.Size(24, 15);
            this.ndPromptLabel.TabIndex = 1;
            this.ndPromptLabel.Text = "ND";
            this.ndPromptLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // mnPromptLabel
            // 
            this.mnPromptLabel.AutoSize = true;
            this.mnPromptLabel.Location = new System.Drawing.Point(34, 40);
            this.mnPromptLabel.Name = "mnPromptLabel";
            this.mnPromptLabel.Size = new System.Drawing.Size(27, 15);
            this.mnPromptLabel.TabIndex = 0;
            this.mnPromptLabel.Text = "MN";
            this.mnPromptLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // outputListBox
            // 
            this.outputListBox.Font = new System.Drawing.Font("Constantia", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.outputListBox.FormattingEnabled = true;
            this.outputListBox.ItemHeight = 18;
            this.outputListBox.Location = new System.Drawing.Point(37, 492);
            this.outputListBox.Name = "outputListBox";
            this.outputListBox.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.outputListBox.Size = new System.Drawing.Size(660, 148);
            this.outputListBox.TabIndex = 2;
           // this.outputListBox.SelectedIndexChanged += new System.EventHandler(this.outputListBox_SelectedIndexChanged);
            // 
            // dateallignmentLabel
            // 
            this.dateallignmentLabel.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.dateallignmentLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dateallignmentLabel.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.dateallignmentLabel.Location = new System.Drawing.Point(128, 438);
            this.dateallignmentLabel.Name = "dateallignmentLabel";
            this.dateallignmentLabel.Size = new System.Drawing.Size(115, 39);
            this.dateallignmentLabel.TabIndex = 3;
            this.dateallignmentLabel.Text = "Date";
            this.dateallignmentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cityAllignmentLabel
            // 
            this.cityAllignmentLabel.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.cityAllignmentLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cityAllignmentLabel.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.cityAllignmentLabel.Location = new System.Drawing.Point(286, 438);
            this.cityAllignmentLabel.Name = "cityAllignmentLabel";
            this.cityAllignmentLabel.Size = new System.Drawing.Size(110, 39);
            this.cityAllignmentLabel.TabIndex = 4;
            this.cityAllignmentLabel.Text = "City";
            this.cityAllignmentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // stateAllignmentLabel
            // 
            this.stateAllignmentLabel.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.stateAllignmentLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.stateAllignmentLabel.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.stateAllignmentLabel.Location = new System.Drawing.Point(435, 438);
            this.stateAllignmentLabel.Name = "stateAllignmentLabel";
            this.stateAllignmentLabel.Size = new System.Drawing.Size(113, 39);
            this.stateAllignmentLabel.TabIndex = 5;
            this.stateAllignmentLabel.Text = "State";
            this.stateAllignmentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tempAllignmentLabel
            // 
            this.tempAllignmentLabel.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.tempAllignmentLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tempAllignmentLabel.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.tempAllignmentLabel.Location = new System.Drawing.Point(583, 438);
            this.tempAllignmentLabel.Name = "tempAllignmentLabel";
            this.tempAllignmentLabel.Size = new System.Drawing.Size(114, 39);
            this.tempAllignmentLabel.TabIndex = 6;
            this.tempAllignmentLabel.Text = "Temperature";
            this.tempAllignmentLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // removeRecordButton
            // 
            this.removeRecordButton.BackColor = System.Drawing.SystemColors.Control;
            this.removeRecordButton.Location = new System.Drawing.Point(40, 670);
            this.removeRecordButton.Name = "removeRecordButton";
            this.removeRecordButton.Size = new System.Drawing.Size(113, 41);
            this.removeRecordButton.TabIndex = 8;
            this.removeRecordButton.Text = "Remove Record";
            this.removeRecordButton.UseVisualStyleBackColor = false;
            this.removeRecordButton.Click += new System.EventHandler(this.removeRecordButton_Click);
            // 
            // removeAllButton
            // 
            this.removeAllButton.Location = new System.Drawing.Point(234, 670);
            this.removeAllButton.Name = "removeAllButton";
            this.removeAllButton.Size = new System.Drawing.Size(114, 41);
            this.removeAllButton.TabIndex = 9;
            this.removeAllButton.Text = "Remove All";
            this.removeAllButton.UseVisualStyleBackColor = true;
            this.removeAllButton.Click += new System.EventHandler(this.removeAllButton_Click);
            // 
            // highestTempButton
            // 
            this.highestTempButton.Location = new System.Drawing.Point(38, 736);
            this.highestTempButton.Name = "highestTempButton";
            this.highestTempButton.Size = new System.Drawing.Size(115, 41);
            this.highestTempButton.TabIndex = 10;
            this.highestTempButton.Text = "Highest Temperature";
            this.highestTempButton.UseVisualStyleBackColor = true;
            this.highestTempButton.Click += new System.EventHandler(this.highestTempButton_Click);
            // 
            // lowestTempButton
            // 
            this.lowestTempButton.Location = new System.Drawing.Point(234, 736);
            this.lowestTempButton.Name = "lowestTempButton";
            this.lowestTempButton.Size = new System.Drawing.Size(114, 41);
            this.lowestTempButton.TabIndex = 11;
            this.lowestTempButton.Text = "Lowest Temperature";
            this.lowestTempButton.UseVisualStyleBackColor = true;
            this.lowestTempButton.Click += new System.EventHandler(this.lowestTempButton_Click);
            // 
            // editButton
            // 
            this.editButton.Location = new System.Drawing.Point(407, 736);
            this.editButton.Name = "editButton";
            this.editButton.Size = new System.Drawing.Size(113, 41);
            this.editButton.TabIndex = 12;
            this.editButton.Text = "Edit";
            this.editButton.UseVisualStyleBackColor = true;
            this.editButton.Click += new System.EventHandler(this.editButton_Click);
            // 
            // closeButton
            // 
            this.closeButton.Location = new System.Drawing.Point(583, 736);
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(114, 41);
            this.closeButton.TabIndex = 13;
            this.closeButton.Text = "Close";
            this.closeButton.UseVisualStyleBackColor = true;
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // searchCityTxt
            // 
            this.searchCityTxt.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest;
            this.searchCityTxt.Location = new System.Drawing.Point(566, 680);
            this.searchCityTxt.Name = "searchCityTxt";
            this.searchCityTxt.Size = new System.Drawing.Size(131, 23);
            this.searchCityTxt.TabIndex = 14;
            this.searchCityTxt.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.searchCityTxt.TextChanged += new System.EventHandler(this.searchCityTxt_TextChanged);
            this.searchCityTxt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.searchCityTxt_KeyDown);
            this.searchCityTxt.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.searchCityTxt_KeyPress);
            this.searchCityTxt.Leave += new System.EventHandler(this.searchCityTxt_Leave);
            // 
            // searchCityPromptLabel
            // 
            this.searchCityPromptLabel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.searchCityPromptLabel.Location = new System.Drawing.Point(407, 670);
            this.searchCityPromptLabel.Name = "searchCityPromptLabel";
            this.searchCityPromptLabel.Size = new System.Drawing.Size(113, 41);
            this.searchCityPromptLabel.TabIndex = 15;
            this.searchCityPromptLabel.Text = "Search City :";
            this.searchCityPromptLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // weatherForcastLabel
            // 
            this.weatherForcastLabel.Font = new System.Drawing.Font("Bahnschrift SemiBold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.weatherForcastLabel.Location = new System.Drawing.Point(243, 19);
            this.weatherForcastLabel.Name = "weatherForcastLabel";
            this.weatherForcastLabel.Size = new System.Drawing.Size(205, 46);
            this.weatherForcastLabel.TabIndex = 16;
            this.weatherForcastLabel.Text = "The weather forecast ";
            this.weatherForcastLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // extremelyColdPictureBox
            // 
            this.extremelyColdPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("extremelyColdPictureBox.Image")));
            this.extremelyColdPictureBox.Location = new System.Drawing.Point(40, 0);
            this.extremelyColdPictureBox.Name = "extremelyColdPictureBox";
            this.extremelyColdPictureBox.Size = new System.Drawing.Size(177, 103);
            this.extremelyColdPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.extremelyColdPictureBox.TabIndex = 17;
            this.extremelyColdPictureBox.TabStop = false;
            this.extremelyColdPictureBox.Visible = false;
            // 
            // weatherConditionLabel
            // 
            this.weatherConditionLabel.Font = new System.Drawing.Font("Bahnschrift SemiBold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.weatherConditionLabel.Location = new System.Drawing.Point(463, 12);
            this.weatherConditionLabel.Name = "weatherConditionLabel";
            this.weatherConditionLabel.Size = new System.Drawing.Size(259, 61);
            this.weatherConditionLabel.TabIndex = 18;
            this.weatherConditionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.weatherConditionLabel.Visible = false;
            // 
            // coldpictureBox
            // 
            this.coldpictureBox.Image = ((System.Drawing.Image)(resources.GetObject("coldpictureBox.Image")));
            this.coldpictureBox.Location = new System.Drawing.Point(37, 0);
            this.coldpictureBox.Name = "coldpictureBox";
            this.coldpictureBox.Size = new System.Drawing.Size(180, 103);
            this.coldpictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.coldpictureBox.TabIndex = 19;
            this.coldpictureBox.TabStop = false;
            this.coldpictureBox.Visible = false;
            // 
            // coolpictureBox
            // 
            this.coolpictureBox.Image = ((System.Drawing.Image)(resources.GetObject("coolpictureBox.Image")));
            this.coolpictureBox.Location = new System.Drawing.Point(40, 0);
            this.coolpictureBox.Name = "coolpictureBox";
            this.coolpictureBox.Size = new System.Drawing.Size(177, 103);
            this.coolpictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.coolpictureBox.TabIndex = 20;
            this.coolpictureBox.TabStop = false;
            this.coolpictureBox.Visible = false;
            // 
            // sunnyPictureBox
            // 
            this.sunnyPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("sunnyPictureBox.Image")));
            this.sunnyPictureBox.Location = new System.Drawing.Point(40, 0);
            this.sunnyPictureBox.Name = "sunnyPictureBox";
            this.sunnyPictureBox.Size = new System.Drawing.Size(177, 103);
            this.sunnyPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.sunnyPictureBox.TabIndex = 21;
            this.sunnyPictureBox.TabStop = false;
            this.sunnyPictureBox.Visible = false;
            // 
            // extremelyHotPictureBox
            // 
            this.extremelyHotPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("extremelyHotPictureBox.Image")));
            this.extremelyHotPictureBox.Location = new System.Drawing.Point(39, 1);
            this.extremelyHotPictureBox.Name = "extremelyHotPictureBox";
            this.extremelyHotPictureBox.Size = new System.Drawing.Size(178, 102);
            this.extremelyHotPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.extremelyHotPictureBox.TabIndex = 22;
            this.extremelyHotPictureBox.TabStop = false;
            this.extremelyHotPictureBox.Visible = false;
            // 
            // snNumber
            // 
            this.snNumber.BackColor = System.Drawing.SystemColors.InactiveBorder;
            this.snNumber.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.snNumber.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.snNumber.Location = new System.Drawing.Point(40, 438);
            this.snNumber.Name = "snNumber";
            this.snNumber.Size = new System.Drawing.Size(53, 39);
            this.snNumber.TabIndex = 23;
            this.snNumber.Text = "S.N";
            this.snNumber.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // weatherForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(747, 796);
            this.Controls.Add(this.snNumber);
            this.Controls.Add(this.extremelyHotPictureBox);
            this.Controls.Add(this.sunnyPictureBox);
            this.Controls.Add(this.coolpictureBox);
            this.Controls.Add(this.coldpictureBox);
            this.Controls.Add(this.weatherConditionLabel);
            this.Controls.Add(this.extremelyColdPictureBox);
            this.Controls.Add(this.weatherForcastLabel);
            this.Controls.Add(this.searchCityPromptLabel);
            this.Controls.Add(this.searchCityTxt);
            this.Controls.Add(this.closeButton);
            this.Controls.Add(this.editButton);
            this.Controls.Add(this.lowestTempButton);
            this.Controls.Add(this.highestTempButton);
            this.Controls.Add(this.removeAllButton);
            this.Controls.Add(this.removeRecordButton);
            this.Controls.Add(this.tempAllignmentLabel);
            this.Controls.Add(this.stateAllignmentLabel);
            this.Controls.Add(this.cityAllignmentLabel);
            this.Controls.Add(this.dateallignmentLabel);
            this.Controls.Add(this.outputListBox);
            this.Controls.Add(this.averageTemperatureGroupBox);
            this.Controls.Add(this.weatherInformationGroupBox);
            this.Controls.Add(this.weatherPictureBox);
            this.Name = "weatherForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Weather Analysis  Version 3.0 @copyright  Bijita Bhattarai";
            this.Load += new System.EventHandler(this.weatherForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.weatherPictureBox)).EndInit();
            this.weatherInformationGroupBox.ResumeLayout(false);
            this.weatherInformationGroupBox.PerformLayout();
            this.averageTemperatureGroupBox.ResumeLayout(false);
            this.averageTemperatureGroupBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.extremelyColdPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coldpictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coolpictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.sunnyPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.extremelyHotPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PictureBox weatherPictureBox;
        private GroupBox weatherInformationGroupBox;
        private DateTimePicker dateTimePicker;
        private TextBox tempTxt;
        private TextBox cityTxt;
        private Button updateButton;
        private Button clearButton;
        private Button addButton;
        private Label dateLabel;
        private Label tempFahrenheitLabel;
        private Label stateLabel;
        private Label cityLabel;
        private GroupBox averageTemperatureGroupBox;
        private Label regionAverageLabel;
        private Label wiAverageLabel;
        private Label iaAverageLabel;
        private Label sdAverageLabel;
        private Label ndAverageLabel;
        private Label mnAverageLabel;
        private Label regionPromptLabel;
        private Label wiPromptLabel;
        private Label iaPromptLabel;
        private Label sdPromptLabel;
        private Label ndPromptLabel;
        private Label mnPromptLabel;
        private ListBox outputListBox;
        private Label dateallignmentLabel;
        private Label cityAllignmentLabel;
        private Label stateAllignmentLabel;
        private Label tempAllignmentLabel;
        private Button removeRecordButton;
        private Button removeAllButton;
        private Button highestTempButton;
        private Button lowestTempButton;
        private Button editButton;
        private Button closeButton;
        private TextBox searchCityTxt;
        private ComboBox stateComboBox;
        private Label searchCityPromptLabel;
        private Button cancelButton;
        private Label weatherForcastLabel;
        private PictureBox extremelyColdPictureBox;
        private Label weatherConditionLabel;
        private PictureBox coldpictureBox;
        private PictureBox coolpictureBox;
        private PictureBox sunnyPictureBox;
        private PictureBox extremelyHotPictureBox;
        private Label snNumber;
    }
}