using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1
{
    public class MainViewModel
    {
        private readonly FileService _fileService;

        public ICommand SaveCommand { get; }

        public MainViewModel()
        {
            _fileService = new FileService();
            // 绑定接收者和具体操作
            SaveCommand = new RelayCommand(
                execute: () => _fileService.SaveFile("测试数据"),
                canExecute: () => true // 永远可执行
            );
        }
    }
}
