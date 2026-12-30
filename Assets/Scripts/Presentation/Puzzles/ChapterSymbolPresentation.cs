using UnityEngine;
using UnityEngine.UI;

namespace Repaired.Presentation
{
    public sealed class ChapterSymbolPresentation : MonoBehaviour
    {
        [SerializeField] private Image source;
        [SerializeField] private ChapterPuzzleGraphic drawing;
        [SerializeField] private Sprite[] symbols;
        private Sprite observed;
        public void Configure(Image image,ChapterPuzzleGraphic graphic,Sprite[] choices)
        {source=image;drawing=graphic;symbols=(Sprite[])choices.Clone();source.enabled=false;Refresh();}
        private void LateUpdate(){if(source && source.sprite!=observed)Refresh();}
        private void Refresh()
        {
            observed=source.sprite;
            int index=System.Array.IndexOf(symbols,observed);
            if(index<0){drawing.enabled=false;return;}drawing.enabled=true;
            drawing.Kind=index switch {0=>ChapterPuzzleGraphic.Shape.Waves,1=>ChapterPuzzleGraphic.Shape.Wrench,2=>ChapterPuzzleGraphic.Shape.Sunflower,3=>ChapterPuzzleGraphic.Shape.Star,4=>ChapterPuzzleGraphic.Shape.Book,_=>ChapterPuzzleGraphic.Shape.Bird};
        }
    }
}
