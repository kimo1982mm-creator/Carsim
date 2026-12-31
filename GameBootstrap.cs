using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    private static readonly string[] CarPaths =
    {
        "CarModels/McLarenP1/McLarenP1",
        "CarModels/HennesseyVenomGT/HennesseyVenomGT",
        "CarModels/MercedesAMG/MercedesAMG"
    };

    private static readonly string[] EngineSoundPaths =
    {
        "Audio/Engines/McLarenP1_Engine",
        "Audio/Engines/HennesseyVenomGT_Engine",
        "Audio/Engines/MercedesAMG_Engine"
    };

    public GameObject[] carModels = new GameObject[3];
    public AudioClip[] engineClips = new AudioClip[3];
    public AudioClip handbrakeClip;

    private GameObject currentCar;
    private int selectedCar = 0;

    private float gas;
    private float brake;
    private float steering;
    private float speed;

    private bool handbrake;
    private Camera followCamera;

    private AudioSource engineAudio;
    private AudioSource sfxAudio;

    void Start()
    {
        followCamera = Camera.main;
        SetupAudio();

        LoadCar(0);
        InstallJavaControls();
    }

    void SetupAudio()
    {
        engineAudio = gameObject.AddComponent<AudioSource>();
        engineAudio.loop = true;
        engineAudio.playOnAwake = false;
        engineAudio.spatialBlend = 0f;
        engineAudio.volume = 0.6f;

        sfxAudio = gameObject.AddComponent<AudioSource>();
        sfxAudio.loop = false;
        sfxAudio.playOnAwake = false;
        sfxAudio.spatialBlend = 0f;
        sfxAudio.volume = 0.8f;
    }

    void LoadCar(int index)
    {
        if (index < 0 || index >= CarPaths.Length)
            return;

        GameObject prefab = carModels[index];

        if (prefab == null)
            prefab = Resources.Load<GameObject>(CarPaths[index]);

        if (prefab == null)
        {
            Debug.LogError("Car model missing: " + CarPaths[index]);
            return;
        }

        if (currentCar != null)
            Destroy(currentCar);

        currentCar = Instantiate(
            prefab,
            new Vector3(0, 1, 0),
            Quaternion.identity
        );

        selectedCar = index;
        speed = 0;
        gas = 0;
        brake = 0;
        steering = 0;

        LoadEngineSound(index);
    }

    void LoadEngineSound(int index)
    {
        AudioClip clip = (engineClips != null && index < engineClips.Length)
            ? engineClips[index]
            : null;

        if (clip == null && index < EngineSoundPaths.Length)
            clip = Resources.Load<AudioClip>(EngineSoundPaths[index]);

        engineAudio.clip = clip;

        if (clip != null)
        {
            engineAudio.pitch = 0.8f;
            if (!engineAudio.isPlaying)
                engineAudio.Play();
        }
        else
        {
            engineAudio.Stop();
        }
    }

    void Update()
    {
        if (currentCar == null)
            return;

        float targetSpeed = handbrake
            ? 0
            : gas * 22f - brake * 8f;

        speed = Mathf.MoveTowards(
            speed,
            targetSpeed,
            Time.deltaTime * 8f
        );

        currentCar.transform.Rotate(
            0,
            steering * speed * 2f * Time.deltaTime,
            0
        );

        currentCar.transform.position +=
            currentCar.transform.forward *
            speed * Time.deltaTime;

        UpdateEngineSound();
    }

    void UpdateEngineSound()
    {
        if (engineAudio == null || engineAudio.clip == null)
            return;

        float speedRatio = Mathf.Clamp01(Mathf.Abs(speed) / 22f);
        float revBoost = handbrake ? 0.15f : gas * 0.45f;
        float targetPitch = 0.75f + speedRatio * 1.35f + revBoost;

        engineAudio.pitch = Mathf.Lerp(engineAudio.pitch, targetPitch, Time.deltaTime * 8f);
        engineAudio.volume = Mathf.Lerp(0.35f, 0.9f, Mathf.Clamp01(speedRatio + gas * 0.4f));
    }

    void LateUpdate()
    {
        if (currentCar == null || followCamera == null)
            return;

        Vector3 target = currentCar.transform.TransformPoint(
            new Vector3(0, 4, -9)
        );

        followCamera.transform.position = Vector3.Lerp(
            followCamera.transform.position,
            target,
            Time.deltaTime * 5f
        );

        followCamera.transform.LookAt(currentCar.transform);
    }

    public void OnNativeButton(string message)
    {
        string[] parts = message.Split(':');

        if (parts.Length != 2)
            return;

        bool pressed = parts[1] == "1";

        switch (parts[0])
        {
            case "GAS":
                gas = pressed ? 1 : 0;
                break;

            case "BRAKE":
                brake = pressed ? 1 : 0;
                break;

            case "LEFT":
                steering = pressed ? -1 : 0;
                break;

            case "RIGHT":
                steering = pressed ? 1 : 0;
                break;

            case "PARK":
                if (pressed)
                {
                    handbrake = !handbrake;
                    if (handbrake && handbrakeClip != null)
                        sfxAudio.PlayOneShot(handbrakeClip);
                }
                break;

            case "CAR":
                if (pressed)
                    LoadCar((selectedCar + 1) % 3);
                break;
        }
    }

    void InstallJavaControls()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (AndroidJavaClass unity =
                new AndroidJavaClass(
                    "com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity =
                unity.GetStatic<AndroidJavaObject>(
                    "currentActivity"))
            using (AndroidJavaClass controls =
                new AndroidJavaClass(
                    "com.carshift.legacy.LegacyControls"))
            {
                controls.CallStatic("install", activity);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError("Java controls: " + e.Message);
        }
#endif
    }
}
