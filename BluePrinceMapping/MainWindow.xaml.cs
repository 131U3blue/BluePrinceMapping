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
            _viewModel.InitialiseContext(_context);
            
            DataContext = _viewModel;
            ApplyDoors();
        }

        protected void MapNode_Clicked(object sender, MouseButtonEventArgs e)
        {
            if(sender is Border border && border.DataContext is Node node)
            {
                if(node != _viewModel.SelectedNode)
                    comboRoomSelection.SelectedIndex = -1;

                _viewModel.SelectedNode = node;
            }
        }

        protected void CreateRoom_Clicked(object sender, EventArgs e)
        {
            _viewModel.PlaceRoom();
            _context.SaveChanges();
        }

        protected void SaveNodeNotes_Clicked(object sender, EventArgs e)
        {
            var notes = txtNodeNotes.Text;
            if (_viewModel.SelectedNode is null)
                return;

            foreach (var entry in _context.ChangeTracker.Entries())
                Debug.WriteLine($"{entry.Entity.GetType().Name}: {entry.State}");

            _viewModel.SelectedNode.Notes = notes;
            _context.SaveNodeNotes(_viewModel.SelectedNode);
        }

        protected void comboRoomSelection_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (sender is ComboBox comboBox && comboBox.SelectedItem is Room selectedRoom)
            {
                _viewModel.SelectedRoom = selectedRoom;
            }
            else
            {
                _viewModel.SelectedRoom = null;
            }
            ApplyDoors();
        }

        protected void RotationButton_Clicked(object sender, MouseButtonEventArgs e)
        {
            if(sender is Grid rotationButton)
            {
                var direction = rotationButton.Tag.ToString();
                if (string.IsNullOrWhiteSpace(direction))
                    return;
                Models.Rotation rotation = _viewModel.Rotation;
                switch (direction)
                {
                    case "Right":
                        rotation = Models.Rotation.Degrees90;
                        break;

                    case "Left":
                        rotation = Models.Rotation.Degrees270;
                        break;

                    default:
                        return;
                }

                _viewModel.RotateExampleRoom(rotation);
                ApplyDoors();
            }
        }

        private void ApplyDoors()
        {
            NorthDoor.Visibility = _viewModel.Orientation.HasFlag(CardinalDirection.North) ? Visibility.Visible : Visibility.Collapsed;
            EastDoor.Visibility = _viewModel.Orientation.HasFlag(CardinalDirection.East) ? Visibility.Visible : Visibility.Collapsed;
            SouthDoor.Visibility = _viewModel.Orientation.HasFlag(CardinalDirection.South) ? Visibility.Visible : Visibility.Collapsed;
            WestDoor.Visibility = _viewModel.Orientation.HasFlag(CardinalDirection.West) ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}