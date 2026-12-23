using System;
using System.Collections.Generic;
using System.Text;

namespace NavigationSimple.ViewModels
{
    public record NavigationItem(string Title, Func<ViewModelBase> CreateViewModel);
}
