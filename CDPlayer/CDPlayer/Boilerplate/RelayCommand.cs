using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace CDPlayer.Boilerplate
{
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _Execute;

        private readonly Predicate<T> _CanExecute;

        public event EventHandler CanExecuteChanged
        {
            add
            {
                if (_CanExecute != null)
                {
                    CommandManager.RequerySuggested += value;
                }
            }
            remove
            {
                if (_CanExecute != null)
                {
                    CommandManager.RequerySuggested -= value;
                }
            }
        }

        public RelayCommand(Action<T> execute)
            : this(execute, (Predicate<T>)null)
        {
        }

        public RelayCommand(Action<T> execute, Predicate<T> canExecute)
        {
            _Execute = execute;
            _CanExecute = canExecute;
        }

        public virtual bool CanExecute(object parameter)
        {
            if (_CanExecute != null)
            {
                return _CanExecute((T)parameter);
            }

            return true;
        }

        public virtual void Execute(object parameter)
        {
            _Execute((T)parameter);
        }
    }
}
