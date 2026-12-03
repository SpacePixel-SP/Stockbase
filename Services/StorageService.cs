using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Stockbase.Models;

namespace Stockbase.Services
{
    public static class StorageService
    {
        // Pfad: C:\Users\<DeinName>\AppData\Roaming\Stockbase\projects.json
        private static readonly string FolderPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), 
            "Stockbase"
        );
        
        private static readonly string FilePath = Path.Combine(FolderPath, "projects.json");

        public static List<StorageProject> LoadProjects()
        {
            try
            {
                if (!Directory.Exists(FolderPath))
                {
                    Directory.CreateDirectory(FolderPath);
                }

                if (!File.Exists(FilePath))
                {
                    // Wenn noch keine Datei da ist, leere Liste zurückgeben
                    return new List<StorageProject>();
                }

                string json = File.ReadAllText(FilePath);
                return JsonSerializer.Deserialize<List<StorageProject>>(json) ?? new List<StorageProject>();
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Fehler beim Laden der Projekte: {ex.Message}");
                return new List<StorageProject>();
            }
        }

        public static void SaveProjects(IEnumerable<StorageProject> projects)
        {
            try
            {
                if (!Directory.Exists(FolderPath))
                {
                    Directory.CreateDirectory(FolderPath);
                }

                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(projects, options);
                File.WriteAllText(FilePath, json);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Fehler beim Speichern der Projekte: {ex.Message}");
            }
        }
    }
}