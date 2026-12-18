// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.QwenB2BChat20261215.Models;

namespace AlibabaCloud.SDK.QwenB2BChat20261215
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
        /// <para>发送文本或多模态消息进行联网对话，支持深度思考、会话历史管理以及完整 JSON 响应和 SSE 流式响应。具体 Agent 及媒体能力以已开通范围为准。</para>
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "Chat",
                Version = "2026-12-15",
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
        /// <para>发送文本或多模态消息进行联网对话，支持深度思考、会话历史管理以及完整 JSON 响应和 SSE 流式响应。具体 Agent 及媒体能力以已开通范围为准。</para>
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "Chat",
                Version = "2026-12-15",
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
        /// <para>发送文本或多模态消息进行联网对话，支持深度思考、会话历史管理以及完整 JSON 响应和 SSE 流式响应。具体 Agent 及媒体能力以已开通范围为准。</para>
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
        /// <para>发送文本或多模态消息进行联网对话，支持深度思考、会话历史管理以及完整 JSON 响应和 SSE 流式响应。具体 Agent 及媒体能力以已开通范围为准。</para>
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
        /// <para>查询、升级或降级联网 Agent 的版本权益。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>ManageAgentEntitlements 管理联网 Agent 权益\n\n用于查询当前联网 Agent 服务的开通状态与生效版本，或对已生效的服务进行版本升级 / 降级。\n\n请先调用联网 Agent 的 <c>OpenService</c> 开通服务。本接口仅使用阿里云 OpenAPI 鉴权。使用阿里云 AccessKey 或 STS 临时凭据按 ACS3 协议签名，无需另行计算业务签名。\n\n## 1. 接口基本信息\n\n| 项目 | 内容 |\n| --- | --- |\n| 产品 / Action / Version | <c>QwenB2BChat</c> / <c>ManageAgentEntitlements</c> / <c>2026-12-15</c> |\n| 方法与路径 | <c>POST /v1/api/agent/entitlements</c>（HTTPS，UTF-8 JSON 正文，不带 query 参数） |\n| POP 服务域名（Endpoint） | <c>qwenb2bchat.cn-zhangjiakou.aliyuncs.com</c> |\n| 完整请求地址 | <c>https://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/agent/entitlements</c> |\n| RAM Action | <c>qwenb2bchat:ManageAgentEntitlements</c> |\n\n### 版本权益说明\n\n版本由低到高依次为：<c>BASIC</c>（基础版）→ <c>FLAGSHIP</c>（旗舰版）→ <c>PROFESSIONAL</c>（专业版）。升降级时可直接指定任意符合方向的目标版本（例如从 <c>BASIC</c> 直接升至 <c>PROFESSIONAL</c>）。\n\n| 版本代码 | 名称 | 核心能力范围 |\n| --- | --- | --- |\n| <c>BASIC</c> | 基础版 | 支持纯文本联网问答，可进行多轮对话。回答可包含 Markdown 列表和表格。 |\n| <c>FLAGSHIP</c> | 旗舰版 | 包含基础版全部能力，并支持图片输入和输出、深度思考及实时语音交互（<c>StreamVoice</c>）。 |\n| <c>PROFESSIONAL</c> | 专业版 | 包含旗舰版全部能力，并支持在对话中使用医疗问答和学习辅导能力。 |\n\n专业版用户可直接在 <c>Chat</c> 中提问，无需指定 Agent。若要指定学习 Agent（<c>study_qa</c>），须另获相应授权。若要指定医疗问答或解读体检报告，请开通千问健康并调用 <c>MedicalAgentChat</c>。\n\n## 2. 请求说明\n\n### 2.1 请求头\n\n- <c>Content-Type</c> 必填，固定为 <c>application/json</c>。使用阿里云 SDK 时，由 SDK 生成阿里云鉴权头。\n\n### 2.2 请求正文\n\n&gt; <b>请求字段</b>　请按操作类型选择字段，多余字段或 <c>null</c> 会导致请求失败。\n&gt; - <c>action: &quot;QUERY&quot;</c> 时，请求正文<b>只包含 <c>action</c></b>（即 <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>），必须<b>省略</b> <c>edition</c> 和 <c>operationId</c>，不能传 <c>null</c> 或空串，否则返回 <c>400 INVALID_REQUEST</c>。\n&gt; - <c>action: &quot;UPGRADE&quot;</c> 或 <c>&quot;DOWNGRADE&quot;</c> 时，必须同时传入 <c>action</c>、<c>edition</c>、<c>operationId</c> 3 个字段，不可省略或附加其他字段。\n\n| 字段 | 类型 | 必填 | 默认值 | 说明 |\n| --- | --- | --- | --- | --- |\n| <c>action</c> | string | 是 | 无 | 操作类型：<c>QUERY</c>（查询）、<c>UPGRADE</c>（升级）、<c>DOWNGRADE</c>（降级）。 |\n| <c>edition</c> | string | 升降级时必填；<c>QUERY</c> 时须省略 | 无 | 目标版本：<c>BASIC</c>、<c>FLAGSHIP</c> 或 <c>PROFESSIONAL</c>。 |\n| <c>operationId</c> | string | 升降级时必填；<c>QUERY</c> 时须省略 | 无 | 幂等操作标识，匹配 <c>^[A-Za-z0-9._-]{1,64}$</c>。同一次版本变更重试时复用原值；相同 <c>operationId</c> 修改目标参数返回 <c>409 CONFLICT</c>。 |\n\n## 3. 响应说明\n\n成功响应返回 HTTP 200，包含 <c>status</c>、<c>edition</c>、<c>effective</c> 三个字段（不含 <c>error</c>）；失败时返回非 2xx HTTP 状态码及 <c>error</c> 对象。\n\n| 字段 | 类型 | 说明 |\n| --- | --- | --- |\n| <c>status</c> | string | 当前权益状态：<c>NOT_OPENED</c>（未开通）、<c>OPENING</c>（开通中）、<c>ORDER_UNKNOWN</c>（创单待确认）、<c>REJECTED</c>（开通被拒）、<c>ACTIVE</c>（已生效）、<c>INACTIVE</c>（暂不可用，如停服/未激活）、<c>CLOSED</c>（已关停）。 |\n| <c>edition</c> | string | 当前版本为 <c>BASIC</c>、<c>FLAGSHIP</c> 或 <c>PROFESSIONAL</c>。没有生效版本时为 <c>NONE</c>。 |\n| <c>effective</c> | boolean | 当前权益是否可用（仅当 <c>status == &quot;ACTIVE&quot;</c> 且 <c>edition != &quot;NONE&quot;</c> 时为 <c>true</c>）。 |\n| <c>error</c> | object | 仅失败时返回。读取 <c>code</c>、<c>message</c> 和 <c>requestId</c>，其中 <c>request_id</c> 与 <c>requestId</c> 值相同。 |\n\n## 4. 错误码说明\n\n| HTTP 状态 | 错误码 | 说明与处理建议 |\n| --- | --- | --- |\n| 400 | <c>INVALID_REQUEST</c> | JSON 格式非法、<c>QUERY</c> 误传 <c>edition</c>/<c>operationId</c>（含 <c>null</c>）、升降级缺少必填项或带 query 参数。 |\n| 401、503 | <c>NANTIANMEN_ORIGIN_UNVERIFIED</c> | 确认使用本接口的完整请求地址。若仍失败，请保留请求 ID 联系服务支持。 |\n| 403 | <c>TENANT_DISABLED</c> | 服务当前已停用，请联系服务支持。 |\n| 403 | <c>NANTIANMEN_ACCOUNT_UNVERIFIED</c> | 未找到当前账号对应的有效开通绑定记录，请先确认已完成 <c>OpenService</c> 开通。 |\n| 409 | <c>CONFLICT</c> | 变更方向与当前版本冲突（如当前已是 <c>PROFESSIONAL</c> 仍请求 <c>UPGRADE</c>）、同一 <c>operationId</c> 参数不一致，或当前套餐来源不支持自助变更版本。 |\n| 409 | <c>NANTIANMEN_ACTIVE_INSTANCE_REQUIRED</c> | 升降级要求服务已处于 <c>ACTIVE</c> 生效状态（待生效、停服或释放状态均不可变更版本）。 |\n| 409 | <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c> | 订单与当前账号的归属关系不一致，请联系服务支持处理。 |\n| 413 | <c>PAYLOAD_TOO_LARGE</c> | 请精简请求正文，查询时只需发送 <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>。 |\n| 415 | <c>UNSUPPORTED_MEDIA_TYPE</c> | <c>Content-Type</c> 必须为 <c>application/json</c>。 |\n| 503 | <c>NANTIANMEN_ORDER_UNAVAILABLE</c> | 暂时无法确认订单状态。请稍后查询，勿连续提交申请。 |\n| 503 | <c>NANTIANMEN_OPEN_UNAVAILABLE</c> | 服务暂不可用或并发繁忙，请稍后重试。 |\n\n请保留响应中的业务请求号和响应头 <c>x-acs-request-id</c>。以下是 HTTP 400 的失败示例。\n\n<c>json\n{&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST&quot;,&quot;message&quot;:&quot;service activation failed&quot;,&quot;request_id&quot;:&quot;entitlement-001&quot;,&quot;requestId&quot;:&quot;entitlement-001&quot;}}\n</c>\n\n## 5. 请求与响应示例\n\n### 5.1 查询当前权益\n\n请求正文：\n\n<c>json\n{&quot;action&quot;:&quot;QUERY&quot;}\n</c>\n\n成功响应（HTTP 200，基础版已生效）：\n\n<c>json\n{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}\n</c>\n\n### 5.2 升级至专业版\n\n请求正文：\n\n<c>json\n{&quot;action&quot;:&quot;UPGRADE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;operationId&quot;:&quot;upgrade-20261201-001&quot;}\n</c>\n\n成功响应（HTTP 200）：\n\n<c>json\n{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;effective&quot;:true}\n</c>\n\n### 5.3 降级至基础版\n\n请求正文：\n\n<c>json\n{&quot;action&quot;:&quot;DOWNGRADE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;operationId&quot;:&quot;downgrade-20261201-001&quot;}\n</c>\n\n成功响应（HTTP 200）：\n\n<c>json\n{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}\n</c>\n\n### 5.4 完整 Python 3 ACS3 签名调用示例\n\n将阿里云凭据设为 <c>POP_ACCESS_KEY_ID</c> 和 <c>POP_ACCESS_KEY_SECRET</c>，使用 STS 时另设 <c>POP_SECURITY_TOKEN</c>。默认执行 <c>QUERY</c>。升级时设置 <c>ACTION=UPGRADE</c>，降级时设置 <c>ACTION=DOWNGRADE</c>。变更版本时还需设置目标版本 <c>EDITION</c> 和唯一的 <c>OPERATION_ID</c>。同一次操作重试必须沿用原操作号，新的变更使用新操作号。\n\n<c>python\nimport datetime, hashlib, hmac, http.client, json, os, secrets, time\n\ndef sha(data: bytes) -&gt; str:\n    return hashlib.sha256(data).hexdigest()\n\ndef mac(secret: str, value: str) -&gt; str:\n    return hmac.new(secret.encode(&quot;utf-8&quot;), value.encode(&quot;utf-8&quot;), hashlib.sha256).hexdigest()\n\nhost = &quot;qwenb2bchat.cn-zhangjiakou.aliyuncs.com&quot;\npath = &quot;/v1/api/agent/entitlements&quot;\naction = os.environ.get(&quot;ACTION&quot;, &quot;QUERY&quot;).upper()\n\nbody = {&quot;action&quot;: action}\nif action in (&quot;UPGRADE&quot;, &quot;DOWNGRADE&quot;):\n    body[&quot;edition&quot;] = os.environ[&quot;EDITION&quot;]\n    body[&quot;operationId&quot;] = os.environ[&quot;OPERATION_ID&quot;]  # 同一操作重试时复用\n\n# 使用同一份 UTF-8 字节计算阿里云请求摘要并发送请求。\npayload = json.dumps(body, ensure_ascii=False, separators=(&quot;,&quot;, &quot;:&quot;)).encode(&quot;utf-8&quot;)\npayload_hash = sha(payload)\n\nheaders = {\n    &quot;host&quot;: host,\n    &quot;content-type&quot;: &quot;application/json&quot;,\n    &quot;x-acs-action&quot;: &quot;ManageAgentEntitlements&quot;,\n    &quot;x-acs-version&quot;: &quot;2026-12-15&quot;,\n    &quot;x-acs-date&quot;: datetime.datetime.now(datetime.timezone.utc).strftime(&quot;%Y-%m-%dT%H:%M:%SZ&quot;),\n    &quot;x-acs-signature-nonce&quot;: secrets.token_hex(16),\n    &quot;x-acs-content-sha256&quot;: payload_hash,\n}\nif os.environ.get(&quot;POP_SECURITY_TOKEN&quot;):\n    headers[&quot;x-acs-security-token&quot;] = os.environ[&quot;POP_SECURITY_TOKEN&quot;]\n\nsigned_names = sorted(k for k in headers if k in (&quot;host&quot;, &quot;content-type&quot;) or k.startswith(&quot;x-acs-&quot;))\ncanonical_headers = &quot;&quot;.join(k + &quot;:&quot; + headers[k].strip() + &quot;\\n&quot; for k in signed_names)\nsigned_headers = &quot;;&quot;.join(signed_names)\ncanonical_request = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, canonical_headers, signed_headers, payload_hash))\npop_sig = mac(os.environ[&quot;POP_ACCESS_KEY_SECRET&quot;], &quot;ACS3-HMAC-SHA256\\n&quot; + sha(canonical_request.encode(&quot;utf-8&quot;)))\nheaders[&quot;Authorization&quot;] = (\n    &quot;ACS3-HMAC-SHA256 Credential=&quot; + os.environ[&quot;POP_ACCESS_KEY_ID&quot;]\n    + &quot;,SignedHeaders=&quot; + signed_headers + &quot;,Signature=&quot; + pop_sig\n)\n\nconn = http.client.HTTPSConnection(host, timeout=30)\ntry:\n    conn.request(&quot;POST&quot;, path, body=payload, headers=headers)\n    resp = conn.getresponse()\n    print(&quot;HTTP&quot;, resp.status, &quot;POP RequestId:&quot;, resp.getheader(&quot;x-acs-request-id&quot;))\n    print(resp.read().decode(&quot;utf-8&quot;))\nfinally:\n    conn.close()\n</c></h1>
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
                Version = "2026-12-15",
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
        /// <para>查询、升级或降级联网 Agent 的版本权益。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>ManageAgentEntitlements 管理联网 Agent 权益\n\n用于查询当前联网 Agent 服务的开通状态与生效版本，或对已生效的服务进行版本升级 / 降级。\n\n请先调用联网 Agent 的 <c>OpenService</c> 开通服务。本接口仅使用阿里云 OpenAPI 鉴权。使用阿里云 AccessKey 或 STS 临时凭据按 ACS3 协议签名，无需另行计算业务签名。\n\n## 1. 接口基本信息\n\n| 项目 | 内容 |\n| --- | --- |\n| 产品 / Action / Version | <c>QwenB2BChat</c> / <c>ManageAgentEntitlements</c> / <c>2026-12-15</c> |\n| 方法与路径 | <c>POST /v1/api/agent/entitlements</c>（HTTPS，UTF-8 JSON 正文，不带 query 参数） |\n| POP 服务域名（Endpoint） | <c>qwenb2bchat.cn-zhangjiakou.aliyuncs.com</c> |\n| 完整请求地址 | <c>https://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/agent/entitlements</c> |\n| RAM Action | <c>qwenb2bchat:ManageAgentEntitlements</c> |\n\n### 版本权益说明\n\n版本由低到高依次为：<c>BASIC</c>（基础版）→ <c>FLAGSHIP</c>（旗舰版）→ <c>PROFESSIONAL</c>（专业版）。升降级时可直接指定任意符合方向的目标版本（例如从 <c>BASIC</c> 直接升至 <c>PROFESSIONAL</c>）。\n\n| 版本代码 | 名称 | 核心能力范围 |\n| --- | --- | --- |\n| <c>BASIC</c> | 基础版 | 支持纯文本联网问答，可进行多轮对话。回答可包含 Markdown 列表和表格。 |\n| <c>FLAGSHIP</c> | 旗舰版 | 包含基础版全部能力，并支持图片输入和输出、深度思考及实时语音交互（<c>StreamVoice</c>）。 |\n| <c>PROFESSIONAL</c> | 专业版 | 包含旗舰版全部能力，并支持在对话中使用医疗问答和学习辅导能力。 |\n\n专业版用户可直接在 <c>Chat</c> 中提问，无需指定 Agent。若要指定学习 Agent（<c>study_qa</c>），须另获相应授权。若要指定医疗问答或解读体检报告，请开通千问健康并调用 <c>MedicalAgentChat</c>。\n\n## 2. 请求说明\n\n### 2.1 请求头\n\n- <c>Content-Type</c> 必填，固定为 <c>application/json</c>。使用阿里云 SDK 时，由 SDK 生成阿里云鉴权头。\n\n### 2.2 请求正文\n\n&gt; <b>请求字段</b>　请按操作类型选择字段，多余字段或 <c>null</c> 会导致请求失败。\n&gt; - <c>action: &quot;QUERY&quot;</c> 时，请求正文<b>只包含 <c>action</c></b>（即 <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>），必须<b>省略</b> <c>edition</c> 和 <c>operationId</c>，不能传 <c>null</c> 或空串，否则返回 <c>400 INVALID_REQUEST</c>。\n&gt; - <c>action: &quot;UPGRADE&quot;</c> 或 <c>&quot;DOWNGRADE&quot;</c> 时，必须同时传入 <c>action</c>、<c>edition</c>、<c>operationId</c> 3 个字段，不可省略或附加其他字段。\n\n| 字段 | 类型 | 必填 | 默认值 | 说明 |\n| --- | --- | --- | --- | --- |\n| <c>action</c> | string | 是 | 无 | 操作类型：<c>QUERY</c>（查询）、<c>UPGRADE</c>（升级）、<c>DOWNGRADE</c>（降级）。 |\n| <c>edition</c> | string | 升降级时必填；<c>QUERY</c> 时须省略 | 无 | 目标版本：<c>BASIC</c>、<c>FLAGSHIP</c> 或 <c>PROFESSIONAL</c>。 |\n| <c>operationId</c> | string | 升降级时必填；<c>QUERY</c> 时须省略 | 无 | 幂等操作标识，匹配 <c>^[A-Za-z0-9._-]{1,64}$</c>。同一次版本变更重试时复用原值；相同 <c>operationId</c> 修改目标参数返回 <c>409 CONFLICT</c>。 |\n\n## 3. 响应说明\n\n成功响应返回 HTTP 200，包含 <c>status</c>、<c>edition</c>、<c>effective</c> 三个字段（不含 <c>error</c>）；失败时返回非 2xx HTTP 状态码及 <c>error</c> 对象。\n\n| 字段 | 类型 | 说明 |\n| --- | --- | --- |\n| <c>status</c> | string | 当前权益状态：<c>NOT_OPENED</c>（未开通）、<c>OPENING</c>（开通中）、<c>ORDER_UNKNOWN</c>（创单待确认）、<c>REJECTED</c>（开通被拒）、<c>ACTIVE</c>（已生效）、<c>INACTIVE</c>（暂不可用，如停服/未激活）、<c>CLOSED</c>（已关停）。 |\n| <c>edition</c> | string | 当前版本为 <c>BASIC</c>、<c>FLAGSHIP</c> 或 <c>PROFESSIONAL</c>。没有生效版本时为 <c>NONE</c>。 |\n| <c>effective</c> | boolean | 当前权益是否可用（仅当 <c>status == &quot;ACTIVE&quot;</c> 且 <c>edition != &quot;NONE&quot;</c> 时为 <c>true</c>）。 |\n| <c>error</c> | object | 仅失败时返回。读取 <c>code</c>、<c>message</c> 和 <c>requestId</c>，其中 <c>request_id</c> 与 <c>requestId</c> 值相同。 |\n\n## 4. 错误码说明\n\n| HTTP 状态 | 错误码 | 说明与处理建议 |\n| --- | --- | --- |\n| 400 | <c>INVALID_REQUEST</c> | JSON 格式非法、<c>QUERY</c> 误传 <c>edition</c>/<c>operationId</c>（含 <c>null</c>）、升降级缺少必填项或带 query 参数。 |\n| 401、503 | <c>NANTIANMEN_ORIGIN_UNVERIFIED</c> | 确认使用本接口的完整请求地址。若仍失败，请保留请求 ID 联系服务支持。 |\n| 403 | <c>TENANT_DISABLED</c> | 服务当前已停用，请联系服务支持。 |\n| 403 | <c>NANTIANMEN_ACCOUNT_UNVERIFIED</c> | 未找到当前账号对应的有效开通绑定记录，请先确认已完成 <c>OpenService</c> 开通。 |\n| 409 | <c>CONFLICT</c> | 变更方向与当前版本冲突（如当前已是 <c>PROFESSIONAL</c> 仍请求 <c>UPGRADE</c>）、同一 <c>operationId</c> 参数不一致，或当前套餐来源不支持自助变更版本。 |\n| 409 | <c>NANTIANMEN_ACTIVE_INSTANCE_REQUIRED</c> | 升降级要求服务已处于 <c>ACTIVE</c> 生效状态（待生效、停服或释放状态均不可变更版本）。 |\n| 409 | <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c> | 订单与当前账号的归属关系不一致，请联系服务支持处理。 |\n| 413 | <c>PAYLOAD_TOO_LARGE</c> | 请精简请求正文，查询时只需发送 <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>。 |\n| 415 | <c>UNSUPPORTED_MEDIA_TYPE</c> | <c>Content-Type</c> 必须为 <c>application/json</c>。 |\n| 503 | <c>NANTIANMEN_ORDER_UNAVAILABLE</c> | 暂时无法确认订单状态。请稍后查询，勿连续提交申请。 |\n| 503 | <c>NANTIANMEN_OPEN_UNAVAILABLE</c> | 服务暂不可用或并发繁忙，请稍后重试。 |\n\n请保留响应中的业务请求号和响应头 <c>x-acs-request-id</c>。以下是 HTTP 400 的失败示例。\n\n<c>json\n{&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST&quot;,&quot;message&quot;:&quot;service activation failed&quot;,&quot;request_id&quot;:&quot;entitlement-001&quot;,&quot;requestId&quot;:&quot;entitlement-001&quot;}}\n</c>\n\n## 5. 请求与响应示例\n\n### 5.1 查询当前权益\n\n请求正文：\n\n<c>json\n{&quot;action&quot;:&quot;QUERY&quot;}\n</c>\n\n成功响应（HTTP 200，基础版已生效）：\n\n<c>json\n{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}\n</c>\n\n### 5.2 升级至专业版\n\n请求正文：\n\n<c>json\n{&quot;action&quot;:&quot;UPGRADE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;operationId&quot;:&quot;upgrade-20261201-001&quot;}\n</c>\n\n成功响应（HTTP 200）：\n\n<c>json\n{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;effective&quot;:true}\n</c>\n\n### 5.3 降级至基础版\n\n请求正文：\n\n<c>json\n{&quot;action&quot;:&quot;DOWNGRADE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;operationId&quot;:&quot;downgrade-20261201-001&quot;}\n</c>\n\n成功响应（HTTP 200）：\n\n<c>json\n{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}\n</c>\n\n### 5.4 完整 Python 3 ACS3 签名调用示例\n\n将阿里云凭据设为 <c>POP_ACCESS_KEY_ID</c> 和 <c>POP_ACCESS_KEY_SECRET</c>，使用 STS 时另设 <c>POP_SECURITY_TOKEN</c>。默认执行 <c>QUERY</c>。升级时设置 <c>ACTION=UPGRADE</c>，降级时设置 <c>ACTION=DOWNGRADE</c>。变更版本时还需设置目标版本 <c>EDITION</c> 和唯一的 <c>OPERATION_ID</c>。同一次操作重试必须沿用原操作号，新的变更使用新操作号。\n\n<c>python\nimport datetime, hashlib, hmac, http.client, json, os, secrets, time\n\ndef sha(data: bytes) -&gt; str:\n    return hashlib.sha256(data).hexdigest()\n\ndef mac(secret: str, value: str) -&gt; str:\n    return hmac.new(secret.encode(&quot;utf-8&quot;), value.encode(&quot;utf-8&quot;), hashlib.sha256).hexdigest()\n\nhost = &quot;qwenb2bchat.cn-zhangjiakou.aliyuncs.com&quot;\npath = &quot;/v1/api/agent/entitlements&quot;\naction = os.environ.get(&quot;ACTION&quot;, &quot;QUERY&quot;).upper()\n\nbody = {&quot;action&quot;: action}\nif action in (&quot;UPGRADE&quot;, &quot;DOWNGRADE&quot;):\n    body[&quot;edition&quot;] = os.environ[&quot;EDITION&quot;]\n    body[&quot;operationId&quot;] = os.environ[&quot;OPERATION_ID&quot;]  # 同一操作重试时复用\n\n# 使用同一份 UTF-8 字节计算阿里云请求摘要并发送请求。\npayload = json.dumps(body, ensure_ascii=False, separators=(&quot;,&quot;, &quot;:&quot;)).encode(&quot;utf-8&quot;)\npayload_hash = sha(payload)\n\nheaders = {\n    &quot;host&quot;: host,\n    &quot;content-type&quot;: &quot;application/json&quot;,\n    &quot;x-acs-action&quot;: &quot;ManageAgentEntitlements&quot;,\n    &quot;x-acs-version&quot;: &quot;2026-12-15&quot;,\n    &quot;x-acs-date&quot;: datetime.datetime.now(datetime.timezone.utc).strftime(&quot;%Y-%m-%dT%H:%M:%SZ&quot;),\n    &quot;x-acs-signature-nonce&quot;: secrets.token_hex(16),\n    &quot;x-acs-content-sha256&quot;: payload_hash,\n}\nif os.environ.get(&quot;POP_SECURITY_TOKEN&quot;):\n    headers[&quot;x-acs-security-token&quot;] = os.environ[&quot;POP_SECURITY_TOKEN&quot;]\n\nsigned_names = sorted(k for k in headers if k in (&quot;host&quot;, &quot;content-type&quot;) or k.startswith(&quot;x-acs-&quot;))\ncanonical_headers = &quot;&quot;.join(k + &quot;:&quot; + headers[k].strip() + &quot;\\n&quot; for k in signed_names)\nsigned_headers = &quot;;&quot;.join(signed_names)\ncanonical_request = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, canonical_headers, signed_headers, payload_hash))\npop_sig = mac(os.environ[&quot;POP_ACCESS_KEY_SECRET&quot;], &quot;ACS3-HMAC-SHA256\\n&quot; + sha(canonical_request.encode(&quot;utf-8&quot;)))\nheaders[&quot;Authorization&quot;] = (\n    &quot;ACS3-HMAC-SHA256 Credential=&quot; + os.environ[&quot;POP_ACCESS_KEY_ID&quot;]\n    + &quot;,SignedHeaders=&quot; + signed_headers + &quot;,Signature=&quot; + pop_sig\n)\n\nconn = http.client.HTTPSConnection(host, timeout=30)\ntry:\n    conn.request(&quot;POST&quot;, path, body=payload, headers=headers)\n    resp = conn.getresponse()\n    print(&quot;HTTP&quot;, resp.status, &quot;POP RequestId:&quot;, resp.getheader(&quot;x-acs-request-id&quot;))\n    print(resp.read().decode(&quot;utf-8&quot;))\nfinally:\n    conn.close()\n</c></h1>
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
                Version = "2026-12-15",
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
        /// <para>查询、升级或降级联网 Agent 的版本权益。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>ManageAgentEntitlements 管理联网 Agent 权益\n\n用于查询当前联网 Agent 服务的开通状态与生效版本，或对已生效的服务进行版本升级 / 降级。\n\n请先调用联网 Agent 的 <c>OpenService</c> 开通服务。本接口仅使用阿里云 OpenAPI 鉴权。使用阿里云 AccessKey 或 STS 临时凭据按 ACS3 协议签名，无需另行计算业务签名。\n\n## 1. 接口基本信息\n\n| 项目 | 内容 |\n| --- | --- |\n| 产品 / Action / Version | <c>QwenB2BChat</c> / <c>ManageAgentEntitlements</c> / <c>2026-12-15</c> |\n| 方法与路径 | <c>POST /v1/api/agent/entitlements</c>（HTTPS，UTF-8 JSON 正文，不带 query 参数） |\n| POP 服务域名（Endpoint） | <c>qwenb2bchat.cn-zhangjiakou.aliyuncs.com</c> |\n| 完整请求地址 | <c>https://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/agent/entitlements</c> |\n| RAM Action | <c>qwenb2bchat:ManageAgentEntitlements</c> |\n\n### 版本权益说明\n\n版本由低到高依次为：<c>BASIC</c>（基础版）→ <c>FLAGSHIP</c>（旗舰版）→ <c>PROFESSIONAL</c>（专业版）。升降级时可直接指定任意符合方向的目标版本（例如从 <c>BASIC</c> 直接升至 <c>PROFESSIONAL</c>）。\n\n| 版本代码 | 名称 | 核心能力范围 |\n| --- | --- | --- |\n| <c>BASIC</c> | 基础版 | 支持纯文本联网问答，可进行多轮对话。回答可包含 Markdown 列表和表格。 |\n| <c>FLAGSHIP</c> | 旗舰版 | 包含基础版全部能力，并支持图片输入和输出、深度思考及实时语音交互（<c>StreamVoice</c>）。 |\n| <c>PROFESSIONAL</c> | 专业版 | 包含旗舰版全部能力，并支持在对话中使用医疗问答和学习辅导能力。 |\n\n专业版用户可直接在 <c>Chat</c> 中提问，无需指定 Agent。若要指定学习 Agent（<c>study_qa</c>），须另获相应授权。若要指定医疗问答或解读体检报告，请开通千问健康并调用 <c>MedicalAgentChat</c>。\n\n## 2. 请求说明\n\n### 2.1 请求头\n\n- <c>Content-Type</c> 必填，固定为 <c>application/json</c>。使用阿里云 SDK 时，由 SDK 生成阿里云鉴权头。\n\n### 2.2 请求正文\n\n&gt; <b>请求字段</b>　请按操作类型选择字段，多余字段或 <c>null</c> 会导致请求失败。\n&gt; - <c>action: &quot;QUERY&quot;</c> 时，请求正文<b>只包含 <c>action</c></b>（即 <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>），必须<b>省略</b> <c>edition</c> 和 <c>operationId</c>，不能传 <c>null</c> 或空串，否则返回 <c>400 INVALID_REQUEST</c>。\n&gt; - <c>action: &quot;UPGRADE&quot;</c> 或 <c>&quot;DOWNGRADE&quot;</c> 时，必须同时传入 <c>action</c>、<c>edition</c>、<c>operationId</c> 3 个字段，不可省略或附加其他字段。\n\n| 字段 | 类型 | 必填 | 默认值 | 说明 |\n| --- | --- | --- | --- | --- |\n| <c>action</c> | string | 是 | 无 | 操作类型：<c>QUERY</c>（查询）、<c>UPGRADE</c>（升级）、<c>DOWNGRADE</c>（降级）。 |\n| <c>edition</c> | string | 升降级时必填；<c>QUERY</c> 时须省略 | 无 | 目标版本：<c>BASIC</c>、<c>FLAGSHIP</c> 或 <c>PROFESSIONAL</c>。 |\n| <c>operationId</c> | string | 升降级时必填；<c>QUERY</c> 时须省略 | 无 | 幂等操作标识，匹配 <c>^[A-Za-z0-9._-]{1,64}$</c>。同一次版本变更重试时复用原值；相同 <c>operationId</c> 修改目标参数返回 <c>409 CONFLICT</c>。 |\n\n## 3. 响应说明\n\n成功响应返回 HTTP 200，包含 <c>status</c>、<c>edition</c>、<c>effective</c> 三个字段（不含 <c>error</c>）；失败时返回非 2xx HTTP 状态码及 <c>error</c> 对象。\n\n| 字段 | 类型 | 说明 |\n| --- | --- | --- |\n| <c>status</c> | string | 当前权益状态：<c>NOT_OPENED</c>（未开通）、<c>OPENING</c>（开通中）、<c>ORDER_UNKNOWN</c>（创单待确认）、<c>REJECTED</c>（开通被拒）、<c>ACTIVE</c>（已生效）、<c>INACTIVE</c>（暂不可用，如停服/未激活）、<c>CLOSED</c>（已关停）。 |\n| <c>edition</c> | string | 当前版本为 <c>BASIC</c>、<c>FLAGSHIP</c> 或 <c>PROFESSIONAL</c>。没有生效版本时为 <c>NONE</c>。 |\n| <c>effective</c> | boolean | 当前权益是否可用（仅当 <c>status == &quot;ACTIVE&quot;</c> 且 <c>edition != &quot;NONE&quot;</c> 时为 <c>true</c>）。 |\n| <c>error</c> | object | 仅失败时返回。读取 <c>code</c>、<c>message</c> 和 <c>requestId</c>，其中 <c>request_id</c> 与 <c>requestId</c> 值相同。 |\n\n## 4. 错误码说明\n\n| HTTP 状态 | 错误码 | 说明与处理建议 |\n| --- | --- | --- |\n| 400 | <c>INVALID_REQUEST</c> | JSON 格式非法、<c>QUERY</c> 误传 <c>edition</c>/<c>operationId</c>（含 <c>null</c>）、升降级缺少必填项或带 query 参数。 |\n| 401、503 | <c>NANTIANMEN_ORIGIN_UNVERIFIED</c> | 确认使用本接口的完整请求地址。若仍失败，请保留请求 ID 联系服务支持。 |\n| 403 | <c>TENANT_DISABLED</c> | 服务当前已停用，请联系服务支持。 |\n| 403 | <c>NANTIANMEN_ACCOUNT_UNVERIFIED</c> | 未找到当前账号对应的有效开通绑定记录，请先确认已完成 <c>OpenService</c> 开通。 |\n| 409 | <c>CONFLICT</c> | 变更方向与当前版本冲突（如当前已是 <c>PROFESSIONAL</c> 仍请求 <c>UPGRADE</c>）、同一 <c>operationId</c> 参数不一致，或当前套餐来源不支持自助变更版本。 |\n| 409 | <c>NANTIANMEN_ACTIVE_INSTANCE_REQUIRED</c> | 升降级要求服务已处于 <c>ACTIVE</c> 生效状态（待生效、停服或释放状态均不可变更版本）。 |\n| 409 | <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c> | 订单与当前账号的归属关系不一致，请联系服务支持处理。 |\n| 413 | <c>PAYLOAD_TOO_LARGE</c> | 请精简请求正文，查询时只需发送 <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>。 |\n| 415 | <c>UNSUPPORTED_MEDIA_TYPE</c> | <c>Content-Type</c> 必须为 <c>application/json</c>。 |\n| 503 | <c>NANTIANMEN_ORDER_UNAVAILABLE</c> | 暂时无法确认订单状态。请稍后查询，勿连续提交申请。 |\n| 503 | <c>NANTIANMEN_OPEN_UNAVAILABLE</c> | 服务暂不可用或并发繁忙，请稍后重试。 |\n\n请保留响应中的业务请求号和响应头 <c>x-acs-request-id</c>。以下是 HTTP 400 的失败示例。\n\n<c>json\n{&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST&quot;,&quot;message&quot;:&quot;service activation failed&quot;,&quot;request_id&quot;:&quot;entitlement-001&quot;,&quot;requestId&quot;:&quot;entitlement-001&quot;}}\n</c>\n\n## 5. 请求与响应示例\n\n### 5.1 查询当前权益\n\n请求正文：\n\n<c>json\n{&quot;action&quot;:&quot;QUERY&quot;}\n</c>\n\n成功响应（HTTP 200，基础版已生效）：\n\n<c>json\n{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}\n</c>\n\n### 5.2 升级至专业版\n\n请求正文：\n\n<c>json\n{&quot;action&quot;:&quot;UPGRADE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;operationId&quot;:&quot;upgrade-20261201-001&quot;}\n</c>\n\n成功响应（HTTP 200）：\n\n<c>json\n{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;effective&quot;:true}\n</c>\n\n### 5.3 降级至基础版\n\n请求正文：\n\n<c>json\n{&quot;action&quot;:&quot;DOWNGRADE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;operationId&quot;:&quot;downgrade-20261201-001&quot;}\n</c>\n\n成功响应（HTTP 200）：\n\n<c>json\n{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}\n</c>\n\n### 5.4 完整 Python 3 ACS3 签名调用示例\n\n将阿里云凭据设为 <c>POP_ACCESS_KEY_ID</c> 和 <c>POP_ACCESS_KEY_SECRET</c>，使用 STS 时另设 <c>POP_SECURITY_TOKEN</c>。默认执行 <c>QUERY</c>。升级时设置 <c>ACTION=UPGRADE</c>，降级时设置 <c>ACTION=DOWNGRADE</c>。变更版本时还需设置目标版本 <c>EDITION</c> 和唯一的 <c>OPERATION_ID</c>。同一次操作重试必须沿用原操作号，新的变更使用新操作号。\n\n<c>python\nimport datetime, hashlib, hmac, http.client, json, os, secrets, time\n\ndef sha(data: bytes) -&gt; str:\n    return hashlib.sha256(data).hexdigest()\n\ndef mac(secret: str, value: str) -&gt; str:\n    return hmac.new(secret.encode(&quot;utf-8&quot;), value.encode(&quot;utf-8&quot;), hashlib.sha256).hexdigest()\n\nhost = &quot;qwenb2bchat.cn-zhangjiakou.aliyuncs.com&quot;\npath = &quot;/v1/api/agent/entitlements&quot;\naction = os.environ.get(&quot;ACTION&quot;, &quot;QUERY&quot;).upper()\n\nbody = {&quot;action&quot;: action}\nif action in (&quot;UPGRADE&quot;, &quot;DOWNGRADE&quot;):\n    body[&quot;edition&quot;] = os.environ[&quot;EDITION&quot;]\n    body[&quot;operationId&quot;] = os.environ[&quot;OPERATION_ID&quot;]  # 同一操作重试时复用\n\n# 使用同一份 UTF-8 字节计算阿里云请求摘要并发送请求。\npayload = json.dumps(body, ensure_ascii=False, separators=(&quot;,&quot;, &quot;:&quot;)).encode(&quot;utf-8&quot;)\npayload_hash = sha(payload)\n\nheaders = {\n    &quot;host&quot;: host,\n    &quot;content-type&quot;: &quot;application/json&quot;,\n    &quot;x-acs-action&quot;: &quot;ManageAgentEntitlements&quot;,\n    &quot;x-acs-version&quot;: &quot;2026-12-15&quot;,\n    &quot;x-acs-date&quot;: datetime.datetime.now(datetime.timezone.utc).strftime(&quot;%Y-%m-%dT%H:%M:%SZ&quot;),\n    &quot;x-acs-signature-nonce&quot;: secrets.token_hex(16),\n    &quot;x-acs-content-sha256&quot;: payload_hash,\n}\nif os.environ.get(&quot;POP_SECURITY_TOKEN&quot;):\n    headers[&quot;x-acs-security-token&quot;] = os.environ[&quot;POP_SECURITY_TOKEN&quot;]\n\nsigned_names = sorted(k for k in headers if k in (&quot;host&quot;, &quot;content-type&quot;) or k.startswith(&quot;x-acs-&quot;))\ncanonical_headers = &quot;&quot;.join(k + &quot;:&quot; + headers[k].strip() + &quot;\\n&quot; for k in signed_names)\nsigned_headers = &quot;;&quot;.join(signed_names)\ncanonical_request = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, canonical_headers, signed_headers, payload_hash))\npop_sig = mac(os.environ[&quot;POP_ACCESS_KEY_SECRET&quot;], &quot;ACS3-HMAC-SHA256\\n&quot; + sha(canonical_request.encode(&quot;utf-8&quot;)))\nheaders[&quot;Authorization&quot;] = (\n    &quot;ACS3-HMAC-SHA256 Credential=&quot; + os.environ[&quot;POP_ACCESS_KEY_ID&quot;]\n    + &quot;,SignedHeaders=&quot; + signed_headers + &quot;,Signature=&quot; + pop_sig\n)\n\nconn = http.client.HTTPSConnection(host, timeout=30)\ntry:\n    conn.request(&quot;POST&quot;, path, body=payload, headers=headers)\n    resp = conn.getresponse()\n    print(&quot;HTTP&quot;, resp.status, &quot;POP RequestId:&quot;, resp.getheader(&quot;x-acs-request-id&quot;))\n    print(resp.read().decode(&quot;utf-8&quot;))\nfinally:\n    conn.close()\n</c></h1>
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
        /// <para>查询、升级或降级联网 Agent 的版本权益。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h1>ManageAgentEntitlements 管理联网 Agent 权益\n\n用于查询当前联网 Agent 服务的开通状态与生效版本，或对已生效的服务进行版本升级 / 降级。\n\n请先调用联网 Agent 的 <c>OpenService</c> 开通服务。本接口仅使用阿里云 OpenAPI 鉴权。使用阿里云 AccessKey 或 STS 临时凭据按 ACS3 协议签名，无需另行计算业务签名。\n\n## 1. 接口基本信息\n\n| 项目 | 内容 |\n| --- | --- |\n| 产品 / Action / Version | <c>QwenB2BChat</c> / <c>ManageAgentEntitlements</c> / <c>2026-12-15</c> |\n| 方法与路径 | <c>POST /v1/api/agent/entitlements</c>（HTTPS，UTF-8 JSON 正文，不带 query 参数） |\n| POP 服务域名（Endpoint） | <c>qwenb2bchat.cn-zhangjiakou.aliyuncs.com</c> |\n| 完整请求地址 | <c>https://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/agent/entitlements</c> |\n| RAM Action | <c>qwenb2bchat:ManageAgentEntitlements</c> |\n\n### 版本权益说明\n\n版本由低到高依次为：<c>BASIC</c>（基础版）→ <c>FLAGSHIP</c>（旗舰版）→ <c>PROFESSIONAL</c>（专业版）。升降级时可直接指定任意符合方向的目标版本（例如从 <c>BASIC</c> 直接升至 <c>PROFESSIONAL</c>）。\n\n| 版本代码 | 名称 | 核心能力范围 |\n| --- | --- | --- |\n| <c>BASIC</c> | 基础版 | 支持纯文本联网问答，可进行多轮对话。回答可包含 Markdown 列表和表格。 |\n| <c>FLAGSHIP</c> | 旗舰版 | 包含基础版全部能力，并支持图片输入和输出、深度思考及实时语音交互（<c>StreamVoice</c>）。 |\n| <c>PROFESSIONAL</c> | 专业版 | 包含旗舰版全部能力，并支持在对话中使用医疗问答和学习辅导能力。 |\n\n专业版用户可直接在 <c>Chat</c> 中提问，无需指定 Agent。若要指定学习 Agent（<c>study_qa</c>），须另获相应授权。若要指定医疗问答或解读体检报告，请开通千问健康并调用 <c>MedicalAgentChat</c>。\n\n## 2. 请求说明\n\n### 2.1 请求头\n\n- <c>Content-Type</c> 必填，固定为 <c>application/json</c>。使用阿里云 SDK 时，由 SDK 生成阿里云鉴权头。\n\n### 2.2 请求正文\n\n&gt; <b>请求字段</b>　请按操作类型选择字段，多余字段或 <c>null</c> 会导致请求失败。\n&gt; - <c>action: &quot;QUERY&quot;</c> 时，请求正文<b>只包含 <c>action</c></b>（即 <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>），必须<b>省略</b> <c>edition</c> 和 <c>operationId</c>，不能传 <c>null</c> 或空串，否则返回 <c>400 INVALID_REQUEST</c>。\n&gt; - <c>action: &quot;UPGRADE&quot;</c> 或 <c>&quot;DOWNGRADE&quot;</c> 时，必须同时传入 <c>action</c>、<c>edition</c>、<c>operationId</c> 3 个字段，不可省略或附加其他字段。\n\n| 字段 | 类型 | 必填 | 默认值 | 说明 |\n| --- | --- | --- | --- | --- |\n| <c>action</c> | string | 是 | 无 | 操作类型：<c>QUERY</c>（查询）、<c>UPGRADE</c>（升级）、<c>DOWNGRADE</c>（降级）。 |\n| <c>edition</c> | string | 升降级时必填；<c>QUERY</c> 时须省略 | 无 | 目标版本：<c>BASIC</c>、<c>FLAGSHIP</c> 或 <c>PROFESSIONAL</c>。 |\n| <c>operationId</c> | string | 升降级时必填；<c>QUERY</c> 时须省略 | 无 | 幂等操作标识，匹配 <c>^[A-Za-z0-9._-]{1,64}$</c>。同一次版本变更重试时复用原值；相同 <c>operationId</c> 修改目标参数返回 <c>409 CONFLICT</c>。 |\n\n## 3. 响应说明\n\n成功响应返回 HTTP 200，包含 <c>status</c>、<c>edition</c>、<c>effective</c> 三个字段（不含 <c>error</c>）；失败时返回非 2xx HTTP 状态码及 <c>error</c> 对象。\n\n| 字段 | 类型 | 说明 |\n| --- | --- | --- |\n| <c>status</c> | string | 当前权益状态：<c>NOT_OPENED</c>（未开通）、<c>OPENING</c>（开通中）、<c>ORDER_UNKNOWN</c>（创单待确认）、<c>REJECTED</c>（开通被拒）、<c>ACTIVE</c>（已生效）、<c>INACTIVE</c>（暂不可用，如停服/未激活）、<c>CLOSED</c>（已关停）。 |\n| <c>edition</c> | string | 当前版本为 <c>BASIC</c>、<c>FLAGSHIP</c> 或 <c>PROFESSIONAL</c>。没有生效版本时为 <c>NONE</c>。 |\n| <c>effective</c> | boolean | 当前权益是否可用（仅当 <c>status == &quot;ACTIVE&quot;</c> 且 <c>edition != &quot;NONE&quot;</c> 时为 <c>true</c>）。 |\n| <c>error</c> | object | 仅失败时返回。读取 <c>code</c>、<c>message</c> 和 <c>requestId</c>，其中 <c>request_id</c> 与 <c>requestId</c> 值相同。 |\n\n## 4. 错误码说明\n\n| HTTP 状态 | 错误码 | 说明与处理建议 |\n| --- | --- | --- |\n| 400 | <c>INVALID_REQUEST</c> | JSON 格式非法、<c>QUERY</c> 误传 <c>edition</c>/<c>operationId</c>（含 <c>null</c>）、升降级缺少必填项或带 query 参数。 |\n| 401、503 | <c>NANTIANMEN_ORIGIN_UNVERIFIED</c> | 确认使用本接口的完整请求地址。若仍失败，请保留请求 ID 联系服务支持。 |\n| 403 | <c>TENANT_DISABLED</c> | 服务当前已停用，请联系服务支持。 |\n| 403 | <c>NANTIANMEN_ACCOUNT_UNVERIFIED</c> | 未找到当前账号对应的有效开通绑定记录，请先确认已完成 <c>OpenService</c> 开通。 |\n| 409 | <c>CONFLICT</c> | 变更方向与当前版本冲突（如当前已是 <c>PROFESSIONAL</c> 仍请求 <c>UPGRADE</c>）、同一 <c>operationId</c> 参数不一致，或当前套餐来源不支持自助变更版本。 |\n| 409 | <c>NANTIANMEN_ACTIVE_INSTANCE_REQUIRED</c> | 升降级要求服务已处于 <c>ACTIVE</c> 生效状态（待生效、停服或释放状态均不可变更版本）。 |\n| 409 | <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c> | 订单与当前账号的归属关系不一致，请联系服务支持处理。 |\n| 413 | <c>PAYLOAD_TOO_LARGE</c> | 请精简请求正文，查询时只需发送 <c>{&quot;action&quot;:&quot;QUERY&quot;}</c>。 |\n| 415 | <c>UNSUPPORTED_MEDIA_TYPE</c> | <c>Content-Type</c> 必须为 <c>application/json</c>。 |\n| 503 | <c>NANTIANMEN_ORDER_UNAVAILABLE</c> | 暂时无法确认订单状态。请稍后查询，勿连续提交申请。 |\n| 503 | <c>NANTIANMEN_OPEN_UNAVAILABLE</c> | 服务暂不可用或并发繁忙，请稍后重试。 |\n\n请保留响应中的业务请求号和响应头 <c>x-acs-request-id</c>。以下是 HTTP 400 的失败示例。\n\n<c>json\n{&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST&quot;,&quot;message&quot;:&quot;service activation failed&quot;,&quot;request_id&quot;:&quot;entitlement-001&quot;,&quot;requestId&quot;:&quot;entitlement-001&quot;}}\n</c>\n\n## 5. 请求与响应示例\n\n### 5.1 查询当前权益\n\n请求正文：\n\n<c>json\n{&quot;action&quot;:&quot;QUERY&quot;}\n</c>\n\n成功响应（HTTP 200，基础版已生效）：\n\n<c>json\n{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}\n</c>\n\n### 5.2 升级至专业版\n\n请求正文：\n\n<c>json\n{&quot;action&quot;:&quot;UPGRADE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;operationId&quot;:&quot;upgrade-20261201-001&quot;}\n</c>\n\n成功响应（HTTP 200）：\n\n<c>json\n{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;PROFESSIONAL&quot;,&quot;effective&quot;:true}\n</c>\n\n### 5.3 降级至基础版\n\n请求正文：\n\n<c>json\n{&quot;action&quot;:&quot;DOWNGRADE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;operationId&quot;:&quot;downgrade-20261201-001&quot;}\n</c>\n\n成功响应（HTTP 200）：\n\n<c>json\n{&quot;status&quot;:&quot;ACTIVE&quot;,&quot;edition&quot;:&quot;BASIC&quot;,&quot;effective&quot;:true}\n</c>\n\n### 5.4 完整 Python 3 ACS3 签名调用示例\n\n将阿里云凭据设为 <c>POP_ACCESS_KEY_ID</c> 和 <c>POP_ACCESS_KEY_SECRET</c>，使用 STS 时另设 <c>POP_SECURITY_TOKEN</c>。默认执行 <c>QUERY</c>。升级时设置 <c>ACTION=UPGRADE</c>，降级时设置 <c>ACTION=DOWNGRADE</c>。变更版本时还需设置目标版本 <c>EDITION</c> 和唯一的 <c>OPERATION_ID</c>。同一次操作重试必须沿用原操作号，新的变更使用新操作号。\n\n<c>python\nimport datetime, hashlib, hmac, http.client, json, os, secrets, time\n\ndef sha(data: bytes) -&gt; str:\n    return hashlib.sha256(data).hexdigest()\n\ndef mac(secret: str, value: str) -&gt; str:\n    return hmac.new(secret.encode(&quot;utf-8&quot;), value.encode(&quot;utf-8&quot;), hashlib.sha256).hexdigest()\n\nhost = &quot;qwenb2bchat.cn-zhangjiakou.aliyuncs.com&quot;\npath = &quot;/v1/api/agent/entitlements&quot;\naction = os.environ.get(&quot;ACTION&quot;, &quot;QUERY&quot;).upper()\n\nbody = {&quot;action&quot;: action}\nif action in (&quot;UPGRADE&quot;, &quot;DOWNGRADE&quot;):\n    body[&quot;edition&quot;] = os.environ[&quot;EDITION&quot;]\n    body[&quot;operationId&quot;] = os.environ[&quot;OPERATION_ID&quot;]  # 同一操作重试时复用\n\n# 使用同一份 UTF-8 字节计算阿里云请求摘要并发送请求。\npayload = json.dumps(body, ensure_ascii=False, separators=(&quot;,&quot;, &quot;:&quot;)).encode(&quot;utf-8&quot;)\npayload_hash = sha(payload)\n\nheaders = {\n    &quot;host&quot;: host,\n    &quot;content-type&quot;: &quot;application/json&quot;,\n    &quot;x-acs-action&quot;: &quot;ManageAgentEntitlements&quot;,\n    &quot;x-acs-version&quot;: &quot;2026-12-15&quot;,\n    &quot;x-acs-date&quot;: datetime.datetime.now(datetime.timezone.utc).strftime(&quot;%Y-%m-%dT%H:%M:%SZ&quot;),\n    &quot;x-acs-signature-nonce&quot;: secrets.token_hex(16),\n    &quot;x-acs-content-sha256&quot;: payload_hash,\n}\nif os.environ.get(&quot;POP_SECURITY_TOKEN&quot;):\n    headers[&quot;x-acs-security-token&quot;] = os.environ[&quot;POP_SECURITY_TOKEN&quot;]\n\nsigned_names = sorted(k for k in headers if k in (&quot;host&quot;, &quot;content-type&quot;) or k.startswith(&quot;x-acs-&quot;))\ncanonical_headers = &quot;&quot;.join(k + &quot;:&quot; + headers[k].strip() + &quot;\\n&quot; for k in signed_names)\nsigned_headers = &quot;;&quot;.join(signed_names)\ncanonical_request = &quot;\\n&quot;.join((&quot;POST&quot;, path, &quot;&quot;, canonical_headers, signed_headers, payload_hash))\npop_sig = mac(os.environ[&quot;POP_ACCESS_KEY_SECRET&quot;], &quot;ACS3-HMAC-SHA256\\n&quot; + sha(canonical_request.encode(&quot;utf-8&quot;)))\nheaders[&quot;Authorization&quot;] = (\n    &quot;ACS3-HMAC-SHA256 Credential=&quot; + os.environ[&quot;POP_ACCESS_KEY_ID&quot;]\n    + &quot;,SignedHeaders=&quot; + signed_headers + &quot;,Signature=&quot; + pop_sig\n)\n\nconn = http.client.HTTPSConnection(host, timeout=30)\ntry:\n    conn.request(&quot;POST&quot;, path, body=payload, headers=headers)\n    resp = conn.getresponse()\n    print(&quot;HTTP&quot;, resp.status, &quot;POP RequestId:&quot;, resp.getheader(&quot;x-acs-request-id&quot;))\n    print(resp.read().decode(&quot;utf-8&quot;))\nfinally:\n    conn.close()\n</c></h1>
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
        /// <para>为当前阿里云主账号申请开通联网 Agent服务。</para>
        /// </summary>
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
                Version = "2026-12-15",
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
        /// <para>为当前阿里云主账号申请开通联网 Agent服务。</para>
        /// </summary>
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
                Version = "2026-12-15",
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
        /// <para>为当前阿里云主账号申请开通联网 Agent服务。</para>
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
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return OpenServiceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>为当前阿里云主账号申请开通联网 Agent服务。</para>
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
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await OpenServiceWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>通过 WebSocket 上传语音并接收识别文字、Agent 回复及合成音频，支持图文辅助输入、识别上下文和会话历史。接口说明包含完整握手、控制帧、音频帧、返回事件与错误处理协议。</para>
        /// </summary>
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
                Version = "2026-12-15",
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
        /// <para>通过 WebSocket 上传语音并接收识别文字、Agent 回复及合成音频，支持图文辅助输入、识别上下文和会话历史。接口说明包含完整握手、控制帧、音频帧、返回事件与错误处理协议。</para>
        /// </summary>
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
                Version = "2026-12-15",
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
        /// <para>通过 WebSocket 上传语音并接收识别文字、Agent 回复及合成音频，支持图文辅助输入、识别上下文和会话历史。接口说明包含完整握手、控制帧、音频帧、返回事件与错误处理协议。</para>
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
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return StreamVoiceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>通过 WebSocket 上传语音并接收识别文字、Agent 回复及合成音频，支持图文辅助输入、识别上下文和会话历史。接口说明包含完整握手、控制帧、音频帧、返回事件与错误处理协议。</para>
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
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await StreamVoiceWithOptionsAsync(request, headers, runtime);
        }

    }
}
