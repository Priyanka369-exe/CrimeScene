using UnityEngine;

public class BuildCrimeScene : MonoBehaviour
{
    void Start()
    {
      
        CreateRoom();
        CreateTable();
        CreateChairs();
        CreateCrimeElements();
        CreateLighting();
    }

    // ─── MATERIAL HELPER ─────────────────────────────────────
    Material Mat(float r, float g, float b)
    {
        var m = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        m.color = new Color(r, g, b);
        return m;
    }

    // ─── ROOM ────────────────────────────────────────────────
    void CreateRoom()
    {
        var floor   = Mat(0.25f, 0.13f, 0.05f); // dark wood
        var wall    = Mat(0.90f, 0.86f, 0.76f); // cream
       

        // Floor
        Make("Floor",   PrimitiveType.Cube,
             new Vector3(0,   0,    0),
             new Vector3(12f, 0.2f, 10f), floor);

        // Walls
        Make("WallBack",  PrimitiveType.Cube,
             new Vector3(0,    2f, -5f),
             new Vector3(12f,  4f, 0.2f), wall);

        Make("WallFront", PrimitiveType.Cube,
             new Vector3(0,    2f,  5f),
             new Vector3(12f,  4f, 0.2f), wall);

        Make("WallLeft",  PrimitiveType.Cube,
             new Vector3(-6f,  2f,  0),
             new Vector3(0.2f, 4f, 10f), wall);

        Make("WallRight", PrimitiveType.Cube,
             new Vector3( 6f,  2f,  0),
             new Vector3(0.2f, 4f, 10f), wall);
    }

    // ─── TABLE ───────────────────────────────────────────────
    void CreateTable()
    {
        var wood = Mat(0.32f, 0.16f, 0.06f);
        var leg  = Mat(0.22f, 0.10f, 0.04f);

        // Tabletop
        Make("TableTop", PrimitiveType.Cube,
             new Vector3(0, 1.1f, 0),
             new Vector3(3f, 0.12f, 1.8f), wood);

        // 4 legs
        Make("LegFL", PrimitiveType.Cube,
             new Vector3(-1.3f, 0.55f,  0.75f),
             new Vector3(0.12f, 1.1f, 0.12f), leg);

        Make("LegFR", PrimitiveType.Cube,
             new Vector3( 1.3f, 0.55f,  0.75f),
             new Vector3(0.12f, 1.1f, 0.12f), leg);

        Make("LegBL", PrimitiveType.Cube,
             new Vector3(-1.3f, 0.55f, -0.75f),
             new Vector3(0.12f, 1.1f, 0.12f), leg);

        Make("LegBR", PrimitiveType.Cube,
             new Vector3( 1.3f, 0.55f, -0.75f),
             new Vector3(0.12f, 1.1f, 0.12f), leg);
    }

    // ─── CHAIRS ──────────────────────────────────────────────
    void CreateChairs()
    {
        var wood    = Mat(0.22f, 0.10f, 0.04f);
        var cushion = Mat(0.50f, 0.12f, 0.08f);

        // Chair Left
        BuildChair("ChairLeft",
             new Vector3(-2.3f, 0, 0), 90f, wood, cushion, false);

        // Chair Right
        BuildChair("ChairRight",
             new Vector3( 2.3f, 0, 0), -90f, wood, cushion, false);

        // Chair Top
        BuildChair("ChairTop",
             new Vector3(0, 0, -1.6f), 0f, wood, cushion, false);

        // Chair Bottom — PULLED BACK (victim)
        BuildChair("ChairVictim",
             new Vector3(0.3f, 0, 2.2f), 15f, wood, cushion, true);
    }

    void BuildChair(string n, Vector3 pos, float rotY,
                    Material wood, Material cushion, bool tipped)
    {
        var root = new GameObject(n);
        root.transform.position    = pos;
        root.transform.eulerAngles = new Vector3(tipped ? -5f : 0f, rotY, tipped ? 3f : 0f);

        // Seat
        var seat = GameObject.CreatePrimitive(PrimitiveType.Cube);
        seat.transform.SetParent(root.transform);
        seat.transform.localPosition = new Vector3(0, 0.55f, 0);
        seat.transform.localScale    = new Vector3(0.65f, 0.08f, 0.65f);
        seat.GetComponent<Renderer>().material = cushion;

        // Back rest
        var back = GameObject.CreatePrimitive(PrimitiveType.Cube);
        back.transform.SetParent(root.transform);
        back.transform.localPosition = new Vector3(0, 0.95f, -0.30f);
        back.transform.localScale    = new Vector3(0.65f, 0.75f, 0.08f);
        back.GetComponent<Renderer>().material = wood;

        // 4 legs
        Vector3[] lp = {
            new Vector3(-0.25f, 0.25f,  0.25f),
            new Vector3( 0.25f, 0.25f,  0.25f),
            new Vector3(-0.25f, 0.25f, -0.25f),
            new Vector3( 0.25f, 0.25f, -0.25f)
        };
        foreach (var p in lp)
        {
            var leg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leg.transform.SetParent(root.transform);
            leg.transform.localPosition = p;
            leg.transform.localScale    = new Vector3(0.08f, 0.50f, 0.08f);
            leg.GetComponent<Renderer>().material = wood;
        }
    }

    // ─── CRIME ELEMENTS ──────────────────────────────────────
    void CreateCrimeElements()
    {
        var blood  = Mat(0.55f, 0.02f, 0.02f);
        var silver = Mat(0.75f, 0.75f, 0.75f);
        var glass  = Mat(0.70f, 0.88f, 0.92f);

        // Blood pool on floor
        Make("BloodPool", PrimitiveType.Sphere,
             new Vector3(0.4f, 0.11f, 1.8f),
             new Vector3(1.0f, 0.02f, 0.8f), blood);

        // Small extra splatter
        Make("BloodSplat", PrimitiveType.Sphere,
             new Vector3(1.0f, 0.11f, 2.2f),
             new Vector3(0.4f, 0.02f, 0.35f), blood);

        // Knife on floor (blade)
        Make("KnifeBlade", PrimitiveType.Cube,
             new Vector3(0.8f, 0.12f, 1.6f),
             new Vector3(0.04f, 0.02f, 0.55f),
             silver, 35f);

        // Knife handle
        Make("KnifeHandle", PrimitiveType.Cube,
             new Vector3(0.62f, 0.12f, 1.82f),
             new Vector3(0.06f, 0.025f, 0.22f),
             Mat(0.20f, 0.09f, 0.03f), 35f);

        // Fallen glass on table
        var fg = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        fg.name = "FallenGlass";
        fg.transform.position    = new Vector3(0.3f, 1.18f, 0.5f);
        fg.transform.localScale  = new Vector3(0.10f, 0.22f, 0.10f);
        fg.transform.eulerAngles = new Vector3(82f, 20f, 5f);
        fg.GetComponent<Renderer>().material = glass;

        // Wine spill from glass
        Make("WineSpill", PrimitiveType.Sphere,
             new Vector3(0.15f, 1.12f, 0.55f),
             new Vector3(0.35f, 0.015f, 0.25f),
             Mat(0.45f, 0.04f, 0.07f));
    }

    // ─── LIGHTING ────────────────────────────────────────────
    void CreateLighting()
    {
        // Turn down default directional light
        var dir = FindObjectOfType<Light>();
        if (dir != null)
        {
            dir.intensity = 0.15f;
            dir.color     = new Color(0.8f, 0.7f, 0.6f);
        }

        // Warm lamp above table
        var lampGO = new GameObject("LampLight");
        lampGO.transform.position = new Vector3(0, 3.5f, 0);
        var lamp = lampGO.AddComponent<Light>();
        lamp.type      = LightType.Point;
        lamp.color     = new Color(1.0f, 0.80f, 0.50f);
        lamp.intensity = 3.0f;
        lamp.range     = 8f;

        // Lamp shade (visual)
        Make("LampShade", PrimitiveType.Cylinder,
             new Vector3(0, 3.7f, 0),
             new Vector3(0.4f, 0.12f, 0.4f),
             Mat(0.12f, 0.08f, 0.03f));

        // Crime area red tint light
        var crimeGO = new GameObject("CrimeLight");
        crimeGO.transform.position    = new Vector3(0.5f, 2.5f, 2.5f);
        crimeGO.transform.eulerAngles = new Vector3(60f, 0, 0);
        var crime = crimeGO.AddComponent<Light>();
        crime.type      = LightType.Spot;
        crime.color     = new Color(0.9f, 0.30f, 0.20f);
        crime.intensity = 2.0f;
        crime.range     = 5f;
        crime.spotAngle = 45f;

        // Dark ambient
        RenderSettings.ambientLight = new Color(0.07f, 0.05f, 0.03f);
    }

    // ─── UNIVERSAL MAKE HELPER ───────────────────────────────
    GameObject Make(string name, PrimitiveType type,
                    Vector3 pos, Vector3 scale,
                    Material mat, float rotY = 0f)
    {
        var g = GameObject.CreatePrimitive(type);
        g.name = name;
        g.transform.position    = pos;
        g.transform.localScale  = scale;
        g.transform.eulerAngles = new Vector3(0, rotY, 0);
        g.GetComponent<Renderer>().material = mat;
        return g;
    }
}