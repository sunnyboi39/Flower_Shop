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
        Debug.Log("plantflower obj name: "+name);
        x = GameObject.Find(name).transform.position.x;
        y = GameObject.Find(name).transform.position.y;
        z = GameObject.Find(name).transform.position.z;


    }

    // Update is called once per frame
    void OnMouseOver()
    {
        if (Input.GetMouseButtonDown(0))// when clicked delete button and replace with plants after some time
        {
    
            Destroy(GameObject.Find(name));
            clone = Instantiate(flower, new Vector3(x,y,z), Quaternion.identity);

        }
    }
}
