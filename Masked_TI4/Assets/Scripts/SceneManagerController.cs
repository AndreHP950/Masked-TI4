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
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            PlayerRespawn.instance.SetCheckpoint(checkpoints[0].transform);
            PlayerRespawn.instance.Respawn();
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            PlayerRespawn.instance.SetCheckpoint(checkpoints[1].transform);
            PlayerRespawn.instance.Respawn();
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            PlayerRespawn.instance.SetCheckpoint(checkpoints[2].transform);
            PlayerRespawn.instance.Respawn();
        }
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
