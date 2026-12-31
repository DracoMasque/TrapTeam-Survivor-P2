using UnityEngine;

public class PotionBaba : Equipement
{
    [SerializeField] [Range(10f, 15.0f)] private float modifier;
    private float appliedMod;
    
    public override void OnPickUp(Controlleur player)
    {
        player.RedoCritChanceMod();
    }
    
    public void OnMaxCritChanceChange(Controlleur player)
    {
        appliedMod = Mathf.Ceil((player.baseCritChance) * (modifier / 100));
        
        player.modCritChance += appliedMod;
    }
    
    public new void LetGoEquipement(Controlleur player)
    {
        base.LetGoEquipement(player);
        Destroy(gameObject);
        player.RedoCritChanceMod();
    }

    public override void EquipementAction()
    {
        return;
    }
    
    public override string GetDescription()
    {
        return description + (Controlleur.instance.baseCritChance + Mathf.Ceil((Controlleur.instance.baseCritChance) * (modifier / 100))) + descriptionFin;
    }
}
