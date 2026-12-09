using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class IndividualPageManager : MonoBehaviour
{
    [Header("Must be in order from in tack to fully ripped")]
    public List<Sprite> spriteList;

    [Header("where to start ripping and where to end")]
    public GameObject startPoint;
    public GameObject endPoint;

    private float defaultDistance;
    private Vector2 startPointOrigin;
    private SpriteRenderer startPointSr;

    private SpriteRenderer paperSR;
    private Vector2 mousePos;

    private bool isRipped = false;
    [HideInInspector] public bool isBeingRipped = false;

    [HideInInspector] public Color hoverColour; //set from the OnHoverTracker Script

    public static IndividualPageManager activeRip;

    public OnClickScript sceneChangeScript;

    public string textOnPaper;

    void Start()
    {
        paperSR = GetComponent<SpriteRenderer>();

        defaultDistance = Vector2.Distance(startPoint.transform.position, endPoint.transform.position);

        startPointOrigin = startPoint.transform.position;

        startPointSr = startPoint.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        bool canRip = activeRip == null || activeRip == this;


        if(!isRipped)
        {
            if (canRip && Mouse.current.leftButton.isPressed && startPointSr.bounds.Contains(mousePos))
            {
                activeRip = this;
                startPoint.transform.position = mousePos;
                isBeingRipped = true;
                paperSR.color = hoverColour;
            }
            else
            {
                if (activeRip == this) activeRip = null;
                startPoint.transform.position = startPointOrigin;
                isBeingRipped = false;
            }
            float distance = Vector2.Distance(startPoint.transform.position, endPoint.transform.position);

            float progress = Mathf.Clamp01(1f - distance / defaultDistance);

            int rawIndex = (int)(progress * (spriteList.Count + 1));

            int index = Mathf.Clamp((rawIndex), 0, spriteList.Count - 1);

            paperSR.sprite = spriteList[index];

            if (!isRipped && rawIndex >= spriteList.Count)
            {
                isRipped = true;
                OnRipped();
            }

        }
        else if (isRipped)
        {
            Debug.Log("paper is ripped");
        }
                
    }

    public void OnRipped()
    {
        //the thing that happends when ripped
        //this will eventually be the dialogue manager
        sceneChangeScript.SwitchBackToDialogue(this);
    }

    void OnDestory()
    {
        if (activeRip == this) activeRip = null;
    }


           
}

  
