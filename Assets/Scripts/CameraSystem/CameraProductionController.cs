using System;
using System.Collections.Generic;
using UnityEngine;

public class CameraProductionController : MonoSingleton<CameraProductionController>
{
    public float moveSpeed = 2f;
    public float rotateSpeed = 5f;

    public Transform defaultPosition;
    public List<Transform> GameStartPathList = new List<Transform>();
    public List<Transform> SettingPathList = new List<Transform>();

    private List<Transform> currentPathList = new List<Transform>();
    private Transform currentTarget;
    private bool isMoving = false;

    public event Action OnPathFinished;

    public void Reset()
    {
        transform.position = defaultPosition.position;
        transform.rotation = defaultPosition.rotation;

        currentPathList.Clear();
        currentTarget = null;
        isMoving = false;
    }

    public void PlayGameStartPath()
    {
        if (GameStartPathList.Count == 0)
        {
            EndPathImmediately();
            return;
        }

        currentPathList = new List<Transform>(GameStartPathList);
        MoveToNextPoint();
    }

    public void PlaySettingPath()
    {
        if (SettingPathList.Count == 0)
        {
            EndPathImmediately();
            return;
        }

        currentPathList = new List<Transform>(SettingPathList);
        MoveToNextPoint();
    }

    private void EndPathImmediately()
    {
        Debug.Log("EndPathImmediately: 이동 종료 처리");

        // currentTarget이 있으면 정확히 맞춰주고
        if (currentTarget != null)
        {
            transform.position = currentTarget.position;
            transform.rotation = currentTarget.rotation;
        }

        // currentTarget이 없으면 현재 위치 유지
        currentTarget = null;
        currentPathList.Clear();
        isMoving = false; // 확실히 이동 중지

        OnPathFinished?.Invoke();
        OnPathFinished = null;
    }


    public void PlayPath(List<Transform> pathList)
    {
        if (pathList == null || pathList.Count == 0)
        {
            EndPathImmediately();
            return;
        }

        currentPathList = new List<Transform>(pathList);
        MoveToNextPoint();
    }


    private void MoveToNextPoint()
    {
        if (currentPathList.Count == 0)
        {
            EndPathImmediately();
            return;
        }

        currentTarget = currentPathList[0];
        currentPathList.RemoveAt(0);
        isMoving = true;
    }

    private void Update()
    {
        if (!isMoving || currentTarget == null) return;

        transform.position = Vector3.Lerp(transform.position, currentTarget.position, Time.deltaTime * moveSpeed);
        transform.rotation = Quaternion.Slerp(transform.rotation, currentTarget.rotation, Time.deltaTime * rotateSpeed);

        if (HasReachedTarget())
        {
            transform.position = currentTarget.position;
            transform.rotation = currentTarget.rotation;

            MoveToNextPoint();
        }
    }

    private bool HasReachedTarget()
    {
        return Vector3.Distance(transform.position, currentTarget.position) < 0.05f &&
               Quaternion.Angle(transform.rotation, currentTarget.rotation) < 5f;
    }
}
