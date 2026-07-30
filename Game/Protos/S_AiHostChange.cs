// Decompiled with JetBrains decompiler
// Type: Protos.S_AiHostChange
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class S_AiHostChange : 
  IMessage<S_AiHostChange>,
  IMessage,
  IEquatable<S_AiHostChange>,
  IDeepCloneable<S_AiHostChange>
{
  private static readonly MessageParser<S_AiHostChange> _parser = new MessageParser<S_AiHostChange>((Func<S_AiHostChange>) (() => new S_AiHostChange()));
  private UnknownFieldSet _unknownFields;
  public const int NetworkedIdFieldNumber = 1;
  private int networkedId_;
  public const int AiHostFieldNumber = 2;
  private string aiHost_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<S_AiHostChange> Parser => S_AiHostChange._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor
  {
    get => GameMultiPlayerReflection.Descriptor.MessageTypes[24];
  }

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => S_AiHostChange.Descriptor;
  }

  [DebuggerNonUserCode]
  public S_AiHostChange()
  {
  }

  [DebuggerNonUserCode]
  public S_AiHostChange(S_AiHostChange other)
    : this()
  {
    this.networkedId_ = other.networkedId_;
    this.aiHost_ = other.aiHost_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public S_AiHostChange Clone() => new S_AiHostChange(this);

  [DebuggerNonUserCode]
  public int NetworkedId
  {
    get => this.networkedId_;
    set => this.networkedId_ = value;
  }

  [DebuggerNonUserCode]
  public string AiHost
  {
    get => this.aiHost_;
    set => this.aiHost_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as S_AiHostChange);

  [DebuggerNonUserCode]
  public bool Equals(S_AiHostChange other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return this.NetworkedId == other.NetworkedId && !(this.AiHost != other.AiHost) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.NetworkedId != 0)
      hashCode ^= this.NetworkedId.GetHashCode();
    if (this.AiHost.Length != 0)
      hashCode ^= this.AiHost.GetHashCode();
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
    if (this.AiHost.Length != 0)
    {
      output.WriteRawTag((byte) 18);
      output.WriteString(this.AiHost);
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
    if (this.AiHost.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.AiHost);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(S_AiHostChange other)
  {
    if (other == null)
      return;
    if (other.NetworkedId != 0)
      this.NetworkedId = other.NetworkedId;
    if (other.AiHost.Length != 0)
      this.AiHost = other.AiHost;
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
          this.AiHost = input.ReadString();
          continue;
        default:
          this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
          continue;
      }
    }
  }
}
