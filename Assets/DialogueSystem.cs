using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueSystem : MonoBehaviour
{
    [Header("UI References")]
    public Image leftCharacterImage;
    public Image rightCharacterImage;
    public TextMeshProUGUI characterNameText;
    public TextMeshProUGUI dialogueText;

    [Header("Dialogue Settings")]
    public float typingSpeed = 0.05f;
    public float dimmedAlpha = 0.5f;
    public float activeAlpha = 1f;

    [Header("Dialogue Data")]
    public List<DialogueLine> dialogueLines = new List<DialogueLine>();

    private int currentLineIndex = 0;
    private bool isTyping = false;
    private bool isDialogueComplete = false;
    private Coroutine typingCoroutine;

    void Start()
    {
        if (dialogueLines.Count > 0)
        {
            DisplayLine(currentLineIndex);
        }
    }

    void Update()
    {
        // Check for mouse button click
        if (Input.GetMouseButtonDown(0))
        {
            if (isTyping)
            {
                // Skip typing animation
                CompleteTyping();
            }
            else if (!isDialogueComplete)
            {
                // Move to next line
                currentLineIndex++;
                if (currentLineIndex < dialogueLines.Count)
                {
                    DisplayLine(currentLineIndex);
                }
                else
                {
                    // Reached end of dialogue
                    isDialogueComplete = true;
                    Debug.Log("Dialogue Complete!");
                }
            }
        }
    }

    void DisplayLine(int lineIndex)
    {
        DialogueLine line = dialogueLines[lineIndex];

        // Update character name
        characterNameText.text = line.characterName;

        // Update character image opacity based on who's speaking
        UpdateCharacterOpacity(line.speakerIndex);

        // Start typing animation
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        typingCoroutine = StartCoroutine(TypeText(line.dialogueText));
    }

    void UpdateCharacterOpacity(int speakerIndex)
    {
        Color leftColor = leftCharacterImage.color;
        Color rightColor = rightCharacterImage.color;

        if (speakerIndex == 0) // Left character is speaking
        {
            leftColor.a = activeAlpha;
            rightColor.a = dimmedAlpha;
        }
        else // Right character is speaking
        {
            leftColor.a = dimmedAlpha;
            rightColor.a = activeAlpha;
        }

        leftCharacterImage.color = leftColor;
        rightCharacterImage.color = rightColor;
    }

    IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in text)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
    }

    void CompleteTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        DialogueLine line = dialogueLines[currentLineIndex];
        dialogueText.text = line.dialogueText;
        isTyping = false;
    }
}

[System.Serializable]
public class DialogueLine
{
    public string characterName;
    [TextArea(3, 5)]
    public string dialogueText;
    [Tooltip("0 = Left Character, 1 = Right Character")]
    public int speakerIndex;
}