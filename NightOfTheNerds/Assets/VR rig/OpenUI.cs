using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.UI;

public class OpenUI : MonoBehaviour
{
    public InputHelpers.Button OpenUIButton;
    public float activationTreshold = 0.1f;
    public XRController controller;
    public Canvas mainCanvas;
    public Canvas optionsUI;

    private bool UIenabled = false;
    private bool lastState;

    private void Start()
    {
        EnableOrDisableCanvasses();
    }

    void Update()
    {
        CheckIfPressed();

    }

    public void CheckIfPressed()
    {
        InputHelpers.IsPressed(controller.inputDevice, OpenUIButton, out bool isActivated, activationTreshold);
        if (isActivated && lastState != isActivated)
        {
            UIenabled = !UIenabled;
            EnableOrDisableCanvasses();
            Debug.Log("switch");
        }
        lastState = isActivated;
    }

    public void EnableOrDisableCanvasses()
    {
        optionsUI.enabled = false;
        mainCanvas.enabled = UIenabled;
    }

}
