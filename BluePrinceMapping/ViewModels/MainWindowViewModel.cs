using BluePrinceMapping.Models;
using BluePrinceMapping.Models.MapContext;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Windows.Media.Imaging;

namespace BluePrinceMapping.ViewModels
{
    public class MainWindowViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        private Map? _currentMap;
        public Map CurrentMap 
        {
            get => _currentMap;
            set
            {
                _currentMap = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CurrentMap)));
            }
        }
        public ObservableCollection<Room> AvailableRooms { get; set; }

        private Node? _selectedNode;
        public Node? SelectedNode
        {
            get => _selectedNode;
            set
            {
                if (_selectedNode == value)
                    return;

                if (_selectedNode is not null)
                    _selectedNode.IsSelected = false;

                _selectedNode = value;

                if (_selectedNode is not null)
                    _selectedNode.IsSelected = true;

                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedNode)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowNewRoomForm)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowExistingRoomForm)));
            }
        }

        private Room? _selectedRoom;
        public Room? SelectedRoom
        {
            get => _selectedRoom;
            set
            {
                _selectedRoom = value;
                _orientation = _selectedRoom is null ? CardinalDirection.None : _selectedRoom.BaseDoorDirection;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedRoom)));
            }
        }

        public bool ShowNewRoomForm => SelectedNode is not null && SelectedNode.IsAccessible && SelectedNode.Room is null;
        public bool ShowExistingRoomForm => SelectedNode is not null && SelectedNode.Room is not null;

        private CardinalDirection _orientation;
        public CardinalDirection Orientation
        {
            get => _orientation;
            set
            {
                _orientation = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Orientation)));
            }
        }

        private Models.Rotation _rotation;
        public Models.Rotation Rotation
        {
            get => _rotation;
            set
            {
                _rotation = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Rotation)));
            }
        }

        public void RotateExampleRoom(Models.Rotation rotation)
        {
            try
            {
                var doors = (int)Orientation;
                var rotations = (int)rotation;

                //Push bits left r times and Bitwise OR with the bits pushed right 4 (-)r times for those doors rotated beyond North again.
                //Only keep any 1s remaining in the last 4 bits using a bitwise AND
                Orientation = (CardinalDirection)(((doors << rotations) | (doors >> (4 - rotations))) & 0b1111);
                Rotation = (Models.Rotation)(((int)Rotation + (int)rotation) % 4);
                return;
            }

            catch (Exception ex)
            {
                //Log exception here
                //Display error?
            }
        }

        internal void InitialiseContext(MapContext context)
        {
            CurrentMap = context.Maps
                .Include(m => m.Nodes)
                .ThenInclude(n => n.Room)
                .ThenInclude(r => r.Colour)
                .OrderByDescending(m => m.Day)
                .First();

            if (CurrentMap is null)
            {
                CurrentMap = new Map();
                context.Maps.Add(CurrentMap);
            }

            //Assign starting rooms to relevant nodes
            var roomDict = context.Rooms.ToDictionary(r => r.Id);
            foreach (var node in CurrentMap.Nodes)
                if (node.RoomId.HasValue && roomDict.TryGetValue(node.RoomId.Value, out var room))
                    node.PlaceRoom(room);

            CurrentMap.CalculateNodeAccessibilities();
            SelectedNode = CurrentMap.Nodes.First(n => n.Rank == 8 && n.Column == 2);
            AvailableRooms = new ObservableCollection<Room>(context.Rooms.Include(r => r.Colour).OrderBy(r => r.Colour.Id).ThenBy(r => r.Name).ToList());

            context.SaveChanges();
        }

        public void PlaceRoom()
        {
            if(SelectedNode is null || SelectedRoom is null)
                return;

            SelectedNode.PlaceRoom(this);
            SelectedNode = SelectedNode;
        }

        internal void ResetSelectedRoomAndNode()
        {
            Rotation = Models.Rotation.Degrees0;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedNode)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedRoom)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowNewRoomForm)));
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ShowExistingRoomForm)));
        }
    }
}
