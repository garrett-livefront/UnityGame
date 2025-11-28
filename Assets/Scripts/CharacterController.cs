using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class CharacterController : MonoBehaviour
{
    #region Inspector exposed variables
    
    public Animator characterAnimator;

    // Placed at the character's feet
    // The 3rd person camera ha the audio listener for 3d sound
    public AudioSource walkingAudioSource;
    
    // the increase in velocity per fixed update
    public float moveSpeed = 20f;

    // max forward velocity
    public float maxSpeed = 10f;
    
    // slows velocity quicker upon releasing W 
    // the brake velocity is this multiplier times the moveSpeed above
    public float brakeMultiplier = 1.5f; 
    
    // slows horizintal velocity upon turns 
    public float lateralDamping = 12f;
    
    // how quickly the character turns left or right when A/D is pressed
    public int turnSpeedDegPerSec = 90;

    #endregion
    
    private Rigidbody characterBody;

    private bool wPressed = false;

    void Awake()
    {
        // grab Ridigbody component from this GameObject
        // can also do this.GetComponent<Rigidbody>();
        characterBody = GetComponent<Rigidbody>();
    }
        
    void Start()
    {
        // freeze XZ rotation to avoid tipping
        characterBody.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
    }

    // Update happens every frame
    void Update()
    { 
        if (Keyboard.current.wKey.isPressed)
        {
            wPressed = true;
            // Set parameter isMoving in animation controller to true
            // to transition from idle to the walking animation
            characterAnimator.SetBool("isMoving", true);
            // Start playing the walking audio
            if (!walkingAudioSource.isPlaying)
            {
                walkingAudioSource.Play();
            }
        } else if (wPressed)
        {
            wPressed = false;
            // Set parameter isMoving in animation controller to false
            // to transition back to the idle animation
            characterAnimator.SetBool("isMoving", false);
            // Stop playing the walking audio
            if (walkingAudioSource.isPlaying)
            {
                walkingAudioSource.Stop();
            }
        }
    }

    // Fixed update happens 60 times a second, or whatever is deemed fixed.
    // Most physics/collision logic should happen here.
    void FixedUpdate()
    {
        // forward movement 
        Vector3 velocity = characterBody.linearVelocity;
        Vector3 flatVelocity = new Vector3(velocity.x, 0f, velocity.z);
        
        if (wPressed)
        {
            // Add forward force for moving
            characterBody.AddForce(transform.forward * moveSpeed, ForceMode.Acceleration);
            
            // cap XZ velocity
            velocity = characterBody.linearVelocity; // re-read after forces
            flatVelocity = new Vector3(velocity.x, 0f, velocity.z);
            
            if (flatVelocity.magnitude > maxSpeed)
            {
                Vector3 cappedFlat = flatVelocity.normalized * maxSpeed;

                characterBody.linearVelocity = new Vector3(
                    cappedFlat.x,
                    velocity.y,   // keep vertical velocity (gravity/jumps)
                    cappedFlat.z
                );
            }
        }
        else if (flatVelocity.magnitude > 0.01f)
        {
            // If the user let go of W, apply a braking force so the character
            // slows down quicker then using friction/gravity
            // (We could potentially play with friction values to improve this)
            float brakeStrength = moveSpeed * brakeMultiplier;
            Vector3 brakeDirection = -flatVelocity.normalized;
            characterBody.AddForce(brakeDirection * brakeStrength, ForceMode.Acceleration);
        }
        
        
        // left and right movement 
        bool aPressed = Keyboard.current.aKey.isPressed;
        bool dPressed = Keyboard.current.dKey.isPressed;

        float turnInput = 0f;
        if (aPressed && !dPressed) turnInput = -1f; // CCW
        if (dPressed && !aPressed) turnInput = 1f;  // CW

        if (turnInput != 0f)
        {
            float yawThisStep = turnInput * turnSpeedDegPerSec * Time.fixedDeltaTime;
            Quaternion delta = Quaternion.Euler(0f, yawThisStep, 0f);
            characterBody.MoveRotation(characterBody.rotation * delta);
        }
        
        
        // apply horizontal drag
        velocity = characterBody.linearVelocity;
        
        // convert world velocity to local space
        Vector3 localVelocity = transform.InverseTransformDirection(velocity);

        // localVelocity.x is sideways velocity, localVelocity.z is forward velocity
        localVelocity.x = Mathf.Lerp(localVelocity.x, 0f, lateralDamping * Time.fixedDeltaTime);
        
        // convert back to world space
        Vector3 newWorldVelocity = transform.TransformDirection(localVelocity);
        
        // keep velocity the same
        newWorldVelocity.y = velocity.y;

        characterBody.linearVelocity = newWorldVelocity;
    }
}
