using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using Newtonsoft.Json;
using StickyFlow.Models;

namespace StickyFlow
{
    public partial class App : Application
    {
        private readonly string _dataFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "StickyFlow",
            "notes.json"
        );

        private ObservableCollection<StickyNote> _notes = new();

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var loaded = LoadNotes();
            _notes = new ObservableCollection<StickyNote>(loaded);

            if (_notes.Count == 0)
            {
                _notes.Add(new StickyNote { Title = "Vítej na tabuli!" });
                SaveAll();
            }

            var mainWindow = new MainWindow(_notes, SaveAll);
            MainWindow = mainWindow;
            mainWindow.Show();
        }

        private List<StickyNote> LoadNotes()
        {
            try
            {
                if (!File.Exists(_dataFilePath))
                    return new List<StickyNote>();

                var json = File.ReadAllText(_dataFilePath);
                return JsonConvert.DeserializeObject<List<StickyNote>>(json) ?? new List<StickyNote>();
            }
            catch
            {
                return new List<StickyNote>();
            }
        }

        private void SaveAll()
        {
            try
            {
                var dir = Path.GetDirectoryName(_dataFilePath);
                if (!string.IsNullOrEmpty(dir))
                    Directory.CreateDirectory(dir);

                var json = JsonConvert.SerializeObject(_notes.ToList(), Formatting.Indented);
                File.WriteAllText(_dataFilePath, json);
            }
            catch
            {
                // Ignorovat dočasný zámek souboru při rychlém ukládání
            }
        }
    }
}