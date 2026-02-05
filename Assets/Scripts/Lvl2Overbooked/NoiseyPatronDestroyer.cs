using UnityEngine;

public class NoiseyPatronDestroyer : MonoBehaviour
{
    //MK - REFERENCES THE GAME MANAGER INSTEAD OF CONTROLLER
    public bool isRunningAway;
    private Quaternion targetRotation;
    [SerializeField] private float speed = 10f;
    private Vector3 runDirection;
    [SerializeField] private float xRange = 40f;
    [SerializeField] private float zRange = 40f;
    [SerializeField] private float obstacleCheckDistance = 8f;
    [SerializeField] private float avoidTurnSpeed = 120f;
    [SerializeField] private string obstacleTag = "Obstacle";
    [SerializeField] private float sideRayAngle = 30f;
    
    public PatronSpawner spawner;
    public static int hits = 0;
    public Scorer scorer;
    public int noiseAmount = 15;
    private Lvl2GameManager gameManager;
    void Start()
    {// make sure the scorer is connected here so that the score goes up when patron is shushed
        scorer = FindAnyObjectByType<Scorer>();
        gameManager = FindAnyObjectByType<Lvl2GameManager>();

        if (gameManager != null)
        {
            gameManager.AddPatronNoise(noiseAmount);
        }
    }
    
    void Update()
    {
        if (isRunningAway)
        {
            AvoidObstacle();
            // running away causes patron to run away and also gradually rotate rather than snap rotating
            transform.position += runDirection * speed * Time.deltaTime;
            float turnSpeed = 200f;
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
        }
            // Patron is destroyed once they head beyond a certain range
         if (transform.position.x > xRange ||  transform.position.z > zRange||
             transform.position.x <-xRange || transform.position.z < -zRange)
        {
            if (gameManager != null)
            {
                gameManager.RemovePatronNoise(noiseAmount);
            }
            Destroy(gameObject);
        }
     
    }

    void OnDestroy()
    {
        if (spawner != null)
        {
            spawner.ReducePatronCount();
        }
    }

    public void AvoidObstacle()
    {
        //MATH CONTENT HERE - RAYCASTS (Dot.Product and Angles)
        //if we are not running anywhere we don't need to check anything.
        if (runDirection == Vector3.zero) return;
        
        //Build a ray from the patron position, forward in runDirection
        Ray ray = new Ray(transform.position, runDirection);
        RaycastHit hit;
        RaycastHit rightHit;
        RaycastHit leftHit;
        // Side rays that rotate around the up vector3
        
        Vector3 rightDir = Quaternion.AngleAxis(sideRayAngle, Vector3.up) * runDirection;
        Vector3 leftDir = Quaternion.AngleAxis(-sideRayAngle, Vector3.up) * runDirection;
        Debug.DrawRay(transform.position, rightDir * obstacleCheckDistance, Color.cyan);
        Debug.DrawRay(transform.position, leftDir * obstacleCheckDistance, Color.magenta);
        
        bool hasRightHit = Physics.Raycast(transform.position, rightDir, out rightHit, obstacleCheckDistance);
        bool hasLeftHit = Physics.Raycast(transform.position, leftDir, out leftHit, obstacleCheckDistance);

        if (Physics.Raycast(ray, out hit, obstacleCheckDistance))
        { if (hit.collider != null && hit.collider.CompareTag(obstacleTag))
            {
                Debug.Log("Forward Hit");
                Debug.DrawRay(ray.origin, ray.direction * hit.distance, Color.red);
                //Define a Vector3 that makes the patron move along shelving rather than through it.
                Vector3 desiredDirection = runDirection;
                //If right side is clear, prefer right
                if (!hasRightHit && hasLeftHit)
                {
                    desiredDirection = rightDir;
                }
                //If left side is clear, prefer left
                else if (!hasLeftHit && hasRightHit)
                {
                    desiredDirection = leftDir;
                }
                else if (!hasLeftHit && !hasRightHit)
                {
                    desiredDirection = leftDir;
                }
                else
                {
                    desiredDirection = leftDir;
                }
                //Steer runDirection towards that side
                runDirection = Vector3.RotateTowards(runDirection, desiredDirection.normalized,
                    avoidTurnSpeed * Mathf.Deg2Rad * Time.deltaTime, 0f);
                //Update visual so the patron also turn in the correct direction, linking into lookrotation
                if (runDirection != Vector3.zero)
                {
                    targetRotation = Quaternion.LookRotation(runDirection, Vector3.up);
                }
            }
            else
            {
                Debug.DrawRay(ray.origin, ray.direction * obstacleCheckDistance, Color.green);
            }
        }

        else
        {
            Debug.DrawRay(ray.origin, ray.direction * obstacleCheckDistance, Color.green);
        }
    }
    public void StartRunning(Vector3 direction)
    {

        runDirection = direction.normalized;
        isRunningAway = true;
        // Some fancy maths going on here that causes the rotation of the Patron to be smoother.
        if (runDirection != Vector3.zero)
        {
            targetRotation = Quaternion.LookRotation(runDirection, Vector3.up);
        }
        scorer.AddScore();
    }
}
