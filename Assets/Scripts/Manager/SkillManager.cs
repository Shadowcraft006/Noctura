using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SkillManager : MonoBehaviour {

    public static SkillManager Instance { get; private set; }

    public int SkillManager_OnActiveClassChanged { get; private set; }

    public event EventHandler OnNewActiveSkillsChanged;

    // Rarity chances
    [SerializeField] private float commonChance = 60f;
    [SerializeField] private float rareChance = 25f;
    [SerializeField] private float epicChance = 12f;
    [SerializeField] private float legendaryChance = 3f;

    private List<RuntimeSkill> activeSkills = new List<RuntimeSkill>();

    private SkillClassSO activeClass;

    // Classes
    [SerializeField] public SkillClassSO DefaultClassSO;
    [SerializeField] public SkillClassSO DarkMagicClassSO;
    [SerializeField] public SkillClassSO NatureClassSO;
    [SerializeField] public SkillClassSO FireClassSO;
    [SerializeField] public SkillClassSO WaterClassSO;
    [SerializeField] public SkillClassSO IceClassSO;
    [SerializeField] public SkillClassSO LightningClassSO;
    [SerializeField] public SkillClassSO BloodClassSO;
    [SerializeField] public SkillClassSO HolyClassSO;
    [SerializeField] public SkillClassSO MetalClassSO;
    [SerializeField] public SkillClassSO SpiritClassSO;

    // Selected Classes
    private bool isDarkMagicClassSelected = false;
    private bool isNatureClassSelected = false;
    private bool isFireClassSelected = false;
    private bool isWaterClassSelected = false;
    private bool isIceClassSelected = false;
    private bool isLightningClassSelected = false;
    private bool isBloodClassSelected = false;
    private bool isHolyClassSelected = false;
    private bool isMetalClassSelected = false;
    private bool isSpiritClassSelected = false;

    // ChooseClassButtons
    [SerializeField] public Button chooseClassDarkMagicButton;
    [SerializeField] public Button chooseClassNatureButton;
    [SerializeField] public Button chooseClassFireButton;
    [SerializeField] public Button chooseClassWaterButton;
    [SerializeField] public Button chooseClassIceButton;
    [SerializeField] public Button chooseClassLightningButton;
    [SerializeField] public Button chooseClassBloodButton;
    [SerializeField] public Button chooseClassHolyButton;
    [SerializeField] public Button chooseClassMetalButton;
    [SerializeField] public Button chooseClassSpiritButton;

    private void Awake() {
        Instance = this;
    }

    private void Start() {
        SetupPlayerSkills();
        AddButtonListeners();
    }

    private void SetupPlayerSkills() {
        PlayerSkillData.Instance.SetupPlayerSkills(new List<SkillClassSO> { DefaultClassSO });
        UpdateActiveClass(DefaultClassSO);
    }

    private Rarity GetRandomRarity() {
        float randome = UnityEngine.Random.value * 100;

        if (randome <= commonChance) {
            return Rarity.Common;
        }
        if (randome <= commonChance + rareChance) {
            return Rarity.Rare;
        }
        if (randome <= commonChance + rareChance + epicChance) {
            return Rarity.Epic;
        }
        if (randome <= commonChance + rareChance + epicChance + legendaryChance) {
            return Rarity.Legendary;
        }

        throw new Exception("Rarity chances don't sum to 100.");
    }

    private RuntimeSkill GetRandomSkill(Rarity rarity, SkillClassSO skillClassSO) {
        List<RuntimeSkill> availableSkills = PlayerSkillData.Instance.GetAvailableSkills(rarity, skillClassSO);
        List<Rarity> rarities = new List<Rarity> { Rarity.Common, Rarity.Rare, Rarity.Epic, Rarity.Legendary };
        for (int i = 0; i < rarities.Count; i++) {
            if (availableSkills.Count == 0) {
                rarity = rarities[i];
                availableSkills = PlayerSkillData.Instance.GetAvailableSkills(rarity, skillClassSO);
            }
        }

        if (availableSkills.Count == 0) {
            return null;
        }

        int randomIndex = UnityEngine.Random.Range(0, availableSkills.Count);
        RuntimeSkill randomSkill = availableSkills[randomIndex];
        return randomSkill;
    }

    private void UpdateActiveSkills(SkillClassSO skillClassSO) {
        activeSkills.RemoveAll(skill => skill.skillClassSO == skillClassSO);

        Rarity rarity = GetRandomRarity();
        RuntimeSkill skill1 = GetRandomSkill(rarity, skillClassSO);
        if (skill1 != null) {
            activeSkills.Add(skill1);
            PlayerSkillData.Instance.OfferSkill(skill1);
        }
        RuntimeSkill skill2 = GetRandomSkill(rarity, skillClassSO);
        if (skill2 != null) {
            activeSkills.Add(skill2);
            PlayerSkillData.Instance.OfferSkill(skill2);
        }

        OnNewActiveSkillsChanged?.Invoke(this, EventArgs.Empty);
    }

    public List<RuntimeSkill> GetActiveSkills() {
        return activeSkills;
    }

    public void UpdateActiveClass(SkillClassSO skillClassSO) {
        activeClass = skillClassSO;  
        UpdateActiveSkills(activeClass);      
    }

    public SkillClassSO GetActiveClass() {
        return activeClass;
    }

    // Get selected classes
    public bool IsDarkMagicClassSelected() {
        return isDarkMagicClassSelected;
    }
    public bool IsNatureClassSelected() {
        return isNatureClassSelected;
    }
    public bool IsFireClassSelected() {
        return isFireClassSelected;
    }
    public bool IsWaterClassSelected() {
        return isWaterClassSelected;
    }
    public bool IsIceClassSelected() {
        return isIceClassSelected;
    }
    public bool IsLightningClassSelected() {
        return isLightningClassSelected;
    }
    public bool IsBloodClassSelected() {
        return isBloodClassSelected;
    }
    public bool IsHolyClassSelected() {
        return isHolyClassSelected;
    }
    public bool IsMetalClassSelected() {
        return isMetalClassSelected;
    }
    public bool IsSpiritClassSelected() {
        return isSpiritClassSelected;
    }

    private void AddButtonListeners() {
        chooseClassDarkMagicButton.onClick.AddListener(() => {
            isDarkMagicClassSelected = true;
            PlayerSkillData.Instance.AddClass(DarkMagicClassSO);
            UpdateActiveClass(DarkMagicClassSO);
        });
        chooseClassNatureButton.onClick.AddListener(() => {
            isNatureClassSelected = true;
            PlayerSkillData.Instance.AddClass(NatureClassSO);
            UpdateActiveClass(NatureClassSO);
        });
        chooseClassFireButton.onClick.AddListener(() => {
            isFireClassSelected = true;
            PlayerSkillData.Instance.AddClass(FireClassSO);
            UpdateActiveClass(FireClassSO);
        });
        chooseClassWaterButton.onClick.AddListener(() => {
            isWaterClassSelected = true;
            PlayerSkillData.Instance.AddClass(WaterClassSO);
            UpdateActiveClass(WaterClassSO);
        });
        chooseClassIceButton.onClick.AddListener(() => {
            isIceClassSelected = true;
            PlayerSkillData.Instance.AddClass(IceClassSO);
            UpdateActiveClass(IceClassSO);
        });
        chooseClassLightningButton.onClick.AddListener(() => {
            isLightningClassSelected = true;
            PlayerSkillData.Instance.AddClass(LightningClassSO);
            UpdateActiveClass(LightningClassSO);
        });
        chooseClassBloodButton.onClick.AddListener(() => {
            isBloodClassSelected = true;
            PlayerSkillData.Instance.AddClass(BloodClassSO);
            UpdateActiveClass(BloodClassSO);
        });
        chooseClassHolyButton.onClick.AddListener(() => {
            isHolyClassSelected = true;
            PlayerSkillData.Instance.AddClass(HolyClassSO);
            UpdateActiveClass(HolyClassSO);
        });
        chooseClassMetalButton.onClick.AddListener(() => {
            isMetalClassSelected = true;
            PlayerSkillData.Instance.AddClass(MetalClassSO);
            UpdateActiveClass(MetalClassSO);
        });
        chooseClassSpiritButton.onClick.AddListener(() => {
            isSpiritClassSelected = true;
            PlayerSkillData.Instance.AddClass(SpiritClassSO);
            UpdateActiveClass(SpiritClassSO);
        });
    }
}