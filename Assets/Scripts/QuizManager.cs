using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class QuizManager : MonoBehaviour
{
    [SerializeField] private GameObject choicePrefab;
    [SerializeField] private Transform question;

    private List<string> possibleBugs;
    private List<Toggle> bugsChoices;

    public List<bool> activeBugs;
    private List<bool> activeBool;
    private int incorrectNum = 0;
    private bool isCorrect = false;

    [SerializeField] TextMeshProUGUI correctAnswer;
    [SerializeField] TextMeshProUGUI incorrectAnswer;
    [SerializeField] TextMeshProUGUI gameOverText;
    [SerializeField] GameObject minigamePanel;

    int currentAttempts = 3;
    int maxAttempts = 3;
    [SerializeField] TextMeshProUGUI attemptsText;

    [SerializeField] PlayerController playerController;

    [SerializeField] Button submitButton;
    [SerializeField] Button playAgainButton;


    private void Start()
    {
        
    }
    private void Awake()
    {
        possibleBugs = new List<string>
        {
            "Inverted movement",
            "Wrong bullet spawn location",
            "Movement affects rotation",
            "Ship not taking damage",
            "test1",
            //"test2",
            //"test3",
            //"test4"
        };

        bugsChoices = new List<Toggle> { };

        activeBugs = new List<bool>
        {
            false,
            false,
            false,
            false,
            false,
            //false,
            //false,
            //false
        };

        activeBool = new List<bool> { };

        InstantiateChoices();
    }

    void InstantiateChoices()
    {
        for (int i = 0; i < 4; i++)
        {


            int randomInt = Random.Range(0, possibleBugs.Count - 1);

            Debug.Log(randomInt);

            if (possibleBugs[randomInt] == "")
            {
                i--;
            }
            else
            {
                var choice = Instantiate(choicePrefab, question);
                Text choiceText = choice.GetComponentInChildren<Text>();
                Toggle choiceToggle = choice.GetComponentInChildren<Toggle>();
                choiceText.text = possibleBugs[randomInt];

                float activeChance = Random.Range(0f, 1f);
                if (activeChance > 0.5f)
                {
                    activeBugs[randomInt] = true;
                }
                else
                {
                    activeBugs[randomInt] = false;
                }

                activeBool.Add(activeBugs[randomInt]);
                bugsChoices.Add(choiceToggle);
                possibleBugs[randomInt] = "";
            }
        }

        for (int i = 0; i < activeBugs.Count; i++)
        {
            Debug.Log("activeBugs[" + i + "]" + activeBugs[i]);
        }
    }

    public void SubmitAnswer()
    {
        incorrectNum = 0;
        for (int i = 0; i < bugsChoices.Count; i++)
        {
            Debug.Log("bugsChoices["+i+"].isOn: " + bugsChoices[i].isOn);
            Debug.Log("activeBool["+i+"]" + activeBool[i]);
            if (bugsChoices[i].isOn != activeBool[i]) 
            {
                incorrectNum++;
            }
        }
        if (incorrectNum > 0)
        {
            isCorrect = false;
            currentAttempts--;

            if (currentAttempts <= 0)
            {
                currentAttempts = 0;
                attemptsText.text = "Attempts: " + currentAttempts.ToString();
                GameOver();
            }
            else
            {
                attemptsText.text = "Attempts: " + currentAttempts.ToString();
                incorrectAnswer.gameObject.SetActive(true);
                Invoke("ResetFeedback", 3f);
            }
        }
        else
        {
            isCorrect = true;
            incorrectAnswer.gameObject.SetActive(false);
            correctAnswer.gameObject.SetActive(true);
            WinGame();
        }
        Debug.Log(incorrectNum);
        Debug.Log(isCorrect);
    }

    void ResetFeedback()
    {
        incorrectAnswer.gameObject.SetActive(false);
        correctAnswer.gameObject.SetActive(false);
    }

    void GameOver()
    {
        Time.timeScale = 0f;
        gameOverText.gameObject.SetActive(true);
        submitButton.gameObject.SetActive(false);
        playAgainButton.gameObject.SetActive(true);

        // display gameover text, replace submit button with play again button
    }

    void WinGame()
    {
        Time.timeScale = 0f;
        submitButton.gameObject.SetActive(false);
        playAgainButton.gameObject.SetActive(true);
    }

    public void ResetMinigame()
    {
        Time.timeScale = 1f;
        string currentSceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(currentSceneName);

        //correctAnswer.gameObject.SetActive(false);
        //incorrectAnswer.gameObject.SetActive(false);
        //currentAttempts = maxAttempts;
        //attemptsText.text = "Attempts: " + currentAttempts.ToString();
    }

    //void ResetChoices()
    //{
    //    foreach(GameObject choice in activeBool)
    //    {
    //        Destroy(choice);
    //    }

    //    activeBool.Clear();
    //    bugsChoices.Clear();
    //}
}
