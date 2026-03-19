using UnityEngine;
using UnityEngine.SceneManagement;

public class SplashState : IState
{
    private readonly float minimumDuration;
    private readonly string nextSceneName;

    private float enterTime;
    private bool hasLoadedNextScene;

    public SplashState(float minimumDuration, string nextSceneName)
    {
        this.minimumDuration = minimumDuration;
        this.nextSceneName = nextSceneName;
    }

    public void Enter()
    {
        enterTime = Time.realtimeSinceStartup;
        hasLoadedNextScene = false;
    }

    public void Exit()
    {
    }

    public void Update()
    {
        if (hasLoadedNextScene)
        {
            return;
        }

        if (Time.realtimeSinceStartup - enterTime < minimumDuration)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(nextSceneName))
        {
            Debug.LogError("SplashState: Next scene name is empty.");
            return;
        }

        hasLoadedNextScene = true;
        SceneManager.LoadScene(nextSceneName);
    }
}