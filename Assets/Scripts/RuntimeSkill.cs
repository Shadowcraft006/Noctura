using System;

[Serializable]
public class RuntimeSkill {
    public SkillSO skillAsset;
    public bool alreadyOffered = false;
    public bool selected = false;
    public SkillClassSO skillClassSO; 

    public RuntimeSkill(SkillSO skill) {
        skillAsset = skill;
    }
}

// Ist eine Kopie von den SO, nur dass man hier noch Werte ändern kann
    // Müssen erstellt werden für die ausgewählten Klassen