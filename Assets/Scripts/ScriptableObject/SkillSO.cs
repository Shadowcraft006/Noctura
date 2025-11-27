using UnityEngine;
public enum Rarity {
        Common,
        Rare,
        Epic,
        Legendary
    }

[CreateAssetMenu(fileName = "NewSkill", menuName = "Skills/Skill")]
public class SkillSO : ScriptableObject {
    public string skillID;
    public string skillName;
    public Rarity rarity;
    [TextArea] public string description;
    public Sprite icon;
}

// Vorlage für die Skills

