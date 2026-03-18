using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Bootstrapper : MonoBehaviour
{
    [Header("Startup References")]
    [SerializeField] private Camera startupCamera;

    [Header("Splash")]
    [SerializeField, Min(0f)] private float minimumSplashDuration = 2.0f;

    [Header("Scenes")]
    [SerializeField] private string loadingSceneName = "Loading";

    private static bool _bootstrapped;
    private float _awakeTime;

    private void Awake()
    {
        _awakeTime = Time.realtimeSinceStartup;

        if (_bootstrapped)
        {
            Destroy(gameObject);
            return;
        }

        _bootstrapped = true;

        ValidateReferences();
        InitializePersistence();
        InitializeCamera();
        InitializeAudio();
    }

    private void Start()
    {
        StartCoroutine(BootstrapFlow());
    }

    private void ValidateReferences()
    {
        if (startupCamera == null)
        {
            startupCamera = Camera.main;
        }

        if (startupCamera == null)
        {
            Debug.LogError("Bootstrapper: No startup camera found in the Bootstrap scene.");
        }

        if (string.IsNullOrWhiteSpace(loadingSceneName))
        {
            Debug.LogError("Bootstrapper: Loading scene name is empty.");
        }
    }

    private void InitializePersistence()
    {
        DontDestroyOnLoad(gameObject);

        if (startupCamera != null)
        {
            DontDestroyOnLoad(startupCamera.gameObject);
        }
    }

    private void InitializeCamera()
    {
        if (startupCamera == null)
        {
            return;
        }

        startupCamera.enabled = true;
    }

    private void InitializeAudio()
    {
        GameObject audioRoot = new GameObject("AudioRoot");
        DontDestroyOnLoad(audioRoot);

        AudioSource audioSource = audioRoot.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
    }

    private IEnumerator BootstrapFlow()
    {
        float remainingTime = minimumSplashDuration - (Time.realtimeSinceStartup - _awakeTime);

        if (remainingTime > 0f)
        {
            yield return new WaitForSeconds(remainingTime);
        }

        if (!string.IsNullOrWhiteSpace(loadingSceneName))
        {
            SceneManager.LoadScene(loadingSceneName);
        }
    }
}