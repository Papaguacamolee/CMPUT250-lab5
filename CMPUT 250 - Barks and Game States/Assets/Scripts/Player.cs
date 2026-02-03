using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : AnimatedEntity
{
    [Header("Movement Settings")]
    //Current Spaceship Velocity
    private Vector3 velocity, acceleration, prevPosition;

    //Acceleration and max velocity (set by students)
    public float accelerationDelta = 3, maxAcceleration = 3.5f, maxVelocity = 5, inertia = 10f;

    private float xBound = 8f, yBound = 8f, minVelocity = 0.2f, bounceBack = 0.5f;

    [Header("Animation Settings")]
    public float Speed = 2f;
    public Sprite idleUp, idleRight, idleDown, idleLeft;
    public List<Sprite> upWalkCycle, rightWalkCycle, downWalkCycle, leftWalkCycle;
    private Vector3 _priorPosition;
    private int _direction = -1;//0 is up, 1 is right, 2 is down, 3 is left
    private float minDiff = 0.0001f;


    [Header("Game State")]
    public string currGameState = "Default";



    // Start is called before the first frame update
    void Start()
    {
        _direction = 1;
        sr.flipX = false;
        sr.sprite = idleRight;
        DefaultAnimationCycle = rightWalkCycle;
        //Application.targetFrameRate = 30;
        _priorPosition = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        bool buttonPressed = false;
        Vector3 direction = Vector3.zero;
        //Going Left
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            direction += Vector3.left;
            buttonPressed = true;
        }
        //Going Down
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            direction += Vector3.right;
            buttonPressed = true;
        }

        if (!buttonPressed)
        {
            //Decrease velocity if not actively pressed
            if (velocity.magnitude > 0)
            {
                velocity -= velocity.normalized * inertia * Time.deltaTime;
            }

            if (velocity.magnitude < minVelocity)
            {
                velocity = Vector3.zero;
            }

            acceleration = Vector3.zero;
        }
        else
        {
            acceleration += direction * accelerationDelta * Time.deltaTime;

            if (acceleration.magnitude > maxAcceleration)
            {
                acceleration.Normalize();
                acceleration *= maxAcceleration;
            }

            //Increase Velocity according to acceleration
            velocity += acceleration * Time.deltaTime;
        }

        //Ensure we stay within maxVelocity
        if (velocity.magnitude > maxVelocity)
        {
            velocity.Normalize();
            velocity *= maxVelocity;
        }

        Vector3 newPosition = transform.position + Time.deltaTime * velocity;

        //Ensure we stay within bounds
        if (newPosition.x > xBound)
        {
            newPosition.x = xBound;
            velocity.x *= -1 * bounceBack;//Bounce back      
        }
        else if (newPosition.x < -1 * xBound)
        {
            newPosition.x = -1 * xBound;
            velocity.x *= -1 * bounceBack;//Bounce back
        }

        if (newPosition.y > yBound)
        {
            newPosition.y = yBound;
            velocity.y *= -1 * bounceBack;//Bounce back      
        }
        else if (newPosition.y < -1 * yBound)
        {
            newPosition.y = -1 * yBound;
            velocity.y *= -1 * bounceBack;//Bounce back
        }

        //Set position
        transform.position = newPosition;
        prevPosition = transform.position;


        ////Animation Update based on movement
        if ((transform.position.x - _priorPosition.x) > minDiff)
        {
            //Moving right
            if (_direction != 1)
            {
                _direction = 1;
                sr.flipX = false;
                DefaultAnimationCycle = rightWalkCycle;
            }
        }
        else if ((_priorPosition.x - transform.position.x) > minDiff)
        {
            //Moving left
            if (_direction != 3)
            {

                _direction = 3;
                sr.flipX = true;
                DefaultAnimationCycle = rightWalkCycle;               
            }
        }

        //Animation Handling!
        //if (velocity.magnitude > minDiff)
        //{
        //    AnimationUpdate();//Animate if moving
        //}
        //else
        //{//Pick idle sprite if not moving
        //    if (_direction == 1)
        //    {
        //        sr.sprite = idleRight;
        //        sr.flipX = false;
        //    }

        //    else if (_direction == 3)
        //    {
        //        sr.sprite = idleRight;
        //        sr.flipX = true;
        //    }

        //}
        _priorPosition = transform.position;
    }


    public void SetGameState(string gameState)
    {
        currGameState = gameState;
    }

    public string GetGameState()
    {
        return currGameState;
    }

}

