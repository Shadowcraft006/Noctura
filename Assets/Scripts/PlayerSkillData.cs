using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using System;
using UnityEngine;

public class PlayerSkillData {
    public static PlayerSkillData Instance { get; private set; } = new PlayerSkillData();

    public event EventHandler OnSkillSelected;

    public List<RuntimeSkill> runtimeSkills = new();
    public List<SkillSO> selectedSkills = new();
    private HashSet<SkillSO> uniqueSkills = new(); // Schnelleres Prüfen auf Duplikate
    [SerializeField] private int selectedClassCount;
    [SerializeField] private int maxClassCount = 3; 

    public void SetupPlayerSkills(List<SkillClassSO> selectedClasses) {
        runtimeSkills.Clear();
        uniqueSkills.Clear();
        foreach (SkillClassSO skillClass in selectedClasses) {
            AddClass(skillClass);
        }
    }

    public void AddClass(SkillClassSO newClass) {
        if (selectedClassCount >= maxClassCount) return;

        if (newClass.skills.Count <= 0) {
            Debug.LogWarning($"Class {newClass.className} has no skills to add.");
            return;
        }
       
       selectedClassCount++;

        foreach (SkillSO skill in newClass.skills) {
            if (uniqueSkills.Add(skill)) { 
                SkillTreeUI.Instance.UpdateNavigationUIButtons();
                RuntimeSkill runtimeSkill = new RuntimeSkill(skill);
                runtimeSkills.Add(runtimeSkill);
                runtimeSkill.skillClassSO = newClass; 
            }
        }
    }

    public List<RuntimeSkill> GetAvailableSkills(Rarity rarity, SkillClassSO skillClassSO) {
        return runtimeSkills
            .Where(rs => !rs.alreadyOffered && rs.skillAsset.rarity == rarity && rs.skillClassSO == skillClassSO)
            .ToList();
    }

    public void OfferSkill(RuntimeSkill skill) {
        skill.alreadyOffered = true;
    }

    public void SelectSkill(RuntimeSkill skill) {
        skill.selected = true;
        selectedSkills.Add(skill.skillAsset);
        SkillManager.Instance.UpdateActiveClass(skill.skillClassSO);
        OnSkillSelected?.Invoke(this, EventArgs.Empty);
    }
}

// Hier kann werden die RuntimeSkills erstellt für die ausgewählten Klassen
    // Mann kann neue klassen hinzufügen und sich die verfügbaren Skills anzeigen lassen
    // Man kann auch den Verfügbarkeitsstatus ändern 