using UnityEngine;

/// <summary>Simple prototype follow camera. Tune offsets in the Inspector.</summary>
public class JavanrudFollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 5.5f, -9f);
    public float followSharpness = 5f;
    public float lookHeight = 1.2f;

    private void LateUpdate()
    {
        if (target == null) return;
        Vector3 desired = target.TransformPoint(offset);
        transform.position = Vector3.Lerp(transform.position, desired,
            1f - Mathf.Exp(-followSharpness * Time.deltaTime));
        Vector3 lookPoint = target.position + Vector3.up * lookHeight;
        transform.rotation = Quaternion.Slerp(transform.rotation,
            Quaternion.LookRotation(lookPoint - transform.position),
            1f - Mathf.Exp(-followSharpness * Time.deltaTime));
    }
}
