using System.Windows.Controls;
using Day03.CollectionsAndConverters.ViewModels;

namespace Day03.CollectionsAndConverters.Views;

public partial class Ex03_CollectionViewFiltering : UserControl
{
    public Ex03_CollectionViewFiltering()
    {
        InitializeComponent();

        // TODO 1: Assign new TelemetryFilteringViewModel() to DataContext
        DataContext = new TelemetryFilteringViewModel();
    }
}
