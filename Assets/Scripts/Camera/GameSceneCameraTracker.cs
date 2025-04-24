using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class GameSceneCameraTracker : MonoBehaviour
{
    [Header("Path Settings")]
    public List<Transform> pivots = new List<Transform>();
    public float moveSpeed = 3f;
    public float rotateSpeed = 2f;
    public bool playOnStart = true;

    private int currentIndex = 0;
    private bool isPlaying = false;

    void Start()
    {
        if (playOnStart)
        {
            StartFollowingPath();
        }
    }

    public void StartFollowingPath()
    {
        if (pivots.Count == 0) return;
        currentIndex = 0;
        isPlaying = true;
        StartCoroutine(FollowPath());
    }

    private IEnumerator FollowPath()
    {
        while (currentIndex < pivots.Count)
        {
            Transform target = pivots[currentIndex];

            while (Vector3.Distance(transform.position, target.position) > 0.05f ||
                   Quaternion.Angle(transform.rotation, target.rotation) > 1f)
            {
                transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);
                transform.rotation = Quaternion.Slerp(transform.rotation, target.rotation, rotateSpeed * Time.deltaTime);
                yield return null;
            }

            currentIndex++;
            yield return null;
        }

        isPlaying = false;
        OnPathComplete();
    }

    private void OnPathComplete()
    {
        Debug.Log("Cinematic camera path completed.");
        // 이후 이벤트 실행 가능
    }
}
