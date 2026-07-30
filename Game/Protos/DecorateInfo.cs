// Decompiled with JetBrains decompiler
// Type: Protos.DecorateInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class DecorateInfo : 
  IMessage<DecorateInfo>,
  IMessage,
  IEquatable<DecorateInfo>,
  IDeepCloneable<DecorateInfo>
{
  private static readonly MessageParser<DecorateInfo> _parser = new MessageParser<DecorateInfo>((Func<DecorateInfo>) (() => new DecorateInfo()));
  private UnknownFieldSet _unknownFields;
  public const int UIDFieldNumber = 1;
  private string uID_ = "";
  public const int IdFieldNumber = 2;
  private int id_;
  public const int BelongTagFieldNumber = 3;
  private int belongTag_;

  [DebuggerNonUserCode]
  public static MessageParser<DecorateInfo> Parser => DecorateInfo._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => DecorateReflection.Descriptor.MessageTypes[0];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => DecorateInfo.Descriptor;
  }

  [DebuggerNonUserCode]
  public DecorateInfo()
  {
  }

  [DebuggerNonUserCode]
  public DecorateInfo(DecorateInfo other)
    : this()
  {
    this.uID_ = other.uID_;
    this.id_ = other.id_;
    this.belongTag_ = other.belongTag_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public DecorateInfo Clone() => new DecorateInfo(this);

  [DebuggerNonUserCode]
  public string UID
  {
    get => this.uID_;
    set => this.uID_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int Id
  {
    get => this.id_;
    set => this.id_ = value;
  }

  [DebuggerNonUserCode]
  public int BelongTag
  {
    get => this.belongTag_;
    set => this.belongTag_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as DecorateInfo);

  [DebuggerNonUserCode]
  public bool Equals(DecorateInfo other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.UID != other.UID) && this.Id == other.Id && this.BelongTag == other.BelongTag && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.UID.Length != 0)
      hashCode ^= this.UID.GetHashCode();
    if (this.Id != 0)
      hashCode ^= this.Id.GetHashCode();
    if (this.BelongTag != 0)
      hashCode ^= this.BelongTag.GetHashCode();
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
    if (this.Id != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.Id);
    }
    if (this.BelongTag != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.BelongTag);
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
    if (this.Id != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Id);
    if (this.BelongTag != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BelongTag);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(DecorateInfo other)
  {
    if (other == null)
      return;
    if (other.UID.Length != 0)
      this.UID = other.UID;
    if (other.Id != 0)
      this.Id = other.Id;
    if (other.BelongTag != 0)
      this.BelongTag = other.BelongTag;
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
        case 16 /*0x10*/:
          this.Id = input.ReadInt32();
          continue;
        case 24:
          this.BelongTag = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
