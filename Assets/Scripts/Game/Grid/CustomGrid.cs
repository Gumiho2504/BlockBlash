using System;
using System.Collections.Generic;
using Unity.Android.Gradle;
using UnityEngine;


public class CustomGrid : MonoBehaviour
{
    public ShapeStorage shapeStorage;
    public int row = 0;
    public int column = 0;
    public float squareGab = 0.1f;
    public GameObject gridSquare;
    public Vector2 startPosition = new Vector2(0, 0);
    public float squareScale = 0.5f;
    public float everySquareOffset = 0f;

    private Vector2 offset = new Vector2(0, 0);
    public List<GameObject> gridSquares = new List<GameObject>();
    private LineIndicator lineIndicator;
    private void Start()
    {
        lineIndicator = GetComponent<LineIndicator>();
        CreateGrid();
    }


    private void OnEnable()
    {
        GameEvent.CheckIfShapeIsPlaced += GameEvent_OnCheckIfShapeIsPlaced;
    }


    private void OnDisable()
    {
        GameEvent.CheckIfShapeIsPlaced -= GameEvent_OnCheckIfShapeIsPlaced;
    }

    private void GameEvent_OnCheckIfShapeIsPlaced()
    {
        var squareIndexes = new List<int>();
        foreach (var gridSquare in gridSquares)
        {
            GridSquare gridSquareScript = gridSquare.GetComponent<GridSquare>();
            if (gridSquareScript != null)
            {
                if (gridSquareScript.Selected && !gridSquareScript.SquareOccupied)
                {
                    squareIndexes.Add(gridSquareScript.SquareIndex);
                    gridSquareScript.Selected = false;
                    //gridSquareScript.ActiveSquare();
                }
            }

        }
        var currentSelectedShape = shapeStorage.GetCurrentSelectedShape();
        if (currentSelectedShape == null) return; // there no selected shape

        if (currentSelectedShape.TotalSquareNumber == squareIndexes.Count)
        {
            foreach (var squareIndex in squareIndexes)
            {
                gridSquares[squareIndex].GetComponent<GridSquare>().PlaceShapeOnBoard();
            }

            var shapeLeft = 0;
            foreach (var shape in shapeStorage.shapesList)
            {
                if (shape.IsOnStartPosition() && shape.IsAnyOfShapeSquareActive())
                {
                    shapeLeft++;
                }
            }
            //currentSelectedShape.DeactivateShape();
            if (shapeLeft == 0)
            {
                GameEvent.RequestNewShape();
            }
            else
            {
                GameEvent.SetShapeInactive();
            }
            CheckIfAnyLinesCompleted();
        }
        else
        {
            GameEvent.MoveShapeToStartPosition();
        }
        //shapeStorage.GetCurrentSelectedShape().DeactivateShape();
    }




    private void CreateGrid()
    {
        SpawnGridSquare();
        //SetGridSquarePosition();
    }

    private void SetGridSquarePosition()
    {
        int columnNumber = 0;
        int rowNumber = 0;
        Vector2 squareGapNumber = Vector2.zero;
        bool rowMove = false;
        var squareRect = gridSquares[0].GetComponent<RectTransform>();
        offset.x = squareRect.rect.width * squareRect.transform.localScale.x + everySquareOffset;
        offset.y = squareRect.rect.height * squareRect.transform.localScale.y + everySquareOffset;
        foreach (GameObject square in gridSquares)
        {
            if (columnNumber + 1 > column)
            {
                squareGapNumber.x = 1;
                columnNumber = 0;
                rowNumber++;
                rowMove = true;

            }
            var pos_x_offset = offset.x * columnNumber + (squareGapNumber.x * squareGab);
            var pos_y_offset = offset.y * rowNumber + (squareGapNumber.y * squareGab);
            if (columnNumber > 0 && columnNumber % 3 == 0)
            {
                squareGapNumber.x++;
                pos_x_offset += squareGab;
            }
            if (rowNumber > 0 && rowNumber % 3 == 0 && !rowMove)
            {
                rowMove = true;
                squareGapNumber.y++;
                pos_y_offset += squareGab;

            }
            square.GetComponent<RectTransform>().anchoredPosition = startPosition + new Vector2(pos_x_offset, pos_y_offset);
            square.GetComponent<RectTransform>().localPosition = new Vector3(startPosition.x + pos_x_offset, startPosition.y + pos_y_offset, 0);
            columnNumber++;
        }
    }

    private void SpawnGridSquare()
    {
        int square_index = 0;
        for (int i = 0; i < row; i++)
        {
            for (int j = 0; j < column; j++)
            {
                GameObject square = Instantiate(gridSquare);
                gridSquares.Add(square);
                square.GetComponent<GridSquare>().SquareIndex = square_index;
                square.transform.SetParent(transform);
                square.transform.localScale = Vector3.one * squareScale;
                square.GetComponent<GridSquare>().SetImage(lineIndicator.GetGridSquareIndex(square_index) % 2 == 0);
                square_index++;

            }
        }

    }

    private void CheckIfAnyLinesCompleted()
    {
        List<int[]> lines = new List<int[]>();

        // columns
        foreach (var column in lineIndicator.columnIndexes)
        {
            lines.Add(lineIndicator.GetVerticalLine(column));
        }

        // rows
        for (row = 0; row < 9; row++)
        {
            List<int> data = new List<int>(9);
            for (column = 0; column < 9; column++)
            {
                data.Add(lineIndicator.lineData[row, column]);
            }
            lines.Add(data.ToArray());
        }

        var completedLine = CheckIfSquareAreCompleted(lines);

    }

    private int CheckIfSquareAreCompleted(List<int[]> data)
    {
        List<int[]> completedLines = new List<int[]>();
        int lineCompleted = 0;
        foreach (var line in data)
        {
            var isLineCompleted = true;
            foreach (var squareIndex in line)
            {
                var comp = gridSquares[squareIndex].GetComponent<GridSquare>();
                if (!comp.SquareOccupied)
                {
                    isLineCompleted = false;
                    //break;
                }

            }
            if (isLineCompleted)
            {
                completedLines.Add(line);
            }
        }
        foreach (var line in completedLines)
        {
            var completed = false;
            foreach (var squareIndex in line)
            {
                gridSquares[squareIndex].GetComponent<GridSquare>().Deactivate();
                completed = true;
            }
            foreach (var squareIndex in line)
            {
                gridSquares[squareIndex].GetComponent<GridSquare>().ClearOccupied();
            }
            if (completed)
            {
                lineCompleted++;
            }
        }
        return lineCompleted;
    }



}//end class

