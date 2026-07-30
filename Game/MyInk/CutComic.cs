// Decompiled with JetBrains decompiler
// Type: MyInk.CutComic
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Ink.Runtime;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPSData;
using UnityEngine;



#nullable disable
namespace MyInk;

public class CutComic : MonoBehaviour
{
  [Header("背景")]
  [SerializeField]
  private Transform bGInTweenRoot;
  [SerializeField]
  private Transform bGOutTweenRoot;
  private DOTweenAnimation[][] BGInTweenAnimations;
  private DOTweenAnimation[][] BGOutTweenAnimations;
  public SpriteRenderer bGSpriteRenderer1;
  public SpriteRenderer bGSpriteRenderer2;
  public Transform m_BG1Root;
  public Transform m_BG2Root;
  [Header("模型")]
  [SerializeField]
  private Transform modelLeftInTweenRoot;
  [SerializeField]
  private Transform modelLeftOutTweenRoot;
  private DOTweenAnimation[][] ModelLeftInTweenAnimations;
  private DOTweenAnimation[][] ModelLeftOutTweenAnimations;
  [SerializeField]
  private Transform modelMiddleInTweenRoot;
  [SerializeField]
  private Transform modelMiddleOutTweenRoot;
  private DOTweenAnimation[][] ModelMiddleInTweenAnimations;
  private DOTweenAnimation[][] ModelMiddleOutTweenAnimations;
  [SerializeField]
  private Transform modelRightInTweenRoot;
  [SerializeField]
  private Transform modelRightOutTweenRoot;
  private DOTweenAnimation[][] ModelRightInTweenAnimations;
  private DOTweenAnimation[][] ModelRightOutTweenAnimations;
  [SerializeField]
  private Transform modelLeft2InTweenRoot;
  [SerializeField]
  private Transform modelLeft2OutTweenRoot;
  private DOTweenAnimation[][] ModelLeft2InTweenAnimations;
  private DOTweenAnimation[][] ModelLeft2OutTweenAnimations;
  [SerializeField]
  private Transform modelMiddle2InTweenRoot;
  [SerializeField]
  private Transform modelMiddle2OutTweenRoot;
  private DOTweenAnimation[][] ModelMiddle2InTweenAnimations;
  private DOTweenAnimation[][] ModelMiddle2OutTweenAnimations;
  [SerializeField]
  private Transform modelRight2InTweenRoot;
  [SerializeField]
  private Transform modelRight2OutTweenRoot;
  private DOTweenAnimation[][] ModelRight2InTweenAnimations;
  private DOTweenAnimation[][] ModelRight2OutTweenAnimations;
  public SpriteRenderer modelLeftSpriteRenderer;
  public SpriteRenderer modelMiddleSpriteRenderer;
  public SpriteRenderer modelRightSpriteRenderer;
  public SpriteRenderer modelLeft2SpriteRenderer;
  public SpriteRenderer modelMiddle2SpriteRenderer;
  public SpriteRenderer modelRight2SpriteRenderer;
  public Transform m_modelLeftSpriteRendererRoot;
  public Transform m_modelMiddleSpriteRendererRoot;
  public Transform m_modelRightSpriteRendererRoot;
  public Transform m_modelLeft2SpriteRendererRoot;
  public Transform m_modelMiddle2SpriteRendererRoot;
  public Transform m_modelRight2SpriteRendererRoot;
  [Header("Other")]
  [SerializeField]
  private Transform m_BGRoot;
  [SerializeField]
  private Transform m_ModelRoot;
  [Header("Data")]
  public float autoAniSpeed = 2f;
  public float screenShotDelay = 2f;
  private bool firstBGIn;
  private static readonly int Main = Shader.PropertyToID("_Main");
  private static readonly int BackGround = Shader.PropertyToID("_BackGround");
  private Dictionary<string, SpriteRenderer> _posSpriteRenderers;
  private List<Sprite> _spriteList;
  private readonly Dictionary<InkDefine.Direction, string> DirOffsetMap = new Dictionary<InkDefine.Direction, string>()
  {
    {
      InkDefine.Direction.Left,
      "Left"
    },
    {
      InkDefine.Direction.Right,
      "Right"
    }
  };
  private Tween BGV4Tween;
  private Tween BGRotateTween;

  private void Awake()
  {
    this.FindComponent();
    this._posSpriteRenderers = new Dictionary<string, SpriteRenderer>()
    {
      {
        "3DPosFrameLeft",
        this.modelLeftSpriteRenderer
      },
      {
        "3DPosFrameMiddle",
        this.modelMiddleSpriteRenderer
      },
      {
        "3DPosFrameRight",
        this.modelRightSpriteRenderer
      },
      {
        "3DPosFrameLeft2",
        this.modelLeft2SpriteRenderer
      },
      {
        "3DPosFrameMiddle2",
        this.modelMiddle2SpriteRenderer
      },
      {
        "3DPosFrameRight2",
        this.modelRight2SpriteRenderer
      }
    };
    ComicPosHandle.Init(this);
  }

  private void OnEnable()
  {
    this.RegisterEvent();
    this._spriteList = new List<Sprite>();
    this.firstBGIn = false;
    ComicPosHandle.Reset();
    foreach (KeyValuePair<string, SpriteRenderer> posSpriteRenderer in this._posSpriteRenderers)
    {
      posSpriteRenderer.Value.transform.Find("Remote").gameObject.CustomActive(false);
      posSpriteRenderer.Value.transform.Find("Normal").gameObject.CustomActive(true);
      posSpriteRenderer.Value.material.DisableKeyword("_HOLO_ON");
    }
    this.StartModelNextMovement();
  }

  private void OnDisable()
  {
    this.UnRegisterEvent();
    this.KillAllTween();
    this.UnloadSprite();
  }

  private void UnloadSprite()
  {
    if (this._spriteList != null)
    {
      foreach (Sprite sprite in this._spriteList)
      {
        if (!((UnityEngine.Object) sprite == (UnityEngine.Object) null))
          GameEntry.Resource.UnloadAsset((object) sprite);
      }
    }
    this._spriteList = (List<Sprite>) null;
  }

  private void RegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.RegisterEvent<string, string>("COMIC_SetModelOffset", new Action<string, string>(this.SetModelOffset));
    Opsive.Shared.Events.EventHandler.RegisterEvent<string>("COMIC_SetBGOffset", new Action<string>(this.SetBGOffset));
    Opsive.Shared.Events.EventHandler.RegisterEvent<string, bool>("COMIC_Remote", new Action<string, bool>(this.SetRemote));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_PlayLeftInAnimation", new Action<int>(this.PlayLeftInAnimation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_PlayLeftOutAnimation", new Action<int>(this.PlayLeftOutAnimation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_PlayMiddleInAnimation", new Action<int>(this.PlayMiddleInAnimation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_PlayMiddleOutAnimation", new Action<int>(this.PlayMiddleOutAnimation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_PlayRightInAnimation", new Action<int>(this.PlayRightInAnimation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_PlayRightOutAnimation", new Action<int>(this.PlayRightOutAnimation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_PlayLeft2InAnimation", new Action<int>(this.PlayLeft2InAnimation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_PlayLeft2OutAnimation", new Action<int>(this.PlayLeft2OutAnimation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_PlayMiddle2InAnimation", new Action<int>(this.PlayMiddle2InAnimation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_PlayMiddle2OutAnimation", new Action<int>(this.PlayMiddle2OutAnimation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_PlayRight2InAnimation", new Action<int>(this.PlayRight2InAnimation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_PlayRight2OutAnimation", new Action<int>(this.PlayRight2OutAnimation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_SetBGInTweenAnimation", new Action<int>(this.SetBGInTweenAnimation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_SetBGOutTweenAnimation", new Action<int>(this.SetBGOutTweenAnimation));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_ChangeBG", new Action<int>(this.ChangeBG));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_ShowPosLBG", new Action<int>(this.ShowPosLBG));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_ShowPosMBG", new Action<int>(this.ShowPosMBG));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_ShowPosRBG", new Action<int>(this.ShowPosRBG));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_ShowPosL2BG", new Action<int>(this.ShowPosL2BG));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_ShowPosM2BG", new Action<int>(this.ShowPosM2BG));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("COMIC_ShowPosR2BG", new Action<int>(this.ShowPosR2BG));
    Opsive.Shared.Events.EventHandler.RegisterEvent<RenderTexture>("COMIC_SetLeftSpriteRenderer", new Action<RenderTexture>(this.SetLeftSpriteRenderer));
    Opsive.Shared.Events.EventHandler.RegisterEvent<RenderTexture>("COMIC_SetMiddleSpriteRenderer", new Action<RenderTexture>(this.SetMiddleSpriteRenderer));
    Opsive.Shared.Events.EventHandler.RegisterEvent<RenderTexture>("COMIC_SetRightSpriteRenderer", new Action<RenderTexture>(this.SetRightSpriteRenderer));
    Opsive.Shared.Events.EventHandler.RegisterEvent<RenderTexture>("COMIC_SetLeft2SpriteRenderer", new Action<RenderTexture>(this.SetLeft2SpriteRenderer));
    Opsive.Shared.Events.EventHandler.RegisterEvent<RenderTexture>("COMIC_SetMiddle2SpriteRenderer", new Action<RenderTexture>(this.SetMiddle2SpriteRenderer));
    Opsive.Shared.Events.EventHandler.RegisterEvent<RenderTexture>("COMIC_SetRight2SpriteRenderer", new Action<RenderTexture>(this.SetRight2SpriteRenderer));
    Opsive.Shared.Events.EventHandler.RegisterEvent("COMIC_StartEffect", new Action(this.SetStartEffect));
    Opsive.Shared.Events.EventHandler.RegisterEvent("COMIC_EndEffect", new Action(this.SetEndEffect));
    Opsive.Shared.Events.EventHandler.RegisterEvent<Vector4, float>("COMIC_BGVector4", new Action<Vector4, float>(this.SetBGVector4));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, float>("COMIC_BGRotate", new Action<int, float>(this.SetBGRotate));
  }

  private void UnRegisterEvent()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<string, string>("COMIC_SetModelOffset", new Action<string, string>(this.SetModelOffset));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<string>("COMIC_SetBGOffset", new Action<string>(this.SetBGOffset));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<string, bool>("COMIC_Remote", new Action<string, bool>(this.SetRemote));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_PlayLeftInAnimation", new Action<int>(this.PlayLeftInAnimation));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_PlayLeftOutAnimation", new Action<int>(this.PlayLeftOutAnimation));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_PlayMiddleInAnimation", new Action<int>(this.PlayMiddleInAnimation));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_PlayMiddleOutAnimation", new Action<int>(this.PlayMiddleOutAnimation));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_PlayRightInAnimation", new Action<int>(this.PlayRightInAnimation));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_PlayRightOutAnimation", new Action<int>(this.PlayRightOutAnimation));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_SetBGInTweenAnimation", new Action<int>(this.SetBGInTweenAnimation));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_SetBGOutTweenAnimation", new Action<int>(this.SetBGOutTweenAnimation));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_ChangeBG", new Action<int>(this.ChangeBG));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_ShowPosLBG", new Action<int>(this.ShowPosLBG));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_ShowPosMBG", new Action<int>(this.ShowPosMBG));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_ShowPosRBG", new Action<int>(this.ShowPosRBG));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_ShowPosL2BG", new Action<int>(this.ShowPosL2BG));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_ShowPosM2BG", new Action<int>(this.ShowPosM2BG));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("COMIC_ShowPosR2BG", new Action<int>(this.ShowPosR2BG));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RenderTexture>("COMIC_SetLeftSpriteRenderer", new Action<RenderTexture>(this.SetLeftSpriteRenderer));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RenderTexture>("COMIC_SetMiddleSpriteRenderer", new Action<RenderTexture>(this.SetMiddleSpriteRenderer));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RenderTexture>("COMIC_SetRightSpriteRenderer", new Action<RenderTexture>(this.SetRightSpriteRenderer));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RenderTexture>("COMIC_SetLeft2SpriteRenderer", new Action<RenderTexture>(this.SetLeft2SpriteRenderer));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RenderTexture>("COMIC_SetMiddle2SpriteRenderer", new Action<RenderTexture>(this.SetMiddle2SpriteRenderer));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RenderTexture>("COMIC_SetRight2SpriteRenderer", new Action<RenderTexture>(this.SetRight2SpriteRenderer));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("COMIC_StartEffect", new Action(this.SetStartEffect));
    Opsive.Shared.Events.EventHandler.UnregisterEvent("COMIC_EndEffect", new Action(this.SetEndEffect));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<Vector4, float>("COMIC_BGVector4", new Action<Vector4, float>(this.SetBGVector4));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, float>("COMIC_BGRotate", new Action<int, float>(this.SetBGRotate));
  }

  public void SetLeftSpriteRenderer(Texture texture)
  {
    this.modelLeftSpriteRenderer.material.SetTexture(CutComic.Main, texture);
  }

  private void SetLeft2SpriteRenderer(RenderTexture texture)
  {
    this.modelLeft2SpriteRenderer.material.SetTexture(CutComic.Main, (Texture) texture);
  }

  public void SetMiddleSpriteRenderer(Texture texture)
  {
    this.modelMiddleSpriteRenderer.material.SetTexture(CutComic.Main, texture);
  }

  private void SetMiddle2SpriteRenderer(RenderTexture texture)
  {
    this.modelMiddle2SpriteRenderer.material.SetTexture(CutComic.Main, (Texture) texture);
  }

  public void SetRightSpriteRenderer(Texture texture)
  {
    this.modelRightSpriteRenderer.material.SetTexture(CutComic.Main, texture);
  }

  private void SetRight2SpriteRenderer(RenderTexture texture)
  {
    this.modelRight2SpriteRenderer.material.SetTexture(CutComic.Main, (Texture) texture);
  }

  public void ShowPosLBG(int resID)
  {
    string path = "";
    ResourceSheetMananger.GetPath(resID, ref path);
    ResourceManager.LoadIcon(AssetPathUtility.GetJpgAsset(path), (CallBack<Sprite>) (spr =>
    {
      if (!(bool) (UnityEngine.Object) this.gameObject)
        return;
      this._spriteList.Add(spr);
      this.modelLeftSpriteRenderer.material.SetTexture(CutComic.BackGround, (Texture) spr.texture);
    }));
  }

  public void ShowPosL2BG(int resID)
  {
    string path = "";
    ResourceSheetMananger.GetPath(resID, ref path);
    ResourceManager.LoadIcon(AssetPathUtility.GetJpgAsset(path), (CallBack<Sprite>) (spr =>
    {
      if (!(bool) (UnityEngine.Object) this.gameObject)
        return;
      this._spriteList.Add(spr);
      this.modelLeft2SpriteRenderer.material.SetTexture(CutComic.BackGround, (Texture) spr.texture);
    }));
  }

  public void ShowPosMBG(int resID)
  {
    string path = "";
    ResourceSheetMananger.GetPath(resID, ref path);
    ResourceManager.LoadIcon(AssetPathUtility.GetJpgAsset(path), (CallBack<Sprite>) (spr =>
    {
      if (!(bool) (UnityEngine.Object) this.gameObject)
        return;
      this._spriteList.Add(spr);
      this.modelMiddleSpriteRenderer.material.SetTexture(CutComic.BackGround, (Texture) spr.texture);
    }));
  }

  public void ShowPosRBG(int resID)
  {
    string path = "";
    ResourceSheetMananger.GetPath(resID, ref path);
    ResourceManager.LoadIcon(AssetPathUtility.GetJpgAsset(path), (CallBack<Sprite>) (spr =>
    {
      if (!(bool) (UnityEngine.Object) this.gameObject)
        return;
      this._spriteList.Add(spr);
      this.modelRightSpriteRenderer.material.SetTexture(CutComic.BackGround, (Texture) spr.texture);
    }));
  }

  public void ShowPosM2BG(int resID)
  {
    string path = "";
    ResourceSheetMananger.GetPath(resID, ref path);
    ResourceManager.LoadIcon(AssetPathUtility.GetJpgAsset(path), (CallBack<Sprite>) (spr =>
    {
      if (!(bool) (UnityEngine.Object) this.gameObject)
        return;
      this._spriteList.Add(spr);
      this.modelMiddle2SpriteRenderer.material.SetTexture(CutComic.BackGround, (Texture) spr.texture);
    }));
  }

  public void ShowPosR2BG(int resID)
  {
    string path = "";
    ResourceSheetMananger.GetPath(resID, ref path);
    ResourceManager.LoadIcon(AssetPathUtility.GetJpgAsset(path), (CallBack<Sprite>) (spr =>
    {
      if (!(bool) (UnityEngine.Object) this.gameObject)
        return;
      this._spriteList.Add(spr);
      this.modelRight2SpriteRenderer.material.SetTexture(CutComic.BackGround, (Texture) spr.texture);
    }));
  }

  public void ChangeBG(int resID)
  {
    SpriteRenderer currentBGSR = this.firstBGIn ? this.bGSpriteRenderer1 : this.bGSpriteRenderer2;
    string resPath = "";
    if (ResourceSheetMananger.GetPath(resID, ref resPath) && !string.IsNullOrEmpty(resPath))
      resPath = AssetPathUtility.GetJpgAsset(resPath);
    ResourceManager.LoadIcon(resPath, (CallBack<Sprite>) (spr =>
    {
      if (!(bool) (UnityEngine.Object) currentBGSR)
        return;
      this._spriteList.Add(spr);
      currentBGSR.material.SetTexture(CutComic.Main, (Texture) spr.texture);
    }), (CallBack) (() => LogManager.LogError($"[CutComic] => 加载资源失败，ResID={resID}, ResPath={resPath}")));
  }

  public void SetBGInTweenAnimation(int index)
  {
    if (index == 0)
      return;
    this.firstBGIn = !this.firstBGIn;
    --index;
    GameObject target = this.firstBGIn ? this.m_BG1Root.gameObject : this.m_BG2Root.gameObject;
    this.SetBGInEvent();
    this.PlayTweenGroup(this.BGInTweenAnimations[index], target);
  }

  public void SetBGOutTweenAnimation(int index)
  {
    if (index == 0)
      return;
    --index;
    GameObject target = this.firstBGIn ? this.m_BG2Root.gameObject : this.m_BG1Root.gameObject;
    this.SetBGOutEvent();
    this.PlayTweenGroup(this.BGOutTweenAnimations[index], target);
  }

  public void ResetBGTweenAnimation()
  {
    GameObject target = this.firstBGIn ? this.m_BG1Root.gameObject : this.m_BG2Root.gameObject;
    this.SetBGOutEvent();
    this.PlayTweenGroup(this.BGOutTweenAnimations[0], target);
  }

  public void PlayLeftInAnimation(int index)
  {
    --index;
    this.PlayTweenGroup(this.ModelLeftInTweenAnimations[index]);
  }

  public void PlayLeftOutAnimation(int index)
  {
    --index;
    this.PlayTweenGroup(this.ModelLeftOutTweenAnimations[index]);
  }

  public void PlayMiddleInAnimation(int index)
  {
    --index;
    this.PlayTweenGroup(this.ModelMiddleInTweenAnimations[index]);
  }

  public void PlayMiddleOutAnimation(int index)
  {
    --index;
    this.PlayTweenGroup(this.ModelMiddleOutTweenAnimations[index]);
  }

  public void PlayRightInAnimation(int index)
  {
    --index;
    this.PlayTweenGroup(this.ModelRightInTweenAnimations[index]);
  }

  public void PlayRightOutAnimation(int index)
  {
    --index;
    this.PlayTweenGroup(this.ModelRightOutTweenAnimations[index]);
  }

  public void PlayLeft2InAnimation(int index)
  {
    --index;
    this.PlayTweenGroup(this.ModelLeft2InTweenAnimations[index]);
  }

  public void PlayLeft2OutAnimation(int index)
  {
    --index;
    this.PlayTweenGroup(this.ModelLeft2OutTweenAnimations[index]);
  }

  public void PlayMiddle2InAnimation(int index)
  {
    --index;
    this.PlayTweenGroup(this.ModelMiddle2InTweenAnimations[index]);
  }

  public void PlayMiddle2OutAnimation(int index)
  {
    --index;
    this.PlayTweenGroup(this.ModelMiddle2OutTweenAnimations[index]);
  }

  public void PlayRight2InAnimation(int index)
  {
    --index;
    this.PlayTweenGroup(this.ModelRight2InTweenAnimations[index]);
  }

  public void PlayRight2OutAnimation(int index)
  {
    --index;
    this.PlayTweenGroup(this.ModelRight2OutTweenAnimations[index]);
  }

  public void SetModelOffset(string pos, string dir)
  {
    Transform transform = this._posSpriteRenderers[pos].transform;
    int num = 0;
    if (dir == this.DirOffsetMap[InkDefine.Direction.Left])
      num = -1;
    else if (dir == this.DirOffsetMap[InkDefine.Direction.Right])
      num = 1;
    else
      LogManager.LogError("@对话系统, 未识别到的偏移方向>>>>>>>>>>>>>>>");
    DOTween.Complete((object) transform.gameObject);
    DOTween.Complete((object) transform);
    ShortcutExtensions.DOComplete((UnityEngine.Component) transform);
    DOTween.Kill((object) transform.gameObject);
    DOTween.Kill((object) transform);
    ShortcutExtensions.DOKill((UnityEngine.Component) transform);
    ShortcutExtensions.DOLocalMoveX(transform, transform.localPosition.x + (float) num, 1f);
  }

  public void SetBGOffset(string dir)
  {
    int num = 0;
    if (dir == this.DirOffsetMap[InkDefine.Direction.Left])
      num = -1;
    else if (dir == this.DirOffsetMap[InkDefine.Direction.Right])
      num = 1;
    else
      LogManager.LogError("@对话系统, 未识别到的偏移方向>>>>>>>>>>>>>>>");
    Transform transform = this.firstBGIn ? this.bGSpriteRenderer1.transform : this.bGSpriteRenderer2.transform;
    DOTween.Complete((object) transform);
    DOTween.Complete((object) transform.gameObject);
    ShortcutExtensions.DOComplete((UnityEngine.Component) transform);
    DOTween.Kill((object) transform);
    DOTween.Kill((object) transform.gameObject);
    ShortcutExtensions.DOKill((UnityEngine.Component) transform);
    ShortcutExtensions.DOLocalMoveX(transform, transform.localPosition.x + (float) num, 1f);
    ShortcutExtensions.DOLocalRotate(transform, (Vector3) new Vector2(0.0f, transform.localEulerAngles.y + (float) (2 * num)), 1f);
  }

  private void StartModelNextMovement()
  {
    Transform modelRoot = this.m_ModelRoot;
    if (!((UnityEngine.Object) modelRoot != (UnityEngine.Object) null))
      return;
    Vector2 vector2 = (Vector2) new Vector3(UnityEngine.Random.Range(Vector2.zero.x - 0.1f, Vector2.zero.x + 0.1f), UnityEngine.Random.Range(Vector2.zero.y - 0.1f, Vector2.zero.y + 0.1f));
    float duration = (float) ((double) Vector2.Distance((Vector2) modelRoot.localPosition, vector2) / (double) this.autoAniSpeed * 2.0);
    TweenSettingsExtensions.OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(TweenSettingsExtensions.SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOLocalMove(modelRoot, (Vector3) vector2, duration), Ease.Linear), new TweenCallback(this.StartModelNextMovement));
  }

  private void SetStartCutScene(Action startCutSceneCallBack)
  {
    SpriteRenderer target = this.bGSpriteRenderer1;
    target.transform.localPosition = Vector3.zero;
    target.material.EnableKeyword("_CRT");
    Timing.CallDelayed(3f, (Action) (() =>
    {
      target.material.DisableKeyword("_CRT");
      startCutSceneCallBack();
    }));
  }

  private void SetStartEffect()
  {
    this.bGSpriteRenderer1.material.EnableKeyword("_CRT");
    this.bGSpriteRenderer2.material.EnableKeyword("_CRT");
    Timing.CallDelayed(1.5f, (Action) (() =>
    {
      this.bGSpriteRenderer1.material.DisableKeyword("_CRT");
      this.bGSpriteRenderer2.material.DisableKeyword("_CRT");
    }));
  }

  private void SetEndEffect()
  {
    Timing.CallDelayed(1.2f, (Action) (() =>
    {
      this.bGSpriteRenderer1.material.EnableKeyword("_CRT");
      this.bGSpriteRenderer2.material.EnableKeyword("_CRT");
      Timing.CallDelayed(1.5f, (Action) (() =>
      {
        this.bGSpriteRenderer1.material.DisableKeyword("_CRT");
        this.bGSpriteRenderer2.material.DisableKeyword("_CRT");
      }));
    }));
  }

  private void PlayTweenGroup(DOTweenAnimation[] animations)
  {
    if (animations == null || !(bool) (UnityEngine.Object) animations[0])
      return;
    ((ABSAnimationComponent) animations[0]).DOKill();
    foreach (DOTweenAnimation animation in animations)
    {
      animation.CreateTween();
      ((ABSAnimationComponent) animation).DORestart();
      ((ABSAnimationComponent) animation).DOPlay();
    }
  }

  private void PlayTweenGroup(DOTweenAnimation[] animations, GameObject target)
  {
    ((ABSAnimationComponent) animations[0]).DOKill();
    foreach (DOTweenAnimation animation in animations)
    {
      animation.targetGO = target;
      animation.target = (UnityEngine.Component) target.transform;
      animation.CreateTween();
      ((ABSAnimationComponent) animation).DOPlay();
    }
  }

  private void SetRemote(string arg1, bool arg2)
  {
    SpriteRenderer spriteRenderer;
    if (this._posSpriteRenderers.TryGetValue(arg1, out spriteRenderer))
    {
      spriteRenderer.transform.Find("Remote").gameObject.CustomActive(arg2);
      spriteRenderer.transform.Find("Normal").gameObject.CustomActive(!arg2);
      if (arg2)
        spriteRenderer.material.EnableKeyword("_HOLO_ON");
      else
        spriteRenderer.material.DisableKeyword("_HOLO_ON");
    }
    else
      LogManager.LogError($"@对话系统, 未识别的关键词:{arg1}>>>>>>>>>>>>>>>>>>>>>>>>>");
  }

  private void SetBGVector4(Vector4 data, float time)
  {
    SpriteRenderer spriteRenderer = this.firstBGIn ? this.bGSpriteRenderer1 : this.bGSpriteRenderer2;
    if ((double) time > 0.0)
    {
      Vector4 currentV4 = spriteRenderer.material.GetVector("_TO");
      if (this.BGV4Tween != null)
      {
        TweenExtensions.Complete(this.BGV4Tween);
        TweenExtensions.Kill(this.BGV4Tween);
      }
      time *= 5f;
      this.BGV4Tween = (Tween) DOTween.To((DOGetter<Vector4>) (() => currentV4), (DOSetter<Vector4>) (x => spriteRenderer.material.SetVector("_TO", x)), data, time);
    }
    else
      spriteRenderer.material.SetVector("_TO", data);
  }

  private void SetBGRotate(int rotate, float time)
  {
    SpriteRenderer spriteRenderer = this.firstBGIn ? this.bGSpriteRenderer1 : this.bGSpriteRenderer2;
    if ((double) time > 0.0)
    {
      int currentRotate = spriteRenderer.material.GetInt("_Rotate");
      if (this.BGRotateTween != null)
      {
        TweenExtensions.Complete(this.BGRotateTween);
        TweenExtensions.Kill(this.BGRotateTween);
      }
      this.BGRotateTween = (Tween) DOTween.To((DOGetter<int>) (() => currentRotate), (DOSetter<int>) (x => spriteRenderer.material.SetInt("_Rotate", x)), rotate, time);
    }
    else
      spriteRenderer.material.SetInt("_Rotate", rotate);
  }

  public void ResetBGVector4(SpriteRenderer SP)
  {
    Tween bgV4Tween1 = this.BGV4Tween;
    if (bgV4Tween1 != null)
      TweenExtensions.Complete(bgV4Tween1);
    Tween bgV4Tween2 = this.BGV4Tween;
    if (bgV4Tween2 != null)
      TweenExtensions.Kill(bgV4Tween2);
    this.BGV4Tween = (Tween) null;
    SP.material.SetVector("_TO", new Vector4(1f, 1f, 0.0f, 0.0f));
  }

  public void ResetBGRotate(SpriteRenderer SP)
  {
    Tween bgRotateTween1 = this.BGRotateTween;
    if (bgRotateTween1 != null)
      TweenExtensions.Complete(bgRotateTween1);
    Tween bgRotateTween2 = this.BGRotateTween;
    if (bgRotateTween2 != null)
      TweenExtensions.Kill(bgRotateTween2);
    this.BGRotateTween = (Tween) null;
    SP.material.SetInt("_Rotate", 0);
  }

  private void SetBGOutEvent()
  {
    SpriteRenderer SP = this.firstBGIn ? this.bGSpriteRenderer2 : this.bGSpriteRenderer1;
    this.ResetBGVector4(SP);
    this.ResetBGRotate(SP);
  }

  private void SetBGInEvent()
  {
  }

  private void KillAllTween()
  {
    ShortcutExtensions.DOKill((UnityEngine.Component) this.m_ModelRoot);
    ShortcutExtensions.DOKill((UnityEngine.Component) this.m_BGRoot);
    foreach (DOTweenAnimation[] inTweenAnimation in this.BGInTweenAnimations)
    {
      foreach (ABSAnimationComponent animationComponent in inTweenAnimation)
        animationComponent.DOKill();
    }
    foreach (DOTweenAnimation[] outTweenAnimation in this.BGOutTweenAnimations)
    {
      foreach (ABSAnimationComponent animationComponent in outTweenAnimation)
        animationComponent.DOKill();
    }
    foreach (DOTweenAnimation[] inTweenAnimation in this.ModelLeftInTweenAnimations)
    {
      foreach (ABSAnimationComponent animationComponent in inTweenAnimation)
        animationComponent.DOKill();
    }
    foreach (DOTweenAnimation[] outTweenAnimation in this.ModelLeftOutTweenAnimations)
    {
      foreach (ABSAnimationComponent animationComponent in outTweenAnimation)
        animationComponent.DOKill();
    }
    foreach (DOTweenAnimation[] inTweenAnimation in this.ModelMiddleInTweenAnimations)
    {
      foreach (ABSAnimationComponent animationComponent in inTweenAnimation)
        animationComponent.DOKill();
    }
    foreach (DOTweenAnimation[] outTweenAnimation in this.ModelMiddleOutTweenAnimations)
    {
      foreach (ABSAnimationComponent animationComponent in outTweenAnimation)
        animationComponent.DOKill();
    }
    foreach (DOTweenAnimation[] inTweenAnimation in this.ModelRightInTweenAnimations)
    {
      foreach (ABSAnimationComponent animationComponent in inTweenAnimation)
        animationComponent.DOKill();
    }
    foreach (DOTweenAnimation[] outTweenAnimation in this.ModelRightOutTweenAnimations)
    {
      foreach (ABSAnimationComponent animationComponent in outTweenAnimation)
        animationComponent.DOKill();
    }
    foreach (DOTweenAnimation[] inTweenAnimation in this.ModelLeft2InTweenAnimations)
    {
      foreach (ABSAnimationComponent animationComponent in inTweenAnimation)
        animationComponent.DOKill();
    }
    foreach (DOTweenAnimation[] outTweenAnimation in this.ModelLeft2OutTweenAnimations)
    {
      foreach (ABSAnimationComponent animationComponent in outTweenAnimation)
        animationComponent.DOKill();
    }
    foreach (DOTweenAnimation[] inTweenAnimation in this.ModelMiddle2InTweenAnimations)
    {
      foreach (ABSAnimationComponent animationComponent in inTweenAnimation)
        animationComponent.DOKill();
    }
    foreach (DOTweenAnimation[] outTweenAnimation in this.ModelMiddle2OutTweenAnimations)
    {
      foreach (ABSAnimationComponent animationComponent in outTweenAnimation)
        animationComponent.DOKill();
    }
    foreach (DOTweenAnimation[] inTweenAnimation in this.ModelRight2InTweenAnimations)
    {
      foreach (ABSAnimationComponent animationComponent in inTweenAnimation)
        animationComponent.DOKill();
    }
    foreach (DOTweenAnimation[] outTweenAnimation in this.ModelRight2OutTweenAnimations)
    {
      foreach (ABSAnimationComponent animationComponent in outTweenAnimation)
        animationComponent.DOKill();
    }
  }

  private void FindComponent()
  {
    this.BGInTweenAnimations = new DOTweenAnimation[this.bGInTweenRoot.childCount][];
    for (int index = 0; index < this.bGInTweenRoot.childCount; ++index)
    {
      DOTweenAnimation[] components = this.bGInTweenRoot.GetChild(index).GetComponents<DOTweenAnimation>();
      this.BGInTweenAnimations[index] = components;
    }
    this.BGOutTweenAnimations = new DOTweenAnimation[this.bGOutTweenRoot.childCount][];
    for (int index = 0; index < this.bGOutTweenRoot.childCount; ++index)
    {
      DOTweenAnimation[] components = this.bGOutTweenRoot.GetChild(index).GetComponents<DOTweenAnimation>();
      this.BGOutTweenAnimations[index] = components;
    }
    this.ModelLeftInTweenAnimations = new DOTweenAnimation[this.modelLeftInTweenRoot.childCount][];
    for (int index = 0; index < this.modelLeftInTweenRoot.childCount; ++index)
    {
      DOTweenAnimation[] components = this.modelLeftInTweenRoot.GetChild(index).GetComponents<DOTweenAnimation>();
      this.ModelLeftInTweenAnimations[index] = components;
    }
    this.ModelLeftOutTweenAnimations = new DOTweenAnimation[this.modelLeftOutTweenRoot.childCount][];
    for (int index = 0; index < this.modelLeftOutTweenRoot.childCount; ++index)
    {
      DOTweenAnimation[] components = this.modelLeftOutTweenRoot.GetChild(index).GetComponents<DOTweenAnimation>();
      this.ModelLeftOutTweenAnimations[index] = components;
    }
    this.ModelMiddleInTweenAnimations = new DOTweenAnimation[this.modelMiddleInTweenRoot.childCount][];
    for (int index = 0; index < this.modelMiddleInTweenRoot.childCount; ++index)
    {
      DOTweenAnimation[] components = this.modelMiddleInTweenRoot.GetChild(index).GetComponents<DOTweenAnimation>();
      this.ModelMiddleInTweenAnimations[index] = components;
    }
    this.ModelMiddleOutTweenAnimations = new DOTweenAnimation[this.modelMiddleOutTweenRoot.childCount][];
    for (int index = 0; index < this.modelMiddleOutTweenRoot.childCount; ++index)
    {
      DOTweenAnimation[] components = this.modelMiddleOutTweenRoot.GetChild(index).GetComponents<DOTweenAnimation>();
      this.ModelMiddleOutTweenAnimations[index] = components;
    }
    this.ModelRightInTweenAnimations = new DOTweenAnimation[this.modelRightInTweenRoot.childCount][];
    for (int index = 0; index < this.modelRightInTweenRoot.childCount; ++index)
    {
      DOTweenAnimation[] components = this.modelRightInTweenRoot.GetChild(index).GetComponents<DOTweenAnimation>();
      this.ModelRightInTweenAnimations[index] = components;
    }
    this.ModelRightOutTweenAnimations = new DOTweenAnimation[this.modelRightOutTweenRoot.childCount][];
    for (int index = 0; index < this.modelRightOutTweenRoot.childCount; ++index)
    {
      DOTweenAnimation[] components = this.modelRightOutTweenRoot.GetChild(index).GetComponents<DOTweenAnimation>();
      this.ModelRightOutTweenAnimations[index] = components;
    }
    this.ModelLeft2InTweenAnimations = new DOTweenAnimation[this.modelLeft2InTweenRoot.childCount][];
    for (int index = 0; index < this.modelLeft2InTweenRoot.childCount; ++index)
    {
      DOTweenAnimation[] components = this.modelLeft2InTweenRoot.GetChild(index).GetComponents<DOTweenAnimation>();
      this.ModelLeft2InTweenAnimations[index] = components;
    }
    this.ModelLeft2OutTweenAnimations = new DOTweenAnimation[this.modelLeft2OutTweenRoot.childCount][];
    for (int index = 0; index < this.modelLeft2OutTweenRoot.childCount; ++index)
    {
      DOTweenAnimation[] components = this.modelLeft2OutTweenRoot.GetChild(index).GetComponents<DOTweenAnimation>();
      this.ModelLeft2OutTweenAnimations[index] = components;
    }
    this.ModelMiddle2InTweenAnimations = new DOTweenAnimation[this.modelMiddle2InTweenRoot.childCount][];
    for (int index = 0; index < this.modelMiddle2InTweenRoot.childCount; ++index)
    {
      DOTweenAnimation[] components = this.modelMiddle2InTweenRoot.GetChild(index).GetComponents<DOTweenAnimation>();
      this.ModelMiddle2InTweenAnimations[index] = components;
    }
    this.ModelMiddle2OutTweenAnimations = new DOTweenAnimation[this.modelMiddle2OutTweenRoot.childCount][];
    for (int index = 0; index < this.modelMiddle2OutTweenRoot.childCount; ++index)
    {
      DOTweenAnimation[] components = this.modelMiddle2OutTweenRoot.GetChild(index).GetComponents<DOTweenAnimation>();
      this.ModelMiddle2OutTweenAnimations[index] = components;
    }
    this.ModelRight2InTweenAnimations = new DOTweenAnimation[this.modelRight2InTweenRoot.childCount][];
    for (int index = 0; index < this.modelRight2InTweenRoot.childCount; ++index)
    {
      DOTweenAnimation[] components = this.modelRight2InTweenRoot.GetChild(index).GetComponents<DOTweenAnimation>();
      this.ModelRight2InTweenAnimations[index] = components;
    }
    this.ModelRight2OutTweenAnimations = new DOTweenAnimation[this.modelRight2OutTweenRoot.childCount][];
    for (int index = 0; index < this.modelRight2OutTweenRoot.childCount; ++index)
    {
      DOTweenAnimation[] components = this.modelRight2OutTweenRoot.GetChild(index).GetComponents<DOTweenAnimation>();
      this.ModelRight2OutTweenAnimations[index] = components;
    }
  }
}
