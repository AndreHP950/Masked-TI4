using UnityEngine;

public class Cheats : MonoBehaviour
{
    public GameObject[] checkpoints;

    void Start()
    {

    }

    // Update is called once per frame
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
}
