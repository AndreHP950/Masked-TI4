
using UnityEngine;
using System.Collections;

public class TriggerController : MonoBehaviour
{
    [Header("GameObject")]
    public GameObject objectToActivate;

    [Header("Animator")]
    public Animator animator;

    [Header("Tempo")]
    public float activationDelay = 5f;

    private Coroutine timer;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (timer != null)
            {
                StopCoroutine(timer);
                timer = null;
            }

            objectToActivate.SetActive(false);
            animator.SetBool("Apertando", true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            animator.SetBool("Apertando", false);
            if (timer != null)
                StopCoroutine(timer);

            timer = StartCoroutine(ActivateObjects());
        }
    }

    IEnumerator ActivateObjects()
    {
        yield return new WaitForSeconds(activationDelay);

        objectToActivate.SetActive(true);
        animator.enabled = true;

        timer = null;
    }
}
