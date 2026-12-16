using System.Collections;
using System.Collections.Generic;
using Models;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIQuestItem : ListView.ListViewItem
{

	public TMP_Text title;
	public Image background;
	public Sprite normalBg;
	public Sprite selectedBg;
	public Quest quest;

	public override void OnSelected(bool selected)
	{
		this.background.overrideSprite = selected ? selectedBg : normalBg;
	}

	

	void Start()
	{
		
	}

	public void SetQuestInfo(Quest item)
	{
		this.quest = item;
		if (this.title != null) this.title.text = this.quest.Define.Name;
	}
}
