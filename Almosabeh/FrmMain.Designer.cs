namespace Almosabeh
{
    partial class FrmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.label1 = new System.Windows.Forms.Label();
            this.BtnClose = new System.Windows.Forms.Button();
            this.TTasbeehTimer = new System.Windows.Forms.Timer(this.components);
            this.NiTasbeehNotification = new System.Windows.Forms.NotifyIcon(this.components);
            this.NudReminderIntervel = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.NiTrayIcon = new System.Windows.Forms.NotifyIcon(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.NudReminderIntervel)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(66, 22);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label1.Size = new System.Drawing.Size(245, 54);
            this.label1.TabIndex = 0;
            this.label1.Text = "برنامج المسبّح";
            // 
            // BtnClose
            // 
            this.BtnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.BtnClose.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.BtnClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.BtnClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.BtnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnClose.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnClose.ForeColor = System.Drawing.Color.Black;
            this.BtnClose.Location = new System.Drawing.Point(111, 203);
            this.BtnClose.Name = "BtnClose";
            this.BtnClose.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.BtnClose.Size = new System.Drawing.Size(154, 54);
            this.BtnClose.TabIndex = 1;
            this.BtnClose.Text = "إغلاق التطبيق";
            this.BtnClose.UseVisualStyleBackColor = false;
            this.BtnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // TTasbeehTimer
            // 
            this.TTasbeehTimer.Enabled = true;
            this.TTasbeehTimer.Interval = 60000;
            this.TTasbeehTimer.Tick += new System.EventHandler(this.TTasbeehTimer_Tick);
            // 
            // NiTasbeehNotification
            // 
            this.NiTasbeehNotification.BalloonTipTitle = "تذكير";
            this.NiTasbeehNotification.Icon = ((System.Drawing.Icon)(resources.GetObject("NiTasbeehNotification.Icon")));
            this.NiTasbeehNotification.BalloonTipClicked += new System.EventHandler(this.ShowApp);
            this.NiTasbeehNotification.BalloonTipClosed += new System.EventHandler(this.NiTasbeehNotification_BalloonTipClosed);
            // 
            // NudReminderIntervel
            // 
            this.NudReminderIntervel.BackColor = System.Drawing.Color.White;
            this.NudReminderIntervel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.NudReminderIntervel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.NudReminderIntervel.ForeColor = System.Drawing.Color.Black;
            this.NudReminderIntervel.Location = new System.Drawing.Point(199, 117);
            this.NudReminderIntervel.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.NudReminderIntervel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NudReminderIntervel.Name = "NudReminderIntervel";
            this.NudReminderIntervel.Size = new System.Drawing.Size(93, 39);
            this.NudReminderIntervel.TabIndex = 0;
            this.NudReminderIntervel.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.NudReminderIntervel.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.NudReminderIntervel.ValueChanged += new System.EventHandler(this.NudReminderIntervel_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(20, 122);
            this.label2.Name = "label2";
            this.label2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label2.Size = new System.Drawing.Size(173, 28);
            this.label2.TabIndex = 2;
            this.label2.Text = "المدة بين التنبيهات:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(298, 122);
            this.label3.Name = "label3";
            this.label3.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.label3.Size = new System.Drawing.Size(59, 28);
            this.label3.TabIndex = 3;
            this.label3.Text = "دقيقة";
            // 
            // NiTrayIcon
            // 
            this.NiTrayIcon.Icon = ((System.Drawing.Icon)(resources.GetObject("NiTrayIcon.Icon")));
            this.NiTrayIcon.Text = "برنامج المسبّح";
            this.NiTrayIcon.Visible = true;
            this.NiTrayIcon.Click += new System.EventHandler(this.ShowApp);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(376, 268);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.NudReminderIntervel);
            this.Controls.Add(this.BtnClose);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmMain";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "المسبّح";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmMain_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FrmMain_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.NudReminderIntervel)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button BtnClose;
        private System.Windows.Forms.Timer TTasbeehTimer;
        private System.Windows.Forms.NotifyIcon NiTasbeehNotification;
        private System.Windows.Forms.NumericUpDown NudReminderIntervel;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NotifyIcon NiTrayIcon;
    }
}

