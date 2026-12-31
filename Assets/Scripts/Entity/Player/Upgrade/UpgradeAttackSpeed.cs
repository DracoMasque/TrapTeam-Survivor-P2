using UnityEngine;

public class UpgradeAttackSpeed : Upgrade
{
    public override void Selected(Controlleur player)
    {
        player.damageFreq -= player.baseDamageFreq * (modifier / 100);
        player.RedoDamageFreqMod();
    }
    
    public override string GetDescription()
    {
        return description + (Controlleur.instance.damageFreq - (Controlleur.instance.baseDamageFreq * (modifier / 100)));
    }
}
