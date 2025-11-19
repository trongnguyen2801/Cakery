using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class HandleSpriteMask : MonoBehaviour
{
    [SerializeField] private LevelStateCtrl _lvCtrl;
    private Color32[] maskColor;
    private Color32[] oriMaskColor;
    private Texture2D textureMask;
    private float sumOfPixel, sumOfOriColor, sumOfColor, sumOfOriTran, sumOfUpdateColor;
    private Vector2 lastPosMouse, worldPosMouse;
    private int wMask, hMask;
    private int skip = 30;
    private Vector2Int start, end, lastPosMask, PMask;
    private int erSize = 56;
    public bool drawing;
    public bool isUpdateTexture = true;
    private RaycastHit2D[] hits;
    private BoxCollider2D col;
    private bool _isSetSprite;
    private int lastFactorTool;
    public float percentDelete;
    public SpriteMask spriteMask;
    public bool isTapeCleanMode;

    void LateUpdate()
    {
        if (GameManager.GameState != GameState.Playing) return;
        if (!_isSetSprite) return;
        if (!_lvCtrl.isUseSpriteMaskInStep) return;
        //TapCleanMode
        if (isTapeCleanMode)
        {
            if (_lvCtrl.curToolOb != _lvCtrl.curStepToolOb) return;
            if (Input.GetMouseButtonUp(0))
            {
                CleanTool tool = _lvCtrl.curStepToolOb as CleanTool;

                if (tool == null) return; 
                Vector2 offSetTool = new Vector2(tool.offsetSpawn.x * tool.factorX, tool.offsetSpawn.y);
                worldPosMouse = _lvCtrl.curStepToolOb.transform.position;
                worldPosMouse += offSetTool;
                hits = Physics2D.RaycastAll(worldPosMouse, Vector2.zero);
                if (!_lvCtrl.canCheckPercent) return;
                bool containsCollider = hits.Any(hit => hit.collider == col);
                lastPosMouse = worldPosMouse;
                UpdateTextureMask(worldPosMouse, tool.erSize);
                drawing = true;
            }
            else
            {
                drawing = false;
            }
            return;
        }

        // PressCleanMode
        if (!_lvCtrl.isUsingCorrectTool)
        {
            drawing = false;
            return;
        }
        if (Input.GetMouseButton(0))
        {
            CleanTool tool = _lvCtrl.curStepToolOb as CleanTool;
            if (tool == null) return;
            Vector2 offSetTool = new Vector2(tool.offsetSpawn.x * tool.factorX, tool.offsetSpawn.y);
            worldPosMouse = _lvCtrl.curStepToolOb.transform.position;
            worldPosMouse += offSetTool;
            hits = Physics2D.RaycastAll(worldPosMouse, Vector2.zero);
            if (!_lvCtrl.canCheckPercent) return;
            bool containsCollider = hits.Any(hit => hit.collider == col);
            if (containsCollider && Vector2.Distance(lastPosMouse, worldPosMouse) > 0.01f)
            {
                lastPosMouse = worldPosMouse;
                UpdateTextureMask(worldPosMouse,tool.erSize);
                drawing = true;
            }
        }
        else
        {
            drawing = false;
        }
    }
    public Color32 GetColor(int index)
    {
        return maskColor[index];
    }

    private void SetAlpha0Color(int index)
    {
        maskColor[index].a = 0;
    }

    public void Init(LevelStateCtrl baseCustomLv, Sprite startSprite)
    {
        _lvCtrl = baseCustomLv;
        col = GetComponent<BoxCollider2D>();
        ResetSprite(startSprite);
    }

    public void Init(LevelStateCtrl levelCtrl)
    {
        this._lvCtrl = levelCtrl;
        col = this.GetComponent<BoxCollider2D>();
    }

    public void ResetSprite(Sprite sprite)
    {
        maskColor = null;
        oriMaskColor = null;
        if (sprite == null)
        {
            Debug.Log(" Mask not found  Sprite have a sprite!");
            return;
        }
        Debug.Log("ReSetSpriteMask " + sprite.name);
        _isSetSprite = false;
        // Sprite sprite = spriteMask.sprite;
        Texture2D texture = sprite.texture;
        textureMask = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false);
        // Debug.Log("1212= "+ maskColor?.Length);
        maskColor = texture.GetPixels32();
        textureMask.SetPixels32(maskColor);
        textureMask.Apply();
        oriMaskColor = (Color32[])maskColor.Clone();
        Debug.Log("Reset Mask Sprite with w= " + textureMask.width + "h " + textureMask.height);
        Rect spriteRect = new Rect(0, 0, textureMask.width, textureMask.height);
        Sprite newSprite = Sprite.Create(textureMask, spriteRect, new Vector2(0.5f, 0.5f));
        // Gán sprite mới cho Sprite Mask
        spriteMask.sprite = newSprite;
        wMask = textureMask.width;
        hMask = textureMask.height;
        col.size = new Vector2(wMask / 90f, hMask / 90f);
        CalInit(skip);
        ResetPercentDelete();
        _isSetSprite = true;
    }

    public float CalPercentWinLargeMask(float scaleMask)
    {
        float wSr = Screen.width, hSr = Screen.height;
        float percentNeededToWin = ((wSr * hSr) / skip - sumOfOriTran * scaleMask * scaleMask) / ((wMask * hMask * scaleMask * scaleMask / skip) - sumOfOriTran * scaleMask * scaleMask) * 100f;
        Debug.Log("percentLargeMask= " + percentNeededToWin + " scaleMask= " + scaleMask + " wSr= " + wSr + " hSr= " + hSr + " wM= " + wMask + " hM= " + hMask);
        return percentNeededToWin;
    }

    private void UpdateTextureMask(Vector2 worldPosMouse, int erSize)
    {
        // Debug.Log("222updateTexture");
        Vector2 spriteSize = spriteMask.sprite.bounds.size;
        Vector2 worldPosMouseOffset = worldPosMouse;
        Vector2 localMouse = (Vector2)spriteMask.transform.InverseTransformPoint(worldPosMouseOffset) + new Vector2(spriteSize.x / 2, spriteSize.y / 2);//chuyen he truc local ve duoi cung goc trai
        //tinh toan toa do chuot trong local chuyen sang he toa do pixel cua sprite rend
        localMouse.x *= wMask / spriteSize.x;
        localMouse.y *= hMask / spriteSize.y;
        PMask = new Vector2Int((int)localMouse.x, (int)localMouse.y);
        Vector2Int startMask = new Vector2Int();
        Vector2Int endMask = new Vector2Int();
        if (!drawing) lastPosMask = PMask;
        startMask.x = Mathf.Clamp(Mathf.Min(PMask.x, lastPosMask.x) - erSize, 0, wMask);
        startMask.y = Mathf.Clamp(Mathf.Min(PMask.y, lastPosMask.y) - erSize, 0, hMask);
        endMask.x = Mathf.Clamp(Mathf.Max(PMask.x, lastPosMask.x) + erSize, 0, wMask);
        endMask.y = Mathf.Clamp(Mathf.Max(PMask.y, lastPosMask.y) + erSize, 0, hMask);
        Vector2 dir = PMask - lastPosMask;
        float sqrDir = dir.sqrMagnitude;
        for (int x = startMask.x; x < endMask.x; x++)
        {
            for (int y = startMask.y; y < endMask.y; y++)
            {
                UpdateColor(x, y, drawing, dir, sqrDir, lastPosMask, PMask, erSize);
            }
        }
        lastPosMask = PMask;
        if (!isUpdateTexture) return;
        UpdateTextureMask();
    }

    public void SetUpdateTexture(bool isUpdate)
    {
        isUpdateTexture = isUpdate;
    }


    private void UpdateColor(int x, int y, bool drawing, Vector2 dir, float sqrDir, Vector2Int lastPosMask, Vector2Int PMask, int erSize)
    {
        int index = x + y * wMask;
        if (maskColor == null) return;
        if (maskColor[index].a < 10f) return;
        Vector2 pixel = new Vector2(x, y);
        Vector2 linePos = PMask;
        if (drawing)
        {
            float d = Vector2.Dot(pixel - lastPosMask, dir) / sqrDir;
            d = Mathf.Clamp01(d);
            linePos = Vector2.Lerp(lastPosMask, PMask, d);
        }
        if ((pixel - linePos).sqrMagnitude <= erSize * erSize)
        {
            int alpha = maskColor[index].a;
            if (alpha > 10)
            {
                // maskColor[index].a = 0;
                SetAlpha0Color(index);
                sumOfUpdateColor++;
                percentDelete = sumOfUpdateColor / sumOfOriColor * 100f;
                // textureMask.SetPixel(x, y, maskColor[index]);
            }
        }
    }
    private void UpdateTextureMask()
    {
        textureMask.SetPixels32(maskColor);
        textureMask.Apply();
    }

    public void RefillTextureMask()
    {
        if (oriMaskColor == null) return;
        if (textureMask == null || oriMaskColor?.Length == 0) return;
        int expectedSize = textureMask.width * textureMask.height;
        if (oriMaskColor.Length != expectedSize)
        {
            Debug.LogError("failSize RefillSpriteMask");
            return;
        }
        try
        {
            textureMask.SetPixels32(oriMaskColor);
            textureMask.Apply();
            maskColor = (Color32[])oriMaskColor.Clone();
            ResetPercentDelete();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }

    }

    public void ResetPercentDelete()
    {
        sumOfUpdateColor = 0;
        percentDelete = 0;
    }

    private void CalInit(int skip)
    {
        sumOfPixel = wMask * hMask * 1f / skip;
        sumOfOriColor = 0;
        for (int i = 0; i < oriMaskColor.Length; i += skip)
        {
            if (oriMaskColor[i].a > 10)
            {
                sumOfOriColor++;
            }
        }
        sumOfOriTran = sumOfPixel - sumOfOriColor;
        sumOfOriColor *= 30;
        Debug.Log("sumOfPixel= " + sumOfPixel + " sumOfOriColor= " + sumOfOriColor + " sumOfOriTran= " + sumOfOriTran);
    }

    private float PercentDelete(int skip)
    {
        sumOfColor = 0;
        for (int i = 0; i < maskColor.Length; i += skip)
        {
            if (maskColor[i].a > 10)
            {
                sumOfColor++;
            }
        }
        float percent = (sumOfOriColor - sumOfColor) / sumOfOriColor * 100;
        Debug.Log("percent=== " + percent);
        return percent;
    }
    public void ResetSpriteNotCal(Sprite sprite)
    {
        if (sprite == null)
        {
            Debug.Log(" Mask not found Sprite have a sprite!");
            return;
        }
        Debug.Log("ReSetSpriteMask " + sprite.name);
        _isSetSprite = false;
        // Sprite sprite = spriteMask.sprite;
        Texture2D texture = sprite.texture;
        textureMask = new Texture2D(texture.width, texture.height, TextureFormat.RGBA32, false);
        textureMask.SetPixels(texture.GetPixels());
        textureMask.Apply();
        maskColor = textureMask.GetPixels32();
        oriMaskColor = (Color32[])maskColor.Clone();
        Debug.Log("Reset Mask Sprite with w= " + textureMask.width + "h " + textureMask.height);
        Rect spriteRect = new Rect(0, 0, textureMask.width, textureMask.height);
        Sprite newSprite = Sprite.Create(textureMask, spriteRect, new Vector2(0.5f, 0.5f));
        // Gán sprite mới cho Sprite Mask
        spriteMask.sprite = newSprite;
        wMask = textureMask.width;
        hMask = textureMask.height;
        col.size = new Vector2(wMask / 100, hMask / 100);
        _isSetSprite = true;
    }
}
