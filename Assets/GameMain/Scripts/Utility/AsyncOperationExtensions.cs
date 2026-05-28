using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public static class AsyncOperationExtensions
{
    // 为 Unity 的 AsyncOperation 扩展 GetAwaiter 方法
    public static TaskAwaiter GetAwaiter(this AsyncOperation asyncOperation)
    {
        var tcs = new System.Threading.Tasks.TaskCompletionSource<object>();
        
        // 当异步操作完成时，触发回调
        asyncOperation.completed += _ => tcs.SetResult(null);
        
        return ((System.Threading.Tasks.Task)tcs.Task).GetAwaiter();
    }
}