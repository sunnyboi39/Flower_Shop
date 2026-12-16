using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

public class pick_flower : MonoBehaviour
{
    public GameObject flower;
    public TMP_Dropdown seedsdrop;
    public TMP_Dropdown flowerdrop;

    public TMP_Text feedback;
    public TMP_Text seedslable;

    GameObject clone;
    float x;
    float y;
    float z;
    string name0;
    int val;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        name0 = gameObject.name;

        x = GameObject.Find(name0).transform.position.x;
        Debug.Log("plantflower obj name: " + name + " plantflower obj xpos: " + x);
        y = GameObject.Find(name0).transform.position.y;
        Debug.Log("plantflower obj name: " + name + "plantflower obj ypos: " + y);
        z = GameObject.Find(name0).transform.position.z;
        Debug.Log("plantflower obj name: " + name + "plantflower obj zpos: " + z);


    }
    void OnMouseOver()
    {
        Debug.Log("update is hover?: " + plant_flower.ispicked);
        if (Input.GetMouseButtonDown(0))// when clicked hide flowers
        {

            transform.position = new Vector3(x, -100, z);
            plant_flower.flowersVal[0] += 4;
            plant_flower.ispicked = true;
            Debug.Log("flowersval: " + plant_flower.flowersVal);






        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    
}
