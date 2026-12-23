#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Menu: BossFight > Setup Scene   (sahneyi tek seferde kurar)
public static class BossFightSetup
{
    static Sprite S(string path, string name)
    {
        foreach (var o in AssetDatabase.LoadAllAssetsAtPath(path))
            if (o is Sprite s && s.name == name) return s;
        Debug.LogError("Sprite bulunamadi: " + path + " / " + name);
        return null;
    }

    static T Add<T>(GameObject go) where T : Component
    {
        var c = go.GetComponent<T>();
        return c != null ? c : go.AddComponent<T>();
    }

    [MenuItem("BossFight/Setup Scene")]
    public static void Setup()
    {
        // ---------- Kamera ----------
        var cam = Camera.main;
        cam.backgroundColor = new Color(0.04f, 0.05f, 0.08f);

        // ---------- PLAYER ----------
        var player = GameObject.Find("Player");
        var sr = player.GetComponent<SpriteRenderer>();
        sr.sprite = S("Assets/Characters/Player/Player_Idle.png", "Player_Idle_0");
        sr.sortingOrder = 10;
        var pAnim = Add<Animator>(player);
        pAnim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/Player/Player.controller");
        var ground = GameObject.Find("Ground");
        ground.transform.position = new Vector3(0f, -5f, 0f);   // zemin carpisma kutusu (ust yuzey y=-4.5)
        player.transform.position = new Vector3(-6f, -4.45f, 0f);
        player.transform.localScale = Vector3.one;
        var cap = player.GetComponent<CapsuleCollider2D>();
        cap.offset = new Vector2(0f, 1.05f);
        cap.size = new Vector2(0.9f, 2.1f);
        var gc = player.transform.Find("GroundCheck");
        gc.localPosition = new Vector3(0f, 0f, 0f);
        var ap = player.transform.Find("AttackPoint");
        if (ap == null)
        {
            ap = new GameObject("AttackPoint").transform;
            ap.SetParent(player.transform, false);
        }
        ap.localPosition = new Vector3(1.3f, 1.1f, 0f);
        var pHealth = Add<Health>(player);
        pHealth.maxHealth = 100;
        var pc = player.GetComponent<PlayerController>();
        pc.anim = pAnim;
        pc.attackPoint = ap;
        pc.groundCheck = gc;
        pc.jumpForce = 13f;
        pc.groundLayer = 1 << LayerMask.NameToLayer("Ground");

        // ---------- Mermi prefab ----------
        System.IO.Directory.CreateDirectory("Assets/Prefabs");
        var orb = new GameObject("BossOrb");
        var osr = orb.AddComponent<SpriteRenderer>();
        osr.sprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd");
        osr.color = new Color(0.85f, 0.35f, 1f);
        osr.sortingOrder = 12;
        orb.transform.localScale = Vector3.one * 0.9f;
        var circle = orb.AddComponent<CircleCollider2D>();
        circle.isTrigger = true;
        circle.radius = 0.3f;
        var orb_rb = orb.AddComponent<Rigidbody2D>();
        orb_rb.bodyType = RigidbodyType2D.Kinematic;
        orb.AddComponent<Projectile>();
        var prefab = PrefabUtility.SaveAsPrefabAsset(orb, "Assets/Prefabs/BossOrb.prefab");
        Object.DestroyImmediate(orb);

        // ---------- BOSS ----------
        var boss = GameObject.Find("Boss");
        if (boss != null) Object.DestroyImmediate(boss);
        boss = new GameObject("Boss");
        boss.transform.position = new Vector3(6f, -4.45f, 0f);
        boss.transform.localScale = new Vector3(-1.7f, 1.7f, 1f);   // boss buyuk (oyuncuya bakiyor)
        var bsr = boss.AddComponent<SpriteRenderer>();
        bsr.sprite = S("Assets/Characters/Boss/Boss_Idle.png", "Boss_Idle_0");
        bsr.sortingOrder = 9;
        var bAnim = boss.AddComponent<Animator>();
        bAnim.runtimeAnimatorController = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Animations/Boss/Boss.controller");
        var bcol = boss.AddComponent<BoxCollider2D>();
        bcol.offset = new Vector2(0f, 1.8f);
        bcol.size = new Vector2(1.6f, 3.6f);
        var bHealth = boss.AddComponent<Health>();
        bHealth.maxHealth = 120;
        var shoot = new GameObject("ShootPoint").transform;
        shoot.SetParent(boss.transform, false);
        shoot.localPosition = new Vector3(1.2f, 2.0f, 0f);
        var bc = boss.AddComponent<BossController>();
        bc.player = player.transform;
        bc.shootPoint = shoot;
        bc.projectilePrefab = prefab;

        // ---------- PARALLAX ARKA PLAN ----------
        var old = GameObject.Find("Background");
        if (old != null) Object.DestroyImmediate(old);
        var bg = new GameObject("Background");
        float[] strength = { 0.01f, 0.02f, 0.04f, 0.07f, 0.10f };
        for (int i = 1; i <= 5; i++)
        {
            var layer = new GameObject("BG_" + i);
            layer.transform.SetParent(bg.transform, false);
            var lsr = layer.AddComponent<SpriteRenderer>();
            lsr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Sprites/dark_forest_" + i + ".png");
            lsr.sortingOrder = -6 + i;
            var size = lsr.sprite.bounds.size;
            float k = Mathf.Max(24f / size.x, 10.8f / size.y);
            layer.transform.localScale = new Vector3(k, k, 1f);
            var pl = layer.AddComponent<ParallaxLayer>();
            pl.target = player.transform;
            pl.strength = strength[i - 1];
        }

        // ---------- UI ----------
        var oldCanvas = GameObject.Find("Canvas");
        if (oldCanvas != null) Object.DestroyImmediate(oldCanvas);
        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;
        if (Object.FindFirstObjectByType<EventSystem>() == null)
            new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        var uiSprite = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
        Image pFill, bFill; Text pLabel, bLabel;
        MakeBar(canvasGo.transform, "PlayerHealthBar", false, new Color(0.3f, 0.9f, 0.35f), uiSprite, out pFill, out pLabel);
        MakeBar(canvasGo.transform, "BossHealthBar", true, new Color(0.9f, 0.25f, 0.25f), uiSprite, out bFill, out bLabel);

        var panel = NewUI("EndPanel", canvasGo.transform);
        Stretch(panel);
        var pImg = panel.AddComponent<Image>();
        pImg.color = new Color(0f, 0f, 0f, 0.75f);
        var endText = MakeText("EndText", panel.transform, "YOU WIN", 150, Color.white, TextAnchor.MiddleCenter);
        var etr = endText.rectTransform;
        etr.anchorMin = etr.anchorMax = new Vector2(0.5f, 0.5f);
        etr.sizeDelta = new Vector2(1400, 260);
        etr.anchoredPosition = new Vector2(0, 90);
        var btnGo = NewUI("RestartButton", panel.transform);
        var btr = (RectTransform)btnGo.transform;
        btr.anchorMin = btr.anchorMax = new Vector2(0.5f, 0.5f);
        btr.sizeDelta = new Vector2(460, 120);
        btr.anchoredPosition = new Vector2(0, -130);
        var bimg = btnGo.AddComponent<Image>();
        bimg.sprite = uiSprite;
        bimg.type = Image.Type.Sliced;
        bimg.color = new Color(0.95f, 0.8f, 0.25f);
        var button = btnGo.AddComponent<Button>();
        var btxt = MakeText("Text", btnGo.transform, "RESTART", 56, new Color(0.1f, 0.1f, 0.1f), TextAnchor.MiddleCenter);
        Stretch(btxt.gameObject);

        // ---------- GAME MANAGER ----------
        var gmGo = GameObject.Find("GameManager");
        if (gmGo != null) Object.DestroyImmediate(gmGo);
        gmGo = new GameObject("GameManager");
        var gm = gmGo.AddComponent<GameManager>();
        gm.playerHealth = pHealth;
        gm.bossHealth = bHealth;
        gm.playerFill = pFill;
        gm.bossFill = bFill;
        gm.playerLabel = pLabel;
        gm.bossLabel = bLabel;
        gm.endPanel = panel;
        gm.endText = endText;
        UnityEventTools.AddVoidPersistentListener(button.onClick, gm.Restart);

        // ---------- MUZIK ----------
        var oldMusic = GameObject.Find("Music");
        if (oldMusic != null) Object.DestroyImmediate(oldMusic);
        var musicGo = new GameObject("Music");
        var src = musicGo.AddComponent<AudioSource>();
        src.clip = AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/boss_theme.mp3");
        src.loop = true;
        src.playOnAwake = true;
        src.volume = 0.45f;

        panel.SetActive(false);   // bitis paneli oyun basinda kapali
        EditorUtility.SetDirty(player);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveOpenScenes();
        Debug.Log("BossFight sahnesi kuruldu.");
    }

    static GameObject NewUI(string name, Transform parent)
    {
        var g = new GameObject(name, typeof(RectTransform));
        g.transform.SetParent(parent, false);
        return g;
    }

    static void Stretch(GameObject g)
    {
        var r = (RectTransform)g.transform;
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }

    static Text MakeText(string name, Transform parent, string text, int size, Color color, TextAnchor anchor)
    {
        var g = NewUI(name, parent);
        var t = g.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.text = text;
        t.fontSize = size;
        t.color = color;
        t.alignment = anchor;
        t.horizontalOverflow = HorizontalWrapMode.Overflow;
        t.verticalOverflow = VerticalWrapMode.Overflow;
        return t;
    }

    static void MakeBar(Transform canvas, string name, bool right, Color fillColor, Sprite sprite, out Image fill, out Text label)
    {
        var bar = NewUI(name, canvas);
        var r = (RectTransform)bar.transform;
        r.anchorMin = r.anchorMax = new Vector2(right ? 1f : 0f, 1f);
        r.pivot = new Vector2(right ? 1f : 0f, 1f);
        r.anchoredPosition = new Vector2(right ? -60f : 60f, -50f);
        r.sizeDelta = new Vector2(760, 56);
        var bg = bar.AddComponent<Image>();
        bg.color = new Color(0f, 0f, 0f, 0.65f);

        var f = NewUI("Fill", bar.transform);
        var fr = (RectTransform)f.transform;
        fr.anchorMin = Vector2.zero;
        fr.anchorMax = Vector2.one;
        fr.offsetMin = new Vector2(5, 5);
        fr.offsetMax = new Vector2(-5, -5);
        fill = f.AddComponent<Image>();
        fill.sprite = sprite;
        fill.color = fillColor;
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = right ? 1 : 0;
        fill.fillAmount = 1f;

        label = MakeText("Label", bar.transform, "", 30, Color.white, TextAnchor.MiddleCenter);
        Stretch(label.gameObject);
    }
}
#endif
