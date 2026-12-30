using UnityEngine;

public class SangHydre : Equipement
{
    [SerializeField] [Range(5f, 10.0f)] private float modifier;
    private float appliedMod;
    
    //J'ai pas compris ce qui était fait/la différence entre OnMaxHealthChange et OnPickUp
    //Ou pourquoi on utilise l'un et pas l'autre
    
    public override void OnPickUp(Controlleur player)
    {
        player.RedoHealthMod(true);
    }

    public void OnMaxHealthChange(Controlleur player)
    {
        
        appliedMod = Mathf.Ceil((player.baseHealth) * (modifier / 100));
        
        player.modHealth += appliedMod;
    }

    public new void LetGoEquipement(Controlleur player)
    {
        base.LetGoEquipement(player);
        Destroy(gameObject);
        player.RedoHealthMod(true);
    }

    public override void EquipementAction()
    {
        return;
    }
    
    public override string GetDescription()
    {
        return description + (Controlleur.instance.baseHealth + Mathf.Ceil((Controlleur.instance.baseHealth) * (modifier / 100))) + descriptionFin;
    }
}
