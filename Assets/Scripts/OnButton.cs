using UnityEngine;

// En el botón "Jugar" del menú: OnClick -> OnButtonDown()
public class OnButton : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = "GameScene";

    public void OnButtonDown()
    {
        if (SceneLoader.instance != null)
            SceneLoader.instance.LoadScene(sceneToLoad);
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneToLoad);
    }
}
