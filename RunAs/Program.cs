using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace RunAs
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
            DisplayIcon();
        }

        static void DisplayIcon()
        {
            // Create a NotifyIcon instance
            NotifyIcon notifyIcon = new NotifyIcon
            {
                Icon = SystemIcons.Information, // Use a default system icon
                Text = "RunAs",        // Tooltip text
                Visible = true                  // Make the icon visible
            };
            notifyIcon.DoubleClick += NotifyIcon_DoubleClick;



            // Create a context menu for the icon
            ContextMenuStrip contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("RunAs", null, (sender, e) =>
            {
                Form1 newForm = new Form1();
                newForm.Show(); // Opens the form in a non-blocking way
            });
            contextMenu.Items.Add("Exit", null, (sender, e) =>
            {
                Application.Exit(); // Exit the application
            });

            // Assign the context menu to the NotifyIcon
            notifyIcon.ContextMenuStrip = contextMenu;

            // Run a message loop to keep the application alive
            Application.Run();

            // Cleanup when the application exits
            notifyIcon.Dispose();
        }

        static void NotifyIcon_DoubleClick(object sender, EventArgs e)
        {
            Form1 newForm = new Form1();
            newForm.Show(); // Opens the form in a non-blocking way
        }
    }
}
