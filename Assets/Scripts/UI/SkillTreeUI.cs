using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class SkillTreeUI : MonoBehaviour {

    public static SkillTreeUI Instance { get; private set; } 

    [SerializeField] private GameObject skillTreeUIChild;
    [SerializeField] private Transform skillButtonTemplate;

    // SkillClasses
    [SerializeField] private GameObject ChooseClassUI;
    [SerializeField] private GameObject DefaultClassUI;
    [SerializeField] private GameObject DarkMagicClassUI;
    [SerializeField] private GameObject NatureClassUI;
    [SerializeField] private GameObject FireClassUI;
    [SerializeField] private GameObject WaterClassUI;
    [SerializeField] private GameObject IceClassUI;
    [SerializeField] private GameObject LightningClassUI;
    [SerializeField] private GameObject BloodClassUI;
    [SerializeField] private GameObject HolyClassUI;
    [SerializeField] private GameObject MetalClassUI;
    [SerializeField] private GameObject SpiritClassUI;


    // SkillSite Buttons
    [SerializeField] private Button chooseClassButton;
    [SerializeField] private Button defaultClassButton;
    [SerializeField] private Button darkMagicClassButton;
    [SerializeField] private Button natureClassButton;
    [SerializeField] private Button fireClassButton;
    [SerializeField] private Button waterClassButton;
    [SerializeField] private Button iceClassButton;
    [SerializeField] private Button lightningClassButton;
    [SerializeField] private Button bloodClassButton;
    [SerializeField] private Button holyClassButton;
    [SerializeField] private Button metalClassButton;
    [SerializeField] private Button spiritClassButton;

    

    // SkillChooseContainer
    private Transform skillChooseContainer;

    [SerializeField] private GameObject skillChooseContainerDefaultClass;
    [SerializeField] private GameObject skillChooseContainerDarkMagicClass;
    [SerializeField] private GameObject skillChooseContainerNatureClass;
    [SerializeField] private GameObject skillChooseContainerFireClass;
    [SerializeField] private GameObject skillChooseContainerWaterClass;
    [SerializeField] private GameObject skillChooseContainerIceClass;
    [SerializeField] private GameObject skillChooseContainerLightningClass;
    [SerializeField] private GameObject skillChooseContainerBloodClass;
    [SerializeField] private GameObject skillChooseContainerHolyClass;
    [SerializeField] private GameObject skillChooseContainerMetalClass;
    [SerializeField] private GameObject skillChooseContainerSpiritClass;
    

    private void Awake() {
        Instance = this;
        
        skillButtonTemplate.gameObject.SetActive(false);
    }

    private void Start() {
        UpdateSkillChooseContainerVisual();
        UpdateNavigationUIButtons();

        GameInput.Instance.OnSkillMenuKeyPressed += GameInput_OnSkillMenuKeyPressed;
        GameInput.Instance.OnCloseUIPressed += GameInput_OnCloseUIPressed;
        SkillManager.Instance.OnNewActiveSkillsChanged += SkillManager_OnNewActiveSkillsChanged;

        // Show section choosed in Navigation UI

        chooseClassButton.onClick.AddListener(ShowChooseClassUI);
        defaultClassButton.onClick.AddListener(ShowDefaultClassUI);
        darkMagicClassButton.onClick.AddListener(ShowDarkMagicClassUI);
        natureClassButton.onClick.AddListener(ShowNatureClassUI);
        fireClassButton.onClick.AddListener(ShowFireClassUI);
        waterClassButton.onClick.AddListener(ShowWaterClassUI);
        iceClassButton.onClick.AddListener(ShowIceClassUI);
        lightningClassButton.onClick.AddListener(ShowLightningClassUI);
        bloodClassButton.onClick.AddListener(ShowBloodClassUI);
        holyClassButton.onClick.AddListener(ShowHolyClassUI);
        metalClassButton.onClick.AddListener(ShowMetalClassUI);
        spiritClassButton.onClick.AddListener(ShowSpiritClassUI);
        
        
        Hide();
    }

    private void SkillManager_OnNewActiveSkillsChanged(object sender, EventArgs e) {
        UpdateSkillChooseContainerVisual();
    }

    private void GameInput_OnSkillMenuKeyPressed(object sender, EventArgs e) {
        if (GetSkillTreeUIActive()) {
            Hide();
        } else {
            Show();
            ShowDefaultClassUI();
        }
    }

    private void GameInput_OnCloseUIPressed(object sender, EventArgs e) {
        if (GetSkillTreeUIActive()) {
            Hide();
        }
    }

    

    public bool GetSkillTreeUIActive() {
        return skillTreeUIChild.activeSelf;
    }

    private void UpdateSkillChooseContainerVisual() {
        SetSkillChooseContainer();

        // Clear the container
        foreach (Transform child in skillChooseContainer) {
            if (child == skillButtonTemplate) continue;
            Destroy(child.gameObject);
        }

        // Add the skill buttons
        foreach (RuntimeSkill runtimeSkill in SkillManager.Instance.GetActiveSkills()) {
            if (!SkillManager.Instance.GetActiveClass().Equals(runtimeSkill.skillClassSO)) continue;
            Transform skillButtonTransform = Instantiate(skillButtonTemplate, skillChooseContainer);
            skillButtonTransform.gameObject.SetActive(true);
            skillButtonTransform.GetComponent<SkillButtonTemplateSingleUI>().SetSkillSO(runtimeSkill.skillAsset);
            skillButtonTransform.GetComponent<SkillButtonTemplateSingleUI>().SetupButtonListener(runtimeSkill);
        }
    }

    private void SetSkillChooseContainer() {
        switch (SkillManager.Instance.GetActiveClass()) {
            case SkillClassSO skillClassSO when skillClassSO == SkillManager.Instance.DefaultClassSO:
                skillChooseContainer = skillChooseContainerDefaultClass.transform;
                break;
            case SkillClassSO skillClassSO when skillClassSO == SkillManager.Instance.DarkMagicClassSO:
                skillChooseContainer = skillChooseContainerDarkMagicClass.transform;
                break;
            case SkillClassSO skillClassSO when skillClassSO == SkillManager.Instance.NatureClassSO:
                skillChooseContainer = skillChooseContainerNatureClass.transform;
                break;
            case SkillClassSO skillClassSO when skillClassSO == SkillManager.Instance.FireClassSO:
                skillChooseContainer = skillChooseContainerFireClass.transform;
                break;
            case SkillClassSO skillClassSO when skillClassSO == SkillManager.Instance.WaterClassSO:
                skillChooseContainer = skillChooseContainerWaterClass.transform;
                break;
            case SkillClassSO skillClassSO when skillClassSO == SkillManager.Instance.IceClassSO:
                skillChooseContainer = skillChooseContainerIceClass.transform;
                break;
            case SkillClassSO skillClassSO when skillClassSO == SkillManager.Instance.LightningClassSO:
                skillChooseContainer = skillChooseContainerLightningClass.transform;
                break;
            case SkillClassSO skillClassSO when skillClassSO == SkillManager.Instance.BloodClassSO:
                skillChooseContainer = skillChooseContainerBloodClass.transform;
                break;
            case SkillClassSO skillClassSO when skillClassSO == SkillManager.Instance.HolyClassSO:
                skillChooseContainer = skillChooseContainerHolyClass.transform;
                break;
            case SkillClassSO skillClassSO when skillClassSO == SkillManager.Instance.MetalClassSO:
                skillChooseContainer = skillChooseContainerMetalClass.transform;
                break;
            case SkillClassSO skillClassSO when skillClassSO == SkillManager.Instance.SpiritClassSO:
                skillChooseContainer = skillChooseContainerSpiritClass.transform;
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public void UpdateNavigationUIButtons() {
        // Disable all unavailable buttons
        darkMagicClassButton.gameObject.SetActive(SkillManager.Instance.IsDarkMagicClassSelected());
        natureClassButton.gameObject.SetActive(SkillManager.Instance.IsNatureClassSelected());
        fireClassButton.gameObject.SetActive(SkillManager.Instance.IsFireClassSelected());
        waterClassButton.gameObject.SetActive(SkillManager.Instance.IsWaterClassSelected());
        iceClassButton.gameObject.SetActive(SkillManager.Instance.IsIceClassSelected());
        lightningClassButton.gameObject.SetActive(SkillManager.Instance.IsLightningClassSelected());
        bloodClassButton.gameObject.SetActive(SkillManager.Instance.IsBloodClassSelected());
        holyClassButton.gameObject.SetActive(SkillManager.Instance.IsHolyClassSelected());
        metalClassButton.gameObject.SetActive(SkillManager.Instance.IsMetalClassSelected());
        spiritClassButton.gameObject.SetActive(SkillManager.Instance.IsSpiritClassSelected());
    }

    private void Show() {
        skillTreeUIChild.SetActive(true);
    }
    
    private void Hide() {
        skillTreeUIChild.SetActive(false);
    }

    private void HideAll() {
        ChooseClassUI.SetActive(false);
        DefaultClassUI.SetActive(false);
        DarkMagicClassUI.SetActive(false);
        NatureClassUI.SetActive(false);
        FireClassUI.SetActive(false);
        WaterClassUI.SetActive(false);
        IceClassUI.SetActive(false);
        LightningClassUI.SetActive(false);
        BloodClassUI.SetActive(false);
        HolyClassUI.SetActive(false);
        MetalClassUI.SetActive(false);
        SpiritClassUI.SetActive(false);
    }

    private void ShowChooseClassUI() {
        HideAll();
        ChooseClassUI.SetActive(true);    
    }

    private void ShowDefaultClassUI() {
        HideAll();
        DefaultClassUI.SetActive(true);
    }

    private void ShowDarkMagicClassUI() {
        HideAll();
        DarkMagicClassUI.SetActive(true);
    }

    private void ShowNatureClassUI() {
        HideAll();
        NatureClassUI.SetActive(true);
    }

    private void ShowFireClassUI() {
        HideAll();
        FireClassUI.SetActive(true);
    }

    private void ShowWaterClassUI() {
        HideAll();
        WaterClassUI.SetActive(true);
    }

    private void ShowIceClassUI() {
        HideAll();
        IceClassUI.SetActive(true);
    }

    private void ShowLightningClassUI() {
        HideAll();
        LightningClassUI.SetActive(true);
    }

    private void ShowBloodClassUI() {
        HideAll();
        BloodClassUI.SetActive(true);
    }

    private void ShowHolyClassUI() {
        HideAll();
        HolyClassUI.SetActive(true);
    }

    private void ShowMetalClassUI() {
        HideAll();
        MetalClassUI.SetActive(true);
    }

    private void ShowSpiritClassUI() {
        HideAll();
        SpiritClassUI.SetActive(true);
    }
}