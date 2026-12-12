using System.Collections;
using Manager;
using Service;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LoadingManager : MonoBehaviour
{
    public GameObject UITips;
    public GameObject UILoading;
    public GameObject UILogin;
    public Slider progressBar;
    public TMP_Text progressText;
    public TMP_Text progressNumber;

    [SerializeField] private GameObject loginPanel;
    [SerializeField] private GameObject registerPanel;
    

    private IEnumerator Start()
    {
        log4net.Config.XmlConfigurator.ConfigureAndWatch(new System.IO.FileInfo("log4net.xml"));
        UnityLogger.Init();
        Common.Log.Init("Unity");
        Common.Log.Info("LoadingManager start");

        UITips.SetActive(true);
        UILoading.SetActive(false);
        UILogin.SetActive(false);

        SetProgress(0f);
        yield return new WaitForSeconds(2f);
        UILoading.SetActive(true);
        yield return new WaitForSeconds(1f);
        UITips.SetActive(false);

        // 配置表加载 
        yield return DataManager.Instance.LoadData(p =>
        {
            SetProgress(p*0.8f);
        });
        
        SetProgress(.95f);
        yield return null;

        MapService.Instance.Init();
        UserService.Instance.Init();
        ShopManager.Instance.Init();
        StatusService.Instance.Init();
        FriendService.Instance.Init();
        TeamService.Instance.Init();
        GuildService.Instance.Init();
        ChatService.Instance.Init();
        SoundManager.Instance.PlayMusic(SoundDefine.Music_Login);
        
        SetProgress(1f);
        yield return new WaitForSeconds(1f);
        
        UILoading.SetActive(false);
        UILogin.SetActive(true);
    }

    private void SetProgress(float progress)
    {
        progress = Mathf.Clamp01(progress);
        if (progressBar != null)
            progressBar.normalizedValue = progress;
        if(progressNumber != null)
            progressNumber.text =$"{Mathf.RoundToInt(progress * 100)}%";
        
    }

   
}
