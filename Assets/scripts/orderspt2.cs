using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class orderspt2 : MonoBehaviour
{
    public  GameObject garden;//encapsulating objects for additive scene
    public GameObject gardenparent;
    public GameObject store;

    //public GameObject storecamobj;
    public Camera storecam;
    //public GameObject stationcamobj;
    public Camera stationcam;









    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gardenparent = GameObject.Find("gardenparent");
        garden = gardenparent.transform.GetChild(0).gameObject;// first child object

        store = GameObject.Find("store");
        //storecamobj = GameObject.Find("Main Camera");
        //stationcamobj = GameObject.Find("flowerstationCamera");
       // storecam = storecamobj.GetComponent<Camera>();
       // stationcam = stationcamobj.GetComponent<Camera>();

    }

    // Update is called once per frame
    

    public void gotogarden()
    {
        SceneManager.LoadScene(0);
        //Camera.main.enabled = false;//ignore are the commented out code, i was trying to find a way to save the states of the scenes while switching between them, but i havent figured it out yet
        //garden.SetActive(true);
        //garden.GetComponent<Camera>().enabled = true;
       // GameObject.Find("gardencam").GetComponent<Camera>().enabled = true;
        //GameObject.Find("gardencam").GetComponent<AudioListener>().enabled = true;
       // GameObject.Find("gardencam").GetComponent<UniversalAdditionalCameraData>().enabled = true;
        //GameObject.Find("gardencam").GetComponent<movecamera>().enabled = true;

        /*stationcam.GetComponent<Camera>().enabled = false;
        stationcam.GetComponent<AudioListener>().enabled = false;
        stationcam.GetComponent<UniversalAdditionalCameraData>().enabled = false;
        storecam.GetComponent<Camera>().enabled = false;
        storecam.GetComponent<AudioListener>().enabled = false;
        storecam.GetComponent<UniversalAdditionalCameraData>().enabled = false;
        storecam.GetComponent<movecamera>().enabled = false;
        GameObject.Find("store").GetComponent<EventSystem>().enabled = false;
        GameObject.Find("store").SetActive(false);
        store.SetActive(false);*/

        //SceneManager.SetActiveScene(SceneManager.GetSceneByName("garden"));
    }


}
//https://discussions.unity.com/t/how-to-turn-off-scene-without-unloading-it-in-game/776496/2
//https://discussions.unity.com/t/how-to-find-a-prefab-via-script-at-runtime/100580
