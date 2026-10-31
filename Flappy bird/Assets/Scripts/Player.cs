
using UnityEngine;
using System.Collections;

public class Player : MonoBehaviour
{
    [Header("Salto")]
    public float JumpForce = 350f;
    private Rigidbody2D playerRB;
    private bool IsDead;
    private Animator PlayerAnimator;

    [Header("Disparos")]
    public GameObject EggBulletPrefab;
    public Transform PuntoDisparo;
    public int EggAmmo = 0;

    [Header("Pollo frito")]
    public Sprite SpritePolloFrito;
    public float EscalaPolloFrito = 1.8f;
    public float GravedadPowerDown = 5f;

    private SpriteRenderer SpritePlayer;
    private Sprite SpriteOriginal;
    private Vector3 EscalaOriginal;
    private float JumpForceOriginal;
    private float GravedadOriginal;

    [Header("Invencibilidad")]
    public Sprite SpriteGalloClaudio;
    public float DuracionInvencibilidad = 3f;
    public float EscalaGalloClaudio = 2f;

    private Collider2D[] ColisionadoresPlayer;

    [Header("Muerte y cámara")]
    public bool MuerteCielo = false;
    public Transform DestinoCamaraCielo;
    public float ZoomMuerte = 5f;
    public float VelocidadCamara = 2f;

    private Camera CamaraPrincipal;

    void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();
        PlayerAnimator = GetComponent<Animator>();

        SpritePlayer = GetComponent<SpriteRenderer>();
        CamaraPrincipal = Camera.main;
        SpriteOriginal = SpritePlayer.sprite;

        ColisionadoresPlayer = GetComponentsInChildren<Collider2D>();

        EscalaOriginal = transform.localScale;
        JumpForceOriginal = JumpForce;

        if (playerRB != null)
            GravedadOriginal = playerRB.gravityScale;
    }

    void Update()
    {
        // Saltar con espacio
        if (Input.GetKeyDown(KeyCode.Space) &&
            !GameManager.Instance.isGameOver)
        {
            playerRB.linearVelocity = Vector2.zero;
            playerRB.AddForce(Vector2.up * JumpForce);

            PlayerAnimator.SetTrigger("Alateo");

            AudioManager.Instance.ReproducirSalto();
        }

        if (Input.GetKeyDown(KeyCode.A) && EggAmmo > 0)
        {
            DispararHuevo();
        }
    }

    // Añadir munición
    public void AddEggAmmo(int cantidad)
    {
        EggAmmo += cantidad;
    }

    // Crear el huevo disparado
    void DispararHuevo()
    {
        Instantiate(
            EggBulletPrefab,
            PuntoDisparo.position,
            Quaternion.identity
        );

        EggAmmo--;
    }

    // Power-down: pollo frito
    public void ActivarPowerDown()
    {
        AudioManager.Instance.ReproducirPowerUp();
        StartCoroutine(EfectoPolloFrito());
    }

    IEnumerator EfectoPolloFrito()
    {
        SpritePlayer.sprite = SpritePolloFrito;

        PlayerAnimator.enabled = false;

        transform.localScale = EscalaOriginal * EscalaPolloFrito;
        JumpForce = JumpForceOriginal * 0.5f;

        playerRB.gravityScale = GravedadPowerDown;

        yield return new WaitForSeconds(1f);

        if (SpriteGalloClaudio != null)
            SpritePlayer.sprite = SpriteGalloClaudio;
        else
            SpritePlayer.sprite = SpriteOriginal;

        if (SpriteOriginal)
            PlayerAnimator.enabled = true;

        if (SpriteOriginal)
            transform.localScale = EscalaOriginal;

        JumpForce = JumpForceOriginal;

        if (SpriteOriginal)
            playerRB.gravityScale = GravedadOriginal;
    }

    // Power-up: Gallo Claudio e invencibilidad
    public void ActivarInvencibilidad()
    {
        AudioManager.Instance.ReproducirPowerUp();
        StartCoroutine(EfectoInvencibilidad());
    }

    IEnumerator EfectoInvencibilidad()
    {
        PlayerAnimator.enabled = false;
        SpritePlayer.sprite = SpriteGalloClaudio;
        transform.localScale = EscalaOriginal * EscalaGalloClaudio;

        foreach (Collider2D col in ColisionadoresPlayer)
        {
            col.isTrigger = true;
        }

        yield return new WaitForSeconds(DuracionInvencibilidad);

        foreach (Collider2D col in ColisionadoresPlayer)
        {
            col.isTrigger = false;
        }

        SpritePlayer.sprite = SpriteOriginal;
        transform.localScale = EscalaOriginal;

        PlayerAnimator.enabled = true;
    }

    // Colisiones y muerte
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (IsDead)
            return;

        if (collision.gameObject.CompareTag("Cielo"))
        {
            MuerteCielo = true;
            IsDead = true;

            PlayerAnimator.SetTrigger("Muerte");
            AudioManager.Instance.ReproducirMuerteAguila();

            GameManager.Instance.GameOver();

            StartCoroutine(MoverCamaraMuerte());
        }
        else if (collision.gameObject.CompareTag("Ground") ||
                 collision.gameObject.CompareTag("Gordo"))
        {
            IsDead = true;

            PlayerAnimator.SetTrigger("Muerte");
            AudioManager.Instance.ReproducirMuerte();

            GameManager.Instance.GameOver();
        }
    }

    // Cámara: movimiento hacia arriba al morir por Cielo
    IEnumerator MoverCamaraMuerte()
    {
        yield return new WaitForSeconds(0.6f);

        Vector3 posicionInicial = CamaraPrincipal.transform.position;

        Vector3 posicionFinal = new Vector3(
            posicionInicial.x,
            DestinoCamaraCielo.position.y,
            posicionInicial.z
        );

        float zoomInicial = CamaraPrincipal.orthographicSize;
        float tiempo = 0f;

        while (tiempo < 1f)
        {
            tiempo += Time.deltaTime * VelocidadCamara;

            CamaraPrincipal.transform.position = Vector3.Lerp(
                posicionInicial,
                posicionFinal,
                tiempo
            );

            CamaraPrincipal.orthographicSize = Mathf.Lerp(
                zoomInicial,
                ZoomMuerte,
                tiempo
            );

            yield return null;
        }
    }
}
