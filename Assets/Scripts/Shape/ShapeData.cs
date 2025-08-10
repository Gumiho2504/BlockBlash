using UnityEngine;

[CreateAssetMenu]
[System.Serializable]
public class ShapeData : ScriptableObject
{
    [System.Serializable]
    public class Row
    {
        public bool[] columns;
        public int size;

        public Row() { }
        public Row(int size)
        {

        }

        public void CreateRow(int size)
        {
            this.size = size;
            columns = new bool[size];
        }

        public void ClearRow()
        {
            for (int i = 0; i < size; i++)
            {
                columns[i] = false;
            }
        }
    }
    public int column;
    public int row;
    public Row[] boards;

    public void Clear()
    {
        for (var i = 0; i < row; i++)
        {
            boards[i].ClearRow();
        }
    }

    public void CreateNewRow()
    {
        boards = new Row[row];
        for (var i = 0; i < row; i++)
        {
            boards[i] = new Row(column);
            boards[i].columns = new bool[column];
        }


    }

}
// Start is called once before the first execution of Update after the MonoBehaviour is created

