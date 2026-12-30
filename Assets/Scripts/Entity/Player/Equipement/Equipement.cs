using UnityEngine;
using UnityEngine.UI;

public abstract class Equipement : MonoBehaviour
{
    public string name;
    [TextArea(5,20)] public string description;
    [TextArea(5,20)] public string descriptionFin;
    public Sprite imageLevelUp;
    public Sprite imageUI;
    public Rarity rarity;

    public abstract void OnPickUp(Controlleur player);


    public abstract void EquipementAction();

    public virtual void LetGoEquipement(Controlleur player)
    {
        PlayerEquiment.instance.equipements.Remove(this);
        PlayerEquiment.instance.RefeshEquipementsImages();
    }

    public virtual string GetDescription()
    {
        return description + descriptionFin;
    }

}
