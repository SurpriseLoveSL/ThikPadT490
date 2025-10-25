using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace XLDataCovertA
{
    internal class baseCommand : ICommand
    {
        public event EventHandler CanExecuteChanged;

        public void doCanExecuteChanged()
        { 
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        public Action<object> doExcute;
        public Func<object, bool> doCanExcute;
        public bool CanExecute(object parameter)
        {
            return doCanExcute?.Invoke(parameter)==true;
        }

        public void Execute(object parameter)
        {
            doExcute?.Invoke(parameter);
        }
    }
}
