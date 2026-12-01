// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.QwenB2BChat20261127.Models;

namespace AlibabaCloud.SDK.QwenB2BChat20261127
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
        /// <para>Sends text or multimodal messages for web-enabled conversations, supporting deep thinking, session history management, and full JSON or Server-Sent Events (SSE) streaming responses. Available agents and media capabilities depend on your activated services.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ChatRequest
        /// </param>
        /// <param name="headers">
        /// ChatHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ChatResponse
        /// </returns>
        public ChatResponse ChatWithOptions(ChatRequest request, ChatHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Accept))
            {
                realHeaders["Accept"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Accept);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XDashScopeSSE))
            {
                realHeaders["X-DashScope-SSE"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XDashScopeSSE);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWAccess))
            {
                realHeaders["X-GW-Access"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWAccess);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWNonce))
            {
                realHeaders["X-GW-Nonce"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWNonce);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWProtocol))
            {
                realHeaders["X-GW-Protocol"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWProtocol);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWSignature))
            {
                realHeaders["X-GW-Signature"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWSignature);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWTimestamp))
            {
                realHeaders["X-GW-Timestamp"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWTimestamp);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XRequestId))
            {
                realHeaders["X-Request-Id"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XRequestId);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "Chat",
                Version = "2026-11-27",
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
        /// <para>Sends text or multimodal messages for web-enabled conversations, supporting deep thinking, session history management, and full JSON or Server-Sent Events (SSE) streaming responses. Available agents and media capabilities depend on your activated services.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ChatRequest
        /// </param>
        /// <param name="headers">
        /// ChatHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ChatResponse
        /// </returns>
        public async Task<ChatResponse> ChatWithOptionsAsync(ChatRequest request, ChatHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Accept))
            {
                realHeaders["Accept"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Accept);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XDashScopeSSE))
            {
                realHeaders["X-DashScope-SSE"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XDashScopeSSE);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWAccess))
            {
                realHeaders["X-GW-Access"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWAccess);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWNonce))
            {
                realHeaders["X-GW-Nonce"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWNonce);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWProtocol))
            {
                realHeaders["X-GW-Protocol"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWProtocol);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWSignature))
            {
                realHeaders["X-GW-Signature"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWSignature);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWTimestamp))
            {
                realHeaders["X-GW-Timestamp"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWTimestamp);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XRequestId))
            {
                realHeaders["X-Request-Id"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XRequestId);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "Chat",
                Version = "2026-11-27",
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
        /// <para>Sends text or multimodal messages for web-enabled conversations, supporting deep thinking, session history management, and full JSON or Server-Sent Events (SSE) streaming responses. Available agents and media capabilities depend on your activated services.</para>
        /// </summary>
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
            ChatHeaders headers = new ChatHeaders();
            return ChatWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Sends text or multimodal messages for web-enabled conversations, supporting deep thinking, session history management, and full JSON or Server-Sent Events (SSE) streaming responses. Available agents and media capabilities depend on your activated services.</para>
        /// </summary>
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
            ChatHeaders headers = new ChatHeaders();
            return await ChatWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries, upgrades, or downgrades the edition entitlements for the network-connected agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>Query and manage network-connected agent entitlements</h1>
        /// <para>Customers who have activated the service through self-service can query their current entitlements or adjust the edition. Zhenyuan uses Alibaba Cloud OpenAPI for authentication. Customers also sign requests with the tenant AccessKey ID and AccessKey secret issued by OpenService. The management console identifies the tenant based on the tenant AccessKey ID.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Item</th>
        /// <th>Content</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>API</td>
        /// <td><c>QwenB2BChat.ManageAgentEntitlements</c></td>
        /// </tr>
        /// <tr>
        /// <td>Request</td>
        /// <td><c>POST /v1/api/agent/entitlements</c>, HTTPS, JSON body, no query parameters</td>
        /// </tr>
        /// <tr>
        /// <td>Zhenyuan permission</td>
        /// <td><c>qwenb2bchat:ManageAgentEntitlements</c></td>
        /// </tr>
        /// </tbody></table>
        /// <h2>Request parameters</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Default value</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>action</c></td>
        /// <td>string</td>
        /// <td>Yes</td>
        /// <td>None</td>
        /// <td><c>QUERY</c> to query, <c>UPGRADE</c> to upgrade, or <c>DOWNGRADE</c> to downgrade.</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade</td>
        /// <td>None</td>
        /// <td>The target edition. The order is Basic Edition (<c>BASIC</c>), Flagship Edition (<c>FLAGSHIP</c>), and Professional Edition (<c>PROFESSIONAL</c>). You can specify any edition that matches the upgrade or downgrade direction.</td>
        /// </tr>
        /// <tr>
        /// <td><c>operationId</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade</td>
        /// <td>None</td>
        /// <td>A string of 1 to 64 characters, including letters, digits, and <c>._-</c>. Use the same value for retries of the same operation.</td>
        /// </tr>
        /// <tr>
        /// <td>Set the <c>Content-Type: application/json</c> request header. Set <c>X-GW-Access</c> to the tenant AccessKey ID, <c>X-GW-Timestamp</c> to the current UNIX timestamp in milliseconds, <c>X-GW-Nonce</c> to a random string for the current request, and <c>X-GW-Signature</c> to the signature. Use the tenant AccessKey secret to calculate the HMAC-SHA256 signature for the UTF-8 bytes of the following content, and format the result in lowercase hexadecimal. Connect each segment with a line break. Do not add a line break after the last segment.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-text">POST
        /// /v1/api/agent/entitlements
        /// &lt;SHA-256 lowercase hexadecimal digest of the raw bytes of the request body&gt;
        /// &lt;X-GW-Timestamp&gt;
        /// &lt;X-GW-Nonce&gt;
        /// </c></pre>
        /// <h2>Examples</h2>
        /// <para>Query: <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>. If the Basic Edition is active, the response is <c>{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}</c>.
        /// Upgrade: <c>{&quot;action&quot;:&quot;UPGRADE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;operationId&quot;:&quot;upgrade-001&quot;}</c>. Downgrade: <c>{&quot;action&quot;:&quot;DOWNGRADE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;operationId&quot;:&quot;downgrade-001&quot;}</c>. Upgrades and downgrades require an active SP instance. If the direction conflicts with the current edition, an HTTP 409 <c>CONFLICT</c> error is returned.</para>
        /// <h2>Response fields</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>status</c></td>
        /// <td>string</td>
        /// <td>The current entitlement status, such as <c>OPENING</c>, <c>ACTIVE</c>, <c>INACTIVE</c>, or <c>CLOSED</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>The current entitlement edition. The value is <c>NONE</c> if no edition is granted or the entitlement is disabled.</td>
        /// </tr>
        /// <tr>
        /// <td><c>effective</c></td>
        /// <td>boolean</td>
        /// <td>Indicates whether the current entitlement is available.</td>
        /// </tr>
        /// <tr>
        /// <td><c>error</c></td>
        /// <td>object</td>
        /// <td>The error object, which includes <c>code</c>, <c>message</c>, and <c>requestId</c> when an error occurs.</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// ManageAgentEntitlementsRequest
        /// </param>
        /// <param name="headers">
        /// ManageAgentEntitlementsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ManageAgentEntitlementsResponse
        /// </returns>
        public ManageAgentEntitlementsResponse ManageAgentEntitlementsWithOptions(ManageAgentEntitlementsRequest request, ManageAgentEntitlementsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWAccess))
            {
                realHeaders["X-GW-Access"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWAccess);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWNonce))
            {
                realHeaders["X-GW-Nonce"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWNonce);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWSignature))
            {
                realHeaders["X-GW-Signature"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWSignature);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWTimestamp))
            {
                realHeaders["X-GW-Timestamp"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWTimestamp);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XRequestId))
            {
                realHeaders["X-Request-Id"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XRequestId);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ManageAgentEntitlements",
                Version = "2026-11-27",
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
        /// <para>Queries, upgrades, or downgrades the edition entitlements for the network-connected agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>Query and manage network-connected agent entitlements</h1>
        /// <para>Customers who have activated the service through self-service can query their current entitlements or adjust the edition. Zhenyuan uses Alibaba Cloud OpenAPI for authentication. Customers also sign requests with the tenant AccessKey ID and AccessKey secret issued by OpenService. The management console identifies the tenant based on the tenant AccessKey ID.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Item</th>
        /// <th>Content</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>API</td>
        /// <td><c>QwenB2BChat.ManageAgentEntitlements</c></td>
        /// </tr>
        /// <tr>
        /// <td>Request</td>
        /// <td><c>POST /v1/api/agent/entitlements</c>, HTTPS, JSON body, no query parameters</td>
        /// </tr>
        /// <tr>
        /// <td>Zhenyuan permission</td>
        /// <td><c>qwenb2bchat:ManageAgentEntitlements</c></td>
        /// </tr>
        /// </tbody></table>
        /// <h2>Request parameters</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Default value</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>action</c></td>
        /// <td>string</td>
        /// <td>Yes</td>
        /// <td>None</td>
        /// <td><c>QUERY</c> to query, <c>UPGRADE</c> to upgrade, or <c>DOWNGRADE</c> to downgrade.</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade</td>
        /// <td>None</td>
        /// <td>The target edition. The order is Basic Edition (<c>BASIC</c>), Flagship Edition (<c>FLAGSHIP</c>), and Professional Edition (<c>PROFESSIONAL</c>). You can specify any edition that matches the upgrade or downgrade direction.</td>
        /// </tr>
        /// <tr>
        /// <td><c>operationId</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade</td>
        /// <td>None</td>
        /// <td>A string of 1 to 64 characters, including letters, digits, and <c>._-</c>. Use the same value for retries of the same operation.</td>
        /// </tr>
        /// <tr>
        /// <td>Set the <c>Content-Type: application/json</c> request header. Set <c>X-GW-Access</c> to the tenant AccessKey ID, <c>X-GW-Timestamp</c> to the current UNIX timestamp in milliseconds, <c>X-GW-Nonce</c> to a random string for the current request, and <c>X-GW-Signature</c> to the signature. Use the tenant AccessKey secret to calculate the HMAC-SHA256 signature for the UTF-8 bytes of the following content, and format the result in lowercase hexadecimal. Connect each segment with a line break. Do not add a line break after the last segment.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-text">POST
        /// /v1/api/agent/entitlements
        /// &lt;SHA-256 lowercase hexadecimal digest of the raw bytes of the request body&gt;
        /// &lt;X-GW-Timestamp&gt;
        /// &lt;X-GW-Nonce&gt;
        /// </c></pre>
        /// <h2>Examples</h2>
        /// <para>Query: <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>. If the Basic Edition is active, the response is <c>{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}</c>.
        /// Upgrade: <c>{&quot;action&quot;:&quot;UPGRADE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;operationId&quot;:&quot;upgrade-001&quot;}</c>. Downgrade: <c>{&quot;action&quot;:&quot;DOWNGRADE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;operationId&quot;:&quot;downgrade-001&quot;}</c>. Upgrades and downgrades require an active SP instance. If the direction conflicts with the current edition, an HTTP 409 <c>CONFLICT</c> error is returned.</para>
        /// <h2>Response fields</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>status</c></td>
        /// <td>string</td>
        /// <td>The current entitlement status, such as <c>OPENING</c>, <c>ACTIVE</c>, <c>INACTIVE</c>, or <c>CLOSED</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>The current entitlement edition. The value is <c>NONE</c> if no edition is granted or the entitlement is disabled.</td>
        /// </tr>
        /// <tr>
        /// <td><c>effective</c></td>
        /// <td>boolean</td>
        /// <td>Indicates whether the current entitlement is available.</td>
        /// </tr>
        /// <tr>
        /// <td><c>error</c></td>
        /// <td>object</td>
        /// <td>The error object, which includes <c>code</c>, <c>message</c>, and <c>requestId</c> when an error occurs.</td>
        /// </tr>
        /// </tbody></table>
        /// </description>
        /// 
        /// <param name="request">
        /// ManageAgentEntitlementsRequest
        /// </param>
        /// <param name="headers">
        /// ManageAgentEntitlementsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ManageAgentEntitlementsResponse
        /// </returns>
        public async Task<ManageAgentEntitlementsResponse> ManageAgentEntitlementsWithOptionsAsync(ManageAgentEntitlementsRequest request, ManageAgentEntitlementsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWAccess))
            {
                realHeaders["X-GW-Access"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWAccess);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWNonce))
            {
                realHeaders["X-GW-Nonce"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWNonce);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWSignature))
            {
                realHeaders["X-GW-Signature"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWSignature);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWTimestamp))
            {
                realHeaders["X-GW-Timestamp"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWTimestamp);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XRequestId))
            {
                realHeaders["X-Request-Id"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XRequestId);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ManageAgentEntitlements",
                Version = "2026-11-27",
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
        /// <para>Queries, upgrades, or downgrades the edition entitlements for the network-connected agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>Query and manage network-connected agent entitlements</h1>
        /// <para>Customers who have activated the service through self-service can query their current entitlements or adjust the edition. Zhenyuan uses Alibaba Cloud OpenAPI for authentication. Customers also sign requests with the tenant AccessKey ID and AccessKey secret issued by OpenService. The management console identifies the tenant based on the tenant AccessKey ID.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Item</th>
        /// <th>Content</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>API</td>
        /// <td><c>QwenB2BChat.ManageAgentEntitlements</c></td>
        /// </tr>
        /// <tr>
        /// <td>Request</td>
        /// <td><c>POST /v1/api/agent/entitlements</c>, HTTPS, JSON body, no query parameters</td>
        /// </tr>
        /// <tr>
        /// <td>Zhenyuan permission</td>
        /// <td><c>qwenb2bchat:ManageAgentEntitlements</c></td>
        /// </tr>
        /// </tbody></table>
        /// <h2>Request parameters</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Default value</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>action</c></td>
        /// <td>string</td>
        /// <td>Yes</td>
        /// <td>None</td>
        /// <td><c>QUERY</c> to query, <c>UPGRADE</c> to upgrade, or <c>DOWNGRADE</c> to downgrade.</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade</td>
        /// <td>None</td>
        /// <td>The target edition. The order is Basic Edition (<c>BASIC</c>), Flagship Edition (<c>FLAGSHIP</c>), and Professional Edition (<c>PROFESSIONAL</c>). You can specify any edition that matches the upgrade or downgrade direction.</td>
        /// </tr>
        /// <tr>
        /// <td><c>operationId</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade</td>
        /// <td>None</td>
        /// <td>A string of 1 to 64 characters, including letters, digits, and <c>._-</c>. Use the same value for retries of the same operation.</td>
        /// </tr>
        /// <tr>
        /// <td>Set the <c>Content-Type: application/json</c> request header. Set <c>X-GW-Access</c> to the tenant AccessKey ID, <c>X-GW-Timestamp</c> to the current UNIX timestamp in milliseconds, <c>X-GW-Nonce</c> to a random string for the current request, and <c>X-GW-Signature</c> to the signature. Use the tenant AccessKey secret to calculate the HMAC-SHA256 signature for the UTF-8 bytes of the following content, and format the result in lowercase hexadecimal. Connect each segment with a line break. Do not add a line break after the last segment.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-text">POST
        /// /v1/api/agent/entitlements
        /// &lt;SHA-256 lowercase hexadecimal digest of the raw bytes of the request body&gt;
        /// &lt;X-GW-Timestamp&gt;
        /// &lt;X-GW-Nonce&gt;
        /// </c></pre>
        /// <h2>Examples</h2>
        /// <para>Query: <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>. If the Basic Edition is active, the response is <c>{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}</c>.
        /// Upgrade: <c>{&quot;action&quot;:&quot;UPGRADE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;operationId&quot;:&quot;upgrade-001&quot;}</c>. Downgrade: <c>{&quot;action&quot;:&quot;DOWNGRADE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;operationId&quot;:&quot;downgrade-001&quot;}</c>. Upgrades and downgrades require an active SP instance. If the direction conflicts with the current edition, an HTTP 409 <c>CONFLICT</c> error is returned.</para>
        /// <h2>Response fields</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>status</c></td>
        /// <td>string</td>
        /// <td>The current entitlement status, such as <c>OPENING</c>, <c>ACTIVE</c>, <c>INACTIVE</c>, or <c>CLOSED</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>The current entitlement edition. The value is <c>NONE</c> if no edition is granted or the entitlement is disabled.</td>
        /// </tr>
        /// <tr>
        /// <td><c>effective</c></td>
        /// <td>boolean</td>
        /// <td>Indicates whether the current entitlement is available.</td>
        /// </tr>
        /// <tr>
        /// <td><c>error</c></td>
        /// <td>object</td>
        /// <td>The error object, which includes <c>code</c>, <c>message</c>, and <c>requestId</c> when an error occurs.</td>
        /// </tr>
        /// </tbody></table>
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
            ManageAgentEntitlementsHeaders headers = new ManageAgentEntitlementsHeaders();
            return ManageAgentEntitlementsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries, upgrades, or downgrades the edition entitlements for the network-connected agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>Query and manage network-connected agent entitlements</h1>
        /// <para>Customers who have activated the service through self-service can query their current entitlements or adjust the edition. Zhenyuan uses Alibaba Cloud OpenAPI for authentication. Customers also sign requests with the tenant AccessKey ID and AccessKey secret issued by OpenService. The management console identifies the tenant based on the tenant AccessKey ID.</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Item</th>
        /// <th>Content</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>API</td>
        /// <td><c>QwenB2BChat.ManageAgentEntitlements</c></td>
        /// </tr>
        /// <tr>
        /// <td>Request</td>
        /// <td><c>POST /v1/api/agent/entitlements</c>, HTTPS, JSON body, no query parameters</td>
        /// </tr>
        /// <tr>
        /// <td>Zhenyuan permission</td>
        /// <td><c>qwenb2bchat:ManageAgentEntitlements</c></td>
        /// </tr>
        /// </tbody></table>
        /// <h2>Request parameters</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Required</th>
        /// <th>Default value</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>action</c></td>
        /// <td>string</td>
        /// <td>Yes</td>
        /// <td>None</td>
        /// <td><c>QUERY</c> to query, <c>UPGRADE</c> to upgrade, or <c>DOWNGRADE</c> to downgrade.</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade</td>
        /// <td>None</td>
        /// <td>The target edition. The order is Basic Edition (<c>BASIC</c>), Flagship Edition (<c>FLAGSHIP</c>), and Professional Edition (<c>PROFESSIONAL</c>). You can specify any edition that matches the upgrade or downgrade direction.</td>
        /// </tr>
        /// <tr>
        /// <td><c>operationId</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade</td>
        /// <td>None</td>
        /// <td>A string of 1 to 64 characters, including letters, digits, and <c>._-</c>. Use the same value for retries of the same operation.</td>
        /// </tr>
        /// <tr>
        /// <td>Set the <c>Content-Type: application/json</c> request header. Set <c>X-GW-Access</c> to the tenant AccessKey ID, <c>X-GW-Timestamp</c> to the current UNIX timestamp in milliseconds, <c>X-GW-Nonce</c> to a random string for the current request, and <c>X-GW-Signature</c> to the signature. Use the tenant AccessKey secret to calculate the HMAC-SHA256 signature for the UTF-8 bytes of the following content, and format the result in lowercase hexadecimal. Connect each segment with a line break. Do not add a line break after the last segment.</td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// <td></td>
        /// </tr>
        /// </tbody></table>
        /// <pre><code class="language-text">POST
        /// /v1/api/agent/entitlements
        /// &lt;SHA-256 lowercase hexadecimal digest of the raw bytes of the request body&gt;
        /// &lt;X-GW-Timestamp&gt;
        /// &lt;X-GW-Nonce&gt;
        /// </c></pre>
        /// <h2>Examples</h2>
        /// <para>Query: <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>. If the Basic Edition is active, the response is <c>{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}</c>.
        /// Upgrade: <c>{&quot;action&quot;:&quot;UPGRADE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;operationId&quot;:&quot;upgrade-001&quot;}</c>. Downgrade: <c>{&quot;action&quot;:&quot;DOWNGRADE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;operationId&quot;:&quot;downgrade-001&quot;}</c>. Upgrades and downgrades require an active SP instance. If the direction conflicts with the current edition, an HTTP 409 <c>CONFLICT</c> error is returned.</para>
        /// <h2>Response fields</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Field</th>
        /// <th>Type</th>
        /// <th>Description</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>status</c></td>
        /// <td>string</td>
        /// <td>The current entitlement status, such as <c>OPENING</c>, <c>ACTIVE</c>, <c>INACTIVE</c>, or <c>CLOSED</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>The current entitlement edition. The value is <c>NONE</c> if no edition is granted or the entitlement is disabled.</td>
        /// </tr>
        /// <tr>
        /// <td><c>effective</c></td>
        /// <td>boolean</td>
        /// <td>Indicates whether the current entitlement is available.</td>
        /// </tr>
        /// <tr>
        /// <td><c>error</c></td>
        /// <td>object</td>
        /// <td>The error object, which includes <c>code</c>, <c>message</c>, and <c>requestId</c> when an error occurs.</td>
        /// </tr>
        /// </tbody></table>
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
            ManageAgentEntitlementsHeaders headers = new ManageAgentEntitlementsHeaders();
            return await ManageAgentEntitlementsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Validates the Internet-enabled agent activation API, or applies for initial activation for the current Alibaba Cloud account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// OpenServiceRequest
        /// </param>
        /// <param name="headers">
        /// OpenServiceHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OpenServiceResponse
        /// </returns>
        public OpenServiceResponse OpenServiceWithOptions(OpenServiceRequest request, OpenServiceHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OpenBenefits))
            {
                body["openBenefits"] = request.OpenBenefits;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWAccess))
            {
                realHeaders["X-GW-Access"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWAccess);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWNonce))
            {
                realHeaders["X-GW-Nonce"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWNonce);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWSignature))
            {
                realHeaders["X-GW-Signature"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWSignature);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWTimestamp))
            {
                realHeaders["X-GW-Timestamp"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWTimestamp);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XRequestId))
            {
                realHeaders["X-Request-Id"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XRequestId);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OpenService",
                Version = "2026-11-27",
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
        /// <para>Validates the Internet-enabled agent activation API, or applies for initial activation for the current Alibaba Cloud account.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// OpenServiceRequest
        /// </param>
        /// <param name="headers">
        /// OpenServiceHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// OpenServiceResponse
        /// </returns>
        public async Task<OpenServiceResponse> OpenServiceWithOptionsAsync(OpenServiceRequest request, OpenServiceHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OpenBenefits))
            {
                body["openBenefits"] = request.OpenBenefits;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWAccess))
            {
                realHeaders["X-GW-Access"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWAccess);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWNonce))
            {
                realHeaders["X-GW-Nonce"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWNonce);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWSignature))
            {
                realHeaders["X-GW-Signature"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWSignature);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWTimestamp))
            {
                realHeaders["X-GW-Timestamp"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWTimestamp);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XRequestId))
            {
                realHeaders["X-Request-Id"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XRequestId);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "OpenService",
                Version = "2026-11-27",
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
        /// <para>Validates the Internet-enabled agent activation API, or applies for initial activation for the current Alibaba Cloud account.</para>
        /// </summary>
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
            OpenServiceHeaders headers = new OpenServiceHeaders();
            return OpenServiceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Validates the Internet-enabled agent activation API, or applies for initial activation for the current Alibaba Cloud account.</para>
        /// </summary>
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
            OpenServiceHeaders headers = new OpenServiceHeaders();
            return await OpenServiceWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Streams voice audio over a WebSocket connection to receive recognized text, agent responses, and synthesized audio. Supports auxiliary image and text input, recognition context, and session history. The operation description covers the complete handshake, control frames, audio frames, response events, and error handling protocols.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// StreamVoiceRequest
        /// </param>
        /// <param name="headers">
        /// StreamVoiceHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StreamVoiceResponse
        /// </returns>
        public StreamVoiceResponse StreamVoiceWithOptions(StreamVoiceRequest request, StreamVoiceHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWAccess))
            {
                realHeaders["X-GW-Access"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWAccess);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWNonce))
            {
                realHeaders["X-GW-Nonce"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWNonce);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWProtocol))
            {
                realHeaders["X-GW-Protocol"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWProtocol);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWSignature))
            {
                realHeaders["X-GW-Signature"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWSignature);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWTimestamp))
            {
                realHeaders["X-GW-Timestamp"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWTimestamp);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XRequestId))
            {
                realHeaders["X-Request-Id"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XRequestId);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StreamVoice",
                Version = "2026-11-27",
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
        /// <para>Streams voice audio over a WebSocket connection to receive recognized text, agent responses, and synthesized audio. Supports auxiliary image and text input, recognition context, and session history. The operation description covers the complete handshake, control frames, audio frames, response events, and error handling protocols.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// StreamVoiceRequest
        /// </param>
        /// <param name="headers">
        /// StreamVoiceHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StreamVoiceResponse
        /// </returns>
        public async Task<StreamVoiceResponse> StreamVoiceWithOptionsAsync(StreamVoiceRequest request, StreamVoiceHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWAccess))
            {
                realHeaders["X-GW-Access"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWAccess);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWNonce))
            {
                realHeaders["X-GW-Nonce"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWNonce);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWProtocol))
            {
                realHeaders["X-GW-Protocol"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWProtocol);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWSignature))
            {
                realHeaders["X-GW-Signature"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWSignature);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XGWTimestamp))
            {
                realHeaders["X-GW-Timestamp"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XGWTimestamp);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XRequestId))
            {
                realHeaders["X-Request-Id"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XRequestId);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StreamVoice",
                Version = "2026-11-27",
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
        /// <para>Streams voice audio over a WebSocket connection to receive recognized text, agent responses, and synthesized audio. Supports auxiliary image and text input, recognition context, and session history. The operation description covers the complete handshake, control frames, audio frames, response events, and error handling protocols.</para>
        /// </summary>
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
            StreamVoiceHeaders headers = new StreamVoiceHeaders();
            return StreamVoiceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Streams voice audio over a WebSocket connection to receive recognized text, agent responses, and synthesized audio. Supports auxiliary image and text input, recognition context, and session history. The operation description covers the complete handshake, control frames, audio frames, response events, and error handling protocols.</para>
        /// </summary>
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
            StreamVoiceHeaders headers = new StreamVoiceHeaders();
            return await StreamVoiceWithOptionsAsync(request, headers, runtime);
        }

    }
}
