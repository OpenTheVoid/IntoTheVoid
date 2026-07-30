// Decompiled with JetBrains decompiler
// Type: CODEROR.Scripts.Battle.Multiplayer.Input.VirtualInputManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer.ActionMessages;
using ControlFreak2;
using JetBrains.Annotations;
using Protos;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace CODEROR.Scripts.Battle.Multiplayer.Input;

public class VirtualInputManager
{
  private static Dictionary<PlayerTeam, InputBuffer> _inputBufferDic = new Dictionary<PlayerTeam, InputBuffer>();
  public static Vector3 FirstPos = new Vector3(9999f, 0.0f, 9999f);
  private static InputFrameData lastInput = new InputFrameData();
  private static InputFrameData tempInput = new InputFrameData();
  public static int first20Frame = 20;
  private static CS_InputData _inputDataToSend = new CS_InputData();
  public static Dictionary<string, VirtualInputManager.BtnState> btnTemp = new Dictionary<string, VirtualInputManager.BtnState>();

  public static void AddPlayer(PlayerTeam unit)
  {
    if (VirtualInputManager._inputBufferDic.ContainsKey(unit))
      return;
    VirtualInputManager._inputBufferDic[unit] = new InputBuffer();
  }

  public static void AddFrameInput(PlayerTeam unit, Action<InputFrameData> foo)
  {
    VirtualInputManager._inputBufferDic[unit].AddInputFrameData(foo);
  }

  [CanBeNull]
  private static InputFrameData GetInputFrameData(PlayerTeam unit)
  {
    return !VirtualInputManager._inputBufferDic.ContainsKey(unit) ? (InputFrameData) null : VirtualInputManager._inputBufferDic[unit].TakeInputFrameData();
  }

  public static void CaptureFireDataWithEntity(string id, Vector3 pos)
  {
    int num = RoomManagerDemo.IsInRoom ? 1 : 0;
  }

  public static void CaptureFireData(Vector3 pos, Vector3 rot)
  {
    if (!RoomManagerDemo.IsInRoom)
      return;
    VirtualInputManager.tempInput.firePosition = pos;
    VirtualInputManager.tempInput.fireRotation = rot;
  }

  public static void SendMyInputData()
  {
    if (!(bool) (UnityEngine.Object) Singleton<CharacterManager>.instance.CharacterObj || Singleton<CharacterManager>.instance.Character.IsDead)
      return;
    Singleton<CharacterManager>.instance.CharacterObj.PlayerInput.CaptureFrameInput(VirtualInputManager.tempInput);
    VirtualInputManager.tempInput.playerPos = Singleton<CharacterManager>.instance.CharacterObj.transform.position;
    VirtualInputManager.tempInput.playerRot = Singleton<CharacterManager>.instance.CharacterObj.transform.rotation.eulerAngles;
    VirtualInputManager.tempInput.networkedId = Singleton<RoomManagerDemo>.instance.myNetworkedId;
    if ((VirtualInputManager.first20Frame > 0 ? 1 : (!VirtualInputManager.tempInput.IsSame(VirtualInputManager.lastInput) ? 1 : 0)) == 0)
      return;
    RoomManagerDemo.SendActionSubMsg<CS_InputData>(InputFrameData.ToPb(VirtualInputManager.tempInput, VirtualInputManager._inputDataToSend));
    VirtualInputManager.tempInput.DeepCopy(VirtualInputManager.lastInput);
    if (VirtualInputManager.first20Frame <= 0)
      return;
    --VirtualInputManager.first20Frame;
  }

  private static void UpdatePlayerInput()
  {
    foreach (KeyValuePair<PlayerTeam, InputBuffer> keyValuePair in VirtualInputManager._inputBufferDic)
    {
      PlayerTeam playerTeam;
      InputBuffer inputBuffer;
      keyValuePair.Deconstruct(out playerTeam, out inputBuffer);
      PlayerTeam unit = playerTeam;
      InputFrameData inputFrameData = VirtualInputManager.GetInputFrameData(unit);
      if (unit != null && !((UnityEngine.Object) unit.GetInput() == (UnityEngine.Object) null) && !unit.IsDead())
      {
        unit.GetInput().Take(inputFrameData);
        unit.TryInitBornPos();
        if (!InputFrameData.IsDefault(inputFrameData))
          unit.CurPlayer?.playerUnitPosFixer?.SetData(inputFrameData);
        unit.CurPlayer?.TryFixRot();
        unit.SetLastFramePos(inputFrameData.playerPos, inputFrameData.playerRot);
      }
    }
  }

  private static void ApplyCamData()
  {
    foreach (KeyValuePair<PlayerTeam, InputBuffer> keyValuePair in VirtualInputManager._inputBufferDic)
    {
      PlayerTeam playerTeam1;
      InputBuffer inputBuffer;
      keyValuePair.Deconstruct(out playerTeam1, out inputBuffer);
      PlayerTeam playerTeam2 = playerTeam1;
      if (playerTeam2 != null && !((UnityEngine.Object) playerTeam2.GetInput() == (UnityEngine.Object) null))
      {
        PlayerUnit curPlayer = playerTeam2.CurPlayer;
        if (curPlayer == null)
          break;
        Vector3 pos;
        Vector3 rot;
        curPlayer.input.GetCamPosition(out pos, out rot);
        if (pos != new Vector3() && (bool) (UnityEngine.Object) curPlayer.beObject)
          curPlayer.beObject.CharacterLocomotion.LookSource.Transform.position = curPlayer.beObject.transform.position + pos;
        if (rot != new Vector3() && (bool) (UnityEngine.Object) curPlayer.beObject)
          curPlayer.beObject.CharacterLocomotion.LookSource.Transform.eulerAngles = rot;
      }
    }
  }

  public static bool TakeBtnState(string key, out VirtualInputManager.BtnState value)
  {
    VirtualInputManager.BtnState btnState;
    if (!VirtualInputManager.btnTemp.TryGetValue(key, out btnState))
    {
      value = new VirtualInputManager.BtnState();
      return false;
    }
    value = btnState;
    btnState.dirty = false;
    VirtualInputManager.btnTemp[key] = btnState;
    return true;
  }

  public static void Update()
  {
    if ((UnityEngine.Object) CF2Input.activeRig == (UnityEngine.Object) null || CF2Input.activeRig.axes == null || CF2Input.activeRig.axes.list == null)
      return;
    List<InputRig.AxisConfig> list = CF2Input.activeRig.axes.list;
    for (int index = 0; index < list.Count; ++index)
    {
      InputRig.AxisConfig axisConfig = list[index];
      VirtualInputManager.BtnState btnState1;
      if (axisConfig != null)
      {
        if (axisConfig.GetButton())
        {
          VirtualInputManager.BtnState btnState2;
          if (!VirtualInputManager.btnTemp.TryGetValue(axisConfig.name, out btnState2))
          {
            Dictionary<string, VirtualInputManager.BtnState> btnTemp = VirtualInputManager.btnTemp;
            string name = axisConfig.name;
            btnState1 = new VirtualInputManager.BtnState();
            btnState1.down = true;
            btnState1.dirty = true;
            VirtualInputManager.BtnState btnState3 = btnState1;
            btnTemp[name] = btnState3;
          }
          else if (!btnState2.down)
          {
            Dictionary<string, VirtualInputManager.BtnState> btnTemp = VirtualInputManager.btnTemp;
            string name = axisConfig.name;
            btnState1 = new VirtualInputManager.BtnState();
            btnState1.down = true;
            btnState1.dirty = true;
            VirtualInputManager.BtnState btnState4 = btnState1;
            btnTemp[name] = btnState4;
          }
        }
        else
        {
          VirtualInputManager.BtnState btnState5;
          if (!VirtualInputManager.btnTemp.TryGetValue(axisConfig.name, out btnState5))
          {
            Dictionary<string, VirtualInputManager.BtnState> btnTemp = VirtualInputManager.btnTemp;
            string name = axisConfig.name;
            btnState1 = new VirtualInputManager.BtnState();
            btnState1.down = false;
            btnState1.dirty = false;
            VirtualInputManager.BtnState btnState6 = btnState1;
            btnTemp[name] = btnState6;
          }
          else if (btnState5.down)
          {
            btnState5.dirty = false;
            Dictionary<string, VirtualInputManager.BtnState> btnTemp = VirtualInputManager.btnTemp;
            string name = axisConfig.name;
            btnState1 = new VirtualInputManager.BtnState();
            btnState1.down = false;
            btnState1.dirty = true;
            VirtualInputManager.BtnState btnState7 = btnState1;
            btnTemp[name] = btnState7;
          }
        }
      }
    }
  }

  public static void SendBattleInput()
  {
    if (!Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle)
      return;
    if (VirtualInputManager.tempInput == null)
      VirtualInputManager.tempInput = new InputFrameData();
    VirtualInputManager.UpdatePlayerInput();
    VirtualInputManager.ApplyCamData();
    VirtualInputManager.SendMyInputData();
    foreach (KeyValuePair<PlayerTeam, InputBuffer> keyValuePair in VirtualInputManager._inputBufferDic)
    {
      keyValuePair.Value.LogBuffer();
      keyValuePair.Value.TrySpeedUp();
    }
  }

  public struct BtnState
  {
    public bool down;
    public bool dirty;
  }
}
