using UnityEngine;
using UnityEngine.InputSystem;

public class ControladorMovimiento : MonoBehaviour
{
    // La velocidad a la que se moverá el personaje, visible en el Inspector de Unity.
    public float velocidad = 5f;

    // Esta variable almacenará la dirección de movimiento (un Vector2) leída desde el Input System.
    private Vector2 direccionMovimiento;
    private Vector3 posicionInicial; //* Posicion de inicio
    private float margenCaidaY = -5f; //* Margen de Y
    private Rigidbody2D rb;

    public float fuerza = 300f;
    public float masa = 1f;
    public float gravedad = 3f;
    public float orientacionActualX = 1f;

    // Este método es llamado por el componente Player Input cuando la acción "Mover" se realiza.
    // La palabra clave "context" contiene toda la información sobre la entrada que ocurrió.
    public void OnMover(InputAction.CallbackContext context)
    {
        // lee el valor del input como un Vector2. Para WASD, esto será (-1, 0), (1, 0), (0, -1), (0, 1), etc.
        // Si se presionan dos teclas (ej. W y A), el valor será (-1, 1), permitiendo movimiento diagonal.
        direccionMovimiento = context.ReadValue<Vector2>();
        Debug.Log("Dirección de movimiento: " + direccionMovimiento);
    }

    public void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.mass = masa;
            rb.gravityScale = gravedad;
        }

        posicionInicial = transform.position;
    }

    // El método Update se llama una vez por fotograma.
    void Update()
    {
        // if (transform.position.y < margenCaidaY)
        // {
        //     Reaparecer();
        // }

        // Usa transform.Translate para mover el GameObject.
        // Se multiplica la dirección de movimiento por la velocidad y Time.deltaTime para asegurar
        // que el movimiento sea suave e independiente de la tasa de fotogramas (FPS).
        transform.Translate(direccionMovimiento * velocidad * Time.deltaTime);

        // --- Lógica opcional para rotar el sprite ---
        // Esto asume que el sprite está mirando hacia la derecha por defecto.
        // Solo para 2D. Para 3D, el enfoque sería diferente.
        // Si el personaje se mueve hacia la izquierda, rota el sprite en el eje X.
        if (direccionMovimiento.x < 0)
        {
            transform.localScale = new Vector3(-1, 1, 1);
            orientacionActualX = -1f;
        }
        // Si se mueve hacia la derecha, vuelve a la rotación normal.
        else if (direccionMovimiento.x > 0)
        {
            transform.localScale = new Vector3(1, 1, 1);
            orientacionActualX = 1f;
        }
    }

    private void Reaparecer()
    {
        transform.position = posicionInicial;
    }

    public void OnSaltar(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            rb.AddForce(Vector2.up * fuerza);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("PacMan"))
        {
            GameObject pacmanGolpeado = collision.gameObject;

            if (pacmanGolpeado != this.gameObject && pacmanGolpeado.GetComponent<ControladorMovimiento>() != null)
            {
                if (EsGolpePorDetras(pacmanGolpeado, this.gameObject))
                {
                    Debug.Log(this.gameObject.name + " golpeó por la espalda a " + pacmanGolpeado.name + ". ¡K.O.!");

                    Destroy(pacmanGolpeado);
                }
            }
        }
    }

    private bool EsGolpePorDetras(GameObject objetivo, GameObject atacante)
    {
        float orientacionObjetivo = objetivo.transform.localScale.x;

        Vector3 vectorATacanteDesdeObjetivo = atacante.transform.position - objetivo.transform.position;

        float signoPosicionAtacante = Mathf.Sign(vectorATacanteDesdeObjetivo.x);

        float signoEspaldaObjetivo = Mathf.Sign(-orientacionObjetivo);

        return signoPosicionAtacante == signoEspaldaObjetivo;
    }
}