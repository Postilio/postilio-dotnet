using System.Net;

namespace Postilio.Client.Tests;

public sealed class InboundTests
{
    private const string Domain = """
        {"id":"01a15270-3c4d-7e5f-8a6b-7c8d9e0f1a2b","name":"inbound.example.com","status":"pending","checkedAt":null,"sendingDomain":null,
         "records":[{"type":"MX","name":"inbound.example.com","value":"10 mx1.postilio.eu","status":"missing"}],
         "mxFound":["10 mx.example.net"],"warnings":["mx_shared_priority"],"createdAt":"2026-10-21T13:00:00+00:00","failingSince":null,"suspendedSince":null}
        """;
    private const string Route = """
        {"id":"01a15270-3c4d-7e5f-8a6b-7c8d9e0f1a2b","domainId":"01a1527c-8e14-7b2a-9c51-3f0e2d6a4b10","domain":"inbound.example.com","mode":"live","match":"exact","value":"support",
         "action":"webhook","endpointId":"01a0f3c2-77aa-7c1e-9d2f-0b1c2d3e4f50","spamAction":"filter_reject","senderAllow":["@example.org"],
         "requireDmarc":true,"paused":false,"description":null,"createdAt":"2026-10-21T13:00:00+00:00"}
        """;
    private const string Message = """
        "id":"01a1527c-8e14-7b2a-9c51-3f0e2d6a4b10","routeId":"01a15270-3c4d-7e5f-8a6b-7c8d9e0f1a2b","domainId":"01a15270-3c4d-7e5f-8a6b-7c8d9e0f1a2b","test":false,"receivedAt":"2026-10-21T13:52:48.611+00:00",
        "status":"stored","filteredReason":null,"expiredReason":null,"mailFrom":"marie@example.org","recipients":["support@inbound.example.com"],
        "from":"marie@example.org","subject":null,"messageId":"<a@example.org>","inReplyTo":null,"relatedEmailId":null,"sizeBytes":2048,
        "attachmentCount":1,"spamScore":1.2,"spamVerdict":"clean","dmarc":"pass","parseError":null,"deliveredAt":null,
        "contentExpiresAt":"2026-10-25T13:52:48.611+00:00"
        """;
    private static readonly Guid Id = Guid.Parse("01a1527c-8e14-7b2a-9c51-3f0e2d6a4b10");
    private static readonly Guid Other = Guid.Parse("01a15270-3c4d-7e5f-8a6b-7c8d9e0f1a2b");
    private readonly StubHandler _http = new();

    private sealed record Operation(Func<PostilioClient, CancellationToken, Task> Call, string Request, string? Body, HttpStatusCode Status, string? Answer);

    private static readonly Dictionary<string, Operation> Operations = new()
    {
        ["ListReceivingDomains"] = new((c, ct) => c.ListReceivingDomainsAsync(ct), "GET /v1/inbound/domains", null, HttpStatusCode.OK, """{"data":[]}"""),
        ["AddReceivingDomain"] = new((c, ct) => c.AddReceivingDomainAsync(new CreateInboundDomainRequest { Name = "inbound.example.com", ConfirmExistingMx = true }, ct),
            "POST /v1/inbound/domains", """{"name":"inbound.example.com","confirmExistingMx":true}""", HttpStatusCode.Created, Domain),
        ["GetReceivingDomain"] = new((c, ct) => c.GetReceivingDomainAsync(Id, ct), $"GET /v1/inbound/domains/{Id}", null, HttpStatusCode.OK, Domain),
        ["RemoveReceivingDomain"] = new((c, ct) => c.RemoveReceivingDomainAsync(Id, ct), $"DELETE /v1/inbound/domains/{Id}", null, HttpStatusCode.NoContent, null),
        ["CheckReceivingDomain"] = new((c, ct) => c.CheckReceivingDomainAsync(Id, ct), $"POST /v1/inbound/domains/{Id}/check", null, HttpStatusCode.OK, Domain),
        ["ListInboundRoutes"] = new((c, ct) => c.ListInboundRoutesAsync(ct), "GET /v1/inbound/routes", null, HttpStatusCode.OK, """{"data":[]}"""),
        ["CreateInboundRoute"] = new((c, ct) => c.CreateInboundRouteAsync(new CreateInboundRouteRequest { DomainId = Id, Match = InboundRouteMatches.CatchAll, Action = InboundRouteActions.Store }, ct),
            "POST /v1/inbound/routes", $$"""{"domainId":"{{Id}}","match":"catch_all","value":"","action":"store","requireDmarc":false}""", HttpStatusCode.Created, Route),
        ["GetInboundRoute"] = new((c, ct) => c.GetInboundRouteAsync(Id, ct), $"GET /v1/inbound/routes/{Id}", null, HttpStatusCode.OK, Route),
        ["UpdateInboundRoute"] = new((c, ct) => c.UpdateInboundRouteAsync(Id, new UpdateInboundRouteRequest { Paused = true, SenderAllow = [] }, ct),
            $"PATCH /v1/inbound/routes/{Id}", """{"senderAllow":[],"paused":true}""", HttpStatusCode.OK, Route),
        ["DeleteInboundRoute"] = new((c, ct) => c.DeleteInboundRouteAsync(Id, ct), $"DELETE /v1/inbound/routes/{Id}", null, HttpStatusCode.NoContent, null),
        ["ListInboundMessages"] = new((c, ct) => c.ListInboundMessagesAsync(cancellationToken: ct), "GET /v1/inbound/messages", null, HttpStatusCode.OK, """{"data":[],"next":null}"""),
        ["ListInboundMessages, filtered"] = new((c, ct) => c.ListInboundMessagesAsync(InboundMessageStatuses.Failed, Id, Other, 20, ct),
            $"GET /v1/inbound/messages?status=failed&route={Id}&before={Other}&limit=20", null, HttpStatusCode.OK, """{"data":[],"next":null}"""),
        ["RedeliverInboundMessage"] = new((c, ct) => c.RedeliverInboundMessageAsync(Id, ct), $"POST /v1/inbound/messages/{Id}/redeliver", null, HttpStatusCode.Accepted, null),
        ["DeleteInboundContent"] = new((c, ct) => c.DeleteInboundContentAsync(Id, ct), $"DELETE /v1/inbound/messages/{Id}/content", null, HttpStatusCode.NoContent, null),
    };

    public static TheoryData<string> OperationNames() => [.. Operations.Keys];

    [Theory, MemberData(nameof(OperationNames))]
    public async Task Operation_Call_SendsItsMethodPathAndBody(string name)
    {
        var operation = Operations[name];
        _http.Answer(operation.Status, operation.Answer);

        await operation.Call(Client(), TestContext.Current.CancellationToken);

        var (request, body) = Assert.Single(_http.Requests);
        Assert.Equal(operation.Request, $"{request.Method} {request.RequestUri?.PathAndQuery}");
        Assert.Equal(operation.Body, body);
    }

    [Fact]
    public async Task GetReceivingDomainAsync_Domain_IsReadIntoTypedProperties()
    {
        _http.Answer(HttpStatusCode.OK, Domain);

        var domain = await Client().GetReceivingDomainAsync(Id, TestContext.Current.CancellationToken);

        Assert.Equal(InboundDomainStatuses.Pending, domain.Status);
        Assert.Equal("10 mx1.postilio.eu", Assert.Single(domain.Records).Value);
        Assert.Equal(["10 mx.example.net"], domain.MxFound);
        Assert.Equal(["mx_shared_priority"], domain.Warnings);
        Assert.Null(domain.SendingDomain);
    }

    [Fact]
    public async Task GetInboundRouteAsync_Route_IsReadIntoTypedProperties()
    {
        _http.Answer(HttpStatusCode.OK, Route);

        var route = await Client().GetInboundRouteAsync(Id, TestContext.Current.CancellationToken);

        Assert.Equal(InboundRouteMatches.Exact, route.Match);
        Assert.Equal(InboundRouteActions.Webhook, route.Action);
        Assert.Equal(InboundSpamActions.FilterReject, route.SpamAction);
        Assert.Equal(["@example.org"], route.SenderAllow);
        Assert.True(route.RequireDmarc);
        Assert.Equal(Guid.Parse("01a0f3c2-77aa-7c1e-9d2f-0b1c2d3e4f50"), route.EndpointId);
    }

    [Fact]
    public async Task ListInboundMessagesAsync_Page_IsReadIntoTypedProperties()
    {
        _http.Answer(HttpStatusCode.OK, $$"""{"data":[{{{Message}},"contentDeleted":false}],"next":"{{Other}}"}""");

        var page = await Client().ListInboundMessagesAsync(cancellationToken: TestContext.Current.CancellationToken);

        var message = Assert.Single(page.Data);
        Assert.Equal(InboundMessageStatuses.Stored, message.Status);
        Assert.Equal(1.2, message.SpamScore);
        Assert.Equal(1, message.AttachmentCount);
        Assert.Equal("pass", message.Dmarc);
        Assert.Equal(Other, page.Next);
    }

    [Fact]
    public async Task GetInboundMessageAsync_ContentKept_ReadsItAsTheEventsData()
    {
        _http.Answer(HttpStatusCode.OK, $$"""{{{Message}},"contentDeleted":false,"content":{"inboundId":"{{Id}}","text":"Hi","auth":{"dmarc":{"result":"pass"} } } }""");

        var message = await Client().GetInboundMessageAsync(Id, TestContext.Current.CancellationToken);

        Assert.Equal(Id, message.Id);
        Assert.Equal(Id, message.Content?.InboundId);
        Assert.Equal("Hi", message.Content?.Text);
        Assert.Equal("pass", message.Content?.Auth.Dmarc?.Result);
    }

    [Fact]
    public async Task GetInboundMessageAsync_ContentGone_HasNoContent()
    {
        _http.Answer(HttpStatusCode.OK, $$"""{{{Message}},"contentDeleted":true,"content":null}""");

        var message = await Client().GetInboundMessageAsync(Id, TestContext.Current.CancellationToken);

        Assert.True(message.ContentDeleted);
        Assert.Null(message.Content);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Download_Content_IsReturnedByteForByte(bool raw)
    {
        byte[] content = [0xFF, 0xD8, 0x00, 0x0D, 0x0A, 0x80];
        _http.Answer(HttpStatusCode.OK, configure: r => r.Content = new ByteArrayContent(content));

        var downloaded = await Download(raw);

        Assert.Equal(content, downloaded);
        Assert.Equal($"/v1/inbound/messages/{Id}/" + (raw ? "raw" : "attachments/2"), _http.Requests[0].Request.RequestUri?.AbsolutePath);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Download_ContentGone_ThrowsWithItsCode(bool raw)
    {
        _http.Answer(HttpStatusCode.Gone, """{"error":"inbound_content_deleted"}""");

        var gone = await Assert.ThrowsAsync<PostilioException>(() => Download(raw));

        Assert.Equal(HttpStatusCode.Gone, gone.StatusCode);
        Assert.Equal(PostilioErrorCodes.InboundContentDeleted, gone.ErrorCode);
    }

    private Task<byte[]> Download(bool raw) => raw
        ? Client().GetInboundRawAsync(Id, TestContext.Current.CancellationToken)
        : Client().GetInboundAttachmentAsync(Id, 2, TestContext.Current.CancellationToken);

    private PostilioClient Client() =>
        new(new PostilioOptions { ApiKey = "pk_test_abcdefghijklmnopqrstuvwxyz012345" }, _http, (_, _) => Task.CompletedTask);
}
