
using UnityEngine;
using UnityEngine.SceneManagement;

public class WebGLSceneLoader : MonoBehaviour
{
    private void Start()
    {
        SceneManager.LoadScene("dic_discovery");
    }
}