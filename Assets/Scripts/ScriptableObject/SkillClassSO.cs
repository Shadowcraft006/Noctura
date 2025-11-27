using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkillClass", menuName = "Skills/SkillClass")]
    public class SkillClassSO : ScriptableObject {
        public string className;
        public List<SkillSO> skills = new();
        public Sprite icon;
}

// Vorlage für die Skill Klassen