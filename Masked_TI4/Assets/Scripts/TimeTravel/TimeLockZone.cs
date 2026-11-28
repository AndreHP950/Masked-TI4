using UnityEngine;

[RequireComponent(typeof(Collider))]
public class TimeLockZone : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        if (TimeTravelManager.Instance != null)
            TimeTravelManager.Instance.LockTravel();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag)) return;

        if (TimeTravelManager.Instance != null)
            TimeTravelManager.Instance.UnlockTravel();
    }
}