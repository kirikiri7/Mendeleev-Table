using UnityEngine;
using System.IO;

public class TableManager : MonoBehaviour
{
    public Transform cellsParent;
    public string jsonFileName = "elements_data.json";

    void Start()
    {
        LoadAndSyncTable();
    }

    void LoadAndSyncTable()
    {
        string path = Path.Combine(Application.streamingAssetsPath, jsonFileName);

        if (File.Exists(path))
        {
            string jsonContent = File.ReadAllText(path);

            try
            {
                
                ElementDatabase db = JsonUtility.FromJson<ElementDatabase>(jsonContent);

                
                ElementCell[] visualCells = cellsParent.GetComponentsInChildren<ElementCell>();

                
                for (int i = 0; i < db.items.Length; i++)
                {
                    
                    if (i < visualCells.Length)
                    {
                        visualCells[i].Configure(db.items[i]);
                    }
                }
                Debug.Log("Таблица успешно загружена!");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Ошибка при чтении JSON: {e.Message}");
            }
        }
        else
        {
            Debug.LogError("Файл базы данных не найден!");
        }
    }
}