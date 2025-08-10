using UnityEngine;
using UnityEditor;
[CustomEditor(typeof(ShapeData), false)]
[CanEditMultipleObjects]
[System.Serializable]
public class ShapeDataDrawer : Editor
{
   private ShapeData ShapeDataInstance => target as ShapeData;

   public override void OnInspectorGUI()
   {
      serializedObject.Update();
      ClearBoardButton();
      EditorGUILayout.Space();
      DrawButtonInputFields();
      EditorGUILayout.Space();

      if (ShapeDataInstance.boards != null && ShapeDataInstance.row > 0 && ShapeDataInstance.column > 0)
      {
         DrawBoardTable();
      }

      serializedObject.ApplyModifiedProperties();
      if (GUI.changed)
      {
         EditorUtility.SetDirty(ShapeDataInstance);
      }
   }


   private void ClearBoardButton()
   {
      if (GUILayout.Button("Clear Board"))
      {
         ShapeDataInstance.Clear();
      }
   }

   private void DrawButtonInputFields()
   {
      var columnTemp = ShapeDataInstance.column;
      var rowTemp = ShapeDataInstance.row;
      ShapeDataInstance.column = EditorGUILayout.IntField("Column", ShapeDataInstance.column);
      ShapeDataInstance.row = EditorGUILayout.IntField("Row", ShapeDataInstance.row);
      if (
         (columnTemp != ShapeDataInstance.column || rowTemp != ShapeDataInstance.row)
          && (ShapeDataInstance.row > 0 && ShapeDataInstance.column > 0))
      {
         ShapeDataInstance.CreateNewRow();
      }
   }

   private void DrawBoardTable()
   {
      var tableStyle = new GUIStyle("box");
      tableStyle.padding = new RectOffset(10, 10, 10, 10);
      tableStyle.margin.left = 32;

      var headerColumnStyle = new GUIStyle();
      headerColumnStyle.fixedWidth = 65;
      headerColumnStyle.alignment = TextAnchor.MiddleCenter;

      var rowStyle = new GUIStyle();
      rowStyle.fixedHeight = 25;
      rowStyle.alignment = TextAnchor.MiddleCenter;

      var dataFieldStyle = new GUIStyle(EditorStyles.miniButtonMid);
      dataFieldStyle.normal.background = Texture2D.grayTexture;
      dataFieldStyle.onNormal.background = Texture2D.whiteTexture;
      for (var row = 0; row < ShapeDataInstance.row; row++)
      {
         EditorGUILayout.BeginHorizontal(headerColumnStyle);
         for (var column = 0; column < ShapeDataInstance.column; column++)
         {

            EditorGUILayout.BeginHorizontal(rowStyle);
            var data = EditorGUILayout.Toggle(ShapeDataInstance.boards[row].columns[column], dataFieldStyle);
            ShapeDataInstance.boards[row].columns[column] = data;
            EditorGUILayout.EndHorizontal();
         }
         EditorGUILayout.EndHorizontal();
      }
   }
}
