using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PopUp : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeDuration = 0.5f;

    private void Start()
    {
        canvasGroup.alpha = 0.0f;
        this.gameObject.SetActive(false);
    }

    public void ShowPopUp() 
    {
        this.gameObject.SetActive(true);

        StartCoroutine(FadeIn());
    }

    public void ClosePopUp() 
    {
        StartCoroutine(Fadeout());
    }

    IEnumerator FadeIn() 
    {
        float time = 0.0f;
        while (time < fadeDuration) 
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(0.0f, 1.0f, time / fadeDuration);
            yield return null;
        }
    }

    IEnumerator Fadeout()
    {
        float time = 0.0f;
        while (time < fadeDuration)
        {
            time += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1.0f, 0.0f, time / fadeDuration);
            yield return null;
        }
        this.gameObject.SetActive(false);
    }
}
