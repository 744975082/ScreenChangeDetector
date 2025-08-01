namespace ScreenChangeDetector
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.btnSelectArea = new System.Windows.Forms.Button();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnToggleRegion = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblRegion = new System.Windows.Forms.Label();
            this.timerCheck = new System.Windows.Forms.Timer(this.components);
            this.pbPreview = new System.Windows.Forms.PictureBox();
            this.pbCurrent = new System.Windows.Forms.PictureBox();
            this.lblReference = new System.Windows.Forms.Label();
            this.lblCurrent = new System.Windows.Forms.Label();
            this.lblChangePercent = new System.Windows.Forms.Label();
            this.cbScreens = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblChangeThreshold = new System.Windows.Forms.Label();
            this.txtChangeThreshold = new System.Windows.Forms.TextBox();
            this.lblChangePercentSign = new System.Windows.Forms.Label();
            this.lblCooldown = new System.Windows.Forms.Label();
            this.nudCooldown = new System.Windows.Forms.NumericUpDown();
            this.lblSeconds = new System.Windows.Forms.Label();
            this.lblRestoreThreshold = new System.Windows.Forms.Label();
            this.txtRestoreThreshold = new System.Windows.Forms.TextBox();
            this.lblRestorePercent = new System.Windows.Forms.Label();
            this.btnResetSettings = new System.Windows.Forms.Button();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCurrent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCooldown)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSelectArea
            // 
            this.btnSelectArea.Location = new System.Drawing.Point(12, 11);
            this.btnSelectArea.Name = "btnSelectArea";
            this.btnSelectArea.Size = new System.Drawing.Size(120, 38);
            this.btnSelectArea.TabIndex = 0;
            this.btnSelectArea.Text = "选择区域";
            this.btnSelectArea.UseVisualStyleBackColor = true;
            this.btnSelectArea.Click += new System.EventHandler(this.btnSelectArea_Click);
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(138, 11);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(120, 38);
            this.btnStart.TabIndex = 1;
            this.btnStart.Text = "开始检测";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnStop
            // 
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(264, 11);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(120, 38);
            this.btnStop.TabIndex = 2;
            this.btnStop.Text = "停止检测";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            // 
            // btnToggleRegion
            // 
            this.btnToggleRegion.Location = new System.Drawing.Point(390, 11);
            this.btnToggleRegion.Name = "btnToggleRegion";
            this.btnToggleRegion.Size = new System.Drawing.Size(120, 38);
            this.btnToggleRegion.TabIndex = 3;
            this.btnToggleRegion.Text = "显示区域";
            this.btnToggleRegion.UseVisualStyleBackColor = true;
            this.btnToggleRegion.Click += new System.EventHandler(this.btnToggleRegion_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(516, 21);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(93, 20);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "状态: 停止";
            // 
            // lblRegion
            // 
            this.lblRegion.AutoSize = true;
            this.lblRegion.Location = new System.Drawing.Point(12, 51);
            this.lblRegion.Name = "lblRegion";
            this.lblRegion.Size = new System.Drawing.Size(98, 15);
            this.lblRegion.TabIndex = 5;
            this.lblRegion.Text = "区域: 未选择";
            // 
            // timerCheck
            // 
            this.timerCheck.Tick += new System.EventHandler(this.timerCheck_Tick);
            // 
            // pbPreview
            // 
            this.pbPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPreview.Location = new System.Drawing.Point(12, 141);
            this.pbPreview.Name = "pbPreview";
            this.pbPreview.Size = new System.Drawing.Size(300, 188);
            this.pbPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPreview.TabIndex = 6;
            this.pbPreview.TabStop = false;
            // 
            // pbCurrent
            // 
            this.pbCurrent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbCurrent.Location = new System.Drawing.Point(330, 141);
            this.pbCurrent.Name = "pbCurrent";
            this.pbCurrent.Size = new System.Drawing.Size(300, 188);
            this.pbCurrent.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbCurrent.TabIndex = 7;
            this.pbCurrent.TabStop = false;
            // 
            // lblReference
            // 
            this.lblReference.AutoSize = true;
            this.lblReference.Location = new System.Drawing.Point(12, 122);
            this.lblReference.Name = "lblReference";
            this.lblReference.Size = new System.Drawing.Size(82, 15);
            this.lblReference.TabIndex = 8;
            this.lblReference.Text = "参考图像：";
            // 
            // lblCurrent
            // 
            this.lblCurrent.AutoSize = true;
            this.lblCurrent.Location = new System.Drawing.Point(327, 122);
            this.lblCurrent.Name = "lblCurrent";
            this.lblCurrent.Size = new System.Drawing.Size(82, 15);
            this.lblCurrent.TabIndex = 9;
            this.lblCurrent.Text = "当前图像：";
            // 
            // lblChangePercent
            // 
            this.lblChangePercent.AutoSize = true;
            this.lblChangePercent.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblChangePercent.Location = new System.Drawing.Point(327, 338);
            this.lblChangePercent.Name = "lblChangePercent";
            this.lblChangePercent.Size = new System.Drawing.Size(83, 20);
            this.lblChangePercent.TabIndex = 10;
            this.lblChangePercent.Text = "变化: 0%";
            // 
            // cbScreens
            // 
            this.cbScreens.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbScreens.FormattingEnabled = true;
            this.cbScreens.Location = new System.Drawing.Point(12, 89);
            this.cbScreens.Name = "cbScreens";
            this.cbScreens.Size = new System.Drawing.Size(300, 23);
            this.cbScreens.TabIndex = 11;
            this.cbScreens.SelectedIndexChanged += new System.EventHandler(this.cbScreens_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 70);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 15);
            this.label1.TabIndex = 12;
            this.label1.Text = "选择显示器:";
            // 
            // lblChangeThreshold
            // 
            this.lblChangeThreshold.AutoSize = true;
            this.lblChangeThreshold.Location = new System.Drawing.Point(516, 61);
            this.lblChangeThreshold.Name = "lblChangeThreshold";
            this.lblChangeThreshold.Size = new System.Drawing.Size(75, 15);
            this.lblChangeThreshold.TabIndex = 13;
            this.lblChangeThreshold.Text = "变化阈值:";
            // 
            // txtChangeThreshold
            // 
            this.txtChangeThreshold.Location = new System.Drawing.Point(600, 56);
            this.txtChangeThreshold.Name = "txtChangeThreshold";
            this.txtChangeThreshold.Size = new System.Drawing.Size(60, 25);
            this.txtChangeThreshold.TabIndex = 14;
            this.txtChangeThreshold.Text = "1.0";
            this.txtChangeThreshold.TextChanged += new System.EventHandler(this.txtChangeThreshold_TextChanged);
            this.txtChangeThreshold.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtChangeThreshold_KeyPress);
            // 
            // lblChangePercentSign
            // 
            this.lblChangePercentSign.AutoSize = true;
            this.lblChangePercentSign.Location = new System.Drawing.Point(665, 61);
            this.lblChangePercentSign.Name = "lblChangePercentSign";
            this.lblChangePercentSign.Size = new System.Drawing.Size(15, 15);
            this.lblChangePercentSign.TabIndex = 15;
            this.lblChangePercentSign.Text = "%";
            // 
            // lblCooldown
            // 
            this.lblCooldown.AutoSize = true;
            this.lblCooldown.Location = new System.Drawing.Point(516, 89);
            this.lblCooldown.Name = "lblCooldown";
            this.lblCooldown.Size = new System.Drawing.Size(75, 15);
            this.lblCooldown.TabIndex = 16;
            this.lblCooldown.Text = "冷却时间:";
            // 
            // nudCooldown
            // 
            this.nudCooldown.Location = new System.Drawing.Point(600, 84);
            this.nudCooldown.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.nudCooldown.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudCooldown.Name = "nudCooldown";
            this.nudCooldown.Size = new System.Drawing.Size(60, 25);
            this.nudCooldown.TabIndex = 17;
            this.nudCooldown.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.nudCooldown.ValueChanged += new System.EventHandler(this.nudCooldown_ValueChanged);
            // 
            // lblSeconds
            // 
            this.lblSeconds.AutoSize = true;
            this.lblSeconds.Location = new System.Drawing.Point(665, 89);
            this.lblSeconds.Name = "lblSeconds";
            this.lblSeconds.Size = new System.Drawing.Size(22, 15);
            this.lblSeconds.TabIndex = 18;
            this.lblSeconds.Text = "秒";
            // 
            // lblRestoreThreshold
            // 
            this.lblRestoreThreshold.AutoSize = true;
            this.lblRestoreThreshold.Location = new System.Drawing.Point(516, 117);
            this.lblRestoreThreshold.Name = "lblRestoreThreshold";
            this.lblRestoreThreshold.Size = new System.Drawing.Size(75, 15);
            this.lblRestoreThreshold.TabIndex = 19;
            this.lblRestoreThreshold.Text = "恢复阈值:";
            // 
            // txtRestoreThreshold
            // 
            this.txtRestoreThreshold.Location = new System.Drawing.Point(600, 112);
            this.txtRestoreThreshold.Name = "txtRestoreThreshold";
            this.txtRestoreThreshold.Size = new System.Drawing.Size(60, 25);
            this.txtRestoreThreshold.TabIndex = 20;
            this.txtRestoreThreshold.Text = "0.1";
            this.txtRestoreThreshold.TextChanged += new System.EventHandler(this.txtRestoreThreshold_TextChanged);
            this.txtRestoreThreshold.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtRestoreThreshold_KeyPress);
            // 
            // lblRestorePercent
            // 
            this.lblRestorePercent.AutoSize = true;
            this.lblRestorePercent.Location = new System.Drawing.Point(665, 117);
            this.lblRestorePercent.Name = "lblRestorePercent";
            this.lblRestorePercent.Size = new System.Drawing.Size(15, 15);
            this.lblRestorePercent.TabIndex = 21;
            this.lblRestorePercent.Text = "%";
            // 
            // btnResetSettings
            // 
            this.btnResetSettings.Location = new System.Drawing.Point(401, 79);
            this.btnResetSettings.Name = "btnResetSettings";
            this.btnResetSettings.Size = new System.Drawing.Size(100, 28);
            this.btnResetSettings.TabIndex = 22;
            this.btnResetSettings.Text = "重置设置";
            this.btnResetSettings.UseVisualStyleBackColor = true;
            this.btnResetSettings.Click += new System.EventHandler(this.btnResetSettings_Click);
            // 
            // notifyIcon1
            // 
            this.notifyIcon1.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon1.Icon")));
            this.notifyIcon1.Text = "notifyIcon1";
            this.notifyIcon1.Visible = true;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(700, 375);
            this.Controls.Add(this.btnResetSettings);
            this.Controls.Add(this.lblRestorePercent);
            this.Controls.Add(this.txtRestoreThreshold);
            this.Controls.Add(this.lblRestoreThreshold);
            this.Controls.Add(this.lblSeconds);
            this.Controls.Add(this.nudCooldown);
            this.Controls.Add(this.lblCooldown);
            this.Controls.Add(this.lblChangePercentSign);
            this.Controls.Add(this.txtChangeThreshold);
            this.Controls.Add(this.lblChangeThreshold);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cbScreens);
            this.Controls.Add(this.lblChangePercent);
            this.Controls.Add(this.lblCurrent);
            this.Controls.Add(this.lblReference);
            this.Controls.Add(this.pbCurrent);
            this.Controls.Add(this.pbPreview);
            this.Controls.Add(this.lblRegion);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.btnToggleRegion);
            this.Controls.Add(this.btnStop);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.btnSelectArea);
            this.Name = "MainForm";
            this.Text = "屏幕区域变化检测器";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbCurrent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCooldown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSelectArea;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnToggleRegion;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblRegion;
        private System.Windows.Forms.Timer timerCheck;
        private System.Windows.Forms.PictureBox pbPreview;
        private System.Windows.Forms.PictureBox pbCurrent;
        private System.Windows.Forms.Label lblReference;
        private System.Windows.Forms.Label lblCurrent;
        private System.Windows.Forms.Label lblChangePercent;
        private System.Windows.Forms.ComboBox cbScreens;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblChangeThreshold;
        private System.Windows.Forms.TextBox txtChangeThreshold;
        private System.Windows.Forms.Label lblChangePercentSign;
        private System.Windows.Forms.Label lblCooldown;
        private System.Windows.Forms.NumericUpDown nudCooldown;
        private System.Windows.Forms.Label lblSeconds;
        private System.Windows.Forms.Label lblRestoreThreshold;
        private System.Windows.Forms.TextBox txtRestoreThreshold;
        private System.Windows.Forms.Label lblRestorePercent;
        private System.Windows.Forms.Button btnResetSettings;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
    }
}