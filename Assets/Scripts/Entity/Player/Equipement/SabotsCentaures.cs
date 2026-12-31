using UnityEngine;

public class SabotsCentaures : Equipement
{
    [SerializeField] [Range(5f, 10.0f)] private float modifier;
    private float appliedMod;
    
    public override void OnPickUp(Controlleur player)
    {
        player.RedoSpeedMod();
    }

    public void OnMaxSpeedChange(Controlleur player)
    {
        appliedMod = Mathf.Ceil((player.baseSpeed) * (modifier / 100));
        
        player.modSpeedTrap += appliedMod;
    }

    public new void LetGoEquipement(Controlleur player)
    {
        base.LetGoEquipement(player);
        Destroy(gameObject);
        player.RedoSpeedMod();
    }

    public override void EquipementAction()
    {
        return;
    }
    
    public override string GetDescription()
    {
        return description + (Controlleur.instance.baseSpeed + Mathf.Ceil((Controlleur.instance.baseSpeed) * (modifier / 100))) + descriptionFin;
    }
}