using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class Rigidbody2DDragExtension
{
    private const float AIR_DENSITY = 3f;

    public static void updateDrag(this Rigidbody2D body)
    {
        var crossArea = 1.0f;
        body.drag = AIR_DENSITY * crossArea * 0.5f;
    }

    // public static void updateDrag(this Rigidbody2D body)
    // {
    //     var crossArea = 1.0f;
    //     body.setDragMagnitude(AIR_DENSITY * body.velocity.sqrMagnitude * crossArea * 0.5f);
    // }
    //
    // public static void setDragMagnitude(this Rigidbody2D body, float value)
    // {
    //     body.drag = value / body.velocity.sqrMagnitude;
    // }
}

public class GameLogic : MonoBehaviour
{
    public Camera mainCamera;
    public GameObject player;
    public Rigidbody2D leftProp;
    public Rigidbody2D rightProp;
    public Rigidbody2D mainBody;
    public Slider leftTriggerSlider;
    public Slider rightTriggerSlider;

    private SpriteRenderer leftPropArrow;
    private SpriteRenderer rightPropArrow;
    private SpriteRenderer velocityArrow;
    private SpriteRenderer dragArrow;
    
    // Start is called before the first frame update
    void Start()
    {
        leftPropArrow = leftProp.gameObject.transform.Find("thrustArrow").GetComponent<SpriteRenderer>();
        rightPropArrow = rightProp.gameObject.transform.Find("thrustArrow").GetComponent<SpriteRenderer>();
        velocityArrow = mainBody.gameObject.transform.Find("velocityArrow").GetComponent<SpriteRenderer>();
        dragArrow = mainBody.gameObject.transform.Find("dragArrow").GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        var pos = player.transform.localPosition;
        pos.z = mainCamera.gameObject.transform.localPosition.z;
        mainCamera.gameObject.transform.localPosition = pos;
        mainBody.updateDrag();

        var g = -Physics2D.gravity.y;
        var thrustCoef = 0.65f;
        var maxThrust = mainBody.mass * g * thrustCoef;
        var maxDiffThrust = maxThrust * 0.2f;

        var leftThrust = 0.0f;
        var rightThrust = 0.0f;

        if (leftTriggerSlider.value > rightTriggerSlider.value)
        {
            rightThrust = rightTriggerSlider.value * maxThrust;
            leftThrust = rightThrust + (leftTriggerSlider.value - rightTriggerSlider.value) * maxDiffThrust;
        }
        else
        {
            leftThrust = leftTriggerSlider.value * maxThrust;
            rightThrust = leftThrust + (rightTriggerSlider.value - leftTriggerSlider.value) * maxDiffThrust;
        }

        // print(String.Format("{0} {1}", leftThrust, rightThrust));
        
        var velocity = mainBody.velocity;
        var velocityMagnitude = velocity.magnitude;
        leftPropArrow.size = new Vector2(leftPropArrow.size.x, leftThrust * 0.05f);
        rightPropArrow.size = new Vector2(rightPropArrow.size.x, rightThrust * 0.05f);
        velocityArrow.size = new Vector2(velocityArrow.size.x, velocityMagnitude * 0.05f);
        dragArrow.size = new Vector2(velocityArrow.size.x, /*velocityMagnitude / (1 + mainBody.drag)*/mainBody.drag * 0.05f);
        velocityArrow.transform.rotation = Quaternion.AngleAxis(Vector2.SignedAngle(Vector2.up, velocity.normalized), Vector3.forward);
        dragArrow.transform.rotation = Quaternion.AngleAxis(Vector2.SignedAngle(Vector2.up, -velocity.normalized), Vector3.forward);

        leftProp.AddRelativeForce(new Vector2(0.0f, leftThrust), ForceMode2D.Force);
        rightProp.AddRelativeForce(new Vector2(0.0f, rightThrust), ForceMode2D.Force);
    }

    public void restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
