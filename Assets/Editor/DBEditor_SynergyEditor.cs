using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;
using CsvHelper; // CsvHelper 라이브러리 사용
using System.Globalization; // CultureInfo 사용
using System.Linq; // LINQ 사용 (GetRecords<dynamic>().ToList() 등)
using System.Dynamic; // dynamic 타입 사용 시 필요 (GetRecords<dynamic>)
using System; // Exception 등 사용

// 에디터가 SynergyDataSO 타입의 ScriptableObject를 편집하도록 지정
[CustomEditor(typeof(SynergyDataSO))]
public class DBEditor_SynergyEditor : Editor
{
    // ===========================================================================================
    // TODO: 새로운 CSV 헤더(컬럼) 추가/변경 시: Ctrl + F 키를 눌러 [Add Header] 입력 후 찾아서 변경 
    // ===========================================================================================
    
    // 현재 편집 대상인 SynergyDataSO 에셋에 대한 참조
    SynergyDataSO targetSO;

    // 에디터 UI 상태 관리를 위한 변수
    Dictionary<int, bool> editStates = new Dictionary<int, bool>();

    int currentPage = 0; // 현재 페이지
    const int itemsPerPage = 5; // 페이지당 아이템 수 (몬스터 수)

    string exportFolderPath = ""; // CSV 파일 저장/불러오기 경로

    void OnEnable()
    {
        // 에디터가 활성화될 때, 편집 대상 SO 에셋을 가져옵니다.
        targetSO = target as SynergyDataSO;

        // 저장된 CSV 폴더 경로를 불러옵니다. (에디터별 고유 키 사용)
        exportFolderPath = EditorPrefs.GetString("DBEditor_Synergy_ExportPath", "");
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
            string path = EditorUtility.OpenFolderPanel("CSV 저장/로드 경로 선택 (Synergy)", exportFolderPath, "");
            if (!string.IsNullOrEmpty(path))
            {
                exportFolderPath = path;
                EditorPrefs.SetString("DBEditor_Synergy_ExportPath", exportFolderPath); // EditorPrefs에 저장
                GUI.FocusControl(null); // 텍스트 필드 포커스 해제
            }
        }
        EditorGUILayout.Space(10);
        EditorGUILayout.EndHorizontal();

        // CSV Import/Export 버튼
        if (GUILayout.Button("Export to CSV (Synergy)"))
        {
            ExportToCSV();
        }
        if (GUILayout.Button("Load from CSV (Synergy)"))
        {
            LoadFromCSV();
        }

        EditorGUILayout.Space(20); // 가시성 확보를 위한 여백

        #endregion
        
        // --- 2. 몬스터 목록 표시 ---
        #region 몬스터 목록 표시

        // 편집 대상 SO나 리스트가 유효한지 확인
        if (targetSO == null || targetSO.synergyList == null)
        {
            EditorGUILayout.HelpBox("데이터 SO가 할당되지 않았거나 몬스터 리스트(synergyList)가 초기화되지 않았습니다.", MessageType.Warning);
            return;
        }

        EditorGUILayout.LabelField("Synergy DB List", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        #endregion

        // --- 3. 몬스터 추가 버튼 ---
        #region 몬스터 추가 버튼

        if (GUILayout.Button("+ Add New Synergy"))
        {
            // 리스트에 새 SynergyData 객체 인스턴스 추가
            targetSO.synergyList.Add(new SynergyData());
            EditorUtility.SetDirty(targetSO); // SO 에셋 변경됨 표시 (저장 필요)
        }

        EditorGUILayout.Space(10);        

        #endregion
        
        // --- 4. 페이지네이션 정보 및 버튼 ---
        #region 페이지네이션 정보 및 버튼

        int totalItems = targetSO.synergyList.Count;
        int totalPages = (totalItems > 0) ? Mathf.CeilToInt(totalItems / (float)itemsPerPage) : 1;
        currentPage = Mathf.Clamp(currentPage, 0, totalPages - 1);
        if (totalItems == 0) currentPage = 0;

        EditorGUILayout.LabelField($"Page {currentPage + 1} / {totalPages} ({totalItems} synergys total)");

        // 현재 페이지에 표시할 아이템의 시작 및 끝 인덱스 계산
        int startIdx = currentPage * itemsPerPage;
        int endIdx = Mathf.Min(startIdx + itemsPerPage, totalItems);        

        #endregion
        
        // --- 5. 몬스터 목록 루프 (현재 페이지) ---
        #region 몬스터 목록 루프 (현재 페이지)

        if (totalItems == 0)
        {
            EditorGUILayout.HelpBox("몬스터가 없습니다. '+ Add New Synergy' 버튼을 눌러 추가하세요.", MessageType.Info);
        }
        else
        {
            for (int i = startIdx; i < endIdx; i++)
            {
                if (i >= targetSO.synergyList.Count)
                {
                     Debug.LogError("[DBEditor_SynergyEditor] 페이지네이션/삭제 로직 오류: 유효 범위를 벗어난 인덱스 접근 시도.");
                     continue;
                }

                // 원본 객체에 대한 '참조'를 가져오기
                SynergyData currentSynergy = targetSO.synergyList[i];

                if (!editStates.ContainsKey(i))
                {
                     editStates[i] = false;
                }

                EditorGUILayout.BeginVertical("box"); // 각 몬스터 주변에 박스 그리기

                // 몬스터 헤더 라벨
                string itemHeaderLabel = (currentSynergy.ID > 0) ? $"Synergy ID: {currentSynergy.ID}" : $"Synergy (Index {i + 1})";
                EditorGUILayout.LabelField(itemHeaderLabel, EditorStyles.boldLabel);


                if (editStates[i]) // --- 편집 모드 ---
                {
                    // TODO: [Add Header] 새로운 SynergyData 필드 추가 시 여기에 보기 UI(EditorGUILayout.LabelField...)를 추가하세요.
                    currentSynergy.ID = EditorGUILayout.IntField("ID", currentSynergy.ID);
                    currentSynergy.Synergy_Name = EditorGUILayout.TextField("Synergy_Name", currentSynergy.Synergy_Name);
                    currentSynergy.Synergy_Info = EditorGUILayout.TextField("Synergy_Info", currentSynergy.Synergy_Info);
                    
                    currentSynergy.Synergy_Unit_Count = EditorGUILayout.IntField("Synergy_Unit_Count", currentSynergy.Synergy_Unit_Count);
                    currentSynergy.Synergy_Effect_On_Enemy = EditorGUILayout.TextField("Synergy_Effect_On_Enemy", currentSynergy.Synergy_Effect_On_Enemy);
                    currentSynergy.Synergy_Effect_On_Player = EditorGUILayout.TextField("Synergy_Effect_On_Player", currentSynergy.Synergy_Effect_On_Player);                    		
                    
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
                        if (EditorUtility.DisplayDialog("몬스터 삭제 확인", $"정말로 몬스터 {i + 1} (ID: {currentSynergy.ID})을 삭제하시겠습니까?", "삭제", "취소"))
                        {
                            targetSO.synergyList.RemoveAt(i);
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
                    // TODO: [Add Header] 새로운 SynergyData 필드 추가 시 여기에 보기 UI(EditorGUILayout.LabelField...)를 추가하세요.
                    EditorGUILayout.LabelField("ID", currentSynergy.ID.ToString());
                    EditorGUILayout.LabelField("Synergy_Name", currentSynergy.Synergy_Name);
                    EditorGUILayout.LabelField("Synergy_Info", currentSynergy.Synergy_Info);
                    
                    EditorGUILayout.LabelField("Synergy_Unit_Count", currentSynergy.Synergy_Unit_Count.ToString());
                    EditorGUILayout.LabelField("Synergy_Effect_On_Enemy", currentSynergy.Synergy_Effect_On_Enemy);
                    EditorGUILayout.LabelField("Synergy_Effect_On_Player", currentSynergy.Synergy_Effect_On_Player);
                    		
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
    /// CSV 파일에서 데이터를 불러와 SO의 synergyList를 갱신합니다.
    /// </summary>
    void LoadFromCSV()
    {
        if (targetSO == null)
        {
            Debug.LogError("[DBEditor_SynergyEditor] 로드 실패: 데이터 SO가 할당되지 않았습니다.");
            EditorUtility.DisplayDialog("로드 실패", "데이터 SO가 할당되지 않았습니다.", "확인");
            return;
        }

        string path = EditorUtility.OpenFilePanel("몬스터 CSV 파일 선택", exportFolderPath, "csv");
        if (string.IsNullOrEmpty(path))
        {
            Debug.Log("[DBEditor_SynergyEditor] CSV 로드 취소됨.");
            return;
        }

        if (!File.Exists(path))
        {
            Debug.LogError($"[DBEditor_SynergyEditor] 로드 실패: 파일 없음 - {path}");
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
                      Debug.LogError($"[DBEditor_SynergyEditor] CSV 로드 중 필수 필드 누락 오류: {path}\n{mfEx.Message}");
                      EditorUtility.DisplayDialog("로드 실패", $"CSV 파일 읽기 오류: 필수 컬럼이 누락되었습니다. ({mfEx.Message})", "확인");
                      return;
                 }
                 catch (HeaderValidationException hvEx)
                 {
                      Debug.LogError($"[DBEditor_SynergyEditor] CSV 로드 중 헤더 검증 오류: {path}\n{hvEx.Message}");
                      EditorUtility.DisplayDialog("로드 실패", $"CSV 파일 헤더 검증 오류: 예상치 못한 헤더가 있거나 필수 헤더가 누락되었습니다. ({hvEx.Message})", "확인");
                      return;
                 }
                 catch (Exception csvEx)
                 {
                      Debug.LogError($"[DBEditor_SynergyEditor] CSV 읽기 중 일반 오류: {path}\n{csvEx.Message}");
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

                // CsvDataMapper를 사용하여 Dictionary 리스트를 SynergyData 클래스 리스트로 변환 (새로운 매핑 메서드 필요)
                List<SynergyData> loadedSynergyList = CsvDataMapper.MapDictListToSynergyDataList(rawCsvData);

                targetSO.synergyList = loadedSynergyList;

                EditorUtility.SetDirty(targetSO);

                editStates.Clear();
                currentPage = 0;

                Debug.Log($"[DBEditor_SynergyEditor] CSV 로드 완료: {path}, 총 {loadedSynergyList.Count}개 몬스터 로드됨.");
                EditorUtility.DisplayDialog("로드 완료", $"{loadedSynergyList.Count}개 몬스터를 성공적으로 로드했습니다.", "확인");
            }
        }
        catch (FileNotFoundException)
        {
             Debug.LogError($"[DBEditor_SynergyEditor] 로드 실패: 파일을 찾을 수 없거나 접근 권한 없음 - {path}");
             EditorUtility.DisplayDialog("로드 실패", "파일을 찾을 수 없거나 접근 권한이 없습니다.", "확인");
        }
        catch (Exception ex)
        {
            Debug.LogError($"[DBEditor_SynergyEditor] CSV 로드 중 알 수 없는 오류 발생: {path}\n{ex.Message}");
            EditorUtility.DisplayDialog("로드 실패", $"CSV 파일 로드 중 예상치 못한 오류 발생: {ex.Message}", "확인");
        }
    }

    /// <summary>
    /// SO의 synergyList 데이터를 CSV 파일로 내보냅니다.
    /// </summary>
    void ExportToCSV()
    {
        if (targetSO == null)
        {
            Debug.LogError("[DBEditor_SynergyEditor] 내보내기 실패: 데이터 SO가 할당되지 않았습니다.");
            EditorUtility.DisplayDialog("내보내기 실패", "데이터 SO가 할당되지 않았습니다.", "확인");
            return;
        }

        if (string.IsNullOrEmpty(exportFolderPath))
        {
            Debug.LogError("[DBEditor_SynergyEditor] 내보내기 실패: CSV 저장 폴더가 지정되지 않았습니다.");
            EditorUtility.DisplayDialog("내보내기 실패", "CSV 파일을 저장할 폴더를 먼저 지정해주세요.", "확인");
            return;
        }

        string baseFileName = "Synergy"; // SynergyDataSO에 대한 에디터이므로 "Synergy" 사용
        string filePath = Path.Combine(exportFolderPath, baseFileName + ".csv");

        try
        {
            // CsvDataMapper를 사용하여 SynergyData 리스트를 Dictionary 리스트로 변환 (새로운 매핑 메서드 필요)
            List<Dictionary<string, string>> rawCsvData = CsvDataMapper.MapSynergyDataListToDictList(targetSO.synergyList);

            // CSV 파일에 작성할 헤더 순서를 정의합니다.
            // SynergyData 클래스의 속성 이름과 일치해야 합니다.
            // TODO: [Add Header] 새로운 SynergyData 필드 추가 시 여기에 보기 UI(EditorGUILayout.LabelField...)를 추가하세요.
            string[] headers = { "ID", "Synergy_Name", "Synergy_Info", 
                "Synergy_Unit_Count", 
                "Synergy_Effect_On_Enemy", 
                "Synergy_Effect_On_Player", 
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
                             Debug.LogWarning($"[DBEditor_SynergyEditor] Export: Dictionary에 헤더 '{header}' 키가 없습니다. Context: Synergy ID {row.GetValueOrDefault("ID", "Unknown")}.");
                             csv.WriteField("");
                        }
                    }
                    csv.NextRecord();
                }
            }

            AssetDatabase.Refresh();

            Debug.Log($"[DBEditor_SynergyEditor] CSV 내보내기 완료: {filePath}, 총 {targetSO.synergyList.Count}개 몬스터 저장됨.");
            EditorUtility.DisplayDialog("내보내기 완료", $"{targetSO.synergyList.Count}개 몬스터를 {filePath}에 성공적으로 저장했습니다.", "확인");

        }
        catch (Exception ex)
        {
            Debug.LogError($"[DBEditor_SynergyEditor] CSV 내보내기 중 오류 발생: {filePath}\n{ex.Message}");
            EditorUtility.DisplayDialog("내보내기 실패", $"CSV 파일 내보내기 중 예상치 못한 오류 발생: {ex.Message}", "확인");
        }
    }
}