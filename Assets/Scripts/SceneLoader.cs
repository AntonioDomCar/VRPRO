using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Pantalla de carga con OVROverlay entre la escena de menú y la de juego.
public class SceneLoader : MonoBehaviour
{
    public OVROverlay overlay_Background;
    public OVROverlay overlay_LoadingText;
    [SerializeField] private float minLoadingTime = 4f;
    [SerializeField] private float textDistance = 3f;

    public static SceneLoader instance;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        SetOverlays(false);
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(ShowOverlayAndLoad(sceneName));
    }

    IEnumerator ShowOverlayAndLoad(string sceneName)
    {
        PlaceTextInFrontOfPlayer();
        SetOverlays(true);

        yield return new WaitForSeconds(minLoadingTime);

        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        while (!asyncLoad.isDone)
            yield return null;

        SetOverlays(false);
    }

    void PlaceTextInFrontOfPlayer()
    {
        if (overlay_LoadingText == null) return;

        Camera cam = Camera.main; // CenterEyeAnchor tiene la etiqueta MainCamera
        if (cam == null) return;

        // Dirección a la que mira el jugador, en horizontal
        Vector3 forward = cam.transform.forward;
        forward.y = 0f;
        forward = forward.sqrMagnitude > 0.001f ? forward.normalized : Vector3.forward;

        overlay_LoadingText.transform.position = cam.transform.position + forward * textDistance;
        overlay_LoadingText.transform.rotation = Quaternion.LookRotation(forward);
    }

    void SetOverlays(bool state)
    {
        if (overlay_Background != null) overlay_Background.enabled = state;
        if (overlay_LoadingText != null) overlay_LoadingText.enabled = state;
    }
}
