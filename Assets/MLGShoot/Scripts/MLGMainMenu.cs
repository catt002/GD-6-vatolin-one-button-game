using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace MLGShoot
{
    public class MLGMainMenu : MonoBehaviour
    {
        public void PlayGame()
        {
            SceneManager.LoadScene("MLGGame");
        }

        public void QuitGame()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }
    }
}
