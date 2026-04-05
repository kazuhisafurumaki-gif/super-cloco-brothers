using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    static readonly int groundLayerIndex = 6;

    void Start()
    {
        // 横画面固定
        Screen.orientation = UnityEngine.ScreenOrientation.LandscapeLeft;
        Screen.autorotateToPortrait = false;
        Screen.autorotateToPortraitUpsideDown = false;

        // スプライトをResourcesから読み込み
        var playerSprite = LoadSprite("Player");
        var walk1 = LoadSprite("PlayerWalk1");
        var walk2 = LoadSprite("PlayerWalk2");
        var jumpSprite = LoadSprite("PlayerJump");
        var deathSprite = LoadSprite("PlayerDeath");
        var groundSprite = LoadSprite("Ground");
        var pipeBodySprite = LoadSprite("PipeBody");
        var pipeTopSprite = LoadSprite("PipeTop");
        var qblockSprite = LoadSprite("QBlock");
        var brickSprite = LoadSprite("Brick");
        var coinSprite = LoadSprite("Coin");
        var enemySprite = LoadSprite("Enemy");
        var mushroomSprite = LoadSprite("Mushroom");
        var flagPoleSprite = LoadSprite("FlagPole");
        var flagBannerSprite = LoadSprite("FlagBanner");

        float groundY = -3f;
        float groundTop = groundY + 0.5f;

        // --- 地面 ---
        CreateGround("Ground1", -8, 36, groundY, groundSprite);
        CreateGround("Ground2", 32, 20, groundY, groundSprite);
        CreateGround("Ground3", 55, 30, groundY, groundSprite);
        CreateGround("Ground4", 85, 20, groundY, groundSprite);

        // --- プレイヤー ---
        GameObject player = CreateObj("Player", playerSprite, new Vector3(0, groundTop + 0.6f, 0), new Vector3(1f, 1f, 1));
        player.tag = "Player";
        var rb = player.AddComponent<Rigidbody2D>();
        rb.freezeRotation = true;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        var playerCol = player.AddComponent<BoxCollider2D>();
        playerCol.size = new Vector2(0.8f, 1f);
        var noFriction = new PhysicsMaterial2D("NoFriction");
        noFriction.friction = 0f;
        noFriction.bounciness = 0f;
        playerCol.sharedMaterial = noFriction;
        var controller = player.AddComponent<PlayerController>();
        controller.idleSprite = playerSprite;
        controller.walk1Sprite = walk1;
        controller.walk2Sprite = walk2;
        controller.jumpSprite = jumpSprite;
        controller.deathSprite = deathSprite;

        GameObject groundCheck = new GameObject("GroundCheck");
        groundCheck.transform.SetParent(player.transform);
        groundCheck.transform.localPosition = new Vector3(0, -0.55f, 0);
        controller.groundCheck = groundCheck.transform;
        controller.groundCheckRadius = 0.3f;
        controller.groundLayer = 1 << groundLayerIndex;

        // --- GameManager ---
        GameObject gmObj = new GameObject("GameManager");
        gmObj.AddComponent<GameManager>();
        gmObj.AddComponent<TouchController>();

        // --- SoundManager ---
        var sm = gmObj.AddComponent<SoundManager>();
        sm.jumpClip = Resources.Load<AudioClip>("Jump");
        sm.coinClip = Resources.Load<AudioClip>("Coin");
        sm.stompClip = Resources.Load<AudioClip>("Stomp");
        sm.deathClip = Resources.Load<AudioClip>("Death");
        sm.blockClip = Resources.Load<AudioClip>("Block");
        sm.clearClip = Resources.Load<AudioClip>("Clear");
        sm.damageClip = Resources.Load<AudioClip>("Damage");
        sm.powerUpClip = Resources.Load<AudioClip>("PowerUp");
        sm.bgmClip = Resources.Load<AudioClip>("BGM");

        // --- パイプ ---
        CreatePipe("Pipe1", 14, groundTop, 1.5f, pipeBodySprite, pipeTopSprite);
        CreatePipe("Pipe2", 24, groundTop, 2f, pipeBodySprite, pipeTopSprite);
        CreatePipe("Pipe3", 38, groundTop, 1.5f, pipeBodySprite, pipeTopSprite);
        CreatePipe("Pipe4", 60, groundTop, 2.5f, pipeBodySprite, pipeTopSprite);

        // --- ハテナブロック ---
        float blockY1 = groundTop + 3.5f;
        float blockY2 = groundTop + 5.5f;
        CreateQuestionBlock("QBlock_8", 8, blockY1, true, mushroomSprite, qblockSprite);
        CreateQuestionBlock("QBlock_42", 42, blockY1, true, mushroomSprite, qblockSprite);
        foreach (var pos in new float[] { 10, 18, 65 })
            CreateQuestionBlock($"QBlock_{pos}", pos, blockY1, false, null, qblockSprite);
        CreateQuestionBlock("QBlock_20h", 20, blockY2, false, null, qblockSprite);
        CreateQuestionBlock("QBlock_70h", 70, blockY2, true, mushroomSprite, qblockSprite);

        // --- レンガブロック ---
        foreach (var pos in new float[] { 9, 11, 17, 19, 44, 46 })
            CreateBrick($"Brick_{pos}", pos, blockY1, brickSprite);
        for (int i = 44; i <= 48; i++)
            CreateBrick($"Brick_{i}h", i, blockY2, brickSprite);

        // --- コイン ---
        float coinY = groundTop + 1.5f;
        foreach (var pos in new float[] { 5, 6, 7, 25, 26, 35, 36, 37, 58, 59, 75, 76, 77 })
            CreateCoin($"Coin_{pos}", pos, coinY, coinSprite);

        // --- 敵 ---
        CreateEnemy("Enemy1", 10, 15, groundTop, enemySprite);
        CreateEnemy("Enemy2", 22, 27, groundTop, enemySprite);
        CreateEnemy("Enemy3", 34, 37, groundTop, enemySprite);
        CreateEnemy("Enemy4", 56, 62, groundTop, enemySprite);
        CreateEnemy("Enemy5", 68, 74, groundTop, enemySprite);
        CreateEnemy("Enemy6", 80, 85, groundTop, enemySprite);

        // --- 階段 ---
        float stairX = 90;
        for (int i = 1; i <= 8; i++)
            CreateStairBlock($"Stair_{i}", stairX + i, groundTop, i, brickSprite);

        // --- ゴールポール ---
        float goalX = 100;
        CreateObj("GoalPole", flagPoleSprite, new Vector3(goalX, groundTop + 3f, 0), new Vector3(1f, 4f, 1));
        CreateObj("GoalBanner", flagBannerSprite, new Vector3(goalX + 0.6f, groundTop + 5.5f, 0), new Vector3(1f, 1f, 1));
        GameObject flagTrigger = new GameObject("GoalFlag");
        flagTrigger.transform.position = new Vector3(goalX, groundTop + 3f, 0);
        var flagCollider = flagTrigger.AddComponent<BoxCollider2D>();
        flagCollider.isTrigger = true;
        flagCollider.size = new Vector2(2f, 8f);
        var goalFlag = flagTrigger.AddComponent<GoalFlag>();

        // --- お城 ---
        float castleX = goalX + 6;
        var castleSprite = LoadSprite("Castle");
        Vector3 castlePos = new Vector3(castleX, groundTop + 1.5f, 0);
        CreateObj("Castle", castleSprite, castlePos, new Vector3(3f, 3f, 1));
        goalFlag.castlePosition = castlePos;

        // --- カメラ設定 ---
        Camera.main.backgroundColor = new Color(0.4f, 0.7f, 1f);
        Camera.main.orthographicSize = 5;
        var camFollow = Camera.main.gameObject.AddComponent<CameraFollow>();
        camFollow.target = player.transform;
        camFollow.offset = new Vector3(2, 1, -10);
    }

    Sprite LoadSprite(string name)
    {
        return Resources.Load<Sprite>(name);
    }

    GameObject CreateObj(string name, Sprite sprite, Vector3 position, Vector3 scale)
    {
        GameObject obj = new GameObject(name);
        obj.transform.position = position;
        obj.transform.localScale = scale;
        var sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        return obj;
    }

    void CreateGround(string name, float startX, float width, float y, Sprite sprite)
    {
        float centerX = startX + width / 2f;
        GameObject ground = CreateObj(name, sprite, new Vector3(centerX, y, 0), new Vector3(width, 1, 1));
        var col = ground.AddComponent<BoxCollider2D>();
        col.size = new Vector2(1f, 1f);
        ground.layer = groundLayerIndex;
    }

    void CreatePipe(string name, float x, float groundTop, float height, Sprite bodySprite, Sprite topSprite)
    {
        float pipeY = groundTop + height / 2f;
        GameObject pipe = CreateObj(name, bodySprite, new Vector3(x, pipeY, 0), new Vector3(1.2f, height, 1));
        var pipeCol = pipe.AddComponent<BoxCollider2D>();
        pipeCol.size = new Vector2(1f, 1f);
        pipe.layer = groundLayerIndex;

        GameObject pipeTop = CreateObj(name + "_Top", topSprite, new Vector3(x, groundTop + height + 0.15f, 0), new Vector3(1.4f, 0.3f, 1));
        var pipeTopCol = pipeTop.AddComponent<BoxCollider2D>();
        pipeTopCol.size = new Vector2(1f, 1f);
        pipeTop.layer = groundLayerIndex;
        pipeTop.transform.SetParent(pipe.transform);
    }

    void CreateQuestionBlock(string name, float x, float y, bool mushroom, Sprite mushroomSprite, Sprite blockSprite)
    {
        GameObject block = CreateObj(name, blockSprite, new Vector3(x, y, 0), new Vector3(1, 1, 1));
        var blockCol = block.AddComponent<BoxCollider2D>();
        blockCol.size = new Vector2(1f, 1f);
        block.layer = groundLayerIndex;
        var qb = block.AddComponent<QuestionBlock>();
        qb.spawnsMushroom = mushroom;
        qb.mushroomSprite = mushroomSprite;
    }

    void CreateBrick(string name, float x, float y, Sprite sprite)
    {
        GameObject block = CreateObj(name, sprite, new Vector3(x, y, 0), new Vector3(1, 1, 1));
        var brickCol = block.AddComponent<BoxCollider2D>();
        brickCol.size = new Vector2(1f, 1f);
        block.layer = groundLayerIndex;
    }

    void CreateCoin(string name, float x, float y, Sprite sprite)
    {
        GameObject coin = CreateObj(name, sprite, new Vector3(x, y, 0), new Vector3(0.5f, 0.5f, 1));
        var col = coin.AddComponent<CircleCollider2D>();
        col.radius = 0.5f;
        col.isTrigger = true;
        coin.AddComponent<Coin>();
    }

    void CreateEnemy(string name, float patrolLeft, float patrolRight, float groundTop, Sprite sprite)
    {
        float startX = (patrolLeft + patrolRight) / 2f;
        float enemyY = groundTop + 0.35f;
        GameObject enemy = CreateObj(name, sprite, new Vector3(startX, enemyY, 0), new Vector3(0.7f, 0.7f, 1));
        var enemyRb = enemy.AddComponent<Rigidbody2D>();
        enemyRb.freezeRotation = true;
        enemyRb.bodyType = RigidbodyType2D.Kinematic;
        var enemyCol = enemy.AddComponent<BoxCollider2D>();
        enemyCol.size = new Vector2(1f, 1f);

        var simpleEnemy = enemy.AddComponent<SimpleEnemy>();

        GameObject lp = new GameObject(name + "_LeftPoint");
        lp.transform.position = new Vector3(patrolLeft, enemyY, 0);
        GameObject rp = new GameObject(name + "_RightPoint");
        rp.transform.position = new Vector3(patrolRight, enemyY, 0);

        simpleEnemy.leftPoint = lp.transform;
        simpleEnemy.rightPoint = rp.transform;
    }

    void CreateStairBlock(string name, float x, float groundTop, int height, Sprite sprite)
    {
        for (int j = 0; j < height; j++)
        {
            GameObject block = CreateObj($"{name}_{j}", sprite,
                new Vector3(x, groundTop + 0.5f + j, 0), new Vector3(1, 1, 1));
            var stairCol = block.AddComponent<BoxCollider2D>();
            stairCol.size = new Vector2(1f, 1f);
            block.layer = groundLayerIndex;
        }
    }
}
