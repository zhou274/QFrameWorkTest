using QFramework.Model;
using QFramework.UI;
using UnityEngine;

namespace QFramework.Main
{
    public class GameRoot : MonoBehaviour
    {
        private void Awake()
        {
            ResKit.Init();
            DontDestroyOnLoad(gameObject);
            GameArchitecture.Interface.GetModel<IGameConfigModel>();
            gameObject.AddComponent<LoginController>();
            UIKit.OpenPanel<LoginPanel>();
        }
    }
}
