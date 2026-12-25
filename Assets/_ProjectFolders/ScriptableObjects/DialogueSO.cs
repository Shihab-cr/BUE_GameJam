using UnityEngine;

[CreateAssetMenu(fileName = "Dialogue", menuName = "Dialogue/DialogueSO")]
public class DialogueSO : ScriptableObject
{
    [SerializeField] private string speakerName;
    [SerializeField, TextArea(4, 10)] private string sentence;
    [SerializeField] private AudioClip clip;

    public string SpeakerName { get => speakerName; }
    public string Sentence { get => sentence; }
    public AudioClip Clip { get => clip; }
}
