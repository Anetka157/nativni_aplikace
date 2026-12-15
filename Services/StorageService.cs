using System.IO;
using Newtonsoft.Json;
using StickyFlow.Models;

namespace StickyFlow.Services
{
    public class StorageService
    {
        private readonly string _filePath;

        public StorageService()
        {
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "StickyFlow");
            Directory.CreateDirectory(folder);
            _filePath = Path.Combine(folder, "notes.json");
        }

        public List<StickyNote> LoadNotes()
        {
            if (!File.Exists(_filePath)) return new List<StickyNote>();
            var json = File.ReadAllText(_filePath);
            return JsonConvert.DeserializeObject<List<StickyNote>>(json) ?? new List<StickyNote>();
        }

        public void SaveNotes(IEnumerable<StickyNote> notes)
        {
            var json = JsonConvert.SerializeObject(notes, Formatting.Indented);
            File.WriteAllText(_filePath, json);
        }
    }
}