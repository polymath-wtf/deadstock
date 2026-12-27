using UnityEngine;

namespace TD.App
{
    public sealed class BootEntry : MonoBehaviour
    {
        [SerializeField] GameApp app;

        void Start() => GameApp.Get(app).OpenMenu();
    }
}
