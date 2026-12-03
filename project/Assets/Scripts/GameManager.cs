using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public QuestTracker questTracker;
    public ChallengeTracker challengeTracker;

    public int currentLevel = 1;
    public int totalLevels = 4;

    public bool levelCleared = false;

    public string[] levelScenes;

    private void Awake()
    {
        //Prevent duplicate GameManagers
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += SceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= SceneLoaded;
    }

    void SceneLoaded(Scene scene, LoadSceneMode mode)
    {
        for (int i = 0; i < levelScenes.Length; i++)
        {
            if (scene.name == levelScenes[i])
            {
                currentLevel = i + 1;
                levelCleared = false;

                GameObject player = GameObject.FindGameObjectWithTag("Player");
                GameObject spawn = GameObject.FindGameObjectWithTag("SpawnPoint");

                Rigidbody rb = player.GetComponent<Rigidbody>();

                rb.position = spawn.transform.position;
                rb.rotation = spawn.transform.rotation;
                rb.linearVelocity = Vector3.zero;
                rb.angularVelocity = Vector3.zero;

                questTracker.StartLevel(currentLevel);

                Debug.Log("Current level: " + currentLevel);
                break;
            }
        }
    }

    public void LevelCleared()
    {
        if (!levelCleared)
        {
            levelCleared = true;
            Debug.Log("Level " + currentLevel + " cleared!");
            if (currentLevel == totalLevels)
            {
                Debug.Log("Game completed!");
            }
            else
            {
                Invoke("NextLevel", 3f);
            }
        }
    }

    public void NextLevel()
    {
        if (levelCleared && currentLevel < totalLevels)
        {
            SceneManager.LoadScene(levelScenes[currentLevel]);
        }
    }
}