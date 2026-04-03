using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class LoadingManager : MonoBehaviour
{
    [Header("Canvas")]
    public GameObject canvasLoading;
    public GameObject canvasMenu;
    public GameObject canvasSetting;

    [Header("Loading UI")]
    public Slider loadingBar;
    public Text loadingText;

    [Header("Setting")]
    public float loadingTime = 3f;

    void Awake()
    {
        // Paksa kondisi awal (anti bug)
        canvasLoading.SetActive(true);
        canvasMenu.SetActive(false);

        if (canvasSetting != null)
            canvasSetting.SetActive(false);

        // Reset loading bar
        if (loadingBar != null)
            loadingBar.value = 0;
    }

    void Start()
    {
        StartCoroutine(LoadingProcess());
    }

    IEnumerator LoadingProcess()
    {
        float time = 0;

        while (time < loadingTime)
        {
            time += Time.deltaTime;
            float progress = time / loadingTime;

            // Update loading bar
            if (loadingBar != null)
                loadingBar.value = progress;

            // Update text (optional)
            if (loadingText != null)
                loadingText.text = "Loading " + Mathf.RoundToInt(progress * 100) + "%";

            yield return null;
        }

        // STOP loading bar di 100%
        if (loadingBar != null)
            loadingBar.value = 1f;

        // Pindah ke menu
        canvasLoading.SetActive(false);
        canvasMenu.SetActive(true);
       
    }

    public void OpenSetting()
    {
        canvasMenu.SetActive(false);
        canvasSetting.SetActive(true);
    }

    public void BackToMenu()
    {
        canvasSetting.SetActive(false);
        canvasMenu.SetActive(true);
    }
}