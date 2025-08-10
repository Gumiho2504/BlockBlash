using System.Collections.Generic;
using UnityEngine;

public class ShapeStorage : MonoBehaviour
{
    public List<ShapeData> shapesData = new List<ShapeData>();
    public List<Shape> shapesList = new List<Shape>();
    private void Start()
    {

        foreach (var shape in shapesList)
        {
            var shapeIndex = Random.Range(0, shapesData.Count);
            shape.CreateShape(shapesData[shapeIndex]);
        }
    }

    private void OnDisable()
    {
        GameEvent.RequestNewShape -= GameEvent_OnRequestNewShape;
    }
    private void OnEnable()
    {
        GameEvent.RequestNewShape += GameEvent_OnRequestNewShape;
    }

    private void GameEvent_OnRequestNewShape()
    {
        foreach (var shape in shapesList)
        {
            var shapeIndex = Random.Range(0, shapesData.Count);
            shape.RequestShape(shapesData[shapeIndex]);
        }
    }

    public Shape GetCurrentSelectedShape()
    {
        foreach (var shape in shapesList)
        {
            if (shape.IsAnyOfShapeSquareActive() && !shape.IsOnStartPosition()) return shape;
        }
        Debug.LogError("There is no shape selected");
        return null;
    }
}
