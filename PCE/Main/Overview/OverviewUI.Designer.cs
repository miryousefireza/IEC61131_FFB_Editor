using Northwoods.Go;

namespace DXS.PCE.Main.Overview
{
    partial class OverviewUI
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.goOverview1 = new Northwoods.Go.GoOverview();
            this.SuspendLayout();
            // 
            // goOverview1
            // 
            this.goOverview1.AllowCopy = false;
            this.goOverview1.AllowDelete = false;
            this.goOverview1.AllowDragOut = false;
            this.goOverview1.AllowDrop = false;
            this.goOverview1.AllowEdit = false;
            this.goOverview1.AllowInsert = false;
            this.goOverview1.AllowLink = false;
            this.goOverview1.ArrowMoveLarge = 10F;
            this.goOverview1.ArrowMoveSmall = 1F;
            this.goOverview1.BackColor = System.Drawing.Color.White;
            this.goOverview1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.goOverview1.DocScale = 0.125F;
            this.goOverview1.DragsRealtime = true;
            this.goOverview1.Location = new System.Drawing.Point(0, 0);
            this.goOverview1.Name = "goOverview1";
            this.goOverview1.ShowsNegativeCoordinates = false;
            this.goOverview1.Size = new System.Drawing.Size(276, 241);
            this.goOverview1.TabIndex = 0;
            this.goOverview1.Text = "goOverview1";
            // 
            // OverviewUI
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.Controls.Add(this.goOverview1);
            this.Name = "OverviewUI";
            this.Size = new System.Drawing.Size(276, 241);
            this.ResumeLayout(false);

        }

        #endregion

        private Northwoods.Go.GoOverview goOverview1;
    
        public GoOverview GoOverview
        {
            get { return goOverview1; }
        }
    }
}
