using UnityEngine;

public class EssenceVelociraptor : Equipement
{
    [SerializeField] [Range(10f, 15.0f)] private float modifier;
    private float appliedMod;
    
    public override void OnPickUp(Controlleur player)
    {
        player.RedoDamageFreqMod();
    }
    
    public void OnMaxDamageFreqChange(Controlleur player)
    {
        appliedMod = (player.damageFreq) * (modifier / 100);
        
        player.modDamageFreq += appliedMod;
    }
    
    public new void LetGoEquipement(Controlleur player)
    {
        base.LetGoEquipement(player);
        Destroy(gameObject);
        player.RedoDamageFreqMod();
    }

    public override void EquipementAction()
    {
        return;
    }

    public override string GetDescription()
    {
        return description + (Controlleur.instance.baseDamageFreq - (Controlleur.instance.damageFreq * (modifier / 100))) + descriptionFin;
    }
}
