using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using StickyFlow.Models;

namespace StickyFlow
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<StickyNote> Notes { get; }
        private readonly Action _onSaveRequested;
        private readonly Dictionary<string, NoteWindow> _openDesktopWindows = new();

        private Point _dragStartPoint;
        private StickyNote? _draggedNote;

        public MainWindow(ObservableCollection<StickyNote> notes, Action onSaveRequested)
        {
            InitializeComponent();
            Notes = notes;
            _onSaveRequested = onSaveRequested;
            DataContext = this;

            // Při startu obnovit lístečky, které byly vytažené na plochu
            foreach (var note in Notes.Where(n => n.IsDetachedToDesktop))
            {
                OpenDesktopWindow(note);
            }

            Closing += (_, _) => _onSaveRequested();
        }

        private void AddNote_Click(object sender, RoutedEventArgs e)
        {
            var note = new StickyNote
            {
                Title = "Nový lísteček",
                BackgroundColor = "#FFF9C4",
                Left = Left + 60,
                Top = Top + 60
            };
            Notes.Add(note);
            _onSaveRequested();
        }

        private void DeleteNote_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { Tag: StickyNote note })
            {
                DeleteNote(note);
            }
        }

        private void DeleteNote(StickyNote note)
        {
            if (_openDesktopWindows.TryGetValue(note.Id, out var win))
            {
                _openDesktopWindows.Remove(note.Id);
                win.Close();
            }

            Notes.Remove(note);
            _onSaveRequested();
        }

        private void DetachNote_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { Tag: StickyNote note })
            {
                DetachToDesktop(note);
            }
        }

        private void ReturnToBoard_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { Tag: StickyNote note })
            {
                ReturnToBoard(note);
            }
        }

        private void DetachToDesktop(StickyNote note, Point? screenPosition = null)
        {
            note.IsDetachedToDesktop = true;
            if (screenPosition.HasValue)
            {
                note.Left = screenPosition.Value.X - 40;
                note.Top = screenPosition.Value.Y - 20;
            }
            _onSaveRequested();
            OpenDesktopWindow(note);
        }

        private void ReturnToBoard(StickyNote note)
        {
            note.IsDetachedToDesktop = false;
            if (_openDesktopWindows.TryGetValue(note.Id, out var win))
            {
                _openDesktopWindows.Remove(note.Id);
                win.Close();
            }
            _onSaveRequested();
        }

        private void OpenDesktopWindow(StickyNote note)
        {
            if (_openDesktopWindows.TryGetValue(note.Id, out var existing))
            {
                existing.Activate();
                return;
            }

            var win = new NoteWindow(
                note,
                onSave: _onSaveRequested,
                onDelete: DeleteNote,
                onNew: () => AddNote_Click(this, new RoutedEventArgs()),
                onReturnToBoard: ReturnToBoard
            );

            _openDesktopWindows[note.Id] = win;
            win.Closed += (_, _) => _openDesktopWindows.Remove(note.Id);
            win.Show();
        }

        private void CardHeader_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (IsClickInsideTextBox(e.OriginalSource as DependencyObject))
                return;

            if (sender is FrameworkElement { Tag: StickyNote note })
            {
                _dragStartPoint = e.GetPosition(this);
                _draggedNote = note;
            }
        }

        private void CardHeader_MouseMove(object sender, MouseEventArgs e)
        {
            if (_draggedNote is null || e.LeftButton != MouseButtonState.Pressed)
            {
                _draggedNote = null;
                return;
            }

            Point current = e.GetPosition(this);
            Vector diff = current - _dragStartPoint;

            // Jakmile uživatel táhne kartu směrem ven za okraj okna tabule, vytáhne se na plochu
            bool outsideWindow =
                current.X < 0 || current.Y < 0 ||
                current.X > ActualWidth || current.Y > ActualHeight;

            if (outsideWindow && (Math.Abs(diff.X) > 15 || Math.Abs(diff.Y) > 15))
            {
                var screenPos = PointToScreen(current);
                var noteToDetach = _draggedNote;
                _draggedNote = null;

                DetachToDesktop(noteToDetach, screenPos);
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

        private void BoardNewTask_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && sender is TextBox tb && tb.Tag is StickyNote note)
            {
                if (!string.IsNullOrWhiteSpace(tb.Text))
                {
                    note.Tasks.Add(new TodoItem { Text = tb.Text.Trim() });
                    tb.Clear();
                    _onSaveRequested();
                }
            }
        }

        private void RemoveTask_Click(object sender, RoutedEventArgs e)
        {
            if (sender is FrameworkElement { Tag: TodoItem item })
            {
                foreach (var note in Notes)
                {
                    if (note.Tasks.Remove(item))
                    {
                        _onSaveRequested();
                        break;
                    }
                }
            }
        }

        private void Color_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button { Tag: string color, DataContext: StickyNote note })
            {
                note.BackgroundColor = color;
                _onSaveRequested();
            }
        }

        private void SaveOnEdit(object sender, RoutedEventArgs e) => _onSaveRequested();
    }
}