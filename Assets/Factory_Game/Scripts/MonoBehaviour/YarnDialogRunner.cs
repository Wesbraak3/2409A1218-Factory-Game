using UnityEngine;
using Yarn.Unity;

public class YarnDialogHandler : MonoBehaviour {
    [Space(10)]
    [Tooltip("If you want dialogue, add the Yarn Dialog System into this field")]
    public DialogueRunner dialogueRunner;

    //[Tooltip("Name of the Yarn Node")]
    //public string dialogueNodeName;

    public void RunYarnDialogNode(string dialogueNodeName) {
        //Check if Yarnspinner dialogue is set and if is already running stop old one and start the new one
        if (dialogueRunner != null) {
            if (dialogueRunner.IsDialogueRunning) dialogueRunner.Stop();
            dialogueRunner.StartDialogue(dialogueNodeName);
        }
    }
}