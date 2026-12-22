using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PitCrew.Systems;
using PitCrew.ViewModels;
using PitCrewCommon;
using PitCrewCommon.Models;
using PitCrewCommon.Utilities;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Xml.Linq;

namespace PitCrew.Models
{
    public partial class ModFileGUI : ModelConverter<ModFile>
    {
        [ObservableProperty]
        public string location;
        
        [ObservableProperty]
        public int priority;

        [ObservableProperty]
        public ObservableCollection<ModVariableGUI> userVariables = [];

        private int PreviousPriority;

        public string PreviousLocation { get; set; }

        public bool ToDelete { get; set; } = false;
        

        public ModFileGUI(ModFile file) : base(file)
        {
            location = file.Location;
            priority = file.Priority;
            PreviousLocation = file.Location;
            PreviousPriority = file.Priority;
            RefreshVariables();
        }

        public void RefreshVariables()
        {
            if (!Location.EndsWith(".xml"))
                return;
            
            string fullLocationPath = Path.Combine(BaseModel.ParentMod.ParentInstance.GetDirectory(), Location);
            UserVariables.Clear();

            if (!File.Exists(fullLocationPath))
                return;

            XDocument doc = XDocument.Load(fullLocationPath);
            if (doc.Root.Element("variables") == null)
                return;

            foreach (XElement userVariable in doc.Root.Element("variables").Elements())
            {
                UserVariables.Add(new ModVariableGUI(userVariable.Name.LocalName, userVariable.Value, fullLocationPath));
            }
        }

        protected override void OnPropertyChanged(PropertyChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Location) && !string.IsNullOrWhiteSpace(PreviousLocation))
            {
                ToDelete = true;
                base.OnPropertyChanged(e);
                return;
            }

            if (string.IsNullOrWhiteSpace(Location) && Priority != 0)
            {
                Service.WindowManager.ShowDialogMainWindow(new MessageBoxViewModel(Translatable.Get("filelist.priority-no-edit-before-path")));
                Priority = PreviousPriority;
                return;
            }

            if (string.IsNullOrWhiteSpace(Location) && Priority == 0)
                return;

            if (Priority < 9 && !string.IsNullOrWhiteSpace(PreviousLocation))
            {
                Service.WindowManager.ShowDialogMainWindow(new MessageBoxViewModel(string.Format(Translatable.Get("parser.too-low-priority"), 9)));
                Priority = PreviousPriority;
                return;
            }

            //Check if any other mod is using this location.
            Mod? mod = BaseModel.ParentMod?.ParentInstance?.GetAllMods().FirstOrDefault(mod =>
                    mod != BaseModel.ParentMod &&
                    mod.ModFiles.Any(modFile => Path.Equals(Path.GetFullPath(modFile.Location), Path.GetFullPath(Location))));

            if (mod != null)
            {
                Service.WindowManager.ShowDialogMainWindow(new MessageBoxViewModel(string.Format(Translatable.Get("filelist.already-in-use"), mod.Metadata.GrabNameOrDefault(Translatable.GetCurrentLanguage()))));
                Location = PreviousLocation;
                return;
            }

            if (!ManifestUtil.IsValidFile(Path.Combine(BaseModel.ParentMod.ParentInstance.GetDirectory(), Location)))
            {
                Service.WindowManager.ShowDialogMainWindow(new MessageBoxViewModel(string.Format(Translatable.Get("filelist.unable-to-find-file"), Location)));
                Location = PreviousLocation;
                return;
            }

            if (Priority == 0)
                Priority = 998;

            PreviousLocation = Location;
            PreviousPriority = Priority;
            base.OnPropertyChanged(e);
        }
    }
}
