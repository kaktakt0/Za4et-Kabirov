using System;

namespace NotesApp
{
    public class Note
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = "";
        public string Text { get; set; } = "";
        public DateTime ReminderDateTime { get; set; } = DateTime.Now.AddHours(1);
        public string Priority { get; set; } = "Средний"; // Высокий / Средний / Низкий
        public bool IsDone { get; set; } = false;
        public bool ReminderFired { get; set; } = false;
    }
}
