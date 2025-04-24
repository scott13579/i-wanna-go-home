using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using System.IO;
using CsvHelper; // CsvHelper 라이브러리 사용
using System.Globalization; // CultureInfo 사용
using System.Linq; // LINQ 사용 (GetRecords<dynamic>().ToList() 등)
using System.Dynamic; // dynamic 타입 사용 시 필요 (GetRecords<dynamic>)
using System; // Exception 등 사용

// 에디터가 ItemDataSO 타입의 ScriptableObject를 편집하도록 지정
[CustomEditor(typeof(ItemDataSO))]
public class DBEditor_ItemEditor : Editor
{
    // ===========================================================================================
    // TODO: 새로운 CSV 헤더(컬럼) 추가/변경 시: Ctrl + F 키를 눌러 [Add Header] 입력 후 찾아서 변경 
    // ===========================================================================================
    
    // 현재 편집 대상인 ItemDataSO 에셋에 대한 참조
    ItemDataSO targetSO;

    // 에디터 UI 상태 관리를 위한 변수
    // 인덱스 기반 editStates는 리스트 변경(삭제) 시 인덱스 오류 가능성 있음.
    // 데이터 양이 많고 삭제가 잦다면 Item ID 등 고유 값 기반으로 변경 고려 필요.
    Dictionary<int, bool> editStates = new Dictionary<int, bool>();

    int currentPage = 0; // 현재 페이지
    const int itemsPerPage = 5; // 페이지당 아이템 수

    string exportFolderPath = ""; // CSV 파일 저장/불러오기 경로

    void OnEnable()
    {
        // 에디터가 활성화될 때, 편집 대상 SO 에셋을 가져옵니다.
        targetSO = target as ItemDataSO;

        // 저장된 CSV 폴더 경로를 불러옵니다.
        exportFolderPath = EditorPrefs.GetString("DBEditor_Item_ExportPath", "");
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
            string path = EditorUtility.OpenFolderPanel("CSV 저장/로드 경로 선택", exportFolderPath, "");
            if (!string.IsNullOrEmpty(path))
            {
                exportFolderPath = path;
                EditorPrefs.SetString("DBEditor_Item_ExportPath", exportFolderPath); // EditorPrefs에 저장
                GUI.FocusControl(null); // 텍스트 필드 포커스 해제
            }
        }
        EditorGUILayout.Space(10);
        EditorGUILayout.EndHorizontal();

        // CSV Import/Export 버튼
        if (GUILayout.Button("Export to CSV"))
        {
            ExportToCSV();
        }
        if (GUILayout.Button("Load from CSV"))
        {
            LoadFromCSV();
        }

        EditorGUILayout.Space(20); // 가시성 확보를 위한 여백

        #endregion

        // --- 2. 아이템 목록 표시 ---
        #region 아이템 목록 표시

        // 편집 대상 SO나 리스트가 유효한지 확인
        if (targetSO == null || targetSO.itemList == null)
        {
            EditorGUILayout.HelpBox("데이터 SO가 할당되지 않았거나 아이템 리스트(itemList)가 초기화되지 않았습니다.", MessageType.Warning);
            return;
        }

        EditorGUILayout.LabelField("Item DB List", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        #endregion

        // --- 3. 아이템 추가 버튼 ---
        #region 아이템 추가 버튼

        if (GUILayout.Button("+ Add New Item"))
        {
            // 리스트에 새 ItemData 객체 인스턴스 추가
            targetSO.itemList.Add(new ItemData());
            EditorUtility.SetDirty(targetSO); // SO 에셋 변경됨 표시 (저장 필요)
            // 새 아이템 추가 시 보통 마지막 페이지로 이동하거나 첫 페이지에 추가하는 로직 고려 가능
        }
        
        EditorGUILayout.Space(10);

        #endregion
        
        // --- 4. 페이지네이션 정보 및 버튼 ---
        #region 페이지네이션 정보 및 버튼

        int totalItems = targetSO.itemList.Count;
        // 아이템이 0개일 경우 totalPages는 0, currentPage는 0으로 유지
        int totalPages = (totalItems > 0) ? Mathf.CeilToInt(totalItems / (float)itemsPerPage) : 1;
        // 현재 페이지가 유효 범위 내에 있는지 확인 (삭제 등으로 전체 페이지 수 줄었을 경우 대비)
        currentPage = Mathf.Clamp(currentPage, 0, totalPages - 1);
        if (totalItems == 0) currentPage = 0; // 아이템 없으면 0 페이지

        EditorGUILayout.LabelField($"Page {currentPage + 1} / {totalPages} ({totalItems} items total)"); // 현재/전체 페이지 및 총 아이템 수 표시

        // 현재 페이지에 표시할 아이템의 시작 및 끝 인덱스 계산
        int startIdx = currentPage * itemsPerPage;
        int endIdx = Mathf.Min(startIdx + itemsPerPage, totalItems);

        #endregion

        if (totalItems == 0) // 아이템이 하나도 없을 경우 메시지 표시
        {
            EditorGUILayout.HelpBox("아이템이 없습니다. '+ Add New Item' 버튼을 눌러 추가하세요.", MessageType.Info);
        }
        else
        {
            // --- 5. 아이템 목록 루프 (현재 페이지) ---
            #region 아이템 목록 루프
            // 현재 페이지의 아이템들을 순회하며 UI 그리기
            for (int i = startIdx; i < endIdx; i++)
            {
                 // i는 현재 페이지에서의 상대적 인덱스가 아니라, targetSO.itemList에서의 실제 인덱스입니다.
                if (i >= targetSO.itemList.Count) // 삭제 등으로 리스트 크기가 줄었을 경우 안전 장치
                {
                     // 이 경우는 발생하면 안 되지만, 반복문 조건이나 삭제 로직 오류에 대비
                     Debug.LogError("[RefactoringDBEditor_ItemEditor] 페이지네이션/삭제 로직 오류: 유효 범위를 벗어난 인덱스 접근 시도.");
                     continue;
                }

                // 원본 객체에 대한 '참조'를 가져오기
                ItemData currentItem = targetSO.itemList[i];

                // 해당 인덱스에 대한 편집 상태 확인 및 초기화
                if (!editStates.ContainsKey(i))
                {
                     editStates[i] = false;
                }

                EditorGUILayout.BeginVertical("box"); // 각 아이템 주변에 박스 그리기

                // 아이템 헤더 라벨 (인덱스 또는 ID 사용)
                string itemHeaderLabel = (currentItem.ID > 0) ? $"Item ID: {currentItem.ID}" : $"Item (Index {i + 1})";
                EditorGUILayout.LabelField(itemHeaderLabel, EditorStyles.boldLabel);


                if (editStates[i]) // --- 편집 모드 (Editing Mode) ---
                {
                    // TODO: [Add Header] 새로운 ItemData 필드 추가 시 여기에 편집 UI(EditorGUILayout...)를 추가하세요.
                    currentItem.ID = EditorGUILayout.IntField("ID", currentItem.ID);
                    currentItem.Item_Name = EditorGUILayout.TextField("Item_Name", currentItem.Item_Name);
                    currentItem.Item_Info = EditorGUILayout.TextField("Item_Info", currentItem.Item_Info);
                    
                    currentItem.Item_Base_Price = EditorGUILayout.FloatField("Item_Base_Price", currentItem.Item_Base_Price);
                    currentItem.Item_Rarity = EditorGUILayout.IntField("Item_Rarity", currentItem.Item_Rarity);
                    currentItem.Item_Stat = EditorGUILayout.TextField("Item_Stat", currentItem.Item_Stat);
                    currentItem.Item_Effect = EditorGUILayout.TextField("Item_Effect", currentItem.Item_Effect);
                    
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
                    GUI.backgroundColor = Color.green; // 버튼 색상 변경
                    if (GUILayout.Button("Save Changes"))
                    {
                        editStates[i] = false; // 편집 모드 종료
                        EditorUtility.SetDirty(targetSO); // SO 에셋 변경됨 표시 (저장 필요)
                        GUI.FocusControl(null); // UI 포커스 해제 (입력 필드에 커서 깜빡이는 것 방지)
                    }
                    // 삭제 버튼
                    GUI.backgroundColor = Color.red; // 버튼 색상 변경
                    if (GUILayout.Button("Delete"))
                    {
                        // 삭제 확인 대화 상자 표시
                        if (EditorUtility.DisplayDialog("아이템 삭제 확인", $"정말로 아이템 {i + 1} (ID: {currentItem.ID})을 삭제하시겠습니까?", "삭제", "취소"))
                        {
                            targetSO.itemList.RemoveAt(i); // 리스트에서 해당 인덱스 아이템 삭제
                            editStates.Remove(i); // 해당 인덱스의 편집 상태 기록 삭제
                            EditorUtility.SetDirty(targetSO); // SO 에셋 변경됨 표시 (저장 필요)
                            GUI.FocusControl(null);
                            // 삭제 후에는 리스트 크기가 줄고, 이후 아이템들의 인덱스가 변경됩니다.
                            // 현재 GUI 그리기 루프를 중단하고 다음 GUI 이벤트에서 리스트를 다시 로드하도록 합니다.
                            return; // 삭제 후에는 루프를 더 돌 필요 없이 메서드 종료
                        }
                    }
                    GUI.backgroundColor = Color.white; // 버튼 색상 원래대로 복원
                    EditorGUILayout.EndHorizontal();

                }
                else // --- 보기 모드 (Viewing Mode) ---
                {
                    // TODO: [Add Header] 새로운 ItemData 필드 추가 시 여기에 보기 UI(EditorGUILayout.LabelField...)를 추가하세요.
                    EditorGUILayout.LabelField("ID", currentItem.ID.ToString());
                    EditorGUILayout.LabelField("Item_Name", currentItem.Item_Name);
                    EditorGUILayout.LabelField("Item_Info", currentItem.Item_Info);
                    
                    EditorGUILayout.LabelField("Item_Base_Price", currentItem.Item_Base_Price.ToString());
                    EditorGUILayout.LabelField("Item_Rarity", currentItem.Item_Rarity.ToString());
                    EditorGUILayout.LabelField("Item_Stat", currentItem.Item_Stat);
                    EditorGUILayout.LabelField("Item_Effect", currentItem.Item_Effect);
                    // 예시: EditorGUILayout.LabelField("New Field", currentItem.NewField.ToString());

                    EditorGUILayout.Space(5);

                    // 편집 버튼
                    if (GUILayout.Button("Edit"))
                    {
                        editStates[i] = true; // 해당 아이템 편집 모드로 전환
                        GUI.FocusControl(null);
                    }
                }

                EditorGUILayout.EndVertical(); // 박스 끝
                EditorGUILayout.Space(5); // 아이템들 사이에 약간의 여백 추가
            } // for 루프 끝

            #endregion
            
            // --- 6. 페이지네이션 이전/다음 버튼 ---
            #region 페이지네이션 이전/다음 버튼

            EditorGUILayout.BeginHorizontal();
            // 현재 페이지가 0보다 클 경우에만 Prev 버튼 활성화
            GUI.enabled = (currentPage > 0);
            if (GUILayout.Button("Prev"))
            {
                currentPage--; // 이전 페이지로 이동
                editStates.Clear(); // 페이지 이동 시 편집 상태 초기화 (다른 페이지 아이템 편집 상태 유지 필요 없으므로)
                GUI.FocusControl(null);
            }
            // 현재 페이지가 전체 페이지 수 - 1보다 작을 경우에만 Next 버튼 활성화
            GUI.enabled = (currentPage < totalPages - 1);
            if (GUILayout.Button("Next"))
            {
                currentPage++; // 다음 페이지로 이동
                editStates.Clear(); // 페이지 이동 시 편집 상태 초기화
                GUI.FocusControl(null);
            }
            GUI.enabled = true; // GUI 활성화 상태 복원
            EditorGUILayout.EndHorizontal();

            #endregion
        } // totalItems > 0 일 경우 끝

        EditorGUILayout.Space(20); // 인스펙터 하단 여백

        // GUI 변경이 있었으면 인스펙터 갱신 요청
        // (버튼 클릭 등으로 editStates나 currentPage 등 UI 상태가 변경되었을 때 필요)
        if (GUI.changed)
        {
            Repaint();
        }
    }

    /// <summary>
    /// CSV 파일에서 데이터를 불러와 SO의 itemList를 갱신합니다.
    /// </summary>
    void LoadFromCSV()
    {
        if (targetSO == null)
        {
            Debug.LogError("[DBEditor_ItemEditor] 로드 실패: 데이터 SO가 할당되지 않았습니다.");
            EditorUtility.DisplayDialog("로드 실패", "데이터 SO가 할당되지 않았습니다.", "확인");
            return;
        }

        // 파일 선택 다이얼로그 열기
        string path = EditorUtility.OpenFilePanel("아이템 CSV 파일 선택", exportFolderPath, "csv");
        if (string.IsNullOrEmpty(path))
        {
            // 사용자가 취소했을 경우
            Debug.Log("[DBEditor_ItemEditor] CSV 로드 취소됨.");
            return;
        }

        if (!File.Exists(path))
        {
            Debug.LogError($"[DBEditor_ItemEditor] 로드 실패: 파일 없음 - {path}");
            EditorUtility.DisplayDialog("로드 실패", "선택한 파일을 찾을 수 없습니다.", "확인");
            return;
        }

        try
        {
            // CsvHelper를 사용하여 CSV 파일 읽기
            using (var reader = new StreamReader(path))
            using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
            {
                // CsvHelper 설정 (필요에 따라 수정)
                // csv.Configuration.Delimiter = ",";
                // csv.Configuration.HasHeaderRecord = true; // 헤더가 있는지 여부 (기본값 true)
                // csv.Configuration.IgnoreQuotes = false; // 따옴표 무시 여부 (기본값 false)

                // CSV 파일의 헤더를 읽습니다. (다음 Read() 호출 전에 필수)
                // GetRecords<dynamic>() 사용 시 내부적으로 헤더 읽기를 처리할 수 있습니다.
                // 명시적으로 읽으려면: csv.Read(); csv.ReadHeader();

                // CSV의 모든 레코드를 List<dynamic> 형태로 읽어옵니다.
                // dynamic은 헤더 이름을 키로 값에 접근하기 편리합니다.
                 List<dynamic> records;
                 try
                 {
                      records = csv.GetRecords<dynamic>().ToList();
                 }
                 catch (CsvHelper.MissingFieldException mfEx)
                 {
                      Debug.LogError($"[DBEditor_ItemEditor] CSV 로드 중 필수 필드 누락 오류: {path}\n{mfEx.Message}");
                      EditorUtility.DisplayDialog("로드 실패", $"CSV 파일 읽기 오류: 필수 컬럼이 누락되었습니다. ({mfEx.Message})", "확인");
                      return;
                 }
                 catch (HeaderValidationException hvEx)
                 {
                      Debug.LogError($"[DBEditor_ItemEditor] CSV 로드 중 헤더 검증 오류: {path}\n{hvEx.Message}");
                      EditorUtility.DisplayDialog("로드 실패", $"CSV 파일 헤더 검증 오류: 예상치 못한 헤더가 있거나 필수 헤더가 누락되었습니다. ({hvEx.Message})", "확인");
                      return;
                 }
                 catch (Exception csvEx)
                 {
                      Debug.LogError($"[DBEditor_ItemEditor] CSV 읽기 중 일반 오류: {path}\n{csvEx.Message}");
                       EditorUtility.DisplayDialog("로드 실패", $"CSV 파일 읽기 중 알 수 없는 오류 발생: {csvEx.Message}", "확인");
                      return;
                 }


                // dynamic 리스트를 CsvDataMapper가 예상하는 List<Dictionary<string, string>> 형태로 변환합니다.
                List<Dictionary<string, string>> rawCsvData = new List<Dictionary<string, string>>();
                // dynamic 객체는 IDictionary<string, object>로 형변환하여 키-값 접근 가능
                foreach (var record in records)
                {
                    var dict = new Dictionary<string, string>();
                    // 각 속성(컬럼) 순회
                    var properties = (IDictionary<string, object>)record;
                    foreach (var prop in properties)
                    {
                        // 키(헤더 이름)와 값(셀 내용)을 Dictionary에 추가
                        // 값은 ToString()으로 변환하고 null 체크
                        dict[prop.Key] = prop.Value?.ToString() ?? "";
                    }
                    rawCsvData.Add(dict);
                }


                // CsvDataMapper를 사용하여 Dictionary 리스트를 ItemData 클래스 리스트로 변환합니다.
                List<ItemData> loadedItemList = CsvDataMapper.MapDictListToItemDataList(rawCsvData);

                // 변환된 ItemData 클래스 리스트로 SO의 itemList를 교체합니다.
                targetSO.itemList = loadedItemList;

                // SO 에셋이 변경되었음을 표시하여 Unity가 저장할 수 있도록 합니다.
                EditorUtility.SetDirty(targetSO);

                // 리스트 내용이 완전히 바뀌었으므로 편집 상태와 페이지를 초기화합니다.
                editStates.Clear();
                currentPage = 0; // 첫 페이지로 이동

                Debug.Log($"[DBEditor_ItemEditor] CSV 로드 완료: {path}, 총 {loadedItemList.Count}개 아이템 로드됨.");
                EditorUtility.DisplayDialog("로드 완료", $"{loadedItemList.Count}개 아이템을 성공적으로 로드했습니다.", "확인");
            }
        }
        catch (FileNotFoundException)
        {
             // 위에서 File.Exists 체크했지만, 다른 이유로 파일 접근 실패할 수도 있으니 포함
             Debug.LogError($"[DBEditor_ItemEditor] 로드 실패: 파일을 찾을 수 없거나 접근 권한 없음 - {path}");
             EditorUtility.DisplayDialog("로드 실패", "파일을 찾을 수 없거나 접근 권한이 없습니다.", "확인");
        }
        catch (Exception ex)
        {
            // 그 외 예상치 못한 모든 오류 처리
            Debug.LogError($"[DBEditor_ItemEditor] CSV 로드 중 알 수 없는 오류 발생: {path}\n{ex.Message}");
            EditorUtility.DisplayDialog("로드 실패", $"CSV 파일 로드 중 예상치 못한 오류 발생: {ex.Message}", "확인");
        }
    }

    /// <summary>
    /// SO의 itemList 데이터를 CSV 파일로 내보냅니다.
    /// </summary>
    void ExportToCSV()
    {
        if (targetSO == null)
        {
            Debug.LogError("[DBEditor_ItemEditor] 내보내기 실패: 데이터 SO가 할당되지 않았습니다.");
            EditorUtility.DisplayDialog("내보내기 실패", "데이터 SO가 할당되지 않았습니다.", "확인");
            return;
        }

        if (string.IsNullOrEmpty(exportFolderPath))
        {
            Debug.LogError("[DBEditor_ItemEditor] 내보내기 실패: CSV 저장 폴더가 지정되지 않았습니다.");
            EditorUtility.DisplayDialog("내보내기 실패", "CSV 파일을 저장할 폴더를 먼저 지정해주세요.", "확인");
            return;
        }

        // DVC 관리 대상이 될 기본 파일 이름 ([데이터종류].csv)
        string baseFileName = "Item"; // ItemDataSO에 대한 에디터이므로 "Item" 사용
        string filePath = Path.Combine(exportFolderPath, baseFileName + ".csv");

        // TODO: Google Sheets 등 외부 공유용 파일로 내보낼 경우, 파일 이름에 날짜/버전 등 구분자를 추가하는 로직 구현
        // string externalFileName = $"{baseFileName}_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv";
        // string externalFilePath = Path.Combine(exportFolderPath, externalFileName);
        // 현재는 DVC 관리 대상 파일명으로 바로 저장합니다.

        try
        {
            List<Dictionary<string, string>> rawCsvData = CsvDataMapper.MapItemDataListToDictList(targetSO.itemList);

            // CSV 파일에 작성할 헤더 순서를 정의합니다. (CsvDataMapper Export 메서드에서 사용된 Dictionary 키와 일치해야 함)
            // ItemData 클래스의 속성 이름과 일치해야 합니다.
            // TODO: [Add Header] 새로운 ItemData 필드(헤더)가 추가되면 여기에 헤더 이름을 추가하세요.
            string[] headers = { "ID", "Item_Name", "Item_Info",
                "Item_Base_Price", 
                "Item_Rarity", 
                "Item_Stat", 
                "Item_Effect" }; // <-- 새로운 헤더 이름을 여기에 추가

            // StreamWriter와 CsvWriter를 사용하여 파일에 데이터를 작성합니다.
            using (var writer = new StreamWriter(filePath))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture)) // CsvHelper에 CultureInfo 전달
            {
                // CsvHelper 설정 (필요에 따라 수정)
                // csv.Configuration.Delimiter = ",";
                // csv.Configuration.ShouldQuote = (field) => field.Contains(",") || field.Contains("\"") || field.Contains("\n"); // 따옴표 처리 커스터마이징

                // 헤더 로우 작성
                foreach (var header in headers)
                {
                    csv.WriteField(header); // CsvHelper는 필드 내용을 보고 필요하면 자동으로 따옴표 처리합니다.
                }
                csv.NextRecord(); // 다음 줄로 이동

                // 데이터 로우 작성
                foreach (var row in rawCsvData) // Dictionary 리스트 순회
                {
                    foreach (var header in headers) // 정의된 헤더 순서대로 필드 작성
                    {
                        // Dictionary에서 헤더 이름으로 값을 가져옵니다.
                        if (row.TryGetValue(header, out string value))
                        {
                             csv.WriteField(value); // CsvHelper가 자동으로 따옴표와 이스케이프 처리를 해줍니다.
                        }
                        else
                        {
                             // MapItemDataListToDictList에서 모든 헤더에 대해 키를 생성하므로 이 경우는 발생 안 함.
                             // 하지만 Dictionary 생성 로직에 따라 키가 없을 수도 있다면 대비 필요.
                             Debug.LogWarning($"[DBEditor_ItemEditor] Export: Dictionary에 헤더 '{header}' 키가 없습니다. Context: Item ID {row.GetValueOrDefault("ID", "Unknown")}.");
                             csv.WriteField(""); // 값이 없으면 빈 필드 작성
                        }
                    }
                    csv.NextRecord(); // 다음 줄로 이동
                }
            }

            // Unity 프로젝트 뷰를 갱신하여 새로 생성되거나 수정된 CSV 파일을 표시합니다.
            AssetDatabase.Refresh();

            Debug.Log($"[DBEditor_ItemEditor] CSV 내보내기 완료: {filePath}, 총 {targetSO.itemList.Count}개 아이템 저장됨.");
            EditorUtility.DisplayDialog("내보내기 완료", $"{targetSO.itemList.Count}개 아이템을 {filePath}에 성공적으로 저장했습니다.", "확인");

        }
        catch (Exception ex)
        {
            // 파일 쓰기 오류 등 예상치 못한 모든 오류 처리
            Debug.LogError($"[DBEditor_ItemEditor] CSV 내보내기 중 오류 발생: {filePath}\n{ex.Message}");
            EditorUtility.DisplayDialog("내보내기 실패", $"CSV 파일 내보내기 중 예상치 못한 오류 발생: {ex.Message}", "확인");
        }
    }
}