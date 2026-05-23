using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Text;

namespace NotesApp
{
    public static class NotesManager
    {
        public static readonly string DataFile = "notes.json";

        public static List<Note> Load()
        {
            if (!File.Exists(DataFile))
            {
                Logger.Log("Файл данных не найден, создан пустой список.");
                return new List<Note>();
            }

            try
            {
                var ser = new DataContractJsonSerializer(typeof(List<Note>));
                using (var fs = new FileStream(DataFile, FileMode.Open))
                {
                    var notes = (List<Note>)ser.ReadObject(fs);
                    Logger.Log($"Загружено заметок: {notes.Count} из файла {DataFile}");
                    return notes;
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"ОШИБКА загрузки: {ex.Message}");
                return new List<Note>();
            }
        }

        public static void Save(List<Note> notes)
        {
            try
            {
                var ser = new DataContractJsonSerializer(typeof(List<Note>));
                using (var fs = new FileStream(DataFile, FileMode.Create))
                {
                    ser.WriteObject(fs, notes);
                }
            }
            catch (Exception ex)
            {
                Logger.Log($"ОШИБКА сохранения: {ex.Message}");
            }
        }
    }
}
