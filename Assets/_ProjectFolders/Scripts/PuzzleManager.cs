namespace EJETAGame
{
    using UnityEngine;
    using UnityEngine.Events;

    public class PuzzleManager : MonoBehaviour
    {
        [Tooltip("Drag all the ItemMatcher scripts for this specific puzzle here.")]
        [SerializeField] private ItemMatcher[] managedPedestals;

        [Header("Puzzle Solved Events")]
        [Tooltip("Fires once when all pedestals contain their correct items.")]
        public UnityEvent OnPuzzleSolved;

        private bool isPuzzleSolved = false;

        private void OnEnable()
        {
            foreach (var matcher in managedPedestals)
            {
                if (matcher != null) matcher.OnMatchStateChanged += CheckPuzzleState;
            }
        }

        private void OnDisable()
        {
            foreach (var matcher in managedPedestals)
            {
                if (matcher != null) matcher.OnMatchStateChanged -= CheckPuzzleState;
            }
        }

        private void CheckPuzzleState()
        {
            if (isPuzzleSolved) return;

            foreach (var matcher in managedPedestals)
            {
                if (!matcher.IsCorrectMatch) return;
            }

            isPuzzleSolved = true;

            // Freeze all items in place only after the entire puzzle is solved
            foreach (var matcher in managedPedestals)
            {
                PlacementSocket socket = matcher.GetComponent<PlacementSocket>();
                if (socket != null) socket.LockSocket();
            }

            OnPuzzleSolved?.Invoke();
        }
    }
}