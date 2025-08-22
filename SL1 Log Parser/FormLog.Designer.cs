namespace SL1_Log_Parser
{
    partial class FormLog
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLog));
            this.groupBoxLog = new System.Windows.Forms.GroupBox();
            this.dataGridViewLog = new System.Windows.Forms.DataGridView();
            this.labelLoading = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.buttonDone = new System.Windows.Forms.Button();
            this.groupBoxFilters = new System.Windows.Forms.GroupBox();
            this.comboBoxDID = new System.Windows.Forms.ComboBox();
            this.labelDID = new System.Windows.Forms.Label();
            this.labelThreadFilter = new System.Windows.Forms.Label();
            this.comboBoxThreads = new System.Windows.Forms.ComboBox();
            this.groupBoxLogLebel = new System.Windows.Forms.GroupBox();
            this.checkBoxCritical = new System.Windows.Forms.CheckBox();
            this.checkBoxError = new System.Windows.Forms.CheckBox();
            this.checkBoxWarning = new System.Windows.Forms.CheckBox();
            this.checkBoxInfo = new System.Windows.Forms.CheckBox();
            this.checkBoxDebug = new System.Windows.Forms.CheckBox();
            this.buttonApplyFilter = new System.Windows.Forms.Button();
            this.groupBoxLog.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLog)).BeginInit();
            this.groupBoxFilters.SuspendLayout();
            this.groupBoxLogLebel.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxLog
            // 
            this.groupBoxLog.Controls.Add(this.dataGridViewLog);
            this.groupBoxLog.Location = new System.Drawing.Point(14, 40);
            this.groupBoxLog.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBoxLog.Name = "groupBoxLog";
            this.groupBoxLog.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.groupBoxLog.Size = new System.Drawing.Size(2127, 798);
            this.groupBoxLog.TabIndex = 1;
            this.groupBoxLog.TabStop = false;
            this.groupBoxLog.Text = "Log Data:";
            // 
            // dataGridViewLog
            // 
            this.dataGridViewLog.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewLog.Location = new System.Drawing.Point(21, 33);
            this.dataGridViewLog.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dataGridViewLog.Name = "dataGridViewLog";
            this.dataGridViewLog.RowHeadersWidth = 51;
            this.dataGridViewLog.RowTemplate.Height = 24;
            this.dataGridViewLog.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewLog.Size = new System.Drawing.Size(2088, 744);
            this.dataGridViewLog.TabIndex = 1;
            this.dataGridViewLog.RowPrePaint += new System.Windows.Forms.DataGridViewRowPrePaintEventHandler(this.dataGridViewLog_RowPrePaint);
            this.dataGridViewLog.RowsAdded += new System.Windows.Forms.DataGridViewRowsAddedEventHandler(this.dataGridViewLog_RowsAdded);
            this.dataGridViewLog.SizeChanged += new System.EventHandler(this.dataGridViewLog_SizeChanged);
            this.dataGridViewLog.MouseUp += new System.Windows.Forms.MouseEventHandler(this.dataGridViewLog_MouseUp);
            // 
            // labelLoading
            // 
            this.labelLoading.AutoSize = true;
            this.labelLoading.BackColor = System.Drawing.Color.White;
            this.labelLoading.Font = new System.Drawing.Font("Arial Narrow", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelLoading.Location = new System.Drawing.Point(863, 870);
            this.labelLoading.Name = "labelLoading";
            this.labelLoading.Size = new System.Drawing.Size(139, 22);
            this.labelLoading.TabIndex = 2;
            this.labelLoading.Text = "Loading log data...";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(2152, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // buttonDone
            // 
            this.buttonDone.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonDone.Location = new System.Drawing.Point(2065, 851);
            this.buttonDone.Name = "buttonDone";
            this.buttonDone.Size = new System.Drawing.Size(75, 23);
            this.buttonDone.TabIndex = 4;
            this.buttonDone.Text = "Done";
            this.buttonDone.UseVisualStyleBackColor = true;
            this.buttonDone.Click += new System.EventHandler(this.buttonDone_Click);
            // 
            // groupBoxFilters
            // 
            this.groupBoxFilters.Controls.Add(this.buttonApplyFilter);
            this.groupBoxFilters.Controls.Add(this.groupBoxLogLebel);
            this.groupBoxFilters.Controls.Add(this.comboBoxDID);
            this.groupBoxFilters.Controls.Add(this.labelDID);
            this.groupBoxFilters.Controls.Add(this.labelThreadFilter);
            this.groupBoxFilters.Controls.Add(this.comboBoxThreads);
            this.groupBoxFilters.Location = new System.Drawing.Point(14, 851);
            this.groupBoxFilters.Name = "groupBoxFilters";
            this.groupBoxFilters.Size = new System.Drawing.Size(790, 163);
            this.groupBoxFilters.TabIndex = 9;
            this.groupBoxFilters.TabStop = false;
            this.groupBoxFilters.Text = "Filters:";
            // 
            // comboBoxDID
            // 
            this.comboBoxDID.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxDID.FormattingEnabled = true;
            this.comboBoxDID.Location = new System.Drawing.Point(111, 28);
            this.comboBoxDID.Name = "comboBoxDID";
            this.comboBoxDID.Size = new System.Drawing.Size(121, 21);
            this.comboBoxDID.TabIndex = 12;
            this.comboBoxDID.SelectedIndexChanged += new System.EventHandler(this.comboBoxDID_SelectedIndexChanged_1);
            // 
            // labelDID
            // 
            this.labelDID.AutoSize = true;
            this.labelDID.Location = new System.Drawing.Point(18, 28);
            this.labelDID.Name = "labelDID";
            this.labelDID.Size = new System.Drawing.Size(62, 15);
            this.labelDID.TabIndex = 11;
            this.labelDID.Text = "Device ID:";
            // 
            // labelThreadFilter
            // 
            this.labelThreadFilter.AutoSize = true;
            this.labelThreadFilter.Location = new System.Drawing.Point(18, 66);
            this.labelThreadFilter.Name = "labelThreadFilter";
            this.labelThreadFilter.Size = new System.Drawing.Size(79, 15);
            this.labelThreadFilter.TabIndex = 10;
            this.labelThreadFilter.Text = "Thread Filter:";
            this.labelThreadFilter.Click += new System.EventHandler(this.labelThreadFilter_Click);
            // 
            // comboBoxThreads
            // 
            this.comboBoxThreads.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxThreads.FormattingEnabled = true;
            this.comboBoxThreads.Location = new System.Drawing.Point(111, 66);
            this.comboBoxThreads.Name = "comboBoxThreads";
            this.comboBoxThreads.Size = new System.Drawing.Size(201, 21);
            this.comboBoxThreads.TabIndex = 9;
            this.comboBoxThreads.SelectedIndexChanged += new System.EventHandler(this.comboBoxThreads_SelectedIndexChanged_1);
            // 
            // groupBoxLogLebel
            // 
            this.groupBoxLogLebel.Controls.Add(this.checkBoxCritical);
            this.groupBoxLogLebel.Controls.Add(this.checkBoxError);
            this.groupBoxLogLebel.Controls.Add(this.checkBoxWarning);
            this.groupBoxLogLebel.Controls.Add(this.checkBoxInfo);
            this.groupBoxLogLebel.Controls.Add(this.checkBoxDebug);
            this.groupBoxLogLebel.Location = new System.Drawing.Point(339, 19);
            this.groupBoxLogLebel.Name = "groupBoxLogLebel";
            this.groupBoxLogLebel.Size = new System.Drawing.Size(328, 118);
            this.groupBoxLogLebel.TabIndex = 14;
            this.groupBoxLogLebel.TabStop = false;
            this.groupBoxLogLebel.Text = "Log Level:";
            // 
            // checkBoxCritical
            // 
            this.checkBoxCritical.AutoSize = true;
            this.checkBoxCritical.Location = new System.Drawing.Point(218, 61);
            this.checkBoxCritical.Name = "checkBoxCritical";
            this.checkBoxCritical.Size = new System.Drawing.Size(66, 19);
            this.checkBoxCritical.TabIndex = 9;
            this.checkBoxCritical.Text = "Critical";
            this.checkBoxCritical.UseVisualStyleBackColor = true;
            this.checkBoxCritical.CheckedChanged += new System.EventHandler(this.checkBoxCritical_CheckedChanged);
            // 
            // checkBoxError
            // 
            this.checkBoxError.AutoSize = true;
            this.checkBoxError.Location = new System.Drawing.Point(218, 36);
            this.checkBoxError.Name = "checkBoxError";
            this.checkBoxError.Size = new System.Drawing.Size(56, 19);
            this.checkBoxError.TabIndex = 8;
            this.checkBoxError.Text = "Error";
            this.checkBoxError.UseVisualStyleBackColor = true;
            this.checkBoxError.CheckedChanged += new System.EventHandler(this.checkBoxError_CheckedChanged);
            // 
            // checkBoxWarning
            // 
            this.checkBoxWarning.AutoSize = true;
            this.checkBoxWarning.Location = new System.Drawing.Point(27, 84);
            this.checkBoxWarning.Name = "checkBoxWarning";
            this.checkBoxWarning.Size = new System.Drawing.Size(75, 19);
            this.checkBoxWarning.TabIndex = 7;
            this.checkBoxWarning.Text = "Warning";
            this.checkBoxWarning.UseVisualStyleBackColor = true;
            this.checkBoxWarning.CheckedChanged += new System.EventHandler(this.checkBoxWarning_CheckedChanged);
            // 
            // checkBoxInfo
            // 
            this.checkBoxInfo.AutoSize = true;
            this.checkBoxInfo.Location = new System.Drawing.Point(27, 59);
            this.checkBoxInfo.Name = "checkBoxInfo";
            this.checkBoxInfo.Size = new System.Drawing.Size(49, 19);
            this.checkBoxInfo.TabIndex = 6;
            this.checkBoxInfo.Text = "Info";
            this.checkBoxInfo.UseVisualStyleBackColor = true;
            this.checkBoxInfo.CheckedChanged += new System.EventHandler(this.checkBoxInfo_CheckedChanged);
            // 
            // checkBoxDebug
            // 
            this.checkBoxDebug.AutoSize = true;
            this.checkBoxDebug.Location = new System.Drawing.Point(27, 34);
            this.checkBoxDebug.Name = "checkBoxDebug";
            this.checkBoxDebug.Size = new System.Drawing.Size(66, 19);
            this.checkBoxDebug.TabIndex = 5;
            this.checkBoxDebug.Text = "Debug";
            this.checkBoxDebug.UseVisualStyleBackColor = true;
            this.checkBoxDebug.CheckedChanged += new System.EventHandler(this.checkBoxDebug_CheckedChanged);
            // 
            // buttonApplyFilter
            // 
            this.buttonApplyFilter.Location = new System.Drawing.Point(687, 28);
            this.buttonApplyFilter.Name = "buttonApplyFilter";
            this.buttonApplyFilter.Size = new System.Drawing.Size(75, 23);
            this.buttonApplyFilter.TabIndex = 15;
            this.buttonApplyFilter.Text = "Apply";
            this.buttonApplyFilter.UseVisualStyleBackColor = true;
            this.buttonApplyFilter.Click += new System.EventHandler(this.buttonApplyFilter_Click);
            // 
            // FormLog
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonDone;
            this.ClientSize = new System.Drawing.Size(2152, 1117);
            this.Controls.Add(this.groupBoxFilters);
            this.Controls.Add(this.buttonDone);
            this.Controls.Add(this.labelLoading);
            this.Controls.Add(this.groupBoxLog);
            this.Controls.Add(this.menuStrip1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "FormLog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "FormLog";
            this.Load += new System.EventHandler(this.FormLog_Load);
            this.Shown += new System.EventHandler(this.FormLog_Shown);
            this.groupBoxLog.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewLog)).EndInit();
            this.groupBoxFilters.ResumeLayout(false);
            this.groupBoxFilters.PerformLayout();
            this.groupBoxLogLebel.ResumeLayout(false);
            this.groupBoxLogLebel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxLog;
        private System.Windows.Forms.DataGridView dataGridViewLog;
        private System.Windows.Forms.Label labelLoading;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.Button buttonDone;
        private System.Windows.Forms.GroupBox groupBoxFilters;
        private System.Windows.Forms.ComboBox comboBoxDID;
        private System.Windows.Forms.Label labelDID;
        private System.Windows.Forms.Label labelThreadFilter;
        private System.Windows.Forms.ComboBox comboBoxThreads;
        private System.Windows.Forms.GroupBox groupBoxLogLebel;
        private System.Windows.Forms.CheckBox checkBoxCritical;
        private System.Windows.Forms.CheckBox checkBoxError;
        private System.Windows.Forms.CheckBox checkBoxWarning;
        private System.Windows.Forms.CheckBox checkBoxInfo;
        private System.Windows.Forms.CheckBox checkBoxDebug;
        private System.Windows.Forms.Button buttonApplyFilter;
    }
}