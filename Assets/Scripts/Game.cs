using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{
    const int TotalCoins = 10;
    Material baseMat;
    CharacterController hero;
    Transform camT;
    AudioSource sfx;
    readonly List<Transform> coins = new List<Transform>();
    readonly List<Transform> enemies = new List<Transform>();
    readonly List<Vector3> homes = new List<Vector3>();
    readonly Dictionary<Transform, Transform[]> limbs = new Dictionary<Transform, Transform[]>();
    float time = 60, vy, safe;
    int score;
    bool over;
    readonly Vector3 start = new Vector3(0, 1, -12);

    [RuntimeInitializeOnLoadMethod]
    static void Boot() { new GameObject("Game").AddComponent<Game>(); }

    void Start()
    {
        baseMat = Resources.Load<Material>("Base");
        var cam = new GameObject("Cam").AddComponent<Camera>();
        cam.gameObject.AddComponent<AudioListener>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(.5f, .75f, 1f);
        camT = cam.transform; camT.SetParent(transform);
        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional; sun.shadows = LightShadows.Soft;
        sun.transform.SetParent(transform);
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);

        sfx = gameObject.AddComponent<AudioSource>();
        var music = gameObject.AddComponent<AudioSource>();
        music.clip = Resources.Load<AudioClip>("Audio/music");
        music.loop = true; music.volume = .35f; music.Play();

        Block(new Vector3(0, -.5f, 0), new Vector3(30, 1, 30), new Color(.35f, .7f, .35f));
        Vector3[] blocks = { new Vector3(-7, .6f, -3), new Vector3(7, .6f, 2), new Vector3(0, .6f, 8) };
        foreach (var b in blocks) Block(b, new Vector3(4, 1.2f, 4), new Color(.6f, .45f, .3f));

        var h = Character("Hero", new Color(.2f, .4f, .9f), start);
        hero = h.gameObject.AddComponent<CharacterController>();
        hero.height = 2; hero.radius = .45f; hero.center = Vector3.zero;

        Vector3[] spots = {
            new Vector3(-7,2.2f,-3), new Vector3(7,2.2f,2), new Vector3(0,2.2f,8),
            new Vector3(-12,1,-12), new Vector3(12,1,-12), new Vector3(-12,1,12), new Vector3(12,1,12),
            new Vector3(0,1,0), new Vector3(-10,1,4), new Vector3(10,1,-5) };
        foreach (var s in spots)
        {
            var c = Part(PrimitiveType.Cylinder, transform, s, new Vector3(.8f, .08f, .8f), Color.yellow);
            c.rotation = Quaternion.Euler(90, 0, 0);
            coins.Add(c);
        }
        Vector3[] es = { new Vector3(-9,1,9), new Vector3(9,1,9), new Vector3(10,1,-9), new Vector3(-4,1,2) };
        foreach (var e in es) { enemies.Add(Character("Enemy", new Color(.85f, .2f, .2f), e)); homes.Add(e); }
    }

    Transform Part(PrimitiveType type, Transform parent, Vector3 pos, Vector3 size, Color color)
    {
        var g = GameObject.CreatePrimitive(type);
        g.GetComponent<Collider>().enabled = false;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = size;
        g.GetComponent<Renderer>().material = new Material(baseMat) { color = color };
        return g.transform;
    }

    void Block(Vector3 pos, Vector3 size, Color color)
    {
        Part(PrimitiveType.Cube, transform, pos, size, color).GetComponent<Collider>().enabled = true;
    }

    Transform Character(string name, Color color, Vector3 pos)
    {
        var root = new GameObject(name).transform;
        root.SetParent(transform);
        root.position = pos;
        var skin = new Color(1f, .8f, .65f);
        Part(PrimitiveType.Cube, root, new Vector3(0, .05f, 0), new Vector3(.7f, .7f, .4f), color);
        Part(PrimitiveType.Sphere, root, new Vector3(0, .7f, 0), Vector3.one * .6f, skin);
        Part(PrimitiveType.Sphere, root, new Vector3(-.12f, .75f, .27f), Vector3.one * .1f, Color.black);
        Part(PrimitiveType.Sphere, root, new Vector3(.12f, .75f, .27f), Vector3.one * .1f, Color.black);
        var l = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            bool leg = i < 2;
            var joint = new GameObject("Joint").transform;
            joint.SetParent(root, false);
            joint.localPosition = new Vector3((i % 2 == 0 ? -1 : 1) * (leg ? .18f : .48f), leg ? -.3f : .35f, 0);
            Part(PrimitiveType.Cube, joint, new Vector3(0, -.33f, 0), new Vector3(.22f, .66f, .25f), leg ? Color.gray : skin);
            l[i] = joint;
        }
        limbs[root] = l;
        return root;
    }

    void Animate(Transform c, bool moving)
    {
        float a = moving ? Mathf.Sin(Time.time * 12) * 40 : 0;
        var l = limbs[c];
        for (int i = 0; i < 4; i++)
            l[i].localRotation = Quaternion.Euler(i == 0 || i == 3 ? a : -a, 0, 0);
    }

    void Play(string name) { sfx.PlayOneShot(Resources.Load<AudioClip>("Audio/" + name)); }

    void Respawn()
    {
        Play("hit");
        hero.enabled = false;
        hero.transform.position = start;
        hero.enabled = true;
        vy = 0; safe = 2;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
        if (over) { if (Input.GetKeyDown(KeyCode.R)) Restart(); return; }
        float dt = Time.deltaTime;
        time -= dt; safe -= dt;

        var dir = Vector3.ClampMagnitude(new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical")), 1);
        if (hero.isGrounded)
        {
            vy = -2;
            if (Input.GetKeyDown(KeyCode.Space)) { vy = 8; Play("jump"); }
        }
        vy -= 20 * dt;
        hero.Move((dir * 6 + Vector3.up * vy) * dt);
        if (dir != Vector3.zero) hero.transform.forward = dir;
        Animate(hero.transform, dir != Vector3.zero);
        var p = hero.transform.position;
        if (p.y < -5) Respawn();

        for (int i = coins.Count - 1; i >= 0; i--)
        {
            coins[i].Rotate(0, 120 * dt, 0, Space.World);
            if (Vector3.Distance(coins[i].position, p) < 1.2f)
            {
                Destroy(coins[i].gameObject); coins.RemoveAt(i);
                score++; Play("coin");
            }
        }
        for (int i = 0; i < enemies.Count; i++)
        {
            var e = enemies[i];
            bool chase = safe <= 0 && Vector3.Distance(e.position, p) < 8;
            var goal = chase ? p : homes[i];
            goal.y = e.position.y;
            var d = goal - e.position;
            bool moving = d.magnitude > .3f;
            if (moving) { e.forward = d.normalized; e.position += d.normalized * 2.8f * dt; }
            Animate(e, moving);
            if (safe <= 0 && Vector3.Distance(e.position, p) < .9f) { Respawn(); break; }
        }
        if (score == TotalCoins) { over = true; Play("win"); }
        else if (time <= 0) { time = 0; over = true; Play("lose"); }
    }

    void LateUpdate()
    {
        if (!hero) return;
        camT.position = hero.transform.position + new Vector3(0, 9, -11);
        camT.LookAt(hero.transform.position);
    }

    void Restart()
    {
        Destroy(gameObject);
        Boot();
    }

    void OnGUI()
    {
        GUI.skin.label.fontSize = GUI.skin.button.fontSize = 28;
        GUI.Label(new Rect(20, 20, 600, 50), "Coins: " + score + "/" + TotalCoins + "    Time: " + Mathf.CeilToInt(time));
        if (!over) return;
        float x = Screen.width / 2f - 130, y = Screen.height / 2f - 60;
        GUI.Box(new Rect(x, y, 260, 140), "");
        GUI.Label(new Rect(x + 60, y + 15, 200, 50), score == TotalCoins ? "YOU WIN!" : "TIME UP!");
        if (GUI.Button(new Rect(x + 40, y + 75, 180, 45), "Restart (R)")) Restart();
    }
}
