using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class pick_flower : MonoBehaviour
{
    public GameObject flower;
    public GameObject seedsdropobj;
    public TMP_Dropdown seedsdrop;
    public GameObject flowerdropobj;
    public TMP_Dropdown flowerdrop;

    public TMP_Text feedback;
    public GameObject feedbackobj;



    public TMP_Text seedslable;
    public GameObject seedslableobj;

    public TMP_Text flowerlable;
    public GameObject flowerlableobj;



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
        flowerdropobj = GameObject.Find("flowers");
        flowerdrop = flowerdropobj.GetComponent<TMP_Dropdown>();

        seedsdropobj = GameObject.Find("Seeds");
        seedsdrop = flowerdropobj.GetComponent<TMP_Dropdown>();

       

        flowerlableobj = GameObject.Find("Labelflowers");
        flowerlable = flowerlableobj.GetComponent<TMP_Text>();

        seedslableobj = GameObject.Find("Labelseeds");
        seedslable = seedslableobj.GetComponent<TMP_Text>();

        feedbackobj = GameObject.Find("feedback");
        feedback = feedbackobj.GetComponent<TMP_Text>();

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

            pickflowers();






        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
    void pickflowers()

    {
        Debug.Log("pick flowers flower state: "+ flowerstates.flowerstate);
        if (gameObject.name.Contains("daisy")&& (flowerstates.flowerstate == flowerstates.FlowerState.Grown))//0-daisies 1-hya 2-black 3-red
        {
            plant_flower.flowersVal[0] += 4;
            val = plant_flower.flowersVal[0];

            flowerdrop.options[0].text = "Flowers- Daisies: " + plant_flower.flowersVal[0];

            if (flowerdrop.value == 0)
            {
                flowerlable.text = "Flowers- Daisies: " + plant_flower.flowersVal[0];
            }
            transform.position = new Vector3(x, -100, z);

            flowerstates.flowerstate = flowerstates.FlowerState.Picked;




        }
        else if (gameObject.name.Contains("hya") && flowerstates.flowerstate == flowerstates.FlowerState.Grown)//0-daisies 1-hya 2-black 3-red
        {
            plant_flower.flowersVal[1] += 4;
            val = plant_flower.flowersVal[1];

            flowerdrop.options[1].text = "Flowers- Hyacinth: " + plant_flower.flowersVal[1];

            if (flowerdrop.value == 1)
            {
                flowerlable.text = "Flowers- Hyacinth: " + plant_flower.flowersVal[1];
            }
            transform.position = new Vector3(x, -100, z);

            flowerstates.flowerstate = flowerstates.FlowerState.Picked;




        }
        else if (gameObject.name.Contains("black rose") && flowerstates.flowerstate == flowerstates.FlowerState.Grown)//0-daisies 1-hya 2-black 3-red
        {
            plant_flower.flowersVal[2] += 4;
            val = plant_flower.flowersVal[2];

            flowerdrop.options[2].text = "Flowers- Black Roses: " + plant_flower.flowersVal[2];

            if (flowerdrop.value == 2)
            {
                flowerlable.text = "Flowers- Black Roses: " + plant_flower.flowersVal[2];
            }
            transform.position = new Vector3(x, -100, z);

            flowerstates.flowerstate = flowerstates.FlowerState.Picked;




        }
        else if (gameObject.name.Contains("red rose") && flowerstates.flowerstate == flowerstates.FlowerState.Grown)//0-daisies 1-hya 2-black 3-red
        {
            plant_flower.flowersVal[3] += 4;
            val = plant_flower.flowersVal[3];

            flowerdrop.options[3].text = "Flowers- Red Roses: " + plant_flower.flowersVal[3];

            if (flowerdrop.value == 3)
            {
                flowerlable.text = "Flowers- Red Roses: " + plant_flower.flowersVal[3];
            }
            transform.position = new Vector3(x, -100, z);

            flowerstates.flowerstate = flowerstates.FlowerState.Picked;




        }
        else
        {
            transform.position = new Vector3(x, -100, z);

            feedback.text = "The flowers have gone bad!";
        }







    }
}
    

