using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerEquiment : MonoBehaviour
{
    public static PlayerEquiment instance;
    
    public List<Equipement> equipements;
    public int maxEquipements = 5;
    
    public List<Image> equipementsImage;

    void Start()
    {
        instance = this;
        foreach (Image i in equipementsImage)
        {
            i.gameObject.SetActive(false);
        }
    }

    public void RefeshEquipementsImages()
    {
        for (int i = 0; i < maxEquipements; i++)
        {
            if (i < equipements.Count)
            {
                equipementsImage[i].gameObject.SetActive(true);
                equipementsImage[i].sprite = equipements[i].imageUI;
            }
            else
            {
                equipementsImage[i].gameObject.SetActive(false);
            }
        }
    }

    // private void Update()
    // {
    //     foreach (Equipement equipement in equipements)
    //     {
    //         equipement.EquipementAction();
    //     }
    // }
}
