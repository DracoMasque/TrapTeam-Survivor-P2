using UnityEngine;

public class UpgradeAttackSpeed : Upgrade
{
    public override void Selected(Controlleur player)
    {
        player.damageFreq += Mathf.Ceil((player.baseDamageFreq) * (modifier / 100));
        player.RedoDamageFreqMod();
    }
}
