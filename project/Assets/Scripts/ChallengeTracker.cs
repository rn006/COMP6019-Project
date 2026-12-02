using System.Collections.Generic;
using UnityEngine;

public class ChallengeTracker : MonoBehaviour
{
    int enemiesKilled = 0;
    bool damageTaken = false;

    List<float> killTimes = new List<float>();

    public bool firstBlood = false;
    public bool chopChop = false;
    public bool untouchable = false;

    public void EnemyKilled()
    {
        enemiesKilled++;

        //First Blood
        if (!firstBlood && enemiesKilled >= 1)
        {
            firstBlood = true;
            Debug.Log("Challenge completed: First Blood");
        }

        //Store the time of the kill
        killTimes.Add(Time.time);

        //Remove kills that happened more than 5 seconds ago
        killTimes.RemoveAll(time => Time.time - time > 5f);

        //Chop Chop
        if (!chopChop && killTimes.Count >= 3)
        {
            chopChop = true;
            Debug.Log("Challenge completed: Chop Chop");
        }
    }

    public void DamageTaken()
    {
        damageTaken = true;
    }

    public void LevelCleared()
    {
        //Untouchable
        if (!untouchable && !damageTaken)
        {
            untouchable = true;
            Debug.Log("Challenge completed: Untouchable");
        }
    }

    public void ResetLevel()
    {
        damageTaken = false;
        killTimes.Clear();
    }
}
