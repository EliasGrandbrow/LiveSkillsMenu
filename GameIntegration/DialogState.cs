using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace LiveSkillsMenu;

internal sealed class DialogState
{
    private readonly Player _player;
    private readonly List<SkillRow> _rows = [];
    private float _nextPollSeconds;

    internal static ConditionalWeakTable<SkillsDialog, DialogState> ByDialog { get; } = [];

    public DialogState(Player player, List<GameObject> elements)
    {
        _player = player;
        var skills = player.GetSkills().GetSkillList();
        for (var index = 0; index < skills.Count; index++)
        {
            _rows.Add(new SkillRow(elements[index], skills[index].m_info.m_skill));
        }
        _nextPollSeconds = Time.unscaledTime + 0.2f;
    }

    public void Refresh(SkillsDialog skillsDialog, List<GameObject> elements, ref int selectionIndex, float baseHeight)
    {
        var nowSeconds = Time.unscaledTime;
        if (nowSeconds < _nextPollSeconds || !_player || _player != Player.m_localPlayer)
        {
            return;
        }
        _nextPollSeconds = nowSeconds + 0.2f;
        var skills = _player.GetSkills();
        var skillList = skills.GetSkillList();
        var layoutChanged = elements.Count != skillList.Count;
        var selectedType = (uint)selectionIndex < (uint)_rows.Count ? _rows[selectionIndex].SkillType : (Skills.SkillType?)null;
        for (var index = 0; index < skillList.Count; index++)
        {
            var skill = skillList[index];
            var skillType = skill.m_info.m_skill;
            if (index == _rows.Count)
            {
                if (index == elements.Count)
                {
                    elements.Add(Object.Instantiate(skillsDialog.m_elementPrefab, skillsDialog.m_listRoot, false));
                }
                elements[index].SetActive(true);
                _rows.Add(new SkillRow(elements[index], skillType));
                _rows[index].Bind(skillsDialog, skill, index);
                layoutChanged = true;
            }
            else if (_rows[index].SkillType != skillType)
            {
                _rows[index].Bind(skillsDialog, skill, index);
                layoutChanged = true;
            }
            _rows[index].Refresh(skill, skills.GetSkillLevel(skillType));
        }
        if (layoutChanged)
        {
            for (var index = elements.Count - 1; index >= skillList.Count; index--)
            {
                Object.Destroy(elements[index]);
                elements.RemoveAt(index);
            }
            if (_rows.Count > skillList.Count)
            {
                _rows.RemoveRange(skillList.Count, _rows.Count - skillList.Count);
            }
            var position = skillsDialog.m_listRoot.anchoredPosition;
            skillsDialog.m_listRoot.SetSizeWithCurrentAnchors(
                RectTransform.Axis.Vertical,
                Mathf.Max(baseHeight, skillList.Count * skillsDialog.m_spacing)
            );
            skillsDialog.m_listRoot.anchoredPosition = position;
            var newIndex = _rows.FindIndex(row => row.SkillType == selectedType);
            var priorIndex = selectionIndex;
            selectionIndex = newIndex >= 0 ? newIndex : Mathf.Clamp(selectionIndex, 0, Mathf.Max(0, _rows.Count - 1));
            if (priorIndex != selectionIndex && _rows.Count > 0 && ZInput.IsExclusiveGamepadActive())
            {
                UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(elements[selectionIndex]);
            }
        }
        var totalText =
            $"<color=orange>{skills.GetTotalSkill():0}</color><color=white> / </color><color=orange>{skills.GetTotalSkillCap():0}</color>";
        if (skillsDialog.m_totalSkillText.text != totalText)
        {
            skillsDialog.m_totalSkillText.text = totalText;
        }
    }
}
