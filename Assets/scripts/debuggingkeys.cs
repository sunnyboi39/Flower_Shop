using UnityEngine;
using UnityEngine.SceneManagement;

public class debuggingkeys : MonoBehaviour
{
    void FixedUpdate()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        if (Input.GetKey(KeyCode.N))
        {
            SceneManager.LoadScene(getNextScene(currentScene));
        }
        if (Input.GetKey(KeyCode.R))
        {
            SceneManager.LoadScene(0);
        }

    }
    int getNextScene(int scene)
    {
        int nextscene = (scene + 1) % 2;
        return nextscene;
            
    }
}
