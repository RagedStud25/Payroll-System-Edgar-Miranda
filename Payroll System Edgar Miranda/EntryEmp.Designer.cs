namespace Payroll_System_Edgar_Miranda
{
    partial class EntryEmp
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
            this.cmbEmployeename = new System.Windows.Forms.ComboBox();
            this.entrydataGrid = new System.Windows.Forms.DataGridView();
            this.btnTimeinAM = new FontAwesome.Sharp.IconButton();
            this.btnTimeoutAM = new FontAwesome.Sharp.IconButton();
            this.btnTimeinPM = new FontAwesome.Sharp.IconButton();
            this.btnTimeoutPM = new FontAwesome.Sharp.IconButton();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.entrydataGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbEmployeename
            // 
            this.cmbEmployeename.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbEmployeename.FormattingEnabled = true;
            this.cmbEmployeename.Location = new System.Drawing.Point(44, 56);
            this.cmbEmployeename.Name = "cmbEmployeename";
            this.cmbEmployeename.Size = new System.Drawing.Size(182, 28);
            this.cmbEmployeename.TabIndex = 0;
            // 
            // entrydataGrid
            // 
            this.entrydataGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.entrydataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.entrydataGrid.Location = new System.Drawing.Point(44, 116);
            this.entrydataGrid.Name = "entrydataGrid";
            this.entrydataGrid.Size = new System.Drawing.Size(713, 175);
            this.entrydataGrid.TabIndex = 1;
            // 
            // btnTimeinAM
            // 
            this.btnTimeinAM.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnTimeinAM.IconColor = System.Drawing.Color.Black;
            this.btnTimeinAM.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnTimeinAM.Location = new System.Drawing.Point(44, 297);
            this.btnTimeinAM.Name = "btnTimeinAM";
            this.btnTimeinAM.Size = new System.Drawing.Size(167, 48);
            this.btnTimeinAM.TabIndex = 2;
            this.btnTimeinAM.Text = "TIME IN AM";
            this.btnTimeinAM.UseVisualStyleBackColor = true;
            this.btnTimeinAM.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // btnTimeoutAM
            // 
            this.btnTimeoutAM.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnTimeoutAM.IconColor = System.Drawing.Color.Black;
            this.btnTimeoutAM.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnTimeoutAM.Location = new System.Drawing.Point(217, 297);
            this.btnTimeoutAM.Name = "btnTimeoutAM";
            this.btnTimeoutAM.Size = new System.Drawing.Size(167, 48);
            this.btnTimeoutAM.TabIndex = 3;
            this.btnTimeoutAM.Text = "TIME OUT AM";
            this.btnTimeoutAM.UseVisualStyleBackColor = true;
            this.btnTimeoutAM.Click += new System.EventHandler(this.btnTimeoutAM_Click);
            // 
            // btnTimeinPM
            // 
            this.btnTimeinPM.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnTimeinPM.IconColor = System.Drawing.Color.Black;
            this.btnTimeinPM.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnTimeinPM.Location = new System.Drawing.Point(417, 297);
            this.btnTimeinPM.Name = "btnTimeinPM";
            this.btnTimeinPM.Size = new System.Drawing.Size(167, 48);
            this.btnTimeinPM.TabIndex = 4;
            this.btnTimeinPM.Text = "TIME IN PM";
            this.btnTimeinPM.UseVisualStyleBackColor = true;
            this.btnTimeinPM.Click += new System.EventHandler(this.btnTimeinPM_Click);
            // 
            // btnTimeoutPM
            // 
            this.btnTimeoutPM.IconChar = FontAwesome.Sharp.IconChar.None;
            this.btnTimeoutPM.IconColor = System.Drawing.Color.Black;
            this.btnTimeoutPM.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnTimeoutPM.Location = new System.Drawing.Point(590, 297);
            this.btnTimeoutPM.Name = "btnTimeoutPM";
            this.btnTimeoutPM.Size = new System.Drawing.Size(167, 48);
            this.btnTimeoutPM.TabIndex = 5;
            this.btnTimeoutPM.Text = "TIME OUT PM";
            this.btnTimeoutPM.UseVisualStyleBackColor = true;
            this.btnTimeoutPM.Click += new System.EventHandler(this.btnTimeoutPM_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(43, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(168, 20);
            this.label1.TabIndex = 6;
            this.label1.Text = "Enter employee name:";
            // 
            // EntryEmp
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnTimeoutPM);
            this.Controls.Add(this.btnTimeinPM);
            this.Controls.Add(this.btnTimeoutAM);
            this.Controls.Add(this.btnTimeinAM);
            this.Controls.Add(this.entrydataGrid);
            this.Controls.Add(this.cmbEmployeename);
            this.Name = "EntryEmp";
            this.Text = "EntryEmp";
            this.Load += new System.EventHandler(this.onStartup);
            ((System.ComponentModel.ISupportInitialize)(this.entrydataGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbEmployeename;
        private System.Windows.Forms.DataGridView entrydataGrid;
        private FontAwesome.Sharp.IconButton btnTimeinAM;
        private FontAwesome.Sharp.IconButton btnTimeoutAM;
        private FontAwesome.Sharp.IconButton btnTimeinPM;
        private FontAwesome.Sharp.IconButton btnTimeoutPM;
        private System.Windows.Forms.Label label1;
    }
}