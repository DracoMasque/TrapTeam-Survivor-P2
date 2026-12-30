using UnityEngine;

public class UpgradeHealth : Upgrade
{
    public override void Selected(Controlleur player)
    {
        player.health += Mathf.Ceil((player.baseHealth) * (modifier / 100f));
        player.currentHealth += Mathf.Ceil((player.baseHealth) * (modifier / 100f));
        player.RedoHealthMod(false);
    }
    
    public override string GetDescription()
    {
        return description + (Controlleur.instance.health + Mathf.Ceil(Controlleur.instance.baseHealth * (modifier / 100)));
    }
}
