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
        /// <para>Sends text or multimodal messages for web-connected conversations. Supports deep thinking, session history management, and full JSON or Server-Sent Events (SSE) streaming responses. Available agents and media capabilities depend on your activated services.</para>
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
        /// <para>Sends text or multimodal messages for web-connected conversations. Supports deep thinking, session history management, and full JSON or Server-Sent Events (SSE) streaming responses. Available agents and media capabilities depend on your activated services.</para>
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
        /// <para>Sends text or multimodal messages for web-connected conversations. Supports deep thinking, session history management, and full JSON or Server-Sent Events (SSE) streaming responses. Available agents and media capabilities depend on your activated services.</para>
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
        /// <para>Sends text or multimodal messages for web-connected conversations. Supports deep thinking, session history management, and full JSON or Server-Sent Events (SSE) streaming responses. Available agents and media capabilities depend on your activated services.</para>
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
        /// <para>Queries, upgrades, or downgrades the edition entitlements of the internet agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>ManageAgentEntitlements Manage internet agent entitlements</h1>
        /// <para>Queries the activation status and effective edition of the current internet agent service, or upgrades or downgrades the edition of an active service.
        /// Before calling this operation, call <c>OpenService</c> to activate the service for the first time and obtain the tenant business credentials (<c>accessKey</c> and <c>secretKey</c>). This operation uses <b>dual authentication</b>: Alibaba Cloud OpenAPI (POP ACS3) authentication and business gateway tenant AK/SK (<c>X-GW-*</c>) signature. The server identifies the tenant based on <c>X-GW-Access</c>.</para>
        /// <h2>1. Basic information</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Item</th>
        /// <th>Content</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Product / Action / Version</td>
        /// <td><c>QwenB2BChat</c> / <c>ManageAgentEntitlements</c> / <c>2026-11-27</c></td>
        /// </tr>
        /// <tr>
        /// <td>Method and path</td>
        /// <td><c>POST /v1/api/agent/entitlements</c> (HTTPS, UTF-8 JSON body, no query parameters)</td>
        /// </tr>
        /// <tr>
        /// <td>Service domain name</td>
        /// <td>Use the public POP endpoint provided by the service, such as <c>https://qwenb2bchat.cn-zhangjiakou.aliyuncs.com</c></td>
        /// </tr>
        /// <tr>
        /// <td>RAM Action</td>
        /// <td><c>qwenb2bchat:ManageAgentEntitlements</c></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Edition entitlements</h3>
        /// <para>Editions are ranked from lowest to highest: <c>BASIC</c> (Basic Edition) -&gt; <c>FLAGSHIP</c> (Ultimate Edition) -&gt; <c>PROFESSIONAL</c> (Professional Edition). When upgrading or downgrading, you can directly specify any target edition that aligns with the direction (for example, upgrade directly from <c>BASIC</c> to <c>PROFESSIONAL</c>).</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Edition code</th>
        /// <th>Name</th>
        /// <th>Core capabilities</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>BASIC</c></td>
        /// <td>Basic Edition</td>
        /// <td>Single-turn web search Q&amp;A with plain text (supports Markdown lists and tables).</td>
        /// </tr>
        /// <tr>
        /// <td><c>FLAGSHIP</c></td>
        /// <td>Ultimate Edition</td>
        /// <td>Capabilities of Basic Edition + multi-turn conversations, image input/output, deep thinking, and real-time interactive voice response (<c>StreamVoice</c>).</td>
        /// </tr>
        /// <tr>
        /// <td><c>PROFESSIONAL</c></td>
        /// <td>Professional Edition</td>
        /// <td>Capabilities of Ultimate Edition + medical Q&amp;A (<c>med_qa</c>). Other dedicated direct-access scenarios (such as study Q&amp;A <c>study_qa</c>) require separate activation and authorization.</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>2. Request description</h2>
        /// <h3>2.1 Request headers and business signature</h3>
        /// <list type="bullet">
        /// <item><description>Required request headers: <c>Content-Type: application/json</c>, and four business gateway signature headers: <c>X-GW-Access</c>, <c>X-GW-Timestamp</c>, <c>X-GW-Nonce</c>, and <c>X-GW-Signature</c>. When using HTTP/1.1, keep the header names in the exact case.</description></item>
        /// <item><description>Optional request header: <c>X-Request-Id</c> (1 to 128 characters matching <c>[A-Za-z0-9._:-]</c>. If omitted, it is generated by the server).</description></item>
        /// <item><description><b>The <c>X-GW-Protocol</c> request header is strictly prohibited</b>: Unlike <c>Chat</c> or <c>StreamVoice</c>, this operation does not support <c>X-GW-Protocol: aliyun-roa</c>. Including this header directly returns <c>400 INVALID_REQUEST</c>.
        /// The business signature uses the tenant SK returned by <c>OpenService</c> to calculate HMAC-SHA256 on the following six UTF-8 canonical strings (joined by <c>\\n</c>, with no trailing newline, and the third string is an empty line). The output is a 64-character lowercase hexadecimal string, which is filled in <c>X-GW-Signature</c>:</description></item>
        /// </list>
        /// <pre><code class="language-text">POST
        /// /v1/api/agent/entitlements
        /// &lt;SHA-256 lowercase hexadecimal digest of the original UTF-8 bytes of the request body&gt;
        /// &lt;X-GW-Timestamp&gt;
        /// &lt;X-GW-Nonce&gt;
        /// </c></pre>
        /// <h3>2.2 Request body</h3>
        /// <remarks>
        /// <para><b>Important validation rules</b>: The server strictly validates the request body against the JSON field set. <b>Do not pass extra fields or <c>null</c> placeholder fields</b>:</para>
        /// <list type="bullet">
        /// <item><description>When <c>action: &quot;QUERY&quot;</c>, the request body <b>must contain only the <c>action</c> field</b> (that is, <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>). You must <b>omit</b> <c>edition</c> and <c>operationId</c>. Do not pass <c>null</c> or empty strings. Otherwise, <c>400 INVALID_REQUEST</c> is returned.</description></item>
        /// <item><description>When <c>action: &quot;UPGRADE&quot;</c> or <c>&quot;DOWNGRADE&quot;</c>, you must pass the <c>action</c>, <c>edition</c>, and <c>operationId</c> fields at the same time. Do not omit or add other fields.<table>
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
        /// <td>The operation type: <c>QUERY</c> (query), <c>UPGRADE</c> (upgrade), or <c>DOWNGRADE</c> (downgrade).</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade; must be omitted for <c>QUERY</c></td>
        /// <td>None</td>
        /// <td>The target edition: <c>BASIC</c>, <c>FLAGSHIP</c>, or <c>PROFESSIONAL</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>operationId</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade; must be omitted for <c>QUERY</c></td>
        /// <td>None</td>
        /// <td>The idempotent operation ID, matching <c>^[A-Za-z0-9._-]{1,64}$</c>. Retries for the same specification change must reuse the original value. Modifying target parameters with the same <c>operationId</c> returns <c>409 CONFLICT</c>.</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// </remarks>
        /// <h2>3. Response description</h2>
        /// <para>A successful response returns HTTP 200 and includes the <c>status</c>, <c>edition</c>, and <c>effective</c> fields (excluding <c>error</c>). A failed response returns a non-2xx HTTP status code and an <c>error</c> object.</para>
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
        /// <td>The current entitlement status: <c>NOT_OPENED</c> (not activated), <c>OPENING</c> (activation in progress), <c>ORDER_UNKNOWN</c> (order created and pending confirmation), <c>REJECTED</c> (activation rejected), <c>ACTIVE</c> (active), <c>INACTIVE</c> (temporarily unavailable, such as suspended or not activated), or <c>CLOSED</c> (closed).</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>The current entitlement edition: <c>BASIC</c>, <c>FLAGSHIP</c>, or <c>PROFESSIONAL</c>. If the edition is not active, pending fulfillment, or closed, the value is <c>NONE</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>effective</c></td>
        /// <td>boolean</td>
        /// <td>Indicates whether the current entitlement is available. The value is <c>true</c> only when <c>status == &quot;ACTIVE&quot;</c> and <c>edition != &quot;NONE&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>error</c></td>
        /// <td>object</td>
        /// <td>Returned only when the request fails. Includes <c>code</c>, <c>message</c>, and <c>requestId</c>.</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>4. Error codes</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and solution</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400</td>
        /// <td><c>INVALID_REQUEST</c></td>
        /// <td>The JSON format is invalid, <c>edition</c> or <c>operationId</c> (including <c>null</c>) is mistakenly passed for <c>QUERY</c>, required fields are missing for upgrade or downgrade, the <c>X-GW-Protocol</c> header is mistakenly passed, or query parameters are included.</td>
        /// </tr>
        /// <tr>
        /// <td>401</td>
        /// <td><c>AUTH_INVALID_KEY</c> / <c>AUTH_INVALID_SIGNATURE</c> / <c>AUTH_TIMESTAMP_EXPIRED</c> / <c>AUTH_FAILED</c></td>
        /// <td><c>X-GW-*</c> tenant authentication failed. Check the business AK/SK, the 6-segment signature string, and the clock skew (300 seconds by default).</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>AUTH_DISABLED</c> / <c>AUTH_URI_FORBIDDEN</c> / <c>TENANT_DISABLED</c></td>
        /// <td>The credential or tenant is disabled, or the credential does not have permissions for <c>/v1/api/agent/entitlements</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>NANTIANMEN_ACCOUNT_UNVERIFIED</c></td>
        /// <td>No valid activation binding record is found for the current tenant. Ensure that you have completed the activation by calling <c>OpenService</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>CONFLICT</c></td>
        /// <td>The change direction conflicts with the current edition (for example, requesting <c>UPGRADE</c> when the current edition is already <c>PROFESSIONAL</c>), the parameters for the same <c>operationId</c> are inconsistent, or the current plan source does not support self-service specification changes.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ACTIVE_INSTANCE_REQUIRED</c></td>
        /// <td>Upgrading or downgrading requires the service to be in the <c>ACTIVE</c> state. Specification changes are not allowed when the service is pending fulfillment, suspended, or released.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c></td>
        /// <td>The tenant has a multi-account binding conflict. Contact technical support.</td>
        /// </tr>
        /// <tr>
        /// <td>415</td>
        /// <td><c>UNSUPPORTED_MEDIA_TYPE</c></td>
        /// <td><c>Content-Type</c> must be <c>application/json</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>503</td>
        /// <td><c>NANTIANMEN_OPEN_UNAVAILABLE</c></td>
        /// <td>The service is temporarily unavailable or busy with concurrent requests. Try again later.</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>5. Request and response examples</h2>
        /// <h3>5.1 Query current entitlements</h3>
        /// <para>Request body:</para>
        /// <pre><code class="language-json">{&quot;action&quot;:&quot;QUERY&quot;}
        /// </c></pre>
        /// <para>Successful response (HTTP 200, Basic Edition is active):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}
        /// </c></pre>
        /// <h3>5.2 Upgrade to Professional Edition</h3>
        /// <para>Request body:</para>
        /// <pre><code class="language-json">{&quot;action&quot;:&quot;UPGRADE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;operationId&quot;:&quot;upgrade-20261201-001&quot;}
        /// </c></pre>
        /// <para>Successful response (HTTP 200):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;effective&quot;:true}
        /// </c></pre>
        /// <h3>5.3 Downgrade to Basic Edition</h3>
        /// <para>Request body:</para>
        /// <pre><code class="language-json">{&quot;action&quot;:&quot;DOWNGRADE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;operationId&quot;:&quot;downgrade-20261201-001&quot;}
        /// </c></pre>
        /// <para>Successful response (HTTP 200):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}
        /// </c></pre>
        /// <h3>5.4 Complete Python 3 dual-signature call example</h3>
        /// <para>Uses only Python 3 standard libraries. Executes <c>QUERY</c> by default. Set <c>ACTION=UPGRADE</c>, <c>EDITION=FLAGSHIP</c> (or <c>PROFESSIONAL</c>), and <c>OPERATION_ID=upgrade-001</c> to perform an upgrade or downgrade.</para>
        /// <pre><code class="language-python">import datetime, hashlib, hmac, http.client, json, os, secrets, time
        /// def sha(data: bytes) -&gt; str:
        ///     return hashlib.sha256(data).hexdigest()
        /// def mac(secret: str, value: str) -&gt; str:
        ///     return hmac.new(secret.encode(&quot;utf-8&quot;), value.encode(&quot;utf-8&quot;), hashlib.sha256).hexdigest()
        /// host = os.environ.get(&quot;POP_HOST&quot;, &quot;qwenb2bchat.cn-zhangjiakou.aliyuncs.com&quot;)
        /// path = &quot;/v1/api/agent/entitlements&quot;
        /// action = os.environ.get(&quot;ACTION&quot;, &quot;QUERY&quot;).upper()
        /// body = {&quot;action&quot;: action}
        /// if action in (&quot;UPGRADE&quot;, &quot;DOWNGRADE&quot;):
        ///     body[&quot;edition&quot;] = os.environ[&quot;EDITION&quot;]
        ///     body[&quot;operationId&quot;] = os.environ.get(&quot;OPERATION_ID&quot;, f&quot;{action.lower()}-{secrets.token_hex(6)}&quot;)
        /// </c></pre>
        /// <pre><code class="language-python"># Serialize once: The POP digest, business X-GW signature, and actual payload share the same UTF-8 bytes.
        /// payload = json.dumps(body, ensure_ascii=False, separators=(&quot;,&quot;, &quot;:&quot;)).encode(&quot;utf-8&quot;)
        /// payload_hash = sha(payload)
        /// timestamp = str(time.time_ns() // 1_000_000)
        /// gw_nonce = secrets.token_hex(16)
        /// gw_canonical = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, payload_hash, timestamp, gw_nonce))
        /// </c></pre>
        /// <pre><code class="language-python"># Note: The X-GW-Protocol request header is strictly prohibited for this operation.
        /// headers = {
        ///     &quot;host&quot;: host,
        ///     &quot;content-type&quot;: &quot;application/json&quot;,
        ///     &quot;X-Request-Id&quot;: &quot;entitlement-&quot; + secrets.token_hex(8),
        ///     &quot;X-GW-Access&quot;: os.environ[&quot;GW_ACCESS_KEY_ID&quot;],
        ///     &quot;X-GW-Timestamp&quot;: timestamp,
        ///     &quot;X-GW-Nonce&quot;: gw_nonce,
        ///     &quot;X-GW-Signature&quot;: mac(os.environ[&quot;GW_ACCESS_KEY_SECRET&quot;], gw_canonical),
        ///     &quot;x-acs-action&quot;: &quot;ManageAgentEntitlements&quot;,
        ///     &quot;x-acs-version&quot;: &quot;2026-11-27&quot;,
        ///     &quot;x-acs-date&quot;: datetime.datetime.now(datetime.timezone.utc).strftime(&quot;%Y-%m-%dT%H:%M:%SZ&quot;),
        ///     &quot;x-acs-signature-nonce&quot;: secrets.token_hex(16),
        ///     &quot;x-acs-content-sha256&quot;: payload_hash,
        /// }
        /// if os.environ.get(&quot;POP_SECURITY_TOKEN&quot;):
        ///     headers[&quot;x-acs-security-token&quot;] = os.environ[&quot;POP_SECURITY_TOKEN&quot;]
        /// signed_names = sorted(k for k in headers if k in (&quot;host&quot;, &quot;content-type&quot;) or k.startswith(&quot;x-acs-&quot;))
        /// canonical_headers = &quot;&quot;.join(k + &quot;:&quot; + headers[k].strip() + &quot;\\n&quot; for k in signed_names)
        /// signed_headers = &quot;;&quot;.join(signed_names)
        /// canonical_request = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, canonical_headers, signed_headers, payload_hash))
        /// pop_sig = mac(os.environ[&quot;POP_ACCESS_KEY_SECRET&quot;], &quot;ACS3-HMAC-SHA256\\n&quot; + sha(canonical_request.encode(&quot;utf-8&quot;)))
        /// headers[&quot;Authorization&quot;] = (
        ///     &quot;ACS3-HMAC-SHA256 Credential=&quot; + os.environ[&quot;POP_ACCESS_KEY_ID&quot;]
        ///     + &quot;,SignedHeaders=&quot; + signed_headers + &quot;,Signature=&quot; + pop_sig
        /// )
        /// conn = http.client.HTTPSConnection(host, timeout=30)
        /// try:
        ///     conn.request(&quot;POST&quot;, path, body=payload, headers=headers)
        ///     resp = conn.getresponse()
        ///     print(&quot;HTTP&quot;, resp.status, &quot;POP RequestId:&quot;, resp.getheader(&quot;x-acs-request-id&quot;))
        ///     print(resp.read().decode(&quot;utf-8&quot;))
        /// finally:
        ///     conn.close()
        /// </c></pre>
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
        /// <para>Queries, upgrades, or downgrades the edition entitlements of the internet agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>ManageAgentEntitlements Manage internet agent entitlements</h1>
        /// <para>Queries the activation status and effective edition of the current internet agent service, or upgrades or downgrades the edition of an active service.
        /// Before calling this operation, call <c>OpenService</c> to activate the service for the first time and obtain the tenant business credentials (<c>accessKey</c> and <c>secretKey</c>). This operation uses <b>dual authentication</b>: Alibaba Cloud OpenAPI (POP ACS3) authentication and business gateway tenant AK/SK (<c>X-GW-*</c>) signature. The server identifies the tenant based on <c>X-GW-Access</c>.</para>
        /// <h2>1. Basic information</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Item</th>
        /// <th>Content</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Product / Action / Version</td>
        /// <td><c>QwenB2BChat</c> / <c>ManageAgentEntitlements</c> / <c>2026-11-27</c></td>
        /// </tr>
        /// <tr>
        /// <td>Method and path</td>
        /// <td><c>POST /v1/api/agent/entitlements</c> (HTTPS, UTF-8 JSON body, no query parameters)</td>
        /// </tr>
        /// <tr>
        /// <td>Service domain name</td>
        /// <td>Use the public POP endpoint provided by the service, such as <c>https://qwenb2bchat.cn-zhangjiakou.aliyuncs.com</c></td>
        /// </tr>
        /// <tr>
        /// <td>RAM Action</td>
        /// <td><c>qwenb2bchat:ManageAgentEntitlements</c></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Edition entitlements</h3>
        /// <para>Editions are ranked from lowest to highest: <c>BASIC</c> (Basic Edition) -&gt; <c>FLAGSHIP</c> (Ultimate Edition) -&gt; <c>PROFESSIONAL</c> (Professional Edition). When upgrading or downgrading, you can directly specify any target edition that aligns with the direction (for example, upgrade directly from <c>BASIC</c> to <c>PROFESSIONAL</c>).</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Edition code</th>
        /// <th>Name</th>
        /// <th>Core capabilities</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>BASIC</c></td>
        /// <td>Basic Edition</td>
        /// <td>Single-turn web search Q&amp;A with plain text (supports Markdown lists and tables).</td>
        /// </tr>
        /// <tr>
        /// <td><c>FLAGSHIP</c></td>
        /// <td>Ultimate Edition</td>
        /// <td>Capabilities of Basic Edition + multi-turn conversations, image input/output, deep thinking, and real-time interactive voice response (<c>StreamVoice</c>).</td>
        /// </tr>
        /// <tr>
        /// <td><c>PROFESSIONAL</c></td>
        /// <td>Professional Edition</td>
        /// <td>Capabilities of Ultimate Edition + medical Q&amp;A (<c>med_qa</c>). Other dedicated direct-access scenarios (such as study Q&amp;A <c>study_qa</c>) require separate activation and authorization.</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>2. Request description</h2>
        /// <h3>2.1 Request headers and business signature</h3>
        /// <list type="bullet">
        /// <item><description>Required request headers: <c>Content-Type: application/json</c>, and four business gateway signature headers: <c>X-GW-Access</c>, <c>X-GW-Timestamp</c>, <c>X-GW-Nonce</c>, and <c>X-GW-Signature</c>. When using HTTP/1.1, keep the header names in the exact case.</description></item>
        /// <item><description>Optional request header: <c>X-Request-Id</c> (1 to 128 characters matching <c>[A-Za-z0-9._:-]</c>. If omitted, it is generated by the server).</description></item>
        /// <item><description><b>The <c>X-GW-Protocol</c> request header is strictly prohibited</b>: Unlike <c>Chat</c> or <c>StreamVoice</c>, this operation does not support <c>X-GW-Protocol: aliyun-roa</c>. Including this header directly returns <c>400 INVALID_REQUEST</c>.
        /// The business signature uses the tenant SK returned by <c>OpenService</c> to calculate HMAC-SHA256 on the following six UTF-8 canonical strings (joined by <c>\\n</c>, with no trailing newline, and the third string is an empty line). The output is a 64-character lowercase hexadecimal string, which is filled in <c>X-GW-Signature</c>:</description></item>
        /// </list>
        /// <pre><code class="language-text">POST
        /// /v1/api/agent/entitlements
        /// &lt;SHA-256 lowercase hexadecimal digest of the original UTF-8 bytes of the request body&gt;
        /// &lt;X-GW-Timestamp&gt;
        /// &lt;X-GW-Nonce&gt;
        /// </c></pre>
        /// <h3>2.2 Request body</h3>
        /// <remarks>
        /// <para><b>Important validation rules</b>: The server strictly validates the request body against the JSON field set. <b>Do not pass extra fields or <c>null</c> placeholder fields</b>:</para>
        /// <list type="bullet">
        /// <item><description>When <c>action: &quot;QUERY&quot;</c>, the request body <b>must contain only the <c>action</c> field</b> (that is, <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>). You must <b>omit</b> <c>edition</c> and <c>operationId</c>. Do not pass <c>null</c> or empty strings. Otherwise, <c>400 INVALID_REQUEST</c> is returned.</description></item>
        /// <item><description>When <c>action: &quot;UPGRADE&quot;</c> or <c>&quot;DOWNGRADE&quot;</c>, you must pass the <c>action</c>, <c>edition</c>, and <c>operationId</c> fields at the same time. Do not omit or add other fields.<table>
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
        /// <td>The operation type: <c>QUERY</c> (query), <c>UPGRADE</c> (upgrade), or <c>DOWNGRADE</c> (downgrade).</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade; must be omitted for <c>QUERY</c></td>
        /// <td>None</td>
        /// <td>The target edition: <c>BASIC</c>, <c>FLAGSHIP</c>, or <c>PROFESSIONAL</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>operationId</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade; must be omitted for <c>QUERY</c></td>
        /// <td>None</td>
        /// <td>The idempotent operation ID, matching <c>^[A-Za-z0-9._-]{1,64}$</c>. Retries for the same specification change must reuse the original value. Modifying target parameters with the same <c>operationId</c> returns <c>409 CONFLICT</c>.</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// </remarks>
        /// <h2>3. Response description</h2>
        /// <para>A successful response returns HTTP 200 and includes the <c>status</c>, <c>edition</c>, and <c>effective</c> fields (excluding <c>error</c>). A failed response returns a non-2xx HTTP status code and an <c>error</c> object.</para>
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
        /// <td>The current entitlement status: <c>NOT_OPENED</c> (not activated), <c>OPENING</c> (activation in progress), <c>ORDER_UNKNOWN</c> (order created and pending confirmation), <c>REJECTED</c> (activation rejected), <c>ACTIVE</c> (active), <c>INACTIVE</c> (temporarily unavailable, such as suspended or not activated), or <c>CLOSED</c> (closed).</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>The current entitlement edition: <c>BASIC</c>, <c>FLAGSHIP</c>, or <c>PROFESSIONAL</c>. If the edition is not active, pending fulfillment, or closed, the value is <c>NONE</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>effective</c></td>
        /// <td>boolean</td>
        /// <td>Indicates whether the current entitlement is available. The value is <c>true</c> only when <c>status == &quot;ACTIVE&quot;</c> and <c>edition != &quot;NONE&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>error</c></td>
        /// <td>object</td>
        /// <td>Returned only when the request fails. Includes <c>code</c>, <c>message</c>, and <c>requestId</c>.</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>4. Error codes</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and solution</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400</td>
        /// <td><c>INVALID_REQUEST</c></td>
        /// <td>The JSON format is invalid, <c>edition</c> or <c>operationId</c> (including <c>null</c>) is mistakenly passed for <c>QUERY</c>, required fields are missing for upgrade or downgrade, the <c>X-GW-Protocol</c> header is mistakenly passed, or query parameters are included.</td>
        /// </tr>
        /// <tr>
        /// <td>401</td>
        /// <td><c>AUTH_INVALID_KEY</c> / <c>AUTH_INVALID_SIGNATURE</c> / <c>AUTH_TIMESTAMP_EXPIRED</c> / <c>AUTH_FAILED</c></td>
        /// <td><c>X-GW-*</c> tenant authentication failed. Check the business AK/SK, the 6-segment signature string, and the clock skew (300 seconds by default).</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>AUTH_DISABLED</c> / <c>AUTH_URI_FORBIDDEN</c> / <c>TENANT_DISABLED</c></td>
        /// <td>The credential or tenant is disabled, or the credential does not have permissions for <c>/v1/api/agent/entitlements</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>NANTIANMEN_ACCOUNT_UNVERIFIED</c></td>
        /// <td>No valid activation binding record is found for the current tenant. Ensure that you have completed the activation by calling <c>OpenService</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>CONFLICT</c></td>
        /// <td>The change direction conflicts with the current edition (for example, requesting <c>UPGRADE</c> when the current edition is already <c>PROFESSIONAL</c>), the parameters for the same <c>operationId</c> are inconsistent, or the current plan source does not support self-service specification changes.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ACTIVE_INSTANCE_REQUIRED</c></td>
        /// <td>Upgrading or downgrading requires the service to be in the <c>ACTIVE</c> state. Specification changes are not allowed when the service is pending fulfillment, suspended, or released.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c></td>
        /// <td>The tenant has a multi-account binding conflict. Contact technical support.</td>
        /// </tr>
        /// <tr>
        /// <td>415</td>
        /// <td><c>UNSUPPORTED_MEDIA_TYPE</c></td>
        /// <td><c>Content-Type</c> must be <c>application/json</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>503</td>
        /// <td><c>NANTIANMEN_OPEN_UNAVAILABLE</c></td>
        /// <td>The service is temporarily unavailable or busy with concurrent requests. Try again later.</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>5. Request and response examples</h2>
        /// <h3>5.1 Query current entitlements</h3>
        /// <para>Request body:</para>
        /// <pre><code class="language-json">{&quot;action&quot;:&quot;QUERY&quot;}
        /// </c></pre>
        /// <para>Successful response (HTTP 200, Basic Edition is active):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}
        /// </c></pre>
        /// <h3>5.2 Upgrade to Professional Edition</h3>
        /// <para>Request body:</para>
        /// <pre><code class="language-json">{&quot;action&quot;:&quot;UPGRADE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;operationId&quot;:&quot;upgrade-20261201-001&quot;}
        /// </c></pre>
        /// <para>Successful response (HTTP 200):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;effective&quot;:true}
        /// </c></pre>
        /// <h3>5.3 Downgrade to Basic Edition</h3>
        /// <para>Request body:</para>
        /// <pre><code class="language-json">{&quot;action&quot;:&quot;DOWNGRADE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;operationId&quot;:&quot;downgrade-20261201-001&quot;}
        /// </c></pre>
        /// <para>Successful response (HTTP 200):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}
        /// </c></pre>
        /// <h3>5.4 Complete Python 3 dual-signature call example</h3>
        /// <para>Uses only Python 3 standard libraries. Executes <c>QUERY</c> by default. Set <c>ACTION=UPGRADE</c>, <c>EDITION=FLAGSHIP</c> (or <c>PROFESSIONAL</c>), and <c>OPERATION_ID=upgrade-001</c> to perform an upgrade or downgrade.</para>
        /// <pre><code class="language-python">import datetime, hashlib, hmac, http.client, json, os, secrets, time
        /// def sha(data: bytes) -&gt; str:
        ///     return hashlib.sha256(data).hexdigest()
        /// def mac(secret: str, value: str) -&gt; str:
        ///     return hmac.new(secret.encode(&quot;utf-8&quot;), value.encode(&quot;utf-8&quot;), hashlib.sha256).hexdigest()
        /// host = os.environ.get(&quot;POP_HOST&quot;, &quot;qwenb2bchat.cn-zhangjiakou.aliyuncs.com&quot;)
        /// path = &quot;/v1/api/agent/entitlements&quot;
        /// action = os.environ.get(&quot;ACTION&quot;, &quot;QUERY&quot;).upper()
        /// body = {&quot;action&quot;: action}
        /// if action in (&quot;UPGRADE&quot;, &quot;DOWNGRADE&quot;):
        ///     body[&quot;edition&quot;] = os.environ[&quot;EDITION&quot;]
        ///     body[&quot;operationId&quot;] = os.environ.get(&quot;OPERATION_ID&quot;, f&quot;{action.lower()}-{secrets.token_hex(6)}&quot;)
        /// </c></pre>
        /// <pre><code class="language-python"># Serialize once: The POP digest, business X-GW signature, and actual payload share the same UTF-8 bytes.
        /// payload = json.dumps(body, ensure_ascii=False, separators=(&quot;,&quot;, &quot;:&quot;)).encode(&quot;utf-8&quot;)
        /// payload_hash = sha(payload)
        /// timestamp = str(time.time_ns() // 1_000_000)
        /// gw_nonce = secrets.token_hex(16)
        /// gw_canonical = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, payload_hash, timestamp, gw_nonce))
        /// </c></pre>
        /// <pre><code class="language-python"># Note: The X-GW-Protocol request header is strictly prohibited for this operation.
        /// headers = {
        ///     &quot;host&quot;: host,
        ///     &quot;content-type&quot;: &quot;application/json&quot;,
        ///     &quot;X-Request-Id&quot;: &quot;entitlement-&quot; + secrets.token_hex(8),
        ///     &quot;X-GW-Access&quot;: os.environ[&quot;GW_ACCESS_KEY_ID&quot;],
        ///     &quot;X-GW-Timestamp&quot;: timestamp,
        ///     &quot;X-GW-Nonce&quot;: gw_nonce,
        ///     &quot;X-GW-Signature&quot;: mac(os.environ[&quot;GW_ACCESS_KEY_SECRET&quot;], gw_canonical),
        ///     &quot;x-acs-action&quot;: &quot;ManageAgentEntitlements&quot;,
        ///     &quot;x-acs-version&quot;: &quot;2026-11-27&quot;,
        ///     &quot;x-acs-date&quot;: datetime.datetime.now(datetime.timezone.utc).strftime(&quot;%Y-%m-%dT%H:%M:%SZ&quot;),
        ///     &quot;x-acs-signature-nonce&quot;: secrets.token_hex(16),
        ///     &quot;x-acs-content-sha256&quot;: payload_hash,
        /// }
        /// if os.environ.get(&quot;POP_SECURITY_TOKEN&quot;):
        ///     headers[&quot;x-acs-security-token&quot;] = os.environ[&quot;POP_SECURITY_TOKEN&quot;]
        /// signed_names = sorted(k for k in headers if k in (&quot;host&quot;, &quot;content-type&quot;) or k.startswith(&quot;x-acs-&quot;))
        /// canonical_headers = &quot;&quot;.join(k + &quot;:&quot; + headers[k].strip() + &quot;\\n&quot; for k in signed_names)
        /// signed_headers = &quot;;&quot;.join(signed_names)
        /// canonical_request = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, canonical_headers, signed_headers, payload_hash))
        /// pop_sig = mac(os.environ[&quot;POP_ACCESS_KEY_SECRET&quot;], &quot;ACS3-HMAC-SHA256\\n&quot; + sha(canonical_request.encode(&quot;utf-8&quot;)))
        /// headers[&quot;Authorization&quot;] = (
        ///     &quot;ACS3-HMAC-SHA256 Credential=&quot; + os.environ[&quot;POP_ACCESS_KEY_ID&quot;]
        ///     + &quot;,SignedHeaders=&quot; + signed_headers + &quot;,Signature=&quot; + pop_sig
        /// )
        /// conn = http.client.HTTPSConnection(host, timeout=30)
        /// try:
        ///     conn.request(&quot;POST&quot;, path, body=payload, headers=headers)
        ///     resp = conn.getresponse()
        ///     print(&quot;HTTP&quot;, resp.status, &quot;POP RequestId:&quot;, resp.getheader(&quot;x-acs-request-id&quot;))
        ///     print(resp.read().decode(&quot;utf-8&quot;))
        /// finally:
        ///     conn.close()
        /// </c></pre>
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
        /// <para>Queries, upgrades, or downgrades the edition entitlements of the internet agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>ManageAgentEntitlements Manage internet agent entitlements</h1>
        /// <para>Queries the activation status and effective edition of the current internet agent service, or upgrades or downgrades the edition of an active service.
        /// Before calling this operation, call <c>OpenService</c> to activate the service for the first time and obtain the tenant business credentials (<c>accessKey</c> and <c>secretKey</c>). This operation uses <b>dual authentication</b>: Alibaba Cloud OpenAPI (POP ACS3) authentication and business gateway tenant AK/SK (<c>X-GW-*</c>) signature. The server identifies the tenant based on <c>X-GW-Access</c>.</para>
        /// <h2>1. Basic information</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Item</th>
        /// <th>Content</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Product / Action / Version</td>
        /// <td><c>QwenB2BChat</c> / <c>ManageAgentEntitlements</c> / <c>2026-11-27</c></td>
        /// </tr>
        /// <tr>
        /// <td>Method and path</td>
        /// <td><c>POST /v1/api/agent/entitlements</c> (HTTPS, UTF-8 JSON body, no query parameters)</td>
        /// </tr>
        /// <tr>
        /// <td>Service domain name</td>
        /// <td>Use the public POP endpoint provided by the service, such as <c>https://qwenb2bchat.cn-zhangjiakou.aliyuncs.com</c></td>
        /// </tr>
        /// <tr>
        /// <td>RAM Action</td>
        /// <td><c>qwenb2bchat:ManageAgentEntitlements</c></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Edition entitlements</h3>
        /// <para>Editions are ranked from lowest to highest: <c>BASIC</c> (Basic Edition) -&gt; <c>FLAGSHIP</c> (Ultimate Edition) -&gt; <c>PROFESSIONAL</c> (Professional Edition). When upgrading or downgrading, you can directly specify any target edition that aligns with the direction (for example, upgrade directly from <c>BASIC</c> to <c>PROFESSIONAL</c>).</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Edition code</th>
        /// <th>Name</th>
        /// <th>Core capabilities</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>BASIC</c></td>
        /// <td>Basic Edition</td>
        /// <td>Single-turn web search Q&amp;A with plain text (supports Markdown lists and tables).</td>
        /// </tr>
        /// <tr>
        /// <td><c>FLAGSHIP</c></td>
        /// <td>Ultimate Edition</td>
        /// <td>Capabilities of Basic Edition + multi-turn conversations, image input/output, deep thinking, and real-time interactive voice response (<c>StreamVoice</c>).</td>
        /// </tr>
        /// <tr>
        /// <td><c>PROFESSIONAL</c></td>
        /// <td>Professional Edition</td>
        /// <td>Capabilities of Ultimate Edition + medical Q&amp;A (<c>med_qa</c>). Other dedicated direct-access scenarios (such as study Q&amp;A <c>study_qa</c>) require separate activation and authorization.</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>2. Request description</h2>
        /// <h3>2.1 Request headers and business signature</h3>
        /// <list type="bullet">
        /// <item><description>Required request headers: <c>Content-Type: application/json</c>, and four business gateway signature headers: <c>X-GW-Access</c>, <c>X-GW-Timestamp</c>, <c>X-GW-Nonce</c>, and <c>X-GW-Signature</c>. When using HTTP/1.1, keep the header names in the exact case.</description></item>
        /// <item><description>Optional request header: <c>X-Request-Id</c> (1 to 128 characters matching <c>[A-Za-z0-9._:-]</c>. If omitted, it is generated by the server).</description></item>
        /// <item><description><b>The <c>X-GW-Protocol</c> request header is strictly prohibited</b>: Unlike <c>Chat</c> or <c>StreamVoice</c>, this operation does not support <c>X-GW-Protocol: aliyun-roa</c>. Including this header directly returns <c>400 INVALID_REQUEST</c>.
        /// The business signature uses the tenant SK returned by <c>OpenService</c> to calculate HMAC-SHA256 on the following six UTF-8 canonical strings (joined by <c>\\n</c>, with no trailing newline, and the third string is an empty line). The output is a 64-character lowercase hexadecimal string, which is filled in <c>X-GW-Signature</c>:</description></item>
        /// </list>
        /// <pre><code class="language-text">POST
        /// /v1/api/agent/entitlements
        /// &lt;SHA-256 lowercase hexadecimal digest of the original UTF-8 bytes of the request body&gt;
        /// &lt;X-GW-Timestamp&gt;
        /// &lt;X-GW-Nonce&gt;
        /// </c></pre>
        /// <h3>2.2 Request body</h3>
        /// <remarks>
        /// <para><b>Important validation rules</b>: The server strictly validates the request body against the JSON field set. <b>Do not pass extra fields or <c>null</c> placeholder fields</b>:</para>
        /// <list type="bullet">
        /// <item><description>When <c>action: &quot;QUERY&quot;</c>, the request body <b>must contain only the <c>action</c> field</b> (that is, <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>). You must <b>omit</b> <c>edition</c> and <c>operationId</c>. Do not pass <c>null</c> or empty strings. Otherwise, <c>400 INVALID_REQUEST</c> is returned.</description></item>
        /// <item><description>When <c>action: &quot;UPGRADE&quot;</c> or <c>&quot;DOWNGRADE&quot;</c>, you must pass the <c>action</c>, <c>edition</c>, and <c>operationId</c> fields at the same time. Do not omit or add other fields.<table>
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
        /// <td>The operation type: <c>QUERY</c> (query), <c>UPGRADE</c> (upgrade), or <c>DOWNGRADE</c> (downgrade).</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade; must be omitted for <c>QUERY</c></td>
        /// <td>None</td>
        /// <td>The target edition: <c>BASIC</c>, <c>FLAGSHIP</c>, or <c>PROFESSIONAL</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>operationId</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade; must be omitted for <c>QUERY</c></td>
        /// <td>None</td>
        /// <td>The idempotent operation ID, matching <c>^[A-Za-z0-9._-]{1,64}$</c>. Retries for the same specification change must reuse the original value. Modifying target parameters with the same <c>operationId</c> returns <c>409 CONFLICT</c>.</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// </remarks>
        /// <h2>3. Response description</h2>
        /// <para>A successful response returns HTTP 200 and includes the <c>status</c>, <c>edition</c>, and <c>effective</c> fields (excluding <c>error</c>). A failed response returns a non-2xx HTTP status code and an <c>error</c> object.</para>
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
        /// <td>The current entitlement status: <c>NOT_OPENED</c> (not activated), <c>OPENING</c> (activation in progress), <c>ORDER_UNKNOWN</c> (order created and pending confirmation), <c>REJECTED</c> (activation rejected), <c>ACTIVE</c> (active), <c>INACTIVE</c> (temporarily unavailable, such as suspended or not activated), or <c>CLOSED</c> (closed).</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>The current entitlement edition: <c>BASIC</c>, <c>FLAGSHIP</c>, or <c>PROFESSIONAL</c>. If the edition is not active, pending fulfillment, or closed, the value is <c>NONE</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>effective</c></td>
        /// <td>boolean</td>
        /// <td>Indicates whether the current entitlement is available. The value is <c>true</c> only when <c>status == &quot;ACTIVE&quot;</c> and <c>edition != &quot;NONE&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>error</c></td>
        /// <td>object</td>
        /// <td>Returned only when the request fails. Includes <c>code</c>, <c>message</c>, and <c>requestId</c>.</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>4. Error codes</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and solution</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400</td>
        /// <td><c>INVALID_REQUEST</c></td>
        /// <td>The JSON format is invalid, <c>edition</c> or <c>operationId</c> (including <c>null</c>) is mistakenly passed for <c>QUERY</c>, required fields are missing for upgrade or downgrade, the <c>X-GW-Protocol</c> header is mistakenly passed, or query parameters are included.</td>
        /// </tr>
        /// <tr>
        /// <td>401</td>
        /// <td><c>AUTH_INVALID_KEY</c> / <c>AUTH_INVALID_SIGNATURE</c> / <c>AUTH_TIMESTAMP_EXPIRED</c> / <c>AUTH_FAILED</c></td>
        /// <td><c>X-GW-*</c> tenant authentication failed. Check the business AK/SK, the 6-segment signature string, and the clock skew (300 seconds by default).</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>AUTH_DISABLED</c> / <c>AUTH_URI_FORBIDDEN</c> / <c>TENANT_DISABLED</c></td>
        /// <td>The credential or tenant is disabled, or the credential does not have permissions for <c>/v1/api/agent/entitlements</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>NANTIANMEN_ACCOUNT_UNVERIFIED</c></td>
        /// <td>No valid activation binding record is found for the current tenant. Ensure that you have completed the activation by calling <c>OpenService</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>CONFLICT</c></td>
        /// <td>The change direction conflicts with the current edition (for example, requesting <c>UPGRADE</c> when the current edition is already <c>PROFESSIONAL</c>), the parameters for the same <c>operationId</c> are inconsistent, or the current plan source does not support self-service specification changes.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ACTIVE_INSTANCE_REQUIRED</c></td>
        /// <td>Upgrading or downgrading requires the service to be in the <c>ACTIVE</c> state. Specification changes are not allowed when the service is pending fulfillment, suspended, or released.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c></td>
        /// <td>The tenant has a multi-account binding conflict. Contact technical support.</td>
        /// </tr>
        /// <tr>
        /// <td>415</td>
        /// <td><c>UNSUPPORTED_MEDIA_TYPE</c></td>
        /// <td><c>Content-Type</c> must be <c>application/json</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>503</td>
        /// <td><c>NANTIANMEN_OPEN_UNAVAILABLE</c></td>
        /// <td>The service is temporarily unavailable or busy with concurrent requests. Try again later.</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>5. Request and response examples</h2>
        /// <h3>5.1 Query current entitlements</h3>
        /// <para>Request body:</para>
        /// <pre><code class="language-json">{&quot;action&quot;:&quot;QUERY&quot;}
        /// </c></pre>
        /// <para>Successful response (HTTP 200, Basic Edition is active):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}
        /// </c></pre>
        /// <h3>5.2 Upgrade to Professional Edition</h3>
        /// <para>Request body:</para>
        /// <pre><code class="language-json">{&quot;action&quot;:&quot;UPGRADE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;operationId&quot;:&quot;upgrade-20261201-001&quot;}
        /// </c></pre>
        /// <para>Successful response (HTTP 200):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;effective&quot;:true}
        /// </c></pre>
        /// <h3>5.3 Downgrade to Basic Edition</h3>
        /// <para>Request body:</para>
        /// <pre><code class="language-json">{&quot;action&quot;:&quot;DOWNGRADE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;operationId&quot;:&quot;downgrade-20261201-001&quot;}
        /// </c></pre>
        /// <para>Successful response (HTTP 200):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}
        /// </c></pre>
        /// <h3>5.4 Complete Python 3 dual-signature call example</h3>
        /// <para>Uses only Python 3 standard libraries. Executes <c>QUERY</c> by default. Set <c>ACTION=UPGRADE</c>, <c>EDITION=FLAGSHIP</c> (or <c>PROFESSIONAL</c>), and <c>OPERATION_ID=upgrade-001</c> to perform an upgrade or downgrade.</para>
        /// <pre><code class="language-python">import datetime, hashlib, hmac, http.client, json, os, secrets, time
        /// def sha(data: bytes) -&gt; str:
        ///     return hashlib.sha256(data).hexdigest()
        /// def mac(secret: str, value: str) -&gt; str:
        ///     return hmac.new(secret.encode(&quot;utf-8&quot;), value.encode(&quot;utf-8&quot;), hashlib.sha256).hexdigest()
        /// host = os.environ.get(&quot;POP_HOST&quot;, &quot;qwenb2bchat.cn-zhangjiakou.aliyuncs.com&quot;)
        /// path = &quot;/v1/api/agent/entitlements&quot;
        /// action = os.environ.get(&quot;ACTION&quot;, &quot;QUERY&quot;).upper()
        /// body = {&quot;action&quot;: action}
        /// if action in (&quot;UPGRADE&quot;, &quot;DOWNGRADE&quot;):
        ///     body[&quot;edition&quot;] = os.environ[&quot;EDITION&quot;]
        ///     body[&quot;operationId&quot;] = os.environ.get(&quot;OPERATION_ID&quot;, f&quot;{action.lower()}-{secrets.token_hex(6)}&quot;)
        /// </c></pre>
        /// <pre><code class="language-python"># Serialize once: The POP digest, business X-GW signature, and actual payload share the same UTF-8 bytes.
        /// payload = json.dumps(body, ensure_ascii=False, separators=(&quot;,&quot;, &quot;:&quot;)).encode(&quot;utf-8&quot;)
        /// payload_hash = sha(payload)
        /// timestamp = str(time.time_ns() // 1_000_000)
        /// gw_nonce = secrets.token_hex(16)
        /// gw_canonical = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, payload_hash, timestamp, gw_nonce))
        /// </c></pre>
        /// <pre><code class="language-python"># Note: The X-GW-Protocol request header is strictly prohibited for this operation.
        /// headers = {
        ///     &quot;host&quot;: host,
        ///     &quot;content-type&quot;: &quot;application/json&quot;,
        ///     &quot;X-Request-Id&quot;: &quot;entitlement-&quot; + secrets.token_hex(8),
        ///     &quot;X-GW-Access&quot;: os.environ[&quot;GW_ACCESS_KEY_ID&quot;],
        ///     &quot;X-GW-Timestamp&quot;: timestamp,
        ///     &quot;X-GW-Nonce&quot;: gw_nonce,
        ///     &quot;X-GW-Signature&quot;: mac(os.environ[&quot;GW_ACCESS_KEY_SECRET&quot;], gw_canonical),
        ///     &quot;x-acs-action&quot;: &quot;ManageAgentEntitlements&quot;,
        ///     &quot;x-acs-version&quot;: &quot;2026-11-27&quot;,
        ///     &quot;x-acs-date&quot;: datetime.datetime.now(datetime.timezone.utc).strftime(&quot;%Y-%m-%dT%H:%M:%SZ&quot;),
        ///     &quot;x-acs-signature-nonce&quot;: secrets.token_hex(16),
        ///     &quot;x-acs-content-sha256&quot;: payload_hash,
        /// }
        /// if os.environ.get(&quot;POP_SECURITY_TOKEN&quot;):
        ///     headers[&quot;x-acs-security-token&quot;] = os.environ[&quot;POP_SECURITY_TOKEN&quot;]
        /// signed_names = sorted(k for k in headers if k in (&quot;host&quot;, &quot;content-type&quot;) or k.startswith(&quot;x-acs-&quot;))
        /// canonical_headers = &quot;&quot;.join(k + &quot;:&quot; + headers[k].strip() + &quot;\\n&quot; for k in signed_names)
        /// signed_headers = &quot;;&quot;.join(signed_names)
        /// canonical_request = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, canonical_headers, signed_headers, payload_hash))
        /// pop_sig = mac(os.environ[&quot;POP_ACCESS_KEY_SECRET&quot;], &quot;ACS3-HMAC-SHA256\\n&quot; + sha(canonical_request.encode(&quot;utf-8&quot;)))
        /// headers[&quot;Authorization&quot;] = (
        ///     &quot;ACS3-HMAC-SHA256 Credential=&quot; + os.environ[&quot;POP_ACCESS_KEY_ID&quot;]
        ///     + &quot;,SignedHeaders=&quot; + signed_headers + &quot;,Signature=&quot; + pop_sig
        /// )
        /// conn = http.client.HTTPSConnection(host, timeout=30)
        /// try:
        ///     conn.request(&quot;POST&quot;, path, body=payload, headers=headers)
        ///     resp = conn.getresponse()
        ///     print(&quot;HTTP&quot;, resp.status, &quot;POP RequestId:&quot;, resp.getheader(&quot;x-acs-request-id&quot;))
        ///     print(resp.read().decode(&quot;utf-8&quot;))
        /// finally:
        ///     conn.close()
        /// </c></pre>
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
        /// <para>Queries, upgrades, or downgrades the edition entitlements of the internet agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>ManageAgentEntitlements Manage internet agent entitlements</h1>
        /// <para>Queries the activation status and effective edition of the current internet agent service, or upgrades or downgrades the edition of an active service.
        /// Before calling this operation, call <c>OpenService</c> to activate the service for the first time and obtain the tenant business credentials (<c>accessKey</c> and <c>secretKey</c>). This operation uses <b>dual authentication</b>: Alibaba Cloud OpenAPI (POP ACS3) authentication and business gateway tenant AK/SK (<c>X-GW-*</c>) signature. The server identifies the tenant based on <c>X-GW-Access</c>.</para>
        /// <h2>1. Basic information</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Item</th>
        /// <th>Content</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>Product / Action / Version</td>
        /// <td><c>QwenB2BChat</c> / <c>ManageAgentEntitlements</c> / <c>2026-11-27</c></td>
        /// </tr>
        /// <tr>
        /// <td>Method and path</td>
        /// <td><c>POST /v1/api/agent/entitlements</c> (HTTPS, UTF-8 JSON body, no query parameters)</td>
        /// </tr>
        /// <tr>
        /// <td>Service domain name</td>
        /// <td>Use the public POP endpoint provided by the service, such as <c>https://qwenb2bchat.cn-zhangjiakou.aliyuncs.com</c></td>
        /// </tr>
        /// <tr>
        /// <td>RAM Action</td>
        /// <td><c>qwenb2bchat:ManageAgentEntitlements</c></td>
        /// </tr>
        /// </tbody></table>
        /// <h3>Edition entitlements</h3>
        /// <para>Editions are ranked from lowest to highest: <c>BASIC</c> (Basic Edition) -&gt; <c>FLAGSHIP</c> (Ultimate Edition) -&gt; <c>PROFESSIONAL</c> (Professional Edition). When upgrading or downgrading, you can directly specify any target edition that aligns with the direction (for example, upgrade directly from <c>BASIC</c> to <c>PROFESSIONAL</c>).</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>Edition code</th>
        /// <th>Name</th>
        /// <th>Core capabilities</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td><c>BASIC</c></td>
        /// <td>Basic Edition</td>
        /// <td>Single-turn web search Q&amp;A with plain text (supports Markdown lists and tables).</td>
        /// </tr>
        /// <tr>
        /// <td><c>FLAGSHIP</c></td>
        /// <td>Ultimate Edition</td>
        /// <td>Capabilities of Basic Edition + multi-turn conversations, image input/output, deep thinking, and real-time interactive voice response (<c>StreamVoice</c>).</td>
        /// </tr>
        /// <tr>
        /// <td><c>PROFESSIONAL</c></td>
        /// <td>Professional Edition</td>
        /// <td>Capabilities of Ultimate Edition + medical Q&amp;A (<c>med_qa</c>). Other dedicated direct-access scenarios (such as study Q&amp;A <c>study_qa</c>) require separate activation and authorization.</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>2. Request description</h2>
        /// <h3>2.1 Request headers and business signature</h3>
        /// <list type="bullet">
        /// <item><description>Required request headers: <c>Content-Type: application/json</c>, and four business gateway signature headers: <c>X-GW-Access</c>, <c>X-GW-Timestamp</c>, <c>X-GW-Nonce</c>, and <c>X-GW-Signature</c>. When using HTTP/1.1, keep the header names in the exact case.</description></item>
        /// <item><description>Optional request header: <c>X-Request-Id</c> (1 to 128 characters matching <c>[A-Za-z0-9._:-]</c>. If omitted, it is generated by the server).</description></item>
        /// <item><description><b>The <c>X-GW-Protocol</c> request header is strictly prohibited</b>: Unlike <c>Chat</c> or <c>StreamVoice</c>, this operation does not support <c>X-GW-Protocol: aliyun-roa</c>. Including this header directly returns <c>400 INVALID_REQUEST</c>.
        /// The business signature uses the tenant SK returned by <c>OpenService</c> to calculate HMAC-SHA256 on the following six UTF-8 canonical strings (joined by <c>\\n</c>, with no trailing newline, and the third string is an empty line). The output is a 64-character lowercase hexadecimal string, which is filled in <c>X-GW-Signature</c>:</description></item>
        /// </list>
        /// <pre><code class="language-text">POST
        /// /v1/api/agent/entitlements
        /// &lt;SHA-256 lowercase hexadecimal digest of the original UTF-8 bytes of the request body&gt;
        /// &lt;X-GW-Timestamp&gt;
        /// &lt;X-GW-Nonce&gt;
        /// </c></pre>
        /// <h3>2.2 Request body</h3>
        /// <remarks>
        /// <para><b>Important validation rules</b>: The server strictly validates the request body against the JSON field set. <b>Do not pass extra fields or <c>null</c> placeholder fields</b>:</para>
        /// <list type="bullet">
        /// <item><description>When <c>action: &quot;QUERY&quot;</c>, the request body <b>must contain only the <c>action</c> field</b> (that is, <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>). You must <b>omit</b> <c>edition</c> and <c>operationId</c>. Do not pass <c>null</c> or empty strings. Otherwise, <c>400 INVALID_REQUEST</c> is returned.</description></item>
        /// <item><description>When <c>action: &quot;UPGRADE&quot;</c> or <c>&quot;DOWNGRADE&quot;</c>, you must pass the <c>action</c>, <c>edition</c>, and <c>operationId</c> fields at the same time. Do not omit or add other fields.<table>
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
        /// <td>The operation type: <c>QUERY</c> (query), <c>UPGRADE</c> (upgrade), or <c>DOWNGRADE</c> (downgrade).</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade; must be omitted for <c>QUERY</c></td>
        /// <td>None</td>
        /// <td>The target edition: <c>BASIC</c>, <c>FLAGSHIP</c>, or <c>PROFESSIONAL</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>operationId</c></td>
        /// <td>string</td>
        /// <td>Required for upgrade or downgrade; must be omitted for <c>QUERY</c></td>
        /// <td>None</td>
        /// <td>The idempotent operation ID, matching <c>^[A-Za-z0-9._-]{1,64}$</c>. Retries for the same specification change must reuse the original value. Modifying target parameters with the same <c>operationId</c> returns <c>409 CONFLICT</c>.</td>
        /// </tr>
        /// </tbody></table>
        /// </description></item>
        /// </list>
        /// </remarks>
        /// <h2>3. Response description</h2>
        /// <para>A successful response returns HTTP 200 and includes the <c>status</c>, <c>edition</c>, and <c>effective</c> fields (excluding <c>error</c>). A failed response returns a non-2xx HTTP status code and an <c>error</c> object.</para>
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
        /// <td>The current entitlement status: <c>NOT_OPENED</c> (not activated), <c>OPENING</c> (activation in progress), <c>ORDER_UNKNOWN</c> (order created and pending confirmation), <c>REJECTED</c> (activation rejected), <c>ACTIVE</c> (active), <c>INACTIVE</c> (temporarily unavailable, such as suspended or not activated), or <c>CLOSED</c> (closed).</td>
        /// </tr>
        /// <tr>
        /// <td><c>edition</c></td>
        /// <td>string</td>
        /// <td>The current entitlement edition: <c>BASIC</c>, <c>FLAGSHIP</c>, or <c>PROFESSIONAL</c>. If the edition is not active, pending fulfillment, or closed, the value is <c>NONE</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>effective</c></td>
        /// <td>boolean</td>
        /// <td>Indicates whether the current entitlement is available. The value is <c>true</c> only when <c>status == &quot;ACTIVE&quot;</c> and <c>edition != &quot;NONE&quot;</c>.</td>
        /// </tr>
        /// <tr>
        /// <td><c>error</c></td>
        /// <td>object</td>
        /// <td>Returned only when the request fails. Includes <c>code</c>, <c>message</c>, and <c>requestId</c>.</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>4. Error codes</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th>HTTP status</th>
        /// <th>Error code</th>
        /// <th>Description and solution</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td>400</td>
        /// <td><c>INVALID_REQUEST</c></td>
        /// <td>The JSON format is invalid, <c>edition</c> or <c>operationId</c> (including <c>null</c>) is mistakenly passed for <c>QUERY</c>, required fields are missing for upgrade or downgrade, the <c>X-GW-Protocol</c> header is mistakenly passed, or query parameters are included.</td>
        /// </tr>
        /// <tr>
        /// <td>401</td>
        /// <td><c>AUTH_INVALID_KEY</c> / <c>AUTH_INVALID_SIGNATURE</c> / <c>AUTH_TIMESTAMP_EXPIRED</c> / <c>AUTH_FAILED</c></td>
        /// <td><c>X-GW-*</c> tenant authentication failed. Check the business AK/SK, the 6-segment signature string, and the clock skew (300 seconds by default).</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>AUTH_DISABLED</c> / <c>AUTH_URI_FORBIDDEN</c> / <c>TENANT_DISABLED</c></td>
        /// <td>The credential or tenant is disabled, or the credential does not have permissions for <c>/v1/api/agent/entitlements</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>403</td>
        /// <td><c>NANTIANMEN_ACCOUNT_UNVERIFIED</c></td>
        /// <td>No valid activation binding record is found for the current tenant. Ensure that you have completed the activation by calling <c>OpenService</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>CONFLICT</c></td>
        /// <td>The change direction conflicts with the current edition (for example, requesting <c>UPGRADE</c> when the current edition is already <c>PROFESSIONAL</c>), the parameters for the same <c>operationId</c> are inconsistent, or the current plan source does not support self-service specification changes.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ACTIVE_INSTANCE_REQUIRED</c></td>
        /// <td>Upgrading or downgrading requires the service to be in the <c>ACTIVE</c> state. Specification changes are not allowed when the service is pending fulfillment, suspended, or released.</td>
        /// </tr>
        /// <tr>
        /// <td>409</td>
        /// <td><c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c></td>
        /// <td>The tenant has a multi-account binding conflict. Contact technical support.</td>
        /// </tr>
        /// <tr>
        /// <td>415</td>
        /// <td><c>UNSUPPORTED_MEDIA_TYPE</c></td>
        /// <td><c>Content-Type</c> must be <c>application/json</c>.</td>
        /// </tr>
        /// <tr>
        /// <td>503</td>
        /// <td><c>NANTIANMEN_OPEN_UNAVAILABLE</c></td>
        /// <td>The service is temporarily unavailable or busy with concurrent requests. Try again later.</td>
        /// </tr>
        /// </tbody></table>
        /// <h2>5. Request and response examples</h2>
        /// <h3>5.1 Query current entitlements</h3>
        /// <para>Request body:</para>
        /// <pre><code class="language-json">{&quot;action&quot;:&quot;QUERY&quot;}
        /// </c></pre>
        /// <para>Successful response (HTTP 200, Basic Edition is active):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}
        /// </c></pre>
        /// <h3>5.2 Upgrade to Professional Edition</h3>
        /// <para>Request body:</para>
        /// <pre><code class="language-json">{&quot;action&quot;:&quot;UPGRADE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;operationId&quot;:&quot;upgrade-20261201-001&quot;}
        /// </c></pre>
        /// <para>Successful response (HTTP 200):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;effective&quot;:true}
        /// </c></pre>
        /// <h3>5.3 Downgrade to Basic Edition</h3>
        /// <para>Request body:</para>
        /// <pre><code class="language-json">{&quot;action&quot;:&quot;DOWNGRADE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;operationId&quot;:&quot;downgrade-20261201-001&quot;}
        /// </c></pre>
        /// <para>Successful response (HTTP 200):</para>
        /// <pre><code class="language-json">{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}
        /// </c></pre>
        /// <h3>5.4 Complete Python 3 dual-signature call example</h3>
        /// <para>Uses only Python 3 standard libraries. Executes <c>QUERY</c> by default. Set <c>ACTION=UPGRADE</c>, <c>EDITION=FLAGSHIP</c> (or <c>PROFESSIONAL</c>), and <c>OPERATION_ID=upgrade-001</c> to perform an upgrade or downgrade.</para>
        /// <pre><code class="language-python">import datetime, hashlib, hmac, http.client, json, os, secrets, time
        /// def sha(data: bytes) -&gt; str:
        ///     return hashlib.sha256(data).hexdigest()
        /// def mac(secret: str, value: str) -&gt; str:
        ///     return hmac.new(secret.encode(&quot;utf-8&quot;), value.encode(&quot;utf-8&quot;), hashlib.sha256).hexdigest()
        /// host = os.environ.get(&quot;POP_HOST&quot;, &quot;qwenb2bchat.cn-zhangjiakou.aliyuncs.com&quot;)
        /// path = &quot;/v1/api/agent/entitlements&quot;
        /// action = os.environ.get(&quot;ACTION&quot;, &quot;QUERY&quot;).upper()
        /// body = {&quot;action&quot;: action}
        /// if action in (&quot;UPGRADE&quot;, &quot;DOWNGRADE&quot;):
        ///     body[&quot;edition&quot;] = os.environ[&quot;EDITION&quot;]
        ///     body[&quot;operationId&quot;] = os.environ.get(&quot;OPERATION_ID&quot;, f&quot;{action.lower()}-{secrets.token_hex(6)}&quot;)
        /// </c></pre>
        /// <pre><code class="language-python"># Serialize once: The POP digest, business X-GW signature, and actual payload share the same UTF-8 bytes.
        /// payload = json.dumps(body, ensure_ascii=False, separators=(&quot;,&quot;, &quot;:&quot;)).encode(&quot;utf-8&quot;)
        /// payload_hash = sha(payload)
        /// timestamp = str(time.time_ns() // 1_000_000)
        /// gw_nonce = secrets.token_hex(16)
        /// gw_canonical = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, payload_hash, timestamp, gw_nonce))
        /// </c></pre>
        /// <pre><code class="language-python"># Note: The X-GW-Protocol request header is strictly prohibited for this operation.
        /// headers = {
        ///     &quot;host&quot;: host,
        ///     &quot;content-type&quot;: &quot;application/json&quot;,
        ///     &quot;X-Request-Id&quot;: &quot;entitlement-&quot; + secrets.token_hex(8),
        ///     &quot;X-GW-Access&quot;: os.environ[&quot;GW_ACCESS_KEY_ID&quot;],
        ///     &quot;X-GW-Timestamp&quot;: timestamp,
        ///     &quot;X-GW-Nonce&quot;: gw_nonce,
        ///     &quot;X-GW-Signature&quot;: mac(os.environ[&quot;GW_ACCESS_KEY_SECRET&quot;], gw_canonical),
        ///     &quot;x-acs-action&quot;: &quot;ManageAgentEntitlements&quot;,
        ///     &quot;x-acs-version&quot;: &quot;2026-11-27&quot;,
        ///     &quot;x-acs-date&quot;: datetime.datetime.now(datetime.timezone.utc).strftime(&quot;%Y-%m-%dT%H:%M:%SZ&quot;),
        ///     &quot;x-acs-signature-nonce&quot;: secrets.token_hex(16),
        ///     &quot;x-acs-content-sha256&quot;: payload_hash,
        /// }
        /// if os.environ.get(&quot;POP_SECURITY_TOKEN&quot;):
        ///     headers[&quot;x-acs-security-token&quot;] = os.environ[&quot;POP_SECURITY_TOKEN&quot;]
        /// signed_names = sorted(k for k in headers if k in (&quot;host&quot;, &quot;content-type&quot;) or k.startswith(&quot;x-acs-&quot;))
        /// canonical_headers = &quot;&quot;.join(k + &quot;:&quot; + headers[k].strip() + &quot;\\n&quot; for k in signed_names)
        /// signed_headers = &quot;;&quot;.join(signed_names)
        /// canonical_request = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, canonical_headers, signed_headers, payload_hash))
        /// pop_sig = mac(os.environ[&quot;POP_ACCESS_KEY_SECRET&quot;], &quot;ACS3-HMAC-SHA256\\n&quot; + sha(canonical_request.encode(&quot;utf-8&quot;)))
        /// headers[&quot;Authorization&quot;] = (
        ///     &quot;ACS3-HMAC-SHA256 Credential=&quot; + os.environ[&quot;POP_ACCESS_KEY_ID&quot;]
        ///     + &quot;,SignedHeaders=&quot; + signed_headers + &quot;,Signature=&quot; + pop_sig
        /// )
        /// conn = http.client.HTTPSConnection(host, timeout=30)
        /// try:
        ///     conn.request(&quot;POST&quot;, path, body=payload, headers=headers)
        ///     resp = conn.getresponse()
        ///     print(&quot;HTTP&quot;, resp.status, &quot;POP RequestId:&quot;, resp.getheader(&quot;x-acs-request-id&quot;))
        ///     print(resp.read().decode(&quot;utf-8&quot;))
        /// finally:
        ///     conn.close()
        /// </c></pre>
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
        /// <para>Verifies the activation interface for the web-search agent, or applies for initial activation for the current Alibaba Cloud primary account.</para>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantName))
            {
                body["tenantName"] = request.TenantName;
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
        /// <para>Verifies the activation interface for the web-search agent, or applies for initial activation for the current Alibaba Cloud primary account.</para>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantName))
            {
                body["tenantName"] = request.TenantName;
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
        /// <para>Verifies the activation interface for the web-search agent, or applies for initial activation for the current Alibaba Cloud primary account.</para>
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
        /// <para>Verifies the activation interface for the web-search agent, or applies for initial activation for the current Alibaba Cloud primary account.</para>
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
        /// <para>Uploads audio over a WebSocket connection and receives recognized text, agent responses, and synthesized audio. Supports image and text auxiliary inputs, recognition context, and session history. The operation description covers the complete handshake, control frames, audio frames, response events, and error handling protocols.</para>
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
        /// <para>Uploads audio over a WebSocket connection and receives recognized text, agent responses, and synthesized audio. Supports image and text auxiliary inputs, recognition context, and session history. The operation description covers the complete handshake, control frames, audio frames, response events, and error handling protocols.</para>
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
        /// <para>Uploads audio over a WebSocket connection and receives recognized text, agent responses, and synthesized audio. Supports image and text auxiliary inputs, recognition context, and session history. The operation description covers the complete handshake, control frames, audio frames, response events, and error handling protocols.</para>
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
        /// <para>Uploads audio over a WebSocket connection and receives recognized text, agent responses, and synthesized audio. Supports image and text auxiliary inputs, recognition context, and session history. The operation description covers the complete handshake, control frames, audio frames, response events, and error handling protocols.</para>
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
