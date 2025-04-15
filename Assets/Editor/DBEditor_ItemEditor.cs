using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;

[CustomEditor(typeof(EditorDatabase_Item))]
public class DBEditor_ItemEditor : Editor
{
    EditorDatabase_Item container;
    Dictionary<int, bool> editStates = new Dictionary<int, bool>();
    int currentPage = 0;
    const int itemsPerPage = 5;
    string exportFolderPath = "";

    void OnEnable()
    {
        container = target as EditorDatabase_Item;
        exportFolderPath = EditorPrefs.GetString("DBEditor_Item_ExportPath", "");
    }

    public override void OnInspectorGUI()
    {
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("저장폴더", GUILayout.Width(100));
        exportFolderPath = EditorGUILayout.TextField(exportFolderPath);
        if (GUILayout.Button("Select", GUILayout.Width(60)))
        {
            string path = EditorUtility.OpenFolderPanel("저장경로", "", "");
            if (!string.IsNullOrEmpty(path))
            {
                exportFolderPath = path;
                EditorPrefs.SetString("DBEditor_ItemEditor", exportFolderPath);
                GUI.FocusControl(null);
            }
        }
        EditorGUILayout.Space(10);
        EditorGUILayout.EndHorizontal();
        if (GUILayout.Button("Export to CSV"))
        {
            ExportToCSV();
        }
        if (GUILayout.Button("Load from CSV"))
        {
            LoadFromCSV();
        }
        EditorGUILayout.Space(10);
        if (container == null || container.db == null)
            return;

        EditorGUILayout.LabelField("Item DB List", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        if (GUILayout.Button("+ Add"))
        {
            container.db.Add(new EditorDB_Item());
            EditorUtility.SetDirty(container);
        }

        EditorGUILayout.Space(5);
        int totalItems = container.db.Count;
        int totalPages = Mathf.CeilToInt(totalItems / (float)itemsPerPage);
        currentPage = Mathf.Clamp(currentPage, 0, Mathf.Max(totalPages - 1, 0));

        EditorGUILayout.LabelField($"Page {currentPage + 1} / {totalPages}");

        int startIdx = Mathf.Clamp(currentPage * itemsPerPage, 0, Mathf.Max(totalItems - 1, 0));
        int endIdx = Mathf.Min(startIdx + itemsPerPage, totalItems);

        if (totalItems == 0 || startIdx >= totalItems)
        {
            EditorGUILayout.HelpBox("아이템이 없음.", MessageType.Info);
            return;
        }

        for (int i = startIdx; i < endIdx; i++)
        {
            var item = container.db[i];
            EditorGUILayout.BeginVertical("box");

            if (!editStates.ContainsKey(i)) editStates[i] = false;

            EditorGUILayout.LabelField($"Item[{i + 1}]");

            if (editStates[i])
            {
                item.ID = EditorGUILayout.IntField("ID", item.ID);
                item.Name = EditorGUILayout.TextField("Name", item.Name);
                item.Description = EditorGUILayout.TextField("Description", item.Description);
                item.Value = EditorGUILayout.IntField("Value", item.Value);

                container.db[i] = item;
                EditorUtility.SetDirty(container);
                EditorGUILayout.BeginHorizontal();
                GUI.backgroundColor = Color.green;
                if (GUILayout.Button("Save Changes"))
                {
                    container.db[i] = item;
                    editStates[i] = false;
                    EditorUtility.SetDirty(container);
                }
                GUI.backgroundColor = Color.red;
                if (GUILayout.Button("Delete"))
                {
                    if (EditorUtility.DisplayDialog("Confirm Delete", $"Delete Item {i + 1}?", "Delete", "Cancel"))
                    {
                        container.db.RemoveAt(i);
                        EditorUtility.SetDirty(container);
                        return;
                    }
                }
                GUI.backgroundColor = Color.white;
                EditorGUILayout.EndHorizontal();
            }
            else
            {
                EditorGUILayout.LabelField("ID", item.ID.ToString());
                EditorGUILayout.LabelField("Name", item.Name);
                EditorGUILayout.LabelField("Description", item.Description);
                EditorGUILayout.LabelField("Value", item.Value.ToString());

                container.db[i] = item;
                EditorUtility.SetDirty(container);

                if (GUILayout.Button("Edit"))
                {
                    editStates[i] = true;
                }
            }


            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Prev") && currentPage > 0) currentPage--;
        if (GUILayout.Button("Next") && currentPage < totalPages - 1) currentPage++;
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(10);


    }

    void LoadFromCSV()
    {
        string path = EditorUtility.OpenFilePanel("Open Item CSV", exportFolderPath, "csv");
        if (string.IsNullOrEmpty(path))
        {
            EditorUtility.DisplayDialog("Load Failed", "No file was selected.", "OK");
            return;
        }

        if (!File.Exists(path))
        {
            EditorUtility.DisplayDialog("Load Failed", "File not found.", "OK");
            return;
        }

        var lines = File.ReadAllLines(path);
        if (lines.Length <= 1)
        {
            EditorUtility.DisplayDialog("Load Failed", "CSV is empty or missing data.", "OK");
            return;
        }

        container.db.Clear();
        for (int i = 1; i < lines.Length; i++)
        {
            var parts = ParseCSVLine(lines[i]);
            if (parts.Count >= 4)
            {
                var item = new EditorDB_Item
                {
                    ID = int.TryParse(parts[0], out int id) ? id : 0,
                    Name = parts[1],
                    Description = parts[2],
                    Value = int.TryParse(parts[3], out int val) ? val : 0
                };
                container.db.Add(item);
            }
        }

        EditorUtility.SetDirty(container);
        Debug.Log("CSV 불러옴");
    }

    void ExportToCSV()
    {
        if (string.IsNullOrEmpty(exportFolderPath))
        {
            Debug.LogError("폴더지정필요");
            return;
        }

        string baseFileName = $"db_item_{System.DateTime.Now:yyMMdd}";
        string filePath = Path.Combine(exportFolderPath, baseFileName + ".csv");
        int counter = 0;
        while (File.Exists(filePath))
        {
            counter++;
            filePath = Path.Combine(exportFolderPath, $"{baseFileName}_{counter}.csv");
        }

        using (var writer = new StreamWriter(filePath))
        {
            writer.WriteLine("Name,Description,ID,Type,Value");
            foreach (var item in container.db)
            {
                writer.WriteLine($"{EscapeCSV(item.Name)},{EscapeCSV(item.Description)},{item.ID},{item.Value}");
            }
        }

        AssetDatabase.Refresh();
        Debug.Log($"CSV 저장완료 : {filePath}");
    }

    string EscapeCSV(string value)
    {
        if (string.IsNullOrEmpty(value)) return "";
        value = value.Replace("\"", "\"\"");
        return $"\"{value}\"";
    }

    List<string> ParseCSVLine(string line)
    {
        List<string> result = new List<string>();
        bool inQuotes = false;
        string current = "";

        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];

            if (inQuotes)
            {
                if (c == '"')
                {
                    if (i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current += '"';
                        i++;
                    }
                    else
                    {
                        inQuotes = false;
                    }
                }
                else
                {
                    current += c;
                }
            }
            else
            {
                if (c == ',')
                {
                    result.Add(current);
                    current = "";
                }
                else if (c == '"')
                {
                    inQuotes = true;
                }
                else
                {
                    current += c;
                }
            }
        }

        result.Add(current);
        return result;
    }


}