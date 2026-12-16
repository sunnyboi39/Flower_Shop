using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class plant_flower : MonoBehaviour
{

    public GameObject flower;
    GameObject clone;
    float x;
    float y;
    float z;
    public float growthtime;// the time it takes for flower to grow. once the time is up flowers will appear
    string name0;
    bool timerstarted = false;// trigger the timer for flower to grow
    public static bool ispicked = true;
    float timetracker = 0;
    public TMP_Text feedback;
    float feedbacktime=2;
    
    //resource tracking variables 
    public TMP_Text money;
    public TMP_Dropdown seeds;
    public TMP_Dropdown flowers;
    public static int moneyVal = 100;
    public static int[] seedsVal = {0,0,0,0 };//0-daisies 1-hya 2-black 3-red
    public static int[] flowersVal = { 0, 0, 0, 0 };//0-daisies 1-hya 2-black 3-red

    void Start()
    {
        money.text = "Money: " + moneyVal;
        name0 = gameObject.name;
       
        x = GameObject.Find(name0).transform.position.x;
        Debug.Log("plantflower obj name: " + name+ " plantflower obj xpos: " + x);
        y = GameObject.Find(name0).transform.position.y;
        Debug.Log("plantflower obj name: " + name + "plantflower obj ypos: " + y);
        z = GameObject.Find(name0).transform.position.z;
        Debug.Log("plantflower obj name: " + name + "plantflower obj zpos: " + z);

        clone = Instantiate(flower, new Vector3(x, -100, z), Quaternion.identity);
        Debug.Log("plantflower obj name: " + clone.name + "plantflower obj xpos: " + clone.transform.position.x);
        Debug.Log("plantflower obj name: " + clone.name + "plantflower obj ypos: " + clone.transform.position.y);
        Debug.Log("plantflower obj name: " + clone.name + "plantflower obj zpos: " + clone.transform.position.z);

    }

    // Update is called once per frame
    void OnMouseEnter()//using on mouse enter instead of on mouse over so timerStarted stays true
    {
        Debug.Log("begin mouse enter is hover?: " + ispicked);
       
    }
    void OnMouseOver()
    {
        Debug.Log("update is hover?: " + ispicked);
        if (Input.GetMouseButtonDown(0))// when clicked delete button and replace with plants after some time
        {

            if (seedsVal[0] >= 4)
            {
                transform.position = new Vector3(x, -100, z);
                seedsVal[0] -= 4;
                waitflower();
                ispicked = false;
            }
            else
            {
                feedback.text = "not enough seeds!";
                //feedbacktimer();
            }




        }
    }
    private void OnMouseExit()
    {
        //ispicked = false;

    }
    void Update()
    {
        if (ispicked == true)
        {
            transform.position = new Vector3(x, y, z);
        }

        money.text = "Money: " + moneyVal;
        if (feedback.text != "")
        {
            feedbacktimer();
        }
    }
    void flowerInstantiator()
    {
        Debug.Log("flower instantiator started");
        /*timerstarted = true;
        timetracker += Time.deltaTime;
            
        if (timetracker >= growthtime)
        {
            clone = Instantiate(flower, new Vector3(x, y, z), Quaternion.identity);
            Debug.Log("plantflower obj name: " + clone.name + "plantflower obj xpos: " + clone.transform.position.x);
            Debug.Log("plantflower obj name: " + clone.name + "plantflower obj ypos: " + clone.transform.position.y);
            Debug.Log("plantflower obj name: " + clone.name + "plantflower obj zpos: " + clone.transform.position.z);
            timerstarted = false;
            timetracker = 0;

        }*/
        clone.transform.position= new Vector3(x, y, z);



    }
   
   void waitflower()
   {
        Debug.Log("waitflower called");
        ispicked = false;

        if (!IsInvoking(nameof(flowerInstantiator))){//
            Invoke(nameof(flowerInstantiator), growthtime);
        }

    }

    void feedbackclear()
    {
        
        feedback.text = "";
        
    }
    public void feedbacktimer()
    {
        if (!IsInvoking(nameof(feedbackclear))){
            Invoke(nameof(feedbackclear), feedbacktime);
        }
    }
}
