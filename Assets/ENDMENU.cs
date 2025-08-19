using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement; // Corrected namespace for SceneManager
public class ENDMENU : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Restart()
    {
        SceneManager.LoadScene("LEVEL");
    }
    public void QuitGame()
    {
        SceneManager.LoadScene("MAINMENU");
    }
}
