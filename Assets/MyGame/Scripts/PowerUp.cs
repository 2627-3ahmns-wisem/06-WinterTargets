using System.Collections;
using UnityEngine;

public class PowerUp : MonoBehaviour
{

    public GameManager gameManager;
    
    public float maxSpeed;

    private Vector2 targetMovement;

    private float speedX;
    private float speedY;

    
    void Start()
    {

        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        Destroy(gameObject, 1.5f);

        speedX = Random.Range(-maxSpeed, maxSpeed);
        speedY = Random.Range(-maxSpeed, maxSpeed);

        targetMovement = new Vector2(speedX, speedY);
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.Translate(targetMovement * Time.fixedDeltaTime);

        #region flipMovement

        if (transform.position.x > 8)
        {
            targetMovement = new Vector2(-targetMovement.x, targetMovement.y);
        }

        if (transform.position.x < -8)
        {
            targetMovement = new Vector2(-targetMovement.x, targetMovement.y);
        }

        if (transform.position.y > 4)
        {
            targetMovement = new Vector2(targetMovement.x, -targetMovement.y);
        }
        
        if (transform.position.y < -4)
        {
            targetMovement = new Vector2(targetMovement.x, -targetMovement.y);
        }

        #endregion
    }

    private void OnMouseDown()
    {
        gameManager.doubleMultiplierShotsLeft = 4;
        Destroy(gameObject);
        gameManager.PowerUpMultiplier();
    }

}
