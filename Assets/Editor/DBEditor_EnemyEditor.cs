using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO; // 파일 입출력
using CsvHelper; // CsvHelper 라이브러리
using System.Globalization; // CultureInfo
using System; // Exception

// EnemyDataSO 타입의 ScriptableObject를 편집하는 커스텀 에디터
[CustomEditor(typeof(EnemyDataSO))]
public class DBEditor_EnemyEditor : Editor
{
    // TODO: 새로운 CSV 헤더(컬럼) 추가/변경 시 관련 코드 변경 필요 (Ctrl + F 검색: Add Header)

    // 현재 편집 대상 SO 에셋
    EnemyDataSO targetSO;

    // 에디터 UI 상태 변수
    // 인덱스 기반 editStates는 리스트 변경(삭제) 시 인덱스 오류 가능성 있음.
    // 데이터 양이 많고 삭제가 잦다면 Enemy ID 등 고유 값 기반으로 변경 고려 필요.
    Dictionary<int, bool> editStates = new Dictionary<int, bool>(); // 몬스터 목록 각 행의 편집 모드 상태

    int currentPage = 0; // 현재 페이지
    const int itemsPerPage = 5; // 페이지당 아이템 수 (몬스터 수)

    string saveFolderPath = ""; // CSV 저장 폴더 경로
    string loadFolderPath = ""; // CSV 로드 폴더 경로
    string exportFolderPath = ""; // CSV 내보내기 폴더 경로

    // EditorPrefs 키 상수 (폴더 경로 저장/로드용 - Enemy 에디터 전용)
    const string SavePathKey = "DBEditor_Enemy_SavePath";
    const string LoadPathKey = "DBEditor_Enemy_LoadPath";
    const string ExportPathKey = "DBEditor_Enemy_ExportPath";

    // 검색 기능 관련 변수
    string searchIdInput = ""; // 검색 ID 입력 필드의 문자열

    void OnEnable()
    {
        // 에디터 활성화 시 대상 SO 에셋 참조 가져오기
        targetSO = target as EnemyDataSO;

        // EditorPrefs에서 저장된 폴더 경로 불러오기 (Enemy 에디터 전용 키 사용)
        saveFolderPath = EditorPrefs.GetString(SavePathKey, "");
        loadFolderPath = EditorPrefs.GetString(LoadPathKey, "");
        exportFolderPath = EditorPrefs.GetString(ExportPathKey, "");
    }

    // 인스펙터 UI 그리기
    public override void OnInspectorGUI()
    {
        // SO나 리스트 유효성 검사 및 리스트 초기화 버튼
        if (!targetSO || targetSO.enemyList == null)
        {
            EditorGUILayout.HelpBox("데이터 SO가 할당되지 않았거나 몬스터 리스트(enemyList)가 초기화되지 않았습니다.", MessageType.Warning);
            if (targetSO && targetSO.enemyList == null)
            {
                if (GUILayout.Button("Initialize Enemy List"))
                {
                    targetSO.enemyList = new List<EnemyData>();
                    EditorUtility.SetDirty(targetSO);
                }
            }
            return;
        }

        // --- 1. CSV 폴더 선택 및 버튼 ---
        #region 1. CSV 폴더 선택 및 버튼

        DrawFolderPathSelector("저장 경로", ref saveFolderPath, SavePathKey);
        DrawFolderPathSelector("로드 경로", ref loadFolderPath, LoadPathKey);
        DrawFolderPathSelector("내보낼 경로", ref exportFolderPath, ExportPathKey);

        EditorGUILayout.Space();

        // CSV Import/Export 버튼
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Export to CSV (Enemy)"))
        {
            ExportToCSV();
        }
        if (GUILayout.Button("Load from CSV (Enemy)"))
        {
            LoadFromCSV();
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(20);

        #endregion

        // --- 몬스터 검색 기능 (입력) ---
        #region Enemy Search Input

        EditorGUILayout.LabelField("몬스터 검색 (ID)", EditorStyles.boldLabel);
        EditorGUILayout.BeginHorizontal();
        searchIdInput = EditorGUILayout.TextField("ID:", searchIdInput);
        if (GUILayout.Button("Search", GUILayout.Width(80)))
        {
            SearchEnemyById(searchIdInput); // 검색 메서드 호출
        }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(20);

        #endregion


        // --- 2. 몬스터 목록 표시 ---
        #region 2. 몬스터 목록 표시 (헤더)

        EditorGUILayout.LabelField("Enemy DB List", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        #endregion


        // --- 3. 몬스터 추가 버튼 ---
        #region 3. 몬스터 추가 버튼

        if (GUILayout.Button("+ Add New Enemy"))
        {
            targetSO.enemyList.Add(new EnemyData()); // 리스트에 새 EnemyData 객체 추가
            EditorUtility.SetDirty(targetSO); // SO 에셋 변경됨 표시
            editStates.Clear(); // 리스트 구조 변경 시 편집 상태 초기화 (안전)
            GUI.FocusControl(null); // 포커스 해제
            // 추가된 아이템이 보이도록 마지막 페이지로 이동 고려 가능
            currentPage = Mathf.Max(0, Mathf.CeilToInt(targetSO.enemyList.Count / (float)itemsPerPage) - 1);
            Repaint(); // 페이지 이동 후 즉시 UI 갱신
        }

        EditorGUILayout.Space(10);

        #endregion


        // --- 4. 페이지네이션 정보 및 버튼 ---
        #region 4. 페이지네이션 정보 및 버튼

        int totalItems = targetSO.enemyList.Count;
        int totalPages = (totalItems > 0) ? Mathf.CeilToInt(totalItems / (float)itemsPerPage) : 1;
        currentPage = Mathf.Clamp(currentPage, 0, totalPages - 1);
        if (totalItems == 0) currentPage = 0;

        EditorGUILayout.LabelField($"Page {currentPage + 1} / {totalPages} ({totalItems} enemies total)"); // 'items' 대신 'enemies' 사용 (오타 수정)

        int startIdx = currentPage * itemsPerPage;
        int endIdx = Mathf.Min(startIdx + itemsPerPage, totalItems);

        #endregion

        // --- 5. 몬스터 목록 루프 (현재 페이지 아이템만) ---
        #region 5. 몬스터 목록 루프

        if (totalItems == 0) // 몬스터가 하나도 없을 경우 메시지 표시
        {
            EditorGUILayout.HelpBox("몬스터가 없습니다. '+ Add New Enemy' 버튼을 눌러 추가하세요.", MessageType.Info);
        }
        else
        {
            // 현재 페이지의 몬스터들을 순회하며 UI 그리기
            for (int i = startIdx; i < endIdx; i++)
            {
                // 리스트 안전 장치 (삭제 등으로 리스트 크기가 줄었을 경우 대비)
                if (i >= targetSO.enemyList.Count) continue;

                EnemyData currentEnemy = targetSO.enemyList[i];

                // 해당 인덱스의 편집 상태 초기화 (새로 추가된 몬스터 등)
                if (!editStates.ContainsKey(i))
                {
                    editStates[i] = false;
                }

                EditorGUILayout.BeginVertical("box"); // 각 몬스터 주변에 박스 그리기

                // 몬스터 헤더 라벨 (ID 또는 인덱스 표시)
                string itemHeaderLabel = (currentEnemy.ID > 0) ? $"Enemy ID: {currentEnemy.ID}" : $"Enemy (Index {i})"; // 인덱스 0부터 시작
                EditorGUILayout.LabelField(itemHeaderLabel, EditorStyles.boldLabel);


                if (editStates[i]) // --- 편집 모드 ---
                {
                    // TODO: [Add Header-Enemy] 새로운 EnemyData 필드 추가 시 여기에 편집 UI를 추가하세요. (예: EditorGUILayout.IntField)
                    currentEnemy.ID = EditorGUILayout.IntField("ID", currentEnemy.ID);
                    currentEnemy.Enemy_Name = EditorGUILayout.TextField("Enemy_Name", currentEnemy.Enemy_Name);
                    currentEnemy.Enemy_StarLevel = EditorGUILayout.IntField("Enemy_StarLevel", currentEnemy.Enemy_StarLevel);
                    currentEnemy.Enemy_HP_Regeneration = EditorGUILayout.FloatField("Enemy_HP_Regeneration", currentEnemy.Enemy_HP_Regeneration);
                    currentEnemy.Enemy_Info = EditorGUILayout.TextField("Enemy_Info", currentEnemy.Enemy_Info);

                    currentEnemy.Enemy_Rarity = EditorGUILayout.IntField("Enemy_Rarity", currentEnemy.Enemy_Rarity);
                    currentEnemy.Enemy_Price = EditorGUILayout.FloatField("Enemy_Price", currentEnemy.Enemy_Price);
                    currentEnemy.Enemy_Type = EditorGUILayout.TextField("Enemy_Type", currentEnemy.Enemy_Type);
                    currentEnemy.Enemy_Trait = EditorGUILayout.TextField("Enemy_Trait", currentEnemy.Enemy_Trait);
                    currentEnemy.Enemy_Effect = EditorGUILayout.Toggle("Enemy_Effect", currentEnemy.Enemy_Effect); // bool 필드 예시
                    currentEnemy.Enemy_Health = EditorGUILayout.FloatField("Enemy_Health", currentEnemy.Enemy_Health);
                    currentEnemy.Enemy_Move_Speed = EditorGUILayout.FloatField("Enemy_Move_Speed", currentEnemy.Enemy_Move_Speed);
                    currentEnemy.Enemy_Attack_Power = EditorGUILayout.FloatField("Enemy_Attack_Power", currentEnemy.Enemy_Attack_Power);
                    currentEnemy.Enemy_Respawn_Interval = EditorGUILayout.FloatField("Enemy_Respawn_Interval", currentEnemy.Enemy_Respawn_Interval);
                    currentEnemy.Enemy_Gold_Drop = EditorGUILayout.FloatField("Enemy_Gold_Drop", currentEnemy.Enemy_Gold_Drop);
                    currentEnemy.Enemy_Two_Star_Effect = EditorGUILayout.TextField("Enemy_Two_Star_Effect", currentEnemy.Enemy_Two_Star_Effect);
                    currentEnemy.Enemy_Three_Star_Effect = EditorGUILayout.TextField("Enemy_Three_Star_Effect", currentEnemy.Enemy_Three_Star_Effect);


                    EditorGUILayout.Space(5);

                    EditorGUILayout.BeginHorizontal();
                    // 변경 사항 저장 버튼
                    GUI.backgroundColor = Color.green;
                    if (GUILayout.Button("Save Changes"))
                    {
                        editStates[i] = false; // 편집 모드 종료
                        EditorUtility.SetDirty(targetSO); // SO 에셋 변경됨 표시 (저장 필요)
                        GUI.FocusControl(null); // 포커스 해제
                    }
                    // 삭제 버튼
                    GUI.backgroundColor = Color.red;
                    if (GUILayout.Button("Delete"))
                    {
                        // 삭제 확인 대화 상자
                        if (EditorUtility.DisplayDialog("몬스터 삭제 확인", $"정말로 몬스터 (ID: {currentEnemy.ID}, Index: {i})을 삭제하시겠습니까?", "삭제", "취소")) // '캐릭터' 대신 '몬스터' 사용
                        {
                            targetSO.enemyList.RemoveAt(i); // 해당 인덱스 아이템 삭제
                            editStates.Clear(); // 리스트 구조 변경 시 편집 상태 전체 초기화 (안전)
                            EditorUtility.SetDirty(targetSO); // SO 에셋 변경됨 표시
                            GUI.FocusControl(null);
                            Repaint(); // UI 다시 그리기 요청
                            return; // 삭제 처리 후 이벤트 처리 중단
                        }
                    }
                    GUI.backgroundColor = Color.white;
                    EditorGUILayout.EndHorizontal();
                }
                else // --- 보기 모드 ---
                {
                    // TODO: [Add Header-Enemy] 새로운 EnemyData 필드 추가 시 여기에 보기 UI를 추가하세요. (예: EditorGUILayout.LabelField)
                    EditorGUILayout.LabelField("ID", currentEnemy.ID.ToString());
                    EditorGUILayout.LabelField("Enemy_Name", currentEnemy.Enemy_Name);
                    EditorGUILayout.LabelField("Enemy_StarLevel", currentEnemy.Enemy_StarLevel.ToString());
                    EditorGUILayout.LabelField("Enemy_HP_Regeneration", currentEnemy.Enemy_HP_Regeneration.ToString(CultureInfo.CurrentCulture));
                    EditorGUILayout.LabelField("Enemy_Info", currentEnemy.Enemy_Info);

                    EditorGUILayout.LabelField("Enemy_Rarity", currentEnemy.Enemy_Rarity.ToString());
                    EditorGUILayout.LabelField("Enemy_Price", currentEnemy.Enemy_Price.ToString(CultureInfo.CurrentCulture));
                    EditorGUILayout.LabelField("Enemy_Type", currentEnemy.Enemy_Type);
                    EditorGUILayout.LabelField("Enemy_Trait", currentEnemy.Enemy_Trait);
                    EditorGUILayout.LabelField("Enemy_Effect", currentEnemy.Enemy_Effect.ToString()); // bool 필드 예시
                    EditorGUILayout.LabelField("Enemy_Health", currentEnemy.Enemy_Health.ToString(CultureInfo.CurrentCulture));
                    EditorGUILayout.LabelField("Enemy_Move_Speed", currentEnemy.Enemy_Move_Speed.ToString(CultureInfo.CurrentCulture));
                    EditorGUILayout.LabelField("Enemy_Attack_Power", currentEnemy.Enemy_Attack_Power.ToString(CultureInfo.CurrentCulture));
                    EditorGUILayout.LabelField("Enemy_Respawn_Interval", currentEnemy.Enemy_Respawn_Interval.ToString(CultureInfo.CurrentCulture));
                    EditorGUILayout.LabelField("Enemy_Gold_Drop", currentEnemy.Enemy_Gold_Drop.ToString(CultureInfo.CurrentCulture));
                    EditorGUILayout.LabelField("Enemy_Two_Star_Effect", currentEnemy.Enemy_Two_Star_Effect);
                    EditorGUILayout.LabelField("Enemy_Three_Star_Effect", currentEnemy.Enemy_Three_Star_Effect);

                    EditorGUILayout.Space(5);

                    // 편집 버튼
                    if (GUILayout.Button("Edit"))
                    {
                        editStates[i] = true; // 해당 아이템 편집 모드로 전환
                        GUI.FocusControl(null);
                    }
                }

                EditorGUILayout.EndVertical(); // 박스 끝
                EditorGUILayout.Space(5); // 아이템 간 여백
            } // for 루프 끝
        } // totalItems > 0 끝

        #endregion


        // --- 6. 페이지네이션 이전/다음 버튼 ---
        #region 6. 페이지네이션 이전/다음 버튼

        EditorGUILayout.BeginHorizontal();
        GUI.enabled = (currentPage > 0); // 첫 페이지에서는 Prev 비활성화
        if (GUILayout.Button("Prev"))
        {
            currentPage--; // 이전 페이지
            editStates.Clear(); // 페이지 이동 시 편집 상태 초기화
            GUI.FocusControl(null);
            Repaint(); // 페이지 이동 후 즉시 UI 갱신
        }
        GUI.enabled = (currentPage < totalPages - 1); // 마지막 페이지에서는 Next 비활성화
        if (GUILayout.Button("Next"))
        {
            currentPage++; // 다음 페이지
            editStates.Clear(); // 페이지 이동 시 편집 상태 초기화
            GUI.FocusControl(null);
            Repaint(); // 페이지 이동 후 즉시 UI 갱신
        }
        GUI.enabled = true; // GUI 활성화 상태 복원
        EditorGUILayout.EndHorizontal();

        #endregion


        // GUI 변경이 있었으면 Repaint 요청 (입력 필드 값 변경 등)
        // 페이지 이동 버튼에서는 명시적으로 Repaint 호출했습니다.
        // 그 외 입력 필드 변경 시 실시간 갱신이 필요하면 Repaint(); 활성화
        // if (GUI.changed) { Repaint(); }
    }


    // --- CSV 폴더 선택 UI를 그리는 헬퍼 메서드 ---
    void DrawFolderPathSelector(string label, ref string folderPath, string editorPrefsKey)
    {
        EditorGUILayout.BeginHorizontal();
        EditorGUILayout.LabelField($"{label}", GUILayout.Width(120));
        folderPath = EditorGUILayout.TextField(folderPath);
        if (GUILayout.Button("Select", GUILayout.Width(60)))
        {
            string path = EditorUtility.OpenFolderPanel($"{label} 선택", folderPath, "");
            if (!string.IsNullOrEmpty(path))
            {
                folderPath = path;
                EditorPrefs.SetString(editorPrefsKey, folderPath); // EditorPrefs에 저장
                GUI.FocusControl(null); // 텍스트 필드 포커스 해제
            }
        }
        EditorGUILayout.Space(10);
        EditorGUILayout.EndHorizontal();
    }


    // --- ID로 몬스터를 검색하고 해당 페이지로 이동하는 메서드 ---
    void SearchEnemyById(string idInput) // 메서드 이름 변경 (Enemy)
    {
        if (string.IsNullOrEmpty(idInput))
        {
            Debug.Log("[DBEditor_EnemyEditor] 검색 ID가 비어 있습니다."); 
            EditorUtility.DisplayDialog("검색", "검색할 ID를 입력해주세요.", "확인");
            return;
        }

        // 입력 문자열을 정수 ID로 파싱
        if (!int.TryParse(idInput, out int searchId))
        {
            Debug.LogWarning($"[DBEditor_EnemyEditor] 유효하지 않은 검색 ID 형식: {idInput}."); 
            EditorUtility.DisplayDialog("검색 실패", "유효한 정수 ID를 입력해주세요.", "확인");
            return;
        }

        // targetSO.enemyList에서 해당 ID를 가진 몬스터의 인덱스 검색 (첫 번째 일치 항목)
        int foundIndex = targetSO.enemyList.FindIndex(enemy => enemy.ID == searchId); 

        if (foundIndex != -1) // 몬스터를 찾았을 경우
        {
            Debug.Log($"[DBEditor_EnemyEditor] 몬스터 찾음: ID {searchId}, Index {foundIndex}"); 

            // 해당 몬스터가 있는 페이지 계산
            int targetPage = foundIndex / itemsPerPage;

            // 현재 페이지 이동
            currentPage = targetPage;

            // 페이지 이동 시 editStates를 초기화 (다른 아이템 편집 상태 해제)
            editStates.Clear();

            // 찾은 몬스터를 편집 모드로 전환
            editStates[foundIndex] = true;

            GUI.FocusControl(null); // UI 포커스 해제

            // 페이지 이동 및 편집 모드 적용을 위해 UI 갱신 요청
            Repaint();

        }
        else // 몬스터를 찾지 못했을 경우
        {
            Debug.Log($"[DBEditor_EnemyEditor] ID '{searchId}' 에 해당하는 몬스터를 찾을 수 없습니다."); 
            EditorUtility.DisplayDialog("검색 결과", $"ID '{searchId}' 에 해당하는 몬스터를 찾을 수 없습니다.", "확인"); 
            // 찾지 못했을 경우 현재 페이지나 editStates 변경하지 않음
        }

        // Repaint는 찾았을 경우 로직 내부에서 이미 호출했습니다.
        // 찾지 못했을 경우 UI 변경 없으므로 Repaint 불필요.
    }


    /// <summary>
    /// CSV 파일에서 데이터를 불러와 SO의 enemyList를 갱신합니다.
    /// </summary>
    void LoadFromCSV()
    {
        if (!targetSO)
        {
            Debug.LogError("[DBEditor_EnemyEditor] 로드 실패: 데이터 SO가 할당되지 않았습니다."); 
            EditorUtility.DisplayDialog("로드 실패", "데이터 SO가 할당되지 않았습니다.", "확인");
            return;
        }
        if (string.IsNullOrEmpty(loadFolderPath) || !Directory.Exists(loadFolderPath)) // 로드 폴더 사용
        {
            Debug.LogError("[DBEditor_EnemyEditor] 로드 실패: CSV 로드 폴더가 지정되지 않았거나 존재하지 않습니다."); 
            EditorUtility.DisplayDialog("로드 실패", "CSV 파일을 로드할 폴더를 먼저 지정해주세요.", "확인");
            return;
        }

        // 파일 선택 다이얼로그 열기
        string path = EditorUtility.OpenFilePanel("몬스터 CSV 파일 선택", loadFolderPath, "csv"); // 로드 폴더 사용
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
            List<Dictionary<string, string>> rawCsvData = LoadCSVGeneric.LoadDataTask(path, Path.GetFileName(path));

            if (rawCsvData == null || rawCsvData.Count == 0) // LoadCSVGeneric 내에서 오류 발생 또는 파일 내용이 비어있음
            {
                Debug.LogError($"[DBEditor_EnemyEditor] 로드 실패: Raw 데이터 로드 중 오류 발생 또는 파일 내용 비어있음 - {path}"); 
                EditorUtility.DisplayDialog("로드 실패", "Raw 데이터 로드 중 오류가 발생했거나 파일 내용이 비어있습니다.", "확인"); 
                // 로드 실패 시 현재 SO 데이터 유지하거나 초기화 (설계에 따라)
                // targetSO.enemyList.Clear(); // 로드 실패 시 SO 리스트 비우기
                // EditorUtility.SetDirty(targetSO);
                // UI 상태 초기화
                editStates.Clear();
                currentPage = 0;
                // Repaint(); // 상태 변경 시 UI 갱신
                return;
            }

            // CsvDataMapper를 사용하여 Dictionary 리스트를 EnemyData 클래스 리스트로 변환 (ID 중복 체크 포함)
            List<EnemyData> loadedEnemyList = CsvDataMapper.MapDictListToEnemyDataList(rawCsvData); 

            // 변환된 EnemyData 클래스 리스트로 SO의 enemyList를 교체
            targetSO.enemyList = loadedEnemyList; // characterList 대신 enemyList 사용

            // SO 에셋 변경됨 표시 및 저장 가능하게 함
            EditorUtility.SetDirty(targetSO);

            // UI 상태 초기화
            editStates.Clear(); // 모든 편집 상태 초기화
            currentPage = 0; // 첫 페이지로 이동
            searchIdInput = ""; // 검색 입력 필드 초기화 (검색 결과도 사라짐)

            Debug.Log($"[DBEditor_EnemyEditor] CSV 로드 완료: {path}, 총 {loadedEnemyList.Count}개 몬스터 로드됨."); 
            EditorUtility.DisplayDialog("로드 완료", $"{loadedEnemyList.Count}개 몬스터를 성공적으로 로드했습니다.", "확인"); 

            Repaint(); // 로드 후 UI 갱신

        }
        catch (Exception ex) // CsvHelper 관련 예외 외 예상치 못한 모든 오류 처리
        {
            Debug.LogError($"[DBEditor_EnemyEditor] CSV 로드 중 알 수 없는 오류 발생 (CsvHelper 내부 오류 제외): {path}\n{ex.Message}"); 
            EditorUtility.DisplayDialog("로드 실패", $"CSV 로드 중 예상치 못한 오류 발생: {ex.Message}", "확인"); 
        }
    }

    /// <summary>
    /// SO의 enemyList 데이터를 CSV 파일로 내보냅니다.
    /// </summary>
    void ExportToCSV()
    {
        if (!targetSO)
        {
            Debug.LogError("[DBEditor_EnemyEditor] 내보내기 실패: 데이터 SO가 할당되지 않았습니다."); 
            EditorUtility.DisplayDialog("내보내기 실패", "데이터 SO가 할당되지 않았습니다.", "확인");
            return;
        }
        if (string.IsNullOrEmpty(saveFolderPath) || !Directory.Exists(saveFolderPath)) // 저장 폴더 사용
        {
            Debug.LogError("[DBEditor_EnemyEditor] 내보내기 실패: CSV 저장 폴더가 지정되지 않았거나 존재하지 않습니다."); 
            EditorUtility.DisplayDialog("내보내기 실패", "CSV 파일을 저장할 폴더를 먼저 지정해주세요.", "확인"); 
            return;
        }
        if (targetSO.enemyList == null) 
        {
            Debug.LogWarning("[DBEditor_EnemyEditor] 내보내기 스킵: 몬스터 리스트(enemyList)가 null입니다."); 
            EditorUtility.DisplayDialog("내보내기 스킵", "몬스터 리스트가 null입니다.", "확인"); 
            return;
        }
        if (targetSO.enemyList.Count == 0) 
        {
            Debug.LogWarning("[DBEditor_EnemyEditor] 내보내기 스킵: 몬스터 리스트가 비어 있습니다."); 
            EditorUtility.DisplayDialog("내보내기 스킵", "몬스터 리스트에 데이터가 없습니다.", "확인"); 
            return;
        }


        string baseFileName = "Enemy";
        string saveFilePath = Path.Combine(saveFolderPath, baseFileName + ".csv"); // 저장할 최종 파일 경로 (저장 폴더 사용)

        // --- 덮어쓰기 전 원본 파일 백업 (선택 사항) ---
        #region Backup Original CSV (Optional)

        // 내보내기 폴더 유효성 확인
        if (!string.IsNullOrEmpty(exportFolderPath) && Directory.Exists(exportFolderPath)) // 내보내기 폴더 사용
        {
            string exportFileName = $"{baseFileName}_{DateTime.Now:yyyyMMdd_HHmmss}.csv"; // 타임스탬프 포함 파일 이름
            string exportFilePath = Path.Combine(exportFolderPath, exportFileName); // 백업 파일 경로 (내보내기 폴더 사용)

            if (File.Exists(saveFilePath)) // 저장할 원본 파일이 존재하는 경우에만 백업 시도 (저장 폴더 사용)
            {
                try
                {
                    File.Copy(saveFilePath, exportFilePath, true); // 원본 파일을 백업 경로로 복사 (덮어쓰기 허용)
                    Debug.Log($"[DBEditor_EnemyEditor] 원본 CSV 파일 백업 완료: {saveFilePath} -> {exportFilePath}"); 
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[DBEditor_EnemyEditor] 원본 CSV 파일 백업 실패: {saveFilePath} -> {exportFilePath}\n{ex.Message}"); 
                    EditorUtility.DisplayDialog("백업 실패", $"원본 CSV 파일 백업 중 오류 발생: {ex.Message}", "확인"); 
                }
            }
            else
            {
                Debug.Log($"[DBEditor_EnemyEditor] 저장할 원본 CSV 파일이 존재하지 않아 백업을 건너뜁니다: {saveFilePath}"); 
            }
        }
        else
        {
            Debug.LogWarning("[DBEditor_EnemyEditor] 내보내기 (백업) 폴더가 지정되지 않았거나 존재하지 않아 원본 파일 백업을 건너뜁니다."); 
        }

        #endregion


        // --- SO의 enemyList 데이터를 CSV 파일로 저장 ---
        #region Save SO Data to CSV

        try
        {
            // CsvDataMapper를 사용하여 EnemyData 리스트를 Dictionary 리스트로 변환
            List<Dictionary<string, string>> rawCsvData = CsvDataMapper.MapEnemyDataListToDictList(targetSO.enemyList); 

            // StreamWriter와 CsvWriter를 사용하여 파일에 데이터를 작성
            using (var writer = new StreamWriter(saveFilePath)) // 저장할 최종 파일 경로 사용
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                // 헤더 로우 작성 (CsvDataMapper에 정의된 헤더 순서 사용)
                if (CsvDataMapper.EnemyDataHeaders != null && CsvDataMapper.EnemyDataHeaders.Length > 0)
                {
                    foreach (var header in CsvDataMapper.EnemyDataHeaders)
                    {
                        csv.WriteField(header);
                    }
                    csv.NextRecord(); // 다음 줄로 이동
                }
                else
                {
                    Debug.LogWarning("[DBEditor_EnemyEditor] EnemyDataHeaders가 정의되지 않았거나 비어 있습니다. 헤더 없이 저장합니다."); 
                }


                // 데이터 로우 작성
                foreach (var row in rawCsvData) // Dictionary 리스트 순회
                {
                    // 헤더 순서대로 필드 작성 (Dictionary에 해당 키가 없으면 빈 문자열 저장)
                    if (CsvDataMapper.EnemyDataHeaders != null && CsvDataMapper.EnemyDataHeaders.Length > 0) // EnemyDataHeaders 사용
                    {
                        foreach (var header in CsvDataMapper.EnemyDataHeaders) // EnemyDataHeaders 사용
                        {
                            row.TryGetValue(header, out string value); // value는 null 또는 실제 값
                            csv.WriteField(value ?? ""); // CsvHelper가 자동으로 따옴표와 이스케이프 처리
                        }
                    }
                    else // 헤더가 없다면 Dictionary의 모든 키-값 순서대로 저장 (순서 보장 안됨)
                    {
                        foreach (var pair in row)
                        {
                            csv.WriteField(pair.Value ?? "");
                        }
                    }
                    csv.NextRecord(); // 다음 줄로 이동
                }
            }

            // Unity 프로젝트 뷰 갱신
            AssetDatabase.Refresh();

            Debug.Log($"[DBEditor_EnemyEditor] CSV 저장 완료: {saveFilePath}, 총 {targetSO.enemyList.Count}개 몬스터 저장됨."); 
            EditorUtility.DisplayDialog("저장 완료", $"{targetSO.enemyList.Count}개 몬스터를 {saveFilePath}에 성공적으로 저장했습니다.", "확인"); 

        }
        catch (Exception ex) // 파일 쓰기 오류 등 예상치 못한 모든 오류 처리
        {
            Debug.LogError($"[DBEditor_EnemyEditor] CSV 저장 중 오류 발생: {saveFilePath}\n{ex.Message}"); 
            EditorUtility.DisplayDialog("저장 실패", $"CSV 파일 저장 중 예상치 못한 오류 발생: {ex.Message}", "확인"); 
        }

        #endregion
    }
}