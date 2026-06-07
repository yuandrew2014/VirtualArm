using UnityEngine;
using System.Collections.Generic;
using System;
using TMPro;
using UnityEngine.UI;

public class CanvasController : MonoBehaviour
{
    public TMP_Text questionText;
    public TMP_Text option1Text;
    public TMP_Text option2Text;
    public TMP_Text option3Text;
    public TMP_Text option4Text;
    public TMP_Text correctnessText;
    public TMP_Text output;
    public TMP_Text counter;
    public MusicRewardSystem musicRewardSystem;

    TextAsset questioncsv;
    

    public Button button1;
    public Button button2;
    public Button button3;
    public Button button4;
    public Button nextButton;

    int answeredQuestions = 0;
    int totalQuestions = 0;

    int currentIndex;
    string correctAnswer;
    string currentInput = "";
    string lastGesture = "";

    const string allChars = "abcdefghijklmnopqrstuvwxyz0123456789";
    List<List<string>> questionList = new List<List<string>>();
    Dictionary<int, TMP_Text> optionMap;


    void UpdateOptions()
    {
        char nextChar = correctAnswer[currentInput.Length];

        // Build distractor pool from full char set minus the correct next char
        List<char> distractors = new List<char>();
        foreach (char c in allChars)
        {
            if (c != nextChar)
                distractors.Add(c);
        }

        // Correct char + 3 random distractors
        List<char> optionPool = new List<char>() { nextChar };
        for (int i = 0; i < 3; i++)
        {
            int ri = UnityEngine.Random.Range(0, distractors.Count);
            optionPool.Add(distractors[ri]);
            distractors.RemoveAt(ri);
        }

        // Shuffle
        for (int i = optionPool.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            char temp = optionPool[i];
            optionPool[i] = optionPool[j];
            optionPool[j] = temp;
        }

        optionMap[1].text = optionPool[0].ToString();
        optionMap[2].text = optionPool[1].ToString();
        optionMap[3].text = optionPool[2].ToString();
        optionMap[4].text = optionPool[3].ToString();
    }

    void LoadQuestion()
    {
        currentInput = "";
        lastGesture = "";
        output.text = "";
        correctnessText.text = "";

        currentIndex = UnityEngine.Random.Range(0, questionList.Count);
        questionText.text = questionList[currentIndex][0];
        correctAnswer = questionList[currentIndex][1];

        UpdateOptions();
    }

    void SetButtonsInteractable(bool state)
    {
        button1.interactable = state;
        button2.interactable = state;
        button3.interactable = state;
        button4.interactable = state;
        nextButton.interactable = state;
    }

    void NextQuestion()
    {
        SetButtonsInteractable(true);
        LoadQuestion();
        
    }

    public void buttonClicker(string gesture)
    {
        // Block gestures during transition and debounce repeated same gesture
        if (!button1.interactable) return;
        if (gesture == lastGesture) return;
        lastGesture = gesture;

        switch (gesture)
        {
            case "fist": button1.onClick.Invoke(); break;
            case "spread": button2.onClick.Invoke(); break;
            case "point": button3.onClick.Invoke(); break;
            case "pinky": button4.onClick.Invoke(); break;
        }
    }

    public void ClickNext()
    {
        if (questionList.Count == 0)
        {
            SetButtonsInteractable(false);
            correctnessText.text = "Finished, now restarting!";
            answeredQuestions = 0;
            Invoke("RestartCards", 2f);
        }
        else
        {
            questionList.Remove(questionList[currentIndex]);
            answeredQuestions++;
            musicRewardSystem.CorrectAnswerMusic();
            NextQuestion();
        }
    }

    void RestartCards()
    {
        GenerateQuestionList();
        totalQuestions = questionList.Count;
        NextQuestion();
    }
    public void CheckAnswer(string selectedChar)
    {
        currentInput += selectedChar;
        output.text = currentInput;

        if (!correctAnswer.StartsWith(currentInput))
        {
            correctnessText.text = "Wrong letter!";
            currentInput = currentInput.Substring(0, currentInput.Length - 1);
            output.text = currentInput;
            return;
        }

        if (currentInput == correctAnswer)
        {
            correctnessText.text = "Correct!";
            SetButtonsInteractable(false);
            questionList.Remove(questionList[currentIndex]);
            answeredQuestions++;
            musicRewardSystem.CorrectAnswerMusic();
            if (questionList.Count == 0)
            {
                correctnessText.text = "Finished, now restarting!";
                answeredQuestions = 0;
                Invoke("RestartCards", 2f);
            }
            else
            {
                Invoke("NextQuestion", 1.5f);
            }
        }
        else
        {
            correctnessText.text = "Keep going...";
            UpdateOptions(); // refresh buttons for next character needed
        }
    }
    void Shuffle<T>(List<T> list)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = UnityEngine.Random.Range(0, n + 1);
            (list[k], list[n]) = (list[n], list[k]);
        }
    }
    public void GenerateQuestionList()
    {
        string[] questions = questioncsv.text.Split(new char[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
        foreach (string question in questions)
        {
            string[] values = question.Split(',');
            if (values.Length < 3) continue;

            List<string> pair = new List<string> { values[1].Trim(), values[2].Trim() };
            questionList.Add(pair);
        }
        Shuffle(questionList);
    }

    void Start()
    {
        questioncsv = Resources.Load<TextAsset>("questions");
        if (questioncsv == null)
        {
            Debug.LogError("CSV not found in Resources!");
            return;
        }

        GenerateQuestionList();

        optionMap = new Dictionary<int, TMP_Text>()
        {
            { 1, option1Text },
            { 2, option2Text },
            { 3, option3Text },
            { 4, option4Text },
        };

        totalQuestions = questionList.Count;
        LoadQuestion();

        button1.onClick.AddListener(() => CheckAnswer(option1Text.text));
        button2.onClick.AddListener(() => CheckAnswer(option2Text.text));
        button3.onClick.AddListener(() => CheckAnswer(option3Text.text));
        button4.onClick.AddListener(() => CheckAnswer(option4Text.text));
        nextButton.onClick.AddListener(() => ClickNext());
    }

    void Update()
    {
        transform.position = Camera.main.transform.position + Camera.main.transform.forward * 12f;
        transform.rotation = Quaternion.LookRotation(transform.position - Camera.main.transform.position);
        transform.Rotate(180f, 180f, 0);
        counter.text = $"Progress: {answeredQuestions}/{totalQuestions}";
    }
}