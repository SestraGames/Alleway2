using UnityEngine;
using UnityEngine.SceneManagement;

public class UIMainScene : MonoBehaviour
{
    public static UIMainScene Instance { get; private set; }
    public void ReturnToMain()
    {
        SceneManager.LoadScene(0);
    }
}
