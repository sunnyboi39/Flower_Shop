using TMPro;
using UnityEngine;

public class flowerstation : MonoBehaviour
{
    public TMP_Text feedback;
    
    public float x;
    public float y;
    public float z;
    GameObject clone;
    GameObject flower;
    public static int flowercounter = 0;//token for moving flower
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void red()
    {
        flower = Resources.Load<GameObject>("SM_Rose_Red_Open");
        clone = Instantiate(flower, new Vector3(x, y, z), Quaternion.identity);
        flowercounter += 1;

    }

    public void black()
    {
        flower = Resources.Load<GameObject>("SM_Rose_Black_Open");
        clone = Instantiate(flower, new Vector3(x, y, z), Quaternion.identity);
        flowercounter += 1;


    }

    public void hys()
    {
        flower = Resources.Load<GameObject>("SM_Hyacinth_PastellBlue_Big");
        Debug.Log(flower);
        clone = Instantiate(flower, new Vector3(x, y, z), Quaternion.identity);
        flowercounter += 1;


    }

    public void daisy()
    {
        flower = Resources.Load<GameObject>("SM_Daisy_Single");
        clone = Instantiate(flower, new Vector3(x, y, z), Quaternion.identity);
        flowercounter += 1;


    }

}
