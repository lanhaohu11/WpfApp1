using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1
{
    // 通用 RelayCommand（简化版，MVVM 常用）
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
            => _canExecute == null || _canExecute();

        public void Execute(object parameter) => _execute();

        public event EventHandler CanExecuteChanged;
    }

    // 接收者：真正处理保存逻辑的类
    public class FileService
    {
        public void SaveFile(string content)
        {
            Console.WriteLine($"文件已保存：{content}");
        }
    }   
}
