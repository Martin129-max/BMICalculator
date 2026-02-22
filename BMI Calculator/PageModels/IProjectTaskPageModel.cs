using BMI_Calculator.Models;
using CommunityToolkit.Mvvm.Input;

namespace BMI_Calculator.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}