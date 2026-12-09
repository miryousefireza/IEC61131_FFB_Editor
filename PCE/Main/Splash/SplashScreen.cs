using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using DevComponents.DotNetBar.Controls;
using Microsoft.Win32;
using Timer=System.Windows.Forms.Timer;

namespace DXS.PCE.Main.Splash
{
    /// <summary>
    /// 
    /// </summary>
    internal class SplashScreen : Form
    {
        // Threading
        private const string REGVALUE_PB_MILISECOND_INCREMENT = "Increment";
        private const string REGVALUE_PB_PERCENTS = "Percents";
        private const int TIMER_INTERVAL = 10;
        private static bool detectedShowForm = false;
        private static bool detectedShowSplashScreen = false;
        private static SplashScreen ms_frmSplash = null;
        private static Thread ms_oThread = null;

        // Status and progress bar
        private static string ms_sStatus;
        private string _StatusInfo = "";
        private IContainer components;
        private Label label2;
        private Label lblStatus;
        private Label lStatusInfo;
        private ArrayList m_alActualTimes = new ArrayList();
        private ArrayList m_alPreviousCompletionFraction;
        private bool m_bDTSet = false;
        private bool m_bFirstLaunch = false;
        private double m_dblCompletionFraction = 0;

        // Progress smoothing
        private double m_dblLastCompletionFraction = 0.0;
        private double m_dblOpacityDecrement = .01;
        private double m_dblOpacityIncrement = .05;
        private double m_dblPBIncrementPerTimerInterval = .015;

        // Self-calibration support
        private DateTime m_dtStart;
        private int m_iActualTicks = 0;
        private int m_iIndex = 1;
        private ProgressBarX progressBarX1;
        private Timer timer1;

        /// <summary>
        /// Constructor
        /// </summary>
        public SplashScreen()
        {
            InitializeComponent();
            Opacity = .00;
            timer1.Interval = TIMER_INTERVAL;
            timer1.Start();
//			this.ClientSize = this.BackgroundImage.Size;
        }

        public string StatusInfo
        {
            set
            {
                _StatusInfo = value;
                ChangeStatusText();
            }
            get { return _StatusInfo; }
        }

        public static SplashScreen SplashForm
        {
            get { return ms_frmSplash; }
        }

        public void ChangeStatusText()
        {
            try
            {
                if (InvokeRequired)
                {
                    Invoke(new MethodInvoker(ChangeStatusText));
                    return;
                }

                lStatusInfo.Text = _StatusInfo;
            }
            catch
            {
                //	do something here...
            }
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        // ************* Static Methods *************** //

        // A static method to create the thread and 
        // launch the SplashScreen.
        public static void ShowSplashScreen()
        {
            if (detectedShowSplashScreen == false)
            {
                // Make sure it's only launched once.
                if (ms_frmSplash != null)
                    return;
                ms_oThread = new Thread(ShowForm);
                ms_oThread.IsBackground = true;
                ms_oThread.SetApartmentState(ApartmentState.STA);
                ms_oThread.Start();
                detectedShowSplashScreen = true; // is cuased the method call for one time
            }
        }

        // A property returning the splash screen instance

        // A private entry point for the thread.
        private static void ShowForm()
        {
            try
            {
                if (detectedShowForm == false)
                {
                    ms_frmSplash = new SplashScreen();
                    Application.Run(ms_frmSplash);
                    detectedShowForm = true; // is cuased the method call for one time
                }
            }
            catch
            {
            }
        }

        // A static method to close the SplashScreen
        public static void CloseForm()
        {
            if (ms_frmSplash != null && ms_frmSplash.IsDisposed == false)
            {
                // Make it start going away.
                ms_frmSplash.m_dblOpacityIncrement = - ms_frmSplash.m_dblOpacityDecrement;
            }
            ms_oThread = null; // we don't need these any more.
            ms_frmSplash = null;
        }

        // A static method to set the status and update the reference.
        public static void SetStatus(string newStatus)
        {
            SetStatus(newStatus, true);
        }

        // A static method to set the status and optionally update the reference.
        // This is useful if you are in a section of code that has a variable
        // set of status string updates.  In that case, don't set the reference.
        public static void SetStatus(string newStatus, bool setReference)
        {
            ms_sStatus = newStatus;
            if (ms_frmSplash == null)
                return;
            if (setReference)
                ms_frmSplash.SetReferenceInternal();
        }

        // Static method called from the initializing application to 
        // give the splash screen reference points.  Not needed if
        // you are using a lot of status strings.
        public static void SetReferencePoint()
        {
            if (ms_frmSplash == null)
                return;
            ms_frmSplash.SetReferenceInternal();
        }

        // ************ Private methods ************

        // Internal method for setting reference points.
        private void SetReferenceInternal()
        {
            if (m_bDTSet == false)
            {
                m_bDTSet = true;
                m_dtStart = DateTime.Now;
                ReadIncrements();
            }
            double dblMilliseconds = ElapsedMilliSeconds();
            m_alActualTimes.Add(dblMilliseconds);
            m_dblLastCompletionFraction = m_dblCompletionFraction;
            if (m_alPreviousCompletionFraction != null && m_iIndex < m_alPreviousCompletionFraction.Count)
                m_dblCompletionFraction = (double) m_alPreviousCompletionFraction[m_iIndex++];
            else
                m_dblCompletionFraction = (m_iIndex > 0) ? 1 : 0;
        }

        // Utility function to return elapsed Milliseconds since the 
        // SplashScreen was launched.
        private double ElapsedMilliSeconds()
        {
            TimeSpan ts = DateTime.Now - m_dtStart;
            return ts.TotalMilliseconds;
        }

        // Function to read the checkpoint intervals from the previous invocation of the
        // splashscreen from the registry.
        private void ReadIncrements()
        {
            string sPBIncrementPerTimerInterval =
                RegistryAccess.GetStringRegistryValue(REGVALUE_PB_MILISECOND_INCREMENT, "0.0015");
            double dblResult;

            if (
                Double.TryParse(sPBIncrementPerTimerInterval, NumberStyles.Float, NumberFormatInfo.InvariantInfo,
                                out dblResult))
                m_dblPBIncrementPerTimerInterval = dblResult;
            else
                m_dblPBIncrementPerTimerInterval = .0015;

            string sPBPreviousPctComplete = RegistryAccess.GetStringRegistryValue(REGVALUE_PB_PERCENTS, "");

            if (sPBPreviousPctComplete != "")
            {
                string[] aTimes = sPBPreviousPctComplete.Split(null);
                m_alPreviousCompletionFraction = new ArrayList();

                for (int i = 0; i < aTimes.Length; i++)
                {
                    double dblVal;
                    if (Double.TryParse(aTimes[i], NumberStyles.Float, NumberFormatInfo.InvariantInfo, out dblVal))
                        m_alPreviousCompletionFraction.Add(dblVal);
                    else
                        m_alPreviousCompletionFraction.Add(1.0);
                }
            }
            else
            {
                m_bFirstLaunch = true;
//				lblTimeRemaining.Text = "";
            }
        }

        // Method to store the intervals (in percent complete) from the current invocation of
        // the splash screen to the registry.
        private void StoreIncrements()
        {
            string sPercent = "";
            double dblElapsedMilliseconds = ElapsedMilliSeconds();
            for (int i = 0; i < m_alActualTimes.Count; i++)
                sPercent +=
                    ((double) m_alActualTimes[i]/dblElapsedMilliseconds).ToString("0.####",
                                                                                  NumberFormatInfo.InvariantInfo) + " ";

            RegistryAccess.SetStringRegistryValue(REGVALUE_PB_PERCENTS, sPercent);

            m_dblPBIncrementPerTimerInterval = 1.0/m_iActualTicks;
            RegistryAccess.SetStringRegistryValue(REGVALUE_PB_MILISECOND_INCREMENT,
                                                  m_dblPBIncrementPerTimerInterval.ToString("#.000000",
                                                                                            NumberFormatInfo.
                                                                                                InvariantInfo));
        }

        //********* Event Handlers ************

        // Tick Event handler for the Timer control.  Handle fade in and fade out.  Also
        // handle the smoothed progress bar.
        private void timer1_Tick(object sender, EventArgs e)
        {
            lblStatus.Text = ms_sStatus;

            if (m_dblOpacityIncrement > 0)
            {
                m_iActualTicks++;
                if (Opacity < 1)
                    Opacity += m_dblOpacityIncrement;
            }
            else
            {
                if (Opacity > 0)
                    Opacity += m_dblOpacityIncrement;
                else
                {
                    StoreIncrements();
                    Close();
                    System.Diagnostics.Debug.WriteLine("Called this.Close()");
                }
            }
            if (m_bFirstLaunch == false && m_dblLastCompletionFraction < m_dblCompletionFraction)
            {
                m_dblLastCompletionFraction += m_dblPBIncrementPerTimerInterval;
                progressBarX1.Value = (int) (m_dblLastCompletionFraction*100);
            }
        }

        // Paint the portion of the panel invalidated during the tick event.

        // Close the form if they double click on it.
        private void SplashScreen_DoubleClick(object sender, EventArgs e)
        {
            CloseForm();
        }

        private void lStatusInfo_Click(object sender, EventArgs e)
        {
        }

        public static void ActivateSplash()
        {
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SplashScreen));
            this.lblStatus = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.lStatusInfo = new System.Windows.Forms.Label();
            this.progressBarX1 = new DevComponents.DotNetBar.Controls.ProgressBarX();
            this.SuspendLayout();
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.Transparent;
            this.lblStatus.Location = new System.Drawing.Point(11, 210);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(271, 13);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.lblStatus.DoubleClick += new System.EventHandler(this.SplashScreen_DoubleClick);
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // label2
            // 
            this.label2.Location = new System.Drawing.Point(229, 297);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(48, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Status:";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.label2.Visible = false;
            // 
            // lStatusInfo
            // 
            this.lStatusInfo.Location = new System.Drawing.Point(234, 268);
            this.lStatusInfo.Name = "lStatusInfo";
            this.lStatusInfo.Size = new System.Drawing.Size(240, 16);
            this.lStatusInfo.TabIndex = 3;
            this.lStatusInfo.Visible = false;
            this.lStatusInfo.Click += new System.EventHandler(this.lStatusInfo_Click);
            // 
            // progressBarX1
            // 
            this.progressBarX1.AccessibleRole = System.Windows.Forms.AccessibleRole.ProgressBar;
            // 
            // 
            // 
            this.progressBarX1.BackgroundStyle.BorderBottom = DevComponents.DotNetBar.eStyleBorderType.DashDotDot;
            this.progressBarX1.BackgroundStyle.BorderLeft = DevComponents.DotNetBar.eStyleBorderType.DashDotDot;
            this.progressBarX1.BackgroundStyle.BorderRight = DevComponents.DotNetBar.eStyleBorderType.DashDotDot;
            this.progressBarX1.BackgroundStyle.BorderTop = DevComponents.DotNetBar.eStyleBorderType.DashDotDot;
            this.progressBarX1.ChunkColor = System.Drawing.Color.White;
            this.progressBarX1.ChunkColor2 = System.Drawing.Color.White;
            this.progressBarX1.Location = new System.Drawing.Point(12, 119);
            this.progressBarX1.Name = "progressBarX1";
            this.progressBarX1.Size = new System.Drawing.Size(269, 26);
            this.progressBarX1.TabIndex = 21;
            this.progressBarX1.Text = "progressBarX1";
            // 
            // SplashScreen
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.BackColor = System.Drawing.Color.SpringGreen;
            this.BackgroundImage = global::DXS.PCE.Properties.Resources.DXSPCELogo;
            this.ClientSize = new System.Drawing.Size(576, 473);
            this.Controls.Add(this.progressBarX1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lStatusInfo);
            this.Controls.Add(this.lblStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "SplashScreen";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Farineh EWS Version 3.0.1";
            this.DoubleClick += new System.EventHandler(this.SplashScreen_DoubleClick);
            this.ResumeLayout(false);

        }

        #endregion
    }

    /// <summary>
    /// A class for managing registry access.
    /// </summary>
    public class RegistryAccess
    {
        private const string APPLICATION_NAME = "MyApplication";
        private const string COMPANY_NAME = "MyCompany";
        private const string SOFTWARE_KEY = "Software";

        // Method for retrieving a Registry Value.
        public static string GetStringRegistryValue(string key, string defaultValue)
        {
            RegistryKey rkCompany;
            RegistryKey rkApplication;

            rkCompany = Registry.CurrentUser.OpenSubKey(SOFTWARE_KEY, false).OpenSubKey(COMPANY_NAME, false);
            if (rkCompany != null)
            {
                rkApplication = rkCompany.OpenSubKey(APPLICATION_NAME, true);
                if (rkApplication != null)
                {
                    foreach (string sKey in rkApplication.GetValueNames())
                    {
                        if (sKey == key)
                        {
                            return (string) rkApplication.GetValue(sKey);
                        }
                    }
                }
            }
            return defaultValue;
        }

        // Method for storing a Registry Value.
        public static void SetStringRegistryValue(string key, string stringValue)
        {
            RegistryKey rkSoftware;
            RegistryKey rkCompany;
            RegistryKey rkApplication;

            rkSoftware = Registry.CurrentUser.OpenSubKey(SOFTWARE_KEY, true);
            rkCompany = rkSoftware.CreateSubKey(COMPANY_NAME);
            if (rkCompany != null)
            {
                rkApplication = rkCompany.CreateSubKey(APPLICATION_NAME);
                if (rkApplication != null)
                {
                    rkApplication.SetValue(key, stringValue);
                }
            }
        }
    }
}