using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class Cars : MonoBehaviour
{
    [SerializeField] public float speed = 10;
    [SerializeField] protected float rotationSpeed = 100;
    protected bool engineOn;
    [SerializeField] protected Light FR_HeadLight;
    [SerializeField] protected Light FL_HeadLight;
    //[SerializeField] protected List<GameObject> Wheels;

    protected virtual void Awake()
    {
        engineOn = false;
        FR_HeadLight = GameObject.Find("FR-HeadLight").GetComponent<Light>();
        FL_HeadLight = GameObject.Find("FL-HeadLight").GetComponent<Light>();
        FR_HeadLight.enabled = false;
        FL_HeadLight.enabled = false;
        speed = 10;
        rotationSpeed = 100;
    }


    protected void SwitchEngine()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            engineOn = !engineOn;
            if(FR_HeadLight != null)
                FR_HeadLight.enabled = !FR_HeadLight.enabled;
            if(FL_HeadLight != null)
                FL_HeadLight.enabled = !FL_HeadLight.enabled;
        }
    }

    protected virtual void Move()
    {
        float verticalInput = Input.GetAxis("Vertical");
        float horizontalInput = Input.GetAxis("Horizontal");
        if (engineOn && verticalInput != 0)
        {
            transform.position += transform.up * verticalInput * speed * Time.deltaTime;

            if (engineOn && horizontalInput != 0)
                transform.Rotate(-horizontalInput * rotationSpeed * Time.deltaTime, 0, 0);
        }
    }

    protected virtual void Drift()
    {
        
        float horizontalInput = Input.GetAxis("Horizontal");
        if (horizontalInput != 0 && Input.GetKeyDown(KeyCode.F))
            for(float i = 0; i < 30; i++)
            {
                transform.Rotate(horizontalInput * rotationSpeed * Time.deltaTime, 0, 0);
                i += 1 * Time.deltaTime;
            }
        // Quaternion turn = Quaternion.Euler(0f, horizontalInput * rotationSpeed * Time.fixedDeltaTime, 0f);
        // carRigidyBody.MoveRotation(carRigidyBody.rotation * turn);
        // if(horizontalInput < 0)
        // {
        //     Wheels[0].transform.localRotation = Quaternion.Euler(120,0,0);
        // }
        // else if(horizontalInput > 0)
        // {
        //     Wheels[0].transform.localRotation = Quaternion.Euler(60,0,0);
        // }
        // else
        // {
        //     Wheels[0].transform.localRotation = Quaternion.Euler(90,0,0);
        // }
    }
}
