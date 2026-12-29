

using CommunityToolkit.Mvvm.ComponentModel;
using MyHarness.App.ViewModels;

public partial class PanelViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string Title { get ; set ; } = "";

    [ObservableProperty]
    public partial double X {get ;  set; }

    [ObservableProperty]
    public partial double Y{get; set;}

    [ObservableProperty]
    public partial double Height{get; set; } = 200;
    
    [ObservableProperty]
    public partial double Width {get ; set; } = 50;


}