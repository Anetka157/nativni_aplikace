using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using StickyFlow.Models;

namespace StickyFlow
{
    public partial class NoteWindow
    {
        public StickyNote Note { get; }
        private readonly Action _onSaveRequested;
        private readonly Action<StickyNote> _onDeleteRequested;
        private readonly Action _onNewNoteRequested;
        private readonly Action<StickyNote> _onReturnToBoard;

        public NoteWindow(
            StickyNote note,
            Action onSave,
            Action<StickyNote> onDelete,
            Action onNew,
            Action<StickyNote> onReturnToBoard)
        {
            InitializeComponent();
            Note = note;
            DataContext = Note;
            _onSaveRequested = onSave;
            _onDeleteRequested = onDelete;
            _onNewNoteRequested = onNew;
            _onReturnToBoard = onReturnToBoard;

            Topmost = Note.IsPinned;
            UpdatePinVisual();

            Deactivated += (_, _) => _onSaveRequested();
            Closing += (_, _) => _onSaveRequested();
        }

        private void Header_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Left || e.LeftButton != MouseButtonState.Pressed)
                return;

            if (IsClickInsideTextBox(e.OriginalSource as DependencyObject))
                return;

            try
            {
                DragMove();
                _onSaveRequested();
            }
            catch (InvalidOperationException)
            {
            }
        }

        private static bool IsClickInsideTextBox(DependencyObject? source)
        {
            while (source != null)
            {
                if (source is TextBox)
                    return true;
                source = VisualTreeHelper.GetParent(source);
            }
            return false;
        }

        private void Pin_Click(object sender, RoutedEventArgs e)
        {
            Topmost = !Topmost;
            Note.IsPinned = Topmost;
            UpdatePinVisual();
            _onSaveRequested();
        }

        private void UpdatePinVisual()
        {
            if (PinIcon is null)
                return;

            PinIcon.Opacity = Topmost ? 1.0 : 0.35;
            if (PinButton is not null)
            {
                PinButton.Background = Topmost
                    ? new SolidColorBrush(Color.FromArgb(65, 0, 0, 0))
                    : Brushes.Transparent;
            }
        }

        private void ReturnToBoard_Click(object sender, RoutedEventArgs e) => _onReturnToBoard(Note);

        private void NewNote_Click(object sender, RoutedEventArgs e) => _onNewNoteRequested();

        private void DeleteNote_Click(object sender, RoutedEventArgs e)
        {
            _onDeleteRequested(Note);
        }

        private void NewTaskBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && !string.IsNullOrWhiteSpace(NewTaskBox.Text))
            {
                Note.Tasks.Add(new TodoItem { Text = NewTaskBox.Text.Trim() });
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