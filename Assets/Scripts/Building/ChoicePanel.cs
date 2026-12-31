using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChoicePanel : MonoBehaviour
{
    public Image imagePoint;
    public TextMeshProUGUI roomNames;
    public TextMeshProUGUI elementNames;
    public TextMeshProUGUI descriptionText;

    public void ClearRoomNames()
    {
        roomNames.text = "-";
        elementNames.text = "-";
    }
}
