/*
 *    Copyright 2026 TigerPepe
 *
 *  Licensed under the Apache License, Version 2.0 (the "License");
 *  you may not use this file except in compliance with the License.
 *  You may obtain a copy of the License at
 *
 *       http://www.apache.org/licenses/LICENSE-2.0
 *
 *  Unless required by applicable law or agreed to in writing, software
 *  distributed under the License is distributed on an "AS IS" BASIS,
 *  WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 *  See the License for the specific language governing permissions and
 *  limitations under the License.
 *
 */

using System;
using System.Collections.Generic;
using System.Text;

namespace KeyStateNotifier
{
    internal class StatusOverlayForm : Form
    {            
        private readonly Label _statusLabel;
        private readonly System.Windows.Forms.Timer _hideTimer;

        public StatusOverlayForm()
        {
            // Borderless, topmost, hidden from taskbar
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            ShowInTaskbar = false;
            BackColor = Color.FromArgb(32, 32, 32);
            Size = new Size(220, 48);
            Opacity = 0.92;

            _statusLabel = new Label
            {
                Dock = DockStyle.Fill,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            Controls.Add(_statusLabel);

            _hideTimer = new System.Windows.Forms.Timer { Interval = 1500 };
            _hideTimer.Tick += (s, e) =>
            {
                _hideTimer.Stop();
                Hide();
            };
        }

        // Prevent the popup from stealing keyboard focus when it appears
        protected override bool ShowWithoutActivation => true;

        protected override CreateParams CreateParams
        {
            get
            {
                const int WS_EX_TRANSPARENT = 0x00000020;
                const int WS_EX_NOACTIVATE = 0x08000000;
                const int WS_EX_TOOLWINDOW = 0x00000080;

                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_TRANSPARENT | WS_EX_NOACTIVATE | WS_EX_TOOLWINDOW;
                return cp;
            }
        }
        public void ShowStatus(string message, bool isOn)
        {
            // Restart timer and overwrite text immediately
            _hideTimer.Stop();
            _statusLabel.Text = message;
            _statusLabel.ForeColor = isOn ? Color.LightGreen : Color.LightCoral;

            // Position near bottom-right above the taskbar
            Rectangle workingArea = Screen.PrimaryScreen!.WorkingArea;
            Location = new Point(workingArea.Right - Width - 20, workingArea.Bottom - Height - 20);

            if (!Visible)
            {
                Show();
            }

            _hideTimer.Start();
        }
        
    }
}
