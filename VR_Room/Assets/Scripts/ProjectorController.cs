using UnityEngine;

/// <summary>
/// Allume ou éteint le projecteur à chaque interaction en activant / désactivant
/// le GameObject de son Particle System (Play On Awake doit être coché).
/// Appelé par l'événement Select Entered du XR Simple Interactable.
/// </summary>
public class ProjectorController : MonoBehaviour
{
    [SerializeField] private GameObject particleEffect;

    private bool isOn;

    private void Start()
    {
        particleEffect.SetActive(isOn);
    }

    public void ToggleProjector()
    {
        isOn = !isOn;
        particleEffect.SetActive(isOn);
    }
}