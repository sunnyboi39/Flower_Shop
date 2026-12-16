using TMPro;
using UnityEngine;

public class buyseeds : MonoBehaviour
{
    public TMP_Dropdown seedsdrop;
    public TMP_Text money;
    public TMP_Text feedback;
    int val;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void buySeeds()
    {
        if (seedsdrop.value==0)//0-daisies 1-hya 2-black 3-red
        {
            if (plant_flower.moneyVal>=3)
            {
                plant_flower.moneyVal -= 3;
                val = plant_flower.seedsVal[0];
                plant_flower.seedsVal[0]=val+ 4;
                seedsdrop.options[0].text = "Seeds- Daisies: " + plant_flower.seedsVal[0];

            }
            else
            {
                feedback.text = "Not enough money!";
                plant_flower feedback1 = GameObject.Find("feedback").GetComponent<plant_flower>();
                feedback1.feedbacktimer();
            }
        } else if (seedsdrop.value == 1)
        {
            if (plant_flower.moneyVal >= 6)
            {
                plant_flower.moneyVal -= 6;
                val = plant_flower.seedsVal[1];
                plant_flower.seedsVal[1] = val + 4;
                seedsdrop.options[1].text = "Seeds- Hyacinth: " + plant_flower.seedsVal[1];

            }
            else
            {
                feedback.text = "Not enough money!";
               // plant_flower feedback1 = GameObject.Find("feedback").GetComponent<plant_flower>();
                //feedback1.feedbacktimer();
            }
        }
        else if (seedsdrop.value == 2)
        {
            if (plant_flower.moneyVal >= 5)
            {
                plant_flower.moneyVal -= 5;
                val = plant_flower.seedsVal[2];
                plant_flower.seedsVal[2] = val + 4;
                seedsdrop.options[2].text = "Seeds- Black Roses: " + plant_flower.seedsVal[2];


            }
            else
            {
                feedback.text = "Not enough money!";
                plant_flower feedback1 = GameObject.Find("feedback").GetComponent<plant_flower>();
                feedback1.feedbacktimer();
            }
        }
        else{
            if (plant_flower.moneyVal >= 4)
            {
                plant_flower.moneyVal -= 4;
                val = plant_flower.seedsVal[3];
                plant_flower.seedsVal[3] = val+ 4;
                seedsdrop.options[3].text = "Seeds- Red Roses: " + plant_flower.seedsVal[3];

            }
            else
            {
                feedback.text = "Not enough money!";
                plant_flower feedback1 = GameObject.Find("feedback").GetComponent<plant_flower>();
                feedback1.feedbacktimer();
            }
        }
    }
}
