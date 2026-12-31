using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    private static readonly string[] CarPaths =
    {
        "CarModels/McLarenP1/McLarenP1",
        "CarModels/HennesseyVenomGT/HennesseyVenomGT",
        "CarModels/MercedesAMG/MercedesAMG"
    };

    public GameObject[] carModels = new GameObject[3];

    private GameObject currentCar;
    private int selectedCar;

    private float gas;
    private float brake;
    private float steering;
    private float speed;

    private bool handbrake;
    private bool leftPressed;
    private bool rightPressed;

    private Camera followCamera;

    void Start()
    {
        followCamera = Camera.main;

        LoadCar(0);
        InstallJavaControls();
    }

    void LoadCar(int index)
    {
        int count = CarPaths.Length;
        if (count == 0)
            return;

        index = ((index % count) + count) % count;

        GameObject prefab = (carModels != null && index < carModels.Length)
            ? carModels[index]
            : null;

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
        gas = 0f;
        brake = 0f;
        steering = 0f;
        leftPressed = false;
        rightPressed = false;
    }

    void Update()
    {
        if (currentCar == null)
            return;

        float targetSpeed = handbrake
            ? 0f
            : gas * 22f - brake * 8f;

        float accelRate = handbrake ? 24f : 8f;
        speed = Mathf.MoveTowards(
            speed,
            targetSpeed,
            Time.deltaTime * accelRate
        );

        // الحفاظ على اتجاه منطقي لللف حتى لو السرعة صغيرة أو سالبة
        float turnFactor = Mathf.Abs(speed) < 0.5f
            ? (speed >= 0f ? 0.5f : -0.5f)
            : speed;

        float turnAmount = handbrake ? 0f : steering * turnFactor * 2f * Time.deltaTime;
        currentCar.transform.Rotate(0f, turnAmount, 0f);

        currentCar.transform.position +=
            currentCar.transform.forward *
            speed * Time.deltaTime;
    }

    void LateUpdate()
    {
        if (currentCar == null)
            return;

        if (followCamera == null)
            followCamera = Camera.main;

        if (followCamera == null)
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
        if (string.IsNullOrWhiteSpace(message))
            return;

        string[] parts = message.Split(':');
        if (parts.Length != 2)
            return;

        string action = parts[0].Trim().ToUpperInvariant();
        string value = parts[1].Trim();
        bool pressed = value == "1" || value.Equals("true", System.StringComparison.OrdinalIgnoreCase);

        switch (action)
        {
            case "GAS":
                gas = pressed ? 1f : 0f;
                break;

            case "BRAKE":
                brake = pressed ? 1f : 0f;
                break;

            case "LEFT":
                leftPressed = pressed;
                UpdateSteering();
                break;

            case "RIGHT":
                rightPressed = pressed;
                UpdateSteering();
                break;

            case "PARK":
                if (pressed)
                    handbrake = !handbrake;
                break;

            case "CAR":
                if (pressed)
                    LoadCar(selectedCar + 1);
                break;
        }
    }

    private void UpdateSteering()
    {
        if (leftPressed && rightPressed)
            steering = 0f;
        else if (leftPressed)
            steering = -1f;
        else if (rightPressed)
            steering = 1f;
        else
            steering = 0f;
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
                if (activity == null)
                {
                    Debug.LogWarning("Unity currentActivity is null.");
                    return;
                }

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
