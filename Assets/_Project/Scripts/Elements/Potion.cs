using UnityEngine;

public class Potion : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameDirector.instance.LevelCompleted();
            gameObject.SetActive(false);
        }
    }
}
