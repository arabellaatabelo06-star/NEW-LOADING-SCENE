using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LoadingManager : MonoBehaviour
{
    public GameObject menu_LoadingScreenObject;
    public Slider ProgressBar;
    public TMP_Text LoadingText;

    private void Start()
    {
        SwitchToScene(1); // Login scene
    }

    public void SwitchToScene(int id)
    {
        menu_LoadingScreenObject.SetActive(true);
        ProgressBar.value = 0;

        if (LoadingText != null)
            LoadingText.text = "LOADING... 0%";

        StartCoroutine(SwitchToSceneAsync(id));
    }

    IEnumerator SwitchToSceneAsync(int id)
    {
        float minimumLoadTime = 15f;
        float timer = 0f;

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(id);
        asyncLoad.allowSceneActivation = false;

        while (timer < minimumLoadTime)
        {
            timer += Time.deltaTime;

            float t = timer / minimumLoadTime;
            float progress = Mathf.SmoothStep(0f, 1f, t);
            ProgressBar.value = progress;

            int percent = Mathf.RoundToInt(progress * 100f);

            if (LoadingText != null)
                LoadingText.text = "LOADING... " + percent + "%";

            yield return null;
        }

        ProgressBar.value = 1f;

        if (LoadingText != null)
            LoadingText.text = "LOADING... 100%";

        yield return new WaitForSeconds(0.3f);

        asyncLoad.allowSceneActivation = true;
    }
}