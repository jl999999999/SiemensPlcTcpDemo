using System;
using System.Collections.Generic;
using System.Text;

namespace SiemensPlcTcpDemo
{
    public class OperateResult<T>
    {
        public bool IsSuccess { get; set; }
        public T Content { get; set; }
        public string Message { get; set; }

        public static OperateResult<T> CreateSuccessResult(T content) => new OperateResult<T> { IsSuccess = true, Content = content };
        public static OperateResult<T> CreateFailResult<T>(string message) => new OperateResult<T> { IsSuccess = false, Message = message };
    }
}
