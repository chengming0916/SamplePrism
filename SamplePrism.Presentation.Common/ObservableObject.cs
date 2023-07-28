using System;
using Microsoft.Practices.Prism.ViewModel;

namespace SamplePrism.Presentation.Common
{
    public abstract class ObservableObject : NotificationObject
    {
        ~ObservableObject()
        {
            Dispose(false);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            //
        }
    }
}
