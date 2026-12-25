using UnityEngine;

public class HandlePhotoLayer : MonoBehaviour
{
    [SerializeField] private LayerMask objectPriority ;
    [SerializeField] private LayerMask defaultPriority;
    [SerializeField] private GameObject photoObject;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objectPriority = LayerMask.NameToLayer("ObjectPriority");
        defaultPriority = LayerMask.NameToLayer("Default");
        if (photoObject == null) return;
        photoObject.layer = defaultPriority;
    }
    public void ToggleToObjectPriority()
    {
        if(photoObject == null) return;
        photoObject.layer = objectPriority;
    }
    public void ToggleToDefaultPriority()
    {
        if (photoObject == null)
        {
            return;
        }
        photoObject.layer = defaultPriority;
    }
}
