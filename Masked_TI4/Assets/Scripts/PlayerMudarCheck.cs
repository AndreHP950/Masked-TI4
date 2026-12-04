using Unity.VisualScripting;
using UnityEngine;

public class PlayerMudarCheck : MonoBehaviour
{
    public GameObject proxRespawn;
    

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            PlayerRespawn.instance.AtualizarRespawn(proxRespawn);
        }
    }
}
