using System.Windows.Controls;
using Day03.CollectionsAndConverters.ViewModels;

namespace Day03.CollectionsAndConverters.Views;

public partial class Ex01_CollectionsAndDataTemplates : UserControl
{
    public Ex01_CollectionsAndDataTemplates()
    {
        InitializeComponent();

        // TODO 1: Assign a new FleetOverviewViewModel instance to DataContext
        DataContext = new FleetOverviewViewModel();
    }
}