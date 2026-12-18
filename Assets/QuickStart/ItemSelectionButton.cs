using UnityEngine;
using UnityEngine.UI;

public class ItemSelectionButton : MonoBehaviour
{
    [SerializeField] private PlaceableItem item;
    private PlacementManager controller;

    private void Start()
    {
        controller = FindAnyObjectByType<PlacementManager>();
        GetComponent<Button>().onClick.AddListener(() => controller.BeginPlacement(item));
    }
}
