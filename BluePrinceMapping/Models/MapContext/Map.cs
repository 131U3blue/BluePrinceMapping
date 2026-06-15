using BluePrinceMapping.Models.MapContext;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;
using System.Security.Policy;
using System.Text;
using System.Xml.Linq;

namespace BluePrinceMapping.Models
{
    public class Map : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        [Key]
        public int Day { get; set; }
        public string? Notes { get; set; }
        public int Rank { get; set; } = 1;
        private ObservableCollection<Node> _nodes;


        public virtual ObservableCollection<Node> Nodes
        {
            get => _nodes;
            set
            {
                if (_nodes == value)
                    return;

                _nodes = value;

                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Nodes)));
            }
        }
        [NotMapped]
        public ObservableCollection<Colour> Colours { get; set; }
        

        public Map()
        {
            Day = 1;
            Nodes = new ObservableCollection<Node>();
            Notes = string.Empty;
            InitializeDefaultNodes();
        }

        public Map(int? day = null)
        {
            Day = day ?? 1;
            Nodes = new ObservableCollection<Node>();
            Notes = string.Empty;
            InitializeDefaultNodes();
        }


        // Call this only when creating a new map
        private void InitializeDefaultNodes()
        {
            Nodes.Clear();
            for (int i = 0; i < 9; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    var newNode = new Node(i, j) { Day = this.Day };
                    if (i == 8 && j == 2)
                    {
                        newNode.RoomId = 1;
                        newNode.HasBeenEntered = true;
                    }
                    if (i == 0 && j == 2)
                        newNode.RoomId = 2;
                    Nodes.Add(newNode);
                }
            }
        }

        public void CalculateNodeAccessibilities()
        {
            foreach (var node in Nodes)
            {
                Debug.WriteLine(
                    $"{node.Rank},{node.Column} " +
                    $"Selected={node.IsSelected} " +
                    $"Room={node.Room?.Name ?? "NULL"}");
            }
            //Any node that has no Room AND is at least the same as our current max rank or the next rank up
            foreach (var node in Nodes.Where(n => n.RoomId is null))
            {
                var adjacentNodes = GetAdjacentNodes(node);
                node.DoAdjacentNodesGrantAccess(adjacentNodes);
            }
        }

        private List<Node> GetAdjacentNodes(Node node)
        {
            //Take each empty node and check for nodes in each cardinal direction
            var adjacentNodes = new List<Node?>
            {
                Nodes.FirstOrDefault(n => n.Rank == node.Rank + 1 && n.Column == node.Column),
                Nodes.FirstOrDefault(n => n.Column == node.Column - 1 && n.Rank == node.Rank),
                Nodes.FirstOrDefault(n => n.Rank == node.Rank - 1 && n.Column == node.Column),
                Nodes.FirstOrDefault(n => n.Column == node.Column + 1 && n.Rank == node.Rank)
            };

            //Only return not null Nodes
            return adjacentNodes.OfType<Node>().ToList();
        }

        /// <summary>
        /// Checks whether a given, empty node's adjacent, occupied node (with a room) has a door facing into the given node
        /// </summary>
        /// <param name="selectedNode">The empty node to check accessibility for</param>
        /// <param name="adjacentNode">The occupied node with a room that we're checking accessibility from</param>
        /// <param name="directionFromAdjacentToSelected">The direction from the adjacent, occupied node back into our selected, empty node</param>
        /// <returns></returns>
        private bool IsEmptyNodeAccessibleByAdjacentRoom(Node selectedNode, Node adjacentNode, CardinalDirection directionFromAdjacentToSelected)
        {
            //If there is no node then return false
            if (adjacentNode is null)
                return false;

            //We are ONLY checking Nodes with a Room here!
            if (adjacentNode.Room is null)
                return false;

            //Check if there is a door pointing back from the adjacent Room into the empty, selected Node
            var isSelectedNodeAccessibleFromAdjacentNode = (adjacentNode.ActualDoorDirection & directionFromAdjacentToSelected) == directionFromAdjacentToSelected;
            if (!isSelectedNodeAccessibleFromAdjacentNode)
                return false;

            return true;

        }
    }
}
