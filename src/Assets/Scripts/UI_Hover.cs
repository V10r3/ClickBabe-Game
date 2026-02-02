using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class UI_Hover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{

    //scale
    public float ScaleRate = 1.5f;

    private bool isHovered = false; //To check if the Mouse if Hovering over the button
    private Vector3 ogScale; //Stores the original size of the object before scaling up
    [SerializeField] GameObject SelectionHoverL;
    [SerializeField] GameObject SelectionHoverR;


    void Start()
    { 
        SelectionHoverL.SetActive(false);
        SelectionHoverR.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHovered = true;

        //scale up
        SelectionHoverL.SetActive(true);
        SelectionHoverR.SetActive(true);
        
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;

        //scale back
        SelectionHoverL.SetActive(false);
        SelectionHoverR.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
}
