
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneChangeAfterDelay : MonoBehaviour
{
    [Header("Scene Settings")]
    public string sceneName;        // Scene to load
    public float timeDelay = 2f;    // Delay before switching


    void Start()
    {
        ChangeSceneWithDelay();
    }
    // Call this when level is completed
    public void ChangeSceneWithDelay()
    {
        StartCoroutine(LoadScene());
    }

    private IEnumerator LoadScene()
    {
        yield return new WaitForSeconds(timeDelay);

        SceneManager.LoadScene(sceneName);
    }
}
