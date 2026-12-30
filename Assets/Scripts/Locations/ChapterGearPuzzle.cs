using System;
using System.Linq;
using Repaired.Puzzles;
using Repaired.RunState;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Ivo owns interaction selection; the existing receiver owns puzzle modal locks.
public sealed class ChapterGearPuzzle : MonoBehaviour, IInteractable
{
    [SerializeField] private ChapterWorld world;
    [SerializeField] private ChapterDialogue dialogue;
    [SerializeField] private ChapterPuzzleReceiver receiver;
    [SerializeField] private HorizontalMovement movement;
    [SerializeField] private PlayerInteraction interaction;
    [SerializeField] private Camera view;
    [SerializeField] private Transform ivoAnchor;
    [SerializeField] private Transform celestiaAnchor;
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private Button[] driverButtons;
    [SerializeField] private Button selectIdler;
    [SerializeField] private Button selectRemove;
    [SerializeField] private Button[] mounts;
    [SerializeField] private Button idlerMount;
    [SerializeField] private Button test;
    [SerializeField] private Button close;
    [SerializeField] private Text arrangement;
    [SerializeField] private Text result;
    [SerializeField] private Text selection;
    [SerializeField] private string[] introText;
    [SerializeField] private bool[] introIvo;
    [SerializeField] private string[] solvedText;
    [SerializeField] private bool[] solvedIvo;
    private int selectedPart;
    private ChapterRunState activeRun;
    public Transform InteractionTransform => transform;
    public string Prompt => "Talk to Ivo";
    public bool IsAvailable => isActiveAndEnabled && world.Current == ChapterWorld.Place.Ivo &&
        !dialogue.IsOpen && !receiver.IsOpen;

    private void Awake()
    {
        receiver.Bind(ChapterRunState.Puzzle.GearTest, Open);
        driverButtons[0].onClick.AddListener(()=>Select(12));driverButtons[1].onClick.AddListener(()=>Select(24));
        selectIdler.onClick.AddListener(()=>Select(0));selectRemove.onClick.AddListener(()=>Select(-1));
        for(int i=0;i<mounts.Length;i++){int route=i+1;mounts[i].onClick.AddListener(()=>PlaceDriver(route));}
        idlerMount.onClick.AddListener(PlaceIdler);test.onClick.AddListener(Test);close.onClick.AddListener(Close);
    }
    private ChapterLine[] Lines(string[] text,bool[] ivo) => text.Select((t,i)=>new ChapterLine(ivo[i]?ivoAnchor:celestiaAnchor,t)).ToArray();
    public void Interact(PlayerInteraction player)
    {
        if(player!=interaction || !IsAvailable)return;
        var run=world.Run;
        if(run.CurrentMilestone==ChapterRunState.Milestone.AwaitingIvoIntroduction) {
            var handoff=new ChapterPuzzleHandoff(()=>world.Run,ChapterRunState.Puzzle.GearTest,receiver,
                ()=>world.Run==run && run.TryFinishIvoIntroduction());
            dialogue.TryOpenForPuzzle(Lines(introText,introIvo),movement,interaction,view,handoff);
        } else if(run.IsPuzzleEligible(ChapterRunState.Puzzle.GearTest)) {
            var handoff=new ChapterPuzzleHandoff(()=>world.Run,ChapterRunState.Puzzle.GearTest,receiver);
            dialogue.TryOpenForPuzzle(new[]{new ChapterLine(ivoAnchor,"I've got some test gears we can use.")},movement,interaction,view,handoff);
        } else if(run.IsPuzzleComplete(ChapterRunState.Puzzle.GearTest)) {
            dialogue.TryOpen(new[]{
                new ChapterLine(ivoAnchor,"Did you see that old clock across from the bakery?"),
                new ChapterLine(ivoAnchor,"I still want to fix it, if I ever find the time."),
                new ChapterLine(ivoAnchor,"Lina always said broken things deserved a second chance."),
                new ChapterLine(celestiaAnchor,"I'll keep an eye out.")},movement,interaction,view);
        }
    }
    private bool Open(ChapterRunState.Draft draft)
    {
        if(!world.Run.IsPuzzleEligible(ChapterRunState.Puzzle.GearTest))return false;
        activeRun=world.Run;selectedPart=-2;panelRoot.SetActive(true);result.text="Input: 120 rpm clockwise";
        selection.text="Select a compound assembly, then a keyed mount. Fit an idler where compatible. Test the winding key.";
        Refresh();return true;
    }
    private bool CanEdit => receiver.CanAcceptInput && panelRoot.activeSelf && activeRun==world.Run && activeRun.IsPuzzleEligible(ChapterRunState.Puzzle.GearTest);
    private int[] Draft() => world.Run.GetDraft(ChapterRunState.Puzzle.GearTest)?.CopyValues() ?? new[]{0,0,0};
    private void Select(int part)
    {
        if(!CanEdit)return;selectedPart=part;
        selection.text=part>0?part+"T compound driver selected":part==0?"12T idler selected":"Remove tool selected";
    }
    private void Record(int[] state)
    {
        if(!activeRun.TryRecordDraft(ChapterRunState.Puzzle.GearTest,activeRun.GetDraft(ChapterRunState.Puzzle.GearTest),state))return;
        result.text="Arrangement retained. Test winding key to observe output.";Refresh();
    }
    private void PlaceDriver(int route)
    {
        if(!CanEdit)return;
        if(selectedPart==-1){Record(new[]{0,0,0});return;}
        if(selectedPart!=12 && selectedPart!=24)return;
        var state=new[]{route,selectedPart,0};
        if(!GearModel.EvaluateGear(state).Valid){result.text="This keyed assembly does not fit that mount.";return;}
        Record(state);
    }
    private void PlaceIdler()
    {
        if(!CanEdit || (selectedPart!=0 && selectedPart!=-1))return;
        var state=Draft();state[2]=selectedPart==0?1:0;
        if(!GearModel.EvaluateGear(state).Valid){result.text="No compatible idler placement here.";return;}Record(state);
    }
    private void Refresh()
    {
        var state=Draft();
        for(int i=0;i<mounts.Length;i++){mounts[i].gameObject.SetActive(state[0]==0 || state[0]==i+1);mounts[i].GetComponentInChildren<Text>().text=state[0]==i+1?"24T / "+state[1]+"T":"+";}
        idlerMount.gameObject.SetActive(state[0]>=3);
        if(state[0]>=3) {
            ((RectTransform)idlerMount.transform).anchoredPosition=state[0]==3?new Vector2(15,49.25f):new Vector2(6.09f,34.86f);
            idlerMount.GetComponentInChildren<Text>().text=state[2]==1?"12T":"+";
        }
        arrangement.text=state[0]==0?"Compound assembly not mounted":"Compound input layer: 24T; output driver: "+state[1]+"T. "+(state[2]==1?"12T idler mounted.":"No idler mounted.");
    }
    private void Test()
    {
        if(!CanEdit)return;
        var evaluated=GearModel.EvaluateGear(Draft());
        result.text=!evaluated.Valid?"Invalid arrangement":!evaluated.Connected?"Input: 120 rpm clockwise. Output: disconnected.":
            "Input: 120 rpm clockwise. Output: "+Math.Abs(evaluated.SignedRpm)+" rpm "+(evaluated.SignedRpm>0?"clockwise":"counterclockwise")+".";
        if(!evaluated.Solved)return;
        var expected=activeRun.GetDraft(ChapterRunState.Puzzle.GearTest);
        if(!activeRun.TryCompleteGearTest(expected))return;
        // Notebook derives clue availability from this accepted solve, with no separate award flag.
        if(!dialogue.TryOpen(Lines(solvedText,solvedIvo),movement,interaction,view))Debug.LogError("P2 completed, but Ivo's completion conversation could not open.");
        Close();
    }
    private void Update()
    {
        if(receiver.IsOpen && receiver.CanAcceptInput && Keyboard.current?.escapeKey.wasPressedThisFrame==true)Close();
        if(receiver.IsOpen && activeRun!=world.Run)Close();
    }
    private void Close(){panelRoot.SetActive(false);receiver.Close();activeRun=null;}
    private void OnDisable(){if(panelRoot)panelRoot.SetActive(false);if(receiver)receiver.Close();activeRun=null;}
}