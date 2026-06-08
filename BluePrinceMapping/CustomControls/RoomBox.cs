using BluePrinceMapping.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace BluePrinceMapping.CustomControls
{
    public class RoomBox : Control
    {
        static RoomBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(RoomBox), new FrameworkPropertyMetadata(typeof(RoomBox)));
            
        }
        public ObservableCollection<Door> Doors
        {
            get => (ObservableCollection<Door>)GetValue(DoorsProperty);
            set => SetValue(DoorsProperty, value);
        }

        public static readonly DependencyProperty DoorsProperty =
            DependencyProperty.Register(
                nameof(Doors),
                typeof(ObservableCollection<Door>),
                typeof(RoomBox),
                new PropertyMetadata(null));
        private static ObservableCollection<Door> BuildDoors(CardinalDirection direction)
        {
            var doors = new ObservableCollection<Door>();

            if (direction == 0)
                return doors;

            if (direction.HasFlag(CardinalDirection.North))
                doors.Add(new Door { Direction = DoorDirection.North });

            if (direction.HasFlag(CardinalDirection.East))
                doors.Add(new Door { Direction = DoorDirection.East });

            if (direction.HasFlag(CardinalDirection.South))
                doors.Add(new Door { Direction = DoorDirection.South });

            if (direction.HasFlag(CardinalDirection.West))
                doors.Add(new Door { Direction = DoorDirection.West });

            return doors;
        }

        public CardinalDirection CardinalDirection
        {
            get => (CardinalDirection)GetValue(CardinalDirectionProperty);
            set => SetValue(CardinalDirectionProperty, value);
        }
        public static readonly DependencyProperty CardinalDirectionProperty =
            DependencyProperty.Register(
                nameof(CardinalDirection),
                typeof(CardinalDirection),
                typeof(RoomBox),
                new PropertyMetadata((CardinalDirection)15, OnDirectionChanged));

        private static void OnDirectionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (RoomBox)d;

            control.SetValue(DoorsProperty, BuildDoors((CardinalDirection)e.NewValue));
            //control.Doors = BuildDoors((CardinalDirection)e.NewValue);
        }

        public Room? Room
        {
            get => (Room?)GetValue(RoomProperty);
            set => SetValue(RoomProperty, value);
        }
        public static readonly DependencyProperty RoomProperty =
            DependencyProperty.Register(
                nameof(Room),
                typeof(Room),
                typeof(RoomBox));

        public Node Node
        {
            get => (Node)GetValue(NodeProperty);
            set => SetValue(NodeProperty, value);
        }
        public static readonly DependencyProperty NodeProperty =
            DependencyProperty.Register(
                nameof(Node),
                typeof(Node),
                typeof(RoomBox));

        public Brush Colour
        {
            get => (Brush)GetValue(ColourProperty);
            set => SetValue(ColourProperty, value);
        }
        public static readonly DependencyProperty ColourProperty =
            DependencyProperty.Register(
                nameof(Colour),
                typeof(Brush),
                typeof(RoomBox),
                new PropertyMetadata(Brushes.Transparent));
    }
}
