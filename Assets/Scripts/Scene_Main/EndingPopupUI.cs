using System.Collections;
using UnityEngine;

public class EndingPopupUI : MonoBehaviour
{
    public RectTransform panel;
    public float slideDuration = 0.5f;

    private Vector2 centerPos;
    private Vector2 offscreenTopPos;

    private void Awake()
    {
        centerPos = panel.anchoredPosition;

        float canvasHeight =
            panel.GetComponentInParent<Canvas>().GetComponent<RectTransform>().rect.height;

        offscreenTopPos = centerPos + Vector2.up * canvasHeight;

        panel.anchoredPosition = offscreenTopPos;
    }

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public void Show()
    {
        gameObject.SetActive(true);
        StopAllCoroutines();
        StartCoroutine(SlideIn());
    }

    IEnumerator SlideIn()
    {
        float t = 0f;
        while (t < slideDuration)
        {
            t += Time.deltaTime;
            float p = t / slideDuration;
            panel.anchoredPosition =
                Vector2.Lerp(offscreenTopPos, centerPos, p);
            yield return null;
        }

        panel.anchoredPosition = centerPos;
    }
}