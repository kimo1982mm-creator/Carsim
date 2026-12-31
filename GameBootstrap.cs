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
    public AudioClip brakeClip;
    public AudioClip driftClip;

    private GameObject currentCar;
    private int selectedCar = 0;

    private float gas;
    private float brake;
    private float steering;
    private float speed;
    private Vector3 driftVelocity;

    private bool handbrake;
    private Camera followCamera;

    private AudioSource engineAudio;
    private AudioSource driftAudio;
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

        driftAudio = gameObject.AddComponent<AudioSource>();
        driftAudio.loop = true;
        driftAudio.playOnAwake = false;
        driftAudio.spatialBlend = 0f;
        driftAudio.volume = 0f;

        sfxAudio = gameObject.AddComponent<AudioSource>();
        sfxAudio.loop = false;
        sfxAudio.playOnAwake = false;
        sfxAudio.spatialBlend = 0f;
        sfxAudio.volume = 0.85f;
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
        speed = 0f;
        driftVelocity = Vector3.zero;
        gas = 0f;
        brake = 0f;
        steering = 0f;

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

        if (driftClip != null && driftAudio.clip != driftClip)
        {
            driftAudio.clip = driftClip;
            driftAudio.Play();
        }
    }

    void Update()
    {
        if (currentCar == null)
            return;

        float targetSpeed = handbrake
            ? 0f
            : gas * 22f - brake * 8f;

        float accelRate = handbrake ? 22f : (brake > 0.1f ? 16f : 8f);
        speed = Mathf.MoveTowards(speed, targetSpeed, Time.deltaTime * accelRate);

        float turnFactor = Mathf.Abs(speed) < 0.5f
            ? (speed >= 0f ? 0.5f : -0.5f)
            : speed;

        float driftTurnMultiplier = handbrake ? 1.55f : 1.0f;
        float turnAmount = steering * turnFactor * 2f * driftTurnMultiplier * Time.deltaTime;
        currentCar.transform.Rotate(0f, turnAmount, 0f);

        Vector3 forwardVel = currentCar.transform.forward * speed;

        // حساب انزلاق الدريفت الجانبي
        float driftIntensity = Mathf.Abs(steering) * Mathf.Clamp01(Mathf.Abs(speed) / 10f);
        if (handbrake && Mathf.Abs(speed) > 3f)
            driftIntensity = Mathf.Max(driftIntensity, 0.85f);

        Vector3 targetDrift = currentCar.transform.right * (steering * driftIntensity * 6.5f);
        float driftGrip = handbrake ? 2.5f : 6.0f;
        driftVelocity = Vector3.Lerp(driftVelocity, targetDrift, Time.deltaTime * driftGrip);
        driftVelocity = Vector3.Lerp(driftVelocity, Vector3.zero, Time.deltaTime * 4.5f);

        currentCar.transform.position += (forwardVel + driftVelocity) * Time.deltaTime;

        UpdateEngineAudio();
        UpdateDriftAudio(driftIntensity);
    }

    void UpdateEngineAudio()
    {
        if (engineAudio == null || engineAudio.clip == null)
            return;

        float speedRatio = Mathf.Clamp01(Mathf.Abs(speed) / 22f);
        float revBoost = handbrake ? 0.2f : gas * 0.45f;
        float targetPitch = 0.75f + speedRatio * 1.35f + revBoost;

        engineAudio.pitch = Mathf.Lerp(engineAudio.pitch, targetPitch, Time.deltaTime * 8f);
        engineAudio.volume = Mathf.Lerp(0.35f, 0.9f, Mathf.Clamp01(speedRatio + gas * 0.4f));
    }

    void UpdateDriftAudio(float driftIntensity)
    {
        if (driftAudio == null || driftAudio.clip == null)
            return;

        bool isDrifting = driftIntensity > 0.45f && Mathf.Abs(speed) > 4f;
        float targetVol = isDrifting ? Mathf.Clamp01(driftIntensity) * 0.7f : 0f;

        driftAudio.volume = Mathf.Lerp(driftAudio.volume, targetVol, Time.deltaTime * 10f);
        driftAudio.pitch = Mathf.Lerp(0.95f, 1.3f, driftIntensity);
    }

    void LateUpdate()
    {
        if (currentCar == null || followCamera == null)
            return;

        Vector3 target = currentCar.transform.TransformPoint(
            new Vector3(0f, 4f, -9f)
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
        if (string.IsNullOrEmpty(message))
            return;

        string[] parts = message.Split(':');
        if (parts.Length != 2)
            return;

        bool pressed = parts[1] == "1";

        switch (parts[0])
        {
            case "GAS":
                gas = pressed ? 1f : 0f;
                break;

            case "BRAKE":
                brake = pressed ? 1f : 0f;
                if (pressed && brakeClip != null && Mathf.Abs(speed) > 5f)
                    sfxAudio.PlayOneShot(brakeClip);
                break;

            case "LEFT":
                steering = pressed ? -1f : 0f;
                break;

            case "RIGHT":
                steering = pressed ? 1f : 0f;
                break;

            case "PARK":
                if (pressed)
                {
                    handbrake = !handbrake;
                    if (handbrake && brakeClip != null)
                        sfxAudio.PlayOneShot(brakeClip);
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
                new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            using (AndroidJavaObject activity =
                unity.GetStatic<AndroidJavaObject>("currentActivity"))
            using (AndroidJavaClass controls =
                new AndroidJavaClass("com.carshift.legacy.LegacyControls"))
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
