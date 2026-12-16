using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class orders : MonoBehaviour
{
    public float ordertime;//every couple of seconds send an order
    float timecounter = 0;
    GameObject garden;

    public TMP_Text feedback;
    public GameObject feedbackobj;
   
    






    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        garden = GameObject.Find("garden");
        feedbackobj = GameObject.Find("feedback");
        feedback = feedbackobj.GetComponent<TMP_Text>();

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
        garden.SetActive(false);
        Camera.main.enabled = false;
        SceneManager.LoadScene(1,LoadSceneMode.Additive );
    }

   

}
//https://discussions.unity.com/t/how-to-turn-off-scene-without-unloading-it-in-game/776496/2
//https://discussions.unity.com/t/how-to-find-a-prefab-via-script-at-runtime/100580
