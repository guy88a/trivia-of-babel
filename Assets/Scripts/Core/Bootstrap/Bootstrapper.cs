using UnityEngine;

public class Bootstrapper : MonoBehaviour
{
    [Header("Startup References")]
    [SerializeField] private Camera startupCamera;

    [Header("Splash")]
    [SerializeField, Min(0f)] private float minimumSplashDuration = 2.0f;

    [Header("Scenes")]
    [SerializeField] private string loadingSceneName = "Loading";

    private static bool _bootstrapped;

    private StateMachine stateMachine;

    private void Awake()
    {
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
        stateMachine = new StateMachine();
        stateMachine.ChangeState(new SplashState(minimumSplashDuration, loadingSceneName));
    }

    private void Update()
    {
        stateMachine?.Update();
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
}