using UnityEngine;

public class ButtonScene : MonoBehaviour
{
    [SerializeField] private string sceneName;

    public void ChangeToScene()
    {
        Time.timeScale = 1;

        // Ahora usamos el SceneController para manejar el fade y el cambio de escena
        if (SceneController.Instance != null)
        {
            SceneController.Instance.ChangeRoom(sceneName);
        }
        else
        {
            Debug.LogWarning("⚠No se encontró SceneController en la escena. Cargando directamente...");
            UnityEngine.SceneManagement.SceneManager.LoadScene(sceneName);
        }
    }
}

