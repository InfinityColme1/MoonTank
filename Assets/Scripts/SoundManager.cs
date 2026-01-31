using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager instance;

    [SerializeField] private AudioClip avgEngineSound;
    [SerializeField] private AudioClip fastEngineSound;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip loopBackSound;
    [SerializeField] private AudioClip permutationSound;

    private AudioSource audioSourceEngine;
    private AudioSource audioInteractions;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        audioSourceEngine = gameObject.AddComponent<AudioSource>();
        audioSourceEngine.loop = true;
        audioSourceEngine.volume = 0.2f;

        audioInteractions = gameObject.AddComponent<AudioSource>();
        audioInteractions.volume = 1;
    }

    public void PlayAvgEngine() 
    {
        audioSourceEngine.clip = avgEngineSound;
        audioSourceEngine.Play();
    }

    public void PlayFastEngine() 
    {
        audioSourceEngine.clip = fastEngineSound;
        audioSourceEngine.Play();
    }


    public void StopEngineSounds() 
    {
        if (audioSourceEngine.isPlaying)
            audioSourceEngine.Stop();
    }

    public void PlayShootSound()
    {
        if (audioInteractions != null && !audioInteractions.isPlaying)
        {
            audioInteractions.clip = shootSound;
            audioInteractions.Play();
        }
    }

    public void PlayLoopbackSound()
    {
        if (audioInteractions != null && !audioInteractions.isPlaying)
        {
            audioInteractions.clip = loopBackSound;
            audioInteractions.Play();
        }
    }

    public void PlayPermutationSound()
    {
        if (audioInteractions != null && !audioInteractions.isPlaying)
        {
            audioInteractions.clip = permutationSound;
            audioInteractions.Play();
        }
    }
}
