using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;

public class Orco : MonoBehaviour
{
    private Rigidbody2D rb;

    [Header("Referencias")]
    public Transform personaje;
    public Transform[] puntosRuta;

    [Header("Patrulla")]
    public float tiempoEspera = 2f;

    [Header("Detección")]
    public float distanciaDeteccion = 5f;

    [Header("Ataque")]
    public float distanciaAtaque = 1.2f;
    public float tiempoEntreAtaques = 1.5f;

    [Header("Reacción")]
    public float tiempoAntesDeAtacar = 0.4f;

    [Header("Vida")]
    [SerializeField] private int vidaMaxima = 3;
    [SerializeField] private float tiempoInvulnerable = 0.2f;

    [Header("Knockback")]
    [SerializeField] private float fuerzaKnockback = 3f;

    private int vidaActual;
    private bool invulnerable = false;
    private bool muerto = false;

    private bool preparandoAtaque = false;
    private NavMeshAgent agente;
    private Animator animator;
    private SpriteRenderer spriteOrco;
    private Personaje playerScript;

    private int indiceRuta = 0;
    private bool esperando = false;
    private bool persiguiendo = false;
    private bool puedeAtacar = true;

    void Awake()
    {
        agente = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        spriteOrco = GetComponentInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        agente.updateRotation = false;
        agente.updateUpAxis = false;

        if (personaje != null)
            playerScript = personaje.GetComponent<Personaje>();

        if (puntosRuta.Length > 0)
            agente.SetDestination(puntosRuta[indiceRuta].position);
        vidaActual = vidaMaxima;
    }

    void Update()
    {
        if (muerto)
            return;
        if (personaje == null)
            return;

        //-------------------------
        // ANIMACI�N
        //-------------------------
        animator.SetFloat("Camina", agente.velocity.sqrMagnitude > 0.01f ? 1f : 0f);

        //-------------------------
        // FLIP SPRITE
        //-------------------------
        if (agente.velocity.x > 0.05f)
            spriteOrco.flipX = false;
        else if (agente.velocity.x < -0.05f)
            spriteOrco.flipX = true;

        //-------------------------
        // DISTANCIA
        //-------------------------
        float distancia = Vector3.Distance(transform.position, personaje.position);

        //-------------------------
        // DETECCI�N + IA
        //-------------------------
        if (distancia <= distanciaDeteccion)
        {
            persiguiendo = true;
            esperando = false;

            if (distancia > distanciaAtaque)
            {
                // PERSEGUIR
                agente.isStopped = false;
                agente.SetDestination(personaje.position);
            }
            else
            {
                agente.isStopped = true;

                if (!preparandoAtaque)
                {
                    StartCoroutine(PrepararAtaque());
                }
            }

            return;
        }

        IEnumerator PrepararAtaque()
        {
            preparandoAtaque = true;

            // Espera un poco antes de lanzar el primer ataque
            yield return new WaitForSeconds(tiempoAntesDeAtacar);

            if (personaje != null)
            {
                float distancia = Vector3.Distance(transform.position, personaje.position);

                // Solo ataca si el jugador sigue en rango
                if (distancia <= distanciaAtaque)
                {
                    Atacar();
                }
            }

            preparandoAtaque = false;
        }

        //-------------------------
        // SI EL JUGADOR ESCAPA
        //-------------------------
        if (persiguiendo)
        {
            persiguiendo = false;

            if (puntosRuta.Length > 0)
            {
                agente.isStopped = false;
                agente.SetDestination(puntosRuta[indiceRuta].position);
            }
        }

        //-------------------------
        // PATRULLA
        //-------------------------
        if (esperando)
            return;

        if (!agente.pathPending &&
            agente.remainingDistance <= agente.stoppingDistance &&
            (!agente.hasPath || agente.velocity.sqrMagnitude < 0.01f))
        {
            StartCoroutine(EsperarYSiguientePunto());
        }
    }

    // =========================
    // ATAQUE
    // =========================
    void Atacar()
    {
        if (!puedeAtacar)
            return;

        puedeAtacar = false;

        animator.SetTrigger("Ataca");

        if (playerScript != null)
        {
            playerScript.RecibirDanio();
        }

        StartCoroutine(CooldownAtaque());
    }

    IEnumerator CooldownAtaque()
    {
        yield return new WaitForSeconds(tiempoEntreAtaques);
        puedeAtacar = true;
    }

    // =========================
    // RECIBIR DA�O
    // =========================
    public void RecibirDanio(Vector2 direccionEmpuje)
    {
        if (muerto || invulnerable)
            return;

        vidaActual--;

        // ANIMACI�N
        animator.SetTrigger("OrcoDaño");

        // EMPUJE
        StartCoroutine(Knockback(direccionEmpuje));

        if (vidaActual <= 0)
        {
            Morir();
            return;
        }

        StartCoroutine(Invulnerabilidad());
    }

    IEnumerator Invulnerabilidad()
    {
        invulnerable = true;

        yield return new WaitForSeconds(tiempoInvulnerable);

        invulnerable = false;
    }

    // =========================
    // MUERTE
    // =========================
    void Morir()
    {
        muerto = true;

        StopAllCoroutines();

        agente.isStopped = true;
        agente.enabled = false;

        Collider2D col = GetComponent<Collider2D>();

        if (col != null)
            col.enabled = false;

        animator.ResetTrigger("Ataca");
        animator.ResetTrigger("OrcoDaño");

        animator.SetTrigger("OrcoMuere");
    }

    // =========================
    // PATRULLA
    // =========================
    IEnumerator EsperarYSiguientePunto()
    {
        esperando = true;

        agente.isStopped = true;

        yield return new WaitForSeconds(tiempoEspera);

        if (agente == null)
            yield break;

        indiceRuta++;

        if (indiceRuta >= puntosRuta.Length)
            indiceRuta = 0;

        agente.isStopped = false;
        agente.SetDestination(puntosRuta[indiceRuta].position);

        esperando = false;
    }

    private void OnDestroy()
    {
        StopAllCoroutines();
    }

    // Se llamar� desde un Animation Event
    public void DestruirOrco()
    {
        Destroy(gameObject);
    }

    IEnumerator Knockback(Vector2 dir)
    {
        agente.isStopped = true;

        rb.linearVelocity = Vector2.zero;

        rb.AddForce(dir.normalized * fuerzaKnockback, ForceMode2D.Impulse);

        yield return new WaitForSeconds(0.15f);

        rb.linearVelocity = Vector2.zero;

        if (!muerto)
            agente.isStopped = false;
    }
}