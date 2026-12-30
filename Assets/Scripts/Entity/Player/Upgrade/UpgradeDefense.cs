using UnityEngine;

public class UpgradeDefense : Upgrade
{
    public override void Selected(Controlleur player)
    {
        player.defense += Mathf.Ceil((player.baseDefense) * (modifier / 100f));
        player.RedoDefenseMod();
    }
    
    public override string GetDescription()
    {
        return description + (Controlleur.instance.defense + Mathf.Ceil(Controlleur.instance.baseDefense * (modifier / 100)));
    }
}
