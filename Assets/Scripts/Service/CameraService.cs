using System;
using UnityEngine;
using UnityEngine.UI;
using Unity.Cinemachine;
using Cysharp.Threading.Tasks;

public class CameraService: MonoBehaviour, IService, IBootable
{
    [field: SerializeField]
    private CinemachineCamera CameraLonge { get; set; }

    [field: SerializeField]
    private CinemachineCamera CameraPerto { get; set; }

    [field: SerializeField]
    private CinemachinePanTilt CinemachinePanTilt { get; set; }

    [Header("Edge Detection")]
    [Tooltip("Distance in pixels from the screen edge to trigger rotation.")]
    [SerializeField] private float edgeThreshold = 25f;

    [Header("Rotation Settings")]
    [SerializeField] private float panSpeed = 60f;
    [SerializeField] private float tiltSpeed = 45f;
    [SerializeField] private bool invertTilt = false;

    [Tooltip("Prevents camera movement when the mouse leaves the game window.")]
    [SerializeField] private bool stopWhenOutsideScreen = true;
    
    public UniTask Boot()
    {
        CameraPerto.Priority = 1;
        CameraLonge.Priority = -1;
        return UniTask.CompletedTask;
    }

    private void LateUpdate()
    {
        if (CinemachinePanTilt == null) return;

        Vector3 mousePos = Input.mousePosition;

        // Optional: Stop rotating if the cursor is outside the game window
        if (stopWhenOutsideScreen)
        {
            if (mousePos.x < 0 || mousePos.x > Screen.width ||
                mousePos.y < 0 || mousePos.y > Screen.height)
            {
                return;
            }
        }

        float panInput = 0f;
        float tiltInput = 0f;

        // Horizontal (Pan) - Left & Right edges
        if (mousePos.x <= edgeThreshold)
        {
            // Closer to the edge = faster turn (0.0 to 1.0)
            panInput = -Mathf.InverseLerp(edgeThreshold, 0f, mousePos.x);
        }
        else if (mousePos.x >= Screen.width - edgeThreshold)
        {
            panInput = Mathf.InverseLerp(Screen.width - edgeThreshold, Screen.width, mousePos.x);
        }

        // Vertical (Tilt) - Bottom & Top edges
        if (mousePos.y <= edgeThreshold)
        {
            tiltInput = -Mathf.InverseLerp(edgeThreshold, 0f, mousePos.y);
        }
        else if (mousePos.y >= Screen.height - edgeThreshold)
        {
            tiltInput = Mathf.InverseLerp(Screen.height - edgeThreshold, Screen.height, mousePos.y);
        }

        if (invertTilt)
        {
            tiltInput = -tiltInput;
        }

        // Apply rotation and clamp to the component's Inspector limits
        CinemachinePanTilt.PanAxis.Value = CinemachinePanTilt.PanAxis.ClampValue(
            CinemachinePanTilt.PanAxis.Value + panInput * panSpeed * Time.deltaTime
        );

        CinemachinePanTilt.TiltAxis.Value = CinemachinePanTilt.TiltAxis.ClampValue(
            CinemachinePanTilt.TiltAxis.Value + tiltInput * tiltSpeed * Time.deltaTime
        );
    }

    public void EnableRecentering(bool enabled)
    {
        CinemachinePanTilt.PanAxis.Recentering.Enabled = enabled;
        CinemachinePanTilt.TiltAxis.Recentering.Enabled = enabled;
    }
}