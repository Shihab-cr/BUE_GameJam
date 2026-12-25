using UnityEngine;

[CreateAssetMenu(fileName = "Memory Fragment", menuName = "Dialogue/Memory Fragment")]
public class MemoryFragmentSO : ScriptableObject {
    [SerializeField] private DialogueSO[] dialogues;

    public DialogueSO this[int index] { get => dialogues[index]; }
    public int Length => dialogues.Length;
}
