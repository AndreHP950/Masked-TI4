
using UnityEngine;
using System.Collections;

public class GameOverSequence : MonoBehaviour
{
    private bool isWaiting = false;

    public void StartGameOver()
    {
        if (isWaiting)
            return;

        isWaiting = true;
        StartCoroutine(GameOverRoutine());
    }

    IEnumerator GameOverRoutine()
    {
        DissolveController.instance.Dissolve();

        yield return new WaitUntil(() => DissolveController.instance.FoiDisolvido());

        GameOverController.instance.TriggerGameOver();

        isWaiting = false;
    }
}
