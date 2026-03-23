using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1
{
    public interface ICommand
    {
        // 判断命令是否可执行
        bool CanExecute(object parameter);
        // 执行命令
        void Execute(object parameter);
        // 可执行状态变化时触发
        event EventHandler CanExecuteChanged;
    }
}
