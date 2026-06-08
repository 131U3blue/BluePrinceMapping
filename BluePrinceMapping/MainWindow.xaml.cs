using BluePrinceMapping.CustomControls;
using BluePrinceMapping.Models;
using BluePrinceMapping.Models.MapContext;
using BluePrinceMapping.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BluePrinceMapping
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private readonly MapContext _context = new MapContext();
        private MainWindowViewModel _viewModel = new MainWindowViewModel();
        public MainWindow()
        {
            InitializeComponent();

            _viewModel.CurrentMap = _context.Maps
                .Include(m => m.Nodes)
                .ThenInclude(n => n.Room)
                .ThenInclude(r => r.Colour)
                .OrderByDescending(m => m.Day)
                .First();

            //Trace.WriteLine("Applied: " + string.Join(", ", _context.Database.GetAppliedMigrations()));
            //Trace.WriteLine("Pending: " + string.Join(", ", _context.Database.GetPendingMigrations()));
            //Trace.WriteLine(_context.Database.GetConnectionString());

            if (_viewModel.CurrentMap is null)
            {
                _viewModel.CurrentMap = new Map();
                _viewModel.CurrentMap.InitializeDefaultNodes();
                _context.Maps.Add(_viewModel.CurrentMap);
            }


            //For some reason I'm getting dupes - for now I'll just Distinct them
            var distinct = _viewModel.CurrentMap.Nodes.GroupBy(n => new { n.Day, n.Column, n.Rank } ).Select(g => g.First()).ToList();
            var nodes = _viewModel.CurrentMap.Nodes; // ObservableCollection<Node>
            nodes.Clear();
            foreach (var n in distinct)
                nodes.Add(n);

            //Assign starting rooms to relevant nodes
            var roomDict = _context.Rooms.ToDictionary(r => r.Id);
            foreach (var node in _viewModel.CurrentMap.Nodes)
                if (node.RoomId.HasValue && roomDict.TryGetValue(node.RoomId.Value, out var room))
                    node.Room = room;

            LogMapBuilding();

            _viewModel.CurrentMap.CalculateNodeAccessibilities();

            _viewModel.AvailableRooms = new ObservableCollection<Room>(_context.Rooms.Include(r => r.Colour).OrderBy(r => r.Colour.Id).ThenBy(r => r.Name).ToList());
            foreach (var room in _viewModel.AvailableRooms)
            {
                Trace.WriteLine(
                    $"{room.Name} ColourId={room.ColourId} Colour={(room.Colour?.Name ?? "NULL")}");
            }
            DataContext = _viewModel;
            _context.SaveChanges();
        }

        private void LogMapBuilding()
        {
            Trace.WriteLine($"Nodes.Count = {_viewModel.CurrentMap.Nodes.Count}");
            for (int i = 0; i < _viewModel.CurrentMap.Nodes.Count; i++)
            {
                var n = _viewModel.CurrentMap.Nodes[i];
                Trace.WriteLine($"#{i} Node.Id=({n.Rank}:{n.Column}) RoomId={n.RoomId} RoomName={n.Room?.Name}");
            }
            Trace.WriteLine("Distinct RoomIds: " + string.Join(", ",
                _viewModel.CurrentMap.Nodes.Select(n => n.RoomId).Where(id => id.HasValue).Select(id => id!.Value).Distinct()));
        }

        protected void MapNode_Clicked(object sender, MouseButtonEventArgs e)
        {
            if(sender is RoomBox roomBox && roomBox.Node is not null)
            {
                var node = roomBox.Node;
                _viewModel.SelectedNode = node;
                if (node.IsAccessible && node.Room is null)
                {
                    //Show options for adding a room
                    newRoomForm.Visibility = Visibility.Visible;
                    existingRoomForm.Visibility = Visibility.Collapsed;
                }

                //Show notes/details for the node

                if(node.Room is not null)
                {
                    //If Room exists, show Room notes/details
                    newRoomForm.Visibility = Visibility.Collapsed;
                    existingRoomForm.Visibility = Visibility.Visible;
                }
            }
        }

        protected void Node_SaveChanges(object sender, EventArgs e)
        {

        }

        protected void comboRoomSelection_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.SelectedItem is Room selectedRoom)
            {
                _viewModel.SelectedRoom = selectedRoom;                
            }
        }
    }
}