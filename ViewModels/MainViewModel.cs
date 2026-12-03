using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Stockbase.Models;
using Stockbase.Services;

namespace Stockbase.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public ObservableCollection<StorageProject> Projects { get; } = new();

        public ObservableCollection<string> AvailablePresets { get; } = new()
        {
            "Standard-Lager",
            "Minecraft-Lager", // Direkt als neues Preset integriert!
            "Wein-Lager",
            "Veranstaltungstechnik"
        };

        [ObservableProperty]
        private string _newProjectName = string.Empty;

        [ObservableProperty]
        private string _selectedPreset = "Standard-Lager";

        public MainViewModel()
        {
            // Projekte beim Start aus der JSON-Datei laden
            var loadedProjects = StorageService.LoadProjects();
            
            if (loadedProjects.Count > 0)
            {
                foreach (var project in loadedProjects)
                {
                    Projects.Add(project);
                }
            }
            else
            {
                // Fallback-Beispiel, falls die Datei noch leer ist
                Projects.Add(new StorageProject { Name = "Hauptlager Keller", PresetType = "Standard-Lager", ItemCount = 42 });
                SaveCurrentProjects();
            }
        }

        [RelayCommand]
        private void CreateProject()
        {
            if (string.IsNullOrWhiteSpace(NewProjectName))
                return;

            var newProject = new StorageProject
            {
                Name = NewProjectName.Trim(),
                PresetType = SelectedPreset,
                ItemCount = 0
            };

            newProject.ApplyPresetDefaults();

            Projects.Add(newProject);
            NewProjectName = string.Empty;
            SaveCurrentProjects();
        }

        [RelayCommand]
        private void DeleteProject(StorageProject? project)
        {
            if (project != null && Projects.Contains(project))
            {
                Projects.Remove(project);
                SaveCurrentProjects(); // Automatisch speichern
            }
        }

        [RelayCommand]
        private void OpenProject(StorageProject? project)
        {
            if (project == null) return;
            
            System.Windows.MessageBox.Show($"Öffne Lager: {project.Name} (Preset: {project.PresetType})");
        }

        private void SaveCurrentProjects()
        {
            StorageService.SaveProjects(Projects);
        }
    }
}