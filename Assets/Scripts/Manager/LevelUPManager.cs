using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;


public class LevelUPManager : MonoBehaviour
{
    public float currentXp = 0;
    public int level = 0;
    public float maxXp = 10;

    [Header("Level Up")]
    [SerializeField] private List<GameObject> possiblilities;
    [SerializeField] private LevelUPPanel[] levelUpPanels;
    [SerializeField] private RandomDrop notEquipementDrop;
    [SerializeField] private RandomDrop equipementDrop;
    [SerializeField] private RandomDrop upgradeDrop;
    
    [Header("Level Up UI")]
    public GameObject levelUpMenu;
    public TextMeshProUGUI levelTextTemp;
    public AudioSource xpSound;
    
    private Slider xpSlider;
    private Equipement[] equipementsPossible;
    [SerializeField] private Arme[] armesPossible;
    private Upgrade[] upgradesPossible;
    private UpgradeArme[] upgradeArmesPossible;
    private PlayerEquiment _playerEquipment;
    private AmeliorationArme _playerArme;
    public float slideDuration;
    private float slideValue;
    private float previousSlideValue;
    
    private Coroutine currentCoroutine;
    public static LevelUPManager instance;
    
    void Awake()
    {
        instance = this;
    }
    
    void Start()
    {
        xpSlider = GameObject.Find("XpBar").GetComponent<Slider>();
        xpSlider.value = currentXp;
        equipementsPossible = Resources.LoadAll<Equipement>("Prefabs/Equipement");
        armesPossible = Resources.LoadAll<Arme>("Prefabs/Competences");
        upgradesPossible = Resources.LoadAll<Upgrade>("Prefabs/Upgrade");
        upgradeArmesPossible = Resources.LoadAll<UpgradeArme>("Prefabs/AmeliorationArme");
        _playerEquipment = GameObject.FindWithTag("Player").GetComponent<PlayerEquiment>();
        _playerArme = GameObject.FindWithTag("Player").GetComponent<AmeliorationArme>();
    }
    public void AddXp(float xp)
    {
        previousSlideValue = slideValue;
        currentXp += xp;
        slideValue = currentXp / maxXp;
        xpSound.PlayOneShot(xpSound.clip);
        if (currentCoroutine != null) StopCoroutine(currentCoroutine);
        currentCoroutine = StartCoroutine(SliderSlide(previousSlideValue, slideValue, slideDuration));
        CheckLevelUp();
    }

    public void CheckLevelUp()
    {
        if (currentXp >= maxXp)
        {
            currentXp -= maxXp;
            level++;
            previousSlideValue = slideValue;
            slideValue = currentXp;
            if (currentCoroutine != null) StopCoroutine(currentCoroutine);
            currentCoroutine = StartCoroutine(SliderSlide(previousSlideValue, slideValue, slideDuration));
            maxXp = Mathf.Ceil(maxXp * 1.50f);
            UILevelUpOpen();
            levelTextTemp.text = level.ToString();
        }
    }

    void UILevelUpOpen()
    {
        GameManager.instance.paused = true;
        Time.timeScale = 0;
        levelUpMenu.SetActive(true);
        BuildLevelUpChoice();
    }

    public void UiLevelUpClose()
    {
        levelUpMenu.SetActive(false);
        possiblilities.Clear();
        GameManager.instance.paused = false;
        Time.timeScale = 1;
    }

    void BuildLevelUpChoice()
    {
        for (int i = 0; i < levelUpPanels.Length; i++)
        {
            int type = 0;
            if (_playerEquipment.equipements.Count >= _playerEquipment.maxEquipements)
            {
                type = Random.Range(2, 4);
            }
            else
            {
                type = Random.Range(1, 4);
            }
            switch (type)
            {
                case 1: possiblilities.Add(equipementDrop.GetRandomDrop());
                    Equipement equipement = possiblilities[i].GetComponent<Equipement>();
                    print(equipement.name);
                    levelUpPanels[i].descriptionText.text = equipement.GetDescription();
                    levelUpPanels[i].nameText.text = equipement.name;
                    levelUpPanels[i].imagePoint.GetComponent<Image>().sprite = equipement.imageLevelUp;
                    break;
                case 2: possiblilities.Add(notEquipementDrop.GetRandomDrop());
                    if (possiblilities[i].GetComponent<Arme>())
                    {
                        Arme arme = possiblilities[i].GetComponent<Arme>();
                        levelUpPanels[i].nameText.text = arme.name;
                        levelUpPanels[i].descriptionText.text = arme.description;
                        levelUpPanels[i].imagePoint.GetComponent<Image>().sprite = arme.image;
                    }
                    else if (possiblilities[i].GetComponent<Upgrade>())
                    {
                        Upgrade upgrade = possiblilities[i].GetComponent<Upgrade>();
                        levelUpPanels[i].nameText.text = upgrade.name;
                        levelUpPanels[i].descriptionText.text = upgrade.GetDescription();
                        levelUpPanels[i].imagePoint.GetComponent<Image>().sprite = upgrade.image;
                    }
                    break;
                case 3 :
                    GameObject upgradeArmeGameObject = upgradeDrop.GetRandomDrop();
                    UpgradeArme upgradeArme = upgradeArmeGameObject.GetComponent<UpgradeArme>();
                    if (_playerArme.GetList(upgradeArme.armeAmelioration))
                    {
                        possiblilities.Add(upgradeArmeGameObject);
                        levelUpPanels[i].nameText.text = upgradeArme.name;
                        switch (upgradeArme.armeAmelioration)
                        {
                            case ArmeAmelioration.Epee : Epee epee = _playerArme.epee[0].GetComponent<Epee>();
                                levelUpPanels[i].descriptionText.text = "Dégats : " + Mathf.Ceil(epee.damage + (epee.damage * epee.pourcentageDamage / 100)) + 
                                                                        "\nTaille : " + (epee.swordScale.x * (1f + (epee.pourcentageScaleB / 100f)));
                                break;
                            case ArmeAmelioration.Baguette : BagetteMagiqueV2 bagette = _playerArme.bagette[0].GetComponent<BagetteMagiqueV2>();
                                levelUpPanels[i].descriptionText.text = "Dégats : " + Mathf.Ceil(bagette.damage * (1 + (bagette.damagePourcentage / 100f))) +
                                                                        "\nTaille : " + (bagette.rayScale * (1 + (bagette.rayScalePourcentage / 100f))) + 
                                                                        "\nDurée : " + (bagette.rayDuration * (1 + (bagette.durationPourcentage / 100f)));
                                break;
                            case ArmeAmelioration.Bullet : ArmeBullet bullet = _playerArme.bullet[0].GetComponent<ArmeBullet>();
                                levelUpPanels[i].descriptionText.text = "Dégats : " + (bullet.damage + (bullet.damage * (bullet.pourcentageDamage / 100))) +
                                                                        "\nFréquence d'attaque" + (bullet.attSpeed - (bullet.modAttSpeed + (Controlleur.instance.baseDamageFreq *
                                                                            (bullet.pourcentageSpeed/100))));
                                break;
                            case ArmeAmelioration.All :
                                levelUpPanels[i].descriptionText.text = "Améliore toutes les armes";
                                break;
                        }
                    }
                    else
                    {
                        if (_playerEquipment.equipements.Count >= _playerEquipment.maxEquipements)
                        {
                            type = 2;
                        }
                        else
                        {
                            type = Random.Range(1, 3);
                        }
                        switch (type)
                        {
                            case 1:
                                possiblilities.Add(equipementDrop.GetRandomDrop());
                                Equipement equipement2 = possiblilities[i].GetComponent<Equipement>();
                                levelUpPanels[i].descriptionText.text = equipement2.GetDescription();
                                levelUpPanels[i].nameText.text = equipement2.name;
                                levelUpPanels[i].imagePoint.GetComponent<Image>().sprite = equipement2.imageLevelUp;
                                break;
                            case 2:
                                possiblilities.Add(notEquipementDrop.GetRandomDrop());
                                if (possiblilities[i].GetComponent<Arme>())
                                {
                                    Arme arme = possiblilities[i].GetComponent<Arme>();
                                    levelUpPanels[i].nameText.text = arme.name;
                                    levelUpPanels[i].descriptionText.text = arme.description;
                                    levelUpPanels[i].imagePoint.GetComponent<Image>().sprite = arme.image;
                                }
                                else if (possiblilities[i].GetComponent<Upgrade>())
                                {
                                    Upgrade upgrade = possiblilities[i].GetComponent<Upgrade>();
                                    levelUpPanels[i].nameText.text = upgrade.name;
                                    levelUpPanels[i].descriptionText.text = upgrade.GetDescription();
                                    levelUpPanels[i].imagePoint.GetComponent<Image>().sprite = upgrade.image;
                                }

                                break;
                        }
                    }
                    break;
            }
        }
    }

    public void Choice(int number)
    {
        if (equipementsPossible.Contains(possiblilities[number].GetComponent<Equipement>()))
        {
            if (_playerEquipment.equipements.Count < _playerEquipment.maxEquipements)
            {
                GameObject equipement = Instantiate(possiblilities[number], _playerEquipment.transform);
                equipement.transform.SetParent(_playerEquipment.transform);
                _playerEquipment.equipements.Add(equipement.GetComponent<Equipement>());
                equipement.GetComponent<Equipement>().OnPickUp(_playerEquipment.gameObject.GetComponent<Controlleur>());
                PlayerEquiment.instance.RefeshEquipementsImages();
            }
        }
        else if (armesPossible.Contains(possiblilities[number].GetComponent<Arme>()))
        {
            GameObject armeInstant = Instantiate(possiblilities[number], _playerEquipment.transform.position, _playerEquipment.transform.rotation);
            Arme armeInstantComponent = armeInstant.GetComponent<Arme>();
            switch (armeInstantComponent.ameliorationCategorie)
            {
                case ArmeAmelioration.Epee : if (_playerArme.epee.Count > 0) 
                        armeInstantComponent.CopyArme(_playerArme.epee[0],null,_playerArme.epee[0].GetComponent<Epee>());
                    _playerArme.epee.Add(armeInstant.GetComponent<Arme>());
                    
                    break;
                case ArmeAmelioration.Baguette : if (_playerArme.bagette.Count > 0) 
                        armeInstantComponent.CopyArme(_playerArme.bagette[0],null,null,_playerArme.bagette[0].GetComponent<BagetteMagiqueV2>());
                    _playerArme.bagette.Add(armeInstant.GetComponent<Arme>());
                    
                    break;
                case ArmeAmelioration.Bullet : if (_playerArme.bullet.Count > 0) 
                        armeInstantComponent.CopyArme(_playerArme.bullet[0],_playerArme.bullet[0].GetComponent<ArmeBullet>());
                    _playerArme.bullet.Add(armeInstant.GetComponent<Arme>());
                    
                    break;
            }
            
            switch (armeInstantComponent.type)
            { 
                case TypeArme.Aura : armeInstant.gameObject.transform.SetParent(_playerEquipment.transform.GetChild(1).transform);
                    break;
                case TypeArme.Range : armeInstant.gameObject.transform.SetParent(_playerEquipment.transform.GetChild(2).transform);
                    break;
            }
        }
        else if (upgradesPossible.Contains(possiblilities[number].GetComponent<Upgrade>()))
        {
            possiblilities[number].GetComponent<Upgrade>().Selected(_playerEquipment.GetComponent<Controlleur>());
        }
        else if (upgradeArmesPossible.Contains(possiblilities[number].GetComponent<UpgradeArme>()))
        {
            possiblilities[number].GetComponent<UpgradeArme>().Upgrade();
        }
        UiLevelUpClose();
    }
    
    public IEnumerator SliderSlide(float startValue, float endValue, float duration)
    {
        float elapsedTime = 0f;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            previousSlideValue = slideValue;
            slideValue = Mathf.Lerp(startValue, endValue, elapsedTime / duration);
            xpSlider.value = slideValue;
            yield return null;
        }
        slideValue = endValue;
        xpSlider.value = slideValue;
    }
}
