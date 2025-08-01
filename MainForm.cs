using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.Toolkit.Uwp.Notifications;
using System.IO;

namespace ScreenChangeDetector
{
    public partial class MainForm : Form
    {
        // 用于区域选择和显示
        private Rectangle? selectedRegion = null;
        private Form overlayForm = null;
        private Bitmap referenceImage = null;

        // 多显示器支持
        private List<Screen> screens = new List<Screen>();
        private int selectedScreenIndex = 0;

        // 状态变量
        private bool isMonitoring = false;
        private bool showRegion = true;

        // 配置参数
        private const int CHECK_INTERVAL = 1000; // 检查间隔(ms)

        // 通知状态变量
        private bool _notificationSent = false;
        private DateTime _lastNotificationTime = DateTime.MinValue;
        private int NOTIFICATION_COOLDOWN = 30000; // 30秒冷却时间（可调）

        // 阈值参数
        private double _changeThreshold = 0.05; // 5%变化阈值
        private double _restoreThreshold = 0.01; // 1%恢复阈值

        // 工具提示
        private ToolTip toolTip = new ToolTip();

        public MainForm()
        {
            InitializeComponent();

            // 初始化工具提示
            toolTip.AutoPopDelay = 3000;
            toolTip.InitialDelay = 500;
            toolTip.ReshowDelay = 500;

            // 初始化区域显示状态
            showRegion = true;

            // 加载保存的设置
            if (Properties.Settings.Default.ChangeThreshold > 0)
            {
                _changeThreshold = Properties.Settings.Default.ChangeThreshold;
                txtChangeThreshold.Text = (_changeThreshold * 100).ToString("0.0##");
            }

            if (Properties.Settings.Default.RestoreThreshold > 0)
            {
                _restoreThreshold = Properties.Settings.Default.RestoreThreshold;
                txtRestoreThreshold.Text = (_restoreThreshold * 100).ToString("0.0##");
            }
            else
            {
                // 处理旧设置迁移（如果之前没有设置）
                _restoreThreshold = 0.001;
                txtRestoreThreshold.Text = "0.1";
            }

            if (Properties.Settings.Default.Cooldown > 0)
            {
                NOTIFICATION_COOLDOWN = Properties.Settings.Default.Cooldown;
                nudCooldown.Value = NOTIFICATION_COOLDOWN / 1000;
            }

            InitializeScreens();

            // 添加工具提示
            toolTip.SetToolTip(txtChangeThreshold, "输入变化检测阈值(0.001-100.0)");
            toolTip.SetToolTip(txtRestoreThreshold, "输入恢复检测阈值(0.001-10.0)");
            toolTip.SetToolTip(nudCooldown, "设置通知冷却时间(1-600秒)");
            toolTip.SetToolTip(btnResetSettings, "恢复默认设置");

            // 绑定Leave事件
            txtChangeThreshold.Leave += txtChangeThreshold_Leave;
            txtRestoreThreshold.Leave += txtRestoreThreshold_Leave;

            UpdateStatus();
        }

        private void InitializeScreens()
        {
            screens.Clear();
            screens.AddRange(Screen.AllScreens);
            cbScreens.Items.Clear();

            foreach (var screen in screens)
            {
                cbScreens.Items.Add($"{screen.DeviceName} ({screen.Bounds.Width}x{screen.Bounds.Height})");
            }

            if (cbScreens.Items.Count > 0)
            {
                cbScreens.SelectedIndex = 0;
            }
        }

        private void btnSelectArea_Click(object sender, EventArgs e)
        {
            showRegion = false;
            HideOverlay();
            // 创建透明窗体用于区域选择
            using (var selector = new RegionSelectorForm())
            {
                selector.SelectedScreen = screens[selectedScreenIndex];
                if (selector.ShowDialog() == DialogResult.OK)
                {
                    selectedRegion = selector.SelectedRegion;

                    // 自动显示区域
                    showRegion = true;
                    ShowOverlay();

                    // 捕获参考图像
                    referenceImage = CaptureRegion(selectedRegion.Value);
                    pbPreview.Image = (Bitmap)referenceImage.Clone();

                    // 重置通知状态
                    _notificationSent = false;
                    _lastNotificationTime = DateTime.MinValue;

                    // 更新状态显示
                    UpdateStatus();
                }
            }
        }

        private void btnStart_Click(object sender, EventArgs e)
        {
            showRegion = false;
            HideOverlay();

            if (!selectedRegion.HasValue)
            {
                MessageBox.Show("请先选择检测区域", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (referenceImage == null)
            {
                referenceImage = CaptureRegion(selectedRegion.Value);
            }

            // 重置通知状态
            _notificationSent = false;
            _lastNotificationTime = DateTime.MinValue;

            isMonitoring = true;
            timerCheck.Interval = CHECK_INTERVAL;
            timerCheck.Start();
            UpdateStatus();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            isMonitoring = false;
            timerCheck.Stop();

            // 停止检测时自动隐藏区域
            showRegion = false;
            HideOverlay();

            UpdateStatus();
        }

        private void btnToggleRegion_Click(object sender, EventArgs e)
        {
            showRegion = !showRegion;
            if (showRegion && selectedRegion.HasValue)
            {
                ShowOverlay();
            }
            else
            {
                HideOverlay();
            }
            UpdateStatus();
        }

        private void timerCheck_Tick(object sender, EventArgs e)
        {
            if (!selectedRegion.HasValue) return;

            var currentImage = CaptureRegion(selectedRegion.Value);
            double changePercentage = CalculateChangePercentage(referenceImage, currentImage);

            // 显示当前图像和变化百分比
            pbCurrent.Image = currentImage;
            lblChangePercent.Text = $"变化: {changePercentage:P3}";

            // 1. 当变化率高于阈值
            if (changePercentage > _changeThreshold)
            {
                // 2. 检查通知条件
                bool shouldNotify = false;

                // 情况1：从未发送过通知
                if (!_notificationSent)
                {
                    shouldNotify = true;
                }
                // 情况2：图像已恢复到接近原始状态
                else if (changePercentage < _restoreThreshold)
                {
                    shouldNotify = true;
                }
                // 情况3：超过冷却时间
                else if ((DateTime.Now - _lastNotificationTime).TotalMilliseconds > NOTIFICATION_COOLDOWN)
                {
                    shouldNotify = true;
                }

                if (shouldNotify)
                {
                    // 3. 发送通知并播放声音
                    ShowNotification("来人了，快跑路了", "");
                    PlayAlertSound();

                    // 更新通知状态
                    _notificationSent = true;
                    _lastNotificationTime = DateTime.Now;
                }
            }
            // 图像恢复到接近原始状态
            else if (_notificationSent && changePercentage < _restoreThreshold)
            {
                _notificationSent = false; // 重置通知状态
                // 可选：显示恢复状态
                lblChangePercent.Text = $"变化: {changePercentage:P3} (已恢复)";
            }
        }

        private void PlayAlertSound()
        {
            try
            {
                // 使用相对路径或资源文件
                string soundPath = Path.Combine(Application.StartupPath, "123.wav");

                if (File.Exists(soundPath))
                {
                    using (var player = new System.Media.SoundPlayer(soundPath))
                    {
                        player.Play();
                    }
                }
                else
                {
                    System.Media.SystemSounds.Exclamation.Play();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"播放声音失败: {ex.Message}");
                System.Media.SystemSounds.Exclamation.Play();
            }
        }

        private double CalculateChangePercentage(Bitmap img1, Bitmap img2)
        {
            if (img1.Size != img2.Size) return 1.0;

            int width = img1.Width;
            int height = img1.Height;
            int changedPixels = 0;

            // 锁定位图以提高性能
            BitmapData bmpData1 = img1.LockBits(new Rectangle(0, 0, width, height),
                ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            BitmapData bmpData2 = img2.LockBits(new Rectangle(0, 0, width, height),
                ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);

            int bytes = Math.Abs(bmpData1.Stride) * height;
            byte[] rgbValues1 = new byte[bytes];
            byte[] rgbValues2 = new byte[bytes];

            // 复制RGB值到数组
            Marshal.Copy(bmpData1.Scan0, rgbValues1, 0, bytes);
            Marshal.Copy(bmpData2.Scan0, rgbValues2, 0, bytes);

            // 比较每个像素
            for (int i = 0; i < bytes; i += 4)
            {
                // 忽略Alpha通道
                int b1 = rgbValues1[i];
                int g1 = rgbValues1[i + 1];
                int r1 = rgbValues1[i + 2];

                int b2 = rgbValues2[i];
                int g2 = rgbValues2[i + 1];
                int r2 = rgbValues2[i + 2];

                // 计算颜色差异
                int diff = Math.Abs(r1 - r2) + Math.Abs(g1 - g2) + Math.Abs(b1 - b2);

                // 如果差异大于阈值，视为变化像素
                if (diff > 30) // 阈值可根据需要调整
                {
                    changedPixels++;
                }
            }

            // 解锁位图
            img1.UnlockBits(bmpData1);
            img2.UnlockBits(bmpData2);

            return (double)changedPixels / (width * height);
        }

        private Bitmap CaptureRegion(Rectangle region)
        {
            var bmp = new Bitmap(region.Width, region.Height);
            using (var g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(region.Location, Point.Empty, region.Size);
            }
            return bmp;
        }

        private void ShowOverlay()
        {
            HideOverlay(); // 先隐藏现有覆盖层

            if (!selectedRegion.HasValue) return;

            const int borderWidth = 3; // 边框宽度

            // 计算带边框的区域（检测区域+边框）
            Rectangle borderRegion = new Rectangle(
                selectedRegion.Value.X - borderWidth,
                selectedRegion.Value.Y - borderWidth,
                selectedRegion.Value.Width + borderWidth * 2,
                selectedRegion.Value.Height + borderWidth * 2);

            overlayForm = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                BackColor = Color.Black,
                TransparencyKey = Color.Black,
                ShowInTaskbar = false,
                StartPosition = FormStartPosition.Manual,
                Location = borderRegion.Location,
                Size = borderRegion.Size,
                TopMost = true
            };

            // 添加绘制事件来绘制红色边框
            overlayForm.Paint += (sender, e) =>
            {
                using (var pen = new Pen(Color.Red, borderWidth))
                {
                    // 绘制在窗体内部
                    e.Graphics.DrawRectangle(pen,
                        borderWidth / 2,
                        borderWidth / 2,
                        overlayForm.ClientSize.Width - borderWidth,
                        overlayForm.ClientSize.Height - borderWidth);
                }
            };

            // 确保覆盖层显示在正确的位置
            overlayForm.Show();

            // 强制刷新显示
            overlayForm.Refresh();
        }

        private void HideOverlay()
        {
            overlayForm?.Close();
            overlayForm = null;
        }

        private void ShowNotification(string title, string message)
        {
            try
            {
                new ToastContentBuilder()
                    .AddText(title)
                    .AddText(message)
                    .Show();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"通知发送失败: {ex.Message}");
            }
        }

        private void UpdateStatus()
        {
            lblStatus.Text = isMonitoring ? "状态: 检测中..." : "状态: 已停止";
            btnStart.Enabled = !isMonitoring && selectedRegion.HasValue;
            btnStop.Enabled = isMonitoring;

            // 更新按钮文本以反映当前区域显示状态
            btnToggleRegion.Text = showRegion ? "隐藏区域" : "显示区域";

            // 更新区域信息显示
            if (selectedRegion.HasValue)
            {
                lblRegion.Text = $"区域: {selectedRegion.Value.X}, {selectedRegion.Value.Y} - " +
                                 $"{selectedRegion.Value.Width}x{selectedRegion.Value.Height}";

                // 如果区域被隐藏但已选择，更新按钮状态
                if (!showRegion)
                {
                    btnToggleRegion.Text = "显示区域";
                }
            }
            else
            {
                lblRegion.Text = "区域: 未选择";
            }
        }

        private void cbScreens_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedScreenIndex = cbScreens.SelectedIndex;
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 保存设置
            Properties.Settings.Default.ChangeThreshold = _changeThreshold;
            Properties.Settings.Default.RestoreThreshold = _restoreThreshold;
            Properties.Settings.Default.Cooldown = NOTIFICATION_COOLDOWN;
            Properties.Settings.Default.Save();

            timerCheck.Stop();
            HideOverlay();
        }

        private void txtChangeThreshold_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 允许数字、小数点、退格键和控制字符
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            // 只允许一个小数点
            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtChangeThreshold_TextChanged(object sender, EventArgs e)
        {
            // 处理以小数点开头的输入（如 ".5"）
            string input = txtChangeThreshold.Text;
            if (input.StartsWith("."))
            {
                input = "0" + input;
                txtChangeThreshold.Text = input;
            }
        }

        private void txtChangeThreshold_Leave(object sender, EventArgs e)
        {
            ValidateChangeThreshold();
        }

        private void ValidateChangeThreshold()
        {
            // 处理空输入
            if (string.IsNullOrWhiteSpace(txtChangeThreshold.Text))
            {
                _changeThreshold = 0.05;
                txtChangeThreshold.Text = "5.0";
                return;
            }

            // 处理以小数点开头的输入（如 ".5"）
            string input = txtChangeThreshold.Text;
            if (input.StartsWith(".")) input = "0" + input;

            if (double.TryParse(input, out double value))
            {
                // 支持从0.001%到100%的范围
                if (value >= 0.001 && value <= 100)
                {
                    _changeThreshold = value / 100;
                }
                else if (value < 0.001)
                {
                    // 小于最小值时设为最小值
                    _changeThreshold = 0.001;
                    txtChangeThreshold.Text = "0.1";
                    toolTip.Show("最小值是0.001", txtChangeThreshold, 2000);
                }
                else
                {
                    // 大于最大值时设为最大值
                    _changeThreshold = 1.0;
                    txtChangeThreshold.Text = "100.0";
                    toolTip.Show("最大值是100.0", txtChangeThreshold, 2000);
                }
            }
            else
            {
                // 无效输入时恢复为默认值
                _changeThreshold = 0.05;
                txtChangeThreshold.Text = "5.0";
            }
        }

        private void txtRestoreThreshold_KeyPress(object sender, KeyPressEventArgs e)
        {
            // 同上
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar) &&
                (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void txtRestoreThreshold_TextChanged(object sender, EventArgs e)
        {
            // 处理以小数点开头的输入（如 ".1"）
            string input = txtRestoreThreshold.Text;
            if (input.StartsWith("."))
            {
                input = "0" + input;
                txtRestoreThreshold.Text = input;
            }
        }

        private void txtRestoreThreshold_Leave(object sender, EventArgs e)
        {
            ValidateRestoreThreshold();
        }

        private void ValidateRestoreThreshold()
        {
            // 处理空输入
            if (string.IsNullOrWhiteSpace(txtRestoreThreshold.Text))
            {
                _restoreThreshold = 0.001;
                txtRestoreThreshold.Text = "0.1";
                return;
            }

            string input = txtRestoreThreshold.Text;
            if (input.StartsWith(".")) input = "0" + input;

            if (double.TryParse(input, out double value))
            {
                if (value >= 0.001 && value <= 10)
                {
                    _restoreThreshold = value / 100;
                }
                else if (value < 0.001)
                {
                    // 小于最小值时设为最小值
                    _restoreThreshold = 0.001;
                    txtRestoreThreshold.Text = "0.1";
                    toolTip.Show("最小值是0.001", txtRestoreThreshold, 2000);
                }
                else
                {
                    // 大于最大值时设为最大值
                    _restoreThreshold = 0.1;
                    txtRestoreThreshold.Text = "10.0";
                    toolTip.Show("最大值是10.0", txtRestoreThreshold, 2000);
                }
            }
            else
            {
                // 无效输入时恢复为默认值
                _restoreThreshold = 0.001;
                txtRestoreThreshold.Text = "0.1";
            }
        }

        private void nudCooldown_ValueChanged(object sender, EventArgs e)
        {
            NOTIFICATION_COOLDOWN = (int)nudCooldown.Value * 1000;
        }

        private void btnResetSettings_Click(object sender, EventArgs e)
        {
            _changeThreshold = 0.01;
            _restoreThreshold = 0.001; // 默认0.1%
            NOTIFICATION_COOLDOWN = 30000;

            txtChangeThreshold.Text = "1.0";
            txtRestoreThreshold.Text = "0.1"; // 显示0.1%
            nudCooldown.Value = 30;
        }
    }
}