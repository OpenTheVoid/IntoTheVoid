// Decompiled with JetBrains decompiler
// Type: Protos.WeaponSwitchAttachmentResponse
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class WeaponSwitchAttachmentResponse : 
  IMessage<WeaponSwitchAttachmentResponse>,
  IMessage,
  IEquatable<WeaponSwitchAttachmentResponse>,
  IDeepCloneable<WeaponSwitchAttachmentResponse>
{
  private static readonly MessageParser<WeaponSwitchAttachmentResponse> _parser = new MessageParser<WeaponSwitchAttachmentResponse>((Func<WeaponSwitchAttachmentResponse>) (() => new WeaponSwitchAttachmentResponse()));
  private UnknownFieldSet _unknownFields;
  public const int WeaponFieldNumber = 1;
  private WeaponPackItem weapon_;
  public const int SeqIDFieldNumber = 2;
  private int seqID_;

  [DebuggerNonUserCode]
  public static MessageParser<WeaponSwitchAttachmentResponse> Parser
  {
    get => WeaponSwitchAttachmentResponse._parser;
  }

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => ScienceReflection.Descriptor.MessageTypes[13];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => WeaponSwitchAttachmentResponse.Descriptor;
  }

  [DebuggerNonUserCode]
  public WeaponSwitchAttachmentResponse()
  {
  }

  [DebuggerNonUserCode]
  public WeaponSwitchAttachmentResponse(WeaponSwitchAttachmentResponse other)
    : this()
  {
    this.weapon_ = other.weapon_ != null ? other.weapon_.Clone() : (WeaponPackItem) null;
    this.seqID_ = other.seqID_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public WeaponSwitchAttachmentResponse Clone() => new WeaponSwitchAttachmentResponse(this);

  [DebuggerNonUserCode]
  public WeaponPackItem Weapon
  {
    get => this.weapon_;
    set => this.weapon_ = value;
  }

  [DebuggerNonUserCode]
  public int SeqID
  {
    get => this.seqID_;
    set => this.seqID_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as WeaponSwitchAttachmentResponse);

  [DebuggerNonUserCode]
  public bool Equals(WeaponSwitchAttachmentResponse other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return object.Equals((object) this.Weapon, (object) other.Weapon) && this.SeqID == other.SeqID && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.weapon_ != null)
      hashCode ^= this.Weapon.GetHashCode();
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
    if (this.SeqID != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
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
    if (this.SeqID != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.SeqID);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(WeaponSwitchAttachmentResponse other)
  {
    if (other == null)
      return;
    if (other.weapon_ != null)
    {
      if (this.weapon_ == null)
        this.Weapon = new WeaponPackItem();
      this.Weapon.MergeFrom(other.Weapon);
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
        case 16 /*0x10*/:
          this.SeqID = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
