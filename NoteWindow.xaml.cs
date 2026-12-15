using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using StickyFlow.Models;

namespace StickyFlow
{
    public partial class NoteWindow
    {
        public StickyNote Note { get; }
        private readonly Action _onSaveRequested;
        private readonly Action<StickyNote> _onDeleteRequested;
        private readonly Action _onNewNoteRequested;

        public NoteWindow(StickyNote note, Action onSave, Action<StickyNote> onDelete, Action onNew)
        {
            InitializeComponent();
            Note = note;
            DataContext = Note;
            _onSaveRequested = onSave;
            _onDeleteRequested = onDelete;
            _onNewNoteRequested = onNew;

            LocationChanged += (_, _) => _onSaveRequested();
        }

        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed) DragMove();
        }

        private void Pin_Click(object sender, RoutedEventArgs e)
        {
            Note.IsPinned = !Note.IsPinned;
            _onSaveRequested();
        }

        private void NewNote_Click(object sender, RoutedEventArgs e) => _onNewNoteRequested();

        private void DeleteNote_Click(object sender, RoutedEventArgs e)
        {
            _onDeleteRequested(Note);
            Close();
        }

        private void NewTaskBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !string.IsNullOrWhiteSpace(NewTaskBox.Text))
            {
                Note.Tasks.Add(new TodoItem { Text = NewTaskBox.Text });
                NewTaskBox.Clear();
                _onSaveRequested();
            }
        }

        private void RemoveTask_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { Tag: TodoItem item })
            {
                Note.Tasks.Remove(item);
                _onSaveRequested();
            }
        }

        private void Color_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button { Tag: string color })
            {
                Note.BackgroundColor = color;
                _onSaveRequested();
            }
        }
    }
}