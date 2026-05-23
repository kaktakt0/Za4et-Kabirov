using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace NotesApp
{
    public class Form1 : Form
    {
        private DataGridView dgv;
        private Button btnAdd, btnEdit, btnDelete, btnDeleteDone, btnRefresh;
        private ComboBox cboPriorityFilter;
        private CheckBox chkOnlyUndone;
        private TextBox txtSearch;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblTime, lblCount, lblFile;
        private System.Windows.Forms.Timer timerReminder;
        private System.Windows.Forms.Timer timerClock;
        private Label lblFilterPriority, lblSearch;
        private Panel panelTop, panelFilter;

        private List<Note> _notes = new List<Note>();

        public Form1()
        {
            InitForm();
            LoadNotes();
            Logger.Log("Запуск приложения.");
        }

        private void InitForm()
        {
            this.Text = "Менеджер заметок";
            this.Size = new Size(870, 560);
            this.MinimumSize = new Size(700, 450);
            this.StartPosition = FormStartPosition.CenterScreen;

            // ---- панель кнопок сверху ----
            panelTop = new Panel() { Dock = DockStyle.Top, Height = 45, Padding = new Padding(5) };

            btnAdd = new Button() { Text = "Добавить", Width = 100, Left = 5, Top = 8 };
            btnEdit = new Button() { Text = "Редактировать", Width = 110, Left = 112, Top = 8 };
            btnDelete = new Button() { Text = "Удалить", Width = 90, Left = 230, Top = 8 };
            btnDeleteDone = new Button() { Text = "Удалить выполненные", Width = 155, Left = 327, Top = 8 };
            btnRefresh = new Button() { Text = "Обновить список", Width = 120, Left = 489, Top = 8 };

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnDeleteDone.Click += BtnDeleteDone_Click;
            btnRefresh.Click += (s, e) => LoadNotes();

            panelTop.Controls.AddRange(new Control[] { btnAdd, btnEdit, btnDelete, btnDeleteDone, btnRefresh });

            // ---- панель фильтров ----
            panelFilter = new Panel() { Dock = DockStyle.Top, Height = 40, Padding = new Padding(5) };

            lblFilterPriority = new Label() { Text = "Приоритет:", Left = 5, Top = 12, Width = 65, AutoSize = true };
            cboPriorityFilter = new ComboBox()
            {
                Left = 73, Top = 8, Width = 110,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboPriorityFilter.Items.AddRange(new[] { "Все", "Высокий", "Средний", "Низкий" });
            cboPriorityFilter.SelectedIndex = 0;
            cboPriorityFilter.SelectedIndexChanged += (s, e) => RefreshGrid();

            chkOnlyUndone = new CheckBox() { Text = "Только невыполненные", Left = 195, Top = 11, Width = 170 };
            chkOnlyUndone.CheckedChanged += (s, e) => RefreshGrid();

            lblSearch = new Label() { Text = "Поиск:", Left = 375, Top = 12, Width = 45, AutoSize = true };
            txtSearch = new TextBox() { Left = 420, Top = 8, Width = 200 };
            txtSearch.TextChanged += (s, e) => RefreshGrid();

            panelFilter.Controls.AddRange(new Control[]
            {
                lblFilterPriority, cboPriorityFilter,
                chkOnlyUndone,
                lblSearch, txtSearch
            });

            // ---- DataGridView ----
            dgv = new DataGridView()
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = SystemColors.Window
            };
            dgv.DoubleClick += BtnEdit_Click;

            dgv.Columns.Add(new DataGridViewTextBoxColumn() { Name = "colTitle", HeaderText = "Название", FillWeight = 35 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn() { Name = "colReminder", HeaderText = "Напоминание", FillWeight = 22 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn() { Name = "colPriority", HeaderText = "Приоритет", FillWeight = 18 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn() { Name = "colStatus", HeaderText = "Статус", FillWeight = 15 });

            // ---- статусбар ----
            statusStrip = new StatusStrip();
            lblTime = new ToolStripStatusLabel("Время: ...");
            lblCount = new ToolStripStatusLabel("Заметок: 0");
            lblFile = new ToolStripStatusLabel("Файл: ...");
            var sep1 = new ToolStripSeparator();
            var sep2 = new ToolStripSeparator();
            statusStrip.Items.AddRange(new ToolStripItem[] { lblTime, sep1, lblCount, sep2, lblFile });

            // ---- таймеры ----
            timerReminder = new System.Windows.Forms.Timer() { Interval = 60000 }; // каждую минуту
            timerReminder.Tick += TimerReminder_Tick;
            timerReminder.Start();

            timerClock = new System.Windows.Forms.Timer() { Interval = 1000 };
            timerClock.Tick += (s, e) => lblTime.Text = "Время: " + DateTime.Now.ToString("HH:mm:ss");
            timerClock.Start();

            // ---- добавляем на форму ----
            this.Controls.Add(dgv);
            this.Controls.Add(panelFilter);
            this.Controls.Add(panelTop);
            this.Controls.Add(statusStrip);
        }

        private void LoadNotes()
        {
            _notes = NotesManager.Load();
            RefreshGrid();
            lblFile.Text = "Файл: " + System.IO.Path.GetFullPath(NotesManager.DataFile);
        }

        private void RefreshGrid()
        {
            dgv.Rows.Clear();

            var filtered = _notes.AsEnumerable();

            string pf = cboPriorityFilter.SelectedItem?.ToString();
            if (pf != null && pf != "Все")
                filtered = filtered.Where(n => n.Priority == pf);

            if (chkOnlyUndone.Checked)
                filtered = filtered.Where(n => !n.IsDone);

            string search = txtSearch.Text.Trim().ToLower();
            if (!string.IsNullOrEmpty(search))
                filtered = filtered.Where(n => n.Title.ToLower().Contains(search));

            foreach (var note in filtered)
            {
                int rowIdx = dgv.Rows.Add(
                    note.Title,
                    note.ReminderDateTime.ToString("dd.MM.yyyy HH:mm"),
                    note.Priority,
                    note.IsDone ? "Выполнено" : "Не выполнено"
                );

                var row = dgv.Rows[rowIdx];
                row.Tag = note.Id;

                // цветовая индикация срочности
                if (note.IsDone)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(220, 235, 220); // зеленоватый
                }
                else
                {
                    var diff = note.ReminderDateTime - DateTime.Now;
                    if (diff.TotalMinutes < 0)
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200); // просрочено - красный
                    else if (diff.TotalHours < 1)
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 180); // скоро - оранжевый
                    else if (note.Priority == "Высокий")
                        row.DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 200); // желтоватый
                }
            }

            lblCount.Text = $"Заметок: {dgv.Rows.Count}";
        }

        private Note GetSelectedNote()
        {
            if (dgv.CurrentRow == null) return null;
            var id = (Guid)dgv.CurrentRow.Tag;
            return _notes.FirstOrDefault(n => n.Id == id);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using (var f2 = new Form2())
            {
                if (f2.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    _notes.Add(f2.Result);
                    NotesManager.Save(_notes);
                    Logger.Log($"Добавлена заметка: '{f2.Result.Title}', приоритет: {f2.Result.Priority}, напоминание: {f2.Result.ReminderDateTime}");
                    RefreshGrid();
                }
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            var note = GetSelectedNote();
            if (note == null)
            {
                MessageBox.Show("Выберите заметку для редактирования.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string oldInfo = $"'{note.Title}', {note.Priority}, {note.ReminderDateTime}, IsDone={note.IsDone}";

            using (var f2 = new Form2(note))
            {
                if (f2.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    int idx = _notes.IndexOf(note);
                    _notes[idx] = f2.Result;
                    NotesManager.Save(_notes);
                    Logger.Log($"Редактирование заметки. Было: {oldInfo}. Стало: '{f2.Result.Title}', {f2.Result.Priority}, {f2.Result.ReminderDateTime}, IsDone={f2.Result.IsDone}");
                    RefreshGrid();
                }
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            var note = GetSelectedNote();
            if (note == null)
            {
                MessageBox.Show("Выберите заметку для удаления.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var res = MessageBox.Show($"Удалить заметку '{note.Title}'?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == System.Windows.Forms.DialogResult.Yes)
            {
                Logger.Log($"Удалена заметка: '{note.Title}', {note.Priority}, {note.ReminderDateTime}");
                _notes.Remove(note);
                NotesManager.Save(_notes);
                RefreshGrid();
            }
        }

        private void BtnDeleteDone_Click(object sender, EventArgs e)
        {
            int cnt = _notes.Count(n => n.IsDone);
            if (cnt == 0)
            {
                MessageBox.Show("Нет выполненных заметок.", "Информация", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var res = MessageBox.Show($"Удалить {cnt} выполненных заметок?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == System.Windows.Forms.DialogResult.Yes)
            {
                Logger.Log($"Удалены все выполненные заметки ({cnt} шт.)");
                _notes.RemoveAll(n => n.IsDone);
                NotesManager.Save(_notes);
                RefreshGrid();
            }
        }

        private void TimerReminder_Tick(object sender, EventArgs e)
        {
            foreach (var note in _notes)
            {
                if (!note.IsDone && !note.ReminderFired &&
                    note.ReminderDateTime <= DateTime.Now)
                {
                    note.ReminderFired = true;
                    Logger.Log($"НАПОМИНАНИЕ сработало: '{note.Title}'");
                    NotesManager.Save(_notes);
                    MessageBox.Show($"Напоминание: {note.Title}", "Напоминание",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RefreshGrid();
                }
            }
        }
    }
}
