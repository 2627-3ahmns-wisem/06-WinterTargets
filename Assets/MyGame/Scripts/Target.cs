using UnityEngine;

public class Target : MonoBehaviour
{
    
    public GameManager gameManager;
    public int value;
    public float maxSpeed;


    private Vector2 targetMovement;

    private float speedX;
    private float speedY;
    

    private void Start()
    {
        //create a reference to the GameManager script
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        Destroy(gameObject, 2f);

        speedX = Random.Range(-maxSpeed, maxSpeed);
        speedY = Random.Range(-maxSpeed, maxSpeed);

        targetMovement = new Vector2(speedX, speedY);
    }

    private void FixedUpdate()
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
        //call the IncrementScore() method from the GameManager Script
        gameManager.IncrementScore(value);
        Destroy(gameObject);
    }
}
