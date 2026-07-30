// Decompiled with JetBrains decompiler
// Type: Protos.S_EntityDestroy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_EntityDestroy : 
  IMessage<S_EntityDestroy>,
  IMessage,
  IEquatable<S_EntityDestroy>,
  IDeepCloneable<S_EntityDestroy>
{
  private static readonly MessageParser<S_EntityDestroy> _parser = new MessageParser<S_EntityDestroy>((Func<S_EntityDestroy>) (() => new S_EntityDestroy()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int PlayerIdFieldNumber = 2;
  private string playerId_ = "";
  public const int FallbackEntityIdFieldNumber = 3;
  private int fallbackEntityId_;

  [DebuggerNonUserCode]
  public static MessageParser<S_EntityDestroy> Parser => S_EntityDestroy._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[20];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_EntityDestroy.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_EntityDestroy()
  {
  }

  [DebuggerNonUserCode]
  public S_EntityDestroy(S_EntityDestroy other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.playerId_ = other.playerId_;
    this.fallbackEntityId_ = other.fallbackEntityId_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_EntityDestroy Clone() => new S_EntityDestroy(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public string PlayerId
  {
    get => this.playerId_;
    set => this.playerId_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public int FallbackEntityId
  {
    get => this.fallbackEntityId_;
    set => this.fallbackEntityId_ = value;
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_EntityDestroy);

  [DebuggerNonUserCode]
  public bool Equals(S_EntityDestroy other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && !(this.PlayerId != other.PlayerId) && this.FallbackEntityId == other.FallbackEntityId && object.Equals((object) this._unknownFields, (object) other._unknownFields);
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
    if (this.PlayerId.Length != 0)
      hashCode1 ^= this.PlayerId.GetHashCode();
    if (this.FallbackEntityId != 0)
    {
      int num3 = hashCode1;
      num1 = this.FallbackEntityId;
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
    if (this.NetworkedId != 0)
    {
      output.WriteRawTag((byte) 8);
      output.WriteInt32(this.NetworkedId);
    }
    if (this.PlayerId.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.PlayerId);
    }
    if (this.FallbackEntityId != 0)
    {
      output.WriteRawTag((byte) 24);
      output.WriteInt32(this.FallbackEntityId);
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
    if (this.PlayerId.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.PlayerId);
    if (this.FallbackEntityId != 0)
      size += 1 + CodedOutputStream.ComputeInt32Size(this.FallbackEntityId);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_EntityDestroy other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    if (other.PlayerId.Length != 0)
      this.PlayerId = other.PlayerId;
    if (other.FallbackEntityId != 0)
      this.FallbackEntityId = other.FallbackEntityId;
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
        case 18:
          this.PlayerId = input.ReadString();
          continue;
        case 24:
          this.FallbackEntityId = input.ReadInt32();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
