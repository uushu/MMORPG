using System.Collections.Generic;
using Models;
using Service;
using SkillBridge.Message;
using UI;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UICharacterSelect : MonoBehaviour
{
    public GameObject createPanel;
    public GameObject selectPanel;
    public TMP_InputField charName;
    public Transform uiCharList;
    public GameObject uiCharInfo;
    public ListView listView;
    public UICharacterView characterView;
    public Button cancelButton;
    public Button createButton;
    public Button enterButton;
    public Button genderButton;
    public Button previousFace;
    public Button nextFace;
    public Button previousHair;
    public Button nextHair;
    public TMP_Text faceValue;
    public TMP_Text hairValue;
    public TMP_Text errorText;
    public bool IsReady { get; private set; }

    // 按界面顺序列出 P09 发型编号，首项为该性别的默认款。
    private static readonly int[] MaleHairIds = { 1, 3, 4, 6, 7, 12, 13 };
    private static readonly int[] FemaleHairIds = { 8, 2, 6, 7, 9, 10, 11 };
    private int[] HairIds => _appearance.male ? MaleHairIds : FemaleHairIds;

    [System.Serializable]
    private class Appearance
    {
        public bool male;
        public int face;
        // 与已有本地外观存档一致，保存完整模型数组的零基下标。
        public int hair = FemaleHairIds[0] - 1;
    }

    private Appearance _appearance;
    private List<NCharacterInfo> _characters;
    private int _selected = -1;
    private bool _creating;
    private bool _online;
    private string _accountKey;
    private readonly Dictionary<int, Appearance> _previews = new Dictionary<int, Appearance>();
    private int FaceCount => _appearance.male ? characterView.maleFaces.Length : characterView.femaleFaces.Length;

    private void Start()
    {
        listView.onItemSelected += OnCharacterSelected;
        charName.onValueChanged.AddListener(_ => errorText.text = string.Empty);
        genderButton.onClick.AddListener(SwitchGender);
        previousFace.onClick.AddListener(() => ChangeFace(-1));
        nextFace.onClick.AddListener(() => ChangeFace(1));
        previousHair.onClick.AddListener(() => ChangeHair(-1));
        nextHair.onClick.AddListener(() => ChangeHair(1));

        var user = User.Instance.Info;
        _online = user?.Player != null;
        _characters = user?.Player?.Characters ?? new List<NCharacterInfo>();
        enterButton.interactable = _online;
        if (_online)
        {
            _accountKey = $"CharacterSelect.{user.Player.Id}.";
            UserService.Instance.OnCharacterCreate += OnCharacterCreate;
            UserService.Instance.OnCharacterEnter += RememberCharacter;
        }
        RefreshList(_online ? PlayerPrefs.GetInt(_accountKey + "Last", -1) : -1);
        IsReady = true;
    }

    private void OnDestroy()
    {
        if (listView) listView.onItemSelected -= OnCharacterSelected;
        if (!_online) return;
        UserService.Instance.OnCharacterCreate -= OnCharacterCreate;
        UserService.Instance.OnCharacterEnter -= RememberCharacter;
    }

    private void RememberCharacter()
    {
        int id = User.Instance.CurrentCharacter.Id;
        PlayerPrefs.SetInt(_accountKey + "Last", id);
        if (_selected >= 0 && _characters[_selected].Id == id && PlayerPrefs.HasKey(_accountKey + "Appearance." + id))
            RememberPortrait(id);
    }

    private void RememberPortrait(int id)
    {
        string prefix = _appearance.male ? "Male_" : "Female_";
        PlayerPrefs.SetString("FriendPortrait." + id, prefix + (_appearance.hair + 1).ToString("00"));
    }

    private void RefreshList(int preferredId)
    {
        listView.RemoveAll();
        _selected = -1;
        if (_characters.Count == 0)
        {
            InitCharacterCreate();
            return;
        }
        selectPanel.SetActive(true);
        createPanel.SetActive(false);
        UICharInfo selected = null;
        for (int i = 0; i < _characters.Count; i++)
        {
            var item = Instantiate(uiCharInfo, uiCharList, false).GetComponent<UICharInfo>();
            item.Bind(_characters[i], i);
            listView.AddItem(item);
            item.gameObject.SetActive(true);
            if (i == 0 || _characters[i].Id == preferredId) selected = item;
        }
        listView.SelectedItem = selected;
        var scroll = uiCharList.GetComponentInParent<ScrollRect>();
        scroll.StopMovement();
        scroll.verticalNormalizedPosition = _characters.Count <= 1 ? 1f : 1f - (float)_selected / (_characters.Count - 1);
    }

    private void OnCharacterSelected(ListView.ListViewItem item)
    {
        _selected = ((UICharInfo)item).characterIdx;
        ShowSelected();
    }

    private void ShowSelected()
    {
        int id = _characters[_selected].Id;
        if (!_previews.TryGetValue(id, out _appearance))
        {
            string key = _accountKey + "Appearance." + id;
            _appearance = _online && PlayerPrefs.HasKey(key)
                ? JsonUtility.FromJson<Appearance>(PlayerPrefs.GetString(key)) : new Appearance();
        }
        UpdateAppearance();
    }

    public void InitCharacterCreate()
    {
        selectPanel.SetActive(false);
        createPanel.SetActive(true);
        cancelButton.gameObject.SetActive(_characters.Count > 0);
        var buttonRect = (RectTransform)createButton.transform;
        var position = buttonRect.anchoredPosition;
        position.x = _characters.Count > 0 ? 121 : 0;
        buttonRect.anchoredPosition = position;
        charName.text = string.Empty;
        errorText.text = string.Empty;
        _appearance = new Appearance();
        UpdateAppearance();
    }

    public void CancelCreate()
    {
        if (_creating || _selected < 0) return;
        createPanel.SetActive(false);
        selectPanel.SetActive(true);
        ShowSelected();
    }

    private void SwitchGender()
    {
        if (_creating) return;
        _appearance.male = !_appearance.male;
        UpdateAppearance();
    }

    private void ChangeFace(int step)
    {
        if (_creating) return;
        _appearance.face = (_appearance.face + step + FaceCount) % FaceCount;
        UpdateAppearance();
    }

    private void ChangeHair(int step)
    {
        if (_creating) return;
        var ids = HairIds;
        int index = System.Array.IndexOf(ids, _appearance.hair + 1);
        _appearance.hair = ids[(index + step + ids.Length) % ids.Length] - 1;
        UpdateAppearance();
    }

    private void UpdateAppearance()
    {
        if (_appearance.face < 0 || _appearance.face >= FaceCount) _appearance.face = 0;
        var ids = HairIds;
        int hairIndex = System.Array.IndexOf(ids, _appearance.hair + 1);
        if (hairIndex < 0)
        {
            hairIndex = 0;
            _appearance.hair = ids[0] - 1;
        }
        characterView.Show(_appearance.male, _appearance.face, _appearance.hair);
        faceValue.text = (_appearance.face + 1).ToString("00");
        hairValue.text = (hairIndex + 1).ToString("00");
    }

    public void OnClickCreate()
    {
        if (_creating) return;
        string nickname = charName.text.Trim();
        if (nickname.Length == 0 || _characters.Exists(c => c.Name == nickname))
        {
            errorText.text = nickname.Length == 0 ? "请输入角色昵称" : "该昵称已使用";
            return;
        }
        errorText.text = string.Empty;
        if (!_online)
        {
            // 直接从选角场景运行时只在本次预览中保留角色。
            var preview = new NCharacterInfo { Id = _characters.Count + 1, Level = 1, Name = nickname };
            _characters.Add(preview);
            _previews[preview.Id] = _appearance;
            RefreshList(preview.Id);
            return;
        }
        SetPending(true);
        // 旧服务端用 Class 作为初始配置表的主键，不能传 None。
        UserService.Instance.SendCharacterCreate(nickname, CharacterClass.Warrior);
    }

    private void SetPending(bool pending)
    {
        _creating = pending;
        createButton.interactable = cancelButton.interactable = charName.interactable = !pending;
    }

    private void OnCharacterCreate(Result result, string message)
    {
        if (!_creating) return;
        SetPending(false);
        var created = _characters.FindLast(c => c.Name == charName.text.Trim());
        if (result != Result.Success || created == null)
        {
            errorText.text = string.IsNullOrEmpty(message) ? "创建失败，请重试" : message;
            return;
        }
        PlayerPrefs.SetString(_accountKey + "Appearance." + created.Id, JsonUtility.ToJson(_appearance));
        RememberPortrait(created.Id);
        RefreshList(created.Id);
    }

    public void OnClickPlay()
    {
        if (_online && _selected >= 0) UserService.Instance.SendGameEnter(_selected);
    }
}
