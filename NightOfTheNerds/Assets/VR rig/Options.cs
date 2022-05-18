using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Options : MonoBehaviour
{
    public Canvas mainUI;
    public Canvas optionsUI;

    private bool optionsScreenEnabled = false;

    private void Start()
    {
        optionsUI.enabled = false;
    }
    public void OpenOptionsUI()
    {
        optionsUI.enabled = mainUI.enabled;
        mainUI.enabled = !optionsUI.enabled;    
    }

}