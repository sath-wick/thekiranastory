using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ItemPhysicsPickup : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    private Rigidbody2D rb;
    private TargetJoint2D joint;

    private bool isHeld;
    private Camera mainCamera;
    private Vector3 grabOffset;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        joint = GetComponent<TargetJoint2D>();
    }
    void Start()
    {
        mainCamera = Camera.main;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!isHeld)
        {
            isHeld = true;
            joint.enabled = true; //enable JointTarget2D
            Vector3 pointerWorldPos = GetPointerWorldPosition(eventData.position); //get the world position of the click point
            grabOffset = transform.position - pointerWorldPos; //calculate the grab offset so the item moves from where it was held
            joint.target = pointerWorldPos + grabOffset; //set the initial joint target to the click point so that when clicked the item doesn't move to its default target which is world 0
            rb.angularVelocity = 0f; // prevents rolling and rotating while held
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (isHeld)
        {
            joint.enabled = false; //disable when click is released
            isHeld = false;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isHeld)
        {
            joint.target = GetPointerWorldPosition(eventData.position) + grabOffset; //Keep setting the target for the joint when dragging
        }
    }

    private Vector3 GetPointerWorldPosition(Vector2 screenPosition) //calculates the point on screen relative to the camera
    {
        Vector3 screenPoint = new(screenPosition.x, screenPosition.y, Mathf.Abs(transform.position.z - mainCamera.transform.position.z));
        return mainCamera.ScreenToWorldPoint(screenPoint);
    }

}
