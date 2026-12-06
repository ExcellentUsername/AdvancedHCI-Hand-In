using UnityEngine;

public class StressManager : MonoBehaviour
{
    public float stress = 1;
    public float speed;
    private float speedConstant = 3;
    public bool eyesClosed = false;
    private float eyeOpenTimeCounter;
    private float startStress; // stress at the moment the eyes opened
    private bool gameOver; // set when the predator bites; blocks eye events from restarting sounds

    //Other scripts
    public HeadAndEyeReader eyeReader;
    public PredatorMovement predatorMovement;

    //Material
    public Material screenShader;

    //FMOD Events
    private FMOD.Studio.EventInstance hummingInstance;
    public FMODUnity.EventReference hummingFmodEvent;
    private FMOD.Studio.EventInstance geizerInstance;
    public FMODUnity.EventReference geizerFmodEvent;
    private FMOD.Studio.EventInstance breathingInstance;
    public FMODUnity.EventReference breathingFmodEvent;
    private FMOD.Studio.EventInstance heartBeatInstance;
    public FMODUnity.EventReference heartBeatEvent;
    private FMOD.Studio.EventInstance calmBreathingInstance;
    public FMODUnity.EventReference calmBreathingEvent;
    private FMOD.Studio.EventInstance breathingMomentInstance;
    public FMODUnity.EventReference breathingMomentEvent;

    void OnEnable()
    {
        eyeReader.EyesClosed += calm;
        eyeReader.EyesOpened += calmStop;
        predatorMovement.BiteEvent += OnApplicationQuit;
    }

    void OnDisable()
    {
        eyeReader.EyesClosed -= calm;
        eyeReader.EyesOpened -= calmStop;
        predatorMovement.BiteEvent -= OnApplicationQuit;
    }

    void Start()
    {
        //Just to hide cursor while playing
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        startStress = stress;

        hummingInstance = FMODUnity.RuntimeManager.CreateInstance(hummingFmodEvent);
        geizerInstance = FMODUnity.RuntimeManager.CreateInstance(geizerFmodEvent);
        breathingInstance = FMODUnity.RuntimeManager.CreateInstance(breathingFmodEvent);
        heartBeatInstance = FMODUnity.RuntimeManager.CreateInstance(heartBeatEvent);
        calmBreathingInstance = FMODUnity.RuntimeManager.CreateInstance(calmBreathingEvent);
        breathingMomentInstance = FMODUnity.RuntimeManager.CreateInstance(breathingMomentEvent);
        hummingInstance.start();
        geizerInstance.start();
        breathingInstance.start();
        heartBeatInstance.start();
    }

    void Update()
    {
        screenShader.SetFloat("_Stress", stress);
        FMODUnity.RuntimeManager.StudioSystem.setParameterByName("Stress", stress);
        StressUpdater();
    }

    void StressUpdater()
    {
        if (eyesClosed != true)
        {
            // Eyes open: stress falls along the curve, starting slowly from wherever it was when the eyes opened.
            eyeOpenTimeCounter += Time.deltaTime / 20f;
            stress = Mathf.Clamp01(startStress - Mathf.Pow(eyeOpenTimeCounter, 1.3f));
            speed = stress * speedConstant;
        }
        else
        {
            // Eyes closed: stress rises linearly.
            speed = 0;
            stress = Mathf.Clamp01(stress + Time.deltaTime / 10f);
        }
    }

    void calm()
    {
        if (gameOver) return;
        eyesClosed = true;
        calmBreathingInstance.start();
        breathingMomentInstance.start();
        hummingInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        geizerInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        breathingInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        heartBeatInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
    }

    void calmStop()
    {
        if (gameOver) return;
        eyesClosed = false;
        startStress = stress;
        eyeOpenTimeCounter = 0;
        calmBreathingInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        breathingMomentInstance.stop(FMOD.Studio.STOP_MODE.ALLOWFADEOUT);
        hummingInstance.start();
        geizerInstance.start();
        breathingInstance.start();
        heartBeatInstance.start();
    }

    void OnApplicationQuit()
    {
        gameOver = true;
        hummingInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        geizerInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        breathingInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        heartBeatInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        calmBreathingInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        breathingMomentInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
    }
}
