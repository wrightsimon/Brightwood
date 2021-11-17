using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class DialogueManager : MonoBehaviour
{

    public TextMeshProUGUI nameText;
    public TextMeshProUGUI dialogueText;
    public Animator _animator;

    public float typingSpeed = 0f;
    public float pauseSpeed = 1.0f;

    private Queue<string> sentences;

    // Start is called before the first frame update
    void Start()
    {
        sentences = new Queue<string>();
    }

    public void StartDialogue (Dialogue dialogue) {
        _animator.SetBool("IsOpen", true);

        nameText.text = dialogue.name;

        sentences.Clear();

        foreach (string sentence in dialogue.sentences) {
            sentences.Enqueue(sentence);
        }

        DisplayNextSentence();
    }

    public void DisplayNextSentence() {
        if (sentences.Count == 0) {
            EndDialogue();
            return;
        }

        string sentence = sentences.Dequeue();
        StopAllCoroutines();
        StartCoroutine(TypeSentence(sentence));
    }

    IEnumerator TypeSentence (string sentence) {
        dialogueText.text = "";
        foreach (char letter in sentence.ToCharArray()) {
            dialogueText.text += letter;
            // if letter is punctuation, pause a little bit, then continue.
            if (letter == ',' || letter == '.' || letter == '!' || letter == '?') {
                yield return new WaitForSeconds(pauseSpeed);
            } else {
                yield return new WaitForSeconds(typingSpeed); 
            }
        }
    }

    void EndDialogue() {
        _animator.SetBool("IsOpen", false);
        FindObjectOfType<InputController>().SwitchOffUI();
    }
}
