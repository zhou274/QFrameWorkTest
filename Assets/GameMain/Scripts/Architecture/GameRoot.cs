using QFramework.UI;
using UnityEngine;

namespace QFramework.Main
{
    public class GameRoot : MonoSingleton<GameRoot>
    {
        [HideInInspector ]public ControllerManager controllerManager;
        
        private void Awake()
        {
            controllerManager=FindObjectOfType<ControllerManager>();
        }

        private void Start()
        {
            UIKit.OpenPanel<LoginPanel>();
        }
        
    }
}
