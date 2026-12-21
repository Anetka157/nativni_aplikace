using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace StickyFlow.Models
{
    public class TodoItem : INotifyPropertyChanged
    {
        private string _text = string.Empty;
        private bool _isCompleted;

        public string Text
        {
            get => _text;
            set { _text = value; OnPropertyChanged(); }
        }

        public bool IsCompleted
        {
            get => _isCompleted;
            set { _isCompleted = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }

    public class StickyNote : INotifyPropertyChanged
    {
        private string _id = Guid.NewGuid().ToString();
        private string _title = "Nový lísteček";
        private string _backgroundColor = "#FFF9C4";
        private double _left = 120;
        private double _top = 120;
        private bool _isPinned;
        private bool _isDetachedToDesktop;

        public string Id
        {
            get => _id;
            set { _id = value; OnPropertyChanged(); }
        }

        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(); }
        }

        public string BackgroundColor
        {
            get => _backgroundColor;
            set { _backgroundColor = value; OnPropertyChanged(); }
        }

        public double Left
        {
            get => _left;
            set { _left = value; OnPropertyChanged(); }
        }

        public double Top
        {
            get => _top;
            set { _top = value; OnPropertyChanged(); }
        }

        public bool IsPinned
        {
            get => _isPinned;
            set { _isPinned = value; OnPropertyChanged(); }
        }

        public bool IsDetachedToDesktop
        {
            get => _isDetachedToDesktop;
            set { _isDetachedToDesktop = value; OnPropertyChanged(); }
        }

        public ObservableCollection<TodoItem> Tasks { get; set; } = new();

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}