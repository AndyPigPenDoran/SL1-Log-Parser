using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace SL1_Log_Parser
{
    public partial class FormLog : Form
    {
        private static string TYPE_FILTER = string.Empty;
        private static DataTable LOG_DATA = new DataTable();
        private static BindingSource LOG_BINDING = new BindingSource();

        public FormLog()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Prepare form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FormLog_Shown(object sender, EventArgs e)
        {
            string[] file = this.Tag.ToString().Split('\\');
            this.Text = string.Format("Log file: {0}", file.Last());

            this.Cursor = Cursors.WaitCursor;
            this.UseWaitCursor = true;
            Application.DoEvents();
            this.Show();

            ReadFile(this.Tag.ToString());

            this.Cursor = Cursors.Default;
            this.UseWaitCursor = false;
            Application.DoEvents();
        }

        /// <summary>
        /// Set the controls up
        /// </summary>
        private void SetControls()
        {
            // More appropriate fonts for the dataGrid
            dataGridViewLog.Font = new Font("Courier New", 8);
            dataGridViewLog.ColumnHeadersDefaultCellStyle.Font = new Font("Arial", 9, FontStyle.Bold);

            // Hide stuff
            labelLoading.Visible = false;

            // Anchor for resize
            groupBoxLog.Anchor = (AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom);
            dataGridViewLog.Anchor = (AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom);

            buttonDone.Anchor = (AnchorStyles.Right | AnchorStyles.Bottom);

            labelThreadFilter.Anchor = (AnchorStyles.Right | AnchorStyles.Bottom);

            comboBoxThreads.Anchor = (AnchorStyles.Right | AnchorStyles.Bottom);

            labelDID.Anchor = (AnchorStyles.Right | AnchorStyles.Bottom);

            comboBoxDID.Anchor = (AnchorStyles.Right | AnchorStyles.Bottom);

            groupBoxFilters.Anchor = (AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom);
            labelThreadFilter.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            comboBoxThreads.Anchor = labelThreadFilter.Anchor;
            labelDID.Anchor = labelThreadFilter.Anchor;
            comboBoxDID.Anchor = labelDID.Anchor;

            groupBoxLogLebel.Anchor = (AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom);
            checkBoxDebug.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            checkBoxInfo.Anchor = checkBoxDebug.Anchor;
            checkBoxWarning.Anchor = checkBoxDebug.Anchor;
            checkBoxError.Anchor = checkBoxDebug.Anchor;
            checkBoxCritical.Anchor = checkBoxDebug.Anchor;

        }
        /// <summary>
        /// Read the file and parse it
        /// </summary>
        /// <param name="file"></param>
        private void ReadFile(string file)
        {
            // Go faster stripe
            labelLoading.Left = dataGridViewLog.Left + ((dataGridViewLog.Width - labelLoading.Width) / 2);
            labelLoading.Top = dataGridViewLog.Top + ((dataGridViewLog.Height - labelLoading.Height) / 2);
            labelLoading.Visible = true;
            Application.DoEvents();

            string[] logData = FileStuff.ReadLog(file);
            LOG_DATA = Utils.ParseLogData(logData);
            LOG_BINDING.DataSource = LOG_DATA;

            dataGridViewLog.DataSource = LOG_BINDING;
            SizeColumns();

            // Ensure only relevant menu options are visible;
            checkBoxDebug.Enabled = Gl.LOG_TYPES.Contains("DEBUG");
            checkBoxDebug.Checked = true;

            checkBoxInfo.Enabled = Gl.LOG_TYPES.Contains("INFO");
            checkBoxInfo.Checked = true;

            checkBoxWarning.Enabled = Gl.LOG_TYPES.Contains("WARNING");
            checkBoxWarning.Checked = true;

            checkBoxError.Enabled = Gl.LOG_TYPES.Contains("ERROR");
            checkBoxError.Checked = true;

            checkBoxCritical.Enabled = Gl.LOG_TYPES.Contains("CRITICAL");
            checkBoxCritical.Checked = true;

            comboBoxThreads.Items.Clear();
            comboBoxThreads.Items.Add("None");

            foreach (string thread in Gl.THREADS)
            {
                comboBoxThreads.Items.Add(thread);
            }

            if (comboBoxThreads.Items.Count > 0)
            {
                comboBoxThreads.SelectedIndex = 0;
                comboBoxThreads.Enabled = true;
            }
            else { comboBoxThreads.Enabled=false; }

            comboBoxDID.Items.Clear();
            comboBoxDID.Items.Add("None");

            foreach (int did in Gl.DEVICES)
            {
                comboBoxDID.Items.Add(did.ToString());
            }

            if (comboBoxDID.Items.Count > 0)
            {
                comboBoxDID.SelectedIndex = 0;
                comboBoxDID.Enabled = true;
            }
            else { comboBoxDID.Enabled=false; }

            if (Gl.HOST != string.Empty) { this.Text += string.Format(" (Host: {0})", Gl.HOST); }
            buttonApplyFilter.Enabled = false;
            labelLoading.Visible = false;
            Application.DoEvents();
        }

        private void SizeColumns()
        {
            // Set some sensible column widths
            foreach (DataGridViewColumn ch in dataGridViewLog.Columns)
            {
                switch (ch.Name)
                {
                    case "idx":
                        ch.Width = Utils.FigureColumnSize(dataGridViewLog.Width, 5, Config.DG_LOG_C1_MAX);
                        break;
                    case "timestamp":
                        ch.Width = Utils.FigureColumnSize(dataGridViewLog.Width, 15, Config.DG_LOG_C2_MAX);
                        break;
                    case "type":
                        // ch.Width = Utils.FigureColumnSize(dataGridViewLog.Width, 5, Config.DG_LOG_C3_MAX);
                        ch.Visible = false;
                        break;
                    case "thread":
                        ch.Visible=false;
                        break;
                    case "did":
                        ch.Visible = false;
                        break;
                    case "data":
                        DataGridViewColumn c1 = dataGridViewLog.Columns[0];
                        DataGridViewColumn c2 = dataGridViewLog.Columns[1];
                        // DataGridViewColumn c3 = dataGridViewLog.Columns[2];
                        ch.Width = dataGridViewLog.Width - (c1.Width + c2.Width);
                        break;
                }
            }
        }
        private void FormLog_Load(object sender, EventArgs e)
        {
            SetControls();
        }

        private void dataGridViewLog_SizeChanged(object sender, EventArgs e)
        {
            SizeColumns();
        }

        private void dataGridViewLog_MouseUp(object sender, MouseEventArgs e)
        {
        }

        private void MenuItem_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Set the filter based on the menu items
        /// </summary>
        private void SetFilter()
        {
            this.Cursor = Cursors.WaitCursor;
            this.UseWaitCursor = true;
            // Go faster stripe
            labelLoading.Left = dataGridViewLog.Left + ((dataGridViewLog.Width - labelLoading.Width) / 2);
            labelLoading.Top = dataGridViewLog.Top + ((dataGridViewLog.Height - labelLoading.Height) / 2);
            labelLoading.Visible = true;
            Application.DoEvents();

            string filter = "type = 'DUMMY'";
            if (checkBoxDebug.Checked) { filter += " or type = 'DEBUG'"; }
            if (checkBoxInfo.Checked) { filter += " or type = 'INFO'"; }
            if (checkBoxInfo.Checked) { filter += " or type = 'WARNING'"; }
            if (checkBoxError.Checked) { filter += " or type = 'ERROR'"; }
            if (checkBoxCritical.Checked) { filter += " or type = 'CRITICAL'"; }

            filter = string.Format("1=1 and ({0})", filter);

            if (comboBoxThreads.Text != "None")
            {
                filter += string.Format(" and thread = '{0}'", comboBoxThreads.Text);
            }

            if (comboBoxDID.Text != "None" && comboBoxDID.Items.Count > 1)
            {
                filter += string.Format(" and did = {0}", comboBoxDID.Text);
            }

            LOG_BINDING.Filter = filter;
            dataGridViewLog.Refresh();

            this.Cursor = Cursors.Default;
            this.UseWaitCursor = false;
            labelLoading.Visible = false;
            Application.DoEvents();
        }

        private void dataGridViewLog_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {

        }

        private void dataGridViewLog_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            Color backColor = new Color();
            Color foreColor = new Color();
            DataGridViewRow row = dataGridViewLog.Rows[e.RowIndex];

            switch (row.Cells[2].Value) 
            {
                case "DEBUG":
                    backColor = Color.Blue;
                    foreColor = Color.Yellow;
                    break;
                case "INFO":
                    backColor = Color.Transparent;
                    foreColor = Color.Black;
                    break;
                case "WARNING":
                    backColor = Color.Yellow;
                    foreColor = Color.Black;
                    break;
                case "ERROR":
                    backColor = Color.Red;
                    foreColor = Color.Yellow;
                    break;
                case "CRITICAL":
                    backColor = Color.DarkRed;
                    foreColor = Color.Yellow;
                    break;
            }
            row.Cells[0].Style.BackColor = backColor;
            row.Cells[0].Style.ForeColor = foreColor;
        }

        private void buttonDone_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void comboBoxThreads_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetFilter();
        }

        private void comboBoxDID_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetFilter();
        }

        private void labelThreadFilter_Click(object sender, EventArgs e)
        {

        }

        private void comboBoxDID_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            buttonApplyFilter.Enabled = true;
        }

        private void comboBoxThreads_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            buttonApplyFilter.Enabled = true;
        }

        private void checkBoxDebug_CheckedChanged(object sender, EventArgs e)
        {
            buttonApplyFilter.Enabled = true;
        }

        private void checkBoxInfo_CheckedChanged(object sender, EventArgs e)
        {
            buttonApplyFilter.Enabled= true;
        }

        private void checkBoxWarning_CheckedChanged(object sender, EventArgs e)
        {
            buttonApplyFilter.Enabled = true;
        }

        private void checkBoxError_CheckedChanged(object sender, EventArgs e)
        {
            buttonApplyFilter.Enabled = true;
        }

        private void checkBoxCritical_CheckedChanged(object sender, EventArgs e)
        {
            buttonApplyFilter.Enabled = true;
        }

        private void buttonApplyFilter_Click(object sender, EventArgs e)
        {
            SetFilter();
            buttonApplyFilter.Enabled = false;
        }
    }

}
