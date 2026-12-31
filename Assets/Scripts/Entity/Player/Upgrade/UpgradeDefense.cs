using UnityEngine;

public class UpgradeDefense : Upgrade
{
    public override void Selected(Controlleur player)
    {
        player.defense += Mathf.Ceil((player.baseDefense) * (modifier / 100f));
        player.RedoDefenseMod();
    }
}
