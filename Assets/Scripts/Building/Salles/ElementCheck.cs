using System;
using UnityEngine;

public class ElementCheck : MonoBehaviour
{
    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.tag == "Room")
        {
            if (other.GetComponent<Room>().elements.elements == Elements.None) return;
            SendMessageUpwards("ChangeBonusElement", other.GetComponent<Room>().elements.elements);
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.tag == "Room")
        {
            if (other.GetComponent<Room>().elements.elements == Elements.None) return;
            SendMessageUpwards("RetireChangeBonusElement", other.GetComponent<Room>().elements.elements);
        }
    }
}
