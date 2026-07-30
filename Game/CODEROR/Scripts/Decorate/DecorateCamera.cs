// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Decorate.DecorateCamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Opsive.UltimateCharacterController.Game;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Decorate;

public class DecorateCamera : MonoBehaviour
{
  private DecorateRoom _room;
  private int _type;
  private DecorateRoomSht _decorateRoomSht;
  private CapsuleCollider _cameraCollider;
  private TweenerCore<Quaternion, Vector3, QuaternionOptions> _tween;
  private bool _isPc;
  private float _pcPosSpeed = 8f;
  private float _mobilePosSpeed = 6f;
  private float _mobileRotSpeed = 1.2f;
  private float _pcRotSpeed = 1.1f;
  private bool _isChange;
  private bool _isFirst;
  private Collider[] _overlapResults;
  protected LayerMask _layerFlag = (LayerMask) (1 << LayerManager.InteractiveObject | 1 << LayerManager.Wall | 1 << LayerManager.Neutral | 1 << LayerManager.WorldMap | 1 << LayerManager.MovingPlatform);
  private const float RaycastDis = 100f;
  private int _miniLayer;
  private int _defaultLayer;

  private void Start()
  {
    this._cameraCollider = this.GetComponent<CapsuleCollider>();
    this._miniLayer = LayerMask.GetMask(new string[1]
    {
      "MiniMap_Door"
    });
    this._defaultLayer = LayerMask.GetMask(new string[1]
    {
      "Default"
    });
  }

  private void OnDestroy() => this.StopCameraTween();

  private void Update()
  {
    if (this._type != 2)
      return;
    this._isChange = false;
    if (this._isPc)
      this.HandlePCInput();
    else
      this.HandleMobileInput();
    if (this._isChange || this._isFirst)
    {
      DecorateRoom selectedRoom = Singleton<DecorateManager>.instance.SelectedRoom;
      DecorateFurniture selectFurniture = Singleton<DecorateManager>.instance.SelectFurniture;
      if ((bool) (Object) selectedRoom && (bool) (Object) selectFurniture && selectFurniture.HasGrid())
      {
        this.SetCameraGrid(selectedRoom, selectFurniture);
        this._isFirst = false;
      }
    }
    this.SetCameraFurniture();
    if (!this._isChange)
      return;
    this.SetMainCameraPosAndRot();
  }

  private void CameraPosInfo(Vector3 simulatedPosition)
  {
    Vector3 vector3_1 = simulatedPosition;
    Vector3 position = this._room.transform.position;
    if (this._room.Type == 0)
    {
      Vector3 vector3_2 = this._room.boxSize * 0.5f;
      Vector3 vector3_3 = position - vector3_2;
      Vector3 vector3_4 = position + vector3_2;
      vector3_1.x = Mathf.Clamp(vector3_1.x, vector3_3.x, vector3_4.x);
      vector3_1.y = Mathf.Clamp(vector3_1.y, vector3_3.y, vector3_4.y);
      vector3_1.z = Mathf.Clamp(vector3_1.z, vector3_3.z, vector3_4.z);
    }
    else
    {
      Vector3 vector3_5 = vector3_1 - position;
      float num = Mathf.Sqrt((float) ((double) vector3_5.x * (double) vector3_5.x + (double) vector3_5.z * (double) vector3_5.z));
      if ((double) num > (double) this._room.circleRadius)
      {
        vector3_5.x *= this._room.circleRadius / num;
        vector3_5.z *= this._room.circleRadius / num;
      }
      vector3_5.y = Mathf.Clamp(vector3_5.y, (float) (-(double) this._room.circleHeight * 0.5), this._room.circleHeight * 0.5f);
      vector3_1 = position + vector3_5;
    }
    this.transform.position = vector3_1;
  }

  private void HandlePCInput()
  {
    if (CursorManager.HasSystemFlag())
      return;
    float num1 = (float) (0.0 + (Input.GetKey(KeyCode.Space) ? 0.05000000074505806 : 0.0) - (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl) ? 0.05000000074505806 : 0.0));
    float axis1 = Input.GetAxis("Horizontal");
    float axis2 = Input.GetAxis("Vertical");
    if ((double) axis1 != 0.0 || (double) axis2 != 0.0)
    {
      float num2 = this.NormalizeFloat(axis1);
      float num3 = this.NormalizeFloat(axis2);
      this._isChange = true;
      Vector3 simulatedPosition = this.transform.position + (this.transform.forward * num3 + this.transform.right * num2).normalized * this._pcPosSpeed * Time.deltaTime;
      simulatedPosition.y += num1;
      this.OptimizedCameraCheck(simulatedPosition);
    }
    else if ((double) num1 != 0.0)
    {
      Vector3 position = this.transform.position;
      position.y += num1;
      this.OptimizedCameraCheck(position);
      this._isChange = true;
    }
    bool mouseIsShow = CursorManager.GetMouseIsShow();
    if (Application.isEditor)
    {
      if (Input.GetMouseButtonDown(0) && !mouseIsShow && !GlobalConfig.instance.useMobileKeyword)
        Singleton<DecorateManager>.instance.StartMouseLeft();
    }
    else if (Input.GetMouseButtonDown(0) && !mouseIsShow)
      Singleton<DecorateManager>.instance.StartMouseLeft();
    if (Input.GetMouseButtonDown(1))
      Singleton<DecorateManager>.instance.StartMouseRight();
    int rot = 0 + (Input.GetKey(KeyCode.Q) ? 1 : 0) - (Input.GetKey(KeyCode.E) ? 1 : 0);
    if (rot != 0)
    {
      Singleton<DecorateManager>.instance.SetFurnitureRot((float) rot);
      this._isChange = true;
    }
    if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.E))
    {
      Singleton<AudioManager>.GetInstance().PlayVoice(61258510);
      Singleton<AudioManager>.GetInstance().PlayVoice(61258511);
    }
    if (Input.GetKeyUp(KeyCode.Q) || Input.GetKeyUp(KeyCode.E))
    {
      Singleton<AudioManager>.GetInstance().PlayVoice(61258512);
      Singleton<AudioManager>.instance.StopVoiceByEventName("Stop_UI_Common_FurnitureRotate_End");
    }
    if (Input.GetKeyDown(KeyCode.F))
      Singleton<DecorateManager>.instance.OpenFurBuildWindow();
    float axis3 = Input.GetAxis("Mouse X");
    float num4 = -Input.GetAxis("Mouse Y");
    if ((double) axis3 == 0.0 && (double) num4 == 0.0)
      return;
    this.SetCameraRotX(axis3 * this._pcRotSpeed, num4 * this._pcRotSpeed);
    this._isChange = true;
  }

  private void HandleMobileInput()
  {
    Vector2 joystickDir = Singleton<DecorateManager>.instance.JoystickDir;
    if (joystickDir != Vector2.zero)
    {
      this._isChange = true;
      this.OptimizedCameraCheck(this.transform.position + (this.transform.forward * joystickDir.y + this.transform.right * joystickDir.x).normalized * this._mobilePosSpeed * Time.deltaTime);
    }
    Vector2 cameraRotDir = Singleton<DecorateManager>.instance.CameraRotDir;
    if (cameraRotDir != Vector2.zero)
    {
      this._isChange = true;
      this.SetCameraRotX(cameraRotDir.x * this._mobileRotSpeed, -cameraRotDir.y * this._mobileRotSpeed);
    }
    if (!FurnitureMobileRotController.IsChange)
      return;
    FurnitureMobileRotController.IsChange = false;
    this._isChange = true;
  }

  private float NormalizeFloat(float input)
  {
    return Mathf.Approximately(input, 0.0f) ? 0.0f : Mathf.Sign(input);
  }

  private void SetCameraRotX(float v, float h)
  {
    float x = this.transform.rotation.eulerAngles.x;
    Vector3 eulerAngles = this.transform.eulerAngles with
    {
      z = 0.0f
    };
    eulerAngles.y += v;
    eulerAngles.x += h;
    if ((double) h < 0.0 && (double) x >= 287.0)
      eulerAngles.x = Mathf.Max(eulerAngles.x, 288f);
    else if ((double) h > 0.0 && (double) x <= 73.0)
      eulerAngles.x = Mathf.Min(eulerAngles.x, 72f);
    this.transform.rotation = Quaternion.Euler(eulerAngles);
  }

  public void StartCameraTween(int decorateRoomID)
  {
    this._type = 1;
    this._decorateRoomSht = this._decorateRoomSht = Singleton<ExcelDataLoader>.instance.Get<DecorateRoomSht>(decorateRoomID);
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if (!((Object) mainCamera != (Object) null))
      return;
    this.transform.position = mainCamera.transform.position;
    this.transform.rotation = mainCamera.transform.rotation;
  }

  public void StopCameraTween()
  {
    this._type = 0;
    TweenerCore<Quaternion, Vector3, QuaternionOptions> tween = this._tween;
    if (tween != null)
      TweenExtensions.Kill((Tween) tween);
    this._tween = (TweenerCore<Quaternion, Vector3, QuaternionOptions>) null;
  }

  public void SetMainCameraPosAndRot()
  {
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    if (!((Object) mainCamera != (Object) null))
      return;
    mainCamera.transform.position = this.transform.position;
    mainCamera.transform.rotation = this.transform.rotation;
  }

  public void ChangeDecorationMode(int type, bool isPc = false)
  {
    this._isPc = isPc;
    this.StopCameraTween();
    switch (type)
    {
      case 2:
        this._isFirst = true;
        this._room = Singleton<DecorateManager>.instance.SelectedRoom;
        if (this._overlapResults == null)
          this._overlapResults = new Collider[2];
        this.SetCameraFurniture();
        break;
    }
    this._type = type;
  }

  private void SetCameraGrid(DecorateRoom selectRoom, DecorateFurniture selectFurniture)
  {
    RaycastHit hit;
    bool hasCollider = this.RaycastDeskTop(out hit);
    switch (selectFurniture.specialType)
    {
      case DecorateSpecialType.DeskTopOnly:
      case DecorateSpecialType.GroundAndDeskTop:
        DecorateFurniture component1;
        if (hasCollider && hit.transform.TryGetComponent<DecorateFurniture>(out component1) && component1.containerType == DecorateContainerType.DeskTop && (double) hit.collider.transform.InverseTransformDirection(hit.normal).z < -0.99000000953674316)
        {
          Vector3 deskTopPos = component1.GetDeskTopPos(hit.point, !Singleton<DecorateManager>.instance.isFreePlacement ? selectFurniture.GetGridPoints() : (Vector3[]) null);
          selectFurniture.UpdateGridPosition(deskTopPos);
          selectFurniture.SetActiveGreen(this.IsFullyContained(selectFurniture, component1), component1.name);
          break;
        }
        if (selectFurniture.specialType == DecorateSpecialType.DeskTopOnly)
          break;
        this.SetRoomGrid(hasCollider, hit, selectRoom, selectFurniture);
        break;
      case DecorateSpecialType.Shelf:
      case DecorateSpecialType.Achieve:
        DecorateFurniture component2;
        if (hasCollider && hit.transform.TryGetComponent<DecorateFurniture>(out component2) && component2.containerType == DecorateContainerType.Shelf && this.CheckShelfPos(component2, selectFurniture, hit, hit.collider.name))
        {
          Vector3 shelfPos = component2.GetShelfPos(hit.point, hit.collider as BoxCollider);
          selectFurniture.UpdateGridPosition(shelfPos);
          selectFurniture.SetActiveGreen(this.IsFullyContained(selectFurniture, component2), component2.name);
          break;
        }
        selectRoom.FurnitureChange(selectFurniture, hit);
        break;
      default:
        this.SetRoomGrid(hasCollider, hit, selectRoom, selectFurniture);
        break;
    }
  }

  private bool CheckShelfPos(
    DecorateFurniture deskFurniture,
    DecorateFurniture selectFurniture,
    RaycastHit hit,
    string boxName,
    bool checkSize = true)
  {
    string str = boxName;
    int index = (int) str[str.Length - 1] - 48 /*0x30*/;
    if (index >= deskFurniture.shelfInfos.Count)
      return false;
    float x = hit.collider.transform.InverseTransformDirection(hit.normal).x;
    float y = hit.collider.transform.InverseTransformDirection(hit.normal).y;
    float z = hit.collider.transform.InverseTransformDirection(hit.normal).z;
    Vector3 vector3 = selectFurniture.BoxSize();
    DecorateFurniture.DecorateShelfInfo shelfInfo = deskFurniture.shelfInfos[index];
    if ((!shelfInfo.front || (double) x <= 0.99000000953674316) && (!shelfInfo.back || (double) x >= -0.99000000953674316) && (!shelfInfo.right || (double) z <= 0.99000000953674316) && (!shelfInfo.left || (double) z >= -0.99000000953674316) && (!shelfInfo.top || (double) y <= 0.99000000953674316))
      return false;
    if (!checkSize)
      return true;
    return (double) shelfInfo.size.x >= (double) vector3.x && (double) shelfInfo.size.y >= (double) vector3.y && (double) shelfInfo.size.z >= (double) vector3.z;
  }

  private bool RaycastDeskTop(out RaycastHit hit)
  {
    return UnityEngine.Physics.Raycast(this.transform.position, this.transform.forward, out hit, 100f, this._defaultLayer);
  }

  private void SetRoomGrid(
    bool hasCollider,
    RaycastHit hit,
    DecorateRoom selectRoom,
    DecorateFurniture selectFurniture)
  {
    if (hasCollider && hit.collider.TryGetComponent<GridRectangle>(out GridRectangle _))
      selectRoom.FurnitureChange(selectFurniture, hit);
    else
      selectRoom.FurnitureChange(selectFurniture, hit);
  }

  private bool IsFullyContained(DecorateFurniture selectFurniture, DecorateFurniture deskFurniture)
  {
    switch (selectFurniture.specialType)
    {
      case DecorateSpecialType.DeskTopOnly:
      case DecorateSpecialType.GroundAndDeskTop:
        Vector3[] gridPoints = selectFurniture.GetGridPoints();
        Vector2 vector2 = deskFurniture.containerSize * 0.5f;
        float containerRadius = deskFurniture.containerRadius;
        bool flag = deskFurniture.containerShape == 0;
        Vector3 containerCenter = deskFurniture.GetContainerCenter();
        int index = 0;
        for (int length = gridPoints.Length; index < length; ++index)
        {
          Vector3 vector3_1 = gridPoints[index];
          if (flag)
          {
            Vector3 vector3_2 = Quaternion.Inverse(Quaternion.Euler(0.0f, deskFurniture.transform.eulerAngles.y, 0.0f)) * (vector3_1 - containerCenter);
            if ((double) Mathf.Abs(vector3_2.x) > (double) vector2.x || (double) Mathf.Abs(vector3_2.z) > (double) vector2.y)
              return false;
          }
          else
          {
            double num1 = (double) vector3_1.x - (double) containerCenter.x;
            float num2 = vector3_1.z - containerCenter.z;
            if (num1 * num1 + (double) num2 * (double) num2 > (double) containerRadius * (double) containerRadius)
              return false;
          }
        }
        return true;
      case DecorateSpecialType.Shelf:
        return true;
      case DecorateSpecialType.Achieve:
        return true;
      default:
        return false;
    }
  }

  private void SetCameraFurniture()
  {
    DecorateManager instance = Singleton<DecorateManager>.instance;
    DecorateFurniture cameraSelFurniture = instance.CameraSelFurniture;
    if ((bool) (Object) instance.SelectFurniture)
      return;
    instance.CameraSelFurniture = (DecorateFurniture) null;
    RaycastHit hitInfo;
    DecorateFurniture component1;
    if (UnityEngine.Physics.Raycast(new Ray(this.transform.position, this.transform.forward), out hitInfo, 100f, this._miniLayer) && hitInfo.transform.TryGetComponent<DecorateFurniture>(out component1))
    {
      DecorateFurniture component2;
      instance.CameraSelFurniture = component1.containerType != DecorateContainerType.Shelf || !UnityEngine.Physics.Raycast(hitInfo.point, this.transform.forward, out hitInfo, 5f, this._miniLayer) || !hitInfo.transform.TryGetComponent<DecorateFurniture>(out component2) || component2.followId != component1.FurnitureInfo.SeqID || !this.CheckShelfPos(component1, component2, hitInfo, component2.ShelfBoxName, false) ? component1 : component2;
    }
    if (!((Object) cameraSelFurniture != (Object) instance.CameraSelFurniture))
      return;
    cameraSelFurniture?.ClearInfo();
    instance.CameraSelFurniture?.MeshColorIsRed(true, true);
  }

  private void OptimizedCameraCheck(Vector3 simulatedPosition)
  {
    if (this.TrySafePosition(simulatedPosition))
    {
      this.CameraPosInfo(simulatedPosition);
    }
    else
    {
      simulatedPosition.y = this.transform.position.y;
      if (this.TrySafePosition(simulatedPosition))
      {
        this.CameraPosInfo(simulatedPosition);
      }
      else
      {
        simulatedPosition.y = this.transform.position.y + 0.075f;
        if (!this.TrySafePosition(simulatedPosition))
          return;
        this.CameraPosInfo(simulatedPosition);
      }
    }
  }

  private bool TrySafePosition(Vector3 position)
  {
    return !UnityEngine.Physics.CheckCapsule(position + Vector3.up * (this._cameraCollider.height * 0.5f), position + Vector3.down * (this._cameraCollider.height * 0.5f), this._cameraCollider.radius, (int) this._layerFlag);
  }
}
