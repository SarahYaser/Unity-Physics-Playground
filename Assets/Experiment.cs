using UnityEngine;
using UnityEngine.SceneManagement;

public class Experiment : MonoBehaviour
{
    public Rigidbody lightBall, heavyBall, smooth, rough;
    public Collider leftRamp, rightRamp;
    public float impulse = 10;

    void Awake()
    {
        ApplyFriction(smooth, leftRamp, .03f);
        ApplyFriction(rough, rightRamp, .85f);
    }

    void ApplyFriction(Rigidbody block, Collider ramp, float amount)
    {
        PhysicMaterial surface = new PhysicMaterial();
        surface.staticFriction = amount;
        surface.dynamicFriction = amount;
        block.GetComponent<Collider>().sharedMaterial = surface;
        ramp.sharedMaterial = surface;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Vector3 push = Vector3.back * impulse;
            lightBall.AddForce(push, ForceMode.Impulse);
            heavyBall.AddForce(push, ForceMode.Impulse);
        }
        if (Input.GetKeyDown(KeyCode.R))
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
