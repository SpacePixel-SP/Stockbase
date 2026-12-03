using System;
using System.Collections.Generic;

namespace Stockbase.Models
{
    public class StorageItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string LocationCode { get; set; } = string.Empty; // Z.B. "Regal A4" oder "Chest-02"

        // Das Herzstück für dynamische Extra-Felder je nach Preset:
        // Z.B. Key: "Jahrgang", Value: "2018" oder Key: "Seriennummer", Value: "SN-99812"
        public Dictionary<string, string> ExtraAttributes { get; set; } = new();
    }
}