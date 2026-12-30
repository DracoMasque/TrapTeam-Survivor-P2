using UnityEngine;

public class CarapaceTarasque : Equipement
{
    [SerializeField] [Range(5f, 10.0f)] private float modifier;
    private float appliedMod;
    
    public override void OnPickUp(Controlleur player)
    {
        player.RedoDefenseMod();
    }

    public void OnMaxDefenseChange(Controlleur player)
    {
        appliedMod = Mathf.Ceil((player.baseDefense) * (modifier / 100));
        
        player.modDefense += appliedMod;
    }

    public new void LetGoEquipement(Controlleur player)
    {
        base.LetGoEquipement(player);
        Destroy(gameObject);
        player.RedoDefenseMod();
    }

    public override void EquipementAction()
    {
        return;
    }
    
    public override string GetDescription()
    {
        return description + (Controlleur.instance.baseDefense + Mathf.Ceil((Controlleur.instance.baseDefense) * (modifier / 100))) + descriptionFin;
    }
}
