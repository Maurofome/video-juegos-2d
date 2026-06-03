using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneController : MonoBehaviour
{
    public bool CLICK_LOAD_GAME;
    public string CLICK_SCENE_NAME;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (CLICK_LOAD_GAME)
        {
            if (Input.anyKeyDown)
            {
                if (string.IsNullOrEmpty(CLICK_SCENE_NAME) == false)
                {
                    SceneManager.LoadScene(CLICK_SCENE_NAME);
                }
                else
                {
                    SceneManager.LoadScene("Juego");
                }
            }
        }
    }

    public void cargarMenu()
    {
        SceneManager.LoadScene("MENU");
    }

    public void cargarCredito()
    {
        SceneManager.LoadScene("CREDITOS");
    }

    public void cargarJuego()
    {
        SceneManager.LoadScene("JUEGO");
    }

    public void cargarInstrucciones()
    {
        SceneManager.LoadScene("INSTRUCCIONES");
    }
}
