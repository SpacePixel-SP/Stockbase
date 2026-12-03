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
            "Minecraft-Lager",
            "Wein-Lager",
            "Veranstaltungstechnik"
        };

        [ObservableProperty]
        private string _newProjectName = string.Empty;

        [ObservableProperty]
        private string _selectedPreset = "Standard-Lager";

        // Steuert, ob die Übersicht (null) oder die Lager-Detailansicht geöffnet ist (Issue #2)
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsOverviewVisible))]
        [NotifyPropertyChangedFor(nameof(IsDetailVisible))]
        private StorageProject? _activeProject;

        public bool IsOverviewVisible => ActiveProject == null;
        public bool IsDetailVisible => ActiveProject != null;

        public LocalizationService Loc => LocalizationService.Instance;

        public MainViewModel()
        {
            var loadedProjects = StorageService.LoadProjects();
            foreach (var project in loadedProjects)
            {
                Projects.Add(project);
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
                if (ActiveProject == project)
                    ActiveProject = null;

                Projects.Remove(project);
                SaveCurrentProjects();
            }
        }

        [RelayCommand]
        private void OpenProject(StorageProject? project)
        {
            if (project == null) return;
            ActiveProject = project;
        }

        [RelayCommand]
        private void CloseProject()
        {
            ActiveProject = null;
        }

        [RelayCommand]
        private void SwitchLanguage(string langCode)
        {
            Loc.SetLanguage(langCode);
        }

        private void SaveCurrentProjects()
        {
            StorageService.SaveProjects(Projects);
        }
        
        
        // Eigenschaften für das Hinzufügen eines neuen Artikels in der Detailansicht
        [ObservableProperty]
        private string _newItemName = string.Empty;

        [ObservableProperty]
        private int _newItemQuantity = 1;

        [ObservableProperty]
        private string _newItemLocation = string.Empty;

        [RelayCommand]
        private void AddItemToActiveProject()
        {
            if (ActiveProject == null || string.IsNullOrWhiteSpace(NewItemName))
                return;

            var newItem = new StorageItem
            {
                Name = NewItemName.Trim(),
                Quantity = NewItemQuantity,
                LocationCode = string.IsNullOrWhiteSpace(NewItemLocation) ? "Standard" : NewItemLocation.Trim()
            };

            ActiveProject.Items.Add(newItem);
            
            // Felder zurücksetzen
            NewItemName = string.Empty;
            NewItemQuantity = 1;
            NewItemLocation = string.Empty;

            SaveCurrentProjects(); // Sofort in JSON speichern!
        }

        [RelayCommand]
        private void DeleteItemFromActiveProject(StorageItem? item)
        {
            if (ActiveProject != null && item != null)
            {
                ActiveProject.Items.Remove(item);
                SaveCurrentProjects();
            }
        }
    }
}