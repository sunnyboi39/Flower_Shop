using UnityEngine;

public class movecamera : MonoBehaviour
{
    public float moveSpeed;
    float currentRx;
    float currentRy;
    float currentRz;
    public float height;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.position = new Vector3(0,height,0);
        //transform.rotation = Quaternion.LookRotation(new Vector3(0,0,0), new Vector3(0,-90,0));


    }

    // Update is called once per frame
    void Update()
    {

        currentRx = transform.rotation.x;
        currentRy = transform.rotation.y;
        currentRz = transform.rotation.z;
        if (Input.GetKey(KeyCode.UpArrow))
        {
            //currentR.SetLookRotation(Camera.main.transform.forward);
            transform.position = transform.position + (Camera.main.transform.forward * moveSpeed);//get vector of where the camera is facing and move foward inthat direction by magnitude of choice

        }

        if (Input.GetKey(KeyCode.DownArrow))
        {
            transform.position = transform.position + (Camera.main.transform.forward * -moveSpeed);

        }

        if (Input.GetKey(KeyCode.RightArrow))//turning head to the right, for some reason the x and y axis for rotaion is flipped, idk why maybe it was the way a built my scene
        {

            transform.Rotate(Camera.main.transform.up*moveSpeed, Space.Self);
   


        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            //transform.rotation =Quaternion.Slerp(transform.rotation,  Quaternion.Euler(new Vector3(transform.rotation.x, transform.rotation.y+moveSpeed, transform.rotation.z)),1f);
            transform.Rotate(Camera.main.transform.up * -moveSpeed, Space.Self);
        }

      /*?*if (Input.GetKey(KeyCode.W)) { 

            transform.Rotate(new Vector3(1 * -moveSpeed, 0,0));



        }
        if (Input.GetKey(KeyCode.S))
        {
            //transform.rotation =Quaternion.Slerp(transform.rotation,  Quaternion.Euler(new Vector3(transform.rotation.x, transform.rotation.y+moveSpeed, transform.rotation.z)),1f);
            transform.Rotate(new Vector3(1 * moveSpeed, 0,0));
        }*/

    }

}
//https://www.geeksforgeeks.org/c-sharp/input-handling-keyboard-mouse-in-unity/
