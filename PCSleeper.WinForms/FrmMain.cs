using System;
using System.Windows.Forms;

namespace PCSleeper.WinForms
{
    public partial class FrmMain : Form
    {
        private readonly System.Windows.Forms.Timer countdownTimer;
        private int totalSeconds = 0;
        private int remainingSeconds = 0;
        private string currentAction = string.Empty;

        public FrmMain()
        {
            InitializeComponent();
            countdownTimer = new System.Windows.Forms.Timer();
            InitializeTimer();
            ConfigureSystemTray();
            UpdateStatusLabel();
        }

        private void InitializeTimer()
        {
            countdownTimer.Interval = 1000; // 1 second
            countdownTimer.Tick += CountdownTimer_Tick;
        }

        private void ConfigureSystemTray()
        {
            this.Resize += FrmMain_Resize;

            // Set a default system icon for the NotifyIcon
            notifyIcon.Icon = System.Drawing.SystemIcons.Application;

            // Set a default system icon for the Form if not set
            if (this.Icon == null)
            {
                this.Icon = System.Drawing.SystemIcons.Application;
            }
        }

        private void FrmMain_Resize(object? sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Minimized)
            {
                this.Hide();
                notifyIcon.Visible = true;
                notifyIcon.ShowBalloonTip(1000, "PCSleeper", "Running in background", ToolTipIcon.Info);
            }
        }

        private void CountdownTimer_Tick(object? sender, EventArgs e)
        {
            if (remainingSeconds > 0)
            {
                remainingSeconds--;
                UpdateStatusLabel();

                if (remainingSeconds == 0)
                {
                    countdownTimer.Stop();
                    ExecuteAction();
                }
            }
        }

        private void UpdateStatusLabel()
        {
            if (string.IsNullOrEmpty(currentAction) || remainingSeconds == 0)
            {
                lblStatus.Text = "No action scheduled";
                lblStatus.ForeColor = System.Drawing.Color.Gray;
            }
            else
            {
                TimeSpan time = TimeSpan.FromSeconds(remainingSeconds);
                string timeFormat = time.Hours > 0 
                    ? $"{time.Hours:D2}:{time.Minutes:D2}:{time.Seconds:D2}"
                    : $"{time.Minutes:D2}:{time.Seconds:D2}";

                lblStatus.Text = $"{currentAction} in {timeFormat}";
                lblStatus.ForeColor = System.Drawing.Color.Green;
            }
        }

        private void SetTimeFromControls()
        {
            int hours = (int)numHours.Value;
            int minutes = (int)numMinutes.Value;

            if (hours == 0 && minutes == 0)
            {
                MessageBox.Show("Please set a time greater than 0.", "Invalid Time", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            totalSeconds = (hours * 3600) + (minutes * 60);
            remainingSeconds = totalSeconds;
        }

        private void StartOrUpdateAction(string action)
        {
            // Si no hay tiempo establecido y el timer no está corriendo, establecer el tiempo
            if (remainingSeconds == 0 && !countdownTimer.Enabled)
            {
                SetTimeFromControls();
                if (totalSeconds == 0) return; // No se estableció un tiempo válido
            }

            // Actualizar la acción actual
            currentAction = action;

            // Si el timer no está corriendo, iniciarlo
            if (!countdownTimer.Enabled)
            {
                countdownTimer.Start();
            }

            UpdateStatusLabel();
            HighlightActiveButton(action);
        }

        private void HighlightActiveButton(string action)
        {
            // Reset all buttons to default color
            btnHibernate.BackColor = System.Drawing.SystemColors.Control;
            btnSleep.BackColor = System.Drawing.SystemColors.Control;
            btnRestart.BackColor = System.Drawing.SystemColors.Control;
            btnTurnOff.BackColor = System.Drawing.SystemColors.Control;

            // Highlight the active button
            switch (action)
            {
                case "Hibernate":
                    btnHibernate.BackColor = System.Drawing.Color.LightGreen;
                    break;
                case "Sleep":
                    btnSleep.BackColor = System.Drawing.Color.LightGreen;
                    break;
                case "Restart":
                    btnRestart.BackColor = System.Drawing.Color.LightGreen;
                    break;
                case "Turn Off":
                    btnTurnOff.BackColor = System.Drawing.Color.LightGreen;
                    break;
            }
        }

        private void ExecuteAction()
        {
            try
            {
                switch (currentAction)
                {
                    case "Hibernate":
                        System.Diagnostics.Process.Start("shutdown", "/h");
                        break;
                    case "Sleep":
                        System.Windows.Forms.Application.SetSuspendState(
                            PowerState.Suspend, true, true);
                        break;
                    case "Restart":
                        System.Diagnostics.Process.Start("shutdown", "/r /t 0");
                        break;
                    case "Turn Off":
                        System.Diagnostics.Process.Start("shutdown", "/s /t 0");
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error executing action: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ResetAll();
        }

        private void ResetAll()
        {
            countdownTimer.Stop();
            totalSeconds = 0;
            remainingSeconds = 0;
            currentAction = string.Empty;
            UpdateStatusLabel();
            HighlightActiveButton(string.Empty);
        }

        // Button Click Events
        private void btnHibernate_Click(object sender, EventArgs e)
        {
            StartOrUpdateAction("Hibernate");
        }

        private void btnSleep_Click(object sender, EventArgs e)
        {
            StartOrUpdateAction("Sleep");
        }

        private void btnRestart_Click(object sender, EventArgs e)
        {
            StartOrUpdateAction("Restart");
        }

        private void btnTurnOff_Click(object sender, EventArgs e)
        {
            StartOrUpdateAction("Turn Off");
        }

        private void btnClearTime_Click(object sender, EventArgs e)
        {
            numHours.Value = 0;
            numMinutes.Value = 0;
        }

        private void btnClearActions_Click(object sender, EventArgs e)
        {
            ResetAll();
        }

        private void numHours_ValueChanged(object sender, EventArgs e)
        {
            // Optional: Could update timer if it's running
        }

        private void numMinutes_ValueChanged(object sender, EventArgs e)
        {
            // Optional: Could update timer if it's running
        }

        // System Tray Events
        private void notifyIcon_DoubleClick(object sender, EventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            notifyIcon.Visible = true;
        }

        private void showToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            notifyIcon.Visible = true;
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            notifyIcon.Visible = false;
            Application.Exit();
        }
    }
}
