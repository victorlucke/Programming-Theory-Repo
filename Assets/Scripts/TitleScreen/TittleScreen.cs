#if UNITY_EDITOR
using UnityEditor;
#endif
using UnityEngine;
using UnityEngine.SceneManagement;

public class TittleScreen : MonoBehaviour
{
    
    public void Starting()
    {
        if(SceneManager.sceneCount > 0)
            SceneManager.LoadScene(1);
        else
            Debug.Log("No scene found");
    }

    public void Leaving()
    {
        #if UNITY_EDITOR
            EditorApplication.ExitPlaymode();
        #else
            Application.Quit();
        #endif
    }
}
