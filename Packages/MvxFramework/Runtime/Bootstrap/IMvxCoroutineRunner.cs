#nullable enable
using System.Collections;
using UnityEngine;

namespace MvxFramework.Runtime.Bootstrap
{
    /// <summary>
    /// 通用协程宿主抽象：让不继承 MonoBehaviour 的对象（Transform、服务、DTO 等）
    /// 也能启动/停止协程，具体实现由容器注入。
    /// </summary>
    public interface IMvxCoroutineRunner
    {
        /// <summary>启动一个协程，返回可用于 <see cref="Stop"/> 的句柄。</summary>
        Coroutine Run(IEnumerator routine);

        /// <summary>停止指定协程；句柄为 null 时忽略。</summary>
        void Stop(Coroutine routine);
    }
}