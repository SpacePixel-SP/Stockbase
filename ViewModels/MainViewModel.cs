using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Stockbase.Models;

namespace Stockbase.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        // Liste aller angelegten Lager-Projekte (aktualisiert das UI automatisch)
        public ObservableCollection<StorageProject> Projects { get; } = new();

        // Verfügbare Presets für das Auswahlmenü
        public ObservableCollection<string> AvailablePresets { get; } = new()
        {
            "Standard-Lager",
            "Wein-Lager",
            "Veranstaltungstechnik"
        };

        // Eingabefelder für ein neues Projekt
        [ObservableProperty]
        private string _newProjectName = string.Empty;

        [ObservableProperty]
        private string _selectedPreset = "Standard-Lager";

        public MainViewModel()
        {
            // Ein paar Beispiel-Projekte zum Testen des Designs
            Projects.Add(new StorageProject { Name = "Hauptlager Keller", PresetType = "Standard-Lager", ItemCount = 42 });
            Projects.Add(new StorageProject { Name = "Weinkeller Privat", PresetType = "Wein-Lager", ItemCount = 18 });
        }

        [RelayCommand]
        private void CreateProject()
        {
            if (string.IsNullOrWhiteSpace(NewProjectName))
                return;

            Projects.Add(new StorageProject
            {
                Name = NewProjectName.Trim(),
                PresetType = SelectedPreset,
                ItemCount = 0
            });

            // Eingabefeld nach dem Erstellen wieder leeren
            NewProjectName = string.Empty;
        }

        [RelayCommand]
        private void DeleteProject(StorageProject? project)
        {
            if (project != null && Projects.Contains(project))
            {
                Projects.Remove(project);
            }
        }

        [RelayCommand]
        private void OpenProject(StorageProject? project)
        {
            if (project == null) return;
            
            // Hier wechseln wir im nächsten Schritt in die eigentliche Lager-Ansicht!
            System.Windows.MessageBox.Show($"Öffne Lager: {project.Name} (Preset: {project.PresetType})");
        }
    }
}