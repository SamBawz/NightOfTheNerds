using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class LocomotionController : MonoBehaviour
{

    public XRController leftTeleportRay;
    public XRController rightTeleportRay;
    public XRController leftInteractionRay;
    public XRController rightInteractionRay;
    public InputHelpers.Button teleportActivationButton;
    public InputHelpers.Button interactActivationButton;

    public float activationTreshold = 0.1f;

    private bool holdingRight = false;
    private bool holdingLeft = false;


    void Update()
    {
        LeftRay();
        RightRay();
    }

    public void HandleSelectionRight()
    {
        holdingRight = !holdingRight;
        rightInteractionRay.gameObject.SetActive(!holdingRight);
        Debug.Log("Right:" + holdingRight);
    }

    public void RightRay()
    {

        if (rightInteractionRay)
        {
            if (!holdingRight)
            {
                rightInteractionRay.gameObject.SetActive(CheckIfActivated(rightInteractionRay, interactActivationButton));
            }
        }
    }

    public void LeftRay()
    {
        if (leftTeleportRay)
        {
            if (true)
            {
                leftTeleportRay.gameObject.SetActive(CheckIfActivated(leftTeleportRay, teleportActivationButton));
            }
        }
    }

    public bool CheckIfActivated(XRController controller, InputHelpers.Button button)
    {
        InputHelpers.IsPressed(controller.inputDevice, button, out bool isActivated, activationTreshold);
        return isActivated;
    }

}
