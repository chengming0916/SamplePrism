using System.Windows.Input;

namespace SamplePrism.Presentation.Common
{
    public interface ICaptionCommand : ICommand
    {
        string Caption { get; set; }
    }
}
