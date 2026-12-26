using System;
using System.Windows.Input;

namespace TeaHouse.PL.MVVM
{
    // команда для привязки действий из ViewModel к UI
    public class RelayCommand : ICommand
    {
        #region Fields

        // выполняемое действие
        private readonly Action<object> _execute;

        // проверка возможности выполнения
        private readonly Predicate<object> _canExecute;

        #endregion

        #region Constructor

        // конструктор с действием и опциональной проверкой
        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        #endregion

        #region ICommand

        // можно ли выполнить команду
        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);

        // выполнить команду
        public void Execute(object parameter) => _execute(parameter);

        // событие перепроверки доступности команды (через CommandManager)
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }

        #endregion
    }
}