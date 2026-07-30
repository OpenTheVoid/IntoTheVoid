// Decompiled with JetBrains decompiler
// Type: Protos.CS_CreateAlliedEntity
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class CS_CreateAlliedEntity : 
  IMessage<CS_CreateAlliedEntity>,
  IMessage,
  IEquatable<CS_CreateAlliedEntity>,
  IDeepCloneable<CS_CreateAlliedEntity>
{
  private static readonly MessageParser<CS_CreateAlliedEntity> _parser = new MessageParser<CS_CreateAlliedEntity>((Func<CS_CreateAlliedEntity>) (() => new CS_CreateAlliedEntity()));
  private UnknownFieldSet _unknownFields;
  public const int CreatorNetIdFieldNumber = 1;
  private int creatorNetId_;
  public const int AlliedEntityIdFieldNumber = 2;
  private int alliedEntityId_;

  [DebuggerNonUserCode]
  public static MessageParser<CS_CreateAlliedEntity> Parser => CS_CreateAlliedEntity._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[43];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => CS_CreateAlliedEntity.Descriptor;
  }

  [DebuggerNonUserCode]
  public CS_CreateAlliedEntity()
  {
  }

  [DebuggerNonUserCode]
  public CS_CreateAlliedEntity(CS_CreateAlliedEntity other)
    : this()
  {
    this.creatorNetId_ = other.creatorNetId_;
    this.alliedEntityId_ = other.alliedEntityId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public CS_CreateAlliedEntity Clone() => new CS_CreateAlliedEntity(this);

  [DebuggerNonUserCode]
  public int CreatorNetId
  {
    get => this.creatorNetId_;
    set => this.creatorNetId_ = value;
  }

  [DebuggerNonUserCode]
  public int AlliedEntityId
  {
    get => this.alliedEntityId_;
    set => this.alliedEntityId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as CS_CreateAlliedEntity);

  [DebuggerNonUserCode]
  public bool Equals(CS_CreateAlliedEntity other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.CreatorNetId == other.CreatorNetId && this.AlliedEntityId == other.AlliedEntityId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.CreatorNetId != 0)
    {
      int num2 = hashCode1;
      num1 = this.CreatorNetId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.AlliedEntityId != 0)
    {
      int num3 = hashCode1;
      num1 = this.AlliedEntityId;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this._unknownFields != null)
      hashCode1 ^= this._unknownFields.GetHashCode();
    return hashCode1;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.CreatorNetId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.CreatorNetId);
    }
    if (this.AlliedEntityId != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.AlliedEntityId);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.CreatorNetId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CreatorNetId);
    if (this.AlliedEntityId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.AlliedEntityId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CS_CreateAlliedEntity other)
  {
    if (other == null)
      return;
    if (other.CreatorNetId != 0)
      this.CreatorNetId = other.CreatorNetId;
    if (other.AlliedEntityId != 0)
      this.AlliedEntityId = other.AlliedEntityId;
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
          this.CreatorNetId = input.ReadInt32();
          continue;
        case 16 /*0x10*/:
          this.AlliedEntityId = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
