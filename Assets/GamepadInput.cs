using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class GamepadInput : MonoBehaviour
{
    public Slider leftTriggerSlider;
    public Slider rightTriggerSlider;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    private void FixedUpdate()
    {
        // var g = Gamepad.current;
        // print(g.wasUpdatedThisFrame);
        // if (g is DualShock4GamepadHID)
        // {
        //     var ds = g as DualShock4GamepadHID;
        //     var dsLeftTriggerValue = ds.leftTrigger.ReadValue();
        //     print(dsLeftTriggerValue);
        // }
        // var gLeftTriggerValue = g.leftTrigger.ReadValue();
        // print(gLeftTriggerValue);
        var gamepad = Gamepad.current;
        if (gamepad == null || !gamepad.wasUpdatedThisFrame)
        {
            return;
        }

        // var leftValue = gamepad.leftTrigger.ReadValue();
        // var rightValue = gamepad.rightTrigger.ReadValue();

        var leftValue = (gamepad.leftStick.ReadValue().y + 1.0f) / 2;
        var rightValue = (gamepad.rightStick.ReadValue().y + 1.0f) / 2;

        // print(String.Format("{0} {1}", leftValue, rightValue));

        leftTriggerSlider.value = leftValue;
        rightTriggerSlider.value = rightValue;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
