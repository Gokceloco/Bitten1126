using UnityEngine;

public class Healthbar : MonoBehaviour
{
    public Transform fillBarPivot;

    private void Start()
    {
        gameObject.SetActive(false);
    }

    public void SetHealth(float ratio)
    {
        fillBarPivot.localScale = new Vector3(ratio, 1, 1);
        if (ratio <= 0)
        {
            gameObject.SetActive(false);
        }
        else if (ratio >= 1)
        {
            gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(true);
        }
    }

    private void LateUpdate()
    {
        transform.LookAt(transform.position + Vector3.back);
    }
}
