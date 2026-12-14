using UnityEngine;

public class plant_flower : MonoBehaviour
{

    public GameObject flower;
    GameObject clone;
    float x;
    float y;
    float z;
    string name;
    void Start()
    {
        name = gameObject.name;
       
        x = GameObject.Find(name).transform.position.x;
        Debug.Log("plantflower obj name: " + name+ " plantflower obj xpos: " + x);
        y = GameObject.Find(name).transform.position.y;
        Debug.Log("plantflower obj name: " + name + "plantflower obj ypos: " + y);
        z = GameObject.Find(name).transform.position.z;
        Debug.Log("plantflower obj name: " + name + "plantflower obj zpos: " + z);



    }

    // Update is called once per frame
    void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0))// when clicked delete button and replace with plants after some time
        {
    
            Destroy(GameObject.Find(name));
            clone = Instantiate(flower, new Vector3(x,y,z), Quaternion.identity);
            Debug.Log("plantflower obj name: " + clone.name + "plantflower obj xpos: " + clone.transform.position.x);
            Debug.Log("plantflower obj name: " + clone.name + "plantflower obj ypos: " + clone.transform.position.y);
            Debug.Log("plantflower obj name: " + clone.name + "plantflower obj zpos: " + clone.transform.position.z);


        }
    }
}
