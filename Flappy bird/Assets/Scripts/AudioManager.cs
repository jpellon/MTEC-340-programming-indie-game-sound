using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource SFXSource;
    public AudioSource MusicSource;

    [Header("Efectos de sonido")]
    public AudioClip SonidoSalto;
    public AudioClip SonidoMuerte;
    public AudioClip SonidoMuerteAguila;
    public AudioClip SonidoPowerUp;

    [Header("Musica")]
    public AudioClip MusicaFondo;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        MusicSource.clip = MusicaFondo;
        MusicSource.loop = true;
        MusicSource.Play();
    }

    // Sonido al saltar
    public void ReproducirSalto()
    {
        SFXSource.PlayOneShot(SonidoSalto);
    }

    // Muerte normal
    public void ReproducirMuerte()
    {
        SFXSource.PlayOneShot(SonidoMuerte);
    }

    // Muerte por el aguila
    public void ReproducirMuerteAguila()
    {
        SFXSource.PlayOneShot(SonidoMuerteAguila);
    }

    // Al recoger un power-up o power-down
    public void ReproducirPowerUp()
    {
        SFXSource.PlayOneShot(SonidoPowerUp);
    }
}