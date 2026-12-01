using UnityEngine;

public class QuestTracker : MonoBehaviour
{
    public int currentLevel = 1;

    public int enemiesRemaining;

    public bool theBeginning = false;
    public bool getOutOfMySwamp = false;
    public bool gettingCloser = false;
    public bool meansToAnEnd = false;
    public bool takeWhatsYours = false;

    public ChallengeTracker challengeTracker;

    public void StartLevel(int level)
    {
        currentLevel = level;
        enemiesRemaining = GameObject.FindGameObjectsWithTag("Enemy").Length;
        challengeTracker.ResetLevel();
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

    public void LevelCleared()
    {
        if (currentLevel == 1 && !theBeginning)
        {
            theBeginning = true;
            Debug.Log("Quest completed: The Beginning");
        }
        else if (currentLevel == 2 && !getOutOfMySwamp)
        {
            getOutOfMySwamp = true;
            Debug.Log("Quest completed: Get Out of My Swamp!");
        }
        else if (currentLevel == 3 && !gettingCloser)
        {
            gettingCloser = true;
            Debug.Log("Quest completed: Getting Closer");
        }
        else if (currentLevel == 4 && !meansToAnEnd)
        {
            meansToAnEnd = true;
            Debug.Log("Quest completed: Means to an End");
        }
        else if (currentLevel == 5 && !takeWhatsYours)
        {
            takeWhatsYours = true;
            Debug.Log("Quest completed: Take What's Yours");
        }
        challengeTracker.LevelCleared();
        GameManager.instance.LevelCleared();
    }
}
