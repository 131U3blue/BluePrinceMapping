using BluePrinceMapping.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace BluePrinceMapping.ViewModels
{
    class MainWindowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public Map CurrentMap { get; set; }
        public ObservableCollection<Room> AvailableRooms { get; set; }

        private Node? _selectedNode;
        public Node? SelectedNode
        {
            get => _selectedNode;
            set
            {
                _selectedNode = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedNode)));
            }
        }

        private Room? _selectedRoom;
        public Room? SelectedRoom
        {
            get => _selectedRoom;
            set
            {
                _selectedRoom = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedRoom)));
            }
        }
    }
}
