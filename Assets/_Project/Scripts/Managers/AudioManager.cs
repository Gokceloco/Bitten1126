using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource shootAS;
    public AudioSource shotgunShootAS;
    public AudioSource enemyHitAS;
    public AudioSource enemyDieAS;
    public AudioSource enemyAttackAS;
    public AudioSource playerHitAS;
    public AudioSource playerDieAS;
    public AudioSource ambience1AS;

    public void PlayShootAS()
    {
        shootAS.Play();
    }

    public void PlayShotgunShootAS()
    {
        shotgunShootAS.Play();
    }

    public void PlayEnemyHitAS()
    {
        enemyHitAS.Play();
    }

    public void PlayEnemyDieAS()
    {
        enemyDieAS.Play();
    }

    public void PlayEnemyAttackAS()
    {
        enemyAttackAS.Play();
    }

    public void PlayPlayerHitAS()
    {
        playerHitAS.Play();
    }

    public void PlayPlayerDieAS()
    {
        playerDieAS.Play();
    }

    public void PlayAmbiance1AS()
    {
        ambience1AS.Play();
    }

    public void StopAmbiance1AS()
    {
        ambience1AS.Stop();
    }
}
