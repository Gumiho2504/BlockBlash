using System;
using UnityEngine;

public class GameEvent : MonoBehaviour
{
    public static Action CheckIfShapeIsPlaced;
    public static Action MoveShapeToStartPosition;
    public static Action RequestNewShape;
    public static Action SetShapeInactive;
}
