
using UnityEngine;

[DefaultExecutionOrder(10000)]
public class VRHandFollowCamera : MonoBehaviour
{
    public Transform vrCamera;
    public Transform leftHand;
    public Transform rightHand;

    public Vector3 leftOffset = new Vector3(-0.3f, -0.25f, 0.5f);
    public Vector3 rightOffset = new Vector3(0.3f, -0.25f, 0.5f);

    void LateUpdate()
    {
        if (vrCamera == null || leftHand == null || rightHand == null)
            return;

        // Posisi tangan mengikuti arah, posisi,
        // rotasi, dan ketinggian kamera.
        leftHand.SetPositionAndRotation(
            vrCamera.TransformPoint(leftOffset),
            vrCamera.rotation
        );

        rightHand.SetPositionAndRotation(
            vrCamera.TransformPoint(rightOffset),
            vrCamera.rotation
        );
    }
}
