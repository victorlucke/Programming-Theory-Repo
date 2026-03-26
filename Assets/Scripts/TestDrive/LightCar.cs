using Unity.VisualScripting;
using UnityEditor.ProjectWindowCallback;
using UnityEngine;

// INHERITANCE from Cars
public class LightCar : Cars
{
    [SerializeField] private float burstSpeed;

    // POLYMORPHISM
    protected override void Awake()
    {
        base.Awake();
        burstSpeed = speed * 2;
    }

    void Update()
    {
        SwitchEngine();
        Move();
    }

    // POLYMORPHISM
    protected override void Move()
    {
        if (Input.GetKey(KeyCode.LeftShift))
            speed = burstSpeed;
        else if(Input.GetKeyUp(KeyCode.LeftShift))
            speed = burstSpeed / 2;
        //base.Move(enableDrift);
        base.Move(true);
    }
}
