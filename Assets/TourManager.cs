using System.Collections;
using UnityEngine;
using UnityEngine.XR;

public class TourManager : MonoBehaviour
{
    [Header("Panoramas (una por sala)")]
    public Texture2D[] panoramas;

    [Header("Renderer de la esfera (donde se aplica la textura)")]
    public Renderer panoramaRenderer;

    [Header("Nombre del parámetro de textura del material")]
    public string textureProperty = "_MainTex";

    [Header("Fade (opcional pero recomendado)")]
    public CanvasGroup fadeCanvas; // un canvas negro con alpha
    public float fadeTime = 0.25f;

    int index = 0;
    bool lastButtonState = false;
    bool changing = false;

    void Start()
    {
        ApplyPanorama(index);
        if (fadeCanvas) fadeCanvas.alpha = 0f;
    }

    void Update()
    {
        if (changing || panoramas == null || panoramas.Length == 0) return;

        bool pressed = GetAButtonDownEdge();
        if (pressed)
        {
            NextRoom();
        }
    }

    bool GetAButtonDownEdge()
    {
        // Botón A = primaryButton en el mando derecho
        var rightHand = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
        if (!rightHand.isValid) return false;

        bool button;
        if (rightHand.TryGetFeatureValue(CommonUsages.primaryButton, out button))
        {
            bool downEdge = (button && !lastButtonState);
            lastButtonState = button;
            return downEdge;
        }
        return false;
    }

    public void NextRoom()
    {
        int next = (index + 1) % panoramas.Length;
        StartCoroutine(ChangeRoomRoutine(next));
    }

    IEnumerator ChangeRoomRoutine(int next)
    {
        changing = true;

        if (fadeCanvas) yield return Fade(1f);
        index = next;
        ApplyPanorama(index);
        if (fadeCanvas) yield return Fade(0f);

        changing = false;
    }

    void ApplyPanorama(int i)
    {
        if (!panoramaRenderer || panoramas[i] == null) return;
        panoramaRenderer.material.SetTexture(textureProperty, panoramas[i]);
    }

    IEnumerator Fade(float target)
    {
        float start = fadeCanvas.alpha;
        float t = 0f;
        while (t < fadeTime)
        {
            t += Time.deltaTime;
            fadeCanvas.alpha = Mathf.Lerp(start, target, t / fadeTime);
            yield return null;
        }
        fadeCanvas.alpha = target;
    }
}
