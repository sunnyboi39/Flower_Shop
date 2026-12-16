using UnityEngine;
using TMPro;
using UnityEngine.UI;
using static flowerstates;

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
    float feedbacktime=5;
    public TMP_Text seedslable;

    public TMP_Dropdown seedsdrop;
    public TMP_Dropdown flowerdrop;
    int val;

    //resource tracking variables 
    public TMP_Text money;
    
    public static int moneyVal = 100;
    public static int[] seedsVal = {0,0,0,0 };//0-daisies 1-hya 2-black 3-red
    public static int[] flowersVal = { 0, 0, 0, 0 };//0-daisies 1-hya 2-black 3-red

    public FlowerState plantflowerstate;

    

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
        plantflowerstate = FlowerState.Underground;
        clone.GetComponent<pick_flower>().flowerstate = plantflowerstate;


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

            /*if (seedsVal[0] >= 4)
            {
                transform.position = new Vector3(x, -100, z);
                //seedsVal[0] -= 4;
                waitflower();
                ispicked = false;//replace with enum
            }
            else
            {
                feedback.text = "not enough seeds!";
                //feedbacktimer();
            }*/
            plantflowers();




        }
    }
    private void OnMouseExit()
    {
        //ispicked = false;

    }
    void Update()
    {
        if (clone.GetComponent<pick_flower>().flowerstate==FlowerState.Picked)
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
     
        clone.transform.position= new Vector3(x, y, z);
        //place grown enum here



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

    public void plantflowers()
    {
        if (gameObject.name.Contains("daisies"))//0-daisies 1-hya 2-black 3-red
        {
            if (plant_flower.seedsVal[0] >= 4)
            {

                plant_flower.seedsVal[0] -= 4;
                val = plant_flower.seedsVal[0];

                seedsdrop.options[0].text = "Seeds- Daisies: " + plant_flower.seedsVal[0];

                if (seedsdrop.value == 0)
                {
                    seedslable.text = "Seeds- Daisies: " + plant_flower.seedsVal[0];
                }
                transform.position = new Vector3(x, -100, z);
                //seedsVal[0] -= 4;
                waitflower();
                plantflowerstate = FlowerState.Grown;
                clone.GetComponent<pick_flower>().flowerstate = plantflowerstate;
            }
            else
            {
                feedback.text = "Not enough seeds!";

            }
        }
        else if (gameObject.name.Contains("hya"))
        {
            if (plant_flower.seedsVal[1] >= 1)
            {
                plant_flower.seedsVal[1] -= 4;
                val = plant_flower.seedsVal[1];

                seedsdrop.options[1].text = "Seeds- Hyacinth: " + plant_flower.seedsVal[1];

                if (seedsdrop.value == 1)
                {
                    seedslable.text = "Seeds- Hyacinth: " + plant_flower.seedsVal[1];
                }
                transform.position = new Vector3(x, -100, z);
                //seedsVal[0] -= 4;
                waitflower();
                plantflowerstate = FlowerState.Grown;
                clone.GetComponent<pick_flower>().flowerstate = plantflowerstate;


            }
            else
            {
                feedback.text = "Not enough seeds!";

            }
        }
        else if (gameObject.name.Contains("black roses"))
        {
            if (plant_flower.seedsVal[2] >= 4)
            {
                plant_flower.seedsVal[2] -= 4;
                val = plant_flower.seedsVal[2];

                seedsdrop.options[2].text = "Seeds- Black Roses: " + plant_flower.seedsVal[2];

                if (seedsdrop.value == 2)
                {
                    seedslable.text = "Seeds- Black Roses: " + plant_flower.seedsVal[2];
                }
                transform.position = new Vector3(x, -100, z);
                //seedsVal[0] -= 4;
                waitflower();
                plantflowerstate = FlowerState.Grown;
                clone.GetComponent<pick_flower>().flowerstate = plantflowerstate;



            }
            else
            {
                feedback.text = "Not enough seeds!";

            }
        }
        else
        {
            if (plant_flower.seedsVal[3] >= 4)
            {
                plant_flower.seedsVal[3] -= 4;
                val = plant_flower.seedsVal[3];

                seedsdrop.options[3].text = "Seeds- Red Roses: " + plant_flower.seedsVal[3];

                if (seedsdrop.value==3) { seedslable.text = "Seeds- Red Roses: " + plant_flower.seedsVal[3]; }
                transform.position = new Vector3(x, -100, z);
                //seedsVal[0] -= 4;
                waitflower();
                plantflowerstate = FlowerState.Grown;
                clone.GetComponent<pick_flower>().flowerstate = plantflowerstate;
            }
            else
            {
                feedback.text = "Not enough seeds!";

            }

        }
    }
}
//https://discussions.unity.com/t/how-to-access-a-script-on-a-prefab-clone/618462