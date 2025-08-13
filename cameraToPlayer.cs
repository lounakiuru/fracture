using UnityEngine;

public class cameraToPlayer : MonoBehaviour
{
    [SerializeField] private Transform selfTransform;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float cameraMinX;
    [SerializeField] private float cameraMaxX;
    [SerializeField] private float YMaxDifference;

    // Update is called once per frame
    void Update()
    {
        float newX = 0;
        float newY = playerTransform.position.y;
        if (playerTransform.position.x < cameraMaxX && playerTransform.position.x > cameraMinX)
        {
            newX = playerTransform.position.x;
        }
        else if (playerTransform.position.x >= cameraMaxX)
        {
            newX = cameraMaxX;
        }
        else if (playerTransform.position.x <= cameraMinX)
        {
            newX = cameraMinX;

        }

        if(playerTransform.position.y < selfTransform.position.y + YMaxDifference && playerTransform.position.y > selfTransform.position.y - YMaxDifference)
        {
            newY = selfTransform.position.y;
        }
        else if (playerTransform.position.y >= selfTransform.position.y + YMaxDifference)
        {
            newY = playerTransform.position.y - YMaxDifference;
        }
        else if (playerTransform.position.y <= selfTransform.position.y - YMaxDifference)
        {
            newY = playerTransform.position.y + YMaxDifference;
        }

        selfTransform.SetPositionAndRotation(new Vector3(newX, newY, -10), new Quaternion(0, 0, 0, 0));
    }
}
