using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class MouseClickSound : MonoBehaviour
{
    public static MouseClickSound Instance;

    [SerializeField] private AudioClip clickSound;

    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 1f;  
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
        {
            if (clickSound != null)
                Debug.Log("ASKDAKSDKASDk");
                audioSource.PlayOneShot(clickSound);
        }
    }
}