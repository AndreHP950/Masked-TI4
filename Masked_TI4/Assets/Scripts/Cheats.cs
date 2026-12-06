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
            RollerTrap[] traps = FindObjectsByType<RollerTrap>(FindObjectsSortMode.None);

            foreach (RollerTrap trap in traps)
            {
                trap.TargetMorreu();
            }
            PlayerRespawn.instance.SetCheckpoint(checkpoints[0].transform);
            PlayerRespawn.instance.Respawn();
            foreach (RollerTrap trap in traps)
            {
                trap.TargetReviveu();
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            RollerTrap[] traps = FindObjectsByType<RollerTrap>(FindObjectsSortMode.None);

            foreach (RollerTrap trap in traps)
            {
                trap.TargetMorreu();
            }
            PlayerRespawn.instance.SetCheckpoint(checkpoints[1].transform);
            PlayerRespawn.instance.Respawn();
            foreach (RollerTrap trap in traps)
            {
                trap.TargetReviveu();
            }
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            RollerTrap[] traps = FindObjectsByType<RollerTrap>(FindObjectsSortMode.None);

            foreach (RollerTrap trap in traps)
            {
                trap.TargetMorreu();
            }
            PlayerRespawn.instance.SetCheckpoint(checkpoints[2].transform);
            PlayerRespawn.instance.Respawn();
            foreach (RollerTrap trap in traps)
            {
                trap.TargetReviveu();
            }
        }
    }
}
