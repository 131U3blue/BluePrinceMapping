using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using System.Windows.Media;

namespace BluePrinceMapping.Models.MapContext
{
    public class Colour
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string RoomAssociation { get; set; }
        public required string HexValue { get; set; }
        [NotMapped]
        public Brush Brush
        {
            get
            {
                if (string.IsNullOrWhiteSpace(HexValue))
                    return Brushes.Black;
                try
                {
                    var converted = new BrushConverter().ConvertFrom(HexValue) as SolidColorBrush;
                    return converted ?? Brushes.Black;
                }
                catch
                {
                    return Brushes.Black;
                }
            }
        }
    }
}
