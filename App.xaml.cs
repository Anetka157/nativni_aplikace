using System.Windows;
using StickyFlow.Models;
using StickyFlow.Services;

namespace StickyFlow
{
    public partial class App : Application
    {
        private readonly StorageService _storage = new();
        private List<StickyNote> _notes = new();

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            try
            {
                _notes = _storage.LoadNotes();

                if (_notes.Count == 0)
                {
                    CreateNewNote();
                }
                else
                {
                    foreach (var note in _notes) OpenNoteWindow(note);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString(), "Chyba při startu StickyFlow", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
            }
        }

        private void CreateNewNote()
        {
            var note = new StickyNote();
            _notes.Add(note);
            SaveAll();
            OpenNoteWindow(note);
        }

        private void OpenNoteWindow(StickyNote note)
        {
            var win = new NoteWindow(note, SaveAll, DeleteNote, CreateNewNote);
            win.Show();
        }

        private void DeleteNote(StickyNote note)
        {
            _notes.Remove(note);
            SaveAll();
            if (_notes.Count == 0) Shutdown();
        }

        private void SaveAll() => _storage.SaveNotes(_notes);
    }
}