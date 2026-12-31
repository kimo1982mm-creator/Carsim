using UnityEngine;

public class GameBootstrap : MonoBehaviour
{
    public GameObject[] carModels = new GameObject[3];

    private GameObject currentCar;
    private int selectedCar = 0;

    private float gas;
    private float brake;
    private float steering;
    private float speed;

    private bool handbrake;
    private Camera followCamera;

    void Start()
    {
        followCamera = Camera.main;

        LoadCar(0);
        InstallJavaControls();
    }

    void LoadCar(int index)
    {
        string[] paths = {
            "CarModels/McLarenP1/McLarenP1",
            "CarModels/HennesseyVenomGT/HennesseyVenomGT",
            "CarModels/MercedesAMG/MercedesAMG"
        };

        GameObject prefab = carModels[index];

        if (prefab == null)
            prefab = Resources.Load<GameObject>(paths[index]);

        if (prefab == null)
        {
            Debug.LogError("Car model missing: " + paths[index]);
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
                    handbrake = !handbrake;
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
