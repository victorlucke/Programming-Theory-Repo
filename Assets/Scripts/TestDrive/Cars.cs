using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Cars : MonoBehaviour
{
    protected bool drifting;
    protected bool engineOn;
    protected Light FR_HeadLight;
    protected Light FL_HeadLight;

    // ENCAPSULATION
    [SerializeField] private float m_Speed;
    public float speed
    {
        get { return m_Speed; }
        set
        {
            if(value < 0)
                Debug.Log("Speed cant be negative");
            else
                m_Speed = value;
        }
    }

    // ENCAPSULATION
    [SerializeField] private float m_Rotation_Speed;
    public float rotation_Speed
    {
        get { return m_Rotation_Speed; }
        set
        {
            if(value < 0 || value > 200)
                Debug.Log("Rotation Speed cant be negative or higher than 200");
            else
                m_Rotation_Speed = value;
        }
    }

    // ENCAPSULATION
    [SerializeField] private int m_MaxDriftAngle;
    public int maxDriftAngle
    {
        get { return m_MaxDriftAngle; }
        set
        {
            if(value < 0 || value > 360)
                Debug.Log("Max drift angle cant be negative or higher than 360");
            else
                m_MaxDriftAngle = value;
        }
    }

    // ENCAPSULATION
    [SerializeField] private float m_SlowMotionDrift;
    public float slowMotionDrift
    {
        get { return m_SlowMotionDrift; }
        set
        {
            if(value < 0 || value > 1.9f)
                Debug.Log("Slow motion Drift cant be negative or higher than 1.9f");
            else
                m_SlowMotionDrift = value;
        }
    }


    //[SerializeField] protected List<GameObject> Wheels;

    protected virtual void Awake()
    {
        engineOn = false;
        FR_HeadLight = GameObject.Find("FR-HeadLight").GetComponent<Light>();
        FL_HeadLight = GameObject.Find("FL-HeadLight").GetComponent<Light>();
        if(FR_HeadLight != null)
            FR_HeadLight.enabled = false;
        if(FL_HeadLight != null)
            FL_HeadLight.enabled = false;
        speed = 10;
        rotation_Speed = 100;
        maxDriftAngle = 100;
        slowMotionDrift = 1.7f;
    }

    // ABSTRACTION
    /// <summary>
    /// Start the car engine
    /// </summary>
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

    // ABSTRACTION
    /// <summary>
    /// Enable moving the car with WASD if engine is on
    /// </summary>
    protected virtual void Move()
    {
        float verticalInput = Input.GetAxis("Vertical");
        float horizontalInput = Input.GetAxis("Horizontal");
        if (engineOn && verticalInput != 0)
        {
            transform.position += transform.up * verticalInput * m_Speed * Time.deltaTime;

            if (horizontalInput != 0)
                transform.Rotate(-horizontalInput * m_Rotation_Speed * Time.deltaTime, 0, 0);
        }
    }

    // ABSTRACTION
    /// <summary>
    /// Enable moving the car and add drifting mechanics
    /// </summary>
    /// <param name="enableDrift">True or false</param>
    protected virtual void Move(bool enableDrift)
    {
        float verticalInput = Input.GetAxis("Vertical");
        float horizontalInput = Input.GetAxis("Horizontal");

        if (drifting)
        {
            verticalInput = 0;
            horizontalInput = 0;
        }

        if (engineOn && verticalInput != 0)
        {
            transform.position += transform.up * verticalInput * m_Speed * Time.deltaTime;
            Debug.Log(verticalInput);

            if (horizontalInput != 0)
                transform.Rotate(-horizontalInput * m_Rotation_Speed * Time.deltaTime, 0, 0);
            if (enableDrift && verticalInput > 0 && Input.GetKeyDown(KeyCode.Space))
                StartCoroutine(Drifting(horizontalInput));
        }
    }

    // ABSTRACTION
    /// <summary>
    /// Enable moving the car and add drifting mechanics
    /// </summary>
    /// <param name="enableDrift">drift is enabled or not</param>
    /// <param name="driftAngle">the max angle of the drift (max 360 / min 0)</param>
    /// <param name="driftSlowMotion">the amount of speed reduction while drifting (max 1.9f min 0)</param>
    protected virtual void Move(bool enableDrift, int driftAngle, float driftSlowMotion)
    {
        float verticalInput = Input.GetAxis("Vertical");
        float horizontalInput = Input.GetAxis("Horizontal");

        if (enableDrift)
        {
            maxDriftAngle = driftAngle;
            slowMotionDrift = driftSlowMotion;
        }


        if (drifting)
        {
            verticalInput = 0;
            horizontalInput = 0;
        }

        if (engineOn && verticalInput != 0)
        {
            transform.position += transform.up * verticalInput * m_Speed * Time.deltaTime;

            if (horizontalInput != 0)
                transform.Rotate(-horizontalInput * m_Rotation_Speed * Time.deltaTime, 0, 0);
            if (enableDrift && verticalInput > 0 && Input.GetKeyDown(KeyCode.Space))
                StartCoroutine(Drifting(horizontalInput));
        }
    }

    // ABSTRACTION
    IEnumerator Drifting(float horizontalInputDrift)
    {
        Debug.Log("Valores " +Mathf.Sign(-horizontalInputDrift));
        if(horizontalInputDrift > 0.5 || horizontalInputDrift < -0.5)
        {
            for(float i = 0; i < m_MaxDriftAngle; i += Mathf.Abs(horizontalInputDrift) * m_Rotation_Speed * Time.deltaTime)
            {
                transform.Rotate( Mathf.Sign(-horizontalInputDrift) * m_Rotation_Speed * Time.deltaTime, 0, 0);
                transform.position += transform.up * (m_Speed / m_SlowMotionDrift) * Time.deltaTime;
                yield return null; // Wait until the next frame
                drifting = true;
                //Debug.Log("Drifting");
            }
        }

            yield return new WaitForSeconds(0);
            drifting = false;
            //Debug.Log("Finished");
    }
}
