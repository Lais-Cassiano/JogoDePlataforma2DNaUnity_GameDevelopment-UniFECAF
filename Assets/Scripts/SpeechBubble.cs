using UnityEngine;
using System.Collections;

public class SpeechBubble : MonoBehaviour
{
    void Start()
    {
        StartCoroutine(HideBubble());
    }

    IEnumerator HideBubble()
    {
        yield return new WaitForSeconds(3f);

        gameObject.SetActive(false);
    }
}
