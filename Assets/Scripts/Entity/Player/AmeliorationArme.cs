using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class AmeliorationArme : MonoBehaviour
{
    public List<List<Arme>> armeList = new List<List<Arme>>();
    public List<Arme> epee;
    public List<Arme> bagette;
    public List<Arme> bullet;

    public static AmeliorationArme instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        armeList.Add(epee);
        armeList.Add(bagette);
        armeList.Add(bullet);
    }

    public bool GetList(ArmeAmelioration category)
    {
        print(category);
        switch (category)
        {
            case ArmeAmelioration.Epee :
                if (epee.Count > 0) return true;
                break;
            case ArmeAmelioration.Baguette :
                if (bagette.Count > 0) return true;
                break;
            case ArmeAmelioration.Bullet :
                if (bullet.Count > 0) return true;
                break;
            case ArmeAmelioration.All : return true;
        }
        return false;
    }

    public void AmeliorationOne(ArmeAmelioration category)
    {
        switch (category)
        {
            case ArmeAmelioration.Epee :
                foreach (var VARIABLE in epee)
                {
                    VARIABLE.Amelioration();
                }
                break;
            case ArmeAmelioration.Baguette :
                foreach (var VARIABLE in bagette)
                {
                    VARIABLE.Amelioration();
                }
                break;
            case ArmeAmelioration.Bullet :
                foreach (var VARIABLE in bullet)
                {
                    VARIABLE.Amelioration();
                }
                break;
        }
    }

    public void AmeliorationAll()
    {
        foreach (var list in armeList)
        {
            foreach (var VARIABLE in list)
            {
                VARIABLE.Amelioration();
            }
        }
    }

    public void ChangeSpeed()
    {
        foreach (var list in armeList)
        {
            foreach (var VARIABLE in list)
            {
                VARIABLE.ChangeSpeed(Controlleur.instance.damageFreq);
            }
        }
    }
    
}
