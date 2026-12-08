using UnityEngine;

public class SunriseAndSunset : MonoBehaviour
{
    // making diectional light rotate in a full circle in a certain amount of time
    //public GameObject sun;
    public float daytime;// amount of time a day will last in seconds
    int shortHand = 0;//hour of the day
    int longHand = 0;//minute of the hour
    float timepast = 0;
    float frametime = 0; //storing delta time
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()

    {
        sunTimer();
    }

    void sunTimer() {
        float time = daytime / 24;
        int hour = Mathf.FloorToInt(time);
        int minute = Mathf.FloorToInt((time - hour) * 60);
        float xInc = 360 / daytime;// for moving the sun a set amount of degrees every second
        float sunx = transform.rotation.x;
        float suny = transform.rotation.y;
        float sunz = transform.rotation.z;
        frametime = Time.deltaTime;
        Debug.Log("frame time sunrise sunset: "+ frametime);
        //transform.rotation = Quaternion.LookRotation(new Vector3(sunx+(xInc*frametime),suny,sunz), new Vector3(0,0,0));
        transform.Rotate(Vector3.up*daytime);
        timepast += frametime;
       /* if(timepast> daytime)
        {
            transform.rotation = Quaternion.LookRotation(new Vector3(0, 0, 0), new Vector3(0, 0, 0));
            timepast = 0;

        }*/





    }
}
//for quarternion: https://youtu.be/RQHG_Tv9vzA?is=s0f-E01cfHMs5KnQ 
