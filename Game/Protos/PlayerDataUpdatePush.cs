// Decompiled with JetBrains decompiler
// Type: Protos.PlayerDataUpdatePush
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Google.Protobuf.Reflection;
using System;
using System.Diagnostics;

#nullable disable
namespace Protos;

public sealed class PlayerDataUpdatePush : 
  IMessage<PlayerDataUpdatePush>,
  IMessage,
  IEquatable<PlayerDataUpdatePush>,
  IDeepCloneable<PlayerDataUpdatePush>
{
  private static readonly MessageParser<PlayerDataUpdatePush> _parser = new MessageParser<PlayerDataUpdatePush>((Func<PlayerDataUpdatePush>) (() => new PlayerDataUpdatePush()));
  private UnknownFieldSet _unknownFields;
  public const int NickNameFieldNumber = 1;
  private string nickName_ = "";

  [DebuggerNonUserCode]
  public static MessageParser<PlayerDataUpdatePush> Parser => PlayerDataUpdatePush._parser;

  [DebuggerNonUserCode]
  public static MessageDescriptor Descriptor => GameReflection.Descriptor.MessageTypes[238];

  [DebuggerNonUserCode]
  MessageDescriptor IMessage.Descriptor
  {
    get => PlayerDataUpdatePush.Descriptor;
  }

  [DebuggerNonUserCode]
  public PlayerDataUpdatePush()
  {
  }

  [DebuggerNonUserCode]
  public PlayerDataUpdatePush(PlayerDataUpdatePush other)
    : this()
  {
    this.nickName_ = other.nickName_;
    this._unknownFields = UnknownFieldSet.Clone(other._unknownFields);
  }

  [DebuggerNonUserCode]
  public PlayerDataUpdatePush Clone() => new PlayerDataUpdatePush(this);

  [DebuggerNonUserCode]
  public string NickName
  {
    get => this.nickName_;
    set => this.nickName_ = ProtoPreconditions.CheckNotNull<string>(value, nameof (value));
  }

  [DebuggerNonUserCode]
  public override bool Equals(object other) => this.Equals(other as PlayerDataUpdatePush);

  [DebuggerNonUserCode]
  public bool Equals(PlayerDataUpdatePush other)
  {
    if (other == null)
      return false;
    if (other == this)
      return true;
    return !(this.NickName != other.NickName) && object.Equals((object) this._unknownFields, (object) other._unknownFields);
  }

  [DebuggerNonUserCode]
  public override int GetHashCode()
  {
    int hashCode = 1;
    if (this.NickName.Length != 0)
      hashCode ^= this.NickName.GetHashCode();
    if (this._unknownFields != null)
      hashCode ^= this._unknownFields.GetHashCode();
    return hashCode;
  }

  [DebuggerNonUserCode]
  public override string ToString() => JsonFormatter.ToDiagnosticString((IMessage) this);

  [DebuggerNonUserCode]
  public void WriteTo(CodedOutputStream output)
  {
    if (this.NickName.Length != 0)
    {
      output.WriteRawTag((byte) 10);
      output.WriteString(this.NickName);
    }
    if (this._unknownFields == null)
      return;
    this._unknownFields.WriteTo(output);
  }

  [DebuggerNonUserCode]
  public int CalculateSize()
  {
    int size = 0;
    if (this.NickName.Length != 0)
      size += 1 + CodedOutputStream.ComputeStringSize(this.NickName);
    if (this._unknownFields != null)
      size += this._unknownFields.CalculateSize();
    return size;
  }

  [DebuggerNonUserCode]
  public void MergeFrom(PlayerDataUpdatePush other)
  {
    if (other == null)
      return;
    if (other.NickName.Length != 0)
      this.NickName = other.NickName;
    this._unknownFields = UnknownFieldSet.MergeFrom(this._unknownFields, other._unknownFields);
  }

  [DebuggerNonUserCode]
  public void MergeFrom(CodedInputStream input)
  {
    uint num;
    while ((num = input.ReadTag()) != 0U)
    {
      if (num != 10U)
        this._unknownFields = UnknownFieldSet.MergeFieldFrom(this._unknownFields, input);
      else
        this.NickName = input.ReadString();
    }
  }
}
