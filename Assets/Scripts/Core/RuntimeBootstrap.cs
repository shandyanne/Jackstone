using UnityEngine;

namespace Jackstone
{
    public class RuntimeBootstrap : MonoBehaviour
    {
        [SerializeField] private int targetFrameRate = 60;

        private void Awake()
        {
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = targetFrameRate;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Debug.Log($"[Jackstone] Target frame rate {targetFrameRate}");
        }
    }
}
