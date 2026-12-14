using Akka.Actor;
using Akka.Hosting;
using Akka.Serialization;
using Demo.Core.Chat;
using Demo.Core.Users;

namespace Demo.Core;

[AkkaSerializer<IWithUserId>("user-serializer", 120001)] // covers all chat messages too
[AkkaSerializerIncludes<ChatResponse>] // add a non-IWithUserId message to the serializer
public sealed partial class ChatSerializer : AkkaSerializer
{
    // Used for Akka.Hosting registration
    public static partial SerializerDetails CreateSerializerDetails(ExtendedActorSystem system);
}

public static class AkkaHostingExtensionMethods
{
    public static AkkaConfigurationBuilder WithChatSerializer(this AkkaConfigurationBuilder builder)
        => builder
            .WithSerializationV2()
            .WithStrictSerialization()
            .WithCustomSerializer(ChatSerializer.CreateSerializerDetails);
}