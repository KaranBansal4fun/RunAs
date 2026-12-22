
namespace RunAs
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.Combo_ToolName = new System.Windows.Forms.ComboBox();
            this.button_Run_Tool = new System.Windows.Forms.Button();
            this.Combo_ProgramName = new System.Windows.Forms.ComboBox();
            this.button_Run_Program = new System.Windows.Forms.Button();
            this.Combo_batName = new System.Windows.Forms.ComboBox();
            this.button_Run_Bat = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Combo_ToolName
            // 
            this.Combo_ToolName.FormattingEnabled = true;
            this.Combo_ToolName.Location = new System.Drawing.Point(105, 26);
            this.Combo_ToolName.Name = "Combo_ToolName";
            this.Combo_ToolName.Size = new System.Drawing.Size(181, 21);
            this.Combo_ToolName.TabIndex = 0;
            // 
            // button_Run_Tool
            // 
            this.button_Run_Tool.Location = new System.Drawing.Point(321, 26);
            this.button_Run_Tool.Name = "button_Run_Tool";
            this.button_Run_Tool.Size = new System.Drawing.Size(75, 23);
            this.button_Run_Tool.TabIndex = 1;
            this.button_Run_Tool.Text = "RUN";
            this.button_Run_Tool.UseVisualStyleBackColor = true;
            this.button_Run_Tool.Click += new System.EventHandler(this.button_Run_Click);
            // 
            // Combo_ProgramName
            // 
            this.Combo_ProgramName.FormattingEnabled = true;
            this.Combo_ProgramName.Location = new System.Drawing.Point(105, 73);
            this.Combo_ProgramName.Name = "Combo_ProgramName";
            this.Combo_ProgramName.Size = new System.Drawing.Size(181, 21);
            this.Combo_ProgramName.TabIndex = 2;
            // 
            // button_Run_Program
            // 
            this.button_Run_Program.Location = new System.Drawing.Point(321, 72);
            this.button_Run_Program.Name = "button_Run_Program";
            this.button_Run_Program.Size = new System.Drawing.Size(75, 23);
            this.button_Run_Program.TabIndex = 3;
            this.button_Run_Program.Text = "RUN";
            this.button_Run_Program.UseVisualStyleBackColor = true;
            this.button_Run_Program.Click += new System.EventHandler(this.button_Run_Program_Click);
            // 
            // Combo_batName
            // 
            this.Combo_batName.FormattingEnabled = true;
            this.Combo_batName.Location = new System.Drawing.Point(105, 120);
            this.Combo_batName.Name = "Combo_batName";
            this.Combo_batName.Size = new System.Drawing.Size(181, 21);
            this.Combo_batName.TabIndex = 4;
            // 
            // button_Run_Bat
            // 
            this.button_Run_Bat.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button_Run_Bat.Location = new System.Drawing.Point(321, 118);
            this.button_Run_Bat.Name = "button_Run_Bat";
            this.button_Run_Bat.Size = new System.Drawing.Size(75, 23);
            this.button_Run_Bat.TabIndex = 5;
            this.button_Run_Bat.Text = "RUN";
            this.button_Run_Bat.UseVisualStyleBackColor = true;
            this.button_Run_Bat.Click += new System.EventHandler(this.button_Run_Bat_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(44, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(33, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Tools";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(44, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(51, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Programs";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(44, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(44, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Bat files";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(430, 168);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button_Run_Bat);
            this.Controls.Add(this.Combo_batName);
            this.Controls.Add(this.button_Run_Program);
            this.Controls.Add(this.Combo_ProgramName);
            this.Controls.Add(this.button_Run_Tool);
            this.Controls.Add(this.Combo_ToolName);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Form1";
            this.Opacity = 0.9D;
            this.Text = "RunAs";
            this.TopMost = true;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox Combo_ToolName;
        private System.Windows.Forms.Button button_Run_Tool;
        private System.Windows.Forms.ComboBox Combo_ProgramName;
        private System.Windows.Forms.Button button_Run_Program;
        private System.Windows.Forms.ComboBox Combo_batName;
        private System.Windows.Forms.Button button_Run_Bat;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}

