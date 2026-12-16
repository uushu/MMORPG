using SkillBridge.Message;
using TMPro;
using UnityEngine.UI;

public class UICharInfo : ListView.ListViewItem
{
    public TMP_Text charName;
    public TMP_Text level;
    public Image hightLight;
    public int characterIdx;

    public void Bind(NCharacterInfo info, int index)
    {
        characterIdx = index;
        charName.text = info.Name;
        level.text = info.Level > 0 ? $"Lv.{info.Level}" : string.Empty;
        OnSelected(false);
    }

    public override void OnSelected(bool selected)
    {
        hightLight.gameObject.SetActive(selected);
    }
}
