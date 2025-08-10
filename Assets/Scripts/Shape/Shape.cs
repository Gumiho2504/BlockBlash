using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Shape : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public GameObject squareShapeImage;
    [HideInInspector]
    public ShapeData CurrentShapeData;
    public int TotalSquareNumber { get; set; }
    List<GameObject> currentShape = new List<GameObject>();
    public Vector3 shapeSelectedScale;
    private Vector3 startShapeScale;
    public Vector2 offset = new Vector2(0, 700f);
    private RectTransform transformRect;
    private bool isDraggable;
    private Canvas canvas;
    private Vector3 startPosition;
    private bool isShapeActive = true;
    private void Awake()
    {
        transformRect = GetComponent<RectTransform>();
        startShapeScale = transformRect.localScale;
        canvas = GetComponentInParent<Canvas>();
        isDraggable = true;
        startPosition = transform.localPosition;
        isShapeActive = true;
    }

    // private void Start()
    // {
    //     RequestShape(CurrentShapeData);
    // }


    private void OnEnable()
    {
        GameEvent.MoveShapeToStartPosition += GameEvent_OnMoveShapeToStartPosition;
        GameEvent.SetShapeInactive += SetShapeInactive;
    }


    private void OnDisable()
    {
        GameEvent.MoveShapeToStartPosition -= GameEvent_OnMoveShapeToStartPosition;
        GameEvent.SetShapeInactive -= SetShapeInactive;
    }
    private void GameEvent_OnMoveShapeToStartPosition()
    {
        transformRect.transform.localPosition = startPosition;
    }
    public bool IsOnStartPosition()
    {
        return transformRect.localPosition == startPosition;
    }

    public bool IsAnyOfShapeSquareActive()
    {
        foreach (var square in currentShape)
        {
            if (square.activeSelf) return true;
        }
        return false;
    }

    private void SetShapeInactive()
    {
        if (!IsOnStartPosition() && IsAnyOfShapeSquareActive())
        {
            foreach (var square in currentShape)
            {
                square.SetActive(false);
            }
        }
    }

    public void DeactivateShape()
    {
        if (isShapeActive)
        {
            foreach (var square in currentShape)
            {
                square?.GetComponent<ShapeSquare>().DeactivateShape();
            }
        }
        isShapeActive = false;
    }

    public void ActiveShape()
    {
        if (!isShapeActive)
        {
            foreach (var square in currentShape)
            {
                square?.GetComponent<ShapeSquare>().ActiveShape();
            }
        }
        isShapeActive = true;
    }


    public void RequestShape(ShapeData shapeData)
    {
        transformRect.localPosition = startPosition;
        CreateShape(shapeData);
    }

    public void CreateShape(ShapeData shapeData)
    {
        CurrentShapeData = shapeData;
        TotalSquareNumber = GetNumberOfSquare(shapeData);
        while (currentShape.Count <= TotalSquareNumber)
        {
            currentShape.Add(Instantiate(squareShapeImage, transform));
        }
        foreach (var square in currentShape)
        {
            square.gameObject.transform.position = Vector3.zero;
            square.gameObject.SetActive(false);
        }
        var squareRect = squareShapeImage.GetComponent<RectTransform>();
        var moveDistance = new Vector2(squareRect.rect.width * squareRect.transform.localScale.x, squareRect.rect.height * squareRect.transform.localScale.y);
        int currentIndexInList = 0;
        for (var row = 0; row < shapeData.row; row++)
        {
            for (var column = 0; column < shapeData.column; column++)
            {
                if (shapeData.boards[row].columns[column])
                {
                    currentShape[currentIndexInList].GetComponent<RectTransform>().localPosition =
                     new Vector2(GetXPositionForShapeSquare(shapeData, column, moveDistance),
                     GetYPositionForShapeSquare(shapeData, row, moveDistance));
                    currentShape[currentIndexInList].SetActive(true);
                    currentIndexInList++;
                }
            }
        }
    }

    public float GetYPositionForShapeSquare(ShapeData shapeData, int row, Vector2 moveDistance)
    {
        float shiftOnY = 0;
        if (shapeData.row > 1)
        {
            if (shapeData.row % 2 != 0)
            {
                var middleSquareIndex = (shapeData.row - 1) / 2;
                var multiplier = (shapeData.row - 1) / 2;
                if (row > middleSquareIndex) // move it on negative
                {
                    shiftOnY = moveDistance.y * 1;
                    shiftOnY *= multiplier;
                }
                else if (row > middleSquareIndex) // move it on positive
                {
                    shiftOnY = moveDistance.y * -1;
                    shiftOnY *= multiplier;
                }
            }
            else
            {
                var middleSquareIndex2 = shapeData.row == 2 ? 1 : shapeData.row / 2;
                var middleSquareIndex1 = shapeData.row == 2 ? 0 : shapeData.row - 2;
                var multiplier = shapeData.row / 2;
                if (row == middleSquareIndex2 || row == middleSquareIndex1)
                {
                    if (row == middleSquareIndex2)
                    {
                        shiftOnY = (moveDistance.y / 2) * -1;

                    }
                    if (row == middleSquareIndex1)
                    {
                        shiftOnY = moveDistance.y / 2;
                    }
                }
                if (row < middleSquareIndex1 && row < middleSquareIndex2)
                {
                    shiftOnY = moveDistance.y * 1;
                    shiftOnY *= multiplier;

                }
                else if (row > middleSquareIndex1 && row > middleSquareIndex2)
                {
                    shiftOnY = moveDistance.y * -1;
                    shiftOnY *= multiplier;
                }
            }
        }
        return shiftOnY;
    }

    public float GetXPositionForShapeSquare(ShapeData shapeData, int column, Vector2 moveDistance)
    {
        float shiftOnX = 0;
        // vertical position calculation
        if (shapeData.column > 1)
        {
            if (shapeData.column % 2 != 0)
            {
                var middleSquareIndex = (shapeData.column - 1) / 2;
                var multiplier = (shapeData.column - 1) / 2;
                if (column < middleSquareIndex) // move it on negative
                {
                    shiftOnX = moveDistance.x * -1;
                    shiftOnX *= multiplier;
                }
                else if (column > middleSquareIndex) // move it on positive
                {
                    shiftOnX = moveDistance.x * 1;
                    shiftOnX *= multiplier;
                }

            }
            else
            {
                var middleSquareIndex2 = shapeData.column == 2 ? 1 : shapeData.column / 2;
                var middleSquareIndex1 = shapeData.column == 2 ? 0 : shapeData.column - 1;
                var multiplier = shapeData.column / 2;
                if (column == middleSquareIndex1 || column == middleSquareIndex2)
                {
                    if (column == middleSquareIndex1)
                    {

                        shiftOnX = (moveDistance.x / 2) * -1;

                    }
                    if (column == middleSquareIndex2)
                    {
                        shiftOnX = moveDistance.x / 2;

                    }

                }
                if (column < middleSquareIndex1 && column < middleSquareIndex2) // move it on negative
                {
                    shiftOnX = moveDistance.x * -1;
                    shiftOnX *= multiplier;
                }
                else if (column > middleSquareIndex1 && column > middleSquareIndex2) // move it on positive
                {
                    shiftOnX = moveDistance.x;
                    shiftOnX *= multiplier;
                }
            }
        }
        return shiftOnX;
    }

    private int GetNumberOfSquare(ShapeData shapeData)
    {
        int number = 0;
        foreach (var rowData in shapeData.boards)
        {
            foreach (var active in rowData.columns)
            {
                if (active) number++;
            }
        }
        return number;
    }

    public void OnPointerClick(PointerEventData eventData)
    {

    }

    public void OnPointerDown(PointerEventData eventData)
    {

    }

    public void OnPointerUp(PointerEventData eventData)
    {

    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        transformRect.localScale = shapeSelectedScale;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transformRect.anchorMin = transformRect.anchorMax = transformRect.pivot = Vector2.zero;
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas.transform as RectTransform, eventData.position, Camera.main, out pos);
        transformRect.localPosition = pos + offset;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transformRect.localScale = startShapeScale;
        GameEvent.CheckIfShapeIsPlaced();
    }
}// end of class
