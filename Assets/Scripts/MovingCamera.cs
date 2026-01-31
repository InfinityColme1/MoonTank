using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditorInternal.VersionControl.ListControl;

public class MovingCamera : MonoBehaviour
{

    [SerializeField] private float verticalTravelDistance = 8f;
    [SerializeField] private float horizontalTravelDistance = 14f;
    [SerializeField] private float movingTime = 5f;

    public void MoveNextPosition(Vector2 dir) 
    {
        float travelDistance;
        if (dir == Vector2.right || dir == Vector2.left)
            travelDistance = horizontalTravelDistance;
        else travelDistance = verticalTravelDistance;

            StartCoroutine(MoveCamera(dir, travelDistance));
    }

    private IEnumerator MoveCamera(Vector2 dir, float travelDistance) 
    {
        Vector3 startPos = transform.position;
        Vector3 endPos = transform.position + new Vector3(dir.x, dir.y, 0)*travelDistance;
        float elapsed = 0.0f;
        while (elapsed < movingTime)
        {
            transform.position = Vector3.Lerp(startPos, endPos, elapsed / movingTime);
            elapsed += Time.deltaTime;
            yield return null;
        }
    }
}
