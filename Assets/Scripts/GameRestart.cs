using UnityEngine;
using UnityEngine.SceneManagement;

// Pressing R reloads the active scene. Static state (ammo) is not reset by a scene
// reload, so it is reset here too.
public static class GameRestart
{
    const KeyCode RestartKey = KeyCode.R;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void CreateListener()
    {
        GameObject listener = new GameObject("GameRestartListener");
        Object.DontDestroyOnLoad(listener);
        listener.AddComponent<RestartListener>();
    }

    public static void Restart()
    {
        GlobalAmmo.handgunAmmoCount = GlobalAmmo.StartingAmmo;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    class RestartListener : MonoBehaviour
    {
        void Update()
        {
            if (Input.GetKeyDown(RestartKey))
            {
                Restart();
            }
        }
    }
}
