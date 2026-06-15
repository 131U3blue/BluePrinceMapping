using BluePrinceMapping.Models.MapContext;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Drawing;
using System.Net.WebSockets;
using System.Text;

namespace BluePrinceMapping.Models
{
    public class Room
    {
        [Key]
        public required int Id { get; set; }
        public required string Name { get; set; }
        public required int ColourId { get; set; }
        public Colour Colour { get; set; }
        public string? Boon { get; set; }
        public string? Cost { get; set; }
        public required CardinalDirection BaseDoorDirection { get; set; }
        [NotMapped]
        public bool HasBeenEntered { get; set; } = false;
        public override string ToString() => Name;

    }

    [Flags]
    public enum CardinalDirection
    {
        None = 0,
        North = 1,
        East = 2,
        South = 4,
        West = 8
    }

}
