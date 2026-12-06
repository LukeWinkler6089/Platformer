using UnityEngine;

public class CameraFollow : MonoBehaviour

{
    public Transform target;
    public float followSpeed = 2f;
    public float yOffset = -4;

    // Update is called once per frame
    void Update()
    {
        Vector3 newPos = new Vector3(target.position.x, target.position.y, -10f);
        transform.position = Vector3.Slerp(transform.position, newPos, followSpeed * Time.deltaTime);
        transform.position = new Vector3(transform.position.x, Mathf.Clamp(transform.position.y, -0.9f, 100000f), -10f);
    }
}
