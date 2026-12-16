using UnityEngine;

public class moveflower : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float moveSpeed;
    int movetoken;
    void Start()
    {
        movetoken = flowerstation.flowercounter;
    }

    // Update is called once per frame
    void Update()
    {
        if (movetoken == flowerstation.flowercounter)
        {
            if (Input.GetKey(KeyCode.LeftArrow))
            {

                transform.Rotate(new Vector3(0, 0, -1 * moveSpeed), Space.World);
            }

            if (Input.GetKey(KeyCode.RightArrow))
            {

                transform.Rotate(new Vector3(0, 0, 1 * moveSpeed), Space.World);
            }

            if (Input.GetKey(KeyCode.DownArrow))
            {

                transform.Rotate(new Vector3(0, -1 * moveSpeed,0), Space.World);
            }

            if (Input.GetKey(KeyCode.UpArrow))
            {

                transform.Rotate(new Vector3(0,1 * moveSpeed,0), Space.World);
            }
        }
    }

    
}
