using UnityEngine;
using System.Collections;

public class PredatorMovement : MonoBehaviour
{
    [Tooltip("Movement speed in units per second along the world Z axis. Use a negative value to move backwards.")]
    [SerializeField] private float speed = 2f;
    public event System.Action BiteEvent; // Event to notify when the predator bites

    public StressManager stressManager;

    private FMOD.Studio.EventInstance gruntingInstance;
    public FMODUnity.EventReference gruntingFmodEvent;
    private FMOD.Studio.EventInstance footstepsInstance;
    public FMODUnity.EventReference footstepsFmodEvent;
    private FMOD.Studio.EventInstance biteInstance;
    public FMODUnity.EventReference biteFmodEvent;

    // Update is called once per frame
    void Update()
    {
        transform.Translate((speed - stressManager.speed) * Time.deltaTime * Vector3.forward, Space.World);
    }
    void OnEnable()
    {
        BiteEvent += Bite;
    }

    void Start()
    {
        gruntingInstance = FMODUnity.RuntimeManager.CreateInstance(gruntingFmodEvent);
        footstepsInstance = FMODUnity.RuntimeManager.CreateInstance(footstepsFmodEvent);
        biteInstance = FMODUnity.RuntimeManager.CreateInstance(biteFmodEvent);
        FMODUnity.RuntimeManager.AttachInstanceToGameObject(gruntingInstance, gameObject);
        FMODUnity.RuntimeManager.AttachInstanceToGameObject(footstepsInstance, gameObject);
        gruntingInstance.start();
        footstepsInstance.start();

    }

    private bool hasBitten;

    void OnTriggerEnter(Collider other)
    {
        if (hasBitten) return; // only bite once, so the bite sound and quit timer aren't restarted
        hasBitten = true;
        BiteEvent?.Invoke();
    }

    void Bite()
    {
        gruntingInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        footstepsInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        StartCoroutine(CloseGame());
        biteInstance.set3DAttributes(FMODUnity.RuntimeUtils.To3DAttributes(transform));
        biteInstance.start();
    }

    IEnumerator CloseGame()
    {
        biteInstance.getDescription(out FMOD.Studio.EventDescription description);
        description.getLength(out int lengthMs);

        yield return new WaitForSeconds(lengthMs / 1000f + 0.5f); 
        Application.Quit(); // Close the application
    }

}
