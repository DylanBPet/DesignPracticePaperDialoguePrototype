using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SpriteTracker : MonoBehaviour
{
    private Vector2 mousePos;

    [Header("Hover Logic")]
    public Color hoverColor;
    public Color warningColor;
    public GameObject[] piecesGO; //this will be used to get the components needed. the sprite renderer and change colour no matter the sprite

    private List<SpriteRenderer> piecesSR;
    private List<PolygonCollider2D> piecesCollider;

    //[Header("Sprite Renderers of the Objects being eleminated")]
    //[Header("upon hovering arraylist above")]
    //public List<SpriteRenderer> piece0Eleminates;
    //public List <SpriteRenderer> piece1Eleminates;
    //public List<SpriteRenderer> piece2Eleminates;

    private List<IndividualPageManager> individualPageManagers;

    void Start()
    {
        piecesSR = new List<SpriteRenderer>();
        piecesCollider = new List<PolygonCollider2D>();
        individualPageManagers = new List<IndividualPageManager>();

        for (int i = 0; i < piecesGO.Length; i++)
        {
            SpriteRenderer sr = piecesGO[i].GetComponent<SpriteRenderer>();
            piecesSR.Add(sr);

            PolygonCollider2D collider = piecesGO[i].GetComponent<PolygonCollider2D>();
            piecesCollider.Add(collider);

            IndividualPageManager pageManger = piecesGO[i].GetComponent<IndividualPageManager>();
            individualPageManagers.Add(pageManger);
        }

        for (int i = 0; i < individualPageManagers.Count; i++)
        {
            individualPageManagers[i].hoverColour = hoverColor;
        }

    }

    // Update is called once per frame
    void Update()
    {
        

        mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        int rippedIndex = -1;

        for (int i = 0; i < individualPageManagers.Count; ++i)
        {
            if (individualPageManagers[i].isBeingRipped)
            {
                rippedIndex = i;
                break;
            }
        }

        if (rippedIndex != -1)
        {
            //rip in progress. Only highlight the ripped page
            for (int i = 0; i < piecesCollider.Count; ++i)
            {
                if (i == rippedIndex)
                {
                    ChangeColourHovering(i);
                    //show the end point

                }
                else
                {
                    ChangeColourDefault(i);
                }
            }
        }
        else
        {
            //normal hover. Reset all and highlight first paper under mouse
            for (int i = 0; i < piecesCollider.Count; ++i)
            {
                ChangeColourDefault(i);
            }
            for (int i = 0; i < piecesCollider.Count; ++i)
            {
                if (piecesCollider[i].OverlapPoint(mousePos))
                {
                    ChangeColourHovering(i);
                    
                    //show the start point


                    break;
                } 
            }
        }
        

    }
    void ChangeColourHovering(int i)
    {
        piecesSR[i].color = hoverColor;
        piecesSR[i].sortingOrder = 1;
    }

    void ChangeColourDefault(int i)
    {
        piecesSR[i].color = Color.white;
        piecesSR[i].sortingOrder = 0;
    }

    public IEnumerator blinkRed()
    {
        
        yield return null;
    }

}
