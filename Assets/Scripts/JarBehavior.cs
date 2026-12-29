using UnityEngine;
using UnityEngine.InputSystem;

public class JarBehavior : MonoBehaviour
{
    private static readonly int IsOpenHash = Animator.StringToHash("isOpen");
    private static readonly int AnimLidOpenHash = Animator.StringToHash("Anim_Lid_Open");
    [SerializeField] private Collider2D interactArea;
    [SerializeField] private Animator jarAnim;
    private bool wasInside = false;
    private Camera mainCam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mainCam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 screenPos = Mouse.current.position.ReadValue();
        screenPos.z = Mathf.Abs(mainCam.transform.position.z - transform.position.z);
        Vector2 mouseWorldPos = mainCam.ScreenToWorldPoint(screenPos);

        bool isInside = interactArea.OverlapPoint(mouseWorldPos);
        if (isInside && !wasInside)
        {
            jarAnim.SetBool(IsOpenHash, true);
            jarAnim.Play(AnimLidOpenHash);
        }
        else if (!isInside && wasInside)
        {
            jarAnim.SetBool(IsOpenHash, false);
            jarAnim.Play(AnimLidOpenHash);
        }
        wasInside = isInside;
    }
}
