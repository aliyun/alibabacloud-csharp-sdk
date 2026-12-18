// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.QwenB2BMed20261218.Models;

namespace AlibabaCloud.SDK.QwenB2BMed20261218
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "QwenB2BMed";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("qwenb2bmed", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>向千问医疗 Agent 提问并获取回答</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>请求说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口面向千问健康 Agent，支持医疗健康问答及体检报告解读，使用阿里云 OpenAPI 鉴权，请求与响应均采用 JSON 格式。</description></item>
        /// <item><description>调用前需先通过 <c>QwenB2BMed / OpenService</c> 开通千问健康服务。</description></item>
        /// </list>
        /// <h2>关键参数要点</h2>
        /// <list type="bullet">
        /// <item><description><b>直达医疗 Agent</b>：<c>params.directAgent</c> 必填，支持 <c>med_qa</c>（医疗问答）以及已授权账号下的 <c>medical_report</c>（体检报告解读，支持图片/PDF 输入）。</description></item>
        /// <item><description><b>流式与深度思考</b>：<c>params.responseStreaming</c> 设为 <c>true</c> 可开启 SSE 流式返回（以 <c>complete</c> / <c>error</c> 事件结束）；<c>params.deepthink</c> 控制深度思考。</description></item>
        /// <item><description><b>会话与身份</b>：<c>communication.appId</c> 请填写业务应用标识，<c>communication.historyOwner</c> 支持 <c>CLIENT</c> 或 <c>GATEWAY</c>（仅当设置为 <c>GATEWAY</c> 时，千问服务才会存储历史会话信息，否则不存储）；建议保证单次请求的 <c>communication.requestId</c> 唯一，便于排查。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalAgentChatRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// MedicalAgentChatResponse
        /// </returns>
        public MedicalAgentChatResponse MedicalAgentChatWithOptions(MedicalAgentChatRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "MedicalAgentChat",
                Version = "2026-12-18",
                Protocol = "HTTPS",
                Pathname = "/v1/api/medicalQa",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<MedicalAgentChatResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>向千问医疗 Agent 提问并获取回答</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>请求说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口面向千问健康 Agent，支持医疗健康问答及体检报告解读，使用阿里云 OpenAPI 鉴权，请求与响应均采用 JSON 格式。</description></item>
        /// <item><description>调用前需先通过 <c>QwenB2BMed / OpenService</c> 开通千问健康服务。</description></item>
        /// </list>
        /// <h2>关键参数要点</h2>
        /// <list type="bullet">
        /// <item><description><b>直达医疗 Agent</b>：<c>params.directAgent</c> 必填，支持 <c>med_qa</c>（医疗问答）以及已授权账号下的 <c>medical_report</c>（体检报告解读，支持图片/PDF 输入）。</description></item>
        /// <item><description><b>流式与深度思考</b>：<c>params.responseStreaming</c> 设为 <c>true</c> 可开启 SSE 流式返回（以 <c>complete</c> / <c>error</c> 事件结束）；<c>params.deepthink</c> 控制深度思考。</description></item>
        /// <item><description><b>会话与身份</b>：<c>communication.appId</c> 请填写业务应用标识，<c>communication.historyOwner</c> 支持 <c>CLIENT</c> 或 <c>GATEWAY</c>（仅当设置为 <c>GATEWAY</c> 时，千问服务才会存储历史会话信息，否则不存储）；建议保证单次请求的 <c>communication.requestId</c> 唯一，便于排查。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalAgentChatRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// MedicalAgentChatResponse
        /// </returns>
        public async Task<MedicalAgentChatResponse> MedicalAgentChatWithOptionsAsync(MedicalAgentChatRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "MedicalAgentChat",
                Version = "2026-12-18",
                Protocol = "HTTPS",
                Pathname = "/v1/api/medicalQa",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<MedicalAgentChatResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>向千问医疗 Agent 提问并获取回答</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>请求说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口面向千问健康 Agent，支持医疗健康问答及体检报告解读，使用阿里云 OpenAPI 鉴权，请求与响应均采用 JSON 格式。</description></item>
        /// <item><description>调用前需先通过 <c>QwenB2BMed / OpenService</c> 开通千问健康服务。</description></item>
        /// </list>
        /// <h2>关键参数要点</h2>
        /// <list type="bullet">
        /// <item><description><b>直达医疗 Agent</b>：<c>params.directAgent</c> 必填，支持 <c>med_qa</c>（医疗问答）以及已授权账号下的 <c>medical_report</c>（体检报告解读，支持图片/PDF 输入）。</description></item>
        /// <item><description><b>流式与深度思考</b>：<c>params.responseStreaming</c> 设为 <c>true</c> 可开启 SSE 流式返回（以 <c>complete</c> / <c>error</c> 事件结束）；<c>params.deepthink</c> 控制深度思考。</description></item>
        /// <item><description><b>会话与身份</b>：<c>communication.appId</c> 请填写业务应用标识，<c>communication.historyOwner</c> 支持 <c>CLIENT</c> 或 <c>GATEWAY</c>（仅当设置为 <c>GATEWAY</c> 时，千问服务才会存储历史会话信息，否则不存储）；建议保证单次请求的 <c>communication.requestId</c> 唯一，便于排查。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalAgentChatRequest
        /// </param>
        /// 
        /// <returns>
        /// MedicalAgentChatResponse
        /// </returns>
        public MedicalAgentChatResponse MedicalAgentChat(MedicalAgentChatRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return MedicalAgentChatWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>向千问医疗 Agent 提问并获取回答</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>请求说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口面向千问健康 Agent，支持医疗健康问答及体检报告解读，使用阿里云 OpenAPI 鉴权，请求与响应均采用 JSON 格式。</description></item>
        /// <item><description>调用前需先通过 <c>QwenB2BMed / OpenService</c> 开通千问健康服务。</description></item>
        /// </list>
        /// <h2>关键参数要点</h2>
        /// <list type="bullet">
        /// <item><description><b>直达医疗 Agent</b>：<c>params.directAgent</c> 必填，支持 <c>med_qa</c>（医疗问答）以及已授权账号下的 <c>medical_report</c>（体检报告解读，支持图片/PDF 输入）。</description></item>
        /// <item><description><b>流式与深度思考</b>：<c>params.responseStreaming</c> 设为 <c>true</c> 可开启 SSE 流式返回（以 <c>complete</c> / <c>error</c> 事件结束）；<c>params.deepthink</c> 控制深度思考。</description></item>
        /// <item><description><b>会话与身份</b>：<c>communication.appId</c> 请填写业务应用标识，<c>communication.historyOwner</c> 支持 <c>CLIENT</c> 或 <c>GATEWAY</c>（仅当设置为 <c>GATEWAY</c> 时，千问服务才会存储历史会话信息，否则不存储）；建议保证单次请求的 <c>communication.requestId</c> 唯一，便于排查。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalAgentChatRequest
        /// </param>
        /// 
        /// <returns>
        /// MedicalAgentChatResponse
        /// </returns>
        public async Task<MedicalAgentChatResponse> MedicalAgentChatAsync(MedicalAgentChatRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await MedicalAgentChatWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>指定医疗模型进行推理</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>请求说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于直接调用千问健康医疗大模型进行文本或图文推理，使用阿里云 OpenAPI 鉴权，请求与响应均采用 JSON 格式。</description></item>
        /// <item><description>调用前需先通过 <c>QwenB2BMed / OpenService</c> 开通千问健康服务。</description></item>
        /// </list>
        /// <h2>关键参数要点</h2>
        /// <list type="bullet">
        /// <item><description><b>模型选择</b>：<c>params.modelName</c> 必填，请传入已授权的精确模型名（例如 <c>med_qwen4-vl-125</c>、<c>qwen3-vl-32-fec7xzpvec</c>），字段需严格使用小驼峰命名。</description></item>
        /// <item><description><b>流式与多模态</b>：<c>params.responseStreaming</c> 设为 <c>true</c> 可开启 SSE 流式返回（以 <c>complete</c> / <c>error</c> 事件结束）；<c>data.messages[].content</c> 支持纯文本或图文内容块（HTTPS URL / Base64 图片）。</description></item>
        /// <item><description><b>会话与身份</b>：<c>communication.appId</c> 请填写业务应用标识，<c>communication.historyOwner</c> 支持 <c>CLIENT</c> 或 <c>GATEWAY</c>（仅当设置为 <c>GATEWAY</c> 时，千问服务才会存储历史会话信息，否则不存储）；建议保证单次请求的 <c>communication.requestId</c> 唯一，便于排查。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalModelInferenceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// MedicalModelInferenceResponse
        /// </returns>
        public MedicalModelInferenceResponse MedicalModelInferenceWithOptions(MedicalModelInferenceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "MedicalModelInference",
                Version = "2026-12-18",
                Protocol = "HTTPS",
                Pathname = "/v1/api/directModel",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<MedicalModelInferenceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>指定医疗模型进行推理</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>请求说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于直接调用千问健康医疗大模型进行文本或图文推理，使用阿里云 OpenAPI 鉴权，请求与响应均采用 JSON 格式。</description></item>
        /// <item><description>调用前需先通过 <c>QwenB2BMed / OpenService</c> 开通千问健康服务。</description></item>
        /// </list>
        /// <h2>关键参数要点</h2>
        /// <list type="bullet">
        /// <item><description><b>模型选择</b>：<c>params.modelName</c> 必填，请传入已授权的精确模型名（例如 <c>med_qwen4-vl-125</c>、<c>qwen3-vl-32-fec7xzpvec</c>），字段需严格使用小驼峰命名。</description></item>
        /// <item><description><b>流式与多模态</b>：<c>params.responseStreaming</c> 设为 <c>true</c> 可开启 SSE 流式返回（以 <c>complete</c> / <c>error</c> 事件结束）；<c>data.messages[].content</c> 支持纯文本或图文内容块（HTTPS URL / Base64 图片）。</description></item>
        /// <item><description><b>会话与身份</b>：<c>communication.appId</c> 请填写业务应用标识，<c>communication.historyOwner</c> 支持 <c>CLIENT</c> 或 <c>GATEWAY</c>（仅当设置为 <c>GATEWAY</c> 时，千问服务才会存储历史会话信息，否则不存储）；建议保证单次请求的 <c>communication.requestId</c> 唯一，便于排查。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalModelInferenceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// MedicalModelInferenceResponse
        /// </returns>
        public async Task<MedicalModelInferenceResponse> MedicalModelInferenceWithOptionsAsync(MedicalModelInferenceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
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
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "MedicalModelInference",
                Version = "2026-12-18",
                Protocol = "HTTPS",
                Pathname = "/v1/api/directModel",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<MedicalModelInferenceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>指定医疗模型进行推理</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>请求说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于直接调用千问健康医疗大模型进行文本或图文推理，使用阿里云 OpenAPI 鉴权，请求与响应均采用 JSON 格式。</description></item>
        /// <item><description>调用前需先通过 <c>QwenB2BMed / OpenService</c> 开通千问健康服务。</description></item>
        /// </list>
        /// <h2>关键参数要点</h2>
        /// <list type="bullet">
        /// <item><description><b>模型选择</b>：<c>params.modelName</c> 必填，请传入已授权的精确模型名（例如 <c>med_qwen4-vl-125</c>、<c>qwen3-vl-32-fec7xzpvec</c>），字段需严格使用小驼峰命名。</description></item>
        /// <item><description><b>流式与多模态</b>：<c>params.responseStreaming</c> 设为 <c>true</c> 可开启 SSE 流式返回（以 <c>complete</c> / <c>error</c> 事件结束）；<c>data.messages[].content</c> 支持纯文本或图文内容块（HTTPS URL / Base64 图片）。</description></item>
        /// <item><description><b>会话与身份</b>：<c>communication.appId</c> 请填写业务应用标识，<c>communication.historyOwner</c> 支持 <c>CLIENT</c> 或 <c>GATEWAY</c>（仅当设置为 <c>GATEWAY</c> 时，千问服务才会存储历史会话信息，否则不存储）；建议保证单次请求的 <c>communication.requestId</c> 唯一，便于排查。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalModelInferenceRequest
        /// </param>
        /// 
        /// <returns>
        /// MedicalModelInferenceResponse
        /// </returns>
        public MedicalModelInferenceResponse MedicalModelInference(MedicalModelInferenceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return MedicalModelInferenceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>指定医疗模型进行推理</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>请求说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于直接调用千问健康医疗大模型进行文本或图文推理，使用阿里云 OpenAPI 鉴权，请求与响应均采用 JSON 格式。</description></item>
        /// <item><description>调用前需先通过 <c>QwenB2BMed / OpenService</c> 开通千问健康服务。</description></item>
        /// </list>
        /// <h2>关键参数要点</h2>
        /// <list type="bullet">
        /// <item><description><b>模型选择</b>：<c>params.modelName</c> 必填，请传入已授权的精确模型名（例如 <c>med_qwen4-vl-125</c>、<c>qwen3-vl-32-fec7xzpvec</c>），字段需严格使用小驼峰命名。</description></item>
        /// <item><description><b>流式与多模态</b>：<c>params.responseStreaming</c> 设为 <c>true</c> 可开启 SSE 流式返回（以 <c>complete</c> / <c>error</c> 事件结束）；<c>data.messages[].content</c> 支持纯文本或图文内容块（HTTPS URL / Base64 图片）。</description></item>
        /// <item><description><b>会话与身份</b>：<c>communication.appId</c> 请填写业务应用标识，<c>communication.historyOwner</c> 支持 <c>CLIENT</c> 或 <c>GATEWAY</c>（仅当设置为 <c>GATEWAY</c> 时，千问服务才会存储历史会话信息，否则不存储）；建议保证单次请求的 <c>communication.requestId</c> 唯一，便于排查。</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// MedicalModelInferenceRequest
        /// </param>
        /// 
        /// <returns>
        /// MedicalModelInferenceResponse
        /// </returns>
        public async Task<MedicalModelInferenceResponse> MedicalModelInferenceAsync(MedicalModelInferenceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await MedicalModelInferenceWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>为当前阿里云主账号申请开通千问健康服务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>使用说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于为当前阿里云主账号申请开通千问健康服务。</description></item>
        /// <item><description>仅需使用阿里云 OpenAPI 鉴权（<c>qwenb2bmed:OpenService</c>），支持阿里云主账号或 RAM 用户调用（<b>不支持 STS 临时角色</b>），无需额外业务凭据。</description></item>
        /// <item><description>发送空正文的 HTTPS POST 请求（或仅传空 JSON 对象 <c>{}</c>），无需传入业务参数；<b>调用即提交开通申请</b>。</description></item>
        /// <item><description>返回 <c>OPENING</c> 表示已受理，<c>ACTIVE</c> / <c>ALREADY_OPENED</c> 表示已开通。</description></item>
        /// </list>
        /// <h2>常见业务错误</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>：请保持请求正文留空或 <c>{}</c>，勿传多余字段。</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>：请使用主账号或获授权 RAM 用户，勿使用 STS 临时角色。</description></item>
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
                Pathname = "/v1/api/medical/openService",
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
        /// <para>为当前阿里云主账号申请开通千问健康服务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>使用说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于为当前阿里云主账号申请开通千问健康服务。</description></item>
        /// <item><description>仅需使用阿里云 OpenAPI 鉴权（<c>qwenb2bmed:OpenService</c>），支持阿里云主账号或 RAM 用户调用（<b>不支持 STS 临时角色</b>），无需额外业务凭据。</description></item>
        /// <item><description>发送空正文的 HTTPS POST 请求（或仅传空 JSON 对象 <c>{}</c>），无需传入业务参数；<b>调用即提交开通申请</b>。</description></item>
        /// <item><description>返回 <c>OPENING</c> 表示已受理，<c>ACTIVE</c> / <c>ALREADY_OPENED</c> 表示已开通。</description></item>
        /// </list>
        /// <h2>常见业务错误</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>：请保持请求正文留空或 <c>{}</c>，勿传多余字段。</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>：请使用主账号或获授权 RAM 用户，勿使用 STS 临时角色。</description></item>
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
                Pathname = "/v1/api/medical/openService",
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
        /// <para>为当前阿里云主账号申请开通千问健康服务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>使用说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于为当前阿里云主账号申请开通千问健康服务。</description></item>
        /// <item><description>仅需使用阿里云 OpenAPI 鉴权（<c>qwenb2bmed:OpenService</c>），支持阿里云主账号或 RAM 用户调用（<b>不支持 STS 临时角色</b>），无需额外业务凭据。</description></item>
        /// <item><description>发送空正文的 HTTPS POST 请求（或仅传空 JSON 对象 <c>{}</c>），无需传入业务参数；<b>调用即提交开通申请</b>。</description></item>
        /// <item><description>返回 <c>OPENING</c> 表示已受理，<c>ACTIVE</c> / <c>ALREADY_OPENED</c> 表示已开通。</description></item>
        /// </list>
        /// <h2>常见业务错误</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>：请保持请求正文留空或 <c>{}</c>，勿传多余字段。</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>：请使用主账号或获授权 RAM 用户，勿使用 STS 临时角色。</description></item>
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
        /// <para>为当前阿里云主账号申请开通千问健康服务。</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>使用说明</h2>
        /// <list type="bullet">
        /// <item><description>本接口用于为当前阿里云主账号申请开通千问健康服务。</description></item>
        /// <item><description>仅需使用阿里云 OpenAPI 鉴权（<c>qwenb2bmed:OpenService</c>），支持阿里云主账号或 RAM 用户调用（<b>不支持 STS 临时角色</b>），无需额外业务凭据。</description></item>
        /// <item><description>发送空正文的 HTTPS POST 请求（或仅传空 JSON 对象 <c>{}</c>），无需传入业务参数；<b>调用即提交开通申请</b>。</description></item>
        /// <item><description>返回 <c>OPENING</c> 表示已受理，<c>ACTIVE</c> / <c>ALREADY_OPENED</c> 表示已开通。</description></item>
        /// </list>
        /// <h2>常见业务错误</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>：请保持请求正文留空或 <c>{}</c>，勿传多余字段。</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>：请使用主账号或获授权 RAM 用户，勿使用 STS 临时角色。</description></item>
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

    }
}
