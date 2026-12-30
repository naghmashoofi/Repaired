using UnityEngine;
using UnityEngine.UI;

namespace Repaired.Presentation
{
    public sealed class ChapterScrewPresentation : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private ChapterPuzzleGraphic drawing;
        public void Configure(Button owner,ChapterPuzzleGraphic graphic){button=owner;drawing=graphic;Refresh();}
        private void LateUpdate()=>Refresh();
        private void Refresh(){if(button && drawing)drawing.enabled=button.interactable;}
    }
}
