using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Windows.Forms;

namespace MouseMacroPlayer
{
    public partial class Form1 : Form
    {
        private MacroRecorder recorder;
        private MacroPlayer player;
        private bool isModified;

        public Form1()
        {
            InitializeComponent();
            ApplyModernTheme();
            recorder = new MacroRecorder();
            player = new MacroPlayer();
            isModified = false;
            UpdateStatus("대기중");
        }

        // ─────────────────────────────────────────────
        //  테마 초기화
        // ─────────────────────────────────────────────
        private void ApplyModernTheme()
        {
            this.DoubleBuffered = true;

            menuStrip1.Renderer = new ModernMenuRenderer();

            ModernTheme.StyleButton(btnRecord, ModernTheme.Danger,  ModernTheme.DangerHover);
            ModernTheme.StyleButton(btnPlay,   ModernTheme.Success, ModernTheme.SuccessHover);
            ModernTheme.StyleButton(btnStop,   ModernTheme.Neutral, ModernTheme.NeutralHover);
            ModernTheme.StyleOutlineButton(btnClear);

            ModernTheme.ApplyRoundedRegion(pnlControls, 12);
            ModernTheme.ApplyRoundedRegion(pnlSettings, 12);
            ModernTheme.ApplyRoundedRegion(pnlEvents,   12);
        }

        // ─────────────────────────────────────────────
        //  녹화
        // ─────────────────────────────────────────────
        private void btnRecord_Click(object sender, EventArgs e)
        {
            if (!recorder.IsRecording)
            {
                recorder.StartRecording();
                btnRecord.Text = "■  녹화 중지";
                btnRecord.BackColor = ModernTheme.DangerHover;
                btnRecord.FlatAppearance.MouseOverBackColor =
                    ControlPaint.Dark(ModernTheme.DangerHover, 0.05f);
                btnPlay.Enabled  = false;
                btnClear.Enabled = false;
                UpdateStatus("녹화 중...");
            }
            else
            {
                recorder.StopRecording();
                ResetRecordButton();
                btnPlay.Enabled  = true;
                btnClear.Enabled = true;
                UpdateStatus("녹화 완료");
                UpdateEventList();
                isModified = true;
            }
        }

        // ─────────────────────────────────────────────
        //  재생
        // ─────────────────────────────────────────────
        private async void btnPlay_Click(object sender, EventArgs e)
        {
            if (recorder.Events == null || recorder.Events.Count == 0)
            {
                MessageBox.Show("재생할 매크로가 없습니다. 먼저 녹화를 진행해주세요.",
                    "알림", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (player.IsPlaying)
                return;

            int repeatCount  = (int)numRepeatCount.Value;
            double speed     = (double)numSpeed.Value;
            int repeatDelay  = (int)numRepeatDelay.Value;

            btnRecord.Enabled = false;
            btnPlay.Enabled   = false;
            btnClear.Enabled  = false;
            UpdateStatus($"재생 중... (속도: {speed}x, 반복: {repeatCount}회)");

            try
            {
                await player.PlayMacro(recorder.Events, repeatCount, speed, repeatDelay);
                UpdateStatus("재생 완료");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"재생 중 오류가 발생했습니다: {ex.Message}",
                    "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                UpdateStatus("재생 오류");
            }
            finally
            {
                btnRecord.Enabled = true;
                btnPlay.Enabled   = true;
                btnClear.Enabled  = true;
            }
        }

        // ─────────────────────────────────────────────
        //  정지
        // ─────────────────────────────────────────────
        private void btnStop_Click(object sender, EventArgs e)
        {
            if (recorder.IsRecording)
            {
                recorder.StopRecording();
                ResetRecordButton();
                btnPlay.Enabled  = true;
                btnClear.Enabled = true;
                UpdateStatus("녹화 중지됨");
                UpdateEventList();
                isModified = true;
            }

            if (player.IsPlaying)
            {
                player.StopPlaying();
                UpdateStatus("재생 중지됨");
                btnRecord.Enabled = true;
                btnPlay.Enabled   = true;
                btnClear.Enabled  = true;
            }
        }

        private void ResetRecordButton()
        {
            btnRecord.Text = "●  녹화 시작";
            btnRecord.BackColor = ModernTheme.Danger;
            btnRecord.FlatAppearance.MouseOverBackColor = ModernTheme.DangerHover;
        }

        // ─────────────────────────────────────────────
        //  초기화
        // ─────────────────────────────────────────────
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (recorder.Events != null && recorder.Events.Count > 0)
            {
                var result = MessageBox.Show("녹화된 매크로를 삭제하시겠습니까?",
                    "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    recorder.Events.Clear();
                    UpdateEventList();
                    UpdateStatus("목록 초기화됨");
                }
            }
        }

        // ─────────────────────────────────────────────
        //  ListBox — Owner Draw
        // ─────────────────────────────────────────────
        private void lstEvents_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            e.Graphics.SmoothingMode     = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            string text      = lstEvents.Items[e.Index].ToString();
            bool isSelected  = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            // 배경
            Color bgColor = isSelected ? ModernTheme.ListSelected : ModernTheme.InputBackground;
            using (var brush = new SolidBrush(bgColor))
                e.Graphics.FillRectangle(brush, e.Bounds);

            // 이벤트 타입별 왼쪽 액센트 바
            Color accentColor = ModernTheme.AccentMouse;
            if (text.Contains("Key"))   accentColor = ModernTheme.AccentKey;
            if (text.Contains("Delay")) accentColor = ModernTheme.AccentDelay;

            using (var brush = new SolidBrush(accentColor))
                e.Graphics.FillRectangle(brush,
                    e.Bounds.X, e.Bounds.Y + 6, 4, e.Bounds.Height - 12);

            // 텍스트
            Color textColor = isSelected ? ModernTheme.Primary : ModernTheme.TextPrimary;
            using (var brush = new SolidBrush(textColor))
            {
                var textRect = new RectangleF(
                    e.Bounds.X + 16, e.Bounds.Y,
                    e.Bounds.Width - 20, e.Bounds.Height);
                var sf = new StringFormat
                {
                    LineAlignment = StringAlignment.Center,
                    FormatFlags   = StringFormatFlags.NoWrap
                };
                e.Graphics.DrawString(text, e.Font, brush, textRect, sf);
            }

            // 하단 구분선
            using (var pen = new Pen(ModernTheme.Border))
                e.Graphics.DrawLine(pen,
                    e.Bounds.X + 16, e.Bounds.Bottom - 1,
                    e.Bounds.Right,  e.Bounds.Bottom - 1);
        }

        // ─────────────────────────────────────────────
        //  ListBox — 이벤트 편집 / 삭제
        // ─────────────────────────────────────────────
        private void lstEvents_DoubleClick(object sender, EventArgs e)
        {
            if (lstEvents.SelectedIndex < 0) return;

            int selectedIndex        = lstEvents.SelectedIndex;
            MacroEvent selectedEvent = recorder.Events[selectedIndex];

            using (var editForm = new MacroEventEditForm(selectedEvent))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    recorder.Events[selectedIndex] = editForm.EditedEvent;
                    UpdateEventList();
                    lstEvents.SelectedIndex = selectedIndex;
                    UpdateStatus("이벤트 수정됨");
                    isModified = true;
                }
            }
        }

        private void lstEvents_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && lstEvents.SelectedIndex >= 0)
            {
                int selectedIndex = lstEvents.SelectedIndex;
                var result = MessageBox.Show("선택한 이벤트를 삭제하시겠습니까?",
                    "확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    recorder.Events.RemoveAt(selectedIndex);
                    UpdateEventList();

                    if (recorder.Events.Count > 0)
                        lstEvents.SelectedIndex =
                            selectedIndex < recorder.Events.Count
                                ? selectedIndex
                                : recorder.Events.Count - 1;

                    UpdateStatus("이벤트 삭제됨");
                    isModified = true;
                }
            }
        }

        // ─────────────────────────────────────────────
        //  메뉴
        // ─────────────────────────────────────────────
        private void saveToolStripMenuItem_Click(object sender, EventArgs e) => SaveMacro();
        private void loadToolStripMenuItem_Click(object sender, EventArgs e) => LoadMacro();
        private void exitToolStripMenuItem_Click(object sender, EventArgs e) => Close();

        private void btnSave_Click(object sender, EventArgs e) => SaveMacro();
        private void btnLoad_Click(object sender, EventArgs e) => LoadMacro();

        // ─────────────────────────────────────────────
        //  저장 / 불러오기
        // ─────────────────────────────────────────────
        private void SaveMacro()
        {
            if (recorder.Events == null || recorder.Events.Count == 0)
            {
                MessageBox.Show("저장할 매크로가 없습니다.", "알림",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter     = "Macro Files (*.macro)|*.macro|XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                saveDialog.DefaultExt = "macro";
                saveDialog.Title      = "매크로 저장";
                saveDialog.FileName   = $"Macro_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        MacroStorage.SaveToFile(recorder.Events, saveDialog.FileName);
                        UpdateStatus($"저장 완료: {Path.GetFileName(saveDialog.FileName)}");
                        MessageBox.Show(
                            $"매크로가 저장되었습니다.\n\n파일: {saveDialog.FileName}",
                            "저장 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        isModified = false;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"저장 중 오류가 발생했습니다:\n{ex.Message}",
                            "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        UpdateStatus("저장 실패");
                    }
                }
            }
        }

        private void LoadMacro()
        {
            if (isModified)
            {
                var result = MessageBox.Show("변경된 내용이 있습니다. 저장하시겠습니까?",
                    "확인", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)         SaveMacro();
                else if (result == DialogResult.Cancel) return;
            }

            using (var openDialog = new OpenFileDialog())
            {
                openDialog.Filter     = "Macro Files (*.macro)|*.macro|XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                openDialog.DefaultExt = "macro";
                openDialog.Title      = "매크로 불러오기";

                if (openDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        List<MacroEvent> loadedEvents = MacroStorage.LoadFromFile(openDialog.FileName);
                        recorder.Events.Clear();
                        recorder.Events.AddRange(loadedEvents);
                        UpdateEventList();
                        UpdateStatus($"불러오기 완료: {Path.GetFileName(openDialog.FileName)}");
                        MessageBox.Show(
                            $"매크로를 불러왔습니다.\n\n이벤트 개수: {loadedEvents.Count}개",
                            "불러오기 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        isModified = false;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"불러오기 중 오류가 발생했습니다:\n{ex.Message}",
                            "오류", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        UpdateStatus("불러오기 실패");
                    }
                }
            }
        }

        // ─────────────────────────────────────────────
        //  상태 / 이벤트 목록 갱신
        // ─────────────────────────────────────────────
        private void UpdateStatus(string status)
        {
            lblStatus.Text = $"●  {status}";

            if      (status.Contains("녹화 중")) lblStatus.ForeColor = ModernTheme.Danger;
            else if (status.Contains("재생 중")) lblStatus.ForeColor = ModernTheme.Primary;
            else if (status.Contains("완료"))    lblStatus.ForeColor = ModernTheme.Success;
            else                                 lblStatus.ForeColor = ModernTheme.TextSecondary;
        }

        private void UpdateEventList()
        {
            lstEvents.Items.Clear();
            if (recorder.Events != null)
            {
                foreach (var evt in recorder.Events)
                    lstEvents.Items.Add(evt.ToString());
            }
            lblEventCount.Text = $"{recorder.Events?.Count ?? 0} 개";
        }

        // ─────────────────────────────────────────────
        //  폼 닫기
        // ─────────────────────────────────────────────
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isModified)
            {
                var result = MessageBox.Show("변경된 내용이 있습니다. 저장하시겠습니까?",
                    "확인", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (result == DialogResult.Yes) SaveMacro();
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
            }

            if (recorder.IsRecording) recorder.StopRecording();
            if (player.IsPlaying)     player.StopPlaying();
        }
    }
}
