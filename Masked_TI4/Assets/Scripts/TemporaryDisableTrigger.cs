
using UnityEngine;
using System.Collections;

public class TriggerAnimator : MonoBehaviour
{
    public Animator animator;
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

            animator.SetBool("Apertou", true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            timer = StartCoroutine(ActivateAnimator());
        }
    }

    IEnumerator ActivateAnimator()
    {
        yield return new WaitForSeconds(activationDelay);

        animator.enabled = true;
        timer = null;
    }
}

