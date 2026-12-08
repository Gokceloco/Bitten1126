using UnityEngine;

public class FXManager : MonoBehaviour
{
    public ParticleSystem bulletImpactPS;
    public ParticleSystem collectableCollectedPS;
    public float offsetFromWall = 1f;

    public void PlayBulletImpactPS(Vector3 pos, Vector3 dir)
    {
        var newPS = Instantiate(bulletImpactPS, transform);
        newPS.transform.position = pos - dir * offsetFromWall;
        newPS.Play();
    }
    public void PlayCollectedFX(Vector3 pos)
    {
        var newPS = Instantiate(collectableCollectedPS, transform);
        newPS.transform.position = pos;
        newPS.Play();
    }
}
