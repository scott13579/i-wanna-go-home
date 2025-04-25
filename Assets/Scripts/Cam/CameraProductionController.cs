using System.Collections.Generic;
using UnityEngine;

public class CameraProductionController : MonoBehaviour {
    public float moveSpeed = 2f;
    public float rotateSpeed = 5f;

    public Transform defaultPosition;
    public List<Transform> GameStartPathList = new List<Transform>();
    public List<Transform> SettingPathList = new List<Transform>();

    private List<Transform> currentPathList = new List<Transform>();
    private Transform currentTarget;
    private bool isMoving = false;


    public void Reset() {
        transform.position = defaultPosition.position;
        transform.rotation = defaultPosition.rotation;

        currentPathList.Clear();
        currentTarget = null;
        isMoving = false;
    }

    public void PlayGameStartPath() {
        if (GameStartPathList.Count == 0) return;

        currentPathList = new List<Transform>(GameStartPathList); // 리스트 복사
        MoveToNextPoint();
    }

    public void PlaySettingPath() {
        if (SettingPathList.Count == 0) return;

        currentPathList = new List<Transform>(SettingPathList); // 리스트 복사
        MoveToNextPoint();
    }

    private void MoveToNextPoint() {
        if (currentPathList.Count == 0) {
            isMoving = false;
            return;
        }

        currentTarget = currentPathList[0]; // 첫 번째 타겟을 선택
        currentPathList.RemoveAt(0); // 첫 번째 타겟 제거
        isMoving = true;
    }

    void Update() {
        if (!isMoving || currentTarget == null) return;

        transform.position = Vector3.Lerp(transform.position, currentTarget.position, Time.deltaTime * moveSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, currentTarget.rotation, Time.deltaTime * rotateSpeed);

        // 마지막 위치에 도달했을 때 멈추기
        if (Vector3.Distance(transform.position, currentTarget.position) < 0.01f &&
            Quaternion.Angle(transform.rotation, currentTarget.rotation) < 1f) {
            transform.position = currentTarget.position;
            transform.rotation = currentTarget.rotation;
            MoveToNextPoint();

            // 리스트가 비었을 때 완전히 멈추기
            if (currentPathList.Count == 0) {
                isMoving = false;
            }
        }
    }
}
