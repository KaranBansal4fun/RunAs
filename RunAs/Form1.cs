using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace RunAs
{
    public partial class Form1 : Form
    {
        string BatdirectoryPath = @"D:\Everything\RunAs\BAT";
        public Form1()
        {
            InitializeComponent();
            InitializeComboBox();
        }
        private void InitializeComboBox()
        {
            // Add items to the ComboBox
            Combo_ToolName.Items.Add("Task Manager");
            Combo_ToolName.Items.Add("Command Prompt");
            Combo_ToolName.Items.Add("Powershell");
            Combo_ToolName.Items.Add("Registry");

            Combo_ProgramName.Items.Add("Menv");
            Combo_ProgramName.Items.Add("Matlab_2020b");


            
            if (Directory.Exists(BatdirectoryPath))
            {
                string[] batFiles = Directory.GetFiles(BatdirectoryPath, "*.bat", SearchOption.AllDirectories);

                if (batFiles.Length > 0)
                {
                    foreach (string file in batFiles)
                    {
                        Combo_batName.Items.Add(Path.GetFileName(file));
                    }
                }
            }



                // Set default selection
            Combo_ToolName.SelectedIndex = 0;
            Combo_ProgramName.SelectedIndex = 0;
            Combo_batName.SelectedIndex = 0;
        }
        private void button_Run_Click(object sender, EventArgs e)
        {
            string selectedProcess = Combo_ToolName.SelectedItem.ToString();
            try
            {
                switch (selectedProcess)
                {
                    case "Task Manager":
                        Process.Start("taskmgr");
                        break;
                   
                    case "Command Prompt":
                        Process.Start("cmd");
                        break;
                    case "Powershell":
                        Process.Start("powershell");
                        break;
                
                    case "Registry":
                        Process.Start("regedit");
                        break;
                    default:
                        MessageBox.Show("Unknown process selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start process: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button_Run_Program_Click(object sender, EventArgs e)
        {
            string selectedProcess = Combo_ProgramName.SelectedItem.ToString();
            try
            {
                switch (selectedProcess)
                {
                    case "Menv":
                        Process.Start(@"C:\Program Files\FEV\MORPHEE\Bin\MEnv.exe");
                        break;
                   
                    case "Matlab_2020b":
                        Process.Start(@"C:\Program Files\MATLAB\R2020b\bin\matlab.exe");
                        break;
                    
                    default:
                        MessageBox.Show("Unknown process selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to start process: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button_Run_Bat_Click(object sender, EventArgs e)
        {
            
            string selectedBat = BatdirectoryPath +@"\"+ Combo_batName.SelectedItem.ToString();
            Process.Start(selectedBat);
        }
    }
}
