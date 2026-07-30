// Decompiled with JetBrains decompiler
// Type: Protos.CalledUserInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CalledUserInfo : 
  IMessage<CalledUserInfo>,
  IMessage,
  IEquatable<CalledUserInfo>,
  IDeepCloneable<CalledUserInfo>
{
  private static readonly MessageParser<CalledUserInfo> _parser = new MessageParser<CalledUserInfo>((Func<CalledUserInfo>) (() => new CalledUserInfo()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int NickNameFieldNumber = 2;
  private string nickName_ = "";
  public const int IconFieldNumber = 3;
  private string icon_ = "";
  public const int ActiveProgressFieldNumber = 4;
  private int activeProgress_;
  public const int PickRewardFieldNumber = 5;
  private int pickReward_;

  [DebuggerNonUserCode]
  public static MessageParser<CalledUserInfo> Parser => CalledUserInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ConveneReflection.Descriptor.MessageTypes[1];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CalledUserInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public CalledUserInfo()
  {
  }

  [DebuggerNonUserCode]
  public CalledUserInfo(CalledUserInfo other)
    : this()
  {
    this.uID_ = other.uID_;
    this.nickName_ = other.nickName_;
    this.icon_ = other.icon_;
    this.activeProgress_ = other.activeProgress_;
    this.pickReward_ = other.pickReward_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CalledUserInfo Clone() => new CalledUserInfo(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string NickName
  {
    get => this.nickName_;
    set => this.nickName_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public string Icon
  {
    get => this.icon_;
    set => this.icon_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int ActiveProgress
  {
    get => this.activeProgress_;
    set => this.activeProgress_ = value;
  }

  [DebuggerNonUserCode]
  public int PickReward
  {
    get => this.pickReward_;
    set => this.pickReward_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CalledUserInfo);

  [DebuggerNonUserCode]
  public bool Equals(CalledUserInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && !(this.NickName != other.NickName) && !(this.Icon != other.Icon) && this.ActiveProgress == other.ActiveProgress && this.PickReward == other.PickReward && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this.NickName.Length != 0)
      hashCode ^= this.NickName.GetHashCode();
    if (this.Icon.Length != 0)
      hashCode ^= this.Icon.GetHashCode();
    if (this.ActiveProgress != 0)
      hashCode ^= this.ActiveProgress.GetHashCode();
    if (this.PickReward != 0)
      hashCode ^= this.PickReward.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.UID.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.UID);
    }
    if (this.NickName.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.NickName);
    }
    if (this.Icon.Length != 0)
    {
      output.WriteRawTag((byte) 26);
      output.WriteString(this.Icon);
    }
    if (this.ActiveProgress != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.ActiveProgress);
    }
    if (this.PickReward != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.PickReward);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.UID.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.UID);
    if (this.NickName.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.NickName);
    if (this.Icon.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.Icon);
    if (this.ActiveProgress != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.ActiveProgress);
    if (this.PickReward != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.PickReward);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CalledUserInfo other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.NickName.Length != 0)
      this.NickName = other.NickName;
    if (other.Icon.Length != 0)
      this.Icon = other.Icon;
    if (other.ActiveProgress != 0)
      this.ActiveProgress = other.ActiveProgress;
    if (other.PickReward != 0)
      this.PickReward = other.PickReward;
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
        case 10:
          this.UID = input.ReadString();
          continue;
        case 18:
          this.NickName = input.ReadString();
          continue;
        case 26:
          this.Icon = input.ReadString();
          continue;
        case 32 /*0x20*/:
          this.ActiveProgress = input.ReadInt32();
          continue;
        case 40:
          this.PickReward = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
