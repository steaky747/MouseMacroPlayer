using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MouseMacroPlayer
{
    public partial class MacroEventEditForm : Form
    {
        public MacroEvent EditedEvent { get; private set; }
        private bool isTrackingCursor;

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int X;
            public int Y;
        }

        public MacroEventEditForm(MacroEvent macroEvent)
        {
            InitializeComponent();
            EditedEvent = macroEvent;
            LoadEventData();
        }

        private void LoadEventData()
        {
            cmbEventType.SelectedIndex = (int)EditedEvent.EventType;
            numX.Value = EditedEvent.X;
            numY.Value = EditedEvent.Y;
            numKeyCode.Value = EditedEvent.KeyCode;
            cmbMouseButton.SelectedIndex = (int)EditedEvent.Button;
            numTimestamp.Value = EditedEvent.Timestamp;

            UpdateFieldVisibility();
        }

        private void cmbEventType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateFieldVisibility();
        }

        private void UpdateFieldVisibility()
        {
            EventType eventType = (EventType)cmbEventType.SelectedIndex;

            bool isMouseEvent = eventType == EventType.MouseClick;
            bool isKeyEvent = eventType == EventType.KeyPress || eventType == EventType.KeyRelease;

            lblX.Visible = isMouseEvent;
            numX.Visible = isMouseEvent;
            lblY.Visible = isMouseEvent;
            numY.Visible = isMouseEvent;
            btnPick.Visible = isMouseEvent;
            lblMouseButton.Visible = isMouseEvent;
            cmbMouseButton.Visible = isMouseEvent;

            lblKeyCode.Visible = isKeyEvent;
            numKeyCode.Visible = isKeyEvent;
        }

        private void btnPick_Click(object sender, EventArgs e)
        {
            if (isTrackingCursor)
            {
                StopCursorTracking();
                return;
            }

            isTrackingCursor = true;
            btnPick.BackColor = Color.Red;
            btnPick.Text = "Stop";
            this.Text = "이벤트 편집 - 마우스를 이동하세요 (Enter로 확정)";
            cursorTimer.Start();
        }

        private void StopCursorTracking()
        {
            isTrackingCursor = false;
            cursorTimer.Stop();
            btnPick.BackColor = SystemColors.Control;
            btnPick.Text = "Pick";
            this.Text = "이벤트 편집";
        }

        private void cursorTimer_Tick(object sender, EventArgs e)
        {
            if (!isTrackingCursor)
                return;

            POINT pt;
            if (GetCursorPos(out pt))
            {
                numX.Value = pt.X;
                numY.Value = pt.Y;
            }
        }

        private void MacroEventEditForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && isTrackingCursor)
            {
                StopCursorTracking();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            StopCursorTracking();

            EditedEvent.EventType = (EventType)cmbEventType.SelectedIndex;
            EditedEvent.X = (int)numX.Value;
            EditedEvent.Y = (int)numY.Value;
            EditedEvent.KeyCode = (int)numKeyCode.Value;
            EditedEvent.Button = (MouseButton)cmbMouseButton.SelectedIndex;
            EditedEvent.Timestamp = (long)numTimestamp.Value;

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            StopCursorTracking();

            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
