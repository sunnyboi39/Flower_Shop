using UnityEngine;
using UnityEngine.Rendering.Universal;

public class switchcamera : MonoBehaviour
{
    public GameObject storecamobj;
    public Camera storecam;
    public GameObject stationcamobj;
    public Camera stationcam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        storecamobj = GameObject.Find("Main Camera");
        stationcamobj = GameObject.Find("flowerstationCamera");
        storecam = storecamobj.GetComponent<Camera>();
        stationcam = stationcamobj.GetComponent<Camera>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void tostation()
    {
        stationcam.GetComponent<Camera>().enabled = true;
        stationcam.GetComponent<AudioListener>().enabled = true;
        stationcam.GetComponent<UniversalAdditionalCameraData>().enabled = true;
       


        storecam.GetComponent<Camera>().enabled = false;
        storecam.GetComponent<AudioListener>().enabled =false;
        storecam.GetComponent<UniversalAdditionalCameraData>().enabled =false;
        storecam.GetComponent<movecamera>().enabled = false;
        stationcam.tag = "MainCamera";
        storecam.tag = "othercamera";

    }
    public void Exitstation()
    {
        stationcam.GetComponent<Camera>().enabled = false;
        stationcam.GetComponent<AudioListener>().enabled = false;
        stationcam.GetComponent<UniversalAdditionalCameraData>().enabled = false;


        storecam.GetComponent<Camera>().enabled = true;
        storecam.GetComponent<AudioListener>().enabled = true;
        storecam.GetComponent<UniversalAdditionalCameraData>().enabled = true;
        storecam.GetComponent<movecamera>().enabled = true;
        storecam.transform.position = new Vector3(0, 20, 0);
 
        storecam.tag = "MainCamera";
        stationcam.tag = "othercamera";
        flowerstation.flowercounter += 1;
    }
}
