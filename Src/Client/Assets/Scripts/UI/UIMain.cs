
using Manager;
using Models;
using Service;
using UI;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UIMain : MonoSingleton<UIMain>
{
	public TMP_Text name;
	public TMP_Text level;

	// public UITeam TeamWindow;

	protected override void OnStart()
	{
		UserService.Instance.OnCharacterEnter += UpdateInfo;
		UpdateInfo();
	}

	private void OnDestroy()
	{
		UserService.Instance.OnCharacterEnter -= UpdateInfo;
	}

	void Update()
	{
		
	}

	void UpdateInfo()
	{
		this.name.text = string.Format("{0} [{1}]",User.Instance.CurrentCharacter.Name,User.Instance.CurrentCharacter.Id);
		this.level.text = User.Instance.CurrentCharacter.Level.ToString();

	}

	public void OnClickUISetting()
	{
		UIManager.Instance.Show<UISetting>();
	}
	
	public void OnClickUIBag()
	{
		 UIManager.Instance.Show<UIBag>();
	}
	public void OnClickUIEquip()
	{
		 UIManager.Instance.Show<UIEquip>();
	}

	public void OnClickUIQuestSystem()
	{
		UIManager.Instance.Show<UIQuestSystem>();
	}
	
	
	public void OnClickUIFriend()
	{
		UIManager.Instance.Show<UIFriend>();
	}
	
	public void OnClickUIGuild()
	{
		GuildManager.Instance.ShowGuild();
	}
	
	public void OnClickUIRide()
	{
		UIManager.Instance.Show<UIRide>();
	}
	
	
	
	public void OnClickUISkill()
	{
		
	}

	
	// public void ShowTeamUI(bool show)
	// {
	// 	TeamWindow.ShowTeam(show);
	// }
}
