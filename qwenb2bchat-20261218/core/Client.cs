// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.QwenB2BChat20261218.Models;

namespace AlibabaCloud.SDK.QwenB2BChat20261218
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
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>请求说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于发起联网 Agent 文本或多模态（图片/文件，视开通套餐而定）多轮对话，使用阿里云 OpenAPI 鉴权，请求与响应默认采用 JSON 格式。</description></item>
        /// <item><description>需先调用 <c>OpenService</c> 开通服务；具体可用能力（深度思考、图文输入、语音播报、直达 Agent 等）以当前生效套餐为准。</description></item>
        /// </list>
        /// <h2>流式与关键能力</h2>
        /// <list type="bullet">
        /// <item><description><b>流式输出（SSE）</b>：请求头传入 <c>Accept: text/event-stream</c> 并将 <c>params.responseStreaming</c> 设为 <c>true</c>，服务端按事件流推送增量内容，以 <c>complete</c> 或 <c>error</c> 事件结束。</description></item>
        /// <item><description><b>会话历史</b>：<c>communication.historyOwner</c> 支持 <c>CLIENT</c> 或 <c>GATEWAY</c>。仅当设置为 <c>GATEWAY</c> 时，千问服务才会按 <c>sessionId</c> 存储历史会话信息；设为 <c>CLIENT</c> 时服务端不存储历史会话，需由客户端自行传入多轮 <c>messages</c>。</description></item>
        /// <item><description><b>扩展参数</b>：<c>params.deepthink</c> 控制深度思考，<c>params.outputAudio</c> 控制语音播报输出，<c>params.directAgent</c> 可指定已授权的直达 Agent（如 <c>study_qa</c>）。</description></item>
        /// <item><description>建议保证每次请求的 <c>communication.requestId</c> 唯一，便于问题排查与对账。</description></item>
        /// </list>
        /// </description>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppId))
            {
                body["appId"] = request.AppId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppScene))
            {
                body["appScene"] = request.AppScene;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.HistoryOwner))
            {
                body["historyOwner"] = request.HistoryOwner;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RequestId))
            {
                body["requestId"] = request.RequestId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                body["sessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserInfo))
            {
                body["userInfo"] = request.UserInfo;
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
                Version = "2026-12-18",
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
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>请求说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于发起联网 Agent 文本或多模态（图片/文件，视开通套餐而定）多轮对话，使用阿里云 OpenAPI 鉴权，请求与响应默认采用 JSON 格式。</description></item>
        /// <item><description>需先调用 <c>OpenService</c> 开通服务；具体可用能力（深度思考、图文输入、语音播报、直达 Agent 等）以当前生效套餐为准。</description></item>
        /// </list>
        /// <h2>流式与关键能力</h2>
        /// <list type="bullet">
        /// <item><description><b>流式输出（SSE）</b>：请求头传入 <c>Accept: text/event-stream</c> 并将 <c>params.responseStreaming</c> 设为 <c>true</c>，服务端按事件流推送增量内容，以 <c>complete</c> 或 <c>error</c> 事件结束。</description></item>
        /// <item><description><b>会话历史</b>：<c>communication.historyOwner</c> 支持 <c>CLIENT</c> 或 <c>GATEWAY</c>。仅当设置为 <c>GATEWAY</c> 时，千问服务才会按 <c>sessionId</c> 存储历史会话信息；设为 <c>CLIENT</c> 时服务端不存储历史会话，需由客户端自行传入多轮 <c>messages</c>。</description></item>
        /// <item><description><b>扩展参数</b>：<c>params.deepthink</c> 控制深度思考，<c>params.outputAudio</c> 控制语音播报输出，<c>params.directAgent</c> 可指定已授权的直达 Agent（如 <c>study_qa</c>）。</description></item>
        /// <item><description>建议保证每次请求的 <c>communication.requestId</c> 唯一，便于问题排查与对账。</description></item>
        /// </list>
        /// </description>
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
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppId))
            {
                body["appId"] = request.AppId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AppScene))
            {
                body["appScene"] = request.AppScene;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.HistoryOwner))
            {
                body["historyOwner"] = request.HistoryOwner;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RequestId))
            {
                body["requestId"] = request.RequestId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                body["sessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserInfo))
            {
                body["userInfo"] = request.UserInfo;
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
                Version = "2026-12-18",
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
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>请求说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于发起联网 Agent 文本或多模态（图片/文件，视开通套餐而定）多轮对话，使用阿里云 OpenAPI 鉴权，请求与响应默认采用 JSON 格式。</description></item>
        /// <item><description>需先调用 <c>OpenService</c> 开通服务；具体可用能力（深度思考、图文输入、语音播报、直达 Agent 等）以当前生效套餐为准。</description></item>
        /// </list>
        /// <h2>流式与关键能力</h2>
        /// <list type="bullet">
        /// <item><description><b>流式输出（SSE）</b>：请求头传入 <c>Accept: text/event-stream</c> 并将 <c>params.responseStreaming</c> 设为 <c>true</c>，服务端按事件流推送增量内容，以 <c>complete</c> 或 <c>error</c> 事件结束。</description></item>
        /// <item><description><b>会话历史</b>：<c>communication.historyOwner</c> 支持 <c>CLIENT</c> 或 <c>GATEWAY</c>。仅当设置为 <c>GATEWAY</c> 时，千问服务才会按 <c>sessionId</c> 存储历史会话信息；设为 <c>CLIENT</c> 时服务端不存储历史会话，需由客户端自行传入多轮 <c>messages</c>。</description></item>
        /// <item><description><b>扩展参数</b>：<c>params.deepthink</c> 控制深度思考，<c>params.outputAudio</c> 控制语音播报输出，<c>params.directAgent</c> 可指定已授权的直达 Agent（如 <c>study_qa</c>）。</description></item>
        /// <item><description>建议保证每次请求的 <c>communication.requestId</c> 唯一，便于问题排查与对账。</description></item>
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
            ChatHeaders headers = new ChatHeaders();
            return ChatWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>发送文本或多模态消息进行联网对话，支持深度思考、会话历史管理以及完整 JSON 响应和 SSE 流式响应。具体 Agent 及媒体能力以已开通范围为准。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>请求说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于发起联网 Agent 文本或多模态（图片/文件，视开通套餐而定）多轮对话，使用阿里云 OpenAPI 鉴权，请求与响应默认采用 JSON 格式。</description></item>
        /// <item><description>需先调用 <c>OpenService</c> 开通服务；具体可用能力（深度思考、图文输入、语音播报、直达 Agent 等）以当前生效套餐为准。</description></item>
        /// </list>
        /// <h2>流式与关键能力</h2>
        /// <list type="bullet">
        /// <item><description><b>流式输出（SSE）</b>：请求头传入 <c>Accept: text/event-stream</c> 并将 <c>params.responseStreaming</c> 设为 <c>true</c>，服务端按事件流推送增量内容，以 <c>complete</c> 或 <c>error</c> 事件结束。</description></item>
        /// <item><description><b>会话历史</b>：<c>communication.historyOwner</c> 支持 <c>CLIENT</c> 或 <c>GATEWAY</c>。仅当设置为 <c>GATEWAY</c> 时，千问服务才会按 <c>sessionId</c> 存储历史会话信息；设为 <c>CLIENT</c> 时服务端不存储历史会话，需由客户端自行传入多轮 <c>messages</c>。</description></item>
        /// <item><description><b>扩展参数</b>：<c>params.deepthink</c> 控制深度思考，<c>params.outputAudio</c> 控制语音播报输出，<c>params.directAgent</c> 可指定已授权的直达 Agent（如 <c>study_qa</c>）。</description></item>
        /// <item><description>建议保证每次请求的 <c>communication.requestId</c> 唯一，便于问题排查与对账。</description></item>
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
        /// <h2>使用说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于查询联网 Agent 当前开通状态与生效版本，或在 <c>BASIC</c>（基础版）、<c>FLAGSHIP</c>（旗舰版）、<c>PROFESSIONAL</c>（专业版）之间升降配。</description></item>
        /// <item><description>使用阿里云 OpenAPI 鉴权，需具备 <c>qwenb2bchat:ManageAgentEntitlements</c> 权限，请求与响应均采用 JSON 格式。</description></item>
        /// </list>
        /// <h2>请求与状态要点</h2>
        /// <list type="bullet">
        /// <item><description>查询权益：<c>action</c> 传 <c>QUERY</c>（无需传 <c>edition</c> 和 <c>operationId</c>）。</description></item>
        /// <item><description>升级 / 降级：<c>action</c> 传 <c>UPGRADE</c> 或 <c>DOWNGRADE</c>，并同时传入目标 <c>edition</c> 及幂等号 <c>operationId</c>（1–64 位字母、数字、<c>.</c>、<c>_</c>、<c>-</c>）。</description></item>
        /// <item><description>当返回 <c>status</c> 为 <c>ACTIVE</c> 且 <c>effective</c> 为 <c>true</c> 时，表示对应套餐权益已生效。</description></item>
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
                Version = "2026-12-18",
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
        /// <h2>使用说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于查询联网 Agent 当前开通状态与生效版本，或在 <c>BASIC</c>（基础版）、<c>FLAGSHIP</c>（旗舰版）、<c>PROFESSIONAL</c>（专业版）之间升降配。</description></item>
        /// <item><description>使用阿里云 OpenAPI 鉴权，需具备 <c>qwenb2bchat:ManageAgentEntitlements</c> 权限，请求与响应均采用 JSON 格式。</description></item>
        /// </list>
        /// <h2>请求与状态要点</h2>
        /// <list type="bullet">
        /// <item><description>查询权益：<c>action</c> 传 <c>QUERY</c>（无需传 <c>edition</c> 和 <c>operationId</c>）。</description></item>
        /// <item><description>升级 / 降级：<c>action</c> 传 <c>UPGRADE</c> 或 <c>DOWNGRADE</c>，并同时传入目标 <c>edition</c> 及幂等号 <c>operationId</c>（1–64 位字母、数字、<c>.</c>、<c>_</c>、<c>-</c>）。</description></item>
        /// <item><description>当返回 <c>status</c> 为 <c>ACTIVE</c> 且 <c>effective</c> 为 <c>true</c> 时，表示对应套餐权益已生效。</description></item>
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
                Version = "2026-12-18",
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
        /// <h2>使用说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于查询联网 Agent 当前开通状态与生效版本，或在 <c>BASIC</c>（基础版）、<c>FLAGSHIP</c>（旗舰版）、<c>PROFESSIONAL</c>（专业版）之间升降配。</description></item>
        /// <item><description>使用阿里云 OpenAPI 鉴权，需具备 <c>qwenb2bchat:ManageAgentEntitlements</c> 权限，请求与响应均采用 JSON 格式。</description></item>
        /// </list>
        /// <h2>请求与状态要点</h2>
        /// <list type="bullet">
        /// <item><description>查询权益：<c>action</c> 传 <c>QUERY</c>（无需传 <c>edition</c> 和 <c>operationId</c>）。</description></item>
        /// <item><description>升级 / 降级：<c>action</c> 传 <c>UPGRADE</c> 或 <c>DOWNGRADE</c>，并同时传入目标 <c>edition</c> 及幂等号 <c>operationId</c>（1–64 位字母、数字、<c>.</c>、<c>_</c>、<c>-</c>）。</description></item>
        /// <item><description>当返回 <c>status</c> 为 <c>ACTIVE</c> 且 <c>effective</c> 为 <c>true</c> 时，表示对应套餐权益已生效。</description></item>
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
        /// <para>查询、升级或降级联网 Agent 的版本权益。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>使用说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于查询联网 Agent 当前开通状态与生效版本，或在 <c>BASIC</c>（基础版）、<c>FLAGSHIP</c>（旗舰版）、<c>PROFESSIONAL</c>（专业版）之间升降配。</description></item>
        /// <item><description>使用阿里云 OpenAPI 鉴权，需具备 <c>qwenb2bchat:ManageAgentEntitlements</c> 权限，请求与响应均采用 JSON 格式。</description></item>
        /// </list>
        /// <h2>请求与状态要点</h2>
        /// <list type="bullet">
        /// <item><description>查询权益：<c>action</c> 传 <c>QUERY</c>（无需传 <c>edition</c> 和 <c>operationId</c>）。</description></item>
        /// <item><description>升级 / 降级：<c>action</c> 传 <c>UPGRADE</c> 或 <c>DOWNGRADE</c>，并同时传入目标 <c>edition</c> 及幂等号 <c>operationId</c>（1–64 位字母、数字、<c>.</c>、<c>_</c>、<c>-</c>）。</description></item>
        /// <item><description>当返回 <c>status</c> 为 <c>ACTIVE</c> 且 <c>effective</c> 为 <c>true</c> 时，表示对应套餐权益已生效。</description></item>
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
        /// <para>为当前阿里云主账号申请首次开通联网 Agent 服务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>使用说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于为当前阿里云主账号申请首次开通联网 Agent 服务，开通后可使用基础版（<c>BASIC</c>）。</description></item>
        /// <item><description>仅需使用阿里云 OpenAPI 鉴权（<c>qwenb2bchat:OpenService</c>），支持阿里云主账号或 RAM 用户调用，无需额外业务凭据。</description></item>
        /// <item><description>发送空正文的 HTTPS POST 请求（或仅传空 JSON 对象 <c>{}</c>），无需传入业务参数；<b>调用即提交开通申请</b>。</description></item>
        /// <item><description>返回 <c>OPENING</c> 表示已受理，请调用 <c>ManageAgentEntitlements</c> 查询生效进度；返回 <c>ALREADY_OPENED</c> 表示已完成开通。</description></item>
        /// </list>
        /// <h2>常见业务错误</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>：请保持请求正文留空或 <c>{}</c>，勿传多余字段。</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>：请核对调用账号身份与 <c>qwenb2bchat:OpenService</c> RAM 权限。</description></item>
        /// <item><description><c>409 NANTIANMEN_ACCOUNT_ALREADY_BOUND</c> / <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c>：当前账号或订单存在归属冲突，请提供请求号联系支持。</description></item>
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
                Version = "2026-12-18",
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
        /// <para>为当前阿里云主账号申请首次开通联网 Agent 服务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>使用说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于为当前阿里云主账号申请首次开通联网 Agent 服务，开通后可使用基础版（<c>BASIC</c>）。</description></item>
        /// <item><description>仅需使用阿里云 OpenAPI 鉴权（<c>qwenb2bchat:OpenService</c>），支持阿里云主账号或 RAM 用户调用，无需额外业务凭据。</description></item>
        /// <item><description>发送空正文的 HTTPS POST 请求（或仅传空 JSON 对象 <c>{}</c>），无需传入业务参数；<b>调用即提交开通申请</b>。</description></item>
        /// <item><description>返回 <c>OPENING</c> 表示已受理，请调用 <c>ManageAgentEntitlements</c> 查询生效进度；返回 <c>ALREADY_OPENED</c> 表示已完成开通。</description></item>
        /// </list>
        /// <h2>常见业务错误</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>：请保持请求正文留空或 <c>{}</c>，勿传多余字段。</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>：请核对调用账号身份与 <c>qwenb2bchat:OpenService</c> RAM 权限。</description></item>
        /// <item><description><c>409 NANTIANMEN_ACCOUNT_ALREADY_BOUND</c> / <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c>：当前账号或订单存在归属冲突，请提供请求号联系支持。</description></item>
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
                Version = "2026-12-18",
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
        /// <para>为当前阿里云主账号申请首次开通联网 Agent 服务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>使用说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于为当前阿里云主账号申请首次开通联网 Agent 服务，开通后可使用基础版（<c>BASIC</c>）。</description></item>
        /// <item><description>仅需使用阿里云 OpenAPI 鉴权（<c>qwenb2bchat:OpenService</c>），支持阿里云主账号或 RAM 用户调用，无需额外业务凭据。</description></item>
        /// <item><description>发送空正文的 HTTPS POST 请求（或仅传空 JSON 对象 <c>{}</c>），无需传入业务参数；<b>调用即提交开通申请</b>。</description></item>
        /// <item><description>返回 <c>OPENING</c> 表示已受理，请调用 <c>ManageAgentEntitlements</c> 查询生效进度；返回 <c>ALREADY_OPENED</c> 表示已完成开通。</description></item>
        /// </list>
        /// <h2>常见业务错误</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>：请保持请求正文留空或 <c>{}</c>，勿传多余字段。</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>：请核对调用账号身份与 <c>qwenb2bchat:OpenService</c> RAM 权限。</description></item>
        /// <item><description><c>409 NANTIANMEN_ACCOUNT_ALREADY_BOUND</c> / <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c>：当前账号或订单存在归属冲突，请提供请求号联系支持。</description></item>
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
        /// <para>为当前阿里云主账号申请首次开通联网 Agent 服务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>使用说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于为当前阿里云主账号申请首次开通联网 Agent 服务，开通后可使用基础版（<c>BASIC</c>）。</description></item>
        /// <item><description>仅需使用阿里云 OpenAPI 鉴权（<c>qwenb2bchat:OpenService</c>），支持阿里云主账号或 RAM 用户调用，无需额外业务凭据。</description></item>
        /// <item><description>发送空正文的 HTTPS POST 请求（或仅传空 JSON 对象 <c>{}</c>），无需传入业务参数；<b>调用即提交开通申请</b>。</description></item>
        /// <item><description>返回 <c>OPENING</c> 表示已受理，请调用 <c>ManageAgentEntitlements</c> 查询生效进度；返回 <c>ALREADY_OPENED</c> 表示已完成开通。</description></item>
        /// </list>
        /// <h2>常见业务错误</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>：请保持请求正文留空或 <c>{}</c>，勿传多余字段。</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>：请核对调用账号身份与 <c>qwenb2bchat:OpenService</c> RAM 权限。</description></item>
        /// <item><description><c>409 NANTIANMEN_ACCOUNT_ALREADY_BOUND</c> / <c>NANTIANMEN_ORDER_OWNERSHIP_CONFLICT</c>：当前账号或订单存在归属冲突，请提供请求号联系支持。</description></item>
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
        /// <para>通过 WebSocket 上传语音并接收识别文字、Agent 回复及合成音频，支持图文辅助输入、识别上下文和会话历史。接口说明包含完整握手、控制帧、音频帧、返回事件与错误处理协议。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para><b>接入前必读</b></para>
        /// <ol>
        /// <item><description>本接口基于 <b>WebSocket</b> 协议（<c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c>），请在服务端使用支持自定义握手请求头的 WebSocket 客户端接入。OpenAPI 在线调试、普通 HTTP SDK 和浏览器原生 WebSocket 无法完成握手。</description></item>
        /// <item><description>首次使用前，请先调用 <c>OpenService</c> 开通服务，并通过 <c>ManageAgentEntitlements</c> 确认已开通支持实时语音的套餐（<c>FLAGSHIP</c> 或 <c>PROFESSIONAL</c> 且 <c>effective=true</c>）。</description></item>
        /// <item><description>每条 WebSocket 连接仅处理<b>一轮</b>语音交互；下一轮需重新建立连接并重新签名，复用 <c>communication.sessionId</c> 即可多轮续聊。</description></item>
        /// </ol>
        /// </remarks>
        /// <h2>1. 接口基本信息</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">项目</th>
        /// <th align="left">说明</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">连接地址</td>
        /// <td align="left"><c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">协议与方法</td>
        /// <td align="left"><c>GET /v1/api/voice</c>（HTTP Upgrade 至 WebSocket，握手成功返回 <c>101 Switching Protocols</c>）</td>
        /// </tr>
        /// <tr>
        /// <td align="left">API 名称 / 版本</td>
        /// <td align="left"><c>StreamVoice</c> / <c>2026-12-18</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">RAM Action</td>
        /// <td align="left"><c>qwenb2bchat:StreamVoice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">上行帧类型</td>
        /// <td align="left">UTF-8 JSON 文本控制帧（<c>run-task</c> / <c>finish-audio</c> / <c>cancel-task</c>）+ 二进制音频帧</td>
        /// </tr>
        /// <tr>
        /// <td align="left">下行帧类型</td>
        /// <td align="left">UTF-8 JSON 事件帧（<c>VoiceEvent</c>）+ 二进制 TTS 合成音频帧</td>
        /// </tr>
        /// <tr>
        /// <td align="left">能力边界</td>
        /// <td align="left">依次完成最终 ASR 识别、Agent 回答/卡片/过程消息、按句 TTS 合成；不支持 ASR 中间结果（partial）、全双工打断、单连接多轮或断线续传</td>
        /// </tr>
        /// </tbody></table>
        /// <hr>
        /// <h2>2. 握手请求头与鉴权</h2>
        /// <h2>握手阶段使用阿里云 OpenAPI <b>ACS3-HMAC-SHA256</b> 签名（无需业务网关签名），HTTP Body 为空字节串。
        /// | 请求头 | 类型 | 必填 | 说明 |
        /// | :--- | :--- | :---: | :--- |
        /// | <c>Authorization</c> | string | 是 | 阿里云 POP ACS3 签名（<c>ACS3-HMAC-SHA256 Credential=...,SignedHeaders=...,Signature=...</c>） |
        /// | <c>x-acs-action</c> | string | 是 | 固定填 <c>StreamVoice</c> |
        /// | <c>x-acs-version</c> | string | 是 | 固定填 <c>2026-12-18</c> |
        /// | <c>x-acs-date</c> | string | 是 | UTC ISO 8601 时间，精确到秒，如 <c>2026-12-18T08:00:00Z</c> |
        /// | <c>x-acs-signature-nonce</c> | string | 是 | 每次握手唯一随机串（UUID 或随机十六进制串） |
        /// | <c>x-acs-content-sha256</c> | string | 是 | 空正文 SHA-256 摘要：<c>e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855</c> |
        /// | <c>x-acs-security-token</c> | string | 否 | 使用 STS 临时凭据时必填，需参与签名 |</h2>
        /// <h2>3. 上行帧协议（客户端 → 服务端）</h2>
        /// <para>一轮交互的标准上行顺序为：<b>① 发送 <c>run-task</c> 文本帧 → ② 收到 <c>task-started</c> 后持续发送二进制音频帧 → ③ 发送 <c>finish-audio</c> 文本帧</b>（如需中途取消可发送 <c>cancel-task</c>）。</para>
        /// <h3>3.1 <c>run-task</c>：开启一轮任务</h3>
        /// <para>握手成功后 <b>10 秒内</b>发送，每条连接仅允许发送一次。</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">字段</th>
        /// <th align="left">类型</th>
        /// <th align="center">必填</th>
        /// <th align="center">默认值</th>
        /// <th align="left">说明</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>header.action</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">固定填 <c>&quot;run-task&quot;</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.appId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">已授权的业务应用 ID（1–128 字符）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.sessionId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">会话 ID（<c>[A-Za-z0-9._-]{1,128}</c>），多轮续聊时复用</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.requestId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">本轮业务请求 ID（<c>[A-Za-z0-9._-]{1,128}</c>，不可用 <c>gw-ingress-</c> 前缀）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.historyOwner</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">会话历史托管方：<c>CLIENT</c> 或 <c>GATEWAY</c>。<b>仅当设置为 <c>GATEWAY</c> 时，千问服务才会存储历史会话信息，否则不存储</b>；同一会话内不可切换</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.userId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">否</td>
        /// <td align="center">匿名</td>
        /// <td align="left">应用内用户 ID（最多 256 字符）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>params</c></td>
        /// <td align="left">object</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>{}</c></td>
        /// <td align="left">透传给 Agent 的业务参数（如已开通深度思考可传 <c>&quot;deepthink&quot;: &quot;true&quot;</c>）；语音交互请勿传 <c>directAgent</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>data.messages</c></td>
        /// <td align="left">array</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">本轮附加的图文 <c>user</c> 消息（仅限 1 条，支持 <c>text</c>、<c>image_url</c> 等内容块，支持 URL 或 Base64 Data URL）；历史消息不要放这里</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.taskGroup</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">固定填 <c>&quot;audio&quot;</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.task</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">固定填 <c>&quot;voice&quot;</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.asr.format</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">输入二进制音频格式：<c>pcm</c>、<c>wav</c> 或 <c>opus</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.asr.sampleRate</c></td>
        /// <td align="left">integer</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">输入音频采样率（Hz），如 <c>16000</c> 或 <c>8000</c>，须与实际音频一致</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.asr.languageHints</c></td>
        /// <td align="left">string[]</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">语言提示（最多 4 项），如 <c>[&quot;zh&quot;]</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.voice</c></td>
        /// <td align="left">string</td>
        /// <td align="center">否</td>
        /// <td align="center">服务默认音色</td>
        /// <td align="left">已开通的音色标识</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.format</c></td>
        /// <td align="left">string</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>&quot;mp3&quot;</c></td>
        /// <td align="left">输出合成音频格式：<c>mp3</c> 或 <c>pcm</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.sampleRate</c></td>
        /// <td align="left">integer</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>22050</c></td>
        /// <td align="left">输出采样率（Hz）：<c>8000</c>/<c>16000</c>/<c>22050</c>/<c>24000</c>/<c>44100</c>/<c>48000</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.volume</c></td>
        /// <td align="left">integer</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>50</c></td>
        /// <td align="left">音量（<c>0</c>–<c>100</c>）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.rate</c></td>
        /// <td align="left">number</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>1.0</c></td>
        /// <td align="left">语速倍率（<c>0.5</c>–<c>2.0</c>）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.input.context</c></td>
        /// <td align="left">array</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">ASR 识别上下文提示（人名、专业术语等），不作为 Agent 历史</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.input.history</c></td>
        /// <td align="left">array</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">仅 <c>historyOwner=CLIENT</c> 时可传，填入此前完整的 <c>user</c>/<c>assistant</c> 问答对（不含本轮）；<c>GATEWAY</c> 模式下请省略</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><b>最小请求示例（<c>run-task</c>）</b>：</td>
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
        /// <h3>3.2 上传音频帧与结束/取消控制帧</h3>
        /// <list type="bullet">
        /// <item><description><b>音频上传（WebSocket Binary 帧）</b>：收到服务端 <c>task-started</c> 后，按约 100ms（16kHz 16-bit 单声道 PCM 约 3,200 字节）分片连续发送原始音频字节流（单帧不超过 64 KiB，速率不超过 50 帧/秒）。</description></item>
        /// <item><description><b>结束音频输入（文本帧）</b>：音频发送完毕后发送（注意：发送后不要关闭连接，继续读取下行识别、回答与合成音频）：</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;finish-audio&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <list type="bullet">
        /// <item><description><b>主动取消本轮（文本帧）</b>：</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;cancel-task&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <hr>
        /// <h2>4. 下行响应协议（服务端 → 客户端）</h2>
        /// <h2>服务端推送 <b>UTF-8 JSON 事件帧</b> 与 <b>二进制 TTS 音频帧</b>。每次出现 <c>tts / sentence-synthesis</c> 事件后，紧跟的一帧 WebSocket <b>Binary 帧</b> 即为该句的音频字节（按 <c>tts.format</c> 与 <c>tts.sampleRate</c> 解码播放）。
        /// ### 4.1 事件字段说明
        /// | 字段 | 类型 | 出现时机 | 说明 |
        /// | :--- | :--- | :--- | :--- |
        /// | <c>header.event</c> | string | 总是 | 事件类型：<c>task-started</c>、<c>result-generated</c>、<c>heartbeat</c>、<c>task-finished</c>、<c>task-failed</c>、<c>task-canceled</c> |
        /// | <c>communication.requestId</c> | string | 已知合法请求号时 | 与本轮 <c>run-task</c> 中的 <c>requestId</c> 一致 |
        /// | <c>payload.stage</c> | string | <c>task-started</c> / <c>task-failed</c> / <c>task-canceled</c> | 当前/终止阶段：<c>request</c>、<c>asr</c>、<c>agent</c> 或 <c>tts</c> |
        /// | <c>payload.status</c> | string | <c>task-canceled</c> | 固定为 <c>&quot;CANCELED&quot;</c> |
        /// | <c>payload.retryable</c> | boolean | <c>task-failed</c> | 是否可新建连接重试（为 <c>true</c> 时也需重连并重新签名，不支持原任务续传） |
        /// | <c>payload.output.stage</c> | string | <c>result-generated</c> | 输出所属阶段：<c>asr</c>、<c>agent</c> 或 <c>tts</c> |
        /// | <c>payload.output.type</c> | string | <c>agent</c> / <c>tts</c> | <c>agent</c>：<c>response</c>（完整响应，推荐）或 <c>progress</c>（过程状态栏）；<c>tts</c>：<c>sentence-begin</c>、<c>sentence-synthesis</c>、<c>sentence-end</c> |
        /// | <c>payload.output.text</c> | string | <c>asr</c> 终稿 / <c>agent</c> 兼容终稿 | 最终语音识别文本或完整回答文本 |
        /// | <c>payload.output.delta</c> | string | <c>agent</c> 兼容增量 | 回答文字增量片段（如已消费 <c>type=response</c>，勿重复拼接） |
        /// | <c>payload.output.response</c> | object | <c>agent</c> (<c>type=response</c>) | 与 <c>Chat</c> 接口结构一致的业务响应对象（含 <c>data.messages</c> 等） |
        /// | <c>payload.output.sentence</c> | object | <c>tts</c> | 句子信息：<c>index</c>（句子序号），<c>sentence-begin</c> 时含该句 <c>text</c> |
        /// | <c>error</c> | object | <c>task-failed</c> | 错误详情，含 <c>code</c>、<c>message</c>、<c>requestId</c> |
        /// ### 4.2 典型下行事件示例
        /// <c>json // 1. 任务已受理（收到后开始上传二进制音频） {&quot;header&quot;:{&quot;event&quot;:&quot;task-started&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;}} // 2. ASR 最终识别结果 {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;text&quot;:&quot;杭州今天天气怎么样？&quot;,&quot;final&quot;:true}}} // 3. Agent 回答响应（推荐消费 type=response） {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;agent&quot;,&quot;type&quot;:&quot;response&quot;,&quot;event&quot;:&quot;message&quot;,&quot;response&quot;:{&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;,&quot;sessionId&quot;:&quot;session-001&quot;,&quot;appId&quot;:&quot;your-app&quot;,&quot;responseId&quot;:1},&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;杭州今天多云，气温 18°C。&quot;}]}}}}} // 4. TTS 句首 → 合成头（紧跟一帧 Binary 音频）→ 句末 {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-begin&quot;,&quot;sentence&quot;:{&quot;index&quot;:0,&quot;text&quot;:&quot;杭州今天多云，气温 18°C。&quot;}}}} {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-synthesis&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // [紧跟一帧 WebSocket Binary 音频数据] {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-end&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // 5. 整轮完成（随后服务端关闭连接） {&quot;header&quot;:{&quot;event&quot;:&quot;task-finished&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{}} // 6. 整轮失败 {&quot;header&quot;:{&quot;event&quot;:&quot;task-failed&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;retryable&quot;:false},&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST_ERROR&quot;,&quot;message&quot;:&quot;未识别到有效语音&quot;,&quot;requestId&quot;:&quot;voice-001&quot;}} </c></h2>
        /// <h2>5. 错误码与连接约束</h2>
        /// <h3>5.1 常见错误码（<c>task-failed</c>）</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left"><c>error.code</c></th>
        /// <th align="left">常见原因</th>
        /// <th align="left">处理建议</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>AUTHENTICATION_ERROR</c></td>
        /// <td align="left">身份校验失败</td>
        /// <td align="left">核对阿里云 AK/SK 或 STS 凭据及签名后重连</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>INVALID_REQUEST_ERROR</c></td>
        /// <td align="left">参数/帧顺序错误、音频超限或超时、未识别到有效语音、内容审核拒绝</td>
        /// <td align="left">按 <c>payload.stage</c> 与 <c>error.message</c> 检查入参和音频数据</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>PERMISSION_ERROR</c></td>
        /// <td align="left">未开通服务、未升级支持语音的套餐或无应用权限</td>
        /// <td align="left">检查 <c>OpenService</c> 及 <c>ManageAgentEntitlements</c> 权益状态</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>QUOTA_EXCEED_ERROR</c></td>
        /// <td align="left">并发、速率或配额超限</td>
        /// <td align="left">降低并发速率并检查配额</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>SERVER_ERROR</c></td>
        /// <td align="left">ASR/Agent/TTS 处理异常</td>
        /// <td align="left">记录 <c>requestId</c> 与 <c>payload.stage</c>，按 <c>retryable</c> 决定是否重连重试</td>
        /// </tr>
        /// </tbody></table>
        /// <remarks>
        /// <para>握手阶段若未返回 <c>101</c>（如 <c>401</c>/<c>403</c>/<c>429</c>/<c>5xx</c>），请检查 HTTP 响应中的错误码与 <c>x-acs-request-id</c>。</para>
        /// </remarks>
        /// <h3>5.2 超时与限额默认值</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">约束项</th>
        /// <th align="left">默认规则</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">握手后等待 <c>run-task</c> / <c>task-started</c> 后等待首帧音频 / 音频帧间隔 / 末帧至 <c>finish-audio</c></td>
        /// <td align="left">各 10 秒</td>
        /// </tr>
        /// <tr>
        /// <td align="left">单帧上行音频大小 / 速率</td>
        /// <td align="left">最大 64 KiB / 最高 50 帧/秒</td>
        /// </tr>
        /// <tr>
        /// <td align="left">单轮累计上行音频大小</td>
        /// <td align="left">默认最大 2.4 MB（且受约 75 秒估算字节上限限制）</td>
        /// </tr>
        /// <tr>
        /// <td align="left">单连接最长存活时间</td>
        /// <td align="left">默认 300 秒</td>
        /// </tr>
        /// <tr>
        /// <td align="left">空闲心跳</td>
        /// <td align="left">约每 10 秒下发 <c>heartbeat</c> 文本帧（无需回复）；原生 WebSocket Ping 约每 20 秒（由客户端库自动回复 Pong）</td>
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
                Version = "2026-12-18",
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
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para><b>接入前必读</b></para>
        /// <ol>
        /// <item><description>本接口基于 <b>WebSocket</b> 协议（<c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c>），请在服务端使用支持自定义握手请求头的 WebSocket 客户端接入。OpenAPI 在线调试、普通 HTTP SDK 和浏览器原生 WebSocket 无法完成握手。</description></item>
        /// <item><description>首次使用前，请先调用 <c>OpenService</c> 开通服务，并通过 <c>ManageAgentEntitlements</c> 确认已开通支持实时语音的套餐（<c>FLAGSHIP</c> 或 <c>PROFESSIONAL</c> 且 <c>effective=true</c>）。</description></item>
        /// <item><description>每条 WebSocket 连接仅处理<b>一轮</b>语音交互；下一轮需重新建立连接并重新签名，复用 <c>communication.sessionId</c> 即可多轮续聊。</description></item>
        /// </ol>
        /// </remarks>
        /// <h2>1. 接口基本信息</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">项目</th>
        /// <th align="left">说明</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">连接地址</td>
        /// <td align="left"><c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">协议与方法</td>
        /// <td align="left"><c>GET /v1/api/voice</c>（HTTP Upgrade 至 WebSocket，握手成功返回 <c>101 Switching Protocols</c>）</td>
        /// </tr>
        /// <tr>
        /// <td align="left">API 名称 / 版本</td>
        /// <td align="left"><c>StreamVoice</c> / <c>2026-12-18</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">RAM Action</td>
        /// <td align="left"><c>qwenb2bchat:StreamVoice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">上行帧类型</td>
        /// <td align="left">UTF-8 JSON 文本控制帧（<c>run-task</c> / <c>finish-audio</c> / <c>cancel-task</c>）+ 二进制音频帧</td>
        /// </tr>
        /// <tr>
        /// <td align="left">下行帧类型</td>
        /// <td align="left">UTF-8 JSON 事件帧（<c>VoiceEvent</c>）+ 二进制 TTS 合成音频帧</td>
        /// </tr>
        /// <tr>
        /// <td align="left">能力边界</td>
        /// <td align="left">依次完成最终 ASR 识别、Agent 回答/卡片/过程消息、按句 TTS 合成；不支持 ASR 中间结果（partial）、全双工打断、单连接多轮或断线续传</td>
        /// </tr>
        /// </tbody></table>
        /// <hr>
        /// <h2>2. 握手请求头与鉴权</h2>
        /// <h2>握手阶段使用阿里云 OpenAPI <b>ACS3-HMAC-SHA256</b> 签名（无需业务网关签名），HTTP Body 为空字节串。
        /// | 请求头 | 类型 | 必填 | 说明 |
        /// | :--- | :--- | :---: | :--- |
        /// | <c>Authorization</c> | string | 是 | 阿里云 POP ACS3 签名（<c>ACS3-HMAC-SHA256 Credential=...,SignedHeaders=...,Signature=...</c>） |
        /// | <c>x-acs-action</c> | string | 是 | 固定填 <c>StreamVoice</c> |
        /// | <c>x-acs-version</c> | string | 是 | 固定填 <c>2026-12-18</c> |
        /// | <c>x-acs-date</c> | string | 是 | UTC ISO 8601 时间，精确到秒，如 <c>2026-12-18T08:00:00Z</c> |
        /// | <c>x-acs-signature-nonce</c> | string | 是 | 每次握手唯一随机串（UUID 或随机十六进制串） |
        /// | <c>x-acs-content-sha256</c> | string | 是 | 空正文 SHA-256 摘要：<c>e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855</c> |
        /// | <c>x-acs-security-token</c> | string | 否 | 使用 STS 临时凭据时必填，需参与签名 |</h2>
        /// <h2>3. 上行帧协议（客户端 → 服务端）</h2>
        /// <para>一轮交互的标准上行顺序为：<b>① 发送 <c>run-task</c> 文本帧 → ② 收到 <c>task-started</c> 后持续发送二进制音频帧 → ③ 发送 <c>finish-audio</c> 文本帧</b>（如需中途取消可发送 <c>cancel-task</c>）。</para>
        /// <h3>3.1 <c>run-task</c>：开启一轮任务</h3>
        /// <para>握手成功后 <b>10 秒内</b>发送，每条连接仅允许发送一次。</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">字段</th>
        /// <th align="left">类型</th>
        /// <th align="center">必填</th>
        /// <th align="center">默认值</th>
        /// <th align="left">说明</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>header.action</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">固定填 <c>&quot;run-task&quot;</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.appId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">已授权的业务应用 ID（1–128 字符）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.sessionId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">会话 ID（<c>[A-Za-z0-9._-]{1,128}</c>），多轮续聊时复用</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.requestId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">本轮业务请求 ID（<c>[A-Za-z0-9._-]{1,128}</c>，不可用 <c>gw-ingress-</c> 前缀）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.historyOwner</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">会话历史托管方：<c>CLIENT</c> 或 <c>GATEWAY</c>。<b>仅当设置为 <c>GATEWAY</c> 时，千问服务才会存储历史会话信息，否则不存储</b>；同一会话内不可切换</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.userId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">否</td>
        /// <td align="center">匿名</td>
        /// <td align="left">应用内用户 ID（最多 256 字符）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>params</c></td>
        /// <td align="left">object</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>{}</c></td>
        /// <td align="left">透传给 Agent 的业务参数（如已开通深度思考可传 <c>&quot;deepthink&quot;: &quot;true&quot;</c>）；语音交互请勿传 <c>directAgent</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>data.messages</c></td>
        /// <td align="left">array</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">本轮附加的图文 <c>user</c> 消息（仅限 1 条，支持 <c>text</c>、<c>image_url</c> 等内容块，支持 URL 或 Base64 Data URL）；历史消息不要放这里</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.taskGroup</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">固定填 <c>&quot;audio&quot;</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.task</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">固定填 <c>&quot;voice&quot;</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.asr.format</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">输入二进制音频格式：<c>pcm</c>、<c>wav</c> 或 <c>opus</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.asr.sampleRate</c></td>
        /// <td align="left">integer</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">输入音频采样率（Hz），如 <c>16000</c> 或 <c>8000</c>，须与实际音频一致</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.asr.languageHints</c></td>
        /// <td align="left">string[]</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">语言提示（最多 4 项），如 <c>[&quot;zh&quot;]</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.voice</c></td>
        /// <td align="left">string</td>
        /// <td align="center">否</td>
        /// <td align="center">服务默认音色</td>
        /// <td align="left">已开通的音色标识</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.format</c></td>
        /// <td align="left">string</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>&quot;mp3&quot;</c></td>
        /// <td align="left">输出合成音频格式：<c>mp3</c> 或 <c>pcm</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.sampleRate</c></td>
        /// <td align="left">integer</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>22050</c></td>
        /// <td align="left">输出采样率（Hz）：<c>8000</c>/<c>16000</c>/<c>22050</c>/<c>24000</c>/<c>44100</c>/<c>48000</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.volume</c></td>
        /// <td align="left">integer</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>50</c></td>
        /// <td align="left">音量（<c>0</c>–<c>100</c>）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.rate</c></td>
        /// <td align="left">number</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>1.0</c></td>
        /// <td align="left">语速倍率（<c>0.5</c>–<c>2.0</c>）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.input.context</c></td>
        /// <td align="left">array</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">ASR 识别上下文提示（人名、专业术语等），不作为 Agent 历史</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.input.history</c></td>
        /// <td align="left">array</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">仅 <c>historyOwner=CLIENT</c> 时可传，填入此前完整的 <c>user</c>/<c>assistant</c> 问答对（不含本轮）；<c>GATEWAY</c> 模式下请省略</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><b>最小请求示例（<c>run-task</c>）</b>：</td>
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
        /// <h3>3.2 上传音频帧与结束/取消控制帧</h3>
        /// <list type="bullet">
        /// <item><description><b>音频上传（WebSocket Binary 帧）</b>：收到服务端 <c>task-started</c> 后，按约 100ms（16kHz 16-bit 单声道 PCM 约 3,200 字节）分片连续发送原始音频字节流（单帧不超过 64 KiB，速率不超过 50 帧/秒）。</description></item>
        /// <item><description><b>结束音频输入（文本帧）</b>：音频发送完毕后发送（注意：发送后不要关闭连接，继续读取下行识别、回答与合成音频）：</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;finish-audio&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <list type="bullet">
        /// <item><description><b>主动取消本轮（文本帧）</b>：</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;cancel-task&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <hr>
        /// <h2>4. 下行响应协议（服务端 → 客户端）</h2>
        /// <h2>服务端推送 <b>UTF-8 JSON 事件帧</b> 与 <b>二进制 TTS 音频帧</b>。每次出现 <c>tts / sentence-synthesis</c> 事件后，紧跟的一帧 WebSocket <b>Binary 帧</b> 即为该句的音频字节（按 <c>tts.format</c> 与 <c>tts.sampleRate</c> 解码播放）。
        /// ### 4.1 事件字段说明
        /// | 字段 | 类型 | 出现时机 | 说明 |
        /// | :--- | :--- | :--- | :--- |
        /// | <c>header.event</c> | string | 总是 | 事件类型：<c>task-started</c>、<c>result-generated</c>、<c>heartbeat</c>、<c>task-finished</c>、<c>task-failed</c>、<c>task-canceled</c> |
        /// | <c>communication.requestId</c> | string | 已知合法请求号时 | 与本轮 <c>run-task</c> 中的 <c>requestId</c> 一致 |
        /// | <c>payload.stage</c> | string | <c>task-started</c> / <c>task-failed</c> / <c>task-canceled</c> | 当前/终止阶段：<c>request</c>、<c>asr</c>、<c>agent</c> 或 <c>tts</c> |
        /// | <c>payload.status</c> | string | <c>task-canceled</c> | 固定为 <c>&quot;CANCELED&quot;</c> |
        /// | <c>payload.retryable</c> | boolean | <c>task-failed</c> | 是否可新建连接重试（为 <c>true</c> 时也需重连并重新签名，不支持原任务续传） |
        /// | <c>payload.output.stage</c> | string | <c>result-generated</c> | 输出所属阶段：<c>asr</c>、<c>agent</c> 或 <c>tts</c> |
        /// | <c>payload.output.type</c> | string | <c>agent</c> / <c>tts</c> | <c>agent</c>：<c>response</c>（完整响应，推荐）或 <c>progress</c>（过程状态栏）；<c>tts</c>：<c>sentence-begin</c>、<c>sentence-synthesis</c>、<c>sentence-end</c> |
        /// | <c>payload.output.text</c> | string | <c>asr</c> 终稿 / <c>agent</c> 兼容终稿 | 最终语音识别文本或完整回答文本 |
        /// | <c>payload.output.delta</c> | string | <c>agent</c> 兼容增量 | 回答文字增量片段（如已消费 <c>type=response</c>，勿重复拼接） |
        /// | <c>payload.output.response</c> | object | <c>agent</c> (<c>type=response</c>) | 与 <c>Chat</c> 接口结构一致的业务响应对象（含 <c>data.messages</c> 等） |
        /// | <c>payload.output.sentence</c> | object | <c>tts</c> | 句子信息：<c>index</c>（句子序号），<c>sentence-begin</c> 时含该句 <c>text</c> |
        /// | <c>error</c> | object | <c>task-failed</c> | 错误详情，含 <c>code</c>、<c>message</c>、<c>requestId</c> |
        /// ### 4.2 典型下行事件示例
        /// <c>json // 1. 任务已受理（收到后开始上传二进制音频） {&quot;header&quot;:{&quot;event&quot;:&quot;task-started&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;}} // 2. ASR 最终识别结果 {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;text&quot;:&quot;杭州今天天气怎么样？&quot;,&quot;final&quot;:true}}} // 3. Agent 回答响应（推荐消费 type=response） {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;agent&quot;,&quot;type&quot;:&quot;response&quot;,&quot;event&quot;:&quot;message&quot;,&quot;response&quot;:{&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;,&quot;sessionId&quot;:&quot;session-001&quot;,&quot;appId&quot;:&quot;your-app&quot;,&quot;responseId&quot;:1},&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;杭州今天多云，气温 18°C。&quot;}]}}}}} // 4. TTS 句首 → 合成头（紧跟一帧 Binary 音频）→ 句末 {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-begin&quot;,&quot;sentence&quot;:{&quot;index&quot;:0,&quot;text&quot;:&quot;杭州今天多云，气温 18°C。&quot;}}}} {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-synthesis&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // [紧跟一帧 WebSocket Binary 音频数据] {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-end&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // 5. 整轮完成（随后服务端关闭连接） {&quot;header&quot;:{&quot;event&quot;:&quot;task-finished&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{}} // 6. 整轮失败 {&quot;header&quot;:{&quot;event&quot;:&quot;task-failed&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;retryable&quot;:false},&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST_ERROR&quot;,&quot;message&quot;:&quot;未识别到有效语音&quot;,&quot;requestId&quot;:&quot;voice-001&quot;}} </c></h2>
        /// <h2>5. 错误码与连接约束</h2>
        /// <h3>5.1 常见错误码（<c>task-failed</c>）</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left"><c>error.code</c></th>
        /// <th align="left">常见原因</th>
        /// <th align="left">处理建议</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>AUTHENTICATION_ERROR</c></td>
        /// <td align="left">身份校验失败</td>
        /// <td align="left">核对阿里云 AK/SK 或 STS 凭据及签名后重连</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>INVALID_REQUEST_ERROR</c></td>
        /// <td align="left">参数/帧顺序错误、音频超限或超时、未识别到有效语音、内容审核拒绝</td>
        /// <td align="left">按 <c>payload.stage</c> 与 <c>error.message</c> 检查入参和音频数据</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>PERMISSION_ERROR</c></td>
        /// <td align="left">未开通服务、未升级支持语音的套餐或无应用权限</td>
        /// <td align="left">检查 <c>OpenService</c> 及 <c>ManageAgentEntitlements</c> 权益状态</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>QUOTA_EXCEED_ERROR</c></td>
        /// <td align="left">并发、速率或配额超限</td>
        /// <td align="left">降低并发速率并检查配额</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>SERVER_ERROR</c></td>
        /// <td align="left">ASR/Agent/TTS 处理异常</td>
        /// <td align="left">记录 <c>requestId</c> 与 <c>payload.stage</c>，按 <c>retryable</c> 决定是否重连重试</td>
        /// </tr>
        /// </tbody></table>
        /// <remarks>
        /// <para>握手阶段若未返回 <c>101</c>（如 <c>401</c>/<c>403</c>/<c>429</c>/<c>5xx</c>），请检查 HTTP 响应中的错误码与 <c>x-acs-request-id</c>。</para>
        /// </remarks>
        /// <h3>5.2 超时与限额默认值</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">约束项</th>
        /// <th align="left">默认规则</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">握手后等待 <c>run-task</c> / <c>task-started</c> 后等待首帧音频 / 音频帧间隔 / 末帧至 <c>finish-audio</c></td>
        /// <td align="left">各 10 秒</td>
        /// </tr>
        /// <tr>
        /// <td align="left">单帧上行音频大小 / 速率</td>
        /// <td align="left">最大 64 KiB / 最高 50 帧/秒</td>
        /// </tr>
        /// <tr>
        /// <td align="left">单轮累计上行音频大小</td>
        /// <td align="left">默认最大 2.4 MB（且受约 75 秒估算字节上限限制）</td>
        /// </tr>
        /// <tr>
        /// <td align="left">单连接最长存活时间</td>
        /// <td align="left">默认 300 秒</td>
        /// </tr>
        /// <tr>
        /// <td align="left">空闲心跳</td>
        /// <td align="left">约每 10 秒下发 <c>heartbeat</c> 文本帧（无需回复）；原生 WebSocket Ping 约每 20 秒（由客户端库自动回复 Pong）</td>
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
                Version = "2026-12-18",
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
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para><b>接入前必读</b></para>
        /// <ol>
        /// <item><description>本接口基于 <b>WebSocket</b> 协议（<c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c>），请在服务端使用支持自定义握手请求头的 WebSocket 客户端接入。OpenAPI 在线调试、普通 HTTP SDK 和浏览器原生 WebSocket 无法完成握手。</description></item>
        /// <item><description>首次使用前，请先调用 <c>OpenService</c> 开通服务，并通过 <c>ManageAgentEntitlements</c> 确认已开通支持实时语音的套餐（<c>FLAGSHIP</c> 或 <c>PROFESSIONAL</c> 且 <c>effective=true</c>）。</description></item>
        /// <item><description>每条 WebSocket 连接仅处理<b>一轮</b>语音交互；下一轮需重新建立连接并重新签名，复用 <c>communication.sessionId</c> 即可多轮续聊。</description></item>
        /// </ol>
        /// </remarks>
        /// <h2>1. 接口基本信息</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">项目</th>
        /// <th align="left">说明</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">连接地址</td>
        /// <td align="left"><c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">协议与方法</td>
        /// <td align="left"><c>GET /v1/api/voice</c>（HTTP Upgrade 至 WebSocket，握手成功返回 <c>101 Switching Protocols</c>）</td>
        /// </tr>
        /// <tr>
        /// <td align="left">API 名称 / 版本</td>
        /// <td align="left"><c>StreamVoice</c> / <c>2026-12-18</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">RAM Action</td>
        /// <td align="left"><c>qwenb2bchat:StreamVoice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">上行帧类型</td>
        /// <td align="left">UTF-8 JSON 文本控制帧（<c>run-task</c> / <c>finish-audio</c> / <c>cancel-task</c>）+ 二进制音频帧</td>
        /// </tr>
        /// <tr>
        /// <td align="left">下行帧类型</td>
        /// <td align="left">UTF-8 JSON 事件帧（<c>VoiceEvent</c>）+ 二进制 TTS 合成音频帧</td>
        /// </tr>
        /// <tr>
        /// <td align="left">能力边界</td>
        /// <td align="left">依次完成最终 ASR 识别、Agent 回答/卡片/过程消息、按句 TTS 合成；不支持 ASR 中间结果（partial）、全双工打断、单连接多轮或断线续传</td>
        /// </tr>
        /// </tbody></table>
        /// <hr>
        /// <h2>2. 握手请求头与鉴权</h2>
        /// <h2>握手阶段使用阿里云 OpenAPI <b>ACS3-HMAC-SHA256</b> 签名（无需业务网关签名），HTTP Body 为空字节串。
        /// | 请求头 | 类型 | 必填 | 说明 |
        /// | :--- | :--- | :---: | :--- |
        /// | <c>Authorization</c> | string | 是 | 阿里云 POP ACS3 签名（<c>ACS3-HMAC-SHA256 Credential=...,SignedHeaders=...,Signature=...</c>） |
        /// | <c>x-acs-action</c> | string | 是 | 固定填 <c>StreamVoice</c> |
        /// | <c>x-acs-version</c> | string | 是 | 固定填 <c>2026-12-18</c> |
        /// | <c>x-acs-date</c> | string | 是 | UTC ISO 8601 时间，精确到秒，如 <c>2026-12-18T08:00:00Z</c> |
        /// | <c>x-acs-signature-nonce</c> | string | 是 | 每次握手唯一随机串（UUID 或随机十六进制串） |
        /// | <c>x-acs-content-sha256</c> | string | 是 | 空正文 SHA-256 摘要：<c>e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855</c> |
        /// | <c>x-acs-security-token</c> | string | 否 | 使用 STS 临时凭据时必填，需参与签名 |</h2>
        /// <h2>3. 上行帧协议（客户端 → 服务端）</h2>
        /// <para>一轮交互的标准上行顺序为：<b>① 发送 <c>run-task</c> 文本帧 → ② 收到 <c>task-started</c> 后持续发送二进制音频帧 → ③ 发送 <c>finish-audio</c> 文本帧</b>（如需中途取消可发送 <c>cancel-task</c>）。</para>
        /// <h3>3.1 <c>run-task</c>：开启一轮任务</h3>
        /// <para>握手成功后 <b>10 秒内</b>发送，每条连接仅允许发送一次。</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">字段</th>
        /// <th align="left">类型</th>
        /// <th align="center">必填</th>
        /// <th align="center">默认值</th>
        /// <th align="left">说明</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>header.action</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">固定填 <c>&quot;run-task&quot;</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.appId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">已授权的业务应用 ID（1–128 字符）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.sessionId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">会话 ID（<c>[A-Za-z0-9._-]{1,128}</c>），多轮续聊时复用</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.requestId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">本轮业务请求 ID（<c>[A-Za-z0-9._-]{1,128}</c>，不可用 <c>gw-ingress-</c> 前缀）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.historyOwner</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">会话历史托管方：<c>CLIENT</c> 或 <c>GATEWAY</c>。<b>仅当设置为 <c>GATEWAY</c> 时，千问服务才会存储历史会话信息，否则不存储</b>；同一会话内不可切换</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.userId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">否</td>
        /// <td align="center">匿名</td>
        /// <td align="left">应用内用户 ID（最多 256 字符）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>params</c></td>
        /// <td align="left">object</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>{}</c></td>
        /// <td align="left">透传给 Agent 的业务参数（如已开通深度思考可传 <c>&quot;deepthink&quot;: &quot;true&quot;</c>）；语音交互请勿传 <c>directAgent</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>data.messages</c></td>
        /// <td align="left">array</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">本轮附加的图文 <c>user</c> 消息（仅限 1 条，支持 <c>text</c>、<c>image_url</c> 等内容块，支持 URL 或 Base64 Data URL）；历史消息不要放这里</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.taskGroup</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">固定填 <c>&quot;audio&quot;</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.task</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">固定填 <c>&quot;voice&quot;</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.asr.format</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">输入二进制音频格式：<c>pcm</c>、<c>wav</c> 或 <c>opus</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.asr.sampleRate</c></td>
        /// <td align="left">integer</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">输入音频采样率（Hz），如 <c>16000</c> 或 <c>8000</c>，须与实际音频一致</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.asr.languageHints</c></td>
        /// <td align="left">string[]</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">语言提示（最多 4 项），如 <c>[&quot;zh&quot;]</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.voice</c></td>
        /// <td align="left">string</td>
        /// <td align="center">否</td>
        /// <td align="center">服务默认音色</td>
        /// <td align="left">已开通的音色标识</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.format</c></td>
        /// <td align="left">string</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>&quot;mp3&quot;</c></td>
        /// <td align="left">输出合成音频格式：<c>mp3</c> 或 <c>pcm</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.sampleRate</c></td>
        /// <td align="left">integer</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>22050</c></td>
        /// <td align="left">输出采样率（Hz）：<c>8000</c>/<c>16000</c>/<c>22050</c>/<c>24000</c>/<c>44100</c>/<c>48000</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.volume</c></td>
        /// <td align="left">integer</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>50</c></td>
        /// <td align="left">音量（<c>0</c>–<c>100</c>）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.rate</c></td>
        /// <td align="left">number</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>1.0</c></td>
        /// <td align="left">语速倍率（<c>0.5</c>–<c>2.0</c>）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.input.context</c></td>
        /// <td align="left">array</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">ASR 识别上下文提示（人名、专业术语等），不作为 Agent 历史</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.input.history</c></td>
        /// <td align="left">array</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">仅 <c>historyOwner=CLIENT</c> 时可传，填入此前完整的 <c>user</c>/<c>assistant</c> 问答对（不含本轮）；<c>GATEWAY</c> 模式下请省略</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><b>最小请求示例（<c>run-task</c>）</b>：</td>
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
        /// <h3>3.2 上传音频帧与结束/取消控制帧</h3>
        /// <list type="bullet">
        /// <item><description><b>音频上传（WebSocket Binary 帧）</b>：收到服务端 <c>task-started</c> 后，按约 100ms（16kHz 16-bit 单声道 PCM 约 3,200 字节）分片连续发送原始音频字节流（单帧不超过 64 KiB，速率不超过 50 帧/秒）。</description></item>
        /// <item><description><b>结束音频输入（文本帧）</b>：音频发送完毕后发送（注意：发送后不要关闭连接，继续读取下行识别、回答与合成音频）：</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;finish-audio&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <list type="bullet">
        /// <item><description><b>主动取消本轮（文本帧）</b>：</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;cancel-task&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <hr>
        /// <h2>4. 下行响应协议（服务端 → 客户端）</h2>
        /// <h2>服务端推送 <b>UTF-8 JSON 事件帧</b> 与 <b>二进制 TTS 音频帧</b>。每次出现 <c>tts / sentence-synthesis</c> 事件后，紧跟的一帧 WebSocket <b>Binary 帧</b> 即为该句的音频字节（按 <c>tts.format</c> 与 <c>tts.sampleRate</c> 解码播放）。
        /// ### 4.1 事件字段说明
        /// | 字段 | 类型 | 出现时机 | 说明 |
        /// | :--- | :--- | :--- | :--- |
        /// | <c>header.event</c> | string | 总是 | 事件类型：<c>task-started</c>、<c>result-generated</c>、<c>heartbeat</c>、<c>task-finished</c>、<c>task-failed</c>、<c>task-canceled</c> |
        /// | <c>communication.requestId</c> | string | 已知合法请求号时 | 与本轮 <c>run-task</c> 中的 <c>requestId</c> 一致 |
        /// | <c>payload.stage</c> | string | <c>task-started</c> / <c>task-failed</c> / <c>task-canceled</c> | 当前/终止阶段：<c>request</c>、<c>asr</c>、<c>agent</c> 或 <c>tts</c> |
        /// | <c>payload.status</c> | string | <c>task-canceled</c> | 固定为 <c>&quot;CANCELED&quot;</c> |
        /// | <c>payload.retryable</c> | boolean | <c>task-failed</c> | 是否可新建连接重试（为 <c>true</c> 时也需重连并重新签名，不支持原任务续传） |
        /// | <c>payload.output.stage</c> | string | <c>result-generated</c> | 输出所属阶段：<c>asr</c>、<c>agent</c> 或 <c>tts</c> |
        /// | <c>payload.output.type</c> | string | <c>agent</c> / <c>tts</c> | <c>agent</c>：<c>response</c>（完整响应，推荐）或 <c>progress</c>（过程状态栏）；<c>tts</c>：<c>sentence-begin</c>、<c>sentence-synthesis</c>、<c>sentence-end</c> |
        /// | <c>payload.output.text</c> | string | <c>asr</c> 终稿 / <c>agent</c> 兼容终稿 | 最终语音识别文本或完整回答文本 |
        /// | <c>payload.output.delta</c> | string | <c>agent</c> 兼容增量 | 回答文字增量片段（如已消费 <c>type=response</c>，勿重复拼接） |
        /// | <c>payload.output.response</c> | object | <c>agent</c> (<c>type=response</c>) | 与 <c>Chat</c> 接口结构一致的业务响应对象（含 <c>data.messages</c> 等） |
        /// | <c>payload.output.sentence</c> | object | <c>tts</c> | 句子信息：<c>index</c>（句子序号），<c>sentence-begin</c> 时含该句 <c>text</c> |
        /// | <c>error</c> | object | <c>task-failed</c> | 错误详情，含 <c>code</c>、<c>message</c>、<c>requestId</c> |
        /// ### 4.2 典型下行事件示例
        /// <c>json // 1. 任务已受理（收到后开始上传二进制音频） {&quot;header&quot;:{&quot;event&quot;:&quot;task-started&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;}} // 2. ASR 最终识别结果 {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;text&quot;:&quot;杭州今天天气怎么样？&quot;,&quot;final&quot;:true}}} // 3. Agent 回答响应（推荐消费 type=response） {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;agent&quot;,&quot;type&quot;:&quot;response&quot;,&quot;event&quot;:&quot;message&quot;,&quot;response&quot;:{&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;,&quot;sessionId&quot;:&quot;session-001&quot;,&quot;appId&quot;:&quot;your-app&quot;,&quot;responseId&quot;:1},&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;杭州今天多云，气温 18°C。&quot;}]}}}}} // 4. TTS 句首 → 合成头（紧跟一帧 Binary 音频）→ 句末 {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-begin&quot;,&quot;sentence&quot;:{&quot;index&quot;:0,&quot;text&quot;:&quot;杭州今天多云，气温 18°C。&quot;}}}} {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-synthesis&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // [紧跟一帧 WebSocket Binary 音频数据] {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-end&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // 5. 整轮完成（随后服务端关闭连接） {&quot;header&quot;:{&quot;event&quot;:&quot;task-finished&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{}} // 6. 整轮失败 {&quot;header&quot;:{&quot;event&quot;:&quot;task-failed&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;retryable&quot;:false},&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST_ERROR&quot;,&quot;message&quot;:&quot;未识别到有效语音&quot;,&quot;requestId&quot;:&quot;voice-001&quot;}} </c></h2>
        /// <h2>5. 错误码与连接约束</h2>
        /// <h3>5.1 常见错误码（<c>task-failed</c>）</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left"><c>error.code</c></th>
        /// <th align="left">常见原因</th>
        /// <th align="left">处理建议</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>AUTHENTICATION_ERROR</c></td>
        /// <td align="left">身份校验失败</td>
        /// <td align="left">核对阿里云 AK/SK 或 STS 凭据及签名后重连</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>INVALID_REQUEST_ERROR</c></td>
        /// <td align="left">参数/帧顺序错误、音频超限或超时、未识别到有效语音、内容审核拒绝</td>
        /// <td align="left">按 <c>payload.stage</c> 与 <c>error.message</c> 检查入参和音频数据</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>PERMISSION_ERROR</c></td>
        /// <td align="left">未开通服务、未升级支持语音的套餐或无应用权限</td>
        /// <td align="left">检查 <c>OpenService</c> 及 <c>ManageAgentEntitlements</c> 权益状态</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>QUOTA_EXCEED_ERROR</c></td>
        /// <td align="left">并发、速率或配额超限</td>
        /// <td align="left">降低并发速率并检查配额</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>SERVER_ERROR</c></td>
        /// <td align="left">ASR/Agent/TTS 处理异常</td>
        /// <td align="left">记录 <c>requestId</c> 与 <c>payload.stage</c>，按 <c>retryable</c> 决定是否重连重试</td>
        /// </tr>
        /// </tbody></table>
        /// <remarks>
        /// <para>握手阶段若未返回 <c>101</c>（如 <c>401</c>/<c>403</c>/<c>429</c>/<c>5xx</c>），请检查 HTTP 响应中的错误码与 <c>x-acs-request-id</c>。</para>
        /// </remarks>
        /// <h3>5.2 超时与限额默认值</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">约束项</th>
        /// <th align="left">默认规则</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">握手后等待 <c>run-task</c> / <c>task-started</c> 后等待首帧音频 / 音频帧间隔 / 末帧至 <c>finish-audio</c></td>
        /// <td align="left">各 10 秒</td>
        /// </tr>
        /// <tr>
        /// <td align="left">单帧上行音频大小 / 速率</td>
        /// <td align="left">最大 64 KiB / 最高 50 帧/秒</td>
        /// </tr>
        /// <tr>
        /// <td align="left">单轮累计上行音频大小</td>
        /// <td align="left">默认最大 2.4 MB（且受约 75 秒估算字节上限限制）</td>
        /// </tr>
        /// <tr>
        /// <td align="left">单连接最长存活时间</td>
        /// <td align="left">默认 300 秒</td>
        /// </tr>
        /// <tr>
        /// <td align="left">空闲心跳</td>
        /// <td align="left">约每 10 秒下发 <c>heartbeat</c> 文本帧（无需回复）；原生 WebSocket Ping 约每 20 秒（由客户端库自动回复 Pong）</td>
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
        /// <para>通过 WebSocket 上传语音并接收识别文字、Agent 回复及合成音频，支持图文辅助输入、识别上下文和会话历史。接口说明包含完整握手、控制帧、音频帧、返回事件与错误处理协议。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <remarks>
        /// <para><b>接入前必读</b></para>
        /// <ol>
        /// <item><description>本接口基于 <b>WebSocket</b> 协议（<c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c>），请在服务端使用支持自定义握手请求头的 WebSocket 客户端接入。OpenAPI 在线调试、普通 HTTP SDK 和浏览器原生 WebSocket 无法完成握手。</description></item>
        /// <item><description>首次使用前，请先调用 <c>OpenService</c> 开通服务，并通过 <c>ManageAgentEntitlements</c> 确认已开通支持实时语音的套餐（<c>FLAGSHIP</c> 或 <c>PROFESSIONAL</c> 且 <c>effective=true</c>）。</description></item>
        /// <item><description>每条 WebSocket 连接仅处理<b>一轮</b>语音交互；下一轮需重新建立连接并重新签名，复用 <c>communication.sessionId</c> 即可多轮续聊。</description></item>
        /// </ol>
        /// </remarks>
        /// <h2>1. 接口基本信息</h2>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">项目</th>
        /// <th align="left">说明</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">连接地址</td>
        /// <td align="left"><c>wss://qwenb2bchat.cn-zhangjiakou.aliyuncs.com/v1/api/voice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">协议与方法</td>
        /// <td align="left"><c>GET /v1/api/voice</c>（HTTP Upgrade 至 WebSocket，握手成功返回 <c>101 Switching Protocols</c>）</td>
        /// </tr>
        /// <tr>
        /// <td align="left">API 名称 / 版本</td>
        /// <td align="left"><c>StreamVoice</c> / <c>2026-12-18</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">RAM Action</td>
        /// <td align="left"><c>qwenb2bchat:StreamVoice</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left">上行帧类型</td>
        /// <td align="left">UTF-8 JSON 文本控制帧（<c>run-task</c> / <c>finish-audio</c> / <c>cancel-task</c>）+ 二进制音频帧</td>
        /// </tr>
        /// <tr>
        /// <td align="left">下行帧类型</td>
        /// <td align="left">UTF-8 JSON 事件帧（<c>VoiceEvent</c>）+ 二进制 TTS 合成音频帧</td>
        /// </tr>
        /// <tr>
        /// <td align="left">能力边界</td>
        /// <td align="left">依次完成最终 ASR 识别、Agent 回答/卡片/过程消息、按句 TTS 合成；不支持 ASR 中间结果（partial）、全双工打断、单连接多轮或断线续传</td>
        /// </tr>
        /// </tbody></table>
        /// <hr>
        /// <h2>2. 握手请求头与鉴权</h2>
        /// <h2>握手阶段使用阿里云 OpenAPI <b>ACS3-HMAC-SHA256</b> 签名（无需业务网关签名），HTTP Body 为空字节串。
        /// | 请求头 | 类型 | 必填 | 说明 |
        /// | :--- | :--- | :---: | :--- |
        /// | <c>Authorization</c> | string | 是 | 阿里云 POP ACS3 签名（<c>ACS3-HMAC-SHA256 Credential=...,SignedHeaders=...,Signature=...</c>） |
        /// | <c>x-acs-action</c> | string | 是 | 固定填 <c>StreamVoice</c> |
        /// | <c>x-acs-version</c> | string | 是 | 固定填 <c>2026-12-18</c> |
        /// | <c>x-acs-date</c> | string | 是 | UTC ISO 8601 时间，精确到秒，如 <c>2026-12-18T08:00:00Z</c> |
        /// | <c>x-acs-signature-nonce</c> | string | 是 | 每次握手唯一随机串（UUID 或随机十六进制串） |
        /// | <c>x-acs-content-sha256</c> | string | 是 | 空正文 SHA-256 摘要：<c>e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855</c> |
        /// | <c>x-acs-security-token</c> | string | 否 | 使用 STS 临时凭据时必填，需参与签名 |</h2>
        /// <h2>3. 上行帧协议（客户端 → 服务端）</h2>
        /// <para>一轮交互的标准上行顺序为：<b>① 发送 <c>run-task</c> 文本帧 → ② 收到 <c>task-started</c> 后持续发送二进制音频帧 → ③ 发送 <c>finish-audio</c> 文本帧</b>（如需中途取消可发送 <c>cancel-task</c>）。</para>
        /// <h3>3.1 <c>run-task</c>：开启一轮任务</h3>
        /// <para>握手成功后 <b>10 秒内</b>发送，每条连接仅允许发送一次。</para>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">字段</th>
        /// <th align="left">类型</th>
        /// <th align="center">必填</th>
        /// <th align="center">默认值</th>
        /// <th align="left">说明</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>header.action</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">固定填 <c>&quot;run-task&quot;</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.appId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">已授权的业务应用 ID（1–128 字符）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.sessionId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">会话 ID（<c>[A-Za-z0-9._-]{1,128}</c>），多轮续聊时复用</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.requestId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">本轮业务请求 ID（<c>[A-Za-z0-9._-]{1,128}</c>，不可用 <c>gw-ingress-</c> 前缀）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.historyOwner</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">会话历史托管方：<c>CLIENT</c> 或 <c>GATEWAY</c>。<b>仅当设置为 <c>GATEWAY</c> 时，千问服务才会存储历史会话信息，否则不存储</b>；同一会话内不可切换</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>communication.userId</c></td>
        /// <td align="left">string</td>
        /// <td align="center">否</td>
        /// <td align="center">匿名</td>
        /// <td align="left">应用内用户 ID（最多 256 字符）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>params</c></td>
        /// <td align="left">object</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>{}</c></td>
        /// <td align="left">透传给 Agent 的业务参数（如已开通深度思考可传 <c>&quot;deepthink&quot;: &quot;true&quot;</c>）；语音交互请勿传 <c>directAgent</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>data.messages</c></td>
        /// <td align="left">array</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">本轮附加的图文 <c>user</c> 消息（仅限 1 条，支持 <c>text</c>、<c>image_url</c> 等内容块，支持 URL 或 Base64 Data URL）；历史消息不要放这里</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.taskGroup</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">固定填 <c>&quot;audio&quot;</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.task</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">固定填 <c>&quot;voice&quot;</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.asr.format</c></td>
        /// <td align="left">string</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">输入二进制音频格式：<c>pcm</c>、<c>wav</c> 或 <c>opus</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.asr.sampleRate</c></td>
        /// <td align="left">integer</td>
        /// <td align="center">是</td>
        /// <td align="center">—</td>
        /// <td align="left">输入音频采样率（Hz），如 <c>16000</c> 或 <c>8000</c>，须与实际音频一致</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.asr.languageHints</c></td>
        /// <td align="left">string[]</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">语言提示（最多 4 项），如 <c>[&quot;zh&quot;]</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.voice</c></td>
        /// <td align="left">string</td>
        /// <td align="center">否</td>
        /// <td align="center">服务默认音色</td>
        /// <td align="left">已开通的音色标识</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.format</c></td>
        /// <td align="left">string</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>&quot;mp3&quot;</c></td>
        /// <td align="left">输出合成音频格式：<c>mp3</c> 或 <c>pcm</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.sampleRate</c></td>
        /// <td align="left">integer</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>22050</c></td>
        /// <td align="left">输出采样率（Hz）：<c>8000</c>/<c>16000</c>/<c>22050</c>/<c>24000</c>/<c>44100</c>/<c>48000</c></td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.volume</c></td>
        /// <td align="left">integer</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>50</c></td>
        /// <td align="left">音量（<c>0</c>–<c>100</c>）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.parameters.tts.rate</c></td>
        /// <td align="left">number</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>1.0</c></td>
        /// <td align="left">语速倍率（<c>0.5</c>–<c>2.0</c>）</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.input.context</c></td>
        /// <td align="left">array</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">ASR 识别上下文提示（人名、专业术语等），不作为 Agent 历史</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>payload.input.history</c></td>
        /// <td align="left">array</td>
        /// <td align="center">否</td>
        /// <td align="center"><c>[]</c></td>
        /// <td align="left">仅 <c>historyOwner=CLIENT</c> 时可传，填入此前完整的 <c>user</c>/<c>assistant</c> 问答对（不含本轮）；<c>GATEWAY</c> 模式下请省略</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><b>最小请求示例（<c>run-task</c>）</b>：</td>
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
        /// <h3>3.2 上传音频帧与结束/取消控制帧</h3>
        /// <list type="bullet">
        /// <item><description><b>音频上传（WebSocket Binary 帧）</b>：收到服务端 <c>task-started</c> 后，按约 100ms（16kHz 16-bit 单声道 PCM 约 3,200 字节）分片连续发送原始音频字节流（单帧不超过 64 KiB，速率不超过 50 帧/秒）。</description></item>
        /// <item><description><b>结束音频输入（文本帧）</b>：音频发送完毕后发送（注意：发送后不要关闭连接，继续读取下行识别、回答与合成音频）：</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;finish-audio&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <list type="bullet">
        /// <item><description><b>主动取消本轮（文本帧）</b>：</description></item>
        /// </list>
        /// <pre><code class="language-json">{ &quot;header&quot;: { &quot;action&quot;: &quot;cancel-task&quot; }, &quot;payload&quot;: {} }
        /// </c></pre>
        /// <hr>
        /// <h2>4. 下行响应协议（服务端 → 客户端）</h2>
        /// <h2>服务端推送 <b>UTF-8 JSON 事件帧</b> 与 <b>二进制 TTS 音频帧</b>。每次出现 <c>tts / sentence-synthesis</c> 事件后，紧跟的一帧 WebSocket <b>Binary 帧</b> 即为该句的音频字节（按 <c>tts.format</c> 与 <c>tts.sampleRate</c> 解码播放）。
        /// ### 4.1 事件字段说明
        /// | 字段 | 类型 | 出现时机 | 说明 |
        /// | :--- | :--- | :--- | :--- |
        /// | <c>header.event</c> | string | 总是 | 事件类型：<c>task-started</c>、<c>result-generated</c>、<c>heartbeat</c>、<c>task-finished</c>、<c>task-failed</c>、<c>task-canceled</c> |
        /// | <c>communication.requestId</c> | string | 已知合法请求号时 | 与本轮 <c>run-task</c> 中的 <c>requestId</c> 一致 |
        /// | <c>payload.stage</c> | string | <c>task-started</c> / <c>task-failed</c> / <c>task-canceled</c> | 当前/终止阶段：<c>request</c>、<c>asr</c>、<c>agent</c> 或 <c>tts</c> |
        /// | <c>payload.status</c> | string | <c>task-canceled</c> | 固定为 <c>&quot;CANCELED&quot;</c> |
        /// | <c>payload.retryable</c> | boolean | <c>task-failed</c> | 是否可新建连接重试（为 <c>true</c> 时也需重连并重新签名，不支持原任务续传） |
        /// | <c>payload.output.stage</c> | string | <c>result-generated</c> | 输出所属阶段：<c>asr</c>、<c>agent</c> 或 <c>tts</c> |
        /// | <c>payload.output.type</c> | string | <c>agent</c> / <c>tts</c> | <c>agent</c>：<c>response</c>（完整响应，推荐）或 <c>progress</c>（过程状态栏）；<c>tts</c>：<c>sentence-begin</c>、<c>sentence-synthesis</c>、<c>sentence-end</c> |
        /// | <c>payload.output.text</c> | string | <c>asr</c> 终稿 / <c>agent</c> 兼容终稿 | 最终语音识别文本或完整回答文本 |
        /// | <c>payload.output.delta</c> | string | <c>agent</c> 兼容增量 | 回答文字增量片段（如已消费 <c>type=response</c>，勿重复拼接） |
        /// | <c>payload.output.response</c> | object | <c>agent</c> (<c>type=response</c>) | 与 <c>Chat</c> 接口结构一致的业务响应对象（含 <c>data.messages</c> 等） |
        /// | <c>payload.output.sentence</c> | object | <c>tts</c> | 句子信息：<c>index</c>（句子序号），<c>sentence-begin</c> 时含该句 <c>text</c> |
        /// | <c>error</c> | object | <c>task-failed</c> | 错误详情，含 <c>code</c>、<c>message</c>、<c>requestId</c> |
        /// ### 4.2 典型下行事件示例
        /// <c>json // 1. 任务已受理（收到后开始上传二进制音频） {&quot;header&quot;:{&quot;event&quot;:&quot;task-started&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;}} // 2. ASR 最终识别结果 {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;text&quot;:&quot;杭州今天天气怎么样？&quot;,&quot;final&quot;:true}}} // 3. Agent 回答响应（推荐消费 type=response） {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;agent&quot;,&quot;type&quot;:&quot;response&quot;,&quot;event&quot;:&quot;message&quot;,&quot;response&quot;:{&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;,&quot;sessionId&quot;:&quot;session-001&quot;,&quot;appId&quot;:&quot;your-app&quot;,&quot;responseId&quot;:1},&quot;data&quot;:{&quot;messages&quot;:[{&quot;mimeType&quot;:&quot;multi_load/iframe&quot;,&quot;status&quot;:&quot;processing&quot;,&quot;content&quot;:&quot;杭州今天多云，气温 18°C。&quot;}]}}}}} // 4. TTS 句首 → 合成头（紧跟一帧 Binary 音频）→ 句末 {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-begin&quot;,&quot;sentence&quot;:{&quot;index&quot;:0,&quot;text&quot;:&quot;杭州今天多云，气温 18°C。&quot;}}}} {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-synthesis&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // [紧跟一帧 WebSocket Binary 音频数据] {&quot;header&quot;:{&quot;event&quot;:&quot;result-generated&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;output&quot;:{&quot;stage&quot;:&quot;tts&quot;,&quot;type&quot;:&quot;sentence-end&quot;,&quot;sentence&quot;:{&quot;index&quot;:0}}}} // 5. 整轮完成（随后服务端关闭连接） {&quot;header&quot;:{&quot;event&quot;:&quot;task-finished&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{}} // 6. 整轮失败 {&quot;header&quot;:{&quot;event&quot;:&quot;task-failed&quot;},&quot;communication&quot;:{&quot;requestId&quot;:&quot;voice-001&quot;},&quot;payload&quot;:{&quot;stage&quot;:&quot;asr&quot;,&quot;retryable&quot;:false},&quot;error&quot;:{&quot;code&quot;:&quot;INVALID_REQUEST_ERROR&quot;,&quot;message&quot;:&quot;未识别到有效语音&quot;,&quot;requestId&quot;:&quot;voice-001&quot;}} </c></h2>
        /// <h2>5. 错误码与连接约束</h2>
        /// <h3>5.1 常见错误码（<c>task-failed</c>）</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left"><c>error.code</c></th>
        /// <th align="left">常见原因</th>
        /// <th align="left">处理建议</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left"><c>AUTHENTICATION_ERROR</c></td>
        /// <td align="left">身份校验失败</td>
        /// <td align="left">核对阿里云 AK/SK 或 STS 凭据及签名后重连</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>INVALID_REQUEST_ERROR</c></td>
        /// <td align="left">参数/帧顺序错误、音频超限或超时、未识别到有效语音、内容审核拒绝</td>
        /// <td align="left">按 <c>payload.stage</c> 与 <c>error.message</c> 检查入参和音频数据</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>PERMISSION_ERROR</c></td>
        /// <td align="left">未开通服务、未升级支持语音的套餐或无应用权限</td>
        /// <td align="left">检查 <c>OpenService</c> 及 <c>ManageAgentEntitlements</c> 权益状态</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>QUOTA_EXCEED_ERROR</c></td>
        /// <td align="left">并发、速率或配额超限</td>
        /// <td align="left">降低并发速率并检查配额</td>
        /// </tr>
        /// <tr>
        /// <td align="left"><c>SERVER_ERROR</c></td>
        /// <td align="left">ASR/Agent/TTS 处理异常</td>
        /// <td align="left">记录 <c>requestId</c> 与 <c>payload.stage</c>，按 <c>retryable</c> 决定是否重连重试</td>
        /// </tr>
        /// </tbody></table>
        /// <remarks>
        /// <para>握手阶段若未返回 <c>101</c>（如 <c>401</c>/<c>403</c>/<c>429</c>/<c>5xx</c>），请检查 HTTP 响应中的错误码与 <c>x-acs-request-id</c>。</para>
        /// </remarks>
        /// <h3>5.2 超时与限额默认值</h3>
        /// <table>
        /// <thead>
        /// <tr>
        /// <th align="left">约束项</th>
        /// <th align="left">默认规则</th>
        /// </tr>
        /// </thead>
        /// <tbody><tr>
        /// <td align="left">握手后等待 <c>run-task</c> / <c>task-started</c> 后等待首帧音频 / 音频帧间隔 / 末帧至 <c>finish-audio</c></td>
        /// <td align="left">各 10 秒</td>
        /// </tr>
        /// <tr>
        /// <td align="left">单帧上行音频大小 / 速率</td>
        /// <td align="left">最大 64 KiB / 最高 50 帧/秒</td>
        /// </tr>
        /// <tr>
        /// <td align="left">单轮累计上行音频大小</td>
        /// <td align="left">默认最大 2.4 MB（且受约 75 秒估算字节上限限制）</td>
        /// </tr>
        /// <tr>
        /// <td align="left">单连接最长存活时间</td>
        /// <td align="left">默认 300 秒</td>
        /// </tr>
        /// <tr>
        /// <td align="left">空闲心跳</td>
        /// <td align="left">约每 10 秒下发 <c>heartbeat</c> 文本帧（无需回复）；原生 WebSocket Ping 约每 20 秒（由客户端库自动回复 Pong）</td>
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
