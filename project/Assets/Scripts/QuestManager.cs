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


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        storyQuests.Add(new Quest("Test", "svdkb djbflkjsbd sdjbkfbl",5));
        storyQuests.Add(new Quest("Test2", "svdkb djbflkjsbd sdjbkfbl", 10));
        storyQuests.Add(new Quest("Test3", "svdkb djbflkjsbd sdjbkfbl", 50));

        challenges.Add(new Quest("Test4", "sgfd fhsdh treh4ht", 5));
        challenges.Add(new Quest("Test5", "sgfd fhsdh treh4ht", 10));
        challenges.Add(new Quest("Test6", "sgfd fhsdh treh4ht", 50));

        DisplayQuests();
        DisplayChallenges();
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

    // Update is called once per frame
    void Update()
    {
        
    }
}
