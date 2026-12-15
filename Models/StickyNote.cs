using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace StickyFlow.Models
{
    public partial class TodoItem : ObservableObject
    {
        [ObservableProperty]
        private string _text = string.Empty;

        [ObservableProperty]
        private bool _isCompleted;
    }

    public partial class StickyNote : ObservableObject
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [ObservableProperty]
        private string _title = "Nový lísteček";

        [ObservableProperty]
        private string _backgroundColor = "#FFF9C4";

        [ObservableProperty]
        private bool _isPinned = false;

        [ObservableProperty]
        private double _left = 100;

        [ObservableProperty]
        private double _top = 100;

        public ObservableCollection<TodoItem> Tasks { get; set; } = new();
    }
}