using UnityEngine;
using UnityEngine.Events;
using TMPro;
using UnityEngine.UI;


namespace UI
{
    public class UIMessageBox :MonoBehaviour
    {
        public TMP_Text title;
        public TMP_Text message;
        public Image[] icons;
        public Button btnYes;
        public Button btnNo;
        public Button btnClose;

        public TMP_Text btnYesTitle;
        public TMP_Text btnNoTitle;

        public UnityAction OnYes;
        public UnityAction OnNo;

        void Start()
        {
            
        }

        void Update()
        {
            
        }

        public void Init(string title, string message, MessageBoxType type = MessageBoxType.Information, string btnOK = "", string btnCancel = "")
        {
            if (!string.IsNullOrEmpty(title)) this.title.text = title;
            this.message.text = message;
            this.icons[0].enabled = type == MessageBoxType.Information;
            this.icons[1].enabled = type == MessageBoxType.Confirm;
            this.icons[2].enabled = type == MessageBoxType.Error;

            if (!string.IsNullOrEmpty(btnOK)) this.btnYesTitle.text = btnOK;
            if (!string.IsNullOrEmpty(btnCancel)) this.btnNoTitle.text = btnCancel;

            this.btnYes.onClick.AddListener(OnClickYes);
            this.btnNo.onClick.AddListener(OnClickNo);

            this.btnNo.gameObject.SetActive(type == MessageBoxType.Confirm);

            if (type == MessageBoxType.Error)
                SoundManager.Instance.PlaySound(SoundDefine.SFX_Message_Error);
            else
                SoundManager.Instance.PlaySound(SoundDefine.SFX_Message_Info);
        }


        void OnClickYes()
        {
            SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Confirm);
            Destroy(this.gameObject);
            if (this.OnYes != null)
                this.OnYes();
        }
        void OnClickNo()
        {
            SoundManager.Instance.PlaySound(SoundDefine.SFX_UI_Win_Close);
            Destroy(this.gameObject);
            if (this.OnNo != null)
                this.OnNo();
        }
    }
}