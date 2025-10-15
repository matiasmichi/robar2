using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public GameObject MenuPrincipal;
    public GameObject MenuOpciones;
    public IntroTipManager introTipManager;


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
        introTipManager.ShowTipAndLoadScene("Recomendación: Intenta robar desde atras para mayores chances de éxito", "Scene 1");
    }

    public void QuitGame()
    {
        Application.Quit();
    }



}
