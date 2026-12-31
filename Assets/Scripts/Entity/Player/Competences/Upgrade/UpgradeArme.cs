using UnityEngine;

public class UpgradeArme : MonoBehaviour
{
    public string name;
    public ArmeAmelioration armeAmelioration;
    public Sprite image;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void Upgrade()
    {
        if (armeAmelioration == ArmeAmelioration.All) AmeliorationArme.instance.AmeliorationAll();
        else AmeliorationArme.instance.AmeliorationOne(armeAmelioration);
    }
    
}
