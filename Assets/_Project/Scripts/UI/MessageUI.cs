using System.Collections;
using TMPro;
using UnityEngine;

public class MessageUI : MonoBehaviour
{
    public TextMeshProUGUI msgTMP;

    private void Start()
    {
        msgTMP.gameObject.SetActive(false);
    }
    public void ShowMessage(string msg, float duration)
    {
        StartCoroutine(ShowMessageCoroutine(msg, duration));
    }

    IEnumerator ShowMessageCoroutine(string msg, float duration)
    {
        msgTMP.gameObject.SetActive(true);
        msgTMP.text = msg;

        yield return new WaitForSeconds(duration);

        msgTMP.gameObject.SetActive(false);
    }
}
