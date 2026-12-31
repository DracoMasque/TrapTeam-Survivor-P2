using UnityEngine;

public class UpgradeCritChance : Upgrade
{
    public override void Selected(Controlleur player)
    {
        player.critChance += Mathf.Ceil(player.baseCritChance * (modifier / 100));
        player.RedoCritChanceMod();
    }
    
    public override string GetDescription()
    {
        return description + (Controlleur.instance.critChance + Mathf.Ceil(Controlleur.instance.baseCritChance * (modifier / 100)));
    }
}
