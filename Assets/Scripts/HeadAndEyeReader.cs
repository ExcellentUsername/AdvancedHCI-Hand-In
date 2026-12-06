using Mediapipe.Unity.FaceMesh;
using UnityEngine;

/// <summary>
/// Reads head rotation and eyes open/closed from UnitEye's MediaPipe face tracker.
/// Needs the UnitEyeUsingHomulerMediapipe prefab in the scene. No gaze calibration required.
/// </summary>
public class HeadAndEyeReader : MonoBehaviour
{
    [Tooltip("Optional transform to rotate with the player's head, e.g. an avatar's head bone.")]
    public Transform target;

    [Tooltip("Blendshape score (0-1) that BOTH eyes must exceed to count as closed.")]
    [Range(0f, 1f)] public float closedThreshold = 0.5f;

    [Tooltip("Seconds both eyes must stay closed before EyesClosed fires. Filters out blinks.")]
    public float closeDelay = 0.3f;

    [Tooltip("Higher = snappier, lower = smoother.")]
    public float smoothing = 12f;

    [Tooltip("Head-pose signs depend on the webcam and mirroring. Flip any axis that moves the wrong way.")]
    public bool invertPitch, invertYaw, invertRoll;

    public bool FaceDetected { get; private set; }

    /// <summary>Fired once when both eyes go from open to closed.</summary>
    public event System.Action EyesClosed;
    /// <summary>Fired once when the eyes go from closed to open.</summary>
    public event System.Action EyesOpened;

    /// <summary>Smoothed head rotation relative to the recentred pose.</summary>
    public Quaternion HeadRotation { get; private set; } = Quaternion.identity;

    FaceMeshSolution _face;
    Quaternion _rawPose = Quaternion.identity;
    Quaternion _neutral = Quaternion.identity;
    Quaternion _targetBase = Quaternion.identity;
    bool _wasClosed;
    float _closedTime;

    void Start()
    {
        _face = FindFirstObjectByType<FaceMeshSolution>();
        if (_face == null)
            Debug.LogError("HeadAndEyeReader: no FaceMeshSolution found. Add the UnitEyeUsingHomulerMediapipe prefab to the scene.");
        if (target != null)
            _targetBase = target.localRotation;
    }

    // LateUpdate so it runs after FaceMeshSolution has updated this frame.
    // Note: if an Animator also drives the target bone, this overrides its rotation.
    void LateUpdate()
    {
        if (_face == null) return;

        FaceDetected = _face.IsFaceDetected;
        if (!FaceDetected) return; // keep the last values while the face is lost

        // UnitEye reports radians; Quaternion.Euler wants degrees.
        float pitch = _face.HeadPitch * Mathf.Rad2Deg * (invertPitch ? -1f : 1f);
        float yaw   = _face.HeadYaw   * Mathf.Rad2Deg * (invertYaw   ? -1f : 1f);
        float roll  = _face.HeadRoll  * Mathf.Rad2Deg * (invertRoll  ? -1f : 1f);
        _rawPose = Quaternion.Euler(pitch, yaw, roll);

        Quaternion relative = Quaternion.Inverse(_neutral) * _rawPose;
        float t = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
        HeadRotation = Quaternion.Slerp(HeadRotation, relative, t);

        // Both eyes past the threshold = closed, so a one-eye wink still reads as open.
        // Closing only counts after closeDelay seconds (ignores blinks); opening counts at once.
        // Fires only on a change, not every frame.
        if (_face.HasBlendshapes)
        {
            // NOTE: replace EyeBlinkLeft / EyeBlinkRight with UnitEye's actual blendshape accessors.
            bool rawClosed = _face.EyeBlinkLeft > closedThreshold && _face.EyeBlinkRight > closedThreshold;
            _closedTime = rawClosed ? _closedTime + Time.deltaTime : 0f;
            bool closed = _closedTime >= closeDelay;
            if (closed != _wasClosed)
            {
                _wasClosed = closed;
                if (closed) EyesClosed?.Invoke();
                else EyesOpened?.Invoke();
            }
        }

        if (target != null)
            target.localRotation = _targetBase * HeadRotation;
    }

    /// <summary>Call while the player faces the screen to make that pose "straight ahead".</summary>
    [ContextMenu("Recenter")]
    public void Recenter() => _neutral = _rawPose;
}
