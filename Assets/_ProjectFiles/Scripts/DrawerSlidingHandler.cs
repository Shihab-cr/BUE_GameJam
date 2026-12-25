using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;
public class DrawerSlidingHandler : MonoBehaviour
{
    [SerializeField] private float duration = 2f;
    [SerializeField] private Vector3 openLocalOffset = new Vector3(0,0,0.8f);
    [SerializeField] private Ease easyTpe = Ease.OutCubic;
    private Vector3 closedPosition;
    public UnityEvent OnDrawerOpen;
    private bool isOpen = false;
    private void Awake()
    {
        closedPosition = transform.position;
    }

    public void OpenDrawer()
    {
        if (isOpen) return;
        isOpen = true;
        transform.DOKill();
        transform.DOLocalMove(openLocalOffset,duration).SetEase(easyTpe).OnComplete(()=>OnDrawerOpen?.Invoke());
    }
}
