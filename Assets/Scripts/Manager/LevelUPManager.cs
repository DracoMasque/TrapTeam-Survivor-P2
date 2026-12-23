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
    [Header("Level Up UI")]
    public GameObject levelUpMenu;
    public TextMeshProUGUI levelTextTemp;
    public AudioSource xpSound;
    
    private Slider xpSlider;
    private Equipement[] equipementsPossible;
    [SerializeField] private Arme[] armesPossible;
    private Upgrade[] upgradesPossible;
    private PlayerEquiment _playerEquipment;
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
        _playerEquipment = GameObject.FindWithTag("Player").GetComponent<PlayerEquiment>();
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
                type = 2;
            }
            else
            {
                type = Random.Range(1, 3);
            }
            switch (type)
            {
                case 1: possiblilities.Add(equipementDrop.GetRandomDrop());
                    Equipement equipement = possiblilities[i].GetComponent<Equipement>();
                    levelUpPanels[i].descriptionText.text = equipement.description;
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
                        levelUpPanels[i].descriptionText.text = upgrade.description;
                        levelUpPanels[i].imagePoint.GetComponent<Image>().sprite = upgrade.image;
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
            }
        }
        else if (armesPossible.Contains(possiblilities[number].GetComponent<Arme>()))
        {
            bool alreadyHave = false;
            if (AmeliorationArme.instance.armeList.Count > 0)
            {
                for (int i = 0; i < AmeliorationArme.instance.armeList.Count; i++) {
                    //A changer car je suis pas sûr que je comprends. mais, les armes possibles sont a 2 et c'est possible que amrlist soit a 1 ou 2, donc armList[i] fait tt casser
                
                    if (AmeliorationArme.instance.armeList[i].armeID == possiblilities[number].GetComponent<Arme>().armeID)
                    {
                        alreadyHave = true;
                        break;
                    }
                    
                }
            }
            if (alreadyHave)
            {
                switch (possiblilities[number].GetComponent<Arme>().type)
                { 
                                
                    case TypeArme.Aura : _playerEquipment.gameObject.transform.GetChild(1).transform.GetComponentInChildren<Arme>().Amelioration();
                        break;
                    case TypeArme.Range : _playerEquipment.gameObject.transform.GetChild(2).transform.GetComponentInChildren<Arme>().Amelioration();
                        break;
                }
            }
            else
            {
                GameObject armeInstant = Instantiate(possiblilities[number], _playerEquipment.transform.position, _playerEquipment.transform.rotation);
                AmeliorationArme.instance.armeList.Add(armeInstant.GetComponent<Arme>());
                switch (possiblilities[number].GetComponent<Arme>().type)
                { 
                                
                    case TypeArme.Aura : armeInstant.gameObject.transform.SetParent(_playerEquipment.transform.GetChild(1).transform);
                        break;
                    case TypeArme.Range : armeInstant.gameObject.transform.SetParent(_playerEquipment.transform.GetChild(2).transform);
                        break;
                }
            }
        }
        else if (upgradesPossible.Contains(possiblilities[number].GetComponent<Upgrade>()))
        {
            possiblilities[number].GetComponent<Upgrade>().Selected(_playerEquipment.GetComponent<Controlleur>());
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
