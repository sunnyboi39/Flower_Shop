using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class orders : MonoBehaviour
{
    public float ordertime;//every couple of seconds send an order
    float timecounter = 0;
    GameObject garden;//encapsulating objects for additive scene
    GameObject store;
    GameObject storeparent;

    public TMP_Text feedback;
    public GameObject feedbackobj;

    public GameObject gardencamobj;
    public Camera gardencam;








    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        garden = GameObject.Find("garden");
        store= GameObject.Find("store");

        feedbackobj = GameObject.Find("feedback");
        feedback = feedbackobj.GetComponent<TMP_Text>();

        gardencamobj = GameObject.Find("gardencam");
        gardencam = gardencamobj.GetComponent<Camera>();

        storeparent = GameObject.Find("storeparent");
        //store = storeparent.transform.GetChild(0).gameObject;// first child object
        
       // SceneManager.LoadScene(1);//load store scence
        //store.SetActive(false);

        //store = GameObject.Find("store");

    }

    // Update is called once per frame
    void Update()
    {
        orderloop();
    }

    void orderloop()
    {
        timecounter += Time.deltaTime;
        if (timecounter >= ordertime)
        {
            timecounter = 0;
            Debug.Log("send order");
            feedback.text = "You Have An Order!";
        }
    }

    public void gotostore()
    {
        //Camera.main.enabled = false;
        /*gardencam.GetComponent<Camera>().enabled = false;
        gardencam.GetComponent<AudioListener>().enabled = false;
        gardencam.GetComponent<UniversalAdditionalCameraData>().enabled = false;
        gardencam.GetComponent<movecamera>().enabled = false;
        garden.SetActive(false);
        if (!SceneManager.GetSceneByName("store").isLoaded)
        {
            SceneManager.LoadScene(1, LoadSceneMode.Additive);

        }
        else { 
        store.SetActive(true); 
        }*/
        //store.SetActive(true);
        SceneManager.LoadScene(1);

    }

    /*public void gotogarden()
    {
        Camera.main.enabled = false;
        store.SetActive(false);
        garden.SetActive(true);
    }*/


}
//https://discussions.unity.com/t/how-to-turn-off-scene-without-unloading-it-in-game/776496/2
//https://discussions.unity.com/t/how-to-find-a-prefab-via-script-at-runtime/100580
