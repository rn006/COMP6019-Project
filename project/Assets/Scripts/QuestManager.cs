using NUnit.Framework;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QuestManager : MonoBehaviour
{
    public List<Quest> storyQuests = new List<Quest>();
    public List<Quest> challenges = new List<Quest>();
    public GameObject questButton;

    // For story quests
    public Transform storyContent;
    public TMP_Text questTitle;
    public TMP_Text questDesc;
    public TMP_Text questStatus;
    public TMP_Text questReward;

    // For challenges
    public Transform challengeContent;
    public TMP_Text challengeTitle;
    public TMP_Text challengeDesc;
    public TMP_Text challengeStatus;
    public TMP_Text challengeReward;

    ChallengeTracker challengeTracker;
    QuestTracker questTracker;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        storyQuests.Add(new Quest("The Beginning", "Kill all the fish.",5));
        storyQuests.Add(new Quest("Get Out of My Swamp!", "Slay the squids to clear this level.", 10));
        storyQuests.Add(new Quest("Getting Closer", "Eliminate every creature in this level to move on.", 50));
        storyQuests.Add(new Quest("Means to an End", "Terminate the last living beings on this planet.", 50));
        storyQuests.Add(new Quest("Take What's Yours", "Face the Dragon.", 50));

        challenges.Add(new Quest("First Blood", "Kill your first enemy.", 5));
        challenges.Add(new Quest("Chop Chop", "Kill 3 enemies within 5 seconds.", 10));
        challenges.Add(new Quest("Untouchable", "Clear a level without taking any damage.", 50));

        questTracker = GameManager.instance.questTracker;
        challengeTracker = GameManager.instance.challengeTracker;

        DisplayQuests();
        DisplayChallenges();
        UpdateChallenges();
        UpdateQuests();
    }

    void DisplayQuests()
    {
        foreach(Quest quest in storyQuests)
        {
            GameObject button = Instantiate(questButton, storyContent);
            button.GetComponentInChildren<TMP_Text>().text = quest.title;
            button.GetComponent<Button>().onClick.AddListener(() => ShowQuest(quest));
        }
    }

    void DisplayChallenges()
    {
        foreach (Quest quest in challenges)
        {
            GameObject button = Instantiate(questButton, challengeContent);
            button.GetComponentInChildren<TMP_Text>().text = quest.title;
            button.GetComponent<Button>().onClick.AddListener(() => ShowChallenge(quest));
        }
    }

    public void ShowQuest(Quest quest)
    {
        questTitle.text = quest.title;
        questDesc.text = quest.desc;
        questReward.text = "Reward: " + quest.reward + " coins";
        if (quest.completed)
        {
            questStatus.text = "Completed";
        }
        else
        {
            questStatus.text = "Incomplete";
        }
    }

    public void ShowChallenge(Quest challenge)
    {
        challengeTitle.text = challenge.title;
        challengeDesc.text = challenge.desc;
        challengeReward.text = "Reward: " + challenge.reward + " coins";

        if (challenge.completed)
        {
            challengeStatus.text = "Completed";
        }
        else
        {
            challengeStatus.text = "Incomplete";
        }
    }
    void UpdateChallenges()
    {
        challenges[0].completed = challengeTracker.firstBlood;
        challenges[1].completed = challengeTracker.chopChop;
        challenges[2].completed = challengeTracker.untouchable;
    }
    void UpdateQuests()
    {
        storyQuests[0].completed = questTracker.theBeginning;
        storyQuests[1].completed = questTracker.getOutOfMySwamp;
        storyQuests[2].completed = questTracker.gettingCloser;
        storyQuests[3].completed = questTracker.meansToAnEnd;
        storyQuests[4].completed = questTracker.takeWhatsYours;
    }
}
