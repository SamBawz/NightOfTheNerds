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


    void Update()
    {
        if (leftTeleportRay)
        {
            if (!leftInteractionRay.isActiveAndEnabled || leftTeleportRay.isActiveAndEnabled)
            {
                leftTeleportRay.gameObject.SetActive(CheckIfActivated(leftTeleportRay, teleportActivationButton));
            }
        }

        if (rightTeleportRay)
        {
            if (!rightInteractionRay.isActiveAndEnabled || rightTeleportRay.isActiveAndEnabled)
            {
                rightTeleportRay.gameObject.SetActive(CheckIfActivated(rightTeleportRay, teleportActivationButton));
            }
        }



        if (leftInteractionRay)
        {
            if (!leftTeleportRay.isActiveAndEnabled || leftInteractionRay.isActiveAndEnabled)
            {
                leftInteractionRay.gameObject.SetActive(CheckIfActivated(leftInteractionRay, interactActivationButton));
            }
        }

        if (rightInteractionRay)
        {
            if (!rightTeleportRay.isActiveAndEnabled || rightInteractionRay.isActiveAndEnabled)
            {
                rightInteractionRay.gameObject.SetActive(CheckIfActivated(rightInteractionRay, interactActivationButton));
            }
        }
    }

    public bool CheckIfActivated(XRController controller, InputHelpers.Button button)
    {
        InputHelpers.IsPressed(controller.inputDevice, button, out bool isActivated, activationTreshold);
        return isActivated;
    }

}
