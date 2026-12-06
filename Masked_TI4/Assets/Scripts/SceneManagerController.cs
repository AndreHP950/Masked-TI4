using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneManagerController : MonoBehaviour
{
    public static SceneManagerController instance;

    public GameObject[] checkpoints;
    private void Awake()
    {


        if (instance != null && instance != this)
        {
            Destroy(this);
        }

        else

        {
            instance = this;
        }
    }

    void Start()
    {
        DontDestroyOnLoad(gameObject);
    }
    void Update()
    {
     
    }

    
    public void LoadSceneByIndex(int index)
    {
        SceneManager.LoadScene(index);
    }

    
    public void LoadSceneByName(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
