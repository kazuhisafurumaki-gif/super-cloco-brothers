using UnityEngine;
using UnityEditor;
using System.IO;

public static class PixelArtSprites
{
    static readonly string spriteFolder = "Assets/Resources";

    // 色定義
    static readonly Color T = Color.clear; // 透明
    static readonly Color R = new Color(0.9f, 0.15f, 0.15f); // 赤
    static readonly Color B = new Color(0.2f, 0.4f, 0.9f);   // 青
    static readonly Color S = new Color(1f, 0.82f, 0.65f);    // 肌色
    static readonly Color BR = new Color(0.55f, 0.3f, 0.15f); // 茶色
    static readonly Color DB = new Color(0.35f, 0.2f, 0.1f);  // 濃茶
    static readonly Color W = Color.white;
    static readonly Color BK = Color.black;
    static readonly Color Y = new Color(1f, 0.85f, 0f);       // 黄色
    static readonly Color DY = new Color(0.85f, 0.65f, 0f);   // 濃い黄色
    static readonly Color G = new Color(0.1f, 0.7f, 0.1f);    // 緑
    static readonly Color DG = new Color(0.05f, 0.5f, 0.05f); // 濃緑
    static readonly Color GR = new Color(0.5f, 0.5f, 0.5f);   // グレー

    public static Sprite CreatePlayer()
    {
        // 16x16 マリオ風ドット絵
        Color[,] pixels = {
            { T, T, T, T, T, R, R, R, R, R, T, T, T, T, T, T },
            { T, T, T, T, R, R, R, R, R, R, R, R, R, T, T, T },
            { T, T, T, T, BR,BR,BR,S, S, BK,S, T, T, T, T, T },
            { T, T, T, BR,S, BR,S, S, S, BK,S, S, S, T, T, T },
            { T, T, T, BR,S, BR,BR,S, S, S, BK,S, S, S, T, T },
            { T, T, T, BR,BR,S, S, S, S, BK,BK,BK,BK, T, T, T },
            { T, T, T, T, T, S, S, S, S, S, S, S, T, T, T, T },
            { T, T, T, T, R, R, B, R, R, R, T, T, T, T, T, T },
            { T, T, T, R, R, R, B, R, R, B, R, R, R, T, T, T },
            { T, T, R, R, R, R, B, B, B, B, R, R, R, R, T, T },
            { T, T, S, S, R, B, Y, B, B, Y, B, R, S, S, T, T },
            { T, T, S, S, S, B, B, B, B, B, B, S, S, S, T, T },
            { T, T, S, S, B, B, B, B, B, B, B, B, S, S, T, T },
            { T, T, T, T, B, B, B, T, T, B, B, B, T, T, T, T },
            { T, T, T, BR,BR,BR, T, T, T, T, BR,BR,BR, T, T, T },
            { T, T, BR,BR,BR,BR, T, T, T, T, BR,BR,BR,BR, T, T },
        };
        return MakeSprite(pixels, "Player");
    }

    public static Sprite CreatePlayerWalk1()
    {
        // 歩きフレーム1（右足前）
        Color[,] pixels = {
            { T, T, T, T, T, R, R, R, R, R, T, T, T, T, T, T },
            { T, T, T, T, R, R, R, R, R, R, R, R, R, T, T, T },
            { T, T, T, T, BR,BR,BR,S, S, BK,S, T, T, T, T, T },
            { T, T, T, BR,S, BR,S, S, S, BK,S, S, S, T, T, T },
            { T, T, T, BR,S, BR,BR,S, S, S, BK,S, S, S, T, T },
            { T, T, T, BR,BR,S, S, S, S, BK,BK,BK,BK, T, T, T },
            { T, T, T, T, T, S, S, S, S, S, S, S, T, T, T, T },
            { T, T, T, R, R, R, B, R, R, T, T, T, T, T, T, T },
            { T, T, R, R, R, R, B, R, R, B, R, T, T, T, T, T },
            { T, T, R, R, R, R, B, B, B, B, R, R, T, T, T, T },
            { T, T, T, S, R, B, Y, B, B, Y, B, R, T, T, T, T },
            { T, T, T, S, S, B, B, B, B, B, B, T, T, T, T, T },
            { T, T, T, T, B, B, B, B, B, B, T, T, T, T, T, T },
            { T, T, T, T, T, BR,BR,BR,T, T, T, T, T, T, T, T },
            { T, T, T, T, T, BR,BR,BR,T, BR,BR,BR, T, T, T, T },
            { T, T, T, T, T, T, T, T, BR,BR,BR,BR, T, T, T, T },
        };
        return MakeSprite(pixels, "PlayerWalk1");
    }

    public static Sprite CreatePlayerWalk2()
    {
        // 歩きフレーム2（左足前）
        Color[,] pixels = {
            { T, T, T, T, T, R, R, R, R, R, T, T, T, T, T, T },
            { T, T, T, T, R, R, R, R, R, R, R, R, R, T, T, T },
            { T, T, T, T, BR,BR,BR,S, S, BK,S, T, T, T, T, T },
            { T, T, T, BR,S, BR,S, S, S, BK,S, S, S, T, T, T },
            { T, T, T, BR,S, BR,BR,S, S, S, BK,S, S, S, T, T },
            { T, T, T, BR,BR,S, S, S, S, BK,BK,BK,BK, T, T, T },
            { T, T, T, T, T, S, S, S, S, S, S, S, T, T, T, T },
            { T, T, T, T, T, T, R, R, B, R, R, R, T, T, T, T },
            { T, T, T, T, R, R, B, R, R, B, R, R, R, T, T, T },
            { T, T, T, T, R, R, B, B, B, B, R, R, R, R, T, T },
            { T, T, T, T, R, B, Y, B, B, Y, B, R, S, T, T, T },
            { T, T, T, T, T, B, B, B, B, B, B, S, S, T, T, T },
            { T, T, T, T, T, T, B, B, B, B, B, T, T, T, T, T },
            { T, T, T, T, T, T, T, T, BR,BR,BR, T, T, T, T, T },
            { T, T, T, T, BR,BR,BR, T, BR,BR,BR, T, T, T, T, T },
            { T, T, T, T, BR,BR,BR,BR, T, T, T, T, T, T, T, T },
        };
        return MakeSprite(pixels, "PlayerWalk2");
    }

    public static Sprite CreatePlayerJump()
    {
        // ジャンプポーズ（腕上げ、足揃え）
        Color[,] pixels = {
            { T, T, T, T, T, R, R, R, R, R, T, T, T, T, T, T },
            { T, T, T, T, R, R, R, R, R, R, R, R, R, T, T, T },
            { T, T, T, T, BR,BR,BR,S, S, BK,S, T, T, T, T, T },
            { T, T, T, BR,S, BR,S, S, S, BK,S, S, S, T, T, T },
            { T, T, T, BR,S, BR,BR,S, S, S, BK,S, S, S, T, T },
            { T, T, T, BR,BR,S, S, S, S, BK,BK,BK,BK, T, T, T },
            { T, T, T, T, T, S, S, S, S, S, S, S, T, T, T, T },
            { T, T, S, R, R, R, B, R, R, R, R, R, S, T, T, T },
            { T, S, S, R, R, R, B, R, R, B, R, R, S, S, T, T },
            { T, S, T, R, R, R, B, B, B, B, R, R, T, S, T, T },
            { T, T, T, T, R, B, Y, B, B, Y, B, T, T, T, T, T },
            { T, T, T, T, T, B, B, B, B, B, B, T, T, T, T, T },
            { T, T, T, T, B, B, B, T, T, B, B, B, T, T, T, T },
            { T, T, T, BR,BR,BR, T, T, T, T, BR,BR,BR, T, T, T },
            { T, T, BR,BR,BR, T, T, T, T, T, T, BR,BR,BR, T, T },
            { T, T, T, T, T, T, T, T, T, T, T, T, T, T, T, T },
        };
        return MakeSprite(pixels, "PlayerJump");
    }

    public static Sprite CreatePlayerDeath()
    {
        // 死亡ポーズ（ひっくり返り）
        Color[,] pixels = {
            { T, T, BR,BR,BR,BR, T, T, T, T, BR,BR,BR,BR, T, T },
            { T, T, T, BR,BR,BR, T, T, T, T, BR,BR,BR, T, T, T },
            { T, T, T, T, B, B, B, T, T, B, B, B, T, T, T, T },
            { T, T, S, S, B, B, B, B, B, B, B, B, S, S, T, T },
            { T, T, S, S, S, B, B, B, B, B, B, S, S, S, T, T },
            { T, T, S, S, R, B, Y, B, B, Y, B, R, S, S, T, T },
            { T, T, R, R, R, R, B, B, B, B, R, R, R, R, T, T },
            { T, T, R, R, R, R, B, R, R, B, R, R, R, T, T, T },
            { T, T, T, T, R, R, B, R, R, R, T, T, T, T, T, T },
            { T, T, T, T, T, S, S, S, S, S, S, S, T, T, T, T },
            { T, T, T, BR,BR,S, S, S, S, BK,BK,BK,BK, T, T, T },
            { T, T, T, BR,S, BR,BR,S, S, S, BK,S, S, S, T, T },
            { T, T, T, BR,S, BR,S, S, S, BK,S, S, S, T, T, T },
            { T, T, T, T, BR,BR,BR,S, S, BK,S, T, T, T, T, T },
            { T, T, T, T, R, R, R, R, R, R, R, R, R, T, T, T },
            { T, T, T, T, T, R, R, R, R, R, T, T, T, T, T, T },
        };
        return MakeSprite(pixels, "PlayerDeath");
    }

    public static Sprite CreateEnemy()
    {
        // 16x16 クリボー風ドット絵
        Color[,] pixels = {
            { T, T, T, T, T, T, BR,BR,BR,BR, T, T, T, T, T, T },
            { T, T, T, T, T, BR,BR,BR,BR,BR,BR, T, T, T, T, T },
            { T, T, T, T, BR,BR,BR,BR,BR,BR,BR,BR, T, T, T, T },
            { T, T, T, BR,BR,DB,BR,BR,BR,BR,DB,BR,BR, T, T, T },
            { T, T, BR,BR,DB,DB,BR,BR,BR,BR,DB,DB,BR,BR, T, T },
            { T, T, BR,W, BK,DB,BR,BR,BR,BR,DB,BK,W, BR, T, T },
            { T, BR,BR,W, BK,DB,DB,BR,BR,DB,DB,BK,W, BR,BR, T },
            { T, BR,BR,BR,DB,DB,DB,DB,DB,DB,DB,DB,BR,BR,BR, T },
            { BR,BR,BR,BR,BR,DB,DB,DB,DB,DB,DB,BR,BR,BR,BR,BR },
            { T, T, T, T, T, S, S, S, S, S, S, T, T, T, T, T },
            { T, T, T, T, S, S, S, S, S, S, S, S, T, T, T, T },
            { T, T, T, S, S, S, S, S, S, S, S, S, S, T, T, T },
            { T, T, T, T, T, BK,BK,T, T, BK,BK, T, T, T, T, T },
            { T, T, T, T, BK,BK,BK, T, T, BK,BK,BK, T, T, T, T },
            { T, T, T, BK,BK,BK,BK, T, T, BK,BK,BK,BK, T, T, T },
            { T, T, T, BK,BK,BK,BK, T, T, BK,BK,BK,BK, T, T, T },
        };
        return MakeSprite(pixels, "Enemy");
    }

    public static Sprite CreateCoin()
    {
        // 12x12 コイン
        Color[,] pixels = {
            { T, T, T, T, Y, Y, Y, Y, T, T, T, T },
            { T, T, T, Y, Y, Y, Y, Y, Y, T, T, T },
            { T, T, Y, Y, DY,Y, Y, DY,Y, Y, T, T },
            { T, Y, Y, DY,DY,Y, Y, DY,DY,Y, Y, T },
            { Y, Y, DY,DY,Y, Y, Y, Y, DY,DY,Y, Y },
            { Y, Y, DY,Y, Y, DY,DY,Y, Y, DY,Y, Y },
            { Y, Y, DY,Y, Y, DY,DY,Y, Y, DY,Y, Y },
            { Y, Y, DY,DY,Y, Y, Y, Y, DY,DY,Y, Y },
            { T, Y, Y, DY,DY,Y, Y, DY,DY,Y, Y, T },
            { T, T, Y, Y, DY,Y, Y, DY,Y, Y, T, T },
            { T, T, T, Y, Y, Y, Y, Y, Y, T, T, T },
            { T, T, T, T, Y, Y, Y, Y, T, T, T, T },
        };
        return MakeSprite(pixels, "Coin");
    }

    public static Sprite CreateQuestionBlock()
    {
        // 16x16 ハテナブロック
        Color[,] pixels = {
            { DY,DY,DY,DY,DY,DY,DY,DY,DY,DY,DY,DY,DY,DY,DY,DY },
            { DY,Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, DY },
            { DY,Y, Y, Y, Y, Y, DY,DY,DY,DY,Y, Y, Y, Y, Y, DY },
            { DY,Y, Y, Y, Y, DY,DY,Y, Y, DY,DY,Y, Y, Y, Y, DY },
            { DY,Y, Y, Y, Y, DY,DY,Y, Y, DY,DY,Y, Y, Y, Y, DY },
            { DY,Y, Y, Y, Y, Y, Y, Y, Y, DY,DY,Y, Y, Y, Y, DY },
            { DY,Y, Y, Y, Y, Y, Y, Y, DY,DY,Y, Y, Y, Y, Y, DY },
            { DY,Y, Y, Y, Y, Y, Y, DY,DY,Y, Y, Y, Y, Y, Y, DY },
            { DY,Y, Y, Y, Y, Y, Y, DY,DY,Y, Y, Y, Y, Y, Y, DY },
            { DY,Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, DY },
            { DY,Y, Y, Y, Y, Y, Y, DY,DY,Y, Y, Y, Y, Y, Y, DY },
            { DY,Y, Y, Y, Y, Y, Y, DY,DY,Y, Y, Y, Y, Y, Y, DY },
            { DY,Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, DY },
            { DY,Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, DY },
            { DY,Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, Y, DY },
            { DY,DY,DY,DY,DY,DY,DY,DY,DY,DY,DY,DY,DY,DY,DY,DY },
        };
        return MakeSprite(pixels, "QBlock");
    }

    public static Sprite CreateBrick()
    {
        // 16x16 レンガブロック
        Color[,] pixels = {
            { DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB },
            { DB,BR,BR,BR,DB,BR,BR,BR,BR,BR,BR,BR,DB,BR,BR,BR },
            { DB,BR,BR,BR,DB,BR,BR,BR,BR,BR,BR,BR,DB,BR,BR,BR },
            { DB,BR,BR,BR,DB,BR,BR,BR,BR,BR,BR,BR,DB,BR,BR,BR },
            { DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB },
            { DB,BR,BR,BR,BR,BR,DB,BR,BR,BR,DB,BR,BR,BR,BR,BR },
            { DB,BR,BR,BR,BR,BR,DB,BR,BR,BR,DB,BR,BR,BR,BR,BR },
            { DB,BR,BR,BR,BR,BR,DB,BR,BR,BR,DB,BR,BR,BR,BR,BR },
            { DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB },
            { DB,BR,BR,BR,DB,BR,BR,BR,BR,BR,BR,BR,DB,BR,BR,BR },
            { DB,BR,BR,BR,DB,BR,BR,BR,BR,BR,BR,BR,DB,BR,BR,BR },
            { DB,BR,BR,BR,DB,BR,BR,BR,BR,BR,BR,BR,DB,BR,BR,BR },
            { DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB,DB },
            { DB,BR,BR,BR,BR,BR,DB,BR,BR,BR,DB,BR,BR,BR,BR,BR },
            { DB,BR,BR,BR,BR,BR,DB,BR,BR,BR,DB,BR,BR,BR,BR,BR },
            { DB,BR,BR,BR,BR,BR,DB,BR,BR,BR,DB,BR,BR,BR,BR,BR },
        };
        return MakeSprite(pixels, "Brick");
    }

    public static Sprite CreatePipeBody()
    {
        // 16x16 パイプ本体
        Color[,] pixels = new Color[16, 16];
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                if (x <= 1 || x >= 14)
                    pixels[y, x] = DG;
                else if (x <= 3 || x >= 12)
                    pixels[y, x] = G;
                else if (x == 5)
                    pixels[y, x] = new Color(0.6f, 1f, 0.6f); // ハイライト
                else
                    pixels[y, x] = G;
            }
        }
        return MakeSprite(pixels, "PipeBody");
    }

    public static Sprite CreatePipeTop()
    {
        // 16x16 パイプ上部
        Color[,] pixels = new Color[16, 16];
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                if (x == 0 || x == 15)
                    pixels[y, x] = DG;
                else if (y <= 1 || y >= 14)
                    pixels[y, x] = DG;
                else if (x == 4)
                    pixels[y, x] = new Color(0.6f, 1f, 0.6f);
                else
                    pixels[y, x] = G;
            }
        }
        return MakeSprite(pixels, "PipeTop");
    }

    public static Sprite CreateGround()
    {
        // 16x16 地面タイル
        Color G1 = new Color(0.55f, 0.35f, 0.17f);
        Color G2 = new Color(0.45f, 0.28f, 0.12f);
        Color GT = new Color(0.3f, 0.7f, 0.2f); // 草の上面

        Color[,] pixels = new Color[16, 16];
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                if (y >= 14)
                    pixels[y, x] = GT;
                else if (y >= 12)
                    pixels[y, x] = new Color(0.4f, 0.6f, 0.15f);
                else
                    pixels[y, x] = ((x + y) % 4 == 0) ? G2 : G1;
            }
        }
        return MakeSprite(pixels, "Ground");
    }

    public static Sprite CreateMushroom()
    {
        // 16x16 スーパーキノコ風
        Color[,] pixels = {
            { T, T, T, T, T, R, R, R, R, R, R, T, T, T, T, T },
            { T, T, T, T, R, R, R, R, R, R, R, R, T, T, T, T },
            { T, T, T, R, R, W, W, R, R, W, W, R, R, T, T, T },
            { T, T, R, R, W, W, W, R, R, W, W, W, R, R, T, T },
            { T, R, R, R, W, W, W, R, R, W, W, W, R, R, R, T },
            { T, R, R, R, R, W, R, R, R, R, W, R, R, R, R, T },
            { R, R, R, R, R, R, R, R, R, R, R, R, R, R, R, R },
            { R, R, R, R, R, R, R, R, R, R, R, R, R, R, R, R },
            { T, T, T, T, S, S, S, S, S, S, S, S, T, T, T, T },
            { T, T, T, S, S, S, S, S, S, S, S, S, S, T, T, T },
            { T, T, S, S, BK,BK,S, S, S, S, BK,BK,S, S, T, T },
            { T, T, S, BK,BK,BK,BK,S, S, BK,BK,BK,BK,S, T, T },
            { T, T, S, BK,BK,BK,BK,S, S, BK,BK,BK,BK,S, T, T },
            { T, T, S, S, BK,BK,S, S, S, S, BK,BK,S, S, T, T },
            { T, T, T, S, S, S, S, S, S, S, S, S, S, T, T, T },
            { T, T, T, T, S, S, S, S, S, S, S, S, T, T, T, T },
        };
        return MakeSprite(pixels, "Mushroom");
    }

    public static Sprite CreateFlagPole()
    {
        // 16x32 ポール（縦長）
        Color[,] pixels = new Color[32, 16];
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                pixels[y, x] = T;
            }
        }
        // ポールの球（てっぺん）
        pixels[0, 7] = Y; pixels[0, 8] = Y;
        pixels[1, 6] = Y; pixels[1, 7] = Y; pixels[1, 8] = Y; pixels[1, 9] = Y;
        pixels[2, 6] = Y; pixels[2, 7] = Y; pixels[2, 8] = Y; pixels[2, 9] = Y;
        pixels[3, 7] = Y; pixels[3, 8] = Y;
        // ポール本体
        for (int y = 4; y < 31; y++)
        {
            pixels[y, 7] = GR;
            pixels[y, 8] = W;
        }
        // ポールの土台
        pixels[31, 6] = GR; pixels[31, 7] = GR; pixels[31, 8] = GR; pixels[31, 9] = GR;
        return MakeSprite(pixels, "FlagPole");
    }

    public static Sprite CreateFlagBanner()
    {
        // 16x16 三角旗
        Color LG = new Color(0.1f, 0.8f, 0.1f);
        Color DGR = new Color(0.05f, 0.6f, 0.05f);
        Color[,] pixels = {
            { T, T, T, T, T, T, T, T, T, T, T, T, T, T, T, T },
            { T, LG,LG,LG,LG,LG,LG,LG,LG,LG,LG,LG,LG,LG, T, T },
            { T, LG,LG,LG,LG,LG,LG,LG,LG,LG,LG,LG,LG, T, T, T },
            { T, DGR,LG,LG,LG,LG,LG,LG,LG,LG,LG,LG, T, T, T, T },
            { T, DGR,DGR,LG,LG,LG,LG,LG,LG,LG,LG, T, T, T, T, T },
            { T, DGR,DGR,DGR,LG,LG,LG,LG,LG,LG, T, T, T, T, T, T },
            { T, DGR,DGR,DGR,DGR,LG,LG,LG,LG, T, T, T, T, T, T, T },
            { T, DGR,DGR,DGR,DGR,DGR,LG,LG, T, T, T, T, T, T, T, T },
            { T, DGR,DGR,DGR,DGR,DGR,DGR, T, T, T, T, T, T, T, T, T },
            { T, DGR,DGR,DGR,DGR,DGR, T, T, T, T, T, T, T, T, T, T },
            { T, DGR,DGR,DGR,DGR, T, T, T, T, T, T, T, T, T, T, T },
            { T, DGR,DGR,DGR, T, T, T, T, T, T, T, T, T, T, T, T },
            { T, DGR,DGR, T, T, T, T, T, T, T, T, T, T, T, T, T },
            { T, DGR, T, T, T, T, T, T, T, T, T, T, T, T, T, T },
            { T, T, T, T, T, T, T, T, T, T, T, T, T, T, T, T },
            { T, T, T, T, T, T, T, T, T, T, T, T, T, T, T, T },
        };
        return MakeSprite(pixels, "FlagBanner");
    }

    public static Sprite CreateCastle()
    {
        // 32x32 お城
        Color ST = new Color(0.6f, 0.6f, 0.65f);  // 石壁
        Color SD = new Color(0.4f, 0.4f, 0.45f);  // 石壁暗
        Color RF = new Color(0.8f, 0.15f, 0.1f);   // 赤屋根
        Color DR = new Color(0.35f, 0.2f, 0.1f);   // ドア
        Color[,] pixels = new Color[32, 32];
        for (int y = 0; y < 32; y++)
            for (int x = 0; x < 32; x++)
                pixels[y, x] = T;

        // 左の塔
        for (int y = 4; y < 30; y++) for (int x = 2; x < 8; x++) pixels[y, x] = ST;
        for (int y = 2; y < 4; y++) for (int x = 1; x < 9; x++) pixels[y, x] = RF;
        pixels[1, 3] = RF; pixels[1, 4] = RF; pixels[1, 5] = RF; pixels[1, 6] = RF;
        pixels[0, 4] = RF; pixels[0, 5] = RF;
        // 右の塔
        for (int y = 4; y < 30; y++) for (int x = 24; x < 30; x++) pixels[y, x] = ST;
        for (int y = 2; y < 4; y++) for (int x = 23; x < 31; x++) pixels[y, x] = RF;
        pixels[1, 25] = RF; pixels[1, 26] = RF; pixels[1, 27] = RF; pixels[1, 28] = RF;
        pixels[0, 26] = RF; pixels[0, 27] = RF;
        // 本体
        for (int y = 8; y < 30; y++) for (int x = 8; x < 24; x++) pixels[y, x] = ST;
        // 屋根
        for (int y = 6; y < 8; y++) for (int x = 7; x < 25; x++) pixels[y, x] = RF;
        pixels[5, 9] = RF; pixels[5, 10] = RF; pixels[5, 21] = RF; pixels[5, 22] = RF;
        for (int x = 11; x < 21; x++) pixels[5, x] = RF;
        for (int x = 13; x < 19; x++) pixels[4, x] = RF;
        for (int x = 14; x < 18; x++) pixels[3, x] = RF;
        pixels[2, 15] = RF; pixels[2, 16] = RF;
        // 窓（塔）
        for (int y = 8; y < 12; y++) { pixels[y, 4] = SD; pixels[y, 5] = SD; pixels[y, 26] = SD; pixels[y, 27] = SD; }
        // 窓（本体）
        for (int y = 10; y < 14; y++) { pixels[y, 11] = SD; pixels[y, 12] = SD; pixels[y, 19] = SD; pixels[y, 20] = SD; }
        // ドア
        for (int y = 22; y < 30; y++) for (int x = 13; x < 19; x++) pixels[y, x] = DR;
        for (int x = 14; x < 18; x++) pixels[21, x] = DR;
        pixels[20, 15] = DR; pixels[20, 16] = DR;
        // 地面ライン
        for (int x = 0; x < 32; x++) { pixels[30, x] = SD; pixels[31, x] = SD; }

        return MakeSprite(pixels, "Castle");
    }

    public static Sprite CreatePrincess()
    {
        // 16x16 ピーチ姫風
        Color PK = new Color(1f, 0.7f, 0.8f);     // ピンク
        Color DP = new Color(0.9f, 0.4f, 0.6f);    // 濃ピンク
        Color BL = new Color(0.95f, 0.85f, 0.5f);  // 金髪
        Color[,] pixels = {
            { T, T, T, T, T, T, Y, Y, T, T, T, T, T, T, T, T },
            { T, T, T, T, T, Y, Y, Y, Y, T, T, T, T, T, T, T },
            { T, T, T, T, BL,BL,BL,BL,BL,BL, T, T, T, T, T, T },
            { T, T, T, BL,BL,BL,BL,BL,BL,BL,BL, T, T, T, T, T },
            { T, T, T, BL,S, S, S, S, S, S, BL, T, T, T, T, T },
            { T, T, BL,S, BK,S, S, S, BK,S, BL,BL, T, T, T, T },
            { T, T, BL,S, S, S, R, S, S, S, BL,BL, T, T, T, T },
            { T, T, T, S, S, S, S, S, S, S, S, T, T, T, T, T },
            { T, T, T, T, PK,PK,PK,PK,PK,PK, T, T, T, T, T, T },
            { T, T, T, PK,PK,PK,PK,PK,PK,PK,PK, T, T, T, T, T },
            { T, T, PK,PK,PK,DP,PK,PK,DP,PK,PK,PK, T, T, T, T },
            { T, T, PK,PK,PK,DP,PK,PK,DP,PK,PK,PK, T, T, T, T },
            { T, T, T, PK,PK,PK,PK,PK,PK,PK,PK, T, T, T, T, T },
            { T, T, T, PK,PK,PK,PK,PK,PK,PK,PK, T, T, T, T, T },
            { T, T, T, T, S, S, T, T, S, S, T, T, T, T, T, T },
            { T, T, T, T, PK,PK, T, T, PK,PK, T, T, T, T, T, T },
        };
        return MakeSprite(pixels, "Princess");
    }

    public static Sprite CreateFirework()
    {
        // 16x16 花火
        Color O = new Color(1f, 0.5f, 0f);
        Color[,] pixels = new Color[16, 16];
        for (int y = 0; y < 16; y++)
            for (int x = 0; x < 16; x++)
                pixels[y, x] = T;
        // 放射状の光
        int cx = 8, cy = 8;
        // 中心
        pixels[cy, cx] = Y; pixels[cy, cx-1] = Y; pixels[cy-1, cx] = Y; pixels[cy+1, cx] = Y; pixels[cy, cx+1] = Y;
        // 放射線
        pixels[cy-3, cx] = R; pixels[cy+3, cx] = R; pixels[cy, cx-3] = R; pixels[cy, cx+3] = R;
        pixels[cy-2, cx-2] = O; pixels[cy-2, cx+2] = O; pixels[cy+2, cx-2] = O; pixels[cy+2, cx+2] = O;
        pixels[cy-4, cx-1] = Y; pixels[cy-4, cx+1] = Y; pixels[cy+4, cx-1] = Y; pixels[cy+4, cx+1] = Y;
        pixels[cy-1, cx-4] = Y; pixels[cy+1, cx-4] = Y; pixels[cy-1, cx+4] = Y; pixels[cy+1, cx+4] = Y;
        pixels[cy-3, cx-3] = R; pixels[cy-3, cx+3] = R; pixels[cy+3, cx-3] = R; pixels[cy+3, cx+3] = R;
        // 火花
        pixels[cy-5, cx] = O; pixels[cy+5, cx] = O; pixels[cy, cx-5] = O; pixels[cy, cx+5] = O;
        pixels[cy-6, cx] = R; pixels[cy+6, cx] = R; pixels[cy, cx-6] = R; pixels[cy, cx+6] = R;
        return MakeSprite(pixels, "Firework");
    }

    // PNG保存だけ行う（インポートはまだしない）
    static void SaveSpritePNG(Color[,] pixels, string name)
    {
        int h = pixels.GetLength(0);
        int w = pixels.GetLength(1);
        var tex = new Texture2D(w, h);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                tex.SetPixel(x, h - 1 - y, pixels[y, x]);
            }
        }
        tex.Apply();

        if (!Directory.Exists(spriteFolder))
            Directory.CreateDirectory(spriteFolder);

        string path = $"{spriteFolder}/{name}.png";
        File.WriteAllBytes(path, tex.EncodeToPNG());
    }

    // 全スプライトPNGを一括生成
    public static void GenerateAllPNGs()
    {
        CreatePlayer(); CreatePlayerWalk1(); CreatePlayerWalk2();
        CreatePlayerJump(); CreatePlayerDeath();
        CreateEnemy(); CreateCoin(); CreateQuestionBlock();
        CreateBrick(); CreatePipeBody(); CreatePipeTop();
        CreateGround(); CreateMushroom();
        CreateFlagPole(); CreateFlagBanner();
        CreateCastle(); CreatePrincess(); CreateFirework();

        // 一括インポート
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

        // 全PNGのインポート設定を適用
        string[] pngs = Directory.GetFiles(spriteFolder, "*.png");
        foreach (string png in pngs)
        {
            string assetPath = png.Replace("\\", "/");
            var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spritePixelsPerUnit = 16;
                importer.filterMode = FilterMode.Point;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.wrapMode = TextureWrapMode.Repeat;
                importer.SaveAndReimport();
            }
        }
    }

    // アセットからスプライトをロード
    public static Sprite LoadSprite(string name)
    {
        return AssetDatabase.LoadAssetAtPath<Sprite>($"{spriteFolder}/{name}.png");
    }

    static Sprite MakeSprite(Color[,] pixels, string name)
    {
        SaveSpritePNG(pixels, name);
        return null; // GenerateAllPNGs → LoadSprite で後からロード
    }
}
