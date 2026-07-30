// Decompiled with JetBrains decompiler
// Type: MyInk.ComicPosHandle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace MyInk;

public static class ComicPosHandle
{
  private static Vector3 bgDefaultPos1;
  private static Vector3 bgDefaultPos2;
  private static Vector3 bgRootDefaultPos1;
  private static Vector3 bgRootDefaultPos2;
  private static Vector3 modelLeftDefaultPos;
  private static Vector3 modelMiddleDefaultPos;
  private static Vector3 modelRightDefaultPos;
  private static Vector3 modelLeft2DefaultPos;
  private static Vector3 modelMiddle2DefaultPos;
  private static Vector3 modelRight2DefaultPos;
  private static Vector3 modelLeftDefaultRootPos;
  private static Vector3 modelMiddleDefaultRootPos;
  private static Vector3 modelRightDefaultRootPos;
  private static Vector3 modelLeft2DefaultRootPos;
  private static Vector3 modelMiddle2DefaultRootPos;
  private static Vector3 modelRight2DefaultRootPos;
  private static CutComic _cutComic;

  public static void Init(CutComic cutComic)
  {
    ComicPosHandle._cutComic = cutComic;
    ComicPosHandle.bgDefaultPos1 = cutComic.bGSpriteRenderer1.transform.localPosition;
    ComicPosHandle.bgDefaultPos2 = cutComic.bGSpriteRenderer2.transform.localPosition;
    ComicPosHandle.bgRootDefaultPos1 = cutComic.m_BG1Root.transform.localPosition;
    ComicPosHandle.bgRootDefaultPos2 = cutComic.m_BG2Root.transform.localPosition;
    ComicPosHandle.modelLeftDefaultPos = cutComic.modelLeftSpriteRenderer.transform.localPosition;
    ComicPosHandle.modelMiddleDefaultPos = cutComic.modelMiddleSpriteRenderer.transform.localPosition;
    ComicPosHandle.modelRightDefaultPos = cutComic.modelRightSpriteRenderer.transform.localPosition;
    ComicPosHandle.modelLeft2DefaultPos = cutComic.modelLeft2SpriteRenderer.transform.localPosition;
    ComicPosHandle.modelMiddle2DefaultPos = cutComic.modelMiddle2SpriteRenderer.transform.localPosition;
    ComicPosHandle.modelRight2DefaultPos = cutComic.modelRight2SpriteRenderer.transform.localPosition;
    ComicPosHandle.modelLeftDefaultRootPos = cutComic.m_modelLeftSpriteRendererRoot.transform.localPosition;
    ComicPosHandle.modelMiddleDefaultRootPos = cutComic.m_modelMiddleSpriteRendererRoot.transform.localPosition;
    ComicPosHandle.modelRightDefaultRootPos = cutComic.m_modelRightSpriteRendererRoot.transform.localPosition;
    ComicPosHandle.modelLeft2DefaultRootPos = cutComic.m_modelLeft2SpriteRendererRoot.transform.localPosition;
    ComicPosHandle.modelMiddle2DefaultRootPos = cutComic.m_modelMiddle2SpriteRendererRoot.transform.localPosition;
    ComicPosHandle.modelRight2DefaultRootPos = cutComic.m_modelRight2SpriteRendererRoot.transform.localPosition;
  }

  public static void Reset()
  {
    ComicPosHandle._cutComic.bGSpriteRenderer1.transform.localPosition = ComicPosHandle.bgDefaultPos1;
    ComicPosHandle._cutComic.bGSpriteRenderer2.transform.localPosition = ComicPosHandle.bgDefaultPos2;
    ComicPosHandle._cutComic.m_BG1Root.transform.localPosition = ComicPosHandle.bgRootDefaultPos1;
    ComicPosHandle._cutComic.m_BG2Root.transform.localPosition = ComicPosHandle.bgRootDefaultPos2;
    ComicPosHandle._cutComic.modelLeftSpriteRenderer.transform.localPosition = ComicPosHandle.modelLeftDefaultPos;
    ComicPosHandle._cutComic.modelMiddleSpriteRenderer.transform.localPosition = ComicPosHandle.modelMiddleDefaultPos;
    ComicPosHandle._cutComic.modelRightSpriteRenderer.transform.localPosition = ComicPosHandle.modelRightDefaultPos;
    ComicPosHandle._cutComic.modelLeft2SpriteRenderer.transform.localPosition = ComicPosHandle.modelLeft2DefaultPos;
    ComicPosHandle._cutComic.modelMiddle2SpriteRenderer.transform.localPosition = ComicPosHandle.modelMiddle2DefaultPos;
    ComicPosHandle._cutComic.modelRight2SpriteRenderer.transform.localPosition = ComicPosHandle.modelRight2DefaultPos;
    ComicPosHandle._cutComic.m_modelLeftSpriteRendererRoot.transform.localPosition = ComicPosHandle.modelLeftDefaultRootPos;
    ComicPosHandle._cutComic.m_modelMiddleSpriteRendererRoot.transform.localPosition = ComicPosHandle.modelMiddleDefaultRootPos;
    ComicPosHandle._cutComic.m_modelRightSpriteRendererRoot.transform.localPosition = ComicPosHandle.modelRightDefaultRootPos;
    ComicPosHandle._cutComic.m_modelLeft2SpriteRendererRoot.transform.localPosition = ComicPosHandle.modelLeft2DefaultRootPos;
    ComicPosHandle._cutComic.m_modelMiddle2SpriteRendererRoot.transform.localPosition = ComicPosHandle.modelMiddle2DefaultRootPos;
    ComicPosHandle._cutComic.m_modelRight2SpriteRendererRoot.transform.localPosition = ComicPosHandle.modelRight2DefaultRootPos;
    ComicPosHandle._cutComic.ResetBGVector4(ComicPosHandle._cutComic.bGSpriteRenderer1);
    ComicPosHandle._cutComic.ResetBGVector4(ComicPosHandle._cutComic.bGSpriteRenderer2);
  }
}
