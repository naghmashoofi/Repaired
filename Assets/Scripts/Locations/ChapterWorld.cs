using Repaired.RunState;
using UnityEngine;

public sealed class ChapterWorld : MonoBehaviour
{
    public enum Place { Street, Ivo, Bakery, Repair, Elin }

    [SerializeField] private GameObject[] roots;
    [SerializeField] private Rigidbody2D walker;
    [SerializeField] private Camera view;
    [SerializeField] private float halfStreet = 26;
    [SerializeField] private float cameraHeight = 4;

    public ChapterRunState Run { get; } = new();
    public Place Current { get; private set; } = Place.Repair;

    private void Awake()
    {
        for (int i = 0; i < roots.Length; i++)
            roots[i].SetActive(i == (int)Current);
        LateUpdate();
    }

    public bool CanTravel(Place from, Place to, Transform spawn)
    {
        if (Current != from || (from == Place.Street) == (to == Place.Street) ||
            !walker || !view || !spawn || roots == null ||
            (uint)from >= roots.Length || (uint)to >= roots.Length ||
            !roots[(int)from] || !roots[(int)to] || roots[(int)from] == roots[(int)to] ||
            !spawn.IsChildOf(roots[(int)to].transform)) return false;

        return from switch
        {
            Place.Repair => Run.IsRepairShopExitUnlocked,
            Place.Bakery => Run.IsBakeryExitUnlocked,
            _ => true
        };
    }

    public void Travel(Place from, Place to, Transform spawn, PlayerInteraction player)
    {
        if (!CanTravel(from, to, spawn) || !player || player.gameObject != walker.gameObject) return;
        roots[(int)from].SetActive(false);
        Current = to;
        walker.linearVelocity = Vector2.zero;
        walker.position = spawn.position;
        roots[(int)to].SetActive(true);
        LateUpdate();
    }

    private void LateUpdate()
    {
        if (!view || !walker) return;
        float limit = Mathf.Max(0, halfStreet - view.orthographicSize * view.aspect);
        float x = Current == Place.Street ? Mathf.Clamp(walker.position.x, -limit, limit) : 0;
        view.transform.position = new Vector3(x, cameraHeight, view.transform.position.z);
    }
}
