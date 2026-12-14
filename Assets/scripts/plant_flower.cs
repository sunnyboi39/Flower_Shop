using UnityEngine;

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
    bool ishover = false;
    float timetracker = 0;
    void Start()
    {
        name0 = gameObject.name;
       
        x = GameObject.Find(name0).transform.position.x;
        Debug.Log("plantflower obj name: " + name+ " plantflower obj xpos: " + x);
        y = GameObject.Find(name0).transform.position.y;
        Debug.Log("plantflower obj name: " + name + "plantflower obj ypos: " + y);
        z = GameObject.Find(name0).transform.position.z;
        Debug.Log("plantflower obj name: " + name + "plantflower obj zpos: " + z);



    }

    // Update is called once per frame
    void OnMouseEnter()//using on mouse enter instead of on mouse over so timerStarted stays true
    {
        ishover = true;
        Debug.Log("begin mouse enter is hover?: " + ishover);
       
    }
    void OnMouseOver()
    {
        Debug.Log("update is hover?: " + ishover);
        if (Input.GetMouseButtonDown(0))// when clicked delete button and replace with plants after some time
        {

            transform.position = new Vector3(x,-100,z);
            waitflower();
            
 

        }
    }
    private void OnMouseExit()
    {
        ishover = false;

    }
    void Update()
    {
 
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

        clone = Instantiate(flower, new Vector3(x, y, z), Quaternion.identity);
        Debug.Log("plantflower obj name: " + clone.name + "plantflower obj xpos: " + clone.transform.position.x);
        Debug.Log("plantflower obj name: " + clone.name + "plantflower obj ypos: " + clone.transform.position.y);
        Debug.Log("plantflower obj name: " + clone.name + "plantflower obj zpos: " + clone.transform.position.z);
        Destroy(GameObject.Find(name0));
    }
   
   void waitflower()
   {
        Debug.Log("waitflower called");
        if (!IsInvoking(nameof(flowerInstantiator))){
            Invoke(nameof(flowerInstantiator), growthtime);
        }

    }
}
