using UnityEngine;

public class QuestTracker : MonoBehaviour
{
    public int currentLevel = 1;

    public int enemiesRemaining;

    public bool theBeginning = false;
    public bool castaways = false;
    public bool gettingCloser = false;
    public bool overkill = false;
    public bool theEnd = false;

    public ChallengeTracker challengeTracker;

    public void StartLevel(int level)
    {
        currentLevel = level;
        enemiesRemaining = GameObject.FindGameObjectsWithTag("Enemy").Length;
        challengeTracker.ResetLevel();
        Debug.Log("Initial enemy count: " + enemiesRemaining);
    }

    public void EnemyKilled()
    {
        if (enemiesRemaining > 0)
        {
            enemiesRemaining--;
            Debug.Log("Enemies remaining: " + enemiesRemaining);
            if (enemiesRemaining == 0)
            {
                LevelCleared();
            }
        }
    }
    public void InventoryOpened()
    {
        if (!theBeginning)
        {
            theBeginning = true;
            Debug.Log("Quest completed: The Beginning");
        }
    }

    public void LevelCleared()
    {
        if (currentLevel == 3 && !castaways)
        {
            castaways = true;
            Debug.Log("Quest completed: Castaways");
        }
        else if (currentLevel == 3 && !gettingCloser)
        {
            gettingCloser = true;
            Debug.Log("Quest completed: Getting Closer");
        }
        else if (currentLevel == 2 && !overkill)
        {
            overkill = true;
            Debug.Log("Quest completed: Overkill");
        }
        else if (currentLevel == 4 && !theEnd)
        {
            theEnd = true;
            Debug.Log("Quest completed: The End");
        }
        challengeTracker.LevelCleared();
        GameManager.instance.LevelCleared();
    }
}
