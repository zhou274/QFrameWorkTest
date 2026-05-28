using QFramework;
using UnityEngine;

namespace GameMain
{
    public interface IControllerManager
    {
        /// <summary>
        /// 初始化控制器
        /// </summary>
        void Init();
        /// <summary>
        /// 注册控制器
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        T RegisterController<T>() where T : Component, IController;
        /// <summary>
        /// 注销控制器（不摧毁，用于常驻控制器 避免重复初始化 消耗性能）
        /// </summary>
        /// <typeparam name="T"></typeparam>
        void UnRegisterController<T>() where T : IController;
        /// <summary>
        /// 注销并销毁控制器
        /// </summary>
        /// <typeparam name="T"></typeparam>
        void UnRegisterAndDestroy<T>() where T : IController;
        /// <summary>
        /// 获取控制器
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        T GetController<T>() where T : class, IController;
        /// <summary>
        /// 清空控制器列表
        /// </summary>
        void ClearAllControllers();
    }
}
