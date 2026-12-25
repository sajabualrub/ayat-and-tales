using AyatTales.Core;
using AyatTales.Quran;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AyatTales.App
{
    /// <summary>
    /// First thing that runs: verifies the Quran data and registers core services.
    /// Lives in the Bootstrap scene and survives scene loads.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private QuranDataConfig quranData;

        [Tooltip("Scene loaded once services are ready.")]
        [SerializeField] private string firstScene;

        private static bool initialized;

        private void Awake()
        {
            if (initialized)
            {
                Destroy(gameObject);
                return;
            }
            initialized = true;
            DontDestroyOnLoad(gameObject);

            if (quranData == null)
            {
                GameLog.Error("Bootstrap", "QuranDataConfig is not assigned.");
                return;
            }

            ServiceLocator.Register<IQuranDatabase>(quranData.Load());

            if (!string.IsNullOrEmpty(firstScene)) SceneManager.LoadScene(firstScene);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            initialized = false;
            ServiceLocator.Clear();
        }
    }
}
