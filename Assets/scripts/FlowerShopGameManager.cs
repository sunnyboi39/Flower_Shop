using TMPro;
using UnityEngine;
using static Unity.VisualScripting.Member;

public class GameManager : MonoBehaviour
{
    //resource tracking variables 
    
    public static GameManager Instance { get; private set; }
    public AudioClip music;
    AudioSource source;
    public GameObject moneyobj;
    public TMP_Text money;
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

    private void Awake()
    {
        if(Instance !=null && Instance != this)// so there isn't any copies of this script running
        {
            Destroy(gameObject);
            return;

        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    

    
    
    void Start()
    {
       /* flowerdropobj = GameObject.Find("flowers");
        flowerdrop = flowerdropobj.GetComponent<TMP_Dropdown>();

        seedsdropobj = GameObject.Find("Seeds");
        seedsdrop = flowerdropobj.GetComponent<TMP_Dropdown>();



        flowerlableobj = GameObject.Find("Labelflowers");
        flowerlable = flowerlableobj.GetComponent<TMP_Text>();

        seedslableobj = GameObject.Find("Labelseeds");
        seedslable = seedslableobj.GetComponent<TMP_Text>();

        feedbackobj = GameObject.Find("feedback");
        feedback = feedbackobj.GetComponent<TMP_Text>();

        moneyobj = GameObject.Find("money");
        money = moneyobj.GetComponent<TMP_Text>();*/

        source = gameObject.AddComponent<AudioSource>();
        source.clip = music;
        source.loop = true;
        source.playOnAwake = true;
        source.Play();


    }

    // Update is called once per frame
  /*  void Update()
    {
        money.text = "Money: " + plant_flower.moneyVal;

        
        
        if (flowerdrop.value == 2)
        {
            flowerlable.text = "Flowers- Black Roses: " + plant_flower.flowersVal[2];
        }

        if (flowerdrop.value == 0)
        {
            flowerlable.text = "Flowers- Daisies: " + plant_flower.flowersVal[0];
        }

        if (flowerdrop.value == 1)
        {
            flowerlable.text = "Flowers- Hyacinth: " + plant_flower.flowersVal[1];
        }

        if (flowerdrop.value == 3)
        {
            flowerlable.text = "Flowers- Red Roses: " + plant_flower.flowersVal[3];
        }



        if (seedsdrop.value == 2)
        {
            seedslable.text = "Seeds- Black Roses: " + plant_flower.seedsVal[2];
        }

        if (seedsdrop.value == 0)
        {
            seedslable.text = "Seeds- Daisies: " + plant_flower.seedsVal[0];
        }

        if (seedsdrop.value == 1)
        {
            seedslable.text = "Seeds- Hyacinth: " + plant_flower.seedsVal[1];
        }

        if (seedsdrop.value == 3)
        {
            seedslable.text = "Seeds- Red Roses: " + plant_flower.seedsVal[3];
        }






        seedsdrop.options[1].text = "Seeds- Hyacinth: " + plant_flower.seedsVal[1];
        seedsdrop.options[0].text = "Seeds- Daisies: " + plant_flower.seedsVal[0];
        seedsdrop.options[2].text = "Seeds- Black Roses: " + plant_flower.seedsVal[2];
        seedsdrop.options[3].text = "Seeds- Red Roses: " + plant_flower.seedsVal[3];


        flowerdrop.options[0].text = "Flowers- Daisies: " + plant_flower.flowersVal[0];
        flowerdrop.options[1].text = "Flowers- Hyacinth: " + plant_flower.flowersVal[1];
        flowerdrop.options[2].text = "Flowers- Black Roses: " + plant_flower.flowersVal[2];
        flowerdrop.options[3].text = "Flowers- Red Roses: " + plant_flower.flowersVal[3];
    }*/



}
