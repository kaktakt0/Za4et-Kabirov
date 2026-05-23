using System;
using System.Drawing;
using System.Windows.Forms;

namespace NotesApp
{
    public class Form2 : Form
    {
        public Note Result { get; private set; }

        private TextBox txtTitle;
        private DateTimePicker dtpReminder;
        private ComboBox cboPriority;
        private CheckBox chkDone;
        private TextBox txtText;
        private Button btnSave;
        private Button btnCancel;
        private Label lblTitle, lblReminder, lblPriority, lblText;

        private Note _editNote; // если редактируем

        public Form2(Note noteToEdit = null)
        {
            _editNote = noteToEdit;
            InitForm();

            if (_editNote != null)
            {
                // заполняем поля
                txtTitle.Text = _editNote.Title;
                dtpReminder.Value = _editNote.ReminderDateTime;
                cboPriority.SelectedItem = _editNote.Priority;
                chkDone.Checked = _editNote.IsDone;
                txtText.Text = _editNote.Text;
                this.Text = "Редактировать заметку";
            }
        }

        private void InitForm()
        {
            this.Text = "Новая заметка";
            this.Size = new Size(420, 380);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;

            int y = 15;

            lblTitle = new Label() { Text = "Название:*", Left = 15, Top = y, Width = 120 };
            txtTitle = new TextBox() { Left = 145, Top = y, Width = 240 };
            y += 35;

            lblReminder = new Label() { Text = "Напоминание:", Left = 15, Top = y, Width = 120 };
            dtpReminder = new DateTimePicker()
            {
                Left = 145, Top = y, Width = 240,
                Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd.MM.yyyy HH:mm",
                ShowUpDown = false,
                Value = DateTime.Now.AddHours(1)
            };
            y += 35;

            lblPriority = new Label() { Text = "Приоритет:", Left = 15, Top = y, Width = 120 };
            cboPriority = new ComboBox()
            {
                Left = 145, Top = y, Width = 240,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cboPriority.Items.AddRange(new[] { "Высокий", "Средний", "Низкий" });
            cboPriority.SelectedIndex = 1;
            y += 35;

            chkDone = new CheckBox() { Text = "Выполнено", Left = 145, Top = y };
            y += 35;

            lblText = new Label() { Text = "Описание:", Left = 15, Top = y, Width = 120 };
            txtText = new TextBox()
            {
                Left = 145, Top = y, Width = 240, Height = 80,
                Multiline = true, ScrollBars = ScrollBars.Vertical
            };
            y += 90;

            btnSave = new Button() { Text = "Сохранить", Left = 145, Top = y, Width = 110 };
            btnCancel = new Button() { Text = "Отмена", Left = 270, Top = y, Width = 110 };

            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => { this.DialogResult = DialogResult.Cancel; this.Close(); };

            this.Controls.AddRange(new Control[]
            {
                lblTitle, txtTitle,
                lblReminder, dtpReminder,
                lblPriority, cboPriority,
                chkDone,
                lblText, txtText,
                btnSave, btnCancel
            });
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Название не может быть пустым!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Logger.Log("ОШИБКА: попытка сохранить заметку с пустым названием.");
                return;
            }

            // предупреждение если дата в прошлом — но разрешаем сохранить
            if (dtpReminder.Value < DateTime.Now)
            {
                var res = MessageBox.Show("Дата напоминания уже прошла. Всё равно сохранить?",
                    "Предупреждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (res == DialogResult.No) return;
            }

            Result = new Note
            {
                Id = _editNote?.Id ?? Guid.NewGuid(),
                Title = txtTitle.Text.Trim(),
                Text = txtText.Text,
                ReminderDateTime = dtpReminder.Value,
                Priority = cboPriority.SelectedItem.ToString(),
                IsDone = chkDone.Checked,
                ReminderFired = _editNote?.ReminderFired ?? false
            };

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
