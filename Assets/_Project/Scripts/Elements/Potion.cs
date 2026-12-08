using DG.Tweening;
using UnityEngine;

public class Potion : MonoBehaviour
{
    private void Start()
    {
        transform.DOMoveY(1, 1).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutQuad);
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameDirector.instance.LevelCompleted();
            //gameObject.SetActive(false);
            transform.DOKill();
            transform.DOMoveY(2, 1).SetEase(Ease.OutQuad).OnComplete(()=>GameDirector.instance.fxManager.PlayCollectedFX(transform.position));
        }
    }
}
