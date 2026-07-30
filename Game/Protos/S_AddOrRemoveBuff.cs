// Decompiled with JetBrains decompiler
// Type: Protos.S_AddOrRemoveBuff
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_AddOrRemoveBuff : 
  IMessage<S_AddOrRemoveBuff>,
  IMessage,
  IEquatable<S_AddOrRemoveBuff>,
  IDeepCloneable<S_AddOrRemoveBuff>
{
  private static readonly MessageParser<S_AddOrRemoveBuff> _parser = new MessageParser<S_AddOrRemoveBuff>((Func<S_AddOrRemoveBuff>) (() => new S_AddOrRemoveBuff()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int BuffIdFieldNumber = 2;
  private int buffId_;
  public const int TypeFieldNumber = 3;
  private int type_;
  public const int LayerFieldNumber = 4;
  private int layer_;
  public const int CreatorNetIdFieldNumber = 5;
  private int creatorNetId_;

  [DebuggerNonUserCode]
  public static MessageParser<S_AddOrRemoveBuff> Parser => S_AddOrRemoveBuff._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[21];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_AddOrRemoveBuff.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_AddOrRemoveBuff()
  {
  }

  [DebuggerNonUserCode]
  public S_AddOrRemoveBuff(S_AddOrRemoveBuff other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.buffId_ = other.buffId_;
    this.type_ = other.type_;
    this.layer_ = other.layer_;
    this.creatorNetId_ = other.creatorNetId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_AddOrRemoveBuff Clone() => new S_AddOrRemoveBuff(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public int BuffId
  {
    get => this.buffId_;
    set => this.buffId_ = value;
  }

  [DebuggerNonUserCode]
  public int Type
  {
    get => this.type_;
    set => this.type_ = value;
  }

  [DebuggerNonUserCode]
  public int Layer
  {
    get => this.layer_;
    set => this.layer_ = value;
  }

  [DebuggerNonUserCode]
  public int CreatorNetId
  {
    get => this.creatorNetId_;
    set => this.creatorNetId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_AddOrRemoveBuff);

  [DebuggerNonUserCode]
  public bool Equals(S_AddOrRemoveBuff other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && this.BuffId == other.BuffId && this.Type == other.Type && this.Layer == other.Layer && this.CreatorNetId == other.CreatorNetId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode1 = 1;
    int num1;
    if (this.NetworkedId != 0)
    {
      int num2 = hashCode1;
      num1 = this.NetworkedId;
      int hashCode2 = num1.GetHashCode();
      hashCode1 = num2 ^ hashCode2;
    }
    if (this.BuffId != 0)
    {
      int num3 = hashCode1;
      num1 = this.BuffId;
      int hashCode3 = num1.GetHashCode();
      hashCode1 = num3 ^ hashCode3;
    }
    if (this.Type != 0)
    {
      int num4 = hashCode1;
      num1 = this.Type;
      int hashCode4 = num1.GetHashCode();
      hashCode1 = num4 ^ hashCode4;
    }
    if (this.Layer != 0)
    {
      int num5 = hashCode1;
      num1 = this.Layer;
      int hashCode5 = num1.GetHashCode();
      hashCode1 = num5 ^ hashCode5;
    }
    if (this.CreatorNetId != 0)
    {
      int num6 = hashCode1;
      num1 = this.CreatorNetId;
      int hashCode6 = num1.GetHashCode();
      hashCode1 = num6 ^ hashCode6;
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
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
    }
    if (this.BuffId != 0)
    {
      output.WriteRawTag((byte) 16 /*0x10*/);
      output.WriteInt32(this.BuffId);
    }
    if (this.Type != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.Type);
    }
    if (this.Layer != 0)
    {
      output.WriteRawTag((byte) 32 /*0x20*/);
      output.WriteInt32(this.Layer);
    }
    if (this.CreatorNetId != 0)
    {
      output.WriteRawTag((byte) 40);
      output.WriteInt32(this.CreatorNetId);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NetworkedId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.NetworkedId);
    if (this.BuffId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.BuffId);
    if (this.Type != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Type);
    if (this.Layer != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.Layer);
    if (this.CreatorNetId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.CreatorNetId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_AddOrRemoveBuff other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    if (other.BuffId != 0)
      this.BuffId = other.BuffId;
    if (other.Type != 0)
      this.Type = other.Type;
    if (other.Layer != 0)
      this.Layer = other.Layer;
    if (other.CreatorNetId != 0)
      this.CreatorNetId = other.CreatorNetId;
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
        case 16 /*0x10*/:
          this.BuffId = input.ReadInt32();
          continue;
        case 24:
          this.Type = input.ReadInt32();
          continue;
        case 32 /*0x20*/:
          this.Layer = input.ReadInt32();
          continue;
        case 40:
          this.CreatorNetId = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
