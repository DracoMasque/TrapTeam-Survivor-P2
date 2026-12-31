using UnityEngine;

public class UpgradeCritChance : Upgrade
{
    public override void Selected(Controlleur player)
    {
        player.damageFreq += Mathf.Ceil((player.baseCritChance) * (modifier / 100));
        player.RedoCritChanceMod();
    }
}
