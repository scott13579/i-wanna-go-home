using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;
using CsvHelper; // CsvHelper 라이브러리 사용
using System.Globalization; // CultureInfo 사용
using System.Linq; // LINQ 사용 (GetRecords<dynamic>().ToList() 등)
using System.Dynamic; // dynamic 타입 사용 시 필요 (GetRecords<dynamic>)
using System; // Exception 등 사용

// 에디터가 EnemyDataSO 타입의 ScriptableObject를 편집하도록 지정
[CustomEditor(typeof(EnemyDataSO))]
public class DBEditor_EnemyEditor : Editor
{
    // ===========================================================================================
    // TODO: 새로운 CSV 헤더(컬럼) 추가/변경 시: Ctrl + F 키를 눌러 [Add Header] 입력 후 찾아서 변경 
    // ===========================================================================================
    
    // 현재 편집 대상인 EnemyDataSO 에셋에 대한 참조
    EnemyDataSO targetSO;

    // 에디터 UI 상태 관리를 위한 변수
    Dictionary<int, bool> editStates = new Dictionary<int, bool>();

    int currentPage = 0; // 현재 페이지
    const int itemsPerPage = 5; // 페이지당 아이템 수 (몬스터 수)

    string exportFolderPath = ""; // CSV 파일 저장/불러오기 경로

    void OnEnable()
    {
        // 에디터가 활성화될 때, 편집 대상 SO 에셋을 가져옵니다.
        targetSO = target as EnemyDataSO;

        // 저장된 CSV 폴더 경로를 불러옵니다. (에디터별 고유 키 사용)
        exportFolderPath = EditorPrefs.GetString("DBEditor_Enemy_ExportPath", "");
    }

    // 인스펙터 창에 표시될 UI를 그리는 메서드
    public override void OnInspectorGUI()
    {
        // --- 1. CSV 폴더 선택 및 버튼 ---
        #region CSV 폴더 선택 및 버튼

        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField("CSV 저장/로드 폴더", GUILayout.Width(120));
        exportFolderPath = EditorGUILayout.TextField(exportFolderPath);
        if (GUILayout.Button("Select", GUILayout.Width(60)))
        {
            // 폴더 선택 다이얼로그를 열고 경로를 저장합니다.
            string path = EditorUtility.OpenFolderPanel("CSV 저장/로드 경로 선택 (Enemy)", exportFolderPath, "");
            if (!string.IsNullOrEmpty(path))
            {
                exportFolderPath = path;
                EditorPrefs.SetString("DBEditor_Enemy_ExportPath", exportFolderPath); // EditorPrefs에 저장
                GUI.FocusControl(null); // 텍스트 필드 포커스 해제
            }
        }
        EditorGUILayout.Space(10);
        EditorGUILayout.EndHorizontal();

        // CSV Import/Export 버튼
        if (GUILayout.Button("Export to CSV (Enemy)"))
        {
            ExportToCSV();
        }
        if (GUILayout.Button("Load from CSV (Enemy)"))
        {
            LoadFromCSV();
        }

        EditorGUILayout.Space(20); // 가시성 확보를 위한 여백

        #endregion
        
        // --- 2. 몬스터 목록 표시 ---
        #region 몬스터 목록 표시

        // 편집 대상 SO나 리스트가 유효한지 확인
        if (targetSO == null || targetSO.enemyList == null)
        {
            EditorGUILayout.HelpBox("데이터 SO가 할당되지 않았거나 몬스터 리스트(enemyList)가 초기화되지 않았습니다.", MessageType.Warning);
            return;
        }

        EditorGUILayout.LabelField("Enemy DB List", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        #endregion

        // --- 3. 몬스터 추가 버튼 ---
        #region 몬스터 추가 버튼

        if (GUILayout.Button("+ Add New Enemy"))
        {
            // 리스트에 새 EnemyData 객체 인스턴스 추가
            targetSO.enemyList.Add(new EnemyData());
            EditorUtility.SetDirty(targetSO); // SO 에셋 변경됨 표시 (저장 필요)
        }

        EditorGUILayout.Space(10);        

        #endregion
        
        // --- 4. 페이지네이션 정보 및 버튼 ---
        #region 페이지네이션 정보 및 버튼

        int totalItems = targetSO.enemyList.Count;
        int totalPages = (totalItems > 0) ? Mathf.CeilToInt(totalItems / (float)itemsPerPage) : 1;
        currentPage = Mathf.Clamp(currentPage, 0, totalPages - 1);
        if (totalItems == 0) currentPage = 0;

        EditorGUILayout.LabelField($"Page {currentPage + 1} / {totalPages} ({totalItems} enemys total)");

        // 현재 페이지에 표시할 아이템의 시작 및 끝 인덱스 계산
        int startIdx = currentPage * itemsPerPage;
        int endIdx = Mathf.Min(startIdx + itemsPerPage, totalItems);        

        #endregion
        
        // --- 5. 몬스터 목록 루프 (현재 페이지) ---
        #region 몬스터 목록 루프 (현재 페이지)

        if (totalItems == 0)
        {
            EditorGUILayout.HelpBox("몬스터가 없습니다. '+ Add New Enemy' 버튼을 눌러 추가하세요.", MessageType.Info);
        }
        else
        {
            for (int i = startIdx; i < endIdx; i++)
            {
                if (i >= targetSO.enemyList.Count)
                {
                     Debug.LogError("[DBEditor_EnemyEditor] 페이지네이션/삭제 로직 오류: 유효 범위를 벗어난 인덱스 접근 시도.");
                     continue;
                }

                // 원본 객체에 대한 '참조'를 가져오기
                EnemyData currentEnemy = targetSO.enemyList[i];

                if (!editStates.ContainsKey(i))
                {
                     editStates[i] = false;
                }

                EditorGUILayout.BeginVertical("box"); // 각 몬스터 주변에 박스 그리기

                // 몬스터 헤더 라벨
                string itemHeaderLabel = (currentEnemy.ID > 0) ? $"Enemy ID: {currentEnemy.ID}" : $"Enemy (Index {i + 1})";
                EditorGUILayout.LabelField(itemHeaderLabel, EditorStyles.boldLabel);


                if (editStates[i]) // --- 편집 모드 ---
                {
                    // TODO: [Add Header] 새로운 EnemyData 필드 추가 시 여기에 보기 UI(EditorGUILayout.LabelField...)를 추가하세요.
                    currentEnemy.ID = EditorGUILayout.IntField("ID", currentEnemy.ID);
                    currentEnemy.Enemy_Name = EditorGUILayout.TextField("Enemy_Name", currentEnemy.Enemy_Name);
                    currentEnemy.Enemy_Info = EditorGUILayout.TextField("Enemy_Info", currentEnemy.Enemy_Info);
                    
                    currentEnemy.Enemy_Rarity = EditorGUILayout.IntField("Enemy_Rarity", currentEnemy.Enemy_Rarity);
                    currentEnemy.Enemy_Price = EditorGUILayout.FloatField("Enemy_Price", currentEnemy.Enemy_Price);
                    currentEnemy.Enemy_Type = EditorGUILayout.TextField("Enemy_Type", currentEnemy.Enemy_Type);
                    currentEnemy.Enemy_Trait = EditorGUILayout.TextField("Enemy_Trait", currentEnemy.Enemy_Trait);
                    currentEnemy.Enemy_Effect = EditorGUILayout.Toggle("Enemy_Effect", currentEnemy.Enemy_Effect);
                    currentEnemy.Enemy_Health = EditorGUILayout.FloatField("Enemy_Health", currentEnemy.Enemy_Health);
                    currentEnemy.Enemy_Move_Speed = EditorGUILayout.FloatField("Enemy_Move_Speed", currentEnemy.Enemy_Move_Speed);
                    currentEnemy.Enemy_Attack_Power = EditorGUILayout.FloatField("Enemy_Attack_Power", currentEnemy.Enemy_Attack_Power);
                    currentEnemy.Enemy_Respawn_Interval = EditorGUILayout.FloatField("Enemy_Respawn_Interval", currentEnemy.Enemy_Respawn_Interval);
                    currentEnemy.Enemy_Gold_Drop = EditorGUILayout.FloatField("Enemy_Gold_Drop", currentEnemy.Enemy_Gold_Drop);
                    currentEnemy.Enemy_Two_Star_Effect = EditorGUILayout.TextField("Enemy_Two_Star_Effect", currentEnemy.Enemy_Two_Star_Effect);
                    currentEnemy.Enemy_Three_Star_Effect = EditorGUILayout.TextField("Enemy_Three_Star_Effect", currentEnemy.Enemy_Three_Star_Effect);
                    
                    // ===========================================================================================
                    // int => IntField
                    // float => FloatField
                    // string => TextField
                    // bool => Toggle
                    // Vector3 => Vector3Field
                    // 예시: currentItem.NewField = EditorGUILayout.NewFieldType("New Field", currentItem.NewField);
                    // ===========================================================================================


                    EditorGUILayout.Space(5);

                    EditorGUILayout.BeginHorizontal();
                    // 변경 사항 저장 버튼
                    GUI.backgroundColor = Color.green;
                    if (GUILayout.Button("Save Changes"))
                    {
                        editStates[i] = false;
                        EditorUtility.SetDirty(targetSO);
                        GUI.FocusControl(null);
                    }
                    // 삭제 버튼
                    GUI.backgroundColor = Color.red;
                    if (GUILayout.Button("Delete"))
                    {
                        if (EditorUtility.DisplayDialog("몬스터 삭제 확인", $"정말로 몬스터 {i + 1} (ID: {currentEnemy.ID})을 삭제하시겠습니까?", "삭제", "취소"))
                        {
                            targetSO.enemyList.RemoveAt(i);
                            editStates.Remove(i);
                            EditorUtility.SetDirty(targetSO);
                            GUI.FocusControl(null);
                            return;
                        }
                    }
                    GUI.backgroundColor = Color.white;
                    EditorGUILayout.EndHorizontal();

                }
                else // --- 보기 모드 ---
                {
                    // TODO: [Add Header] 새로운 EnemyData 필드 추가 시 여기에 보기 UI(EditorGUILayout.LabelField...)를 추가하세요.
                    EditorGUILayout.LabelField("ID", currentEnemy.ID.ToString());
                    EditorGUILayout.LabelField("Enemy_Name", currentEnemy.Enemy_Name);
                    EditorGUILayout.LabelField("Enemy_Info", currentEnemy.Enemy_Info);
                    
                    EditorGUILayout.LabelField("Enemy_Rarity", currentEnemy.Enemy_Rarity.ToString());
                    EditorGUILayout.LabelField("Enemy_Price", currentEnemy.Enemy_Price.ToString());
                    EditorGUILayout.LabelField("Enemy_Type", currentEnemy.Enemy_Type);
                    EditorGUILayout.LabelField("Enemy_Trait", currentEnemy.Enemy_Trait);
                    EditorGUILayout.LabelField("Enemy_Effect", currentEnemy.Enemy_Effect.ToString());
                    EditorGUILayout.LabelField("Enemy_Health", currentEnemy.Enemy_Health.ToString());
                    EditorGUILayout.LabelField("Enemy_Move_Speed", currentEnemy.Enemy_Move_Speed.ToString());
                    EditorGUILayout.LabelField("Enemy_Attack_Power", currentEnemy.Enemy_Attack_Power.ToString());
                    EditorGUILayout.LabelField("Enemy_Respawn_Interval", currentEnemy.Enemy_Respawn_Interval.ToString());
                    EditorGUILayout.LabelField("Enemy_Gold_Drop", currentEnemy.Enemy_Gold_Drop.ToString());
                    EditorGUILayout.LabelField("Enemy_Two_Star_Effect", currentEnemy.Enemy_Two_Star_Effect);
                    EditorGUILayout.LabelField("Enemy_Three_Star_Effect", currentEnemy.Enemy_Three_Star_Effect);

                    EditorGUILayout.Space(5);

                    // 편집 버튼
                    if (GUILayout.Button("Edit"))
                    {
                        editStates[i] = true;
                        GUI.FocusControl(null);
                    }
                }

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space(5);
            }
             // 삭제 후 인덱스 밀림 등에 대비하여 Repaint 호출
             // (삭제 로직에서 return 하므로 이 코드가 항상 실행되지는 않음. 필요시 OnInspectorGUI 시작 부분 등에 추가 고려)
             // if (GUI.changed) Repaint();
        }

        #endregion
        
        // --- 6. 페이지네이션 이전/다음 버튼 ---
        #region 페이지네이션 이전/다음 버튼

        EditorGUILayout.BeginHorizontal();
        GUI.enabled = (currentPage > 0);
        if (GUILayout.Button("Prev"))
        {
            currentPage--;
            editStates.Clear();
            GUI.FocusControl(null);
        }
        GUI.enabled = (currentPage < totalPages - 1);
        if (GUILayout.Button("Next"))
        {
            currentPage++;
            editStates.Clear();
            GUI.FocusControl(null);
        }
        GUI.enabled = true;
        EditorGUILayout.EndHorizontal();


        EditorGUILayout.Space(20); // 인스펙터 하단 여백

        #endregion

        // GUI 변경이 있었으면 인스펙터 갱신 요청
        if (GUI.changed)
        {
            Repaint();
        }
    }

    /// <summary>
    /// CSV 파일에서 데이터를 불러와 SO의 enemyList를 갱신합니다.
    /// </summary>
    void LoadFromCSV()
    {
        if (targetSO == null)
        {
            Debug.LogError("[DBEditor_EnemyEditor] 로드 실패: 데이터 SO가 할당되지 않았습니다.");
            EditorUtility.DisplayDialog("로드 실패", "데이터 SO가 할당되지 않았습니다.", "확인");
            return;
        }

        string path = EditorUtility.OpenFilePanel("몬스터 CSV 파일 선택", exportFolderPath, "csv");
        if (string.IsNullOrEmpty(path))
        {
            Debug.Log("[DBEditor_EnemyEditor] CSV 로드 취소됨.");
            return;
        }

        if (!File.Exists(path))
        {
            Debug.LogError($"[DBEditor_EnemyEditor] 로드 실패: 파일 없음 - {path}");
            EditorUtility.DisplayDialog("로드 실패", "선택한 파일을 찾을 수 없습니다.", "확인");
            return;
        }

        try
        {
            using (var reader = new StreamReader(path))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                List<dynamic> records;
                 try
                 {
                      records = csv.GetRecords<dynamic>().ToList();
                 }
                 catch (CsvHelper.MissingFieldException mfEx)
                 {
                      Debug.LogError($"[DBEditor_EnemyEditor] CSV 로드 중 필수 필드 누락 오류: {path}\n{mfEx.Message}");
                      EditorUtility.DisplayDialog("로드 실패", $"CSV 파일 읽기 오류: 필수 컬럼이 누락되었습니다. ({mfEx.Message})", "확인");
                      return;
                 }
                 catch (HeaderValidationException hvEx)
                 {
                      Debug.LogError($"[DBEditor_EnemyEditor] CSV 로드 중 헤더 검증 오류: {path}\n{hvEx.Message}");
                      EditorUtility.DisplayDialog("로드 실패", $"CSV 파일 헤더 검증 오류: 예상치 못한 헤더가 있거나 필수 헤더가 누락되었습니다. ({hvEx.Message})", "확인");
                      return;
                 }
                 catch (Exception csvEx)
                 {
                      Debug.LogError($"[DBEditor_EnemyEditor] CSV 읽기 중 일반 오류: {path}\n{csvEx.Message}");
                       EditorUtility.DisplayDialog("로드 실패", $"CSV 파일 읽기 중 알 수 없는 오류 발생: {csvEx.Message}", "확인");
                      return;
                 }


                List<Dictionary<string, string>> rawCsvData = new List<Dictionary<string, string>>();
                foreach (var record in records)
                {
                    var dict = new Dictionary<string, string>();
                    var properties = (IDictionary<string, object>)record;
                    foreach (var prop in properties)
                    {
                        dict[prop.Key] = prop.Value?.ToString() ?? "";
                    }
                    rawCsvData.Add(dict);
                }

                // CsvDataMapper를 사용하여 Dictionary 리스트를 EnemyData 클래스 리스트로 변환 (새로운 매핑 메서드 필요)
                List<EnemyData> loadedEnemyList = CsvDataMapper.MapDictListToEnemyDataList(rawCsvData);

                targetSO.enemyList = loadedEnemyList;

                EditorUtility.SetDirty(targetSO);

                editStates.Clear();
                currentPage = 0;

                Debug.Log($"[DBEditor_EnemyEditor] CSV 로드 완료: {path}, 총 {loadedEnemyList.Count}개 몬스터 로드됨.");
                EditorUtility.DisplayDialog("로드 완료", $"{loadedEnemyList.Count}개 몬스터를 성공적으로 로드했습니다.", "확인");
            }
        }
        catch (FileNotFoundException)
        {
             Debug.LogError($"[DBEditor_EnemyEditor] 로드 실패: 파일을 찾을 수 없거나 접근 권한 없음 - {path}");
             EditorUtility.DisplayDialog("로드 실패", "파일을 찾을 수 없거나 접근 권한이 없습니다.", "확인");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[DBEditor_EnemyEditor] CSV 로드 중 알 수 없는 오류 발생: {path}\n{ex.Message}");
            EditorUtility.DisplayDialog("로드 실패", $"CSV 파일 로드 중 예상치 못한 오류 발생: {ex.Message}", "확인");
        }
    }

    /// <summary>
    /// SO의 enemyList 데이터를 CSV 파일로 내보냅니다.
    /// </summary>
    void ExportToCSV()
    {
        if (targetSO == null)
        {
            Debug.LogError("[DBEditor_EnemyEditor] 내보내기 실패: 데이터 SO가 할당되지 않았습니다.");
            EditorUtility.DisplayDialog("내보내기 실패", "데이터 SO가 할당되지 않았습니다.", "확인");
            return;
        }

        if (string.IsNullOrEmpty(exportFolderPath))
        {
            Debug.LogError("[DBEditor_EnemyEditor] 내보내기 실패: CSV 저장 폴더가 지정되지 않았습니다.");
            EditorUtility.DisplayDialog("내보내기 실패", "CSV 파일을 저장할 폴더를 먼저 지정해주세요.", "확인");
            return;
        }

        string baseFileName = "Enemy"; // EnemyDataSO에 대한 에디터이므로 "Enemy" 사용
        string filePath = Path.Combine(exportFolderPath, baseFileName + ".csv");

        try
        {
            // CsvDataMapper를 사용하여 EnemyData 리스트를 Dictionary 리스트로 변환 (새로운 매핑 메서드 필요)
            List<Dictionary<string, string>> rawCsvData = CsvDataMapper.MapEnemyDataListToDictList(targetSO.enemyList);

            // CSV 파일에 작성할 헤더 순서를 정의합니다.
            // EnemyData 클래스의 속성 이름과 일치해야 합니다.
            // TODO: [Add Header] 새로운 EnemyData 필드 추가 시 여기에 보기 UI(EditorGUILayout.LabelField...)를 추가하세요.
            string[] headers = { "ID", "Enemy_Name", "Enemy_Info", 
                "Enemy_Rarity", 
                "Enemy_Price", 
                "Enemy_Type", 
                "Enemy_Trait", 
                "Enemy_Effect", 
                "Enemy_Health", 
                "Enemy_Move_Speed", 
                "Enemy_Attack_Power", 
                "Enemy_Respawn_Interval", 
                "Enemy_Gold_Drop", 
                "Enemy_Two_Star_Effect", 
                "Enemy_Three_Star_Effect"
            };
            											
            


            using (var writer = new StreamWriter(filePath))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                // 헤더 로우 작성
                foreach (var header in headers)
                {
                    csv.WriteField(header);
                }
                csv.NextRecord();

                // 데이터 로우 작성
                foreach (var row in rawCsvData)
                {
                    foreach (var header in headers)
                    {
                        if (row.TryGetValue(header, out string value))
                        {
                             csv.WriteField(value);
                        }
                        else
                        {
                             Debug.LogWarning($"[DBEditor_EnemyEditor] Export: Dictionary에 헤더 '{header}' 키가 없습니다. Context: Enemy ID {row.GetValueOrDefault("ID", "Unknown")}.");
                             csv.WriteField("");
                        }
                    }
                    csv.NextRecord();
                }
            }

            AssetDatabase.Refresh();

            Debug.Log($"[DBEditor_EnemyEditor] CSV 내보내기 완료: {filePath}, 총 {targetSO.enemyList.Count}개 몬스터 저장됨.");
            EditorUtility.DisplayDialog("내보내기 완료", $"{targetSO.enemyList.Count}개 몬스터를 {filePath}에 성공적으로 저장했습니다.", "확인");

        }
        catch (Exception ex)
        {
            Debug.LogError($"[DBEditor_EnemyEditor] CSV 내보내기 중 오류 발생: {filePath}\n{ex.Message}");
            EditorUtility.DisplayDialog("내보내기 실패", $"CSV 파일 내보내기 중 예상치 못한 오류 발생: {ex.Message}", "확인");
        }
    }
}