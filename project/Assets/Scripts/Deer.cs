using UnityEngine;

public class Deer : MonoBehaviour
{
    int hp = 100;
    bool canBeHit = true;

    public void Hit(int _damage)
    {
        //If we can be hit
        if (canBeHit)
        {
            //Remove _damage value from hp
            hp -= _damage;

            //If hp is less than 1
            if (hp < 1)
            {
                canBeHit = false;

                //Update quest and challenge trackers
                GameManager.instance.challengeTracker.EnemyKilled();
                GameManager.instance.questTracker.EnemyKilled();

                //Destroy
                Destroy(gameObject, 2f);
            }
        }
    }
}

