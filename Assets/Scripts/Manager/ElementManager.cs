using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

public class ElementManager : MonoBehaviour
{
    public static ElementManager instance;
    
    public List<Room> rooms;
    [SerializeField] private List<Elements> sameLevelElements;
    
    public int numberRoomsToLevel1 = 3;
    public int numberRoomsToLevel2 = 4;
    public int numberRoomsToLevel3 = 5;
    public int numberRoomsToLevel4 = 6;
    
    [SerializeField] public Dictionary<Elements, int> elementLevels = new Dictionary<Elements, int>
    {
        {Elements.Feu, 0},
        {Elements.Glace, 0},
        {Elements.Nature, 0},
        {Elements.Maudit, 0}
    };
    
    [SerializeField] public Dictionary<Elements, float> elementRatios = new Dictionary<Elements, float>
    {
        {Elements.Feu, 0f},
        {Elements.Glace, 0f},
        {Elements.Nature, 0f},
        {Elements.Maudit, 0f}
    };
    
    Dictionary<Elements, float> previousElementRatios = new Dictionary<Elements, float>
    {
        {Elements.Feu, 0f},
        {Elements.Glace, 0f},
        {Elements.Nature, 0f},
        {Elements.Maudit, 0f}
    };
    
    [SerializeField] public Dictionary<Elements, float> elementNumberRooms = new Dictionary<Elements, float>
    {
        {Elements.Feu, 0},
        {Elements.Glace, 0},
        {Elements.Nature, 0},
        {Elements.Maudit, 0}
    };
    
    public Dictionary<Elements, float> elementBonusTotal = new Dictionary<Elements, float>
    {
        {Elements.Feu, 0},
        {Elements.Glace, 0},
        {Elements.Nature, 0},
        {Elements.Maudit, 0},
        {Elements.None, 0}
    };
    
    [SerializeField] Dictionary<Elements,int> spawnRatioBase = new Dictionary<Elements, int>()
    {
        {Elements.Feu, 0},
        {Elements.Glace, 0},
        {Elements.Nature, 0},
        {Elements.Maudit, 0},
    };
    
    Dictionary<Elements,int> spawnRatioMod = new Dictionary<Elements, int>()
    {
        {Elements.Feu, 0},
        {Elements.Glace, 0},
        {Elements.Nature, 0},
        {Elements.Maudit, 0},
    };
    
    [SerializeField] public Dictionary<Elements,int> spawnRatio = new Dictionary<Elements, int>()
    {
        {Elements.Feu, 0},
        {Elements.Glace, 0},
        {Elements.Nature, 0},
        {Elements.Maudit, 0},
    };

    [SerializeField] public static Dictionary<int, float> elementBonusLevels = new Dictionary<int, float>()
    {
        {1, 20},
        {2, 20},
        {3, 40},
        {4, 60},
    };

    [SerializeField] public Dictionary<Elements, List<string>> descLevelsElements =
        new Dictionary<Elements, List<string>>()
        {
            {
                Elements.Feu, new List<string>()
                {
                    "Niveau 1 : augmente de " + elementBonusLevels[1] + "% les dégat de feu",
                    "Niveau 1 : augmente de " + elementBonusLevels[1] + "% les dégat de feu\n" +
                    "Niveau 2 : vous pouvez infliger l'effet enflamer au ennemies toucher",
                    "Niveau 1 : augmente de " + elementBonusLevels[2] + "% les dégat de feu\n" +
                    "Niveau 2 : vous pouvez infliger l'effet enflamer au ennemies toucher\n" +
                    "Niveau 3 : augmente de " + elementBonusLevels[3] + "% les dégat de feu\n",
                    "Niveau 1 : augmente de " + elementBonusLevels[2] + "% les dégat de feu\n" +
                    "Niveau 2 : vous pouvez infliger l'effet enflamer au ennemies toucher\n" +
                    "Niveau 3 : augmente de " + elementBonusLevels[3] + "% les dégat de feu\n" +
                    "Niveau 4 : augmente de " + elementBonusLevels[4] + "% les dégat de feu"
                }
            },
            { Elements.Glace, new List<string>()
            {
                "Niveau 1 : augmente de " + elementBonusLevels[1] + "% les dégat de glace",
                "Niveau 1 : augmente de " + elementBonusLevels[1] + "% les dégat de glace\n" +
                "Niveau 2 : vous pouvez infliger l'effet gel au ennemies toucher",
                "Niveau 1 : augmente de " + elementBonusLevels[2] + "% les dégat de glace\n" +
                "Niveau 2 : vous pouvez infliger l'effet gel au ennemies toucher\n" +
                "Niveau 3 : augmente de " + elementBonusLevels[3] + "% les dégat de glace\n",
                "Niveau 1 : augmente de " + elementBonusLevels[2] + "% les dégat de glace\n" +
                "Niveau 2 : vous pouvez infliger l'effet gel au ennemies toucher\n" +
                "Niveau 3 : augmente de " + elementBonusLevels[3] + "% les dégat de glace\n" +
                "Niveau 4 : augmente de " + elementBonusLevels[4] + "% les dégat de glace"
            } },
            { Elements.Nature, new List<string>()
            {
                "Niveau 1 : augmente de " + elementBonusLevels[1] + "% les dégat de nature",
                "Niveau 1 : augmente de " + elementBonusLevels[1] + "% les dégat de nature\n" +
                "Niveau 2 : vous pouvez infliger l'effet confusion au ennemies toucher",
                "Niveau 1 : augmente de " + elementBonusLevels[2] + "% les dégat de nature\n" +
                "Niveau 2 : vous pouvez infliger l'effet confusion au ennemies toucher\n" +
                "Niveau 3 : augmente de " + elementBonusLevels[3] + "% les dégat de nature\n",
                "Niveau 1 : augmente de " + elementBonusLevels[2] + "% les dégat de nature\n" +
                "Niveau 2 : vous pouvez infliger l'effet confusion au ennemies toucher\n" +
                "Niveau 3 : augmente de " + elementBonusLevels[3] + "% les dégat de nature\n" +
                "Niveau 4 : augmente de " + elementBonusLevels[4] + "% les dégat de nature"
            } },
            { Elements.Maudit, new List<string>()
            {
                "Niveau 1 : augmente de " + elementBonusLevels[1] + "% les dégat maudit",
                "Niveau 1 : augmente de " + elementBonusLevels[1] + "% les dégat maudit\n" +
                "Niveau 2 : vous pouvez infliger l'effet partage de dégat au ennemies toucher",
                "Niveau 1 : augmente de " + elementBonusLevels[2] + "% les dégat maudit\n" +
                "Niveau 2 : vous pouvez infliger l'effet partage de dégat au ennemies toucher\n" +
                "Niveau 3 : augmente de " + elementBonusLevels[3] + "% les dégat maudit\n",
                "Niveau 1 : augmente de " + elementBonusLevels[2] + "% les dégat maudit\n" +
                "Niveau 2 : vous pouvez infliger l'effet partage de dégat au ennemies toucher\n" +
                "Niveau 3 : augmente de " + elementBonusLevels[3] + "% les dégat maudit\n" +
                "Niveau 4 : augmente de " + elementBonusLevels[4] + "% les dégat maudit"
            } },
        };
    

    private Elements[] keys;
    
    public Elements elementDominant;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        keys = elementNumberRooms.Keys.ToArray();
        ChangeSpawnRatio();
    }

    private void BuildRatio()
    {
        previousElementRatios = elementRatios;

        foreach (Elements element in keys)
        {
            elementRatios[element] = elementNumberRooms[element]/rooms.Count;
        }

        DominatingElement();
        JaugeElement.instance.RefreshJauge(keys);
        ChangeSpawnRatio();
    }
    
    public void AjouterRoom(Room room)
    {
        rooms.Add(room);
        switch (room.elements.elements)
        {
            case Elements.Feu : elementNumberRooms[Elements.Feu]++;
                break;
            case Elements.Glace : elementNumberRooms[Elements.Glace]++;
                break;
            case Elements.Nature : elementNumberRooms[Elements.Nature]++;
                break;
            case Elements.Maudit : elementNumberRooms[Elements.Maudit]++;
                break;
        }
        
        ChangeLevel(room.elements.elements);
        BuildRatio();
    }

    private void ChangeLevel(Elements element)
    {
        if (elementNumberRooms[element] >= numberRoomsToLevel4)
        {
            elementLevels[element] = 4;
        }
        else if (elementNumberRooms[element] >= numberRoomsToLevel3)
        {
            elementLevels[element] = 3;
        }
        else if (elementNumberRooms[element] >= numberRoomsToLevel2)
        {
            elementLevels[element] = 2;
        }
        else if (elementNumberRooms[element] >= numberRoomsToLevel1)
        {
            elementLevels[element] = 1;
        }
    }
    
    public void RemoveRoom(Room room)
    {
        rooms.Remove(room);
        switch (room.elements.elements)
        {
            case Elements.Feu : elementNumberRooms[Elements.Feu]--;
                break;
            case Elements.Glace : elementNumberRooms[Elements.Glace]--;
                break;
            case Elements.Nature : elementNumberRooms[Elements.Nature]--;
                break;
            case Elements.Maudit : elementNumberRooms[Elements.Maudit]--;
                break;
        }
        ChangeLevel(room.elements.elements);
        BuildRatio();
    }

    public void DominatingElement()
    {
        sameLevelElements.Clear();
        bool levelOnePlus = false;
        foreach (Elements element in keys)
        {
            if (elementLevels[element] > 0)
            {
                levelOnePlus = true;
            }
        }
        if (levelOnePlus)
        {
            Elements highestLevelElement = keys[0];

            for (int i = 1; i < keys.Length; i++)
            {
                if (elementLevels[keys[i]] > elementLevels[highestLevelElement])
                {
                    highestLevelElement = keys[i];
                }
            }
            
            sameLevelElements.Add(highestLevelElement);

            foreach (Elements element in keys)
            {
                if (element != highestLevelElement && elementLevels[element] == elementLevels[highestLevelElement])
                {
                    sameLevelElements.Add(element);
                }
            }

            if (sameLevelElements.Count > 1)
            {
                List<Elements> sameRatio =  new List<Elements>();
                Elements highestRatioElement = sameLevelElements[0];

                for (int i = 1; i < sameLevelElements.Count; i++)
                {
                    if (sameLevelElements[i] > highestRatioElement)
                    {
                        highestRatioElement = sameLevelElements[i];
                    }
                }
                
                sameRatio.Add(highestRatioElement);

                foreach (Elements element in sameLevelElements)
                {
                    if (element != highestRatioElement && elementRatios[element] == elementRatios[highestRatioElement])
                    {
                        sameRatio.Add(element);
                    }
                }

                if (sameRatio.Count > 1)
                {
                    elementDominant = Elements.None;
                }
                else
                {
                    elementDominant = highestRatioElement;
                }
            }
            else
            {
                elementDominant = highestLevelElement;
            }
        }
    }

    public void ElementBonusTotalCalcul()
    {
        foreach (Elements element in keys)
        {
            elementBonusTotal[element] = 0;
        }
        foreach (Elements element in keys)
        {
            for (int i = 0; i < rooms.Count; i++)
            {
                if (rooms[i].elements.elements == element)
                {
                    elementBonusTotal[element] += rooms[i].bonusElement;
                }
            }
        }
    }
    
    void ChangeSpawnRatio()
    {
        foreach (Elements element in keys)
        {
            spawnRatio[element] = 0;
            if (previousElementRatios[element] > elementRatios[element])
            {
                spawnRatioMod[element] +=
                    Mathf.RoundToInt(
                        spawnRatioBase[element] * (previousElementRatios[element] - elementRatios[element]));
            }
            else if (previousElementRatios[element] < elementRatios[element])
            {
                spawnRatioMod[element] -=
                    Mathf.RoundToInt(
                        spawnRatioBase[element] * (elementRatios[element] - previousElementRatios[element]));
            }
            spawnRatio[element] += spawnRatioBase[element] + spawnRatioMod[element];
        }
        
        spawnRatio[Elements.Nature] += spawnRatio[Elements.Feu];
        spawnRatio[Elements.Maudit] += spawnRatio[Elements.Nature];
        spawnRatio[Elements.Glace] += spawnRatio[Elements.Maudit];
        
    }
    
}
