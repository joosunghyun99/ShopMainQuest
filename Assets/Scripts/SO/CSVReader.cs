using System.Collections;
using System.Collections.Generic;
using Unity.EditorCoroutines.Editor;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Windows;

public class CSVReader : EditorWindow
{
    private string savePath = "Assets/Resources/Data/Products";

    [MenuItem("Tool/Create SO")]

    public static void ShowWindow() 
    {
        GetWindow(typeof(CSVReader), false, "Product CSV Reader");
    }

    private void OnGUI()
    {
        GUILayout.Label("Create SO From CSV");

        if (GUILayout.Button("Create SO")) 
        {
            EditorCoroutineUtility.StartCoroutineOwnerless(CreateSoCO());
        }
    }

    IEnumerator CreateSoCO() 
    {
        if (!Directory.Exists(savePath)) 
        {
            Directory.CreateDirectory(savePath);
        }

        TextAsset csvFile = Resources.Load<TextAsset>("CSV/ProductData");

        string[] lines = csvFile.text.Split('\n');

        for (int i = 1; i < lines.Length; i++) 
        {
            string[] value = lines[i].Split(',');

            ProductData data = ScriptableObject.CreateInstance<ProductData>();
            data.productName = value[0];
            data.cost = int.Parse(value[1]);          
            data.id = int.Parse(value[2]);

            string assetPath = $"{savePath}/Product_{data.productName}.asset";

            AssetDatabase.CreateAsset(data, assetPath);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        yield return null;
    }
}
