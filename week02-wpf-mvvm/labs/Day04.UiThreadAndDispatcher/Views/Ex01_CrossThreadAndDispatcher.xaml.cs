using System.Windows.Controls;
using Day04.UiThreadAndDispatcher.ViewModels;

namespace Day04.UiThreadAndDispatcher.Views;

public partial class Ex01_CrossThreadAndDispatcher : UserControl
{
    public Ex01_CrossThreadAndDispatcher()
    {
        InitializeComponent();

        // TODO 1: Assign new DispatcherLabViewModel() to DataContext
        DataContext = new DispatcherLabViewModel();
    }
}