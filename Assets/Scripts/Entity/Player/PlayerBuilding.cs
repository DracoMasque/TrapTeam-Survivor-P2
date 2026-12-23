using System.Collections;
using TMPro;
using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class PlayerBuilding : MonoBehaviour
{
    public static PlayerBuilding instance;
    
    public int numberMaterial;
    public int requiredMaterial;
    [SerializeField] private GameObject buildingSystem;
    [SerializeField] private GameObject UIBuildingChoice;
    private GameObject uiPLayer;
    private GameObject uiWorldSpace;
    private BuildingChoice buildingChoice;
    [SerializeField] private CinemachineCamera camera;
    public BuildingSystem building;
    
    public Image keyToPress;
    public Image numberMaterialImage;
    public TextMeshProUGUI numberMaterialText;
    
    public GameObject cancelButton;
    public GameManager gameManager;
    public PointeurRecup pointeurRecup;
    

    void Start()
    {
        building = buildingSystem.GetComponent<BuildingSystem>();
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        uiPLayer = GameObject.Find("UIPlayer");
        uiWorldSpace = GameObject.Find("UIWorldSpace");
        cancelButton = GameObject.Find("Exit");
        buildingChoice = uiWorldSpace.GetComponent<BuildingChoice>();
        numberMaterialText.text = numberMaterial +  "/" + requiredMaterial;
        
        instance = this;
    }

    void Update()
    {
        if (numberMaterial >= requiredMaterial)
        {
            keyToPress.gameObject.SetActive(true);
            numberMaterialImage.gameObject.SetActive(false);
        } else if (!numberMaterialImage.IsActive() && numberMaterial != requiredMaterial)
        {
            keyToPress.gameObject.SetActive(false);
            numberMaterialImage.gameObject.SetActive(true);
        }
        
        numberMaterialText.text = numberMaterial +  "/" + requiredMaterial;
        
    }

    public void StartBuilding(InputAction.CallbackContext cxt)
    {
        if (cxt.performed)
        {
            if (numberMaterial >= requiredMaterial && !gameManager.paused)
            {
                uiWorldSpace.GetComponent<Canvas>().enabled = true; 
                buildingSystem.SetActive(true);
                building.buildable = true;
                camera.gameObject.SetActive(false);
                gameManager.paused = true;
                numberMaterial -= requiredMaterial;
                requiredMaterial = Mathf.CeilToInt(requiredMaterial * 1.5f);
                
                UIBuildingChoice.gameObject.SetActive(true);
                buildingChoice.BuildingChoices();
                keyToPress.gameObject.SetActive(false);
                uiPLayer.GetComponent<Canvas>().enabled = false;
                /*
                GameObject groupement = Instantiate(groupementPossible[Random.Range(0, groupementPossible.Length)], transform.position, new Quaternion(0,0,0,0));
                building.groupement = groupement.GetComponent<Groupement>();
                groupement.transform.SetParent(building.cellIndicator.transform);
                groupement.transform.SetLocalPositionAndRotation(new Vector3(0,0,0), building.cellIndicator.transform.localRotation);
                */
            }
        }
    }

    public void StopBuilding()
    {
        uiWorldSpace.GetComponent<Canvas>().enabled = false;
        pointeurRecup.gameObject.SetActive(false);
        buildingSystem.SetActive(false);
        camera.gameObject.SetActive(true);
        //cancelButton.SetActive(false);
        gameManager.paused = false;
        uiPLayer.GetComponent<Canvas>().enabled = true;
    }
    
}
