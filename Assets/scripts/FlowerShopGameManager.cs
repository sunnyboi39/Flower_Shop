using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    //resource tracking variables 
    
    public static GameManager Instance { get; private set; }
    public TMP_Text money;
    public TMP_Dropdown seeds;
    public TMP_Dropdown flowers;
   // public static int moneyVal = 100;
    //public static int seedsVal = 0;
    //public static int flowersVal = 0;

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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
