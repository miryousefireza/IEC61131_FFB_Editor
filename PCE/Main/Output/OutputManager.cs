using System;
using System.Collections;
using System.Drawing;
using System.Windows.Forms;
using DXS.PCE.Main.Migrate;
#if TestScript
using DXS.PCE.UndoRedo.ScriptEditor;
#endif
namespace DXS.PCE.Main.Output
{
    public class MainOutputManager
    {
        protected MainFormNew MainPage { get; set; }
        protected ImageList ToolBarImages { get; set; }
        private static bool writeToOutPutPaused;
        private static bool scrollLock;

        private static MainOutputManager instance;
        public static MainOutputManager Instance
        {
            get
            {
                if (instance == null)
                    instance = new MainOutputManager(MainFormNew.Instance, MainManager.Output,MainManager.Instance.ToolBarImages);
                return instance;
            }
        }
        public MainOutputManager(MainFormNew mainPage, RichTextBox mainOutput, ImageList ToolBarImages)
        {
            MainPage = mainPage;
            output = mainOutput;
            scrollLock = false;
            this.ToolBarImages = ToolBarImages;
            if (mainOutput != null)
            {
                try
                {
                    mainOutput.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Regular,
                                                             System.Drawing.GraphicsUnit.Point, ((byte)(178)));
                }
                catch (System.Exception e)
                {

                    System.Console.WriteLine(e.Message);
                }
                AutoClearLength = 100000;

            }
            
            
        }

        private RichTextBox output;

        public RichTextBox Output
        {
            get
            {
                if (output == null)
                    output = MainManager.Output;
                return output;
            }
        }
        private void clearItem_Click(object sender, EventArgs e)
        {
            output.Clear();
#if TestScript
            EditorScriptManager.Instance.AddScriptObject(new ProjectLevelScriptObject(ProjectLevelActionType.ClearOutput));
#endif
        }

        public long AutoClearLength { get; set; }

        public void ClearByCheckLength()
        {
            if (AutoClearLength > 0 && output.Text.Length > AutoClearLength)
                output.Clear();
        }

        public void ClearOutputPanel()
        {
            output.Clear();
            
        }

        private void outputCopyItem_Click(object sender, EventArgs e)
        {
            if (output.SelectionLength != 0)
                output.Copy();
            else
            {
                output.SelectAll();
                output.Copy();
                output.DeselectAll();
                output.SelectionStart = output.Text.Length;
            }
        }

        public void DoOutputClick(object sender, EventArgs e)
        {
            writeToOutPutPaused = !writeToOutPutPaused;
            UpdateOutputContextMenu();
        }

        internal void UpdateOutputContextMenu()
        {
            Output.ContextMenuStrip = new ContextMenuStrip();
            Output.ContextMenuStrip.Items.Add("Clear", null, clearItem_Click);
            Output.ContextMenuStrip.Items.Add("Copy", null, outputCopyItem_Click);
            string PauseResumeText = writeToOutPutPaused ? "Resume" : "Pause";
            Output.ContextMenuStrip.Items.Add(PauseResumeText, null, outputPause_ResumeItem_Click);
            
            var autoScroll = new ToolStripMenuItem("Scroll Lock");
            autoScroll.CheckOnClick = true;
            autoScroll.Checked = scrollLock;
            autoScroll.Click += ScrollLock_Click;
            Output.ContextMenuStrip.Items.Add(autoScroll);
        }

        private void ScrollLock_Click(object sender, EventArgs e)
        {
            scrollLock = !scrollLock;
            UpdateOutputContextMenu();
        }

        private static void outputPause_ResumeItem_Click(object sender, EventArgs e)
        {
            Instance.DoOutputClick(sender, e);
        }
        public void WriteTextToOutput(string s)
        {
            WriteTextToOutput(s,Color.Blue);
        }

        public void WriteTextToOutputWithColor(string s, Color textColor)
        {
            WriteTextToOutput(s, textColor);
        }

        public void WriteTextToOutput(string s, Color textColor)
        {
            if (Output == null || writeToOutPutPaused || Output.IsDisposed)
                return;
            ClearByCheckLength();
            //if (Output.ForeColor != textColor)
            //    Output.ForeColor = textColor;
            var startNum = output.TextLength;
            output.AppendText(s + Environment.NewLine);
            output.Show();
            output.Select(startNum, s.Length + 1);
            output.SelectionColor = textColor;
            if (!scrollLock)
            {
                output.SelectionStart = output.Text.Length;
          //      output.ScrollToCaret();
            }            
        }

        public static void AppendText(string s)
        {
            Instance.Output.AppendText(s);
        }
    }
}
