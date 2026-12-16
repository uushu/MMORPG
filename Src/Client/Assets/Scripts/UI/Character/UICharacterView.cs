using UnityEngine;

namespace UI
{
    public class UICharacterView : MonoBehaviour
    {
        public Animator animator;
        public RuntimeAnimatorController femaleIdle;
        public RuntimeAnimatorController maleIdle;
        public GameObject[] femaleOutfit;
        public GameObject[] maleOutfit;
        public GameObject[] femaleFaces;
        public GameObject[] maleFaces;
        public GameObject[] hairStyles;

        public void Show(bool male, int face, int hair)
        {
            var idle = male ? maleIdle : femaleIdle;
            if (animator.runtimeAnimatorController != idle) animator.runtimeAnimatorController = idle;
            foreach (var part in femaleOutfit) part.SetActive(!male);
            foreach (var part in maleOutfit) part.SetActive(male);
            ShowPart(femaleFaces, male ? -1 : face);
            ShowPart(maleFaces, male ? face : -1);
            ShowPart(hairStyles, hair);
        }

        private static void ShowPart(GameObject[] parts, int index)
        {
            for (int i = 0; i < parts.Length; i++)
                parts[i].SetActive(i == index);
        }
    }
}
