using System;
using System.Collections.Generic;
using System.Text;

namespace BluePrinceMapping.Models
{
    public class Door
    {
        public DoorDirection Direction { get; set; }
    }
    public enum DoorDirection
    {
        North,
        East,
        South,
        West
    }
}
