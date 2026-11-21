using Unity.VisualScripting;
using UnityEngine;

public class AudioManager : MonoBehaviour
{   
    public static AudioManager Instance {get; private set;}

    [Header("音")]
    [SerializeField] private AudioClip _seButton;
    [SerializeField] private AudioClip _seBoost;

    [SerializeField] AudioClip _bgmClip;
    [SerializeField] AudioSource _audioSource;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        _audioSource.clip = _bgmClip;
        _audioSource.loop = true;
        _audioSource.playOnAwake = false;
        _audioSource.Play();
    }

    public void ButtonSE()
    {
        _audioSource.PlayOneShot(_seButton);
    }

    public void BoostSE()
    {
        _audioSource.PlayOneShot(_seBoost);
    }
}
