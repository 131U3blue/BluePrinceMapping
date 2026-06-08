using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace BluePrinceMapping.Models
{
    [PrimaryKey(nameof(Day), nameof(Rank), nameof(Column))]
    public class Node
    {
        public int Day { get; set; }
        public int Rank { get; set; }
        public int Column { get; set; }
        public char? LetterPuzzle { get; set; }
        public string? Notes { get; set; }
        public bool IsAccessible { get; set; }
        public int? RoomId { get; set; }
        public virtual Room? Room { get; set; }
        public Rotation RotationDegrees { get; set; } = 0;
        public CardinalDirection? ActualDoorDirection
        {
            get { return RotateDoors(RotationDegrees); }
        }

        /// <summary>
        /// Rotates the doors that are applied to this Node ONLY when a Room is placed
        /// </summary>
        /// <param name="rotation"></param>
        /// <returns></returns>
        private CardinalDirection RotateDoors(Rotation rotation)
        {
            try
            {
                if (Room is null)
                    return (CardinalDirection)15; //All directions available for a blank Node

                var doors = (int)Room.BaseDoorDirection;
                var rotations = (int)rotation;

                //Push bits left r times and Bitwise OR with the bits pushed right 4 (-)r times for those doors rotated beyond North again.
                //Only keep any 1s remaining in the last 4 bits using a bitwise AND
                return (CardinalDirection)(((doors << rotations) | (doors >> (4 - rotations))) & 0b1111);
            }

            catch(Exception ex)
            {
                //Log exception here
                //Display error?
                return (CardinalDirection)15;
            }
        }

        public Node(int rank, int column) 
        {
            Rank = rank;
            Column = column;
        }
        public Node(int rank, int column, Room room, int roomOrientation)
        {
            Rank = rank;
            Column = column;
            Room = room;
        }

        public void PlaceRoom(Room room, Rotation rotation)
        {
            Room = room;
            RotateDoors(rotation);
        }

        /// <summary>
        /// Calculates whether or not an adjacent Node contains a Room with a door leading into this Node
        /// </summary>
        /// <param name="adjacentNodes">All adjacent nodes in up to four cardinal directions (North, South, East, West)</param>
        /// <returns>A bool representing whether or not this Node is accessible. Also sets a flag on the Node itself</returns>
        public bool DoAdjacentNodesGrantAccess(List<Node> adjacentNodes)
        {
            foreach (var adjacentNode in adjacentNodes)
            {
                //Empty nodes cannot grant access
                if (adjacentNode.Room is null)
                    continue;

                var directionFromAdjacentNode = GetDirectionFrom(adjacentNode);

                //As soon as one door leads into this Node, mark IsAccessible = true and return
                if ((directionFromAdjacentNode & adjacentNode.ActualDoorDirection) == directionFromAdjacentNode)
                {
                    IsAccessible = true;
                    return true;
                }
            }

            IsAccessible = false;
            return true;
        }

        /// <summary>
        /// Gets the cardinal direction from an adjacent node to this node
        /// </summary>
        /// <param name="adjacentNode">The adjacent node who's cardinal direction we are moving from</param>
        /// <returns>A cardinal direction FROM the adjacent Node TO this Node. Returns null if the node is in the same spot.</returns>
        public CardinalDirection? GetDirectionFrom(Node adjacentNode)
        {
            if (adjacentNode.Rank < Rank)
                return CardinalDirection.South;

            if (adjacentNode.Column > Column)
                return CardinalDirection.West;

            if (adjacentNode.Rank > Rank)
                return CardinalDirection.North;

            if (adjacentNode.Column < Column)
                return CardinalDirection.East;

            return null;
        }

        /// <summary>
        /// Gets the cardinal direction to an adjacent Node from this Node
        /// </summary>
        /// <param name="adjacentNode">The adjacent node who's cardinal direction we are moving to</param>
        /// <returns>A cardinal direction TO the adjacent Node FROM this Node. Returns null if the node is in the same spot.</returns>
        public CardinalDirection? GetDirectionTo(Node adjacentNode)
        {
            if (adjacentNode.Rank < Rank)
                return CardinalDirection.North;

            if (adjacentNode.Column > Column)
                return CardinalDirection.East;

            if (adjacentNode.Rank > Rank)
                return CardinalDirection.South;

            if (adjacentNode.Column < Column)
                return CardinalDirection.West;

            return null;
        }
    }

    public enum Rotation
    {
        Degrees0 = 0,
        Degrees90 = 1,
        Degrees180 = 2,
        Degrees270 = 3
    }
}
