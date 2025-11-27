using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class SkillButtonTemplateSingleUI : MonoBehaviour {

    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI skillNameText;

    public void SetSkillSO(SkillSO skillSO) {
        icon.sprite = skillSO.icon;
        skillNameText.text = skillSO.skillName;
    }

    public void SetupButtonListener(RuntimeSkill runtimeSkill) {
        SetSkillSO(runtimeSkill.skillAsset);
        GetComponent<Button>().onClick.AddListener(() => {
            PlayerSkillData.Instance.SelectSkill(runtimeSkill);
        });
    }

}
