using UnityEngine;

public class ElevadorSaiuNivel2 : MonoBehaviour
{
    public Transform checkpoint;
    public Animator animator;

    public GasZoneTrigger gasniveltut;
    public GasZoneTrigger gasnivelatual;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerRespawn.instance.SetCheckpoint(checkpoint);
            animator.SetBool("Saiu", true);
            gasniveltut.enabled = false;
            gasnivelatual.enabled = true;
        }
        
    }
}
