using System;
using System.Collections;
using System.Linq;
using Repaired.Puzzles;
using Repaired.RunState;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class ChapterContinuation : MonoBehaviour
{
    [Serializable] public sealed class Exchange { public string[] text; public bool[] npc; }
    [SerializeField] private ChapterWorld world;
    [SerializeField] private ChapterDialogue dialogue;
    [SerializeField] private ChapterPuzzleReceiver receiver;
    [SerializeField] private ChapterNotebookUI notebook;
    [SerializeField] private HorizontalMovement movement;
    [SerializeField] private PlayerInteraction interaction;
    [SerializeField] private Camera view;
    [SerializeField] private Transform mara;
    [SerializeField] private Transform maraAnchor;
    [SerializeField] private Transform elinAnchor;
    [SerializeField] private Transform celestiaAnchor;
    [SerializeField] private Transform repair;
    [SerializeField] private GameObject finalBox;
    [SerializeField] private GameObject frame;
    [SerializeField] private GameObject[] sections;
    [SerializeField] private Text status;
    [SerializeField] private Button close;
    [SerializeField] private Button repairAction;
    [SerializeField] private GameObject moduleToken;
    [SerializeField] private RectTransform moduleSocket;
    [SerializeField] private Button[] digits;
    [SerializeField] private Button pinLatch;
    [SerializeField] private Button[] tiles;
    [SerializeField] private Image[] ports;
    [SerializeField] private Button[] connectors;
    [SerializeField] private RectTransform[] connectorBars;
    [SerializeField] private Button circuitTest;
    [SerializeField] private Button[] wheels;
    [SerializeField] private Image[] wheelImages;
    [SerializeField] private Sprite[] symbols;
    [SerializeField] private Button symbolLatch;
    [SerializeField] private GameObject playbackPanel;
    [SerializeField] private Text recordingText;
    [SerializeField] private Button replay;
    [SerializeField] private Exchange bakeryBefore=new(), bakeryAfter=new(), gearFit=new(), elinIntro=new(), elinHandoff=new(), circuitAfter=new(), boardThought=new(), maraBox=new();
    private int panel=-1;
    private int openedFrame;
    private bool retrieving;
    private bool chain;
    private bool pendingMara;
    private bool playback;
    private bool loading;
    private ChapterRunState observed;
    private const int Repair=0, Pin=1, Circuit=2, Symbol=3;
    public bool Busy => panel>=0 || dialogue.IsOpen || chain || playback;
    public bool OwnsBird => world.Run.CurrentMilestone>=ChapterRunState.Milestone.GearAssemblyAvailable;
    public bool OwnsMara => world.Run.CurrentMilestone>=ChapterRunState.Milestone.AwaitingBakeryRetrieval;
    public bool CanUseBird => !Busy && world.Current==ChapterWorld.Place.Repair &&
        (world.Run.CurrentMilestone==ChapterRunState.Milestone.GearAssemblyAvailable ||
         world.Run.CurrentMilestone==ChapterRunState.Milestone.RepairedBoardAvailable ||
         world.Run.CurrentMilestone==ChapterRunState.Milestone.FinalModuleAvailable);
    public bool CanUseMara => !Busy && !retrieving && mara.gameObject.activeInHierarchy && world.Run.CurrentMilestone<ChapterRunState.Milestone.Complete;
    public bool CanUseElin => !Busy && world.Current==ChapterWorld.Place.Elin && world.Run.CurrentMilestone<ChapterRunState.Milestone.Complete;
    public bool CanUseClockBox => !Busy && world.Current==ChapterWorld.Place.Elin && world.Run.IsPuzzleEligible(ChapterRunState.Puzzle.ClockLock);
    public bool CanUseFinalBox => !Busy && world.Current==ChapterWorld.Place.Repair && world.Run.IsPuzzleEligible(ChapterRunState.Puzzle.SymbolLock);
    private bool CanEdit => panel>=0 && Time.frameCount!=openedFrame && observed==world.Run && !loading;
    private void Awake()
    {
        observed=world.Run;receiver.Bind(ChapterRunState.Puzzle.CircuitRepair,OpenCircuit);
        close.onClick.AddListener(()=>ClosePanel());repairAction.onClick.AddListener(RepairBird);
        for(int i=0;i<digits.Length;i++){int n=i;digits[i].onClick.AddListener(()=>EditDigit(n));}
        pinLatch.onClick.AddListener(CheckPin);
        for(int i=0;i<tiles.Length;i++){int n=i;tiles[i].onClick.AddListener(()=>RotateTile(n));}
        for(int i=0;i<connectors.Length;i++){int n=i;connectors[i].onClick.AddListener(()=>MoveConnector(n));}
        circuitTest.onClick.AddListener(CheckCircuit);
        for(int i=0;i<wheels.Length;i++){int n=i;wheels[i].onClick.AddListener(()=>TurnWheel(n));}
        symbolLatch.onClick.AddListener(CheckSymbols);replay.onClick.AddListener(Replay);
    }
    private void Lock(bool value){movement.SetInputBlocked(this,value);interaction.SetInputBlocked(this,value);}
    private ChapterLine[] Lines(Exchange e,Transform npc)=>e.text.Select((t,i)=>new ChapterLine(e.npc[i]?npc:celestiaAnchor,t)).ToArray();
    private bool Speak(Exchange e,Transform npc,Action finish=null)
    {
        notebook.Close();return dialogue.TryOpen(Lines(e,npc),movement,interaction,view,finish);
    }
    public void TalkMara()
    {
        if(!CanUseMara)return;
        var run=world.Run;
        if(run.CurrentMilestone==ChapterRunState.Milestone.AwaitingBakeryRetrieval && world.Current==ChapterWorld.Place.Bakery) {
            Speak(bakeryBefore,maraAnchor,()=>{if(world.Run==run && run.TryBeginBakeryRetrieval())StartCoroutine(Retrieve());});
        } else if(run.CurrentMilestone==ChapterRunState.Milestone.BakeryRetrievalPending && world.Current==ChapterWorld.Place.Bakery) ReturnHandoff();
        else if(run.CurrentMilestone==ChapterRunState.Milestone.AwaitingMaraBoxConversation) BeginMaraConversation();
        else dialogue.TryOpen(new[]{new ChapterLine(maraAnchor,"She was always dreaming about seeing the sea. That suitcase is still there, you know."),new ChapterLine(celestiaAnchor,"I remember.")},movement,interaction,view);
    }
    private IEnumerator Retrieve()
    {
        retrieving=true;mara.gameObject.SetActive(false);
        yield return new WaitForSeconds(2);
        mara.gameObject.SetActive(true);retrieving=false;
        if(world.Run==observed && world.Run.CurrentMilestone==ChapterRunState.Milestone.BakeryRetrievalPending)ReturnHandoff();
    }
    private void ReturnHandoff()
    {
        var run=world.Run;Speak(bakeryAfter,maraAnchor,()=>{if(world.Run==run)run.TryFinishBakeryHandoff();});
    }
    public void TalkElin()
    {
        if(!CanUseElin)return;var run=world.Run;
        if(run.CurrentMilestone<ChapterRunState.Milestone.AwaitingElinIntroduction)
            dialogue.TryOpen(new[]{new ChapterLine(elinAnchor,"Good morning, Celestia. Lovely to see you.")},movement,interaction,view);
        else if(run.CurrentMilestone==ChapterRunState.Milestone.AwaitingElinIntroduction)
            Speak(elinIntro,elinAnchor,()=>{if(world.Run==run)run.TryFinishElinIntroduction();});
        else if(run.CurrentMilestone==ChapterRunState.Milestone.AwaitingElinConnectorHandoff || run.IsPuzzleEligible(ChapterRunState.Puzzle.CircuitRepair)) CircuitHandoff();
        else dialogue.TryOpen(new[]{new ChapterLine(elinAnchor,"I'll have to plant some more sunflowers. They were Lina's favorite."),new ChapterLine(celestiaAnchor,"They're lovely.")},movement,interaction,view);
    }
    private void CircuitHandoff()
    {
        var run=world.Run;receiver.Bind(ChapterRunState.Puzzle.CircuitRepair,OpenCircuit);
        Func<bool> finish=run.CurrentMilestone==ChapterRunState.Milestone.AwaitingElinConnectorHandoff?(Func<bool>)(()=>world.Run==run && run.TryFinishElinConnectorHandoff()):null;
        var handoff=new ChapterPuzzleHandoff(()=>world.Run,ChapterRunState.Puzzle.CircuitRepair,receiver,finish);
        notebook.Close();dialogue.TryOpenForPuzzle(Lines(elinHandoff,elinAnchor),movement,interaction,view,handoff);
    }
    public void UseBird(){if(CanUseBird)OpenPanel(Repair);}
    public void UseClockBox(){if(CanUseClockBox)OpenPanel(Pin);}
    public void UseFinalBox(){if(CanUseFinalBox)OpenPanel(Symbol);}
    private void OpenPanel(int kind)
    {
        notebook.Close();panel=kind;openedFrame=Time.frameCount;Lock(true);frame.SetActive(true);
        for(int i=0;i<sections.Length;i++)sections[i].SetActive(i==kind);
        status.text=kind==Symbol?string.Empty:ChapterNotebookUI.ObjectiveText(world.Run.CurrentObjective);Refresh();
    }
    private bool OpenCircuit(ChapterRunState.Draft draft)
    {
        if(!world.Run.IsPuzzleEligible(ChapterRunState.Puzzle.CircuitRepair) || world.Run.GetComponentStatus(ChapterRunState.RepairComponent.SpareConnectors)!=ChapterRunState.ComponentStatus.Available)return false;
        OpenPanel(Circuit);return true;
    }
    private void ClosePanel(bool keepLock=false)
    {
        bool arrive=pendingMara;pendingMara=false;panel=-1;frame.SetActive(false);receiver.Close();
        if(!keepLock && !arrive)Lock(false);
        if(arrive)BeginArrival();
    }
    private int[] Values(ChapterRunState.Puzzle puzzle,int length,int initial=0)
    {
        var values=world.Run.GetDraft(puzzle)?.CopyValues();return values!=null && values.Length==length?values:Enumerable.Repeat(initial,length).ToArray();
    }
    private bool Record(ChapterRunState.Puzzle puzzle,int[] values)=>world.Run.TryRecordDraft(puzzle,world.Run.GetDraft(puzzle),values);
    private void RepairBird()
    {
        if(!CanEdit || panel!=Repair)return;var run=world.Run;
        if(run.TryInstallGearAssembly()) {
            if(Speak(gearFit,celestiaAnchor))ClosePanel();
        } else if(run.TryInstallRepairedBoard()) {
            pendingMara=true;ClosePanel();
        }
    }
    private void BeginArrival()
    {
        chain=true;Lock(true);
        mara.SetParent(repair,false);mara.localPosition=new Vector3(.5f,.85f,0);mara.gameObject.SetActive(true);finalBox.SetActive(true);
        if(!Speak(boardThought,celestiaAnchor,BeginMaraConversation)){chain=false;Lock(false);}
    }
    private void BeginMaraConversation()
    {
        var run=world.Run;receiver.Bind(ChapterRunState.Puzzle.SymbolLock,draft=>{OpenPanel(Symbol);chain=false;return true;});
        var handoff=new ChapterPuzzleHandoff(()=>world.Run,ChapterRunState.Puzzle.SymbolLock,receiver,()=>world.Run==run && run.TryFinishMaraBoxConversation());
        if(!dialogue.TryOpenForPuzzle(Lines(maraBox,maraAnchor),movement,interaction,view,handoff)){chain=false;Lock(false);}
    }
    private void EditDigit(int index)
    {
        if(!CanEdit || panel!=Pin)return;var state=Values(ChapterRunState.Puzzle.ClockLock,4);state[index]=(state[index]+1)%10;
        if(Record(ChapterRunState.Puzzle.ClockLock,state)){status.text=string.Empty;Refresh();}
    }
    private void CheckPin()
    {
        if(!CanEdit || panel!=Pin)return;var state=Values(ChapterRunState.Puzzle.ClockLock,4);
        if(!state.SequenceEqual(new[]{0,8,3,5})){status.text="The box remains locked.";return;}
        var run=world.Run;if(!run.TryCompleteClockLock(run.GetDraft(ChapterRunState.Puzzle.ClockLock)))return;
        // Circuit receiver is separate from this panel's owner, preserving the handoff locks.
        CircuitHandoff();ClosePanel();
    }
    private void RotateTile(int index)
    {
        if(!CanEdit || panel!=Circuit)return;var state=Values(ChapterRunState.Puzzle.CircuitRepair,9);state[index]=(state[index]+1)%4;
        if(Record(ChapterRunState.Puzzle.CircuitRepair,state)){status.text=string.Empty;Refresh();}
    }
    private void MoveConnector(int index)
    {
        if(!CanEdit || panel!=Circuit)return;var state=Values(ChapterRunState.Puzzle.CircuitRepair,9);state[7+index]=(state[7+index]+1)%3;
        if(Record(ChapterRunState.Puzzle.CircuitRepair,state)){status.text=string.Empty;Refresh();}
    }
    private void CheckCircuit()
    {
        if(!CanEdit || panel!=Circuit)return;var result=CircuitModel.EvaluateBoard(Values(ChapterRunState.Puzzle.CircuitRepair,9));
        status.text="● A: "+(result.PoweredA?"powered":"not powered")+"; ◆ B: "+(result.PoweredB?"powered":"not powered")+(result.Shorted?"; cross-contact":"");
        if(!result.Solved)return;var run=world.Run;
        if(run.TryCompleteCircuitRepair(run.GetDraft(ChapterRunState.Puzzle.CircuitRepair))){Speak(circuitAfter,elinAnchor);ClosePanel();}
    }
    private void TurnWheel(int index)
    {
        if(!CanEdit || panel!=Symbol)return;var state=Values(ChapterRunState.Puzzle.SymbolLock,3,3);state[index]=(state[index]+1)%6;
        if(Record(ChapterRunState.Puzzle.SymbolLock,state)){status.text=string.Empty;Refresh();}
    }
    private void CheckSymbols()
    {
        if(!CanEdit || panel!=Symbol)return;var state=Values(ChapterRunState.Puzzle.SymbolLock,3,3);
        if(!state.SequenceEqual(new[]{0,1,2})){status.text="The lock remains shut.";return;}
        var run=world.Run;if(run.TryCompleteSymbolLock(run.GetDraft(ChapterRunState.Puzzle.SymbolLock)))ClosePanel();
    }
    private void Refresh()
    {
        if(panel==Repair) {
            var stage=world.Run.CurrentMilestone;
            repairAction.gameObject.SetActive(stage==ChapterRunState.Milestone.GearAssemblyAvailable || stage==ChapterRunState.Milestone.RepairedBoardAvailable);
            repairAction.GetComponentInChildren<Text>().text=stage==ChapterRunState.Milestone.GearAssemblyAvailable?"Fit assembly / test wings":"Fit repaired board";
            moduleToken.SetActive(stage==ChapterRunState.Milestone.FinalModuleAvailable);moduleSocket.gameObject.SetActive(stage==ChapterRunState.Milestone.FinalModuleAvailable);
        } else if(panel==Pin) {
            var state=Values(ChapterRunState.Puzzle.ClockLock,4);for(int i=0;i<4;i++)digits[i].GetComponentInChildren<Text>().text=state[i].ToString();
        } else if(panel==Circuit) {
            var state=Values(ChapterRunState.Puzzle.CircuitRepair,9);int[] initial={5,6,9,5,12,5,3};
            for(int i=0;i<7;i++){int mask=((initial[i]<<state[i])|(initial[i]>>(4-state[i])))&15;for(int p=0;p<4;p++)ports[i*4+p].gameObject.SetActive((mask&(1<<p))!=0);}
            for(int i=0;i<2;i++){connectorBars[i].gameObject.SetActive(state[7+i]!=0);connectorBars[i].anchoredPosition=new Vector2(0,state[7+i]==2?-18:0);}
        } else if(panel==Symbol) {var state=Values(ChapterRunState.Puzzle.SymbolLock,3,3);for(int i=0;i<3;i++)wheelImages[i].sprite=symbols[state[i]];}
    }
    public bool FitFinalModule()
    {
        if(!CanEdit || panel!=Repair || !mara.gameObject.activeInHierarchy || mara.parent!=repair)return false;
        if(!world.Run.TryCompleteFinalAssembly(true))return false;
        ClosePanel(true);playback=true;Lock(true);playbackPanel.SetActive(true);replay.gameObject.SetActive(false);StartCoroutine(Recording());return true;
    }
    private IEnumerator Recording()
    {
        recordingText.text="Lina's song — silent playback placeholder";
        yield return new WaitForSecondsRealtime(2);
        recordingText.text=string.Empty;yield return new WaitForSecondsRealtime(1);
        recordingText.text="I love you, Mama. Even seas apart.";
        replay.gameObject.SetActive(true);
    }
    private void Replay()
    {
        if(!playback || !replay.gameObject.activeSelf || loading)return;loading=true;replay.interactable=false;
        var path=gameObject.scene.path;
        try {
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(path,new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadScene(path,LoadSceneMode.Single);
#endif
        } catch(Exception e){loading=false;replay.interactable=true;Debug.LogError("Chapter Replay failed: "+e.Message);}
    }
    private void Update()
    {
        if(panel>=0 && Time.frameCount!=openedFrame && Keyboard.current?.escapeKey.wasPressedThisFrame==true)ClosePanel();
        if(chain && !dialogue.IsOpen && panel<0 && !playback){chain=false;Lock(false);}
    }
    private void OnDisable()
    {
        StopAllCoroutines();if(movement)movement.SetInputBlocked(this,false);if(interaction)interaction.SetInputBlocked(this,false);if(receiver)receiver.Close();
    }
}