using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DialogueTrigger : MonoBehaviour
{
    public Dialogue dialogue;

    public void TriggerDialogue() {
        FindObjectOfType<DialogueManager>().StartDialogue(dialogue);
    }

    public void SetSentence(int index, string sentence) {
        dialogue.sentences[index] = sentence;
    }
    
    public void ClearSentences() {
        dialogue.sentences = null;
    }
}
