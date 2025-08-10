using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GridSquare : MonoBehaviour
{
    public Image hoverImage;
    public Image activeImage;
    public Image normalImage;

    public List<Sprite> normalImageSprite = new List<Sprite>();

    public bool Selected { get; set; }
    public int SquareIndex { get; set; }
    public bool SquareOccupied { get; set; }

    private void Start()
    {
        Selected = false;
        SquareOccupied = false;
    }

    public void PlaceShapeOnBoard()
    {
        ActiveSquare();
    }
    public void ClearOccupied()
    {
        Selected = false;
        SquareOccupied = false;
    }
    public void SetImage(bool isFirstImage)
    {
        normalImage.sprite = isFirstImage ? normalImageSprite[1] : normalImageSprite[0];
    }

    // temp function remove its
    public bool CanWeUseThisSquare()
    {
        return hoverImage.gameObject.activeSelf;
    }

    public void ActiveSquare()
    {
        hoverImage.gameObject.SetActive(false);
        activeImage.gameObject.SetActive(true);
        Selected = true;
        SquareOccupied = true;
    }
    public void Deactivate()
    {
        activeImage.gameObject.SetActive(false);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!SquareOccupied)
        {
            Selected = true;
            hoverImage.gameObject.SetActive(true);
        }
        else if (other.GetComponent<ShapeSquare>() != null)
        {
            other.GetComponent<ShapeSquare>().SetOccupied();
        }

    }

    private void OnTriggerStay2D(Collider2D other)
    {
        Selected = true;

        if (!SquareOccupied)
        {
            Selected = true;
            hoverImage.gameObject.SetActive(true);
        }
        else if (other.GetComponent<ShapeSquare>() != null)
        {
            other.GetComponent<ShapeSquare>().SetOccupied();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!SquareOccupied)
        {
            Selected = false;
            hoverImage.gameObject.SetActive(false);
        }
        else if (other.GetComponent<ShapeSquare>() != null)
        {
            other.GetComponent<ShapeSquare>().UnsetOccupied();
        }

    }

}
