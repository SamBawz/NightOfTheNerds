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
    public Canvas canvas;

    private bool UIenabled = false;
    private bool lastState;

    void Update()
    {
        CheckIfPressed();

        if (controller)
        {
            canvas.enabled = UIenabled;
        }
    }

    public void CheckIfPressed()
    {
        InputHelpers.IsPressed(controller.inputDevice, OpenUIButton, out bool isActivated, activationTreshold);
        if (isActivated && lastState != isActivated)
        {
            UIenabled = !UIenabled;
            Debug.Log("switch");
        }

        lastState = isActivated;
    }
}
