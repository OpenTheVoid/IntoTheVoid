// Decompiled with JetBrains decompiler
// Type: Protos.WeaponSlotActiveResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class WeaponSlotActiveResponse : 
  IMessage<WeaponSlotActiveResponse>,
  IMessage,
  IEquatable<WeaponSlotActiveResponse>,
  IDeepCloneable<WeaponSlotActiveResponse>
{
  private static readonly MessageParser<WeaponSlotActiveResponse> _parser = new MessageParser<WeaponSlotActiveResponse>((Func<WeaponSlotActiveResponse>) (() => new WeaponSlotActiveResponse()));
  private UnknownFieldSet _unknownFields;
  public const int WeaponFieldNumber = 1;
  private WeaponPackItem weapon_;
  public const int UpdateInfoFieldNumber = 2;
  private UpdateInfo updateInfo_;
  public const int SeqIDFieldNumber = 3;
  private int seqID_;

  [DebuggerNonUserCode]
  public static MessageParser<WeaponSlotActiveResponse> Parser => WeaponSlotActiveResponse._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ScienceReflection.Descriptor.MessageTypes[11];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WeaponSlotActiveResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public WeaponSlotActiveResponse()
  {
  }

  [DebuggerNonUserCode]
  public WeaponSlotActiveResponse(WeaponSlotActiveResponse other)
    : this()
  {
    this.weapon_ = other.weapon_ != null ? other.weapon_.Clone() : (WeaponPackItem) null;
    this.updateInfo_ = other.updateInfo_ != null ? other.updateInfo_.Clone() : (UpdateInfo) null;
    this.seqID_ = other.seqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WeaponSlotActiveResponse Clone() => new WeaponSlotActiveResponse(this);

  [DebuggerNonUserCode]
  public WeaponPackItem Weapon
  {
    get => this.weapon_;
    set => this.weapon_ = value;
  }

  [DebuggerNonUserCode]
  public UpdateInfo UpdateInfo
  {
    get => this.updateInfo_;
    set => this.updateInfo_ = value;
  }

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as WeaponSlotActiveResponse);

  [DebuggerNonUserCode]
  public bool Equals(WeaponSlotActiveResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Weapon, (object) other.Weapon) && object.Equals((object) this.UpdateInfo, (object) other.UpdateInfo) && this.SeqID == other.SeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.weapon_ != null)
      hashCode ^= this.Weapon.GetHashCode();
    if (this.updateInfo_ != null)
      hashCode ^= this.UpdateInfo.GetHashCode();
    if (this.SeqID != 0)
      hashCode ^= this.SeqID.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.weapon_ != null)
    {
      output.WriteRawTag((byte) 10);
      output.WriteMessage((IMessage) this.Weapon);
    }
    if (this.updateInfo_ != null)
    {
      output.WriteRawTag((byte) 18);
      output.WriteMessage((IMessage) this.UpdateInfo);
    }
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.SeqID);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.weapon_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.Weapon);
    if (this.updateInfo_ != null)
      size += 1 + CodedOutputStream.ComputeMessageSize((IMessage) this.UpdateInfo);
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(WeaponSlotActiveResponse other)
  {
    if (other == null)
      return;
    if (other.weapon_ != null)
    {
      if (this.weapon_ == null)
        this.Weapon = new WeaponPackItem();
      this.Weapon.MergeFrom(other.Weapon);
    }
    if (other.updateInfo_ != null)
    {
      if (this.updateInfo_ == null)
        this.UpdateInfo = new UpdateInfo();
      this.UpdateInfo.MergeFrom(other.UpdateInfo);
    }
    if (other.SeqID != 0)
      this.SeqID = other.SeqID;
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
          if (this.weapon_ == null)
            this.Weapon = new WeaponPackItem();
          input.ReadMessage((IMessage) this.Weapon);
          continue;
        case 18:
          if (this.updateInfo_ == null)
            this.UpdateInfo = new UpdateInfo();
          input.ReadMessage((IMessage) this.UpdateInfo);
          continue;
        case 24:
          this.SeqID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
