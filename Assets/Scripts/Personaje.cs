using UnityEngine;

public class Personaje : MonoBehaviour
{
    [SerializeField] private float velocidad;
    [SerializeField] private BoxCollider2D colEspada;
    [SerializeField] private UIManager uIManager;

    [Header("Impacto")]
    [SerializeField] private float fuerzaKnockback = 5f;
    [SerializeField] private float tiempoInvulnerable = 0.5f;

    private Rigidbody2D rig;
    private Animator anim;
    private SpriteRenderer spritePersonaje;

    private float posColX = 1f;
    private float posColY = 0f;

    private int vidaPersonaje = 3;
    private const int vidaMaxima = 3;

    private bool estoyHablando;
    private bool estaMuerto;
    private bool velocidadActiva;
    private bool invulnerable;

    private void Awake()
    {
        rig = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();
        spritePersonaje = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        if (estaMuerto) return;

        if (Input.GetMouseButtonDown(0) && !estoyHablando)
        {
            anim.SetTrigger("Ataque");
        }
    }

    private void FixedUpdate()
    {
        Movimiento();
    }

    private void Movimiento()
    {
        if (estoyHablando || estaMuerto)
        {
            rig.linearVelocity = Vector2.zero;
            anim.SetFloat("Camina", 0f);
            return;
        }

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        rig.linearVelocity = new Vector2(horizontal, vertical) * velocidad;
        anim.SetFloat("Camina", rig.linearVelocity.magnitude);

        if (horizontal > 0)
        {
            colEspada.offset = new Vector2(posColX, posColY);
            spritePersonaje.flipX = false;
        }
        else if (horizontal < 0)
        {
            colEspada.offset = new Vector2(-posColX, posColY);
            spritePersonaje.flipX = true;
        }
    }

    //==================================================
    // DAÑO
    //==================================================

    public void RecibirDanio()
    {
        if (estaMuerto || invulnerable)
            return;

        vidaPersonaje--;

        uIManager.RestaCorazones(vidaPersonaje);

        // ¿Murió?
        if (vidaPersonaje <= 0)
        {
            estaMuerto = true;

            // Evita que se reproduzca la animación de daño
            anim.ResetTrigger("Personaje_Daño");

            anim.SetTrigger("Muere");

            Invoke(nameof(Morir), 1f);

            return;
        }

        // Si sigue vivo reproduce la animación de daño
        anim.SetTrigger("Personaje_Daño");

        // Knockback
        Orco orco = FindFirstObjectByType<Orco>();

        if (orco != null)
        {
            Vector2 direccion = (transform.position - orco.transform.position).normalized;
            rig.AddForce(direccion * fuerzaKnockback, ForceMode2D.Impulse);
        }

        StartCoroutine(Invulnerabilidad());
    }

    private System.Collections.IEnumerator Invulnerabilidad()
    {
        invulnerable = true;

        // Pequeño parpadeo
        spritePersonaje.enabled = false;
        yield return new WaitForSeconds(0.1f);
        spritePersonaje.enabled = true;

        yield return new WaitForSeconds(tiempoInvulnerable);

        invulnerable = false;
    }

    //==================================================
    // VIDA
    //==================================================

    public void SumaVida()
    {
        if (vidaPersonaje < vidaMaxima)
        {
            uIManager.SumaCorazones(vidaPersonaje);
            vidaPersonaje++;
        }
    }

    public void Suma2Vidas()
    {
        int vidasASumar = Mathf.Min(2, vidaMaxima - vidaPersonaje);

        for (int i = 0; i < vidasASumar; i++)
        {
            uIManager.SumaCorazones(vidaPersonaje);
            vidaPersonaje++;
        }
    }

    //==================================================
    // EFECTO VELOCIDAD
    //==================================================

    public void AplicarVelocidad(float multiplicador, float duracion)
    {
        if (velocidadActiva) return;
        StartCoroutine(EfectoVelocidad(multiplicador, duracion));
    }

    private System.Collections.IEnumerator EfectoVelocidad(float multiplicador, float duracion)
    {
        velocidadActiva = true;
        velocidad *= multiplicador;

        yield return new WaitForSeconds(duracion);

        velocidad /= multiplicador;
        velocidadActiva = false;
    }

    //==================================================
    // OTROS
    //==================================================

    public void ChequearSiHablo(bool hablando)
    {
        estoyHablando = hablando;
    }

    private void Morir()
    {
        Destroy(gameObject);
    }
}