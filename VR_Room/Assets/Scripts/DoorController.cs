using UnityEngine;

public class DoorController : MonoBehaviour
{
    [SerializeField] private Animator doorAnimator;

    private const string OpenParameter = "character_nearby";

    private bool isOpen;

    public void OpenDoor()
    {
        isOpen = !isOpen;
        doorAnimator.SetBool(OpenParameter, isOpen);
    }
}