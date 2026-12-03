using UnityEngine;

public class FXManager : MonoBehaviour
{
    public ParticleSystem bulletImpactPS;
    public float offsetFromWall = 1f;

    public void PlayBulletImpactPS(Vector3 pos, Vector3 dir)
    {
        var newPS = Instantiate(bulletImpactPS, transform);
        newPS.transform.position = pos - dir * offsetFromWall;
        newPS.Play();
    }
}
