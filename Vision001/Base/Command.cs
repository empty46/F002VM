using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Vision001.Base
{
    public class Command : ICommand
    {
        public bool CanExecute(object parameter)
        {
            return true;
        }

        public void Execute(object parameter)
        {
            ExeAction?.Invoke(parameter);
        }

        public event EventHandler CanExecuteChanged;

        public Action<object> ExeAction;
    }
}