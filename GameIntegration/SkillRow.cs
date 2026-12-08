using TMPro;
using UnityEngine;

namespace LiveSkillsMenu;

internal sealed class SkillRow
{
    private readonly GameObject _gameObject;
    private readonly TMP_Text _levelText;
    private readonly TMP_Text _bonusText;
    private readonly GuiBar _baseBar;
    private readonly GuiBar _effectiveBar;
    private readonly GuiBar _progressBar;
    private float _baseLevel = float.NaN;
    private float _effectiveLevel = float.NaN;
    private float _progress = float.NaN;

    public SkillRow(GameObject gameObject, Skills.SkillType skillType)
    {
        _gameObject = gameObject;
        SkillType = skillType;
        _levelText = Find<TMP_Text>("leveltext");
        _bonusText = Find<TMP_Text>("bonustext");
        _baseBar = Find<GuiBar>("levelbar");
        _effectiveBar = Find<GuiBar>("levelbar_total");
        _progressBar = Find<GuiBar>("currentlevel");
    }

    public Skills.SkillType SkillType { get; }

    private T Find<T>(string name)
        where T : Component
    {
        return Utils.FindChild(_gameObject.transform, name).GetComponent<T>();
    }

    public void Refresh(Skills.Skill skill, float effectiveLevel)
    {
        var baseLevel = skill.m_level;
        var baseLevelChanged = _baseLevel != baseLevel;
        var effectiveLevelChanged = _effectiveLevel != effectiveLevel;
        if (baseLevelChanged || effectiveLevelChanged)
        {
            UpdateBonus(baseLevel, effectiveLevel);
        }
        if (baseLevelChanged)
        {
            _baseLevel = baseLevel;
            var level = ((int)baseLevel).ToString();
            if (_levelText.text != level)
            {
                _levelText.text = level;
            }
            _baseBar.SetValue(baseLevel / 100f);
        }
        if (effectiveLevelChanged)
        {
            _effectiveLevel = effectiveLevel;
            _effectiveBar.SetValue(effectiveLevel / 100f);
        }
        var progress = skill.GetLevelPercentage();
        if (_progress != progress)
        {
            _progress = progress;
            _progressBar.SetValue(progress);
        }
    }

    private void UpdateBonus(float baseLevel, float effectiveLevel)
    {
        var showBonus = effectiveLevel != Mathf.Floor(baseLevel);
        if (_bonusText.gameObject.activeSelf != showBonus)
        {
            _bonusText.gameObject.SetActive(showBonus);
        }
        if (showBonus)
        {
            var bonus = (effectiveLevel - baseLevel).ToString("+0");
            if (_bonusText.text != bonus)
            {
                _bonusText.text = bonus;
            }
        }
    }
}
