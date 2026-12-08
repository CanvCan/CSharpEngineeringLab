using System.Windows.Controls;
using Day02.DataBindingAndMvvm.ViewModels;

namespace Day02.DataBindingAndMvvm.Views;

public partial class Ex03_CommunityToolkitMvvm : UserControl
{
    public Ex03_CommunityToolkitMvvm()
    {
        InitializeComponent();

        // TODO 1: Assign a new ToolkitDroneViewModel instance to DataContext
        DataContext = new ToolkitDroneViewModel();
    }
}