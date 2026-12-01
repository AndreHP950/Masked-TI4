using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Collider))]
public class AutoDoor : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";
    [SerializeField] private string openParamName = "IsOpen";

    private Animator animator;
    private int playersInside = 0;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playersInside++;
        animator.SetBool(openParamName, true);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        playersInside = Mathf.Max(0, playersInside - 1);
        if (playersInside == 0)
        {
            animator.SetBool(openParamName, false);
        }
    }
}