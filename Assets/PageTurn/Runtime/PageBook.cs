using System;
using UnityEngine;

namespace PageTurn
{
    public enum PaperStyle { Paper, Glossy, Parchment, Comic, Night }

    /// An open 3D book that shows your pictures. Give it page textures, then call Next() and Prev(), or Drag() to follow a finger.
    [AddComponentMenu("Effects/Page Turn Book")]
    public class PageBook : MonoBehaviour
    {
        [Tooltip("In reading order: left, right, left, right")] public Texture[] Pages; public Vector2 PageSize = new Vector2(1, 1.3f); public float Seconds = 0.7f; public PaperStyle Paper; public Color Cover = new Color(0.55f, 0.16f, 0.2f);
        [Tooltip("Assign the PageTurn material")] public Material Material;
        public int Spread { get; private set; } public int Spreads => (Pages.Length + 1) / 2; public bool Turning { get; private set; } public event Action<int> Turned;
        Renderer left, right, leaf, back; Material mLeft, mRight, mLeaf, mBack; float at, goal = -1; int dir; Mesh mesh; float peek, peekGoal;
        const float Rest = 0.36f, Arch = 0.72f;

        void Awake()
        {
            mesh = Grid(); left = Part("left page", out mLeft); right = Part("right page", out mRight); leaf = Part("turning page", out mLeaf); leaf.transform.localPosition = Vector3.back * 0.006f; back = Part("cover", out mBack); back.transform.localPosition = Vector3.forward * 0.05f;
            Bend(mRight, Rest, -Arch); Bend(mLeft, Mathf.PI - Rest, Arch); mBack.SetFloat("_Cover", 1); leaf.enabled = false; Refresh();
        }
        void OnDestroy() { foreach (var m in new UnityEngine.Object[] { mLeft, mRight, mLeaf, mBack, mesh }) if (m) Destroy(m); }
        Renderer Part(string n, out Material m) { var g = new GameObject(n); g.layer = gameObject.layer; g.transform.SetParent(transform, false); g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); m = new Material(Material); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return r; }
        static void Bend(Material m, float angle, float curl) { m.SetFloat("_Angle", angle); m.SetFloat("_Curl", curl); }
        Texture Page(int i) => i >= 0 && i < Pages.Length && Pages[i] ? Pages[i] : Texture2D.whiteTexture;
        /// Call after changing Pages, Paper, Cover or PageSize.
        public void Refresh() { foreach (var m in new[] { mLeft, mRight, mLeaf, mBack }) { m.SetVector("_Size", PageSize); m.SetFloat("_Paper", (int)Paper); m.SetColor("_CoverColor", Cover); } Show(Spread); }
        void Show(int s) { mLeft.SetTexture("_Back", Page(s * 2)); mRight.SetTexture("_Front", Page(s * 2 + 1)); }
        bool Begin(int d)
        {
            if (Turning || Spread + d < 0 || Spread + d >= Spreads) return false; Turning = true; dir = d; at = d > 0 ? Mathf.Min(0.2f, peek) : 1; peek = 0; int from = d > 0 ? Spread : Spread - 1;
            mLeaf.SetTexture("_Front", Page(from * 2 + 1)); mLeaf.SetTexture("_Back", Page(from * 2 + 2)); mRight.SetTexture("_Front", Page(from * 2 + 3)); mLeft.SetTexture("_Back", Page(from * 2)); leaf.enabled = true; return true;
        }
        public void Next() { if (Begin(1)) goal = 1; }
        public void Prev() { if (Begin(-1)) goal = 0; }
        /// Lifts the corner of the right page a little, to say "turn me".
        public void Peek(bool on) => peekGoal = on && Spread < Spreads - 1 ? 0.10f : 0;
        /// Follow a finger: how far the page has travelled, 0 to 1. direction is 1 for the next page, -1 for the previous one.
        public void Drag(int direction, float amount) { if (!Turning && !Begin(direction)) return; goal = -1; float a = Mathf.Clamp01(amount); at = Mathf.Lerp(at, dir > 0 ? a : 1 - a, 1 - Mathf.Exp(-Time.unscaledDeltaTime * 20)); }
        public void Release() { if (Turning && goal < 0) goal = at > 0.5f ? 1 : 0; }
        void Update()
        {
            float dt = Mathf.Min(Time.unscaledDeltaTime, 0.04f); peek = Mathf.Lerp(peek, Turning ? 0 : peekGoal, 1 - Mathf.Exp(-dt * 9)); Bend(mRight, Rest, -Arch); mRight.SetFloat("_Lift", peek);
            if (!Turning) return; if (goal >= 0) at = Mathf.MoveTowards(at, goal, dt / Seconds); float e = goal < 0 ? at : at * at * (3 - 2 * at);
            Bend(mLeaf, Mathf.Lerp(Rest, Mathf.PI - Rest, e), Mathf.Lerp(-Arch, Arch, e) + Mathf.Sin(e * Mathf.PI * 2) * 0.9f + Mathf.Sin(e * Mathf.PI) * 0.35f * dir);
            if (goal >= 0 && Mathf.Approximately(at, goal)) { if (goal == 1 && dir > 0) Spread++; if (goal == 0 && dir < 0) Spread--; Turning = false; goal = -1; leaf.enabled = false; Show(Spread); Turned?.Invoke(Spread); }
        }
        static Mesh Grid()
        {
            const int nx = 40, ny = 30; var v = new Vector3[(nx + 1) * (ny + 1)]; var t = new int[nx * ny * 6]; int k = 0;
            for (int y = 0; y <= ny; y++) for (int x = 0; x <= nx; x++) v[y * (nx + 1) + x] = new Vector3((float)x / nx, (float)y / ny - 0.5f);
            for (int y = 0; y < ny; y++) for (int x = 0; x < nx; x++) { int a = y * (nx + 1) + x, b = a + nx + 1; t[k++] = a; t[k++] = b; t[k++] = b + 1; t[k++] = a; t[k++] = b + 1; t[k++] = a + 1; }
            return new Mesh { name = "page", vertices = v, triangles = t, bounds = new Bounds(Vector3.zero, Vector3.one * 6) };
        }
    }
}
