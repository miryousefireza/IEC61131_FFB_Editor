namespace DXS.PCE.ControlLibrary.CommonForms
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
            this.components = new System.ComponentModel.Container();
            this.beautifulTableView1 = new DXS.PCE.TableReport.BeautifulTableView(this.components);
            this.gridEX1 = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.gridEX1)).BeginInit();
            this.SuspendLayout();
            // 
            // beautifulTableView1
            // 
            this.beautifulTableView1.CollapsellGroups = false;
            this.beautifulTableView1.Location = new System.Drawing.Point(-11, -3);
            this.beautifulTableView1.Name = "beautifulTableView1";
            this.beautifulTableView1.Size = new System.Drawing.Size(840, 552);
            this.beautifulTableView1.TabIndex = 0;
            this.beautifulTableView1.UpdateAllRows = false;
            // 
            // gridEX1
            // 
            this.gridEX1.Location = new System.Drawing.Point(72, 113);
            this.gridEX1.Name = "gridEX1";
            this.gridEX1.Size = new System.Drawing.Size(400, 376);
            this.gridEX1.TabIndex = 1;
            this.gridEX1.ReadOnly = true;
            this.gridEX1.AllowUserToAddRows = false;
            this.gridEX1.AllowUserToDeleteRows = false;
            this.gridEX1.AutoGenerateColumns = true;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(284, 262);
            this.Controls.Add(this.gridEX1);
            this.Controls.Add(this.beautifulTableView1);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.gridEX1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private TableReport.BeautifulTableView beautifulTableView1;
        private System.Windows.Forms.DataGridView gridEX1;
    }
}