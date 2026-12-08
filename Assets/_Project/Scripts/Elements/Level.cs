using UnityEngine;

public class Level : MonoBehaviour
{
    public void StartLevel()
    {

    }

    public bool EnemyLeftInLevel()
    {
        var enemies = GetComponentsInChildren<Enemy>();
        var enemyLeft = false;

        foreach (var e in enemies)
        {
            if (e.actionState != ActionState.Dead)
            {
                enemyLeft = true;
            }
        }

        return enemyLeft;
    }
}
