using Microsoft.EntityFrameworkCore;
using Microsoft.Windows.Themes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace BluePrinceMapping.Models.MapContext
{
    class MapContext : DbContext
    {

        public DbSet<Map> Maps { get; set; } 
        public DbSet<Node> Nodes { get; set; }
        public DbSet<Room> Rooms { get; set; }
        public DbSet<Colour> Colour { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            Trace.WriteLine(Path.GetFullPath("maps.db"));
            var path = Path.Combine(AppContext.BaseDirectory, "maps.db");
            optionsBuilder.UseSqlite($"Data Source={path}").LogTo(Console.WriteLine).EnableSensitiveDataLogging();
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Colour>().HasData(
                new Colour { Id = 1, Name = "Blue", RoomAssociation = "Miscellaneous", HexValue = "#00598b" },
                new Colour { Id = 2, Name = "Pink", RoomAssociation = "Bedrooms", HexValue = "#523852" },
                new Colour { Id = 3, Name = "Brown", RoomAssociation = "Hallways", HexValue = "#894f21" },
                new Colour { Id = 4, Name = "Green", RoomAssociation = "Gardens", HexValue = "#24532f" },
                new Colour { Id = 5, Name = "Gold", RoomAssociation = "Shops", HexValue = "#8b7d44" },
                new Colour { Id = 6, Name = "Red", RoomAssociation = "Negative", HexValue = "#8b0000" }
            );

            modelBuilder.Entity<Node>()
                .Property(n => n.IsAccessible)
                .HasDefaultValue(1);

            modelBuilder.Entity<Room>().HasData(
                //Blue Rooms
                new Room { Id = 1, Name = "Entrance Hall", ColourId = 1, BaseDoorDirection = (CardinalDirection)15 },
                new Room { Id = 2, Name = "Antechamber", ColourId = 1, BaseDoorDirection = (CardinalDirection)15 },
                new Room { Id = 3, Name = "The Foundation", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },
                new Room { Id = 4, Name = "Spare Room", ColourId = 1, BaseDoorDirection = CardinalDirection.North | CardinalDirection.South },
                new Room { Id = 5, Name = "Rotunda", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 6, Name = "Parlor", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 7, Name = "Billiard Room", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 8, Name = "Closet", ColourId = 1, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 9, Name = "Walk-In Closet", ColourId = 1, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 10, Name = "Attic", ColourId = 1, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 11, Name = "Storeroom", ColourId = 1, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 12, Name = "Nook", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 13, Name = "Garage", ColourId = 1, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 14, Name = "Music Room", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 15, Name = "Locker Room", ColourId = 1, BaseDoorDirection = CardinalDirection.North | CardinalDirection.South },
                new Room { Id = 16, Name = "Den", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },
                new Room { Id = 17, Name = "Wine Cellar", ColourId = 1, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 18, Name = "Ballroom", ColourId = 1, BaseDoorDirection = CardinalDirection.North | CardinalDirection.South },
                new Room { Id = 19, Name = "Pantry", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 20, Name = "Rumpus Room", ColourId = 1, BaseDoorDirection = CardinalDirection.North | CardinalDirection.South },
                new Room { Id = 21, Name = "Vault", ColourId = 1, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 22, Name = "Office", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 23, Name = "Drawing Room", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },
                new Room { Id = 24, Name = "Study", ColourId = 1, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 25, Name = "Library", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 26, Name = "Chamber Of Mirrors", ColourId = 1, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 27, Name = "The Pool", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },
                new Room { Id = 28, Name = "Drafting Studio", ColourId = 1, BaseDoorDirection = CardinalDirection.North | CardinalDirection.South },
                new Room { Id = 29, Name = "Utilitiy Closet", ColourId = 1, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 30, Name = "Boiler Room", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.North| CardinalDirection.South },
                new Room { Id = 31, Name = "Pump Room", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 32, Name = "Security", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },
                new Room { Id = 33, Name = "Workshop", ColourId = 1, BaseDoorDirection = CardinalDirection.North | CardinalDirection.South },
                new Room { Id = 34, Name = "Laboratory", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 35, Name = "Laboratory", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 36, Name = "Sauna", ColourId = 1, BaseDoorDirection = CardinalDirection.South, Boon = "Tomorrow, you will start the day with 20 extra steps" },
                new Room { Id = 37, Name = "Coat Check", ColourId = 1, BaseDoorDirection = CardinalDirection.South, Boon = "Check one item and retrieve one item on another day" },
                new Room { Id = 38, Name = "Mail Room", ColourId = 1, BaseDoorDirection = CardinalDirection.South, Boon = "A package will be delivered here the day after drafting this room" },
                new Room { Id = 39, Name = "Freezer", ColourId = 1, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 40, Name = "Dining Room", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },
                new Room { Id = 41, Name = "Observatory", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 42, Name = "Conference Room", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },
                new Room { Id = 43, Name = "Aquarium", ColourId = 1, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },

                //Pink Rooms
                new Room { Id = 44, Name = "Bedroom", ColourId = 2, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 45, Name = "Boudoir", ColourId = 2, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 46, Name = "Guest Bedroom", ColourId = 2, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 47, Name = "Nursery", ColourId = 2, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 48, Name = "Servant's Quarters", ColourId = 2, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 49, Name = "Bunk Room", ColourId = 2, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 50, Name = "The Ladyship's Chamber", ColourId = 2, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 51, Name = "Master Bedroom", ColourId = 2, BaseDoorDirection = CardinalDirection.South },

                //Brown Rooms
                new Room { Id = 52, Name = "Hallway", ColourId = 3, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },
                new Room { Id = 53, Name = "West Wing Hall", ColourId = 3, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },
                new Room { Id = 54, Name = "East Wing Hall", ColourId = 3, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },
                new Room { Id = 55, Name = "Corridor", ColourId = 3, BaseDoorDirection = CardinalDirection.North | CardinalDirection.South },
                new Room { Id = 56, Name = "Passageway", ColourId = 3, BaseDoorDirection = (CardinalDirection)15 },
                new Room { Id = 57, Name = "Secret Passage", ColourId = 3, BaseDoorDirection = CardinalDirection.North | CardinalDirection.South },
                new Room { Id = 58, Name = "Foyer", ColourId = 3, BaseDoorDirection = CardinalDirection.North | CardinalDirection.South },
                new Room { Id = 59, Name = "Great Hall", ColourId = 3, BaseDoorDirection = (CardinalDirection)15 },

                //Green Rooms
                new Room { Id = 60, Name = "Terrace", ColourId = 4, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 61, Name = "Patio", ColourId = 4, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 62, Name = "Courtyard", ColourId = 4, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },
                new Room { Id = 63, Name = "Cloister", ColourId = 4, BaseDoorDirection = (CardinalDirection)15 },
                new Room { Id = 64, Name = "Veranda", ColourId = 4, BaseDoorDirection = CardinalDirection.North | CardinalDirection.South },
                new Room { Id = 65, Name = "Greenhouse", ColourId = 4, BaseDoorDirection = CardinalDirection.South },

                //Gold Rooms
                new Room { Id = 66, Name = "Commissary", ColourId = 5, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 67, Name = "Kitchen", ColourId = 5, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 68, Name = "Locksmith", ColourId = 5, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 69, Name = "Showroom", ColourId = 5, BaseDoorDirection = CardinalDirection.North | CardinalDirection.South },
                new Room { Id = 70, Name = "Laundry Room", ColourId = 5, BaseDoorDirection = CardinalDirection.South },

                //Red Rooms
                new Room { Id = 71, Name = "Lavatory", ColourId = 6, BaseDoorDirection = CardinalDirection.South },
                new Room { Id = 72, Name = "Chapel", ColourId = 6, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },
                new Room { Id = 73, Name = "Maid's Chamber", ColourId = 6, BaseDoorDirection = CardinalDirection.West | CardinalDirection.South },
                new Room { Id = 74, Name = "Archives", ColourId = 6, BaseDoorDirection = (CardinalDirection)15 },
                new Room { Id = 75, Name = "Gymnasium", ColourId = 6, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },
                new Room { Id = 76, Name = "Darkroom", ColourId = 6, BaseDoorDirection = CardinalDirection.West | CardinalDirection.East | CardinalDirection.South },
                new Room { Id = 77, Name = "Weight Room", ColourId = 6, BaseDoorDirection = (CardinalDirection)15 },
                new Room { Id = 78, Name = "Furnace", ColourId = 6, BaseDoorDirection = CardinalDirection.South }
                );
        }

        internal void SaveNodeNotes(Node node)
        {
            var nodeInDb = Nodes.Find(node.Day, node.Rank, node.Column);
            if(nodeInDb is null)
                Nodes.Add(node);

            else nodeInDb.Notes = node.Notes;
            SaveChanges();
        }
    }
}
