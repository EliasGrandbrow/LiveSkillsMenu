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

    internal bool IsRebuilding { get; private set; }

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

    public int Refresh(SkillsDialog skillsDialog, List<GameObject> elements, int selectionIndex)
    {
        var nowSeconds = Time.unscaledTime;
        if (nowSeconds < _nextPollSeconds || !_player || _player != Player.m_localPlayer)
        {
            return selectionIndex;
        }
        _nextPollSeconds = nowSeconds + 0.2f;
        var skills = _player.GetSkills();
        var skillList = skills.GetSkillList();
        if (HasSkillListChanged(skillList))
        {
            return RebuildSkillList(skillsDialog, elements, selectionIndex);
        }

        for (var index = 0; index < skillList.Count; index++)
        {
            var skill = skillList[index];
            _rows[index].Refresh(skill, skills.GetSkillLevel(skill.m_info.m_skill));
        }

        var totalText =
            $"<color=orange>{skills.GetTotalSkill():0}</color><color=white> / </color><color=orange>{skills.GetTotalSkillCap():0}</color>";
        if (skillsDialog.m_totalSkillText.text != totalText)
        {
            skillsDialog.m_totalSkillText.text = totalText;
        }

        return selectionIndex;
    }

    private bool HasSkillListChanged(List<Skills.Skill> skillList)
    {
        if (_rows.Count != skillList.Count)
        {
            return true;
        }

        for (var index = 0; index < skillList.Count; index++)
        {
            if (_rows[index].SkillType != skillList[index].m_info.m_skill)
            {
                return true;
            }
        }

        return false;
    }

    private int RebuildSkillList(SkillsDialog skillsDialog, List<GameObject> elements, int selectionIndex)
    {
        var position = skillsDialog.m_listRoot.anchoredPosition;
        var selectedType = (uint)selectionIndex < (uint)_rows.Count ? _rows[selectionIndex].SkillType : (Skills.SkillType?)null;
        IsRebuilding = true;
        try
        {
            skillsDialog.Setup(_player);
        }
        finally
        {
            IsRebuilding = false;
        }

        var rebuiltState = ByDialog.GetValue(skillsDialog, _ => new DialogState(_player, elements));
        // Vanilla navigation uses the entire element list, including any inactive pooled rows.
        for (var index = elements.Count - 1; index >= rebuiltState._rows.Count; index--)
        {
            Object.Destroy(elements[index]);
            elements.RemoveAt(index);
        }

        var newIndex = rebuiltState._rows.FindIndex(row => row.SkillType == selectedType);
        selectionIndex = newIndex >= 0 ? newIndex : Mathf.Clamp(selectionIndex, 0, Mathf.Max(0, rebuiltState._rows.Count - 1));
        if (rebuiltState._rows.Count > 0 && ZInput.IsExclusiveGamepadActive())
        {
            UnityEngine.EventSystems.EventSystem.current.SetSelectedGameObject(elements[selectionIndex]);
        }
        skillsDialog.m_listRoot.anchoredPosition = position;
        return selectionIndex;
    }
}
