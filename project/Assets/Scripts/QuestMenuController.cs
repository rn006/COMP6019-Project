using UnityEngine;
using UnityEngine.SceneManagement;

public class QuestMenuController : MonoBehaviour
{
    public Canvas StoryCanvas;
    public Canvas ChallengesCanvas;
    public void showStory()
    {
        StoryCanvas.GetComponent<Canvas>().enabled = true;
        ChallengesCanvas.GetComponent<Canvas>().enabled = false;
    }

    public void showChallenges()
    {
        ChallengesCanvas.GetComponent<Canvas>().enabled = true;
        StoryCanvas.GetComponent<Canvas>().enabled = false;
    }
}
