// Decompiled with JetBrains decompiler
// Type: FaceTransForm
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
public class FaceTransForm : MonoBehaviour, ICharacterModelSlot
{
  public GameObject body;
  public Transform faceTransform;
  public Vector3 forward;
  public Vector3 left;
  private Renderer rend;
  private Material material;
  private static readonly int FaceDir = Shader.PropertyToID("_FaceDir");
  private static readonly int FaceDirL = Shader.PropertyToID("_FaceDirL");
  private bool isAutoActive = true;
  public static string NeckPointName = "Bip001 Head";
  public static string HeadPointName = "HeadPoint";
  public static Vector3 HeadPointRot = new Vector3(0.0f, 0.0f, 0.0f);
  private bool isInit;

  private void Awake()
  {
    if (!this.isAutoActive)
      return;
    this.Init();
  }

  public void Init()
  {
    this.isInit = true;
    this.rend = this.GetComponent<Renderer>();
    this.rend.renderingLayerMask = 4U;
    this.TryGetFaceTransform();
    this.FindMaterial();
  }

  public void ResetMaterial()
  {
    if (!this.isInit)
      return;
    this.FindMaterial();
  }

  private void FindMaterial()
  {
    for (int index = 0; index < this.rend.materials.Length; ++index)
    {
      if (this.rend.materials[index].name.Contains("Face"))
      {
        this.material = this.rend.materials[index];
        break;
      }
    }
  }

  public void ModelInit(Transform boneRoot, Transform modelSlot)
  {
    this.body = boneRoot.gameObject;
    this.Init();
  }

  private void OnDestroy() => this.material = (Material) null;

  private void OnEnable() => this.Update();

  private void Update()
  {
    if (!this.isInit || !this.gameObject.activeInHierarchy || !(bool) (Object) this.faceTransform)
      return;
    this.forward = this.faceTransform.up;
    this.left = -this.faceTransform.forward;
    if (!(bool) (Object) this.material)
      return;
    this.material.SetVector(FaceTransForm.FaceDir, new Vector4(this.forward.x, this.forward.y, this.forward.z, 0.0f));
    this.material.SetVector(FaceTransForm.FaceDirL, new Vector4(this.left.x, this.left.y, this.left.z, 0.0f));
  }

  private void TryGetFaceTransform()
  {
    if (!(bool) (Object) this.body)
    {
      Transform parentByName = this.transform.FindParentByName("ModelSlot");
      if ((bool) (Object) parentByName)
        this.body = parentByName.parent.gameObject;
    }
    if (!(bool) (Object) this.faceTransform)
      this.faceTransform = this.GetHeadPoint();
    this.ResetHeadTransRT(this.faceTransform);
  }

  private Transform GetHeadPoint()
  {
    NamePointConfig component = this.body.transform.GetComponent<NamePointConfig>();
    if (!(bool) (Object) component)
      return (Transform) null;
    Transform transform1;
    if (!component.DeepFindPointObj(FaceTransForm.HeadPointName, out transform1))
    {
      Transform transform2;
      if (!component.DeepFindPointObj(FaceTransForm.NeckPointName, out transform2))
        return (Transform) null;
      transform1 = new GameObject(FaceTransForm.HeadPointName).transform;
      transform1.SetParent(transform2);
    }
    return transform1;
  }

  private void ResetHeadTransRT(Transform headTrans)
  {
    if (!(bool) (Object) headTrans)
      return;
    headTrans.localPosition = Vector3.zero;
    headTrans.transform.localEulerAngles = FaceTransForm.HeadPointRot;
  }
}
