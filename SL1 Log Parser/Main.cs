using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SL1_Log_Parser
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Load the form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Main_Load(object sender, EventArgs e)
        {
            this.Cursor = Cursors.WaitCursor;
            Application.DoEvents();

            GetSavedSettings();
            buttonAnalyze.Enabled = false;

            this.Cursor= Cursors.Default;
            Application.DoEvents();
        }

        /// <summary>
        /// Read the form positional information if it exists
        /// </summary>
        private void GetSavedSettings()
        {
            Config.FORM_MAIN frm = Reg.GetFormMainSavedSettings(out string error);

            if (error != string.Empty || frm.top == Config.UNSET || frm.height == Config.UNSET || frm.left == Config.UNSET || frm.width == Config.UNSET)
            {
                if (error != string.Empty)
                {
                    MessageBox.Show(error, "Failed to read saved settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Ensure we centre
                frm.centre = true;
            }

            // Form title
            this.Text = frm.name;

            if (frm.centre)
            {
                this.CenterToScreen();
            }
            else
            {
                this.Top = frm.top;
                this.Left = frm.left;
                this.Height = frm.height;
                this.Width = frm.width;
            }
        }

        /// <summary>
        /// When the form shuts down
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Main_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Save Settings
            Config.FORM_MAIN frm = new Config.FORM_MAIN();
            frm.top = this.Top;
            frm.height = this.Height;
            frm.left = this.Left;
            frm.width = this.Width;

            if (!Reg.SaveFormMainSettings(frm, out string error))
            {
                MessageBox.Show(error, "Unable to save form settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        /// <summary>
        /// Open a log file
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonFile_Click(object sender, EventArgs e)
        {
            openFileDialog.FileName = "";
            openFileDialog.ShowDialog();

            if (openFileDialog.FileName.Length > 0)
            {
                textBoxFile.Text = openFileDialog.FileName;
                long size = FileStuff.GetFileSize(openFileDialog.FileName, out string error);
                if (size > 0) { textBoxSize.Text = Utils.BytesToString(size); }
            }   
        }

        /// <summary>
        /// Close the form
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void buttonDone_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Enable/Disable the analyze button depending on whether a file was "opened"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void textBoxFile_TextChanged(object sender, EventArgs e)
        {
            buttonAnalyze.Enabled = textBoxFile.Text.Length > 0;
        }

        private void buttonAnalyze_Click(object sender, EventArgs e)
        {
            Form frm = new FormLog();
            frm.Tag = textBoxFile.Text;

            this.UseWaitCursor = true;
            this.Cursor = Cursors.WaitCursor;
            Application.DoEvents();

            frm.ShowDialog();

            this.UseWaitCursor=false;
            this.Cursor= Cursors.Default;
            Application.DoEvents();
        }
    }
}
