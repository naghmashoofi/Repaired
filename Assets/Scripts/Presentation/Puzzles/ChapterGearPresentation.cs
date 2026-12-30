using Repaired.Puzzles;
using UnityEngine;
using UnityEngine.UI;

namespace Repaired.Presentation
{
    // Presentation only: input state arrives from the existing puzzle controller.
    public sealed class ChapterGearPresentation : MonoBehaviour
    {
        [SerializeField] private RectTransform input,compoundDriven,compoundDriver,output,idler;
        [SerializeField] private RectTransform[] mounts;
        [SerializeField] private RectTransform idlerMount;
        [SerializeField] private Text frontLayerLabel;
        [SerializeField] private RectTransform frontLayerBar;
        private int[] state={0,0,0};
        private bool running;
        private int outputRpm;
        public static Vector2 ToPanel(Vector2 point)=>(point-new Vector2(80,0))*1.5f+new Vector2(0,-35);
        public void Configure(RectTransform a,RectTransform b,RectTransform c,RectTransform d,RectTransform e,RectTransform[] sockets,RectTransform reversingSocket)
        {input=a;compoundDriven=b;compoundDriver=c;output=d;idler=e;mounts=sockets;idlerMount=reversingSocket;SetGearArrangement(new[]{0,0,0});}
        public void ConfigureLayerLegend(Text label,RectTransform bar)
        {frontLayerLabel=label;frontLayerBar=bar;SetGearArrangement(state);}
        public void SetGearArrangement(int[] draft)
        {
            if(draft==null || draft.Length!=3 || !GearModel.EvaluateGear(draft).Valid)return;
            state=(int[])draft.Clone();running=false;
            if(frontLayerLabel)frontLayerLabel.text=state[0]>0?"Front "+state[1]+"T":"Front driver";
            if(frontLayerBar)frontLayerBar.sizeDelta=new Vector2(8,state[1]==24?60:30);
            input.anchoredPosition=ToPanel(Vector2.zero);output.anchoredPosition=ToPanel(new Vector2(160,0));
            for(int i=0;i<mounts.Length;i++)mounts[i].anchoredPosition=ToPanel(ChapterPuzzleGeometry.CompoundAxle(i+1));
            bool mounted=state[0]>0;compoundDriven.gameObject.SetActive(mounted);compoundDriver.gameObject.SetActive(mounted);idler.gameObject.SetActive(mounted && state[2]==1);
            if(!mounted)return;
            compoundDriven.anchoredPosition=compoundDriver.anchoredPosition=ToPanel(ChapterPuzzleGeometry.CompoundAxle(state[0]));
            float diameter=(ChapterPuzzleGeometry.PitchRadius(state[1])+3)*3;
            compoundDriver.sizeDelta=Vector2.one*diameter;
            compoundDriver.GetComponent<ChapterPuzzleGraphic>().Teeth=state[1];
            if(state[0]>=3)idler.anchoredPosition=idlerMount.anchoredPosition=ToPanel(ChapterPuzzleGeometry.IdlerAxle(state[0]));
        }
        public void TestGear(int[] draft)
        {
            SetGearArrangement(draft);var result=GearModel.EvaluateGear(draft);
            if(!result.Valid)return;outputRpm=result.SignedRpm;running=true;
        }
        private void Update()
        {
            if(!running)return;
            void Turn(RectTransform item,float rpm){if(item && item.gameObject.activeSelf)item.Rotate(0,0,-rpm*6*Time.unscaledDeltaTime);}
            Turn(input,120);if(state[0]>0){Turn(compoundDriven,-60);Turn(compoundDriver,-60);}
            if(state[2]==1)Turn(idler,60*state[1]/12f);Turn(output,outputRpm);
        }
        private void OnDisable()=>running=false;
    }
}

