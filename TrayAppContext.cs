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
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace KeyStateNotifier
{

    public class TrayAppContext : ApplicationContext
    {
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool DestroyIcon(IntPtr handle);
        private Icon? _currentIcon;

        private readonly NotifyIcon _trayIcon;
        private readonly System.Windows.Forms.Timer _pollTimer;
        private readonly StatusOverlayForm _overlay;

        private bool _capsLock;
        private bool _numLock;
        private bool _scrollLock;

        public TrayAppContext()
        {
            _overlay = new StatusOverlayForm();

            // 1. Capture initial lock key states so we don't notify on startup
            _capsLock = Control.IsKeyLocked(Keys.CapsLock);
            _numLock = Control.IsKeyLocked(Keys.NumLock);
            _scrollLock = Control.IsKeyLocked(Keys.Scroll);

            // 2. Setup context menu
            var contextMenu = new ContextMenuStrip();
            contextMenu.Items.Add("Check Current Status", null, (s, e) => ShowCurrentStatus());
            contextMenu.Items.Add(new ToolStripSeparator());
            contextMenu.Items.Add("Exit", null, OnExit);

            // 3. Setup tray icon
            _trayIcon = new NotifyIcon
            {
                Icon = SystemIcons.Information,
                ContextMenuStrip = contextMenu,
                Visible = true
            };
            UpdateTooltip();
            UpdateTrayIcon();

            // 4. Setup timer to poll every 100ms
            _pollTimer = new System.Windows.Forms.Timer { Interval = 100 };
            _pollTimer.Tick += CheckKeyStates;
            _pollTimer.Start();
        }

        private void CheckKeyStates(object? sender, EventArgs e)
        {
            bool currentCaps = Control.IsKeyLocked(Keys.CapsLock);
            bool currentNum = Control.IsKeyLocked(Keys.NumLock);
            bool currentScroll = Control.IsKeyLocked(Keys.Scroll);

            if (currentCaps != _capsLock)
            {
                _capsLock = currentCaps;
                NotifyChange("Caps Lock", _capsLock);
            }

            if (currentNum != _numLock)
            {
                _numLock = currentNum;
                NotifyChange("Num Lock", _numLock);
            }

            if (currentScroll != _scrollLock)
            {
                _scrollLock = currentScroll;
                NotifyChange("Scroll Lock", _scrollLock);
            }
        }
        private void NotifyChange(string keyName, bool isOn)
        {
            UpdateTooltip();
            UpdateTrayIcon();
            string status = isOn ? "ON" : "OFF";
            _overlay.ShowStatus($"{keyName}: {status}", isOn);
        }
        private void UpdateTooltip()
        {
            // Note: NotifyIcon.Text has a strict 63-character limit in Windows Forms
            _trayIcon.Text = $"Caps: {(_capsLock ? "ON" : "OFF")} | Num: {(_numLock ? "ON" : "OFF")} | Scroll: {(_scrollLock ? "ON" : "OFF")}";
        }

        private void ShowCurrentStatus()
        {
            string message = $"Caps Lock: {(_capsLock ? "ON" : "OFF")}\n" +
                             $"Num Lock: {(_numLock ? "ON" : "OFF")}\n" +
                             $"Scroll Lock: {(_scrollLock ? "ON" : "OFF")}";
            _trayIcon.ShowBalloonTip(3000, "Current Lock Key Status", message, ToolTipIcon.Info);
        }

        private void OnExit(object? sender, EventArgs e)
        {
            _pollTimer.Stop();
            _pollTimer.Dispose();
            _overlay.Close();
            _overlay.Dispose();
            _trayIcon.Visible = false;
            _trayIcon.Dispose();
            _currentIcon?.Dispose();
            Application.Exit();
        }
        private void UpdateTrayIcon()
        {
            using var bitmap = new Bitmap(32, 32);
            using var g = Graphics.FromImage(bitmap);
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Dark rounded background
            using var bgBrush = new SolidBrush(Color.FromArgb(40, 40, 40));
            g.FillEllipse(bgBrush, 1, 1, 30, 30);

            // Colors for ON vs OFF states
            Color onColor = Color.FromArgb(0, 210, 120);   // Modern emerald green
            Color offColor = Color.FromArgb(100, 100, 100); // Muted gray

            using var capsBrush = new SolidBrush(_capsLock ? onColor : offColor);
            using var numBrush = new SolidBrush(_numLock ? onColor : offColor);
            using var scrollBrush = new SolidBrush(_scrollLock ? onColor : offColor);

            // Draw 3 horizontal indicator dots (Caps | Num | Scroll)
            g.FillEllipse(capsBrush, 5, 13, 6, 6);
            g.FillEllipse(numBrush, 13, 13, 6, 6);
            g.FillEllipse(scrollBrush, 21, 13, 6, 6);

            // Convert bitmap to Icon and clean up the previous handle
            IntPtr hIcon = bitmap.GetHicon();
            Icon newIcon = (Icon)Icon.FromHandle(hIcon).Clone();
            DestroyIcon(hIcon);

            _trayIcon.Icon = newIcon;
            _currentIcon?.Dispose();
            _currentIcon = newIcon;
        }
    }
}
