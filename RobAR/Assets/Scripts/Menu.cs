using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject MenuPrincipal;
    public GameObject MenuOpciones;


    public void OpenOpcionesPanel()
    {
        MenuPrincipal.SetActive(false);
        MenuOpciones.SetActive(true);

    }

    public void OpenPrincipalPanel()
    {
        MenuPrincipal.SetActive(true);
        MenuOpciones.SetActive(false);

    }



    public void PlayGame()
    {
        SceneManager.LoadScene("Scene 1");
    }

    public void QuitGame()
    {
        Application.Quit();
    }



}
