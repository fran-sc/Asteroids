using System.Collections;
using UnityEngine;

public class BossController : MonoBehaviour
{
    private Animator animator;
    Vector3 initialPosition;
    [SerializeField] Vector3 endPosition;
    [SerializeField] float duration;
    [SerializeField] float movementSpeed;
    [SerializeField] GameObject weapon;
    bool bossIsActive = false;
    [SerializeField] int bossLife;
    [SerializeField] GameObject explosion;
    [SerializeField] float chargeInterval;
    GameManager gameManager;
    
    void Start()
    {
        gameManager = GameManager.GetInstance();
        animator = GetComponent<Animator>();
        initialPosition = transform.position;

        // Iniciamos la corrutina para que entre el jefazo
        StartCoroutine("BossEntry");
    }

    IEnumerator MoveBoss()
    {
        while (bossIsActive)
        {
            // Escoger una direccion aleatoria para el movimiento
            Vector3 direction = new Vector3(Random.Range(-1f,1f), Random.Range(-1f,1f), 0f).normalized; 
            
            // Establece por cuanto tiempo se tiene que mover en esa dirección
            float moveTime = 2f;
            float elapsed = 0f;

            // Boundries
            float yBoundry = 3;
            float xBoundry = 3;

            // Movemos al boss
            while (elapsed < moveTime) {
                if (transform.position.x >= xBoundry && direction.x > 0)
                {
                direction.x = -direction.x;
                } 
                
                 if (transform.position.x <= -xBoundry && direction.x < 0)
                {
                    direction.x = -direction.x;
                }   
                
                if (transform.position.y >= yBoundry && direction.y > 0)
                {
                direction.y = -direction.y;
                } 
                
                 if (transform.position.y <= -yBoundry && direction.y < 0)
                {
                    direction.y = -direction.y;
                }   
                transform.Translate(direction * movementSpeed * Time.deltaTime);
                elapsed += Time.deltaTime;

                yield return null;

            }

        }
    }

    IEnumerator BossAttack()
    {
        while (bossIsActive)
        {
            animator.SetBool("isIdle", false);

            float attackInterval = Random.Range(2f, 4f);
            int shotsToFire = 8;
            float angleStep = 360 / shotsToFire;

            // El jefazo cargar su arma
            yield return new WaitForSeconds(chargeInterval);
            animator.SetBool("isCharging", true);

            // Dispara!
            yield return new WaitForSeconds(attackInterval);
            animator.SetBool("isFiring", true);
            // Disparar
            for (int i = 0; i < shotsToFire; i++)
            {
                float angle = i * angleStep;

                Quaternion rotation = Quaternion.Euler(0f, 0f, angle);
                Instantiate(weapon, transform.position, rotation);
                yield return new WaitForSeconds(0.05f);        
            }   

            // Volvemos al estado normal
            animator.SetBool("isCharging", false);
            animator.SetBool("isFiring", false);
        }

    }

    IEnumerator BossEntry()
    {
        // El tiempo pasado empieza en 0
        float time = 0;

        // Bucle de animacion hasta completar la duración
        while (time < duration)
        {
            // Añadimos el tiempo desde la útlima frame
            time += Time.deltaTime;

            // Posicion actual en este momento en el tiempo. LERP para transición suave.
            Vector3 newPosition = Vector3.Lerp(initialPosition, endPosition, time / duration);
            transform.position = newPosition;
            yield return null;
        }
        
        bossIsActive = true;
        StartCoroutine("MoveBoss");
        StartCoroutine("BossAttack");
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        BossDamageControl();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        BossDamageControl();
    }

  void BossDamageControl()
  {
    if (bossLife <= 0)
    {
        Instantiate(explosion, transform.position, Quaternion.identity);
        Destroy(gameObject);
        bossIsActive = false;
        gameManager.BossDefeated();
    }
    else
    {
        
        bossLife -= 10;
        gameManager.AddScore(gameObject.tag);
        Debug.Log(bossLife);
    }
  }

}
