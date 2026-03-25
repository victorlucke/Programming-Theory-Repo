using Unity.VisualScripting;
using UnityEditor.ProjectWindowCallback;
using UnityEngine;

public class LightCar : Cars
{
    [SerializeField] private float burstSpeed;

    protected override void Awake()
    {
        base.Awake();
        burstSpeed = speed * 2;
    }

    void Update()
    {
        SwitchEngine();
        Move();
        Debug.Log(Input.GetAxis("Horizontal"));
        Drift();
    }

    protected override void Move()
    {
        if (Input.GetKey(KeyCode.LeftShift))
            speed = burstSpeed;
        else if(Input.GetKeyUp(KeyCode.LeftShift))
            speed = burstSpeed / 2;
        base.Move();
    }
}
