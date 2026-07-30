// Decompiled with JetBrains decompiler
// Type: Protos.CS_InputData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;
using System.Collections.Generic;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_InputData : 
  IMessage<CS_InputData>,
  IMessage,
  IEquatable<CS_InputData>,
  IDeepCloneable<CS_InputData>
{
  private static readonly MessageParser<CS_InputData> _parser = new MessageParser<CS_InputData>((Func<CS_InputData>) (() => new CS_InputData()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int HorsFieldNumber = 2;
  private float hors_;
  public const int VersFieldNumber = 3;
  private float vers_;
  public const int MouseXFieldNumber = 4;
  private float mouseX_;
  public const int MouseYFieldNumber = 5;
  private float mouseY_;
  public const int LookVectorFieldNumber = 6;
  private v3 lookVector_;
  public const int FirePositionFieldNumber = 7;
  private v3 firePosition_;
  public const int FireRotationFieldNumber = 8;
  private v3 fireRotation_;
  public const int ButtonStateFieldNumber = 9;
  private static readonly MapField<string, int>.Codec _map_buttonState_codec = new MapField<string, int>.Codec(FieldCodec.ForString(10U, ""), FieldCodec.ForInt32(16U /*0x10*/, 0), 74U);
  private readonly MapField<string, int> buttonState_ = new MapField<string, int>();
  public const int CamLocalPosFieldNumber = 10;
  private v3 camLocalPos_;
  public const int CamRotFieldNumber = 11;
  private v3 camRot_;
  public const int CrossHairDirFieldNumber = 12;
  private v3 crossHairDir_;
  public const int PlayerPosFieldNumber = 13;
  private v3 playerPos_;
  public const int PlayerRotFieldNumber = 14;
  private v3 playerRot_;
  public const int AutoFireStateFieldNumber = 15;
  private bool autoFireState_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_InputData> Parser => CS_InputData._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[10];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_InputData.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_InputData()
  {
  }

  [DebuggerNonUserCode]
  public CS_InputData(CS_InputData other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.hors_ = other.hors_;
    this.vers_ = other.vers_;
    this.mouseX_ = other.mouseX_;
    this.mouseY_ = other.mouseY_;
    this.lookVector_ = other.lookVector_ != null ? other.lookVector_.Clone() : (v3) null;
    this.firePosition_ = other.firePosition_ != null ? other.firePosition_.Clone() : (v3) null;
    this.fireRotation_ = other.fireRotation_ != null ? other.fireRotation_.Clone() : (v3) null;
    this.buttonState_ = other.buttonState_.Clone();
    this.camLocalPos_ = other.camLocalPos_ != null ? other.camLocalPos_.Clone() : (v3) null;
    this.camRot_ = other.camRot_ != null ? other.camRot_.Clone() : (v3) null;
    this.crossHairDir_ = other.crossHairDir_ != null ? other.crossHairDir_.Clone() : (v3) null;
    this.playerPos_ = other.playerPos_ != null ? other.playerPos_.Clone() : (v3) null;
    this.playerRot_ = other.playerRot_ != null ? other.playerRot_.Clone() : (v3) null;
    this.autoFireState_ = other.autoFireState_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_InputData Clone() => new CS_InputData(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public float Hors
  {
    get => this.hors_;
    set => this.hors_ = value;
  }

  [DebuggerNonUserCode]
  public float Vers
  {
    get => this.vers_;
    set => this.vers_ = value;
  }

  [DebuggerNonUserCode]
  public float MouseX
  {
    get => this.mouseX_;
    set => this.mouseX_ = value;
  }

  [DebuggerNonUserCode]
  public float MouseY
  {
    get => this.mouseY_;
    set => this.mouseY_ = value;
  }

  [DebuggerNonUserCode]
  public v3 LookVector
  {
    get => this.lookVector_;
    set => this.lookVector_ = value;
  }

  [DebuggerNonUserCode]
  public v3 FirePosition
  {
    get => this.firePosition_;
    set => this.firePosition_ = value;
  }

  [DebuggerNonUserCode]
  public v3 FireRotation
  {
    get => this.fireRotation_;
    set => this.fireRotation_ = value;
  }

  [DebuggerNonUserCode]
  public MapField<string, int> ButtonState => this.buttonState_;

  [DebuggerNonUserCode]
  public v3 CamLocalPos
  {
    get => this.camLocalPos_;
    set => this.camLocalPos_ = value;
  }

  [DebuggerNonUserCode]
  public v3 CamRot
  {
    get => this.camRot_;
    set => this.camRot_ = value;
  }

  [DebuggerNonUserCode]
  public v3 CrossHairDir
  {
    get => this.crossHairDir_;
    set => this.crossHairDir_ = value;
  }

  [DebuggerNonUserCode]
  public v3 PlayerPos
  {
    get => this.playerPos_;
    set => this.playerPos_ = value;
  }

  [DebuggerNonUserCode]
  public v3 PlayerRot
  {
    get => this.playerRot_;
    set => this.playerRot_ = value;
  }

  [DebuggerNonUserCode]
  public bool AutoFireState
  {
    get => this.autoFireState_;
    set => this.autoFireState_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_InputData);

  [DebuggerNonUserCode]
  public bool Equals(CS_InputData other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Hors, other.Hors) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.Vers, other.Vers) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.MouseX, other.MouseX) && ProtobufEqualityComparers.BitwiseSingleEqualityComparer.Equals(this.MouseY, other.MouseY) && object.Equals((object) this.LookVector, (object) other.LookVector) && object.Equals((object) this.FirePosition, (object) other.FirePosition) && object.Equals((object) this.FireRotation, (object) other.FireRotation) && this.ButtonState.Equals(other.ButtonState) && object.Equals((object) this.CamLocalPos, (object) other.CamLocalPos) && object.Equals((object) this.CamRot, (object) other.CamRot) && object.Equals((object) this.CrossHairDir, (object) other.CrossHairDir) && object.Equals((object) this.PlayerPos, (object) other.PlayerPos) && object.Equals((object) this.PlayerRot, (object) other.PlayerRot) && this.AutoFireState == other.AutoFireState && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int num = 1;
    if (this.NetworkedId != 0)
      num ^= this.NetworkedId.GetHashCode();
    if ((double) this.Hors != 0.0)
      num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Hors);
    if ((double) this.Vers != 0.0)
      num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.Vers);
    if ((double) this.MouseX != 0.0)
      num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.MouseX);
    if ((double) this.MouseY != 0.0)
      num ^= ProtobufEqualityComparers.BitwiseSingleEqualityComparer.GetHashCode(this.MouseY);
    if (this.lookVector_ != null)
      num ^= this.LookVector.GetHashCode();
    if (this.firePosition_ != null)
      num ^= this.FirePosition.GetHashCode();
    if (this.fireRotation_ != null)
      num ^= this.FireRotation.GetHashCode();
    int hashCode = num ^ this.ButtonState.GetHashCode();
    if (this.camLocalPos_ != null)
      hashCode ^= this.CamLocalPos.GetHashCode();
    if (this.camRot_ != null)
      hashCode ^= this.CamRot.GetHashCode();
    if (this.crossHairDir_ != null)
      hashCode ^= this.CrossHairDir.GetHashCode();
    if (this.playerPos_ != null)
      hashCode ^= this.PlayerPos.GetHashCode();
    if (this.playerRot_ != null)
      hashCode ^= this.PlayerRot.GetHashCode();
    if (this.AutoFireState)
      hashCode ^= this.AutoFireState.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
    }
    if ((double) this.Hors != 0.0)
    {
      output.WriteRawTag((byte) 21);
      output.WriteFloat(this.Hors);
    }
    if ((double) this.Vers != 0.0)
    {
      output.WriteRawTag((byte) 29);
      output.WriteFloat(this.Vers);
    }
    if ((double) this.MouseX != 0.0)
    {
      output.WriteRawTag((byte) 37);
      output.WriteFloat(this.MouseX);
    }
    if ((double) this.MouseY != 0.0)
    {
      output.WriteRawTag((byte) 45);
      output.WriteFloat(this.MouseY);
    }
    if (this.lookVector_ != null)
    {
      output.WriteRawTag((byte) 50);
      output.WriteMessage((IMessage) this.LookVector);
    }
    if (this.firePosition_ != null)
    {
      output.WriteRawTag((byte) 58);
      output.WriteMessage((IMessage) this.FirePosition);
    }
    if (this.fireRotation_ != null)
    {
      output.WriteRawTag((byte) 66);
      output.WriteMessage((IMessage) this.FireRotation);
    }
    this.buttonState_.WriteTo(output, CS_InputData._map_buttonState_codec);
    if (this.camLocalPos_ != null)
    {
      output.WriteRawTag((byte) 82);
      output.WriteMessage((IMessage) this.CamLocalPos);
    }
    if (this.camRot_ != null)
    {
      output.WriteRawTag((byte) 90);
      output.WriteMessage((IMessage) this.CamRot);
    }
    if (this.crossHairDir_ != null)
    {
      output.WriteRawTag((byte) 98);
      output.WriteMessage((IMessage) this.CrossHairDir);
    }
    if (this.playerPos_ != null)
    {
      output.WriteRawTag((byte) 106);
      output.WriteMessage((IMessage) this.PlayerPos);
    }
    if (this.playerRot_ != null)
    {
      output.WriteRawTag((byte) 114);
      output.WriteMessage((IMessage) this.PlayerRot);
    }
    if (this.AutoFireState)
    {
      output.WriteRawTag((byte) 120);
      output.WriteBool(this.AutoFireState);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int num = 0;
    if (this.NetworkedId != 0)
      num += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    if ((double) this.Hors != 0.0)
      num += 5;
    if ((double) this.Vers != 0.0)
      num += 5;
    if ((double) this.MouseX != 0.0)
      num += 5;
    if ((double) this.MouseY != 0.0)
      num += 5;
    if (this.lookVector_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.LookVector);
    if (this.firePosition_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.FirePosition);
    if (this.fireRotation_ != null)
      num += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.FireRotation);
    int size = num + this.buttonState_.CalculateSize(CS_InputData._map_buttonState_codec);
    if (this.camLocalPos_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.CamLocalPos);
    if (this.camRot_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.CamRot);
    if (this.crossHairDir_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.CrossHairDir);
    if (this.playerPos_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.PlayerPos);
    if (this.playerRot_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.PlayerRot);
    if (this.AutoFireState)
      size += 2;
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_InputData other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    if ((double) other.Hors != 0.0)
      this.Hors = other.Hors;
    if ((double) other.Vers != 0.0)
      this.Vers = other.Vers;
    if ((double) other.MouseX != 0.0)
      this.MouseX = other.MouseX;
    if ((double) other.MouseY != 0.0)
      this.MouseY = other.MouseY;
    if (other.lookVector_ != null)
    {
      if (this.lookVector_ == null)
        this.LookVector = new v3();
      this.LookVector.MergeFrom(other.LookVector);
    }
    if (other.firePosition_ != null)
    {
      if (this.firePosition_ == null)
        this.FirePosition = new v3();
      this.FirePosition.MergeFrom(other.FirePosition);
    }
    if (other.fireRotation_ != null)
    {
      if (this.fireRotation_ == null)
        this.FireRotation = new v3();
      this.FireRotation.MergeFrom(other.FireRotation);
    }
    this.buttonState_.Add((IDictionary<string, int>) other.buttonState_);
    if (other.camLocalPos_ != null)
    {
      if (this.camLocalPos_ == null)
        this.CamLocalPos = new v3();
      this.CamLocalPos.MergeFrom(other.CamLocalPos);
    }
    if (other.camRot_ != null)
    {
      if (this.camRot_ == null)
        this.CamRot = new v3();
      this.CamRot.MergeFrom(other.CamRot);
    }
    if (other.crossHairDir_ != null)
    {
      if (this.crossHairDir_ == null)
        this.CrossHairDir = new v3();
      this.CrossHairDir.MergeFrom(other.CrossHairDir);
    }
    if (other.playerPos_ != null)
    {
      if (this.playerPos_ == null)
        this.PlayerPos = new v3();
      this.PlayerPos.MergeFrom(other.PlayerPos);
    }
    if (other.playerRot_ != null)
    {
      if (this.playerRot_ == null)
        this.PlayerRot = new v3();
      this.PlayerRot.MergeFrom(other.PlayerRot);
    }
    if (other.AutoFireState)
      this.AutoFireState = other.AutoFireState;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      switch (num)
      {
        case 8:
          this.NetworkedId = input.ReadInt32();
          continue;
        case 21:
          this.Hors = input.ReadFloat();
          continue;
        case 29:
          this.Vers = input.ReadFloat();
          continue;
        case 37:
          this.MouseX = input.ReadFloat();
          continue;
        case 45:
          this.MouseY = input.ReadFloat();
          continue;
        case 50:
          if (this.lookVector_ == null)
            this.LookVector = new v3();
          input.ReadMessage((IMessage) this.LookVector);
          continue;
        case 58:
          if (this.firePosition_ == null)
            this.FirePosition = new v3();
          input.ReadMessage((IMessage) this.FirePosition);
          continue;
        case 66:
          if (this.fireRotation_ == null)
            this.FireRotation = new v3();
          input.ReadMessage((IMessage) this.FireRotation);
          continue;
        case 74:
          this.buttonState_.AddEntriesFrom(input, CS_InputData._map_buttonState_codec);
          continue;
        case 82:
          if (this.camLocalPos_ == null)
            this.CamLocalPos = new v3();
          input.ReadMessage((IMessage) this.CamLocalPos);
          continue;
        case 90:
          if (this.camRot_ == null)
            this.CamRot = new v3();
          input.ReadMessage((IMessage) this.CamRot);
          continue;
        case 98:
          if (this.crossHairDir_ == null)
            this.CrossHairDir = new v3();
          input.ReadMessage((IMessage) this.CrossHairDir);
          continue;
        case 106:
          if (this.playerPos_ == null)
            this.PlayerPos = new v3();
          input.ReadMessage((IMessage) this.PlayerPos);
          continue;
        case 114:
          if (this.playerRot_ == null)
            this.PlayerRot = new v3();
          input.ReadMessage((IMessage) this.PlayerRot);
          continue;
        case 120:
          this.AutoFireState = input.ReadBool();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
