// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.QwenB2BChat20261219.Models;

namespace AlibabaCloud.SDK.QwenB2BChat20261219
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "QwenB2BChat";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("qwenb2bchat", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
        }


        public string GetEndpoint(string productId, string regionId, string endpointRule, string network, string suffix, Dictionary<string, string> endpointMap, string endpoint)
        {
            if (!AlibabaCloud.TeaUtil.Common.Empty(endpoint))
            {
                return endpoint;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(endpointMap) && !AlibabaCloud.TeaUtil.Common.Empty(endpointMap.Get(regionId)))
            {
                return endpointMap.Get(regionId);
            }
            return AlibabaCloud.EndpointUtil.Common.GetEndpointRules(productId, regionId, endpointRule, network, suffix);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends text or multimodal messages to initiate internet-connected conversations. Supports deep thinking, session history management, and full JSON and Server-Sent Events (SSE) streaming responses. Specific agent and media capabilities depend on the activated service plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation initiates multi-turn text or multimodal (image or file, depending on the activated plan) conversations with an internet-connected agent. It uses Alibaba Cloud OpenAPI authentication. Requests and responses use the JSON format by default.</description></item>
        /// <item><description>You must call OpenService to activate the service first. Specific available capabilities (such as deep thinking, image and text input, voice broadcast, and direct agent access) are subject to the currently active plan.</description></item>
        /// </list>
        /// <h2>Streaming and key capabilities</h2>
        /// <list type="bullet">
        /// <item><description><b>Streaming output (SSE)</b>: Set params.responseStreaming to true. The server pushes incremental content as an event stream, ending with a complete or error event.</description></item>
        /// <item><description><b>Session history</b>: communication.historyOwner supports CLIENT or GATEWAY. The Qwen service stores historical session information by sessionId only when it is set to GATEWAY. When set to CLIENT, the server does not store session history, and the client must pass multi-turn messages.</description></item>
        /// <item><description><b>Extension parameters</b>: params.deepthink controls deep thinking, params.outputAudio controls voice broadcast output, and params.directAgent specifies an authorized direct agent (such as study_qa).</description></item>
        /// <item><description>Make sure that communication.requestId is unique for each request to facilitate troubleshooting and reconciliation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ChatRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ChatResponse
        /// </returns>
        public ChatResponse ChatWithOptions(ChatRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Communication))
            {
                body["communication"] = request.Communication;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Data))
            {
                body["data"] = request.Data;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Params))
            {
                body["params"] = request.Params;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "Chat",
                Version = "2026-12-19",
                Protocol = "HTTPS",
                Pathname = "/v1/api/chat",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ChatResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends text or multimodal messages to initiate internet-connected conversations. Supports deep thinking, session history management, and full JSON and Server-Sent Events (SSE) streaming responses. Specific agent and media capabilities depend on the activated service plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation initiates multi-turn text or multimodal (image or file, depending on the activated plan) conversations with an internet-connected agent. It uses Alibaba Cloud OpenAPI authentication. Requests and responses use the JSON format by default.</description></item>
        /// <item><description>You must call OpenService to activate the service first. Specific available capabilities (such as deep thinking, image and text input, voice broadcast, and direct agent access) are subject to the currently active plan.</description></item>
        /// </list>
        /// <h2>Streaming and key capabilities</h2>
        /// <list type="bullet">
        /// <item><description><b>Streaming output (SSE)</b>: Set params.responseStreaming to true. The server pushes incremental content as an event stream, ending with a complete or error event.</description></item>
        /// <item><description><b>Session history</b>: communication.historyOwner supports CLIENT or GATEWAY. The Qwen service stores historical session information by sessionId only when it is set to GATEWAY. When set to CLIENT, the server does not store session history, and the client must pass multi-turn messages.</description></item>
        /// <item><description><b>Extension parameters</b>: params.deepthink controls deep thinking, params.outputAudio controls voice broadcast output, and params.directAgent specifies an authorized direct agent (such as study_qa).</description></item>
        /// <item><description>Make sure that communication.requestId is unique for each request to facilitate troubleshooting and reconciliation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ChatRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ChatResponse
        /// </returns>
        public async Task<ChatResponse> ChatWithOptionsAsync(ChatRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Communication))
            {
                body["communication"] = request.Communication;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Data))
            {
                body["data"] = request.Data;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Params))
            {
                body["params"] = request.Params;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "Chat",
                Version = "2026-12-19",
                Protocol = "HTTPS",
                Pathname = "/v1/api/chat",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ChatResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends text or multimodal messages to initiate internet-connected conversations. Supports deep thinking, session history management, and full JSON and Server-Sent Events (SSE) streaming responses. Specific agent and media capabilities depend on the activated service plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation initiates multi-turn text or multimodal (image or file, depending on the activated plan) conversations with an internet-connected agent. It uses Alibaba Cloud OpenAPI authentication. Requests and responses use the JSON format by default.</description></item>
        /// <item><description>You must call OpenService to activate the service first. Specific available capabilities (such as deep thinking, image and text input, voice broadcast, and direct agent access) are subject to the currently active plan.</description></item>
        /// </list>
        /// <h2>Streaming and key capabilities</h2>
        /// <list type="bullet">
        /// <item><description><b>Streaming output (SSE)</b>: Set params.responseStreaming to true. The server pushes incremental content as an event stream, ending with a complete or error event.</description></item>
        /// <item><description><b>Session history</b>: communication.historyOwner supports CLIENT or GATEWAY. The Qwen service stores historical session information by sessionId only when it is set to GATEWAY. When set to CLIENT, the server does not store session history, and the client must pass multi-turn messages.</description></item>
        /// <item><description><b>Extension parameters</b>: params.deepthink controls deep thinking, params.outputAudio controls voice broadcast output, and params.directAgent specifies an authorized direct agent (such as study_qa).</description></item>
        /// <item><description>Make sure that communication.requestId is unique for each request to facilitate troubleshooting and reconciliation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ChatRequest
        /// </param>
        /// 
        /// <returns>
        /// ChatResponse
        /// </returns>
        public ChatResponse Chat(ChatRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ChatWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends text or multimodal messages to initiate internet-connected conversations. Supports deep thinking, session history management, and full JSON and Server-Sent Events (SSE) streaming responses. Specific agent and media capabilities depend on the activated service plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation initiates multi-turn text or multimodal (image or file, depending on the activated plan) conversations with an internet-connected agent. It uses Alibaba Cloud OpenAPI authentication. Requests and responses use the JSON format by default.</description></item>
        /// <item><description>You must call OpenService to activate the service first. Specific available capabilities (such as deep thinking, image and text input, voice broadcast, and direct agent access) are subject to the currently active plan.</description></item>
        /// </list>
        /// <h2>Streaming and key capabilities</h2>
        /// <list type="bullet">
        /// <item><description><b>Streaming output (SSE)</b>: Set params.responseStreaming to true. The server pushes incremental content as an event stream, ending with a complete or error event.</description></item>
        /// <item><description><b>Session history</b>: communication.historyOwner supports CLIENT or GATEWAY. The Qwen service stores historical session information by sessionId only when it is set to GATEWAY. When set to CLIENT, the server does not store session history, and the client must pass multi-turn messages.</description></item>
        /// <item><description><b>Extension parameters</b>: params.deepthink controls deep thinking, params.outputAudio controls voice broadcast output, and params.directAgent specifies an authorized direct agent (such as study_qa).</description></item>
        /// <item><description>Make sure that communication.requestId is unique for each request to facilitate troubleshooting and reconciliation.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ChatRequest
        /// </param>
        /// 
        /// <returns>
        /// ChatResponse
        /// </returns>
        public async Task<ChatResponse> ChatAsync(ChatRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ChatWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries, upgrades, or downgrades the edition entitlements of a web-enabled Agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This operation queries the current activation status and effective edition of a web-enabled Agent, or upgrades and downgrades the edition among <c>BASIC</c> (Basic Edition), <c>FLAGSHIP</c> (Ultimate Edition), and <c>PROFESSIONAL</c> (Professional Edition).</description></item>
        /// <item><description>This operation uses Alibaba Cloud OpenAPI authentication. You must have the <c>qwenb2bchat:ManageAgentEntitlements</c> permission. Both requests and responses use the JSON format.</description></item>
        /// </list>
        /// <h2>Request and status highlights</h2>
        /// <list type="bullet">
        /// <item><description>Query entitlements: Set <c>action</c> to <c>QUERY</c>. You do not need to specify <c>edition</c> or <c>operationId</c>.</description></item>
        /// <item><description>Upgrade or downgrade: Set <c>action</c> to <c>UPGRADE</c> or <c>DOWNGRADE</c>, and specify the target <c>edition</c> and the idempotency token <c>operationId</c> (1 to 64 characters in length, including letters, digits, periods (.), underscores (_), and hyphens (-)).</description></item>
        /// <item><description>If the returned <c>status</c> is <c>ACTIVE</c> and <c>effective</c> is <c>true</c>, the corresponding plan entitlements have taken effect.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ManageAgentEntitlementsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ManageAgentEntitlementsResponse
        /// </returns>
        public ManageAgentEntitlementsResponse ManageAgentEntitlementsWithOptions(ManageAgentEntitlementsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Action))
            {
                body["action"] = request.Action;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Edition))
            {
                body["edition"] = request.Edition;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OperationId))
            {
                body["operationId"] = request.OperationId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ManageAgentEntitlements",
                Version = "2026-12-19",
                Protocol = "HTTPS",
                Pathname = "/v1/api/agent/entitlements",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ManageAgentEntitlementsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries, upgrades, or downgrades the edition entitlements of a web-enabled Agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This operation queries the current activation status and effective edition of a web-enabled Agent, or upgrades and downgrades the edition among <c>BASIC</c> (Basic Edition), <c>FLAGSHIP</c> (Ultimate Edition), and <c>PROFESSIONAL</c> (Professional Edition).</description></item>
        /// <item><description>This operation uses Alibaba Cloud OpenAPI authentication. You must have the <c>qwenb2bchat:ManageAgentEntitlements</c> permission. Both requests and responses use the JSON format.</description></item>
        /// </list>
        /// <h2>Request and status highlights</h2>
        /// <list type="bullet">
        /// <item><description>Query entitlements: Set <c>action</c> to <c>QUERY</c>. You do not need to specify <c>edition</c> or <c>operationId</c>.</description></item>
        /// <item><description>Upgrade or downgrade: Set <c>action</c> to <c>UPGRADE</c> or <c>DOWNGRADE</c>, and specify the target <c>edition</c> and the idempotency token <c>operationId</c> (1 to 64 characters in length, including letters, digits, periods (.), underscores (_), and hyphens (-)).</description></item>
        /// <item><description>If the returned <c>status</c> is <c>ACTIVE</c> and <c>effective</c> is <c>true</c>, the corresponding plan entitlements have taken effect.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ManageAgentEntitlementsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ManageAgentEntitlementsResponse
        /// </returns>
        public async Task<ManageAgentEntitlementsResponse> ManageAgentEntitlementsWithOptionsAsync(ManageAgentEntitlementsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Action))
            {
                body["action"] = request.Action;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Edition))
            {
                body["edition"] = request.Edition;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OperationId))
            {
                body["operationId"] = request.OperationId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ManageAgentEntitlements",
                Version = "2026-12-19",
                Protocol = "HTTPS",
                Pathname = "/v1/api/agent/entitlements",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ManageAgentEntitlementsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries, upgrades, or downgrades the edition entitlements of a web-enabled Agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This operation queries the current activation status and effective edition of a web-enabled Agent, or upgrades and downgrades the edition among <c>BASIC</c> (Basic Edition), <c>FLAGSHIP</c> (Ultimate Edition), and <c>PROFESSIONAL</c> (Professional Edition).</description></item>
        /// <item><description>This operation uses Alibaba Cloud OpenAPI authentication. You must have the <c>qwenb2bchat:ManageAgentEntitlements</c> permission. Both requests and responses use the JSON format.</description></item>
        /// </list>
        /// <h2>Request and status highlights</h2>
        /// <list type="bullet">
        /// <item><description>Query entitlements: Set <c>action</c> to <c>QUERY</c>. You do not need to specify <c>edition</c> or <c>operationId</c>.</description></item>
        /// <item><description>Upgrade or downgrade: Set <c>action</c> to <c>UPGRADE</c> or <c>DOWNGRADE</c>, and specify the target <c>edition</c> and the idempotency token <c>operationId</c> (1 to 64 characters in length, including letters, digits, periods (.), underscores (_), and hyphens (-)).</description></item>
        /// <item><description>If the returned <c>status</c> is <c>ACTIVE</c> and <c>effective</c> is <c>true</c>, the corresponding plan entitlements have taken effect.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ManageAgentEntitlementsRequest
        /// </param>
        /// 
        /// <returns>
        /// ManageAgentEntitlementsResponse
        /// </returns>
        public ManageAgentEntitlementsResponse ManageAgentEntitlements(ManageAgentEntitlementsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ManageAgentEntitlementsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries, upgrades, or downgrades the edition entitlements of a web-enabled Agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This operation queries the current activation status and effective edition of a web-enabled Agent, or upgrades and downgrades the edition among <c>BASIC</c> (Basic Edition), <c>FLAGSHIP</c> (Ultimate Edition), and <c>PROFESSIONAL</c> (Professional Edition).</description></item>
        /// <item><description>This operation uses Alibaba Cloud OpenAPI authentication. You must have the <c>qwenb2bchat:ManageAgentEntitlements</c> permission. Both requests and responses use the JSON format.</description></item>
        /// </list>
        /// <h2>Request and status highlights</h2>
        /// <list type="bullet">
        /// <item><description>Query entitlements: Set <c>action</c> to <c>QUERY</c>. You do not need to specify <c>edition</c> or <c>operationId</c>.</description></item>
        /// <item><description>Upgrade or downgrade: Set <c>action</c> to <c>UPGRADE</c> or <c>DOWNGRADE</c>, and specify the target <c>edition</c> and the idempotency token <c>operationId</c> (1 to 64 characters in length, including letters, digits, periods (.), underscores (_), and hyphens (-)).</description></item>
        /// <item><description>If the returned <c>status</c> is <c>ACTIVE</c> and <c>effective</c> is <c>true</c>, the corresponding plan entitlements have taken effect.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// ManageAgentEntitlementsRequest
        /// </param>
        /// 
        /// <returns>
        /// ManageAgentEntitlementsResponse
        /// </returns>
        public async Task<ManageAgentEntitlementsResponse> ManageAgentEntitlementsAsync(ManageAgentEntitlementsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ManageAgentEntitlementsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an application to activate the Internet-connected Agent service for the current Alibaba Cloud account for the first time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This operation applies for the initial activation of the Internet-connected Agent service for the current Alibaba Cloud account. After activation, the Basic Edition (<c>BASIC</c>) is available.</description></item>
        /// <item><description>Only Alibaba Cloud OpenAPI authentication (<c>qwenb2bchat:OpenService</c>) is required. Both Alibaba Cloud accounts and RAM users can call this operation. No additional business credentials are required.</description></item>
        /// <item><description>Send an HTTPS POST request with an empty body (or only an empty JSON object <c>{}</c>). No business parameters are required. <b>Calling this operation submits the activation application</b>.</description></item>
        /// <item><description>A return value of <c>OPENING</c> indicates that the application is accepted. Call <c>ManageAgentEntitlements</c> to query the activation progress. A return value of <c>ALREADY_OPENED</c> indicates that the service is already activated.</description></item>
        /// </list>
        /// <h2>Common business errors</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>: Keep the request body empty or <c>{}</c>. Do not pass extra fields.</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>: Check the identity of the calling account and the <c>qwenb2bchat:OpenService</c> RAM permissions.</description></item>
        /// <item><description><c>409 NANTIANMEN_ACCOUNT_ALREADY_BOUND</c> / <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c>: An ownership conflict exists for the current account or order. Provide the request ID and contact support.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OpenServiceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OpenServiceResponse
        /// </returns>
        public OpenServiceResponse OpenServiceWithOptions(OpenServiceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OpenService",
                Version = "2026-12-19",
                Protocol = "HTTPS",
                Pathname = "/v1/api/openService",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<OpenServiceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an application to activate the Internet-connected Agent service for the current Alibaba Cloud account for the first time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This operation applies for the initial activation of the Internet-connected Agent service for the current Alibaba Cloud account. After activation, the Basic Edition (<c>BASIC</c>) is available.</description></item>
        /// <item><description>Only Alibaba Cloud OpenAPI authentication (<c>qwenb2bchat:OpenService</c>) is required. Both Alibaba Cloud accounts and RAM users can call this operation. No additional business credentials are required.</description></item>
        /// <item><description>Send an HTTPS POST request with an empty body (or only an empty JSON object <c>{}</c>). No business parameters are required. <b>Calling this operation submits the activation application</b>.</description></item>
        /// <item><description>A return value of <c>OPENING</c> indicates that the application is accepted. Call <c>ManageAgentEntitlements</c> to query the activation progress. A return value of <c>ALREADY_OPENED</c> indicates that the service is already activated.</description></item>
        /// </list>
        /// <h2>Common business errors</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>: Keep the request body empty or <c>{}</c>. Do not pass extra fields.</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>: Check the identity of the calling account and the <c>qwenb2bchat:OpenService</c> RAM permissions.</description></item>
        /// <item><description><c>409 NANTIANMEN_ACCOUNT_ALREADY_BOUND</c> / <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c>: An ownership conflict exists for the current account or order. Provide the request ID and contact support.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OpenServiceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OpenServiceResponse
        /// </returns>
        public async Task<OpenServiceResponse> OpenServiceWithOptionsAsync(OpenServiceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OpenService",
                Version = "2026-12-19",
                Protocol = "HTTPS",
                Pathname = "/v1/api/openService",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<OpenServiceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an application to activate the Internet-connected Agent service for the current Alibaba Cloud account for the first time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This operation applies for the initial activation of the Internet-connected Agent service for the current Alibaba Cloud account. After activation, the Basic Edition (<c>BASIC</c>) is available.</description></item>
        /// <item><description>Only Alibaba Cloud OpenAPI authentication (<c>qwenb2bchat:OpenService</c>) is required. Both Alibaba Cloud accounts and RAM users can call this operation. No additional business credentials are required.</description></item>
        /// <item><description>Send an HTTPS POST request with an empty body (or only an empty JSON object <c>{}</c>). No business parameters are required. <b>Calling this operation submits the activation application</b>.</description></item>
        /// <item><description>A return value of <c>OPENING</c> indicates that the application is accepted. Call <c>ManageAgentEntitlements</c> to query the activation progress. A return value of <c>ALREADY_OPENED</c> indicates that the service is already activated.</description></item>
        /// </list>
        /// <h2>Common business errors</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>: Keep the request body empty or <c>{}</c>. Do not pass extra fields.</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>: Check the identity of the calling account and the <c>qwenb2bchat:OpenService</c> RAM permissions.</description></item>
        /// <item><description><c>409 NANTIANMEN_ACCOUNT_ALREADY_BOUND</c> / <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c>: An ownership conflict exists for the current account or order. Provide the request ID and contact support.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OpenServiceRequest
        /// </param>
        /// 
        /// <returns>
        /// OpenServiceResponse
        /// </returns>
        public OpenServiceResponse OpenService(OpenServiceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return OpenServiceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an application to activate the Internet-connected Agent service for the current Alibaba Cloud account for the first time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This operation applies for the initial activation of the Internet-connected Agent service for the current Alibaba Cloud account. After activation, the Basic Edition (<c>BASIC</c>) is available.</description></item>
        /// <item><description>Only Alibaba Cloud OpenAPI authentication (<c>qwenb2bchat:OpenService</c>) is required. Both Alibaba Cloud accounts and RAM users can call this operation. No additional business credentials are required.</description></item>
        /// <item><description>Send an HTTPS POST request with an empty body (or only an empty JSON object <c>{}</c>). No business parameters are required. <b>Calling this operation submits the activation application</b>.</description></item>
        /// <item><description>A return value of <c>OPENING</c> indicates that the application is accepted. Call <c>ManageAgentEntitlements</c> to query the activation progress. A return value of <c>ALREADY_OPENED</c> indicates that the service is already activated.</description></item>
        /// </list>
        /// <h2>Common business errors</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>: Keep the request body empty or <c>{}</c>. Do not pass extra fields.</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>: Check the identity of the calling account and the <c>qwenb2bchat:OpenService</c> RAM permissions.</description></item>
        /// <item><description><c>409 NANTIANMEN_ACCOUNT_ALREADY_BOUND</c> / <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c>: An ownership conflict exists for the current account or order. Provide the request ID and contact support.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// OpenServiceRequest
        /// </param>
        /// 
        /// <returns>
        /// OpenServiceResponse
        /// </returns>
        public async Task<OpenServiceResponse> OpenServiceAsync(OpenServiceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await OpenServiceWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Uploads voice audio over WebSocket and receives recognized text, agent responses, and synthesized audio, supporting image and text auxiliary input, recognition context, and multi-turn conversations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para><b>Read before you begin</b></para>
        /// <ol>
        /// <item><description>This API is based on the <b>WebSocket</b> protocol (<c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c>). Use a WebSocket client that supports custom handshake request headers on the server side for integration. OpenAPI online debugging, standard HTTP SDKs, and native browser WebSocket cannot complete the handshake.</description></item>
        /// <item><description>Before using this API for the first time, invoke OpenService to activate the service, and use ManageAgentEntitlements to confirm that a plan supporting real-time voice (<c>FLAGSHIP</c> or <c>PROFESSIONAL</c> with <c>effective=true</c>) is activated.</description></item>
        /// <item><description>Each WebSocket connection processes only <b>one turn</b> of interactive voice response. For the next turn, you must re-establish the connection and re-sign the request. Reuse communication.sessionId to continue multi-turn conversations.</description></item>
        /// </ol>
        /// </remarks>
        /// <h2>1. Basic API information</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Item</th>
        /// <th align="left">Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">Connection endpoint</td>
        /// <td align="left"><c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">Protocol and method</td>
        /// <td align="left"><c>GET /v1/api/voice</c> (HTTP Upgrade to WebSocket, returns <c>101 Switching Protocols</c> upon successful handshake)</td>
        /// </tr>
        /// <tr>
        /// <td align="left">API name and version</td>
        /// <td align="left">StreamVoice / <c>2026-12-19</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">RAM action</td>
        /// <td align="left"><c>qwenb2bchat:StreamVoice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">Upstream frame types</td>
        /// <td align="left">UTF-8 JSON text control frames (<c>run-task</c> / <c>finish-audio</c> / <c>cancel-task</c>) and binary audio frames</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Downstream frame types</td>
        /// <td align="left">UTF-8 JSON event frames (VoiceEvent) and binary TTS synthesized audio frames</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Capability boundaries</td>
        /// <td align="left">Sequentially completes final ASR recognition, agent responses, cards, and progress messages, and sentence-by-sentence TTS synthesis. Does not support partial ASR results, full-duplex interruption, multi-turn conversations over a single connection, or resumable transmission after disconnection.</td>
        /// </tr>
        /// </tbody></table>
        /// <hr>
        /// <h2>2. Handshake request headers and authentication</h2>
        /// <h2>The handshake phase uses the Alibaba Cloud OpenAPI <b>ACS3-HMAC-SHA256</b> signature (business gateway signature is not required). The HTTP body is an empty byte string.
        /// | Header | Type | Required | Description |
        /// | :--- | :--- | :---: | :--- |
        /// | Authorization | string | Yes | Alibaba Cloud POP ACS3 signature (<c>ACS3-HMAC-SHA256 Credential=...,SignedHeaders=...,Signature=...</c>). |
        /// | x-acs-action | string | Yes | Set to StreamVoice. |
        /// | x-acs-version | string | Yes | Set to <c>2026-12-19</c>. |
        /// | x-acs-date | string | Yes | UTC ISO 8601 time, accurate to seconds, such as <c>2026-12-19T08:00:00Z</c>. |
        /// | x-acs-signature-nonce | string | Yes | A unique random string for each handshake (UUID or random hexadecimal string). |
        /// | x-acs-content-sha256 | string | Yes | SHA-256 digest of an empty body: <c>e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855</c>. |
        /// | x-acs-security-token | string | No | Required when using STS temporary credentials. Must be included in the signature. |</h2>
        /// <h2>3. Upstream frame protocol (client to server)</h2>
        /// <para>The standard upstream sequence for one turn of interaction is: <b>1. Send a <c>run-task</c> text frame -&gt; 2. Continuously send binary audio frames after receiving <c>task-started</c> -&gt; 3. Send a <c>finish-audio</c> text frame</b> (send <c>cancel-task</c> if you need to cancel midway).</para>
        /// <h3>3.1 <c>run-task</c>: Start a task</h3>
        /// <para>Send within <b>10 seconds</b> after a successful handshake. Each connection allows only one such frame.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Field</th>
        /// <th align="left">Type</th>
        /// <th align="center">Required</th>
        /// <th align="center">Default value</th>
        /// <th align="left">Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">header.action</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">Set to <c>&quot;run-task&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.appId</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The ID of the authorization business application (1 to 128 characters).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.sessionId</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The session ID (<c>[A-Za-z0-9._-]{1,128}</c>). Reuse this ID for multi-turn conversations.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.requestId</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The business request ID for the current turn (<c>[A-Za-z0-9._-]{1,128}</c>). The <c>gw-ingress-</c> prefix is not allowed.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.historyOwner</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The session information host: <c>CLIENT</c> or <c>GATEWAY</c>. <b>The Qwen service stores session information only when the Settings is <c>GATEWAY</c>. Otherwise, it does not store session information</b>. This value cannot be switched within the same session.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.userId</td>
        /// <td align="left">string</td>
        /// <td align="center">No</td>
        /// <td align="center">anonymity</td>
        /// <td align="left">The user ID within the application (up to 256 characters).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">params</td>
        /// <td align="left">object</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>{}</c></td>
        /// <td align="left">The business parameters passed through to the agent (for example, pass <c>&quot;deepthink&quot;: &quot;true&quot;</c> if deep thinking is enabled). Do not pass <c>directAgent</c> for interactive voice response.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">data.messages</td>
        /// <td align="left">array</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">The additional image and text <c>user</c> messages for the current turn (limited to 1 message, supports content blocks such as <c>text</c> and <c>image_url</c>, and supports URLs or Base64 data URLs). Do not include historical messages here.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.taskGroup</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">Set to <c>&quot;audio&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.task</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">Set to <c>&quot;voice&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.asr.format</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The format of the input binary audio: <c>pcm</c>, <c>wav</c>, or <c>opus</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.asr.sampleRate</td>
        /// <td align="left">integer</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The sampling rate of the input audio in Hz, such as <c>16000</c> or <c>8000</c>. This must match the actual audio.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.asr.languageHints</td>
        /// <td align="left">string[]</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">The language hints (up to 4 items), such as <c>[&quot;zh&quot;]</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.voice</td>
        /// <td align="left">string</td>
        /// <td align="center">No</td>
        /// <td align="center">Default voice of the service</td>
        /// <td align="left">The identity of the active voice.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.format</td>
        /// <td align="left">string</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>&quot;mp3&quot;</c></td>
        /// <td align="left">The format of the output synthesized audio: <c>mp3</c> or <c>pcm</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.sampleRate</td>
        /// <td align="left">integer</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>22050</c></td>
        /// <td align="left">The output sampling rate in Hz: <c>8000</c>, <c>16000</c>, <c>22050</c>, <c>24000</c>, <c>44100</c>, or <c>48000</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.volume</td>
        /// <td align="left">integer</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>50</c></td>
        /// <td align="left">The volume (<c>0</c> to <c>100</c>).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.rate</td>
        /// <td align="left">number</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>1.0</c></td>
        /// <td align="left">The speech rate multiplier (<c>0.5</c> to <c>2.0</c>).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.input.context</td>
        /// <td align="left">array</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">The ASR recognition context hints (such as names and Glossary). These are not used as agent history.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.input.history</td>
        /// <td align="left">array</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">Can be passed only when <c>historyOwner=CLIENT</c>. Include the complete previous <c>user</c>/<c>assistant</c> question-and-answer pairs (excluding the current turn). Omit this field in <c>GATEWAY</c> pattern.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><b>Minimum request example (<c>run-task</c>)</b>:</td>
        /// <td align="left"></td>
        /// <td align="center"></td>
        /// <td align="center"></td>
        /// <td align="left"></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;header&quot;: { &quot;action&quot;: &quot;run-task&quot; },
        ///   &quot;communication&quot;: {
        ///     &quot;appId&quot;: &quot;your-app&quot;,
        ///     &quot;sessionId&quot;: &quot;session-001&quot;,
        ///     &quot;requestId&quot;: &quot;voice-001&quot;,
        ///     &quot;historyOwner&quot;: &quot;GATEWAY&quot;
        ///   },
        ///   &quot;payload&quot;: {
        ///     &quot;taskGroup&quot;: &quot;audio&quot;,
        ///     &quot;task&quot;: &quot;voice&quot;,
        ///     &quot;parameters&quot;: {
        ///       &quot;asr&quot;: { &quot;format&quot;: &quot;pcm&quot;, &quot;sampleRate&quot;: 16000 },
        ///       &quot;tts&quot;: { &quot;format&quot;: &quot;mp3&quot;, &quot;sampleRate&quot;: 22050 }
        ///     }
        ///   }
        /// }
        /// </c></pre>
        /// <h3>3.2 Upload audio frames and end/cancel control frames</h3>
        /// <list type="bullet">
        /// <item><description><b>Audio upload (WebSocket binary frame)</b>: After receiving <c>task-started</c> from the server, continuously send raw audio byte streams in chunks of approximately 100 ms (about 3,200 bytes for 16 kHz 16-bit mono PCM). Each frame must not exceed 64 KiB, and the rate must not exceed 50 frames per second.</description></item>
        /// <item><description><b>End audio input (text frame)</b>: Send this after all audio is sent. Note: Do not close the connection after sending this frame. Continue to read downstream recognition, responses, and synthesized audio.</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;finish-audio&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <list type="bullet">
        /// <item><description><b>Actively cancel the current turn (text frame)</b>:</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;cancel-task&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <hr>
        /// <h2>4. Downstream response protocol (server to client)</h2>
        /// <h2>The server pushes <b>UTF-8 JSON event frames</b> and <b>binary TTS audio frames</b>. After each <c>tts / sentence-synthesis</c> event, the immediately following WebSocket <b>binary frame</b> contains the audio bytes for that sentence (decode and play according to <c>tts.format</c> and <c>tts.sampleRate</c>).
        /// ### 4.1 Event field descriptions
        /// | Field | Type | Occurrence | Description |
        /// | :--- | :--- | :--- | :--- |
        /// | header.event | string | Always | The event type: <c>task-started</c>, <c>result-generated</c>, <c>heartbeat</c>, <c>task-finished</c>, <c>task-failed</c>, or <c>task-canceled</c>. |
        /// | communication.requestId | string | When a valid request ID is known | The same as the requestId in the <c>run-task</c> frame for the current turn. |
        /// | payload.stage | string | <c>task-started</c>, <c>task-failed</c>, or <c>task-canceled</c> | The current or terminated stage: <c>request</c>, <c>asr</c>, <c>agent</c>, or <c>tts</c>. |
        /// | payload.status | string | <c>task-canceled</c> | Fixed to <c>&quot;CANCELED&quot;</c>. |
        /// | payload.retryable | boolean | <c>task-failed</c> | Specifies whether you can retry by creating a new connection. Even if this is <c>true</c>, you must reconnect and re-sign the request. Resuming the original task is not supported. |
        /// | payload.output.stage | string | <c>result-generated</c> | The stage to which the output belongs: <c>asr</c>, <c>agent</c>, or <c>tts</c>. |
        /// | payload.output.type | string | <c>agent</c> or <c>tts</c> | For <c>agent</c>: <c>response</c> (complete response, recommended) or <c>progress</c> (progress status bar). For <c>tts</c>: <c>sentence-begin</c>, <c>sentence-synthesis</c>, or <c>sentence-end</c>. |
        /// | payload.output.text | string | Final <c>asr</c> transcript or <c>agent</c> compatible final text | The final speech recognition text or the complete response text. |
        /// | payload.output.delta | string | <c>agent</c> compatible incremental text | The incremental text fragment of the response. Do not concatenate this repeatedly if you have already consumed <c>type=response</c>. |
        /// | payload.output.response | object | <c>agent</c> (<c>type=response</c>) | The business response object with the same structure as the Chat API (including data.messages). |
        /// | payload.output.sentence | object | <c>tts</c> | The sentence information: <c>index</c> (sentence sequence number). Includes the <c>text</c> of the sentence during <c>sentence-begin</c>. |
        /// | error | object | <c>task-failed</c> | The error details, including <c>code</c>, <c>message</c>, and <c>requestId</c>. |
        /// ### 4.2 Typical downstream event examples
        /// <c>json // 1. Task accepted (start uploading binary audio after receiving this) {&quot;header&quot;:{&quot;event&quot;:&quot;task-started&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;}} // 2. Final ASR recognition result {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;text&quot;:&quot;How is the weather in Hangzhou today?&quot;,&quot;final&quot;:true}}} // 3. Agent response (recommended to consume type=response) {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;agent&quot;,&quot;type&quot;:&quot;response&quot;,&quot;event&quot;:&quot;message&quot;,&quot;response&quot;:{&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;,&quot;sessionId&quot;:&quot;session-001&quot;,&quot;appId&quot;:&quot;your-app&quot;,&quot;responseId&quot;:1},&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;It is cloudy in Hangzhou today, with a temperature of 18°C.&quot;}]}}}}} // 4. TTS sentence start -&gt; synthesis header (followed immediately by a binary audio frame) -&gt; sentence end {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-begin&quot;,&quot;sentence&quot;:{&quot;index&quot;:0,&quot;text&quot;:&quot;It is cloudy in Hangzhou today, with a temperature of 18°C.&quot;}}}} {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-synthesis&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // [Followed immediately by a WebSocket binary audio data frame] {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-end&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // 5. Entire turn completed (the server then closes the connection) {&quot;header&quot;:{&quot;event&quot;:&quot;task-finished&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{}} // 6. Entire turn failed {&quot;header&quot;:{&quot;event&quot;:&quot;task-failed&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;retryable&quot;:false},&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST_ERROR&quot;,&quot;message&quot;:&quot;No valid speech recognized&quot;,&quot;requestId&quot;:&quot;voice-001&quot;}} </c></h2>
        /// <h2>5. Error codes and connection constraints.</h2>
        /// <h3>5.1 Common error codes (<c>task-failed</c>)</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">error.code</th>
        /// <th align="left">Common cause</th>
        /// <th align="left">Solution</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>AUTHENTICATION_ERROR</c></td>
        /// <td align="left">Authentication failed</td>
        /// <td align="left">Verify your Alibaba Cloud AccessKey ID/AccessKey secret or STS credentials and signature, then reconnect.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>INVALID_REQUEST_ERROR</c></td>
        /// <td align="left">Incorrect parameters or frame sequence, audio exceeds limits or times out, no valid speech recognized, or content moderation rejected</td>
        /// <td align="left">Check the input parameters and audio data based on payload.stage and error.message.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>PERMISSION_ERROR</c></td>
        /// <td align="left">Service not activated, plan not upgraded to support voice, or no application permissions</td>
        /// <td align="left">Check the entitlement status in OpenService and ManageAgentEntitlements.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>QUOTA_EXCEED_ERROR</c></td>
        /// <td align="left">Concurrency, rate, or quota exceeded</td>
        /// <td align="left">Reduce the concurrency rate and check your quota.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>SERVER_ERROR</c></td>
        /// <td align="left">ASR, agent, or TTS processing exception</td>
        /// <td align="left">Record the requestId and payload.stage, and decide whether to reconnect and retry based on retryable.</td>
        /// </tr>
        /// </tbody></table>
        /// <remarks>
        /// <para>If the handshake phase does not return <c>101</c> (such as <c>401</c>, <c>403</c>, <c>429</c>, or <c>5xx</c>), check the error code and <c>x-acs-request-id</c> in the HTTP response.</para>
        /// </remarks>
        /// <h3>5.2 Default timeout and quota values</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Constraint</th>
        /// <th align="left">Default rule</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">Waiting for <c>run-task</c> after handshake, waiting for the first audio frame after <c>task-started</c>, interval between audio frames, and time from the last frame to <c>finish-audio</c></td>
        /// <td align="left">10 seconds for each</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Upstream audio frame size and rate</td>
        /// <td align="left">Maximum 64 KiB per frame and up to 50 frames per second</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Cumulative upstream audio size per turn</td>
        /// <td align="left">Default maximum of 2.4 MB (also subject to an estimated byte limit of approximately 75 seconds)</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Maximum connection keep-alive time</td>
        /// <td align="left">Default 300 seconds</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Idle heartbeat</td>
        /// <td align="left">Sends a <c>heartbeat</c> text frame approximately every 10 seconds (no reply required). Native WebSocket Ping is sent approximately every 20 seconds (the client library automatically replies with Pong).</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// StreamVoiceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StreamVoiceResponse
        /// </returns>
        public StreamVoiceResponse StreamVoiceWithOptions(StreamVoiceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StreamVoice",
                Version = "2026-12-19",
                Protocol = "HTTPS",
                Pathname = "/v1/api/voice",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StreamVoiceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Uploads voice audio over WebSocket and receives recognized text, agent responses, and synthesized audio, supporting image and text auxiliary input, recognition context, and multi-turn conversations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para><b>Read before you begin</b></para>
        /// <ol>
        /// <item><description>This API is based on the <b>WebSocket</b> protocol (<c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c>). Use a WebSocket client that supports custom handshake request headers on the server side for integration. OpenAPI online debugging, standard HTTP SDKs, and native browser WebSocket cannot complete the handshake.</description></item>
        /// <item><description>Before using this API for the first time, invoke OpenService to activate the service, and use ManageAgentEntitlements to confirm that a plan supporting real-time voice (<c>FLAGSHIP</c> or <c>PROFESSIONAL</c> with <c>effective=true</c>) is activated.</description></item>
        /// <item><description>Each WebSocket connection processes only <b>one turn</b> of interactive voice response. For the next turn, you must re-establish the connection and re-sign the request. Reuse communication.sessionId to continue multi-turn conversations.</description></item>
        /// </ol>
        /// </remarks>
        /// <h2>1. Basic API information</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Item</th>
        /// <th align="left">Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">Connection endpoint</td>
        /// <td align="left"><c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">Protocol and method</td>
        /// <td align="left"><c>GET /v1/api/voice</c> (HTTP Upgrade to WebSocket, returns <c>101 Switching Protocols</c> upon successful handshake)</td>
        /// </tr>
        /// <tr>
        /// <td align="left">API name and version</td>
        /// <td align="left">StreamVoice / <c>2026-12-19</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">RAM action</td>
        /// <td align="left"><c>qwenb2bchat:StreamVoice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">Upstream frame types</td>
        /// <td align="left">UTF-8 JSON text control frames (<c>run-task</c> / <c>finish-audio</c> / <c>cancel-task</c>) and binary audio frames</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Downstream frame types</td>
        /// <td align="left">UTF-8 JSON event frames (VoiceEvent) and binary TTS synthesized audio frames</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Capability boundaries</td>
        /// <td align="left">Sequentially completes final ASR recognition, agent responses, cards, and progress messages, and sentence-by-sentence TTS synthesis. Does not support partial ASR results, full-duplex interruption, multi-turn conversations over a single connection, or resumable transmission after disconnection.</td>
        /// </tr>
        /// </tbody></table>
        /// <hr>
        /// <h2>2. Handshake request headers and authentication</h2>
        /// <h2>The handshake phase uses the Alibaba Cloud OpenAPI <b>ACS3-HMAC-SHA256</b> signature (business gateway signature is not required). The HTTP body is an empty byte string.
        /// | Header | Type | Required | Description |
        /// | :--- | :--- | :---: | :--- |
        /// | Authorization | string | Yes | Alibaba Cloud POP ACS3 signature (<c>ACS3-HMAC-SHA256 Credential=...,SignedHeaders=...,Signature=...</c>). |
        /// | x-acs-action | string | Yes | Set to StreamVoice. |
        /// | x-acs-version | string | Yes | Set to <c>2026-12-19</c>. |
        /// | x-acs-date | string | Yes | UTC ISO 8601 time, accurate to seconds, such as <c>2026-12-19T08:00:00Z</c>. |
        /// | x-acs-signature-nonce | string | Yes | A unique random string for each handshake (UUID or random hexadecimal string). |
        /// | x-acs-content-sha256 | string | Yes | SHA-256 digest of an empty body: <c>e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855</c>. |
        /// | x-acs-security-token | string | No | Required when using STS temporary credentials. Must be included in the signature. |</h2>
        /// <h2>3. Upstream frame protocol (client to server)</h2>
        /// <para>The standard upstream sequence for one turn of interaction is: <b>1. Send a <c>run-task</c> text frame -&gt; 2. Continuously send binary audio frames after receiving <c>task-started</c> -&gt; 3. Send a <c>finish-audio</c> text frame</b> (send <c>cancel-task</c> if you need to cancel midway).</para>
        /// <h3>3.1 <c>run-task</c>: Start a task</h3>
        /// <para>Send within <b>10 seconds</b> after a successful handshake. Each connection allows only one such frame.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Field</th>
        /// <th align="left">Type</th>
        /// <th align="center">Required</th>
        /// <th align="center">Default value</th>
        /// <th align="left">Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">header.action</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">Set to <c>&quot;run-task&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.appId</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The ID of the authorization business application (1 to 128 characters).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.sessionId</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The session ID (<c>[A-Za-z0-9._-]{1,128}</c>). Reuse this ID for multi-turn conversations.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.requestId</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The business request ID for the current turn (<c>[A-Za-z0-9._-]{1,128}</c>). The <c>gw-ingress-</c> prefix is not allowed.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.historyOwner</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The session information host: <c>CLIENT</c> or <c>GATEWAY</c>. <b>The Qwen service stores session information only when the Settings is <c>GATEWAY</c>. Otherwise, it does not store session information</b>. This value cannot be switched within the same session.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.userId</td>
        /// <td align="left">string</td>
        /// <td align="center">No</td>
        /// <td align="center">anonymity</td>
        /// <td align="left">The user ID within the application (up to 256 characters).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">params</td>
        /// <td align="left">object</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>{}</c></td>
        /// <td align="left">The business parameters passed through to the agent (for example, pass <c>&quot;deepthink&quot;: &quot;true&quot;</c> if deep thinking is enabled). Do not pass <c>directAgent</c> for interactive voice response.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">data.messages</td>
        /// <td align="left">array</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">The additional image and text <c>user</c> messages for the current turn (limited to 1 message, supports content blocks such as <c>text</c> and <c>image_url</c>, and supports URLs or Base64 data URLs). Do not include historical messages here.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.taskGroup</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">Set to <c>&quot;audio&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.task</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">Set to <c>&quot;voice&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.asr.format</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The format of the input binary audio: <c>pcm</c>, <c>wav</c>, or <c>opus</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.asr.sampleRate</td>
        /// <td align="left">integer</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The sampling rate of the input audio in Hz, such as <c>16000</c> or <c>8000</c>. This must match the actual audio.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.asr.languageHints</td>
        /// <td align="left">string[]</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">The language hints (up to 4 items), such as <c>[&quot;zh&quot;]</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.voice</td>
        /// <td align="left">string</td>
        /// <td align="center">No</td>
        /// <td align="center">Default voice of the service</td>
        /// <td align="left">The identity of the active voice.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.format</td>
        /// <td align="left">string</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>&quot;mp3&quot;</c></td>
        /// <td align="left">The format of the output synthesized audio: <c>mp3</c> or <c>pcm</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.sampleRate</td>
        /// <td align="left">integer</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>22050</c></td>
        /// <td align="left">The output sampling rate in Hz: <c>8000</c>, <c>16000</c>, <c>22050</c>, <c>24000</c>, <c>44100</c>, or <c>48000</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.volume</td>
        /// <td align="left">integer</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>50</c></td>
        /// <td align="left">The volume (<c>0</c> to <c>100</c>).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.rate</td>
        /// <td align="left">number</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>1.0</c></td>
        /// <td align="left">The speech rate multiplier (<c>0.5</c> to <c>2.0</c>).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.input.context</td>
        /// <td align="left">array</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">The ASR recognition context hints (such as names and Glossary). These are not used as agent history.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.input.history</td>
        /// <td align="left">array</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">Can be passed only when <c>historyOwner=CLIENT</c>. Include the complete previous <c>user</c>/<c>assistant</c> question-and-answer pairs (excluding the current turn). Omit this field in <c>GATEWAY</c> pattern.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><b>Minimum request example (<c>run-task</c>)</b>:</td>
        /// <td align="left"></td>
        /// <td align="center"></td>
        /// <td align="center"></td>
        /// <td align="left"></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;header&quot;: { &quot;action&quot;: &quot;run-task&quot; },
        ///   &quot;communication&quot;: {
        ///     &quot;appId&quot;: &quot;your-app&quot;,
        ///     &quot;sessionId&quot;: &quot;session-001&quot;,
        ///     &quot;requestId&quot;: &quot;voice-001&quot;,
        ///     &quot;historyOwner&quot;: &quot;GATEWAY&quot;
        ///   },
        ///   &quot;payload&quot;: {
        ///     &quot;taskGroup&quot;: &quot;audio&quot;,
        ///     &quot;task&quot;: &quot;voice&quot;,
        ///     &quot;parameters&quot;: {
        ///       &quot;asr&quot;: { &quot;format&quot;: &quot;pcm&quot;, &quot;sampleRate&quot;: 16000 },
        ///       &quot;tts&quot;: { &quot;format&quot;: &quot;mp3&quot;, &quot;sampleRate&quot;: 22050 }
        ///     }
        ///   }
        /// }
        /// </c></pre>
        /// <h3>3.2 Upload audio frames and end/cancel control frames</h3>
        /// <list type="bullet">
        /// <item><description><b>Audio upload (WebSocket binary frame)</b>: After receiving <c>task-started</c> from the server, continuously send raw audio byte streams in chunks of approximately 100 ms (about 3,200 bytes for 16 kHz 16-bit mono PCM). Each frame must not exceed 64 KiB, and the rate must not exceed 50 frames per second.</description></item>
        /// <item><description><b>End audio input (text frame)</b>: Send this after all audio is sent. Note: Do not close the connection after sending this frame. Continue to read downstream recognition, responses, and synthesized audio.</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;finish-audio&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <list type="bullet">
        /// <item><description><b>Actively cancel the current turn (text frame)</b>:</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;cancel-task&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <hr>
        /// <h2>4. Downstream response protocol (server to client)</h2>
        /// <h2>The server pushes <b>UTF-8 JSON event frames</b> and <b>binary TTS audio frames</b>. After each <c>tts / sentence-synthesis</c> event, the immediately following WebSocket <b>binary frame</b> contains the audio bytes for that sentence (decode and play according to <c>tts.format</c> and <c>tts.sampleRate</c>).
        /// ### 4.1 Event field descriptions
        /// | Field | Type | Occurrence | Description |
        /// | :--- | :--- | :--- | :--- |
        /// | header.event | string | Always | The event type: <c>task-started</c>, <c>result-generated</c>, <c>heartbeat</c>, <c>task-finished</c>, <c>task-failed</c>, or <c>task-canceled</c>. |
        /// | communication.requestId | string | When a valid request ID is known | The same as the requestId in the <c>run-task</c> frame for the current turn. |
        /// | payload.stage | string | <c>task-started</c>, <c>task-failed</c>, or <c>task-canceled</c> | The current or terminated stage: <c>request</c>, <c>asr</c>, <c>agent</c>, or <c>tts</c>. |
        /// | payload.status | string | <c>task-canceled</c> | Fixed to <c>&quot;CANCELED&quot;</c>. |
        /// | payload.retryable | boolean | <c>task-failed</c> | Specifies whether you can retry by creating a new connection. Even if this is <c>true</c>, you must reconnect and re-sign the request. Resuming the original task is not supported. |
        /// | payload.output.stage | string | <c>result-generated</c> | The stage to which the output belongs: <c>asr</c>, <c>agent</c>, or <c>tts</c>. |
        /// | payload.output.type | string | <c>agent</c> or <c>tts</c> | For <c>agent</c>: <c>response</c> (complete response, recommended) or <c>progress</c> (progress status bar). For <c>tts</c>: <c>sentence-begin</c>, <c>sentence-synthesis</c>, or <c>sentence-end</c>. |
        /// | payload.output.text | string | Final <c>asr</c> transcript or <c>agent</c> compatible final text | The final speech recognition text or the complete response text. |
        /// | payload.output.delta | string | <c>agent</c> compatible incremental text | The incremental text fragment of the response. Do not concatenate this repeatedly if you have already consumed <c>type=response</c>. |
        /// | payload.output.response | object | <c>agent</c> (<c>type=response</c>) | The business response object with the same structure as the Chat API (including data.messages). |
        /// | payload.output.sentence | object | <c>tts</c> | The sentence information: <c>index</c> (sentence sequence number). Includes the <c>text</c> of the sentence during <c>sentence-begin</c>. |
        /// | error | object | <c>task-failed</c> | The error details, including <c>code</c>, <c>message</c>, and <c>requestId</c>. |
        /// ### 4.2 Typical downstream event examples
        /// <c>json // 1. Task accepted (start uploading binary audio after receiving this) {&quot;header&quot;:{&quot;event&quot;:&quot;task-started&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;}} // 2. Final ASR recognition result {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;text&quot;:&quot;How is the weather in Hangzhou today?&quot;,&quot;final&quot;:true}}} // 3. Agent response (recommended to consume type=response) {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;agent&quot;,&quot;type&quot;:&quot;response&quot;,&quot;event&quot;:&quot;message&quot;,&quot;response&quot;:{&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;,&quot;sessionId&quot;:&quot;session-001&quot;,&quot;appId&quot;:&quot;your-app&quot;,&quot;responseId&quot;:1},&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;It is cloudy in Hangzhou today, with a temperature of 18°C.&quot;}]}}}}} // 4. TTS sentence start -&gt; synthesis header (followed immediately by a binary audio frame) -&gt; sentence end {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-begin&quot;,&quot;sentence&quot;:{&quot;index&quot;:0,&quot;text&quot;:&quot;It is cloudy in Hangzhou today, with a temperature of 18°C.&quot;}}}} {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-synthesis&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // [Followed immediately by a WebSocket binary audio data frame] {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-end&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // 5. Entire turn completed (the server then closes the connection) {&quot;header&quot;:{&quot;event&quot;:&quot;task-finished&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{}} // 6. Entire turn failed {&quot;header&quot;:{&quot;event&quot;:&quot;task-failed&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;retryable&quot;:false},&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST_ERROR&quot;,&quot;message&quot;:&quot;No valid speech recognized&quot;,&quot;requestId&quot;:&quot;voice-001&quot;}} </c></h2>
        /// <h2>5. Error codes and connection constraints.</h2>
        /// <h3>5.1 Common error codes (<c>task-failed</c>)</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">error.code</th>
        /// <th align="left">Common cause</th>
        /// <th align="left">Solution</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>AUTHENTICATION_ERROR</c></td>
        /// <td align="left">Authentication failed</td>
        /// <td align="left">Verify your Alibaba Cloud AccessKey ID/AccessKey secret or STS credentials and signature, then reconnect.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>INVALID_REQUEST_ERROR</c></td>
        /// <td align="left">Incorrect parameters or frame sequence, audio exceeds limits or times out, no valid speech recognized, or content moderation rejected</td>
        /// <td align="left">Check the input parameters and audio data based on payload.stage and error.message.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>PERMISSION_ERROR</c></td>
        /// <td align="left">Service not activated, plan not upgraded to support voice, or no application permissions</td>
        /// <td align="left">Check the entitlement status in OpenService and ManageAgentEntitlements.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>QUOTA_EXCEED_ERROR</c></td>
        /// <td align="left">Concurrency, rate, or quota exceeded</td>
        /// <td align="left">Reduce the concurrency rate and check your quota.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>SERVER_ERROR</c></td>
        /// <td align="left">ASR, agent, or TTS processing exception</td>
        /// <td align="left">Record the requestId and payload.stage, and decide whether to reconnect and retry based on retryable.</td>
        /// </tr>
        /// </tbody></table>
        /// <remarks>
        /// <para>If the handshake phase does not return <c>101</c> (such as <c>401</c>, <c>403</c>, <c>429</c>, or <c>5xx</c>), check the error code and <c>x-acs-request-id</c> in the HTTP response.</para>
        /// </remarks>
        /// <h3>5.2 Default timeout and quota values</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Constraint</th>
        /// <th align="left">Default rule</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">Waiting for <c>run-task</c> after handshake, waiting for the first audio frame after <c>task-started</c>, interval between audio frames, and time from the last frame to <c>finish-audio</c></td>
        /// <td align="left">10 seconds for each</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Upstream audio frame size and rate</td>
        /// <td align="left">Maximum 64 KiB per frame and up to 50 frames per second</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Cumulative upstream audio size per turn</td>
        /// <td align="left">Default maximum of 2.4 MB (also subject to an estimated byte limit of approximately 75 seconds)</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Maximum connection keep-alive time</td>
        /// <td align="left">Default 300 seconds</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Idle heartbeat</td>
        /// <td align="left">Sends a <c>heartbeat</c> text frame approximately every 10 seconds (no reply required). Native WebSocket Ping is sent approximately every 20 seconds (the client library automatically replies with Pong).</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// StreamVoiceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StreamVoiceResponse
        /// </returns>
        public async Task<StreamVoiceResponse> StreamVoiceWithOptionsAsync(StreamVoiceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StreamVoice",
                Version = "2026-12-19",
                Protocol = "HTTPS",
                Pathname = "/v1/api/voice",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StreamVoiceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Uploads voice audio over WebSocket and receives recognized text, agent responses, and synthesized audio, supporting image and text auxiliary input, recognition context, and multi-turn conversations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para><b>Read before you begin</b></para>
        /// <ol>
        /// <item><description>This API is based on the <b>WebSocket</b> protocol (<c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c>). Use a WebSocket client that supports custom handshake request headers on the server side for integration. OpenAPI online debugging, standard HTTP SDKs, and native browser WebSocket cannot complete the handshake.</description></item>
        /// <item><description>Before using this API for the first time, invoke OpenService to activate the service, and use ManageAgentEntitlements to confirm that a plan supporting real-time voice (<c>FLAGSHIP</c> or <c>PROFESSIONAL</c> with <c>effective=true</c>) is activated.</description></item>
        /// <item><description>Each WebSocket connection processes only <b>one turn</b> of interactive voice response. For the next turn, you must re-establish the connection and re-sign the request. Reuse communication.sessionId to continue multi-turn conversations.</description></item>
        /// </ol>
        /// </remarks>
        /// <h2>1. Basic API information</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Item</th>
        /// <th align="left">Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">Connection endpoint</td>
        /// <td align="left"><c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">Protocol and method</td>
        /// <td align="left"><c>GET /v1/api/voice</c> (HTTP Upgrade to WebSocket, returns <c>101 Switching Protocols</c> upon successful handshake)</td>
        /// </tr>
        /// <tr>
        /// <td align="left">API name and version</td>
        /// <td align="left">StreamVoice / <c>2026-12-19</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">RAM action</td>
        /// <td align="left"><c>qwenb2bchat:StreamVoice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">Upstream frame types</td>
        /// <td align="left">UTF-8 JSON text control frames (<c>run-task</c> / <c>finish-audio</c> / <c>cancel-task</c>) and binary audio frames</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Downstream frame types</td>
        /// <td align="left">UTF-8 JSON event frames (VoiceEvent) and binary TTS synthesized audio frames</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Capability boundaries</td>
        /// <td align="left">Sequentially completes final ASR recognition, agent responses, cards, and progress messages, and sentence-by-sentence TTS synthesis. Does not support partial ASR results, full-duplex interruption, multi-turn conversations over a single connection, or resumable transmission after disconnection.</td>
        /// </tr>
        /// </tbody></table>
        /// <hr>
        /// <h2>2. Handshake request headers and authentication</h2>
        /// <h2>The handshake phase uses the Alibaba Cloud OpenAPI <b>ACS3-HMAC-SHA256</b> signature (business gateway signature is not required). The HTTP body is an empty byte string.
        /// | Header | Type | Required | Description |
        /// | :--- | :--- | :---: | :--- |
        /// | Authorization | string | Yes | Alibaba Cloud POP ACS3 signature (<c>ACS3-HMAC-SHA256 Credential=...,SignedHeaders=...,Signature=...</c>). |
        /// | x-acs-action | string | Yes | Set to StreamVoice. |
        /// | x-acs-version | string | Yes | Set to <c>2026-12-19</c>. |
        /// | x-acs-date | string | Yes | UTC ISO 8601 time, accurate to seconds, such as <c>2026-12-19T08:00:00Z</c>. |
        /// | x-acs-signature-nonce | string | Yes | A unique random string for each handshake (UUID or random hexadecimal string). |
        /// | x-acs-content-sha256 | string | Yes | SHA-256 digest of an empty body: <c>e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855</c>. |
        /// | x-acs-security-token | string | No | Required when using STS temporary credentials. Must be included in the signature. |</h2>
        /// <h2>3. Upstream frame protocol (client to server)</h2>
        /// <para>The standard upstream sequence for one turn of interaction is: <b>1. Send a <c>run-task</c> text frame -&gt; 2. Continuously send binary audio frames after receiving <c>task-started</c> -&gt; 3. Send a <c>finish-audio</c> text frame</b> (send <c>cancel-task</c> if you need to cancel midway).</para>
        /// <h3>3.1 <c>run-task</c>: Start a task</h3>
        /// <para>Send within <b>10 seconds</b> after a successful handshake. Each connection allows only one such frame.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Field</th>
        /// <th align="left">Type</th>
        /// <th align="center">Required</th>
        /// <th align="center">Default value</th>
        /// <th align="left">Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">header.action</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">Set to <c>&quot;run-task&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.appId</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The ID of the authorization business application (1 to 128 characters).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.sessionId</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The session ID (<c>[A-Za-z0-9._-]{1,128}</c>). Reuse this ID for multi-turn conversations.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.requestId</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The business request ID for the current turn (<c>[A-Za-z0-9._-]{1,128}</c>). The <c>gw-ingress-</c> prefix is not allowed.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.historyOwner</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The session information host: <c>CLIENT</c> or <c>GATEWAY</c>. <b>The Qwen service stores session information only when the Settings is <c>GATEWAY</c>. Otherwise, it does not store session information</b>. This value cannot be switched within the same session.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.userId</td>
        /// <td align="left">string</td>
        /// <td align="center">No</td>
        /// <td align="center">anonymity</td>
        /// <td align="left">The user ID within the application (up to 256 characters).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">params</td>
        /// <td align="left">object</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>{}</c></td>
        /// <td align="left">The business parameters passed through to the agent (for example, pass <c>&quot;deepthink&quot;: &quot;true&quot;</c> if deep thinking is enabled). Do not pass <c>directAgent</c> for interactive voice response.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">data.messages</td>
        /// <td align="left">array</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">The additional image and text <c>user</c> messages for the current turn (limited to 1 message, supports content blocks such as <c>text</c> and <c>image_url</c>, and supports URLs or Base64 data URLs). Do not include historical messages here.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.taskGroup</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">Set to <c>&quot;audio&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.task</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">Set to <c>&quot;voice&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.asr.format</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The format of the input binary audio: <c>pcm</c>, <c>wav</c>, or <c>opus</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.asr.sampleRate</td>
        /// <td align="left">integer</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The sampling rate of the input audio in Hz, such as <c>16000</c> or <c>8000</c>. This must match the actual audio.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.asr.languageHints</td>
        /// <td align="left">string[]</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">The language hints (up to 4 items), such as <c>[&quot;zh&quot;]</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.voice</td>
        /// <td align="left">string</td>
        /// <td align="center">No</td>
        /// <td align="center">Default voice of the service</td>
        /// <td align="left">The identity of the active voice.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.format</td>
        /// <td align="left">string</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>&quot;mp3&quot;</c></td>
        /// <td align="left">The format of the output synthesized audio: <c>mp3</c> or <c>pcm</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.sampleRate</td>
        /// <td align="left">integer</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>22050</c></td>
        /// <td align="left">The output sampling rate in Hz: <c>8000</c>, <c>16000</c>, <c>22050</c>, <c>24000</c>, <c>44100</c>, or <c>48000</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.volume</td>
        /// <td align="left">integer</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>50</c></td>
        /// <td align="left">The volume (<c>0</c> to <c>100</c>).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.rate</td>
        /// <td align="left">number</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>1.0</c></td>
        /// <td align="left">The speech rate multiplier (<c>0.5</c> to <c>2.0</c>).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.input.context</td>
        /// <td align="left">array</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">The ASR recognition context hints (such as names and Glossary). These are not used as agent history.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.input.history</td>
        /// <td align="left">array</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">Can be passed only when <c>historyOwner=CLIENT</c>. Include the complete previous <c>user</c>/<c>assistant</c> question-and-answer pairs (excluding the current turn). Omit this field in <c>GATEWAY</c> pattern.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><b>Minimum request example (<c>run-task</c>)</b>:</td>
        /// <td align="left"></td>
        /// <td align="center"></td>
        /// <td align="center"></td>
        /// <td align="left"></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;header&quot;: { &quot;action&quot;: &quot;run-task&quot; },
        ///   &quot;communication&quot;: {
        ///     &quot;appId&quot;: &quot;your-app&quot;,
        ///     &quot;sessionId&quot;: &quot;session-001&quot;,
        ///     &quot;requestId&quot;: &quot;voice-001&quot;,
        ///     &quot;historyOwner&quot;: &quot;GATEWAY&quot;
        ///   },
        ///   &quot;payload&quot;: {
        ///     &quot;taskGroup&quot;: &quot;audio&quot;,
        ///     &quot;task&quot;: &quot;voice&quot;,
        ///     &quot;parameters&quot;: {
        ///       &quot;asr&quot;: { &quot;format&quot;: &quot;pcm&quot;, &quot;sampleRate&quot;: 16000 },
        ///       &quot;tts&quot;: { &quot;format&quot;: &quot;mp3&quot;, &quot;sampleRate&quot;: 22050 }
        ///     }
        ///   }
        /// }
        /// </c></pre>
        /// <h3>3.2 Upload audio frames and end/cancel control frames</h3>
        /// <list type="bullet">
        /// <item><description><b>Audio upload (WebSocket binary frame)</b>: After receiving <c>task-started</c> from the server, continuously send raw audio byte streams in chunks of approximately 100 ms (about 3,200 bytes for 16 kHz 16-bit mono PCM). Each frame must not exceed 64 KiB, and the rate must not exceed 50 frames per second.</description></item>
        /// <item><description><b>End audio input (text frame)</b>: Send this after all audio is sent. Note: Do not close the connection after sending this frame. Continue to read downstream recognition, responses, and synthesized audio.</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;finish-audio&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <list type="bullet">
        /// <item><description><b>Actively cancel the current turn (text frame)</b>:</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;cancel-task&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <hr>
        /// <h2>4. Downstream response protocol (server to client)</h2>
        /// <h2>The server pushes <b>UTF-8 JSON event frames</b> and <b>binary TTS audio frames</b>. After each <c>tts / sentence-synthesis</c> event, the immediately following WebSocket <b>binary frame</b> contains the audio bytes for that sentence (decode and play according to <c>tts.format</c> and <c>tts.sampleRate</c>).
        /// ### 4.1 Event field descriptions
        /// | Field | Type | Occurrence | Description |
        /// | :--- | :--- | :--- | :--- |
        /// | header.event | string | Always | The event type: <c>task-started</c>, <c>result-generated</c>, <c>heartbeat</c>, <c>task-finished</c>, <c>task-failed</c>, or <c>task-canceled</c>. |
        /// | communication.requestId | string | When a valid request ID is known | The same as the requestId in the <c>run-task</c> frame for the current turn. |
        /// | payload.stage | string | <c>task-started</c>, <c>task-failed</c>, or <c>task-canceled</c> | The current or terminated stage: <c>request</c>, <c>asr</c>, <c>agent</c>, or <c>tts</c>. |
        /// | payload.status | string | <c>task-canceled</c> | Fixed to <c>&quot;CANCELED&quot;</c>. |
        /// | payload.retryable | boolean | <c>task-failed</c> | Specifies whether you can retry by creating a new connection. Even if this is <c>true</c>, you must reconnect and re-sign the request. Resuming the original task is not supported. |
        /// | payload.output.stage | string | <c>result-generated</c> | The stage to which the output belongs: <c>asr</c>, <c>agent</c>, or <c>tts</c>. |
        /// | payload.output.type | string | <c>agent</c> or <c>tts</c> | For <c>agent</c>: <c>response</c> (complete response, recommended) or <c>progress</c> (progress status bar). For <c>tts</c>: <c>sentence-begin</c>, <c>sentence-synthesis</c>, or <c>sentence-end</c>. |
        /// | payload.output.text | string | Final <c>asr</c> transcript or <c>agent</c> compatible final text | The final speech recognition text or the complete response text. |
        /// | payload.output.delta | string | <c>agent</c> compatible incremental text | The incremental text fragment of the response. Do not concatenate this repeatedly if you have already consumed <c>type=response</c>. |
        /// | payload.output.response | object | <c>agent</c> (<c>type=response</c>) | The business response object with the same structure as the Chat API (including data.messages). |
        /// | payload.output.sentence | object | <c>tts</c> | The sentence information: <c>index</c> (sentence sequence number). Includes the <c>text</c> of the sentence during <c>sentence-begin</c>. |
        /// | error | object | <c>task-failed</c> | The error details, including <c>code</c>, <c>message</c>, and <c>requestId</c>. |
        /// ### 4.2 Typical downstream event examples
        /// <c>json // 1. Task accepted (start uploading binary audio after receiving this) {&quot;header&quot;:{&quot;event&quot;:&quot;task-started&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;}} // 2. Final ASR recognition result {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;text&quot;:&quot;How is the weather in Hangzhou today?&quot;,&quot;final&quot;:true}}} // 3. Agent response (recommended to consume type=response) {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;agent&quot;,&quot;type&quot;:&quot;response&quot;,&quot;event&quot;:&quot;message&quot;,&quot;response&quot;:{&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;,&quot;sessionId&quot;:&quot;session-001&quot;,&quot;appId&quot;:&quot;your-app&quot;,&quot;responseId&quot;:1},&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;It is cloudy in Hangzhou today, with a temperature of 18°C.&quot;}]}}}}} // 4. TTS sentence start -&gt; synthesis header (followed immediately by a binary audio frame) -&gt; sentence end {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-begin&quot;,&quot;sentence&quot;:{&quot;index&quot;:0,&quot;text&quot;:&quot;It is cloudy in Hangzhou today, with a temperature of 18°C.&quot;}}}} {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-synthesis&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // [Followed immediately by a WebSocket binary audio data frame] {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-end&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // 5. Entire turn completed (the server then closes the connection) {&quot;header&quot;:{&quot;event&quot;:&quot;task-finished&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{}} // 6. Entire turn failed {&quot;header&quot;:{&quot;event&quot;:&quot;task-failed&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;retryable&quot;:false},&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST_ERROR&quot;,&quot;message&quot;:&quot;No valid speech recognized&quot;,&quot;requestId&quot;:&quot;voice-001&quot;}} </c></h2>
        /// <h2>5. Error codes and connection constraints.</h2>
        /// <h3>5.1 Common error codes (<c>task-failed</c>)</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">error.code</th>
        /// <th align="left">Common cause</th>
        /// <th align="left">Solution</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>AUTHENTICATION_ERROR</c></td>
        /// <td align="left">Authentication failed</td>
        /// <td align="left">Verify your Alibaba Cloud AccessKey ID/AccessKey secret or STS credentials and signature, then reconnect.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>INVALID_REQUEST_ERROR</c></td>
        /// <td align="left">Incorrect parameters or frame sequence, audio exceeds limits or times out, no valid speech recognized, or content moderation rejected</td>
        /// <td align="left">Check the input parameters and audio data based on payload.stage and error.message.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>PERMISSION_ERROR</c></td>
        /// <td align="left">Service not activated, plan not upgraded to support voice, or no application permissions</td>
        /// <td align="left">Check the entitlement status in OpenService and ManageAgentEntitlements.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>QUOTA_EXCEED_ERROR</c></td>
        /// <td align="left">Concurrency, rate, or quota exceeded</td>
        /// <td align="left">Reduce the concurrency rate and check your quota.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>SERVER_ERROR</c></td>
        /// <td align="left">ASR, agent, or TTS processing exception</td>
        /// <td align="left">Record the requestId and payload.stage, and decide whether to reconnect and retry based on retryable.</td>
        /// </tr>
        /// </tbody></table>
        /// <remarks>
        /// <para>If the handshake phase does not return <c>101</c> (such as <c>401</c>, <c>403</c>, <c>429</c>, or <c>5xx</c>), check the error code and <c>x-acs-request-id</c> in the HTTP response.</para>
        /// </remarks>
        /// <h3>5.2 Default timeout and quota values</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Constraint</th>
        /// <th align="left">Default rule</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">Waiting for <c>run-task</c> after handshake, waiting for the first audio frame after <c>task-started</c>, interval between audio frames, and time from the last frame to <c>finish-audio</c></td>
        /// <td align="left">10 seconds for each</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Upstream audio frame size and rate</td>
        /// <td align="left">Maximum 64 KiB per frame and up to 50 frames per second</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Cumulative upstream audio size per turn</td>
        /// <td align="left">Default maximum of 2.4 MB (also subject to an estimated byte limit of approximately 75 seconds)</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Maximum connection keep-alive time</td>
        /// <td align="left">Default 300 seconds</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Idle heartbeat</td>
        /// <td align="left">Sends a <c>heartbeat</c> text frame approximately every 10 seconds (no reply required). Native WebSocket Ping is sent approximately every 20 seconds (the client library automatically replies with Pong).</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// StreamVoiceRequest
        /// </param>
        /// 
        /// <returns>
        /// StreamVoiceResponse
        /// </returns>
        public StreamVoiceResponse StreamVoice(StreamVoiceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return StreamVoiceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Uploads voice audio over WebSocket and receives recognized text, agent responses, and synthesized audio, supporting image and text auxiliary input, recognition context, and multi-turn conversations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para><b>Read before you begin</b></para>
        /// <ol>
        /// <item><description>This API is based on the <b>WebSocket</b> protocol (<c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c>). Use a WebSocket client that supports custom handshake request headers on the server side for integration. OpenAPI online debugging, standard HTTP SDKs, and native browser WebSocket cannot complete the handshake.</description></item>
        /// <item><description>Before using this API for the first time, invoke OpenService to activate the service, and use ManageAgentEntitlements to confirm that a plan supporting real-time voice (<c>FLAGSHIP</c> or <c>PROFESSIONAL</c> with <c>effective=true</c>) is activated.</description></item>
        /// <item><description>Each WebSocket connection processes only <b>one turn</b> of interactive voice response. For the next turn, you must re-establish the connection and re-sign the request. Reuse communication.sessionId to continue multi-turn conversations.</description></item>
        /// </ol>
        /// </remarks>
        /// <h2>1. Basic API information</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Item</th>
        /// <th align="left">Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">Connection endpoint</td>
        /// <td align="left"><c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">Protocol and method</td>
        /// <td align="left"><c>GET /v1/api/voice</c> (HTTP Upgrade to WebSocket, returns <c>101 Switching Protocols</c> upon successful handshake)</td>
        /// </tr>
        /// <tr>
        /// <td align="left">API name and version</td>
        /// <td align="left">StreamVoice / <c>2026-12-19</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">RAM action</td>
        /// <td align="left"><c>qwenb2bchat:StreamVoice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">Upstream frame types</td>
        /// <td align="left">UTF-8 JSON text control frames (<c>run-task</c> / <c>finish-audio</c> / <c>cancel-task</c>) and binary audio frames</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Downstream frame types</td>
        /// <td align="left">UTF-8 JSON event frames (VoiceEvent) and binary TTS synthesized audio frames</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Capability boundaries</td>
        /// <td align="left">Sequentially completes final ASR recognition, agent responses, cards, and progress messages, and sentence-by-sentence TTS synthesis. Does not support partial ASR results, full-duplex interruption, multi-turn conversations over a single connection, or resumable transmission after disconnection.</td>
        /// </tr>
        /// </tbody></table>
        /// <hr>
        /// <h2>2. Handshake request headers and authentication</h2>
        /// <h2>The handshake phase uses the Alibaba Cloud OpenAPI <b>ACS3-HMAC-SHA256</b> signature (business gateway signature is not required). The HTTP body is an empty byte string.
        /// | Header | Type | Required | Description |
        /// | :--- | :--- | :---: | :--- |
        /// | Authorization | string | Yes | Alibaba Cloud POP ACS3 signature (<c>ACS3-HMAC-SHA256 Credential=...,SignedHeaders=...,Signature=...</c>). |
        /// | x-acs-action | string | Yes | Set to StreamVoice. |
        /// | x-acs-version | string | Yes | Set to <c>2026-12-19</c>. |
        /// | x-acs-date | string | Yes | UTC ISO 8601 time, accurate to seconds, such as <c>2026-12-19T08:00:00Z</c>. |
        /// | x-acs-signature-nonce | string | Yes | A unique random string for each handshake (UUID or random hexadecimal string). |
        /// | x-acs-content-sha256 | string | Yes | SHA-256 digest of an empty body: <c>e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855</c>. |
        /// | x-acs-security-token | string | No | Required when using STS temporary credentials. Must be included in the signature. |</h2>
        /// <h2>3. Upstream frame protocol (client to server)</h2>
        /// <para>The standard upstream sequence for one turn of interaction is: <b>1. Send a <c>run-task</c> text frame -&gt; 2. Continuously send binary audio frames after receiving <c>task-started</c> -&gt; 3. Send a <c>finish-audio</c> text frame</b> (send <c>cancel-task</c> if you need to cancel midway).</para>
        /// <h3>3.1 <c>run-task</c>: Start a task</h3>
        /// <para>Send within <b>10 seconds</b> after a successful handshake. Each connection allows only one such frame.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Field</th>
        /// <th align="left">Type</th>
        /// <th align="center">Required</th>
        /// <th align="center">Default value</th>
        /// <th align="left">Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">header.action</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">Set to <c>&quot;run-task&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.appId</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The ID of the authorization business application (1 to 128 characters).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.sessionId</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The session ID (<c>[A-Za-z0-9._-]{1,128}</c>). Reuse this ID for multi-turn conversations.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.requestId</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The business request ID for the current turn (<c>[A-Za-z0-9._-]{1,128}</c>). The <c>gw-ingress-</c> prefix is not allowed.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.historyOwner</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The session information host: <c>CLIENT</c> or <c>GATEWAY</c>. <b>The Qwen service stores session information only when the Settings is <c>GATEWAY</c>. Otherwise, it does not store session information</b>. This value cannot be switched within the same session.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">communication.userId</td>
        /// <td align="left">string</td>
        /// <td align="center">No</td>
        /// <td align="center">anonymity</td>
        /// <td align="left">The user ID within the application (up to 256 characters).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">params</td>
        /// <td align="left">object</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>{}</c></td>
        /// <td align="left">The business parameters passed through to the agent (for example, pass <c>&quot;deepthink&quot;: &quot;true&quot;</c> if deep thinking is enabled). Do not pass <c>directAgent</c> for interactive voice response.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">data.messages</td>
        /// <td align="left">array</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">The additional image and text <c>user</c> messages for the current turn (limited to 1 message, supports content blocks such as <c>text</c> and <c>image_url</c>, and supports URLs or Base64 data URLs). Do not include historical messages here.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.taskGroup</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">Set to <c>&quot;audio&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.task</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">Set to <c>&quot;voice&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.asr.format</td>
        /// <td align="left">string</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The format of the input binary audio: <c>pcm</c>, <c>wav</c>, or <c>opus</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.asr.sampleRate</td>
        /// <td align="left">integer</td>
        /// <td align="center">Yes</td>
        /// <td align="center">-</td>
        /// <td align="left">The sampling rate of the input audio in Hz, such as <c>16000</c> or <c>8000</c>. This must match the actual audio.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.asr.languageHints</td>
        /// <td align="left">string[]</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">The language hints (up to 4 items), such as <c>[&quot;zh&quot;]</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.voice</td>
        /// <td align="left">string</td>
        /// <td align="center">No</td>
        /// <td align="center">Default voice of the service</td>
        /// <td align="left">The identity of the active voice.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.format</td>
        /// <td align="left">string</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>&quot;mp3&quot;</c></td>
        /// <td align="left">The format of the output synthesized audio: <c>mp3</c> or <c>pcm</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.sampleRate</td>
        /// <td align="left">integer</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>22050</c></td>
        /// <td align="left">The output sampling rate in Hz: <c>8000</c>, <c>16000</c>, <c>22050</c>, <c>24000</c>, <c>44100</c>, or <c>48000</c>.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.volume</td>
        /// <td align="left">integer</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>50</c></td>
        /// <td align="left">The volume (<c>0</c> to <c>100</c>).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.parameters.tts.rate</td>
        /// <td align="left">number</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>1.0</c></td>
        /// <td align="left">The speech rate multiplier (<c>0.5</c> to <c>2.0</c>).</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.input.context</td>
        /// <td align="left">array</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">The ASR recognition context hints (such as names and Glossary). These are not used as agent history.</td>
        /// </tr>
        /// <tr>
        /// <td align="left">payload.input.history</td>
        /// <td align="left">array</td>
        /// <td align="center">No</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">Can be passed only when <c>historyOwner=CLIENT</c>. Include the complete previous <c>user</c>/<c>assistant</c> question-and-answer pairs (excluding the current turn). Omit this field in <c>GATEWAY</c> pattern.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><b>Minimum request example (<c>run-task</c>)</b>:</td>
        /// <td align="left"></td>
        /// <td align="center"></td>
        /// <td align="center"></td>
        /// <td align="left"></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-json">{
        ///   &quot;header&quot;: { &quot;action&quot;: &quot;run-task&quot; },
        ///   &quot;communication&quot;: {
        ///     &quot;appId&quot;: &quot;your-app&quot;,
        ///     &quot;sessionId&quot;: &quot;session-001&quot;,
        ///     &quot;requestId&quot;: &quot;voice-001&quot;,
        ///     &quot;historyOwner&quot;: &quot;GATEWAY&quot;
        ///   },
        ///   &quot;payload&quot;: {
        ///     &quot;taskGroup&quot;: &quot;audio&quot;,
        ///     &quot;task&quot;: &quot;voice&quot;,
        ///     &quot;parameters&quot;: {
        ///       &quot;asr&quot;: { &quot;format&quot;: &quot;pcm&quot;, &quot;sampleRate&quot;: 16000 },
        ///       &quot;tts&quot;: { &quot;format&quot;: &quot;mp3&quot;, &quot;sampleRate&quot;: 22050 }
        ///     }
        ///   }
        /// }
        /// </c></pre>
        /// <h3>3.2 Upload audio frames and end/cancel control frames</h3>
        /// <list type="bullet">
        /// <item><description><b>Audio upload (WebSocket binary frame)</b>: After receiving <c>task-started</c> from the server, continuously send raw audio byte streams in chunks of approximately 100 ms (about 3,200 bytes for 16 kHz 16-bit mono PCM). Each frame must not exceed 64 KiB, and the rate must not exceed 50 frames per second.</description></item>
        /// <item><description><b>End audio input (text frame)</b>: Send this after all audio is sent. Note: Do not close the connection after sending this frame. Continue to read downstream recognition, responses, and synthesized audio.</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;finish-audio&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <list type="bullet">
        /// <item><description><b>Actively cancel the current turn (text frame)</b>:</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;cancel-task&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <hr>
        /// <h2>4. Downstream response protocol (server to client)</h2>
        /// <h2>The server pushes <b>UTF-8 JSON event frames</b> and <b>binary TTS audio frames</b>. After each <c>tts / sentence-synthesis</c> event, the immediately following WebSocket <b>binary frame</b> contains the audio bytes for that sentence (decode and play according to <c>tts.format</c> and <c>tts.sampleRate</c>).
        /// ### 4.1 Event field descriptions
        /// | Field | Type | Occurrence | Description |
        /// | :--- | :--- | :--- | :--- |
        /// | header.event | string | Always | The event type: <c>task-started</c>, <c>result-generated</c>, <c>heartbeat</c>, <c>task-finished</c>, <c>task-failed</c>, or <c>task-canceled</c>. |
        /// | communication.requestId | string | When a valid request ID is known | The same as the requestId in the <c>run-task</c> frame for the current turn. |
        /// | payload.stage | string | <c>task-started</c>, <c>task-failed</c>, or <c>task-canceled</c> | The current or terminated stage: <c>request</c>, <c>asr</c>, <c>agent</c>, or <c>tts</c>. |
        /// | payload.status | string | <c>task-canceled</c> | Fixed to <c>&quot;CANCELED&quot;</c>. |
        /// | payload.retryable | boolean | <c>task-failed</c> | Specifies whether you can retry by creating a new connection. Even if this is <c>true</c>, you must reconnect and re-sign the request. Resuming the original task is not supported. |
        /// | payload.output.stage | string | <c>result-generated</c> | The stage to which the output belongs: <c>asr</c>, <c>agent</c>, or <c>tts</c>. |
        /// | payload.output.type | string | <c>agent</c> or <c>tts</c> | For <c>agent</c>: <c>response</c> (complete response, recommended) or <c>progress</c> (progress status bar). For <c>tts</c>: <c>sentence-begin</c>, <c>sentence-synthesis</c>, or <c>sentence-end</c>. |
        /// | payload.output.text | string | Final <c>asr</c> transcript or <c>agent</c> compatible final text | The final speech recognition text or the complete response text. |
        /// | payload.output.delta | string | <c>agent</c> compatible incremental text | The incremental text fragment of the response. Do not concatenate this repeatedly if you have already consumed <c>type=response</c>. |
        /// | payload.output.response | object | <c>agent</c> (<c>type=response</c>) | The business response object with the same structure as the Chat API (including data.messages). |
        /// | payload.output.sentence | object | <c>tts</c> | The sentence information: <c>index</c> (sentence sequence number). Includes the <c>text</c> of the sentence during <c>sentence-begin</c>. |
        /// | error | object | <c>task-failed</c> | The error details, including <c>code</c>, <c>message</c>, and <c>requestId</c>. |
        /// ### 4.2 Typical downstream event examples
        /// <c>json // 1. Task accepted (start uploading binary audio after receiving this) {&quot;header&quot;:{&quot;event&quot;:&quot;task-started&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;}} // 2. Final ASR recognition result {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;text&quot;:&quot;How is the weather in Hangzhou today?&quot;,&quot;final&quot;:true}}} // 3. Agent response (recommended to consume type=response) {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;agent&quot;,&quot;type&quot;:&quot;response&quot;,&quot;event&quot;:&quot;message&quot;,&quot;response&quot;:{&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;,&quot;sessionId&quot;:&quot;session-001&quot;,&quot;appId&quot;:&quot;your-app&quot;,&quot;responseId&quot;:1},&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;It is cloudy in Hangzhou today, with a temperature of 18°C.&quot;}]}}}}} // 4. TTS sentence start -&gt; synthesis header (followed immediately by a binary audio frame) -&gt; sentence end {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-begin&quot;,&quot;sentence&quot;:{&quot;index&quot;:0,&quot;text&quot;:&quot;It is cloudy in Hangzhou today, with a temperature of 18°C.&quot;}}}} {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-synthesis&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // [Followed immediately by a WebSocket binary audio data frame] {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-end&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // 5. Entire turn completed (the server then closes the connection) {&quot;header&quot;:{&quot;event&quot;:&quot;task-finished&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{}} // 6. Entire turn failed {&quot;header&quot;:{&quot;event&quot;:&quot;task-failed&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;retryable&quot;:false},&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST_ERROR&quot;,&quot;message&quot;:&quot;No valid speech recognized&quot;,&quot;requestId&quot;:&quot;voice-001&quot;}} </c></h2>
        /// <h2>5. Error codes and connection constraints.</h2>
        /// <h3>5.1 Common error codes (<c>task-failed</c>)</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">error.code</th>
        /// <th align="left">Common cause</th>
        /// <th align="left">Solution</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>AUTHENTICATION_ERROR</c></td>
        /// <td align="left">Authentication failed</td>
        /// <td align="left">Verify your Alibaba Cloud AccessKey ID/AccessKey secret or STS credentials and signature, then reconnect.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>INVALID_REQUEST_ERROR</c></td>
        /// <td align="left">Incorrect parameters or frame sequence, audio exceeds limits or times out, no valid speech recognized, or content moderation rejected</td>
        /// <td align="left">Check the input parameters and audio data based on payload.stage and error.message.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>PERMISSION_ERROR</c></td>
        /// <td align="left">Service not activated, plan not upgraded to support voice, or no application permissions</td>
        /// <td align="left">Check the entitlement status in OpenService and ManageAgentEntitlements.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>QUOTA_EXCEED_ERROR</c></td>
        /// <td align="left">Concurrency, rate, or quota exceeded</td>
        /// <td align="left">Reduce the concurrency rate and check your quota.</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>SERVER_ERROR</c></td>
        /// <td align="left">ASR, agent, or TTS processing exception</td>
        /// <td align="left">Record the requestId and payload.stage, and decide whether to reconnect and retry based on retryable.</td>
        /// </tr>
        /// </tbody></table>
        /// <remarks>
        /// <para>If the handshake phase does not return <c>101</c> (such as <c>401</c>, <c>403</c>, <c>429</c>, or <c>5xx</c>), check the error code and <c>x-acs-request-id</c> in the HTTP response.</para>
        /// </remarks>
        /// <h3>5.2 Default timeout and quota values</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">Constraint</th>
        /// <th align="left">Default rule</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">Waiting for <c>run-task</c> after handshake, waiting for the first audio frame after <c>task-started</c>, interval between audio frames, and time from the last frame to <c>finish-audio</c></td>
        /// <td align="left">10 seconds for each</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Upstream audio frame size and rate</td>
        /// <td align="left">Maximum 64 KiB per frame and up to 50 frames per second</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Cumulative upstream audio size per turn</td>
        /// <td align="left">Default maximum of 2.4 MB (also subject to an estimated byte limit of approximately 75 seconds)</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Maximum connection keep-alive time</td>
        /// <td align="left">Default 300 seconds</td>
        /// </tr>
        /// <tr>
        /// <td align="left">Idle heartbeat</td>
        /// <td align="left">Sends a <c>heartbeat</c> text frame approximately every 10 seconds (no reply required). Native WebSocket Ping is sent approximately every 20 seconds (the client library automatically replies with Pong).</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// StreamVoiceRequest
        /// </param>
        /// 
        /// <returns>
        /// StreamVoiceResponse
        /// </returns>
        public async Task<StreamVoiceResponse> StreamVoiceAsync(StreamVoiceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await StreamVoiceWithOptionsAsync(request, headers, runtime);
        }

    }
}
