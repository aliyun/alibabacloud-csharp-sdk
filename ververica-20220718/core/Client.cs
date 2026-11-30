// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.Ververica20220718.Models;

namespace AlibabaCloud.SDK.Ververica20220718
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "ververica";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            CheckConfig(config);
            this._endpoint = GetEndpoint("ververica", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Executes a scheduled plan.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// ApplyScheduledPlanHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ApplyScheduledPlanResponse
        /// </returns>
        public ApplyScheduledPlanResponse ApplyScheduledPlanWithOptions(string namespace_, string scheduledPlanId, ApplyScheduledPlanHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ApplyScheduledPlan",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/scheduled-plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(scheduledPlanId) + "%3Aapply",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ApplyScheduledPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes a scheduled plan.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// ApplyScheduledPlanHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ApplyScheduledPlanResponse
        /// </returns>
        public async Task<ApplyScheduledPlanResponse> ApplyScheduledPlanWithOptionsAsync(string namespace_, string scheduledPlanId, ApplyScheduledPlanHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ApplyScheduledPlan",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/scheduled-plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(scheduledPlanId) + "%3Aapply",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ApplyScheduledPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes a scheduled plan.</para>
        /// </summary>
        /// 
        /// <returns>
        /// ApplyScheduledPlanResponse
        /// </returns>
        public ApplyScheduledPlanResponse ApplyScheduledPlan(string namespace_, string scheduledPlanId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ApplyScheduledPlanHeaders headers = new ApplyScheduledPlanHeaders();
            return ApplyScheduledPlanWithOptions(namespace_, scheduledPlanId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes a scheduled plan.</para>
        /// </summary>
        /// 
        /// <returns>
        /// ApplyScheduledPlanResponse
        /// </returns>
        public async Task<ApplyScheduledPlanResponse> ApplyScheduledPlanAsync(string namespace_, string scheduledPlanId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ApplyScheduledPlanHeaders headers = new ApplyScheduledPlanHeaders();
            return await ApplyScheduledPlanWithOptionsAsync(namespace_, scheduledPlanId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>取消调试</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelSqlPreviewRequest
        /// </param>
        /// <param name="headers">
        /// CancelSqlPreviewHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelSqlPreviewResponse
        /// </returns>
        public CancelSqlPreviewResponse CancelSqlPreviewWithOptions(string namespace_, CancelSqlPreviewRequest request, CancelSqlPreviewHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QueryId))
            {
                query["queryId"] = request.QueryId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionClusterName))
            {
                query["sessionClusterName"] = request.SessionClusterName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["sessionId"] = request.SessionId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelSqlPreview",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-preview/cancel",
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelSqlPreviewResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>取消调试</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelSqlPreviewRequest
        /// </param>
        /// <param name="headers">
        /// CancelSqlPreviewHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelSqlPreviewResponse
        /// </returns>
        public async Task<CancelSqlPreviewResponse> CancelSqlPreviewWithOptionsAsync(string namespace_, CancelSqlPreviewRequest request, CancelSqlPreviewHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QueryId))
            {
                query["queryId"] = request.QueryId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionClusterName))
            {
                query["sessionClusterName"] = request.SessionClusterName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["sessionId"] = request.SessionId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelSqlPreview",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-preview/cancel",
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelSqlPreviewResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>取消调试</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelSqlPreviewRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelSqlPreviewResponse
        /// </returns>
        public CancelSqlPreviewResponse CancelSqlPreview(string namespace_, CancelSqlPreviewRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CancelSqlPreviewHeaders headers = new CancelSqlPreviewHeaders();
            return CancelSqlPreviewWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>取消调试</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelSqlPreviewRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelSqlPreviewResponse
        /// </returns>
        public async Task<CancelSqlPreviewResponse> CancelSqlPreviewAsync(string namespace_, CancelSqlPreviewRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CancelSqlPreviewHeaders headers = new CancelSqlPreviewHeaders();
            return await CancelSqlPreviewWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Initiates a streaming conversation with an AI agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Initiates a streaming conversation with an AI agent.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ChatAiAgentRequest
        /// </param>
        /// <param name="headers">
        /// ChatAiAgentHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ChatAiAgentResponse
        /// </returns>
        public ChatAiAgentResponse ChatAiAgentWithOptions(string namespace_, ChatAiAgentRequest request, ChatAiAgentHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.HitlDecisions))
            {
                body["hitlDecisions"] = request.HitlDecisions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Refs))
            {
                body["refs"] = request.Refs;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                body["sessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserMessage))
            {
                body["userMessage"] = request.UserMessage;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ChatAiAgent",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/advisor/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/ai-agent/stream/agent/v2/chat",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ChatAiAgentResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Initiates a streaming conversation with an AI agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Initiates a streaming conversation with an AI agent.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ChatAiAgentRequest
        /// </param>
        /// <param name="headers">
        /// ChatAiAgentHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ChatAiAgentResponse
        /// </returns>
        public async Task<ChatAiAgentResponse> ChatAiAgentWithOptionsAsync(string namespace_, ChatAiAgentRequest request, ChatAiAgentHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.HitlDecisions))
            {
                body["hitlDecisions"] = request.HitlDecisions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Refs))
            {
                body["refs"] = request.Refs;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                body["sessionId"] = request.SessionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UserMessage))
            {
                body["userMessage"] = request.UserMessage;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ChatAiAgent",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/advisor/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/ai-agent/stream/agent/v2/chat",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ChatAiAgentResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Initiates a streaming conversation with an AI agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Initiates a streaming conversation with an AI agent.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ChatAiAgentRequest
        /// </param>
        /// 
        /// <returns>
        /// ChatAiAgentResponse
        /// </returns>
        public ChatAiAgentResponse ChatAiAgent(string namespace_, ChatAiAgentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ChatAiAgentHeaders headers = new ChatAiAgentHeaders();
            return ChatAiAgentWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Initiates a streaming conversation with an AI agent.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Initiates a streaming conversation with an AI agent.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ChatAiAgentRequest
        /// </param>
        /// 
        /// <returns>
        /// ChatAiAgentResponse
        /// </returns>
        public async Task<ChatAiAgentResponse> ChatAiAgentAsync(string namespace_, ChatAiAgentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ChatAiAgentHeaders headers = new ChatAiAgentHeaders();
            return await ChatAiAgentWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend installing and using the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client to make direct calls, append the <c>AlibabaCloud-Agent-Skills/custom</c> identifier to the <c>User-Agent</c> request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDeploymentRequest
        /// </param>
        /// <param name="headers">
        /// CreateDeploymentHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentResponse
        /// </returns>
        public CreateDeploymentResponse CreateDeploymentWithOptions(string namespace_, CreateDeploymentRequest request, CreateDeploymentHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDeployment",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDeploymentResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend installing and using the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client to make direct calls, append the <c>AlibabaCloud-Agent-Skills/custom</c> identifier to the <c>User-Agent</c> request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDeploymentRequest
        /// </param>
        /// <param name="headers">
        /// CreateDeploymentHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentResponse
        /// </returns>
        public async Task<CreateDeploymentResponse> CreateDeploymentWithOptionsAsync(string namespace_, CreateDeploymentRequest request, CreateDeploymentHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDeployment",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDeploymentResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend installing and using the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client to make direct calls, append the <c>AlibabaCloud-Agent-Skills/custom</c> identifier to the <c>User-Agent</c> request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDeploymentRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentResponse
        /// </returns>
        public CreateDeploymentResponse CreateDeployment(string namespace_, CreateDeploymentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateDeploymentHeaders headers = new CreateDeploymentHeaders();
            return CreateDeploymentWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend installing and using the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client to make direct calls, append the <c>AlibabaCloud-Agent-Skills/custom</c> identifier to the <c>User-Agent</c> request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDeploymentRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentResponse
        /// </returns>
        public async Task<CreateDeploymentResponse> CreateDeploymentAsync(string namespace_, CreateDeploymentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateDeploymentHeaders headers = new CreateDeploymentHeaders();
            return await CreateDeploymentWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a draft for an SQL or data ingestion job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a draft for an SQL or data ingestion job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDeploymentDraftRequest
        /// </param>
        /// <param name="headers">
        /// CreateDeploymentDraftHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentDraftResponse
        /// </returns>
        public CreateDeploymentDraftResponse CreateDeploymentDraftWithOptions(string namespace_, CreateDeploymentDraftRequest request, CreateDeploymentDraftHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDeploymentDraft",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDeploymentDraftResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a draft for an SQL or data ingestion job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a draft for an SQL or data ingestion job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDeploymentDraftRequest
        /// </param>
        /// <param name="headers">
        /// CreateDeploymentDraftHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentDraftResponse
        /// </returns>
        public async Task<CreateDeploymentDraftResponse> CreateDeploymentDraftWithOptionsAsync(string namespace_, CreateDeploymentDraftRequest request, CreateDeploymentDraftHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDeploymentDraft",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDeploymentDraftResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a draft for an SQL or data ingestion job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a draft for an SQL or data ingestion job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDeploymentDraftRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentDraftResponse
        /// </returns>
        public CreateDeploymentDraftResponse CreateDeploymentDraft(string namespace_, CreateDeploymentDraftRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateDeploymentDraftHeaders headers = new CreateDeploymentDraftHeaders();
            return CreateDeploymentDraftWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a draft for an SQL or data ingestion job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a draft for an SQL or data ingestion job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDeploymentDraftRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentDraftResponse
        /// </returns>
        public async Task<CreateDeploymentDraftResponse> CreateDeploymentDraftAsync(string namespace_, CreateDeploymentDraftRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateDeploymentDraftHeaders headers = new CreateDeploymentDraftHeaders();
            return await CreateDeploymentDraftWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a deployment target.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDeploymentTargetRequest
        /// </param>
        /// <param name="headers">
        /// CreateDeploymentTargetHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentTargetResponse
        /// </returns>
        public CreateDeploymentTargetResponse CreateDeploymentTargetWithOptions(string namespace_, CreateDeploymentTargetRequest request, CreateDeploymentTargetHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentTargetName))
            {
                query["deploymentTargetName"] = request.DeploymentTargetName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDeploymentTarget",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-targets",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDeploymentTargetResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a deployment target.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDeploymentTargetRequest
        /// </param>
        /// <param name="headers">
        /// CreateDeploymentTargetHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentTargetResponse
        /// </returns>
        public async Task<CreateDeploymentTargetResponse> CreateDeploymentTargetWithOptionsAsync(string namespace_, CreateDeploymentTargetRequest request, CreateDeploymentTargetHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentTargetName))
            {
                query["deploymentTargetName"] = request.DeploymentTargetName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDeploymentTarget",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-targets",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDeploymentTargetResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a deployment target.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDeploymentTargetRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentTargetResponse
        /// </returns>
        public CreateDeploymentTargetResponse CreateDeploymentTarget(string namespace_, CreateDeploymentTargetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateDeploymentTargetHeaders headers = new CreateDeploymentTargetHeaders();
            return CreateDeploymentTargetWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a deployment target.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateDeploymentTargetRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentTargetResponse
        /// </returns>
        public async Task<CreateDeploymentTargetResponse> CreateDeploymentTargetAsync(string namespace_, CreateDeploymentTargetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateDeploymentTargetHeaders headers = new CreateDeploymentTargetHeaders();
            return await CreateDeploymentTargetWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a deployment target.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The original API operation for creating a deployment target only supports creating deployment targets with fixed or elastic resources. The new API operation supports creating deployment targets with fixed resources, elastic resources, or a mixed pattern.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you invoke this OpenAPI operation in automated scenarios such as AI assistants or code agents, we recommend installing and using the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">platform\&quot;s official skill encapsulation</a>. If you integrate the OpenAPI client to invoke the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDeploymentTargetV2Request
        /// </param>
        /// <param name="headers">
        /// CreateDeploymentTargetV2Headers
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentTargetV2Response
        /// </returns>
        public CreateDeploymentTargetV2Response CreateDeploymentTargetV2WithOptions(string namespace_, CreateDeploymentTargetV2Request request, CreateDeploymentTargetV2Headers headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentTargetName))
            {
                query["deploymentTargetName"] = request.DeploymentTargetName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDeploymentTargetV2",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-targets/support-elastic",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDeploymentTargetV2Response>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a deployment target.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The original API operation for creating a deployment target only supports creating deployment targets with fixed or elastic resources. The new API operation supports creating deployment targets with fixed resources, elastic resources, or a mixed pattern.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you invoke this OpenAPI operation in automated scenarios such as AI assistants or code agents, we recommend installing and using the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">platform\&quot;s official skill encapsulation</a>. If you integrate the OpenAPI client to invoke the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDeploymentTargetV2Request
        /// </param>
        /// <param name="headers">
        /// CreateDeploymentTargetV2Headers
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentTargetV2Response
        /// </returns>
        public async Task<CreateDeploymentTargetV2Response> CreateDeploymentTargetV2WithOptionsAsync(string namespace_, CreateDeploymentTargetV2Request request, CreateDeploymentTargetV2Headers headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentTargetName))
            {
                query["deploymentTargetName"] = request.DeploymentTargetName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateDeploymentTargetV2",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-targets/support-elastic",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateDeploymentTargetV2Response>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a deployment target.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The original API operation for creating a deployment target only supports creating deployment targets with fixed or elastic resources. The new API operation supports creating deployment targets with fixed resources, elastic resources, or a mixed pattern.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you invoke this OpenAPI operation in automated scenarios such as AI assistants or code agents, we recommend installing and using the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">platform\&quot;s official skill encapsulation</a>. If you integrate the OpenAPI client to invoke the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDeploymentTargetV2Request
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentTargetV2Response
        /// </returns>
        public CreateDeploymentTargetV2Response CreateDeploymentTargetV2(string namespace_, CreateDeploymentTargetV2Request request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateDeploymentTargetV2Headers headers = new CreateDeploymentTargetV2Headers();
            return CreateDeploymentTargetV2WithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a deployment target.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The original API operation for creating a deployment target only supports creating deployment targets with fixed or elastic resources. The new API operation supports creating deployment targets with fixed resources, elastic resources, or a mixed pattern.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you invoke this OpenAPI operation in automated scenarios such as AI assistants or code agents, we recommend installing and using the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">platform\&quot;s official skill encapsulation</a>. If you integrate the OpenAPI client to invoke the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateDeploymentTargetV2Request
        /// </param>
        /// 
        /// <returns>
        /// CreateDeploymentTargetV2Response
        /// </returns>
        public async Task<CreateDeploymentTargetV2Response> CreateDeploymentTargetV2Async(string namespace_, CreateDeploymentTargetV2Request request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateDeploymentTargetV2Headers headers = new CreateDeploymentTargetV2Headers();
            return await CreateDeploymentTargetV2WithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a folder.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a folder.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateFolderRequest
        /// </param>
        /// <param name="headers">
        /// CreateFolderHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateFolderResponse
        /// </returns>
        public CreateFolderResponse CreateFolderWithOptions(string namespace_, CreateFolderRequest request, CreateFolderHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateFolder",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/folder",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateFolderResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a folder.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a folder.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateFolderRequest
        /// </param>
        /// <param name="headers">
        /// CreateFolderHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateFolderResponse
        /// </returns>
        public async Task<CreateFolderResponse> CreateFolderWithOptionsAsync(string namespace_, CreateFolderRequest request, CreateFolderHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateFolder",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/folder",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateFolderResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a folder.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a folder.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateFolderRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateFolderResponse
        /// </returns>
        public CreateFolderResponse CreateFolder(string namespace_, CreateFolderRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateFolderHeaders headers = new CreateFolderHeaders();
            return CreateFolderWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a folder.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a folder.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateFolderRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateFolderResponse
        /// </returns>
        public async Task<CreateFolderResponse> CreateFolderAsync(string namespace_, CreateFolderRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateFolderHeaders headers = new CreateFolderHeaders();
            return await CreateFolderWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds a user to a specified workspace and grants the corresponding permissions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Adds a user to a specified workspace and grants the corresponding permissions.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMemberRequest
        /// </param>
        /// <param name="headers">
        /// CreateMemberHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateMemberResponse
        /// </returns>
        public CreateMemberResponse CreateMemberWithOptions(string namespace_, CreateMemberRequest request, CreateMemberHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateMember",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/gateway/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/members",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateMemberResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds a user to a specified workspace and grants the corresponding permissions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Adds a user to a specified workspace and grants the corresponding permissions.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMemberRequest
        /// </param>
        /// <param name="headers">
        /// CreateMemberHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateMemberResponse
        /// </returns>
        public async Task<CreateMemberResponse> CreateMemberWithOptionsAsync(string namespace_, CreateMemberRequest request, CreateMemberHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateMember",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/gateway/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/members",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateMemberResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds a user to a specified workspace and grants the corresponding permissions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Adds a user to a specified workspace and grants the corresponding permissions.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMemberRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateMemberResponse
        /// </returns>
        public CreateMemberResponse CreateMember(string namespace_, CreateMemberRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateMemberHeaders headers = new CreateMemberHeaders();
            return CreateMemberWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds a user to a specified workspace and grants the corresponding permissions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Adds a user to a specified workspace and grants the corresponding permissions.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMemberRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateMemberResponse
        /// </returns>
        public async Task<CreateMemberResponse> CreateMemberAsync(string namespace_, CreateMemberRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateMemberHeaders headers = new CreateMemberHeaders();
            return await CreateMemberWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a snapshot.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a snapshot.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSavepointRequest
        /// </param>
        /// <param name="headers">
        /// CreateSavepointHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSavepointResponse
        /// </returns>
        public CreateSavepointResponse CreateSavepointWithOptions(string namespace_, CreateSavepointRequest request, CreateSavepointHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentId))
            {
                body["deploymentId"] = request.DeploymentId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NativeFormat))
            {
                body["nativeFormat"] = request.NativeFormat;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSavepoint",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/savepoints",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSavepointResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a snapshot.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a snapshot.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSavepointRequest
        /// </param>
        /// <param name="headers">
        /// CreateSavepointHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSavepointResponse
        /// </returns>
        public async Task<CreateSavepointResponse> CreateSavepointWithOptionsAsync(string namespace_, CreateSavepointRequest request, CreateSavepointHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentId))
            {
                body["deploymentId"] = request.DeploymentId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Description))
            {
                body["description"] = request.Description;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NativeFormat))
            {
                body["nativeFormat"] = request.NativeFormat;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSavepoint",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/savepoints",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSavepointResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a snapshot.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a snapshot.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSavepointRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSavepointResponse
        /// </returns>
        public CreateSavepointResponse CreateSavepoint(string namespace_, CreateSavepointRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateSavepointHeaders headers = new CreateSavepointHeaders();
            return CreateSavepointWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a snapshot.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a snapshot.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSavepointRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSavepointResponse
        /// </returns>
        public async Task<CreateSavepointResponse> CreateSavepointAsync(string namespace_, CreateSavepointRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateSavepointHeaders headers = new CreateSavepointHeaders();
            return await CreateSavepointWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a scheduled plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateScheduledPlanRequest
        /// </param>
        /// <param name="headers">
        /// CreateScheduledPlanHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateScheduledPlanResponse
        /// </returns>
        public CreateScheduledPlanResponse CreateScheduledPlanWithOptions(string namespace_, CreateScheduledPlanRequest request, CreateScheduledPlanHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateScheduledPlan",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/scheduled-plans",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateScheduledPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a scheduled plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateScheduledPlanRequest
        /// </param>
        /// <param name="headers">
        /// CreateScheduledPlanHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateScheduledPlanResponse
        /// </returns>
        public async Task<CreateScheduledPlanResponse> CreateScheduledPlanWithOptionsAsync(string namespace_, CreateScheduledPlanRequest request, CreateScheduledPlanHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateScheduledPlan",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/scheduled-plans",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateScheduledPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a scheduled plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateScheduledPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateScheduledPlanResponse
        /// </returns>
        public CreateScheduledPlanResponse CreateScheduledPlan(string namespace_, CreateScheduledPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateScheduledPlanHeaders headers = new CreateScheduledPlanHeaders();
            return CreateScheduledPlanWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a scheduled plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateScheduledPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateScheduledPlanResponse
        /// </returns>
        public async Task<CreateScheduledPlanResponse> CreateScheduledPlanAsync(string namespace_, CreateScheduledPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateScheduledPlanHeaders headers = new CreateScheduledPlanHeaders();
            return await CreateScheduledPlanWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSessionClusterRequest
        /// </param>
        /// <param name="headers">
        /// CreateSessionClusterHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSessionClusterResponse
        /// </returns>
        public CreateSessionClusterResponse CreateSessionClusterWithOptions(string namespace_, CreateSessionClusterRequest request, CreateSessionClusterHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSessionCluster",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sessionclusters",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSessionClusterResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSessionClusterRequest
        /// </param>
        /// <param name="headers">
        /// CreateSessionClusterHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSessionClusterResponse
        /// </returns>
        public async Task<CreateSessionClusterResponse> CreateSessionClusterWithOptionsAsync(string namespace_, CreateSessionClusterRequest request, CreateSessionClusterHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSessionCluster",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sessionclusters",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSessionClusterResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSessionClusterRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSessionClusterResponse
        /// </returns>
        public CreateSessionClusterResponse CreateSessionCluster(string namespace_, CreateSessionClusterRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateSessionClusterHeaders headers = new CreateSessionClusterHeaders();
            return CreateSessionClusterWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSessionClusterRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSessionClusterResponse
        /// </returns>
        public async Task<CreateSessionClusterResponse> CreateSessionClusterAsync(string namespace_, CreateSessionClusterRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateSessionClusterHeaders headers = new CreateSessionClusterHeaders();
            return await CreateSessionClusterWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a SQL query script job file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The original API operation for creating deployment targets only supports creating deployment targets with fixed or elastic resources. The new API operation supports creating deployment targets with fixed resources, elastic resources, or mixed pattern.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSqlFileRequest
        /// </param>
        /// <param name="headers">
        /// CreateSqlFileHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSqlFileResponse
        /// </returns>
        public CreateSqlFileResponse CreateSqlFileWithOptions(string namespace_, CreateSqlFileRequest request, CreateSqlFileHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSqlFile",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-file",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSqlFileResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a SQL query script job file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The original API operation for creating deployment targets only supports creating deployment targets with fixed or elastic resources. The new API operation supports creating deployment targets with fixed resources, elastic resources, or mixed pattern.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSqlFileRequest
        /// </param>
        /// <param name="headers">
        /// CreateSqlFileHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateSqlFileResponse
        /// </returns>
        public async Task<CreateSqlFileResponse> CreateSqlFileWithOptionsAsync(string namespace_, CreateSqlFileRequest request, CreateSqlFileHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateSqlFile",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-file",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateSqlFileResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a SQL query script job file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The original API operation for creating deployment targets only supports creating deployment targets with fixed or elastic resources. The new API operation supports creating deployment targets with fixed resources, elastic resources, or mixed pattern.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSqlFileRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSqlFileResponse
        /// </returns>
        public CreateSqlFileResponse CreateSqlFile(string namespace_, CreateSqlFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateSqlFileHeaders headers = new CreateSqlFileHeaders();
            return CreateSqlFileWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a SQL query script job file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The original API operation for creating deployment targets only supports creating deployment targets with fixed or elastic resources. The new API operation supports creating deployment targets with fixed resources, elastic resources, or mixed pattern.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateSqlFileRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateSqlFileResponse
        /// </returns>
        public async Task<CreateSqlFileResponse> CreateSqlFileAsync(string namespace_, CreateSqlFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateSqlFileHeaders headers = new CreateSqlFileHeaders();
            return await CreateSqlFileWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Parses all UDF methods in the uploaded JAR or Python package and creates a custom function file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Parses all UDF methods in the uploaded JAR or Python package and creates a custom function file.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">officially encapsulated skill</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateUdfArtifactRequest
        /// </param>
        /// <param name="headers">
        /// CreateUdfArtifactHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateUdfArtifactResponse
        /// </returns>
        public CreateUdfArtifactResponse CreateUdfArtifactWithOptions(string namespace_, CreateUdfArtifactRequest request, CreateUdfArtifactHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateUdfArtifact",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/udfartifacts",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateUdfArtifactResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Parses all UDF methods in the uploaded JAR or Python package and creates a custom function file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Parses all UDF methods in the uploaded JAR or Python package and creates a custom function file.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">officially encapsulated skill</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateUdfArtifactRequest
        /// </param>
        /// <param name="headers">
        /// CreateUdfArtifactHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateUdfArtifactResponse
        /// </returns>
        public async Task<CreateUdfArtifactResponse> CreateUdfArtifactWithOptionsAsync(string namespace_, CreateUdfArtifactRequest request, CreateUdfArtifactHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateUdfArtifact",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/udfartifacts",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateUdfArtifactResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Parses all UDF methods in the uploaded JAR or Python package and creates a custom function file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Parses all UDF methods in the uploaded JAR or Python package and creates a custom function file.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">officially encapsulated skill</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateUdfArtifactRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateUdfArtifactResponse
        /// </returns>
        public CreateUdfArtifactResponse CreateUdfArtifact(string namespace_, CreateUdfArtifactRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateUdfArtifactHeaders headers = new CreateUdfArtifactHeaders();
            return CreateUdfArtifactWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Parses all UDF methods in the uploaded JAR or Python package and creates a custom function file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Parses all UDF methods in the uploaded JAR or Python package and creates a custom function file.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">officially encapsulated skill</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateUdfArtifactRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateUdfArtifactResponse
        /// </returns>
        public async Task<CreateUdfArtifactResponse> CreateUdfArtifactAsync(string namespace_, CreateUdfArtifactRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateUdfArtifactHeaders headers = new CreateUdfArtifactHeaders();
            return await CreateUdfArtifactWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a variable.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a variable.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateVariableRequest
        /// </param>
        /// <param name="headers">
        /// CreateVariableHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateVariableResponse
        /// </returns>
        public CreateVariableResponse CreateVariableWithOptions(string namespace_, CreateVariableRequest request, CreateVariableHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateVariable",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/variables",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateVariableResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a variable.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a variable.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateVariableRequest
        /// </param>
        /// <param name="headers">
        /// CreateVariableHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateVariableResponse
        /// </returns>
        public async Task<CreateVariableResponse> CreateVariableWithOptionsAsync(string namespace_, CreateVariableRequest request, CreateVariableHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateVariable",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/variables",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateVariableResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a variable.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a variable.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateVariableRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateVariableResponse
        /// </returns>
        public CreateVariableResponse CreateVariable(string namespace_, CreateVariableRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateVariableHeaders headers = new CreateVariableHeaders();
            return CreateVariableWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a variable.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Creates a variable.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateVariableRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateVariableResponse
        /// </returns>
        public async Task<CreateVariableResponse> CreateVariableAsync(string namespace_, CreateVariableRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            CreateVariableHeaders headers = new CreateVariableHeaders();
            return await CreateVariableWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a registered custom connector.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a registered custom connector.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteCustomConnectorHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteCustomConnectorResponse
        /// </returns>
        public DeleteCustomConnectorResponse DeleteCustomConnectorWithOptions(string namespace_, string connectorName, DeleteCustomConnectorHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteCustomConnector",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/connectors/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(connectorName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteCustomConnectorResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a registered custom connector.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a registered custom connector.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteCustomConnectorHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteCustomConnectorResponse
        /// </returns>
        public async Task<DeleteCustomConnectorResponse> DeleteCustomConnectorWithOptionsAsync(string namespace_, string connectorName, DeleteCustomConnectorHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteCustomConnector",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/connectors/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(connectorName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteCustomConnectorResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a registered custom connector.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a registered custom connector.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteCustomConnectorResponse
        /// </returns>
        public DeleteCustomConnectorResponse DeleteCustomConnector(string namespace_, string connectorName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteCustomConnectorHeaders headers = new DeleteCustomConnectorHeaders();
            return DeleteCustomConnectorWithOptions(namespace_, connectorName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a registered custom connector.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a registered custom connector.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteCustomConnectorResponse
        /// </returns>
        public async Task<DeleteCustomConnectorResponse> DeleteCustomConnectorAsync(string namespace_, string connectorName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteCustomConnectorHeaders headers = new DeleteCustomConnectorHeaders();
            return await DeleteCustomConnectorWithOptionsAsync(namespace_, connectorName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a deployed job by job ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a deployed job by job ID.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteDeploymentHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDeploymentResponse
        /// </returns>
        public DeleteDeploymentResponse DeleteDeploymentWithOptions(string namespace_, string deploymentId, DeleteDeploymentHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDeployment",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDeploymentResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a deployed job by job ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a deployed job by job ID.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteDeploymentHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDeploymentResponse
        /// </returns>
        public async Task<DeleteDeploymentResponse> DeleteDeploymentWithOptionsAsync(string namespace_, string deploymentId, DeleteDeploymentHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDeployment",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDeploymentResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a deployed job by job ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a deployed job by job ID.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteDeploymentResponse
        /// </returns>
        public DeleteDeploymentResponse DeleteDeployment(string namespace_, string deploymentId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteDeploymentHeaders headers = new DeleteDeploymentHeaders();
            return DeleteDeploymentWithOptions(namespace_, deploymentId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a deployed job by job ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a deployed job by job ID.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteDeploymentResponse
        /// </returns>
        public async Task<DeleteDeploymentResponse> DeleteDeploymentAsync(string namespace_, string deploymentId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteDeploymentHeaders headers = new DeleteDeploymentHeaders();
            return await DeleteDeploymentWithOptionsAsync(namespace_, deploymentId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes the deployment instance information of a job in a specified workspace and namespace based on the deployed job name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes the deployment instance information of a job in a specified workspace and namespace based on the deployed job name. This operation is applicable to scenarios where you want to quickly locate job details by deployment identifier.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDeploymentByNameRequest
        /// </param>
        /// <param name="headers">
        /// DeleteDeploymentByNameHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDeploymentByNameResponse
        /// </returns>
        public DeleteDeploymentByNameResponse DeleteDeploymentByNameWithOptions(string namespace_, DeleteDeploymentByNameRequest request, DeleteDeploymentByNameHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentName))
            {
                query["deploymentName"] = request.DeploymentName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDeploymentByName",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/deleteDeployment/byName",
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDeploymentByNameResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes the deployment instance information of a job in a specified workspace and namespace based on the deployed job name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes the deployment instance information of a job in a specified workspace and namespace based on the deployed job name. This operation is applicable to scenarios where you want to quickly locate job details by deployment identifier.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDeploymentByNameRequest
        /// </param>
        /// <param name="headers">
        /// DeleteDeploymentByNameHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDeploymentByNameResponse
        /// </returns>
        public async Task<DeleteDeploymentByNameResponse> DeleteDeploymentByNameWithOptionsAsync(string namespace_, DeleteDeploymentByNameRequest request, DeleteDeploymentByNameHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentName))
            {
                query["deploymentName"] = request.DeploymentName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDeploymentByName",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/deleteDeployment/byName",
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDeploymentByNameResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes the deployment instance information of a job in a specified workspace and namespace based on the deployed job name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes the deployment instance information of a job in a specified workspace and namespace based on the deployed job name. This operation is applicable to scenarios where you want to quickly locate job details by deployment identifier.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDeploymentByNameRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDeploymentByNameResponse
        /// </returns>
        public DeleteDeploymentByNameResponse DeleteDeploymentByName(string namespace_, DeleteDeploymentByNameRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteDeploymentByNameHeaders headers = new DeleteDeploymentByNameHeaders();
            return DeleteDeploymentByNameWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes the deployment instance information of a job in a specified workspace and namespace based on the deployed job name.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes the deployment instance information of a job in a specified workspace and namespace based on the deployed job name. This operation is applicable to scenarios where you want to quickly locate job details by deployment identifier.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteDeploymentByNameRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteDeploymentByNameResponse
        /// </returns>
        public async Task<DeleteDeploymentByNameResponse> DeleteDeploymentByNameAsync(string namespace_, DeleteDeploymentByNameRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteDeploymentByNameHeaders headers = new DeleteDeploymentByNameHeaders();
            return await DeleteDeploymentByNameWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SQL or data ingestion job draft. You cannot delete the draft if it has an online or running deployment job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes an SQL or data ingestion job draft. You cannot delete the draft if it has an online or running deployment job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteDeploymentDraftHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDeploymentDraftResponse
        /// </returns>
        public DeleteDeploymentDraftResponse DeleteDeploymentDraftWithOptions(string namespace_, string deploymentDraftId, DeleteDeploymentDraftHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDeploymentDraft",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentDraftId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDeploymentDraftResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SQL or data ingestion job draft. You cannot delete the draft if it has an online or running deployment job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes an SQL or data ingestion job draft. You cannot delete the draft if it has an online or running deployment job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteDeploymentDraftHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDeploymentDraftResponse
        /// </returns>
        public async Task<DeleteDeploymentDraftResponse> DeleteDeploymentDraftWithOptionsAsync(string namespace_, string deploymentDraftId, DeleteDeploymentDraftHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDeploymentDraft",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentDraftId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDeploymentDraftResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SQL or data ingestion job draft. You cannot delete the draft if it has an online or running deployment job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes an SQL or data ingestion job draft. You cannot delete the draft if it has an online or running deployment job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteDeploymentDraftResponse
        /// </returns>
        public DeleteDeploymentDraftResponse DeleteDeploymentDraft(string namespace_, string deploymentDraftId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteDeploymentDraftHeaders headers = new DeleteDeploymentDraftHeaders();
            return DeleteDeploymentDraftWithOptions(namespace_, deploymentDraftId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an SQL or data ingestion job draft. You cannot delete the draft if it has an online or running deployment job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes an SQL or data ingestion job draft. You cannot delete the draft if it has an online or running deployment job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteDeploymentDraftResponse
        /// </returns>
        public async Task<DeleteDeploymentDraftResponse> DeleteDeploymentDraftAsync(string namespace_, string deploymentDraftId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteDeploymentDraftHeaders headers = new DeleteDeploymentDraftHeaders();
            return await DeleteDeploymentDraftWithOptionsAsync(namespace_, deploymentDraftId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a deployment target.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a deployment target.
        /// Before calling this operation, prepare a valid workspace ID and namespace. To view the workspace ID, click More &gt; Workspace Details for the target workspace in the Realtime Compute for Apache Flink console. The default namespace is WorkspaceName-default (or WorkspaceName-default-ha for cross-zone workspaces). You can also call the ListEditableNamespace operation to query namespaces that you have permissions to edit. This operation returns the WorkspaceId and Namespace parameters.</para>
        /// <remarks>
        /// <para><b>AI and agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteDeploymentTargetHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDeploymentTargetResponse
        /// </returns>
        public DeleteDeploymentTargetResponse DeleteDeploymentTargetWithOptions(string namespace_, string deploymentTargetName, DeleteDeploymentTargetHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDeploymentTarget",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-targets/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentTargetName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDeploymentTargetResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a deployment target.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a deployment target.
        /// Before calling this operation, prepare a valid workspace ID and namespace. To view the workspace ID, click More &gt; Workspace Details for the target workspace in the Realtime Compute for Apache Flink console. The default namespace is WorkspaceName-default (or WorkspaceName-default-ha for cross-zone workspaces). You can also call the ListEditableNamespace operation to query namespaces that you have permissions to edit. This operation returns the WorkspaceId and Namespace parameters.</para>
        /// <remarks>
        /// <para><b>AI and agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteDeploymentTargetHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteDeploymentTargetResponse
        /// </returns>
        public async Task<DeleteDeploymentTargetResponse> DeleteDeploymentTargetWithOptionsAsync(string namespace_, string deploymentTargetName, DeleteDeploymentTargetHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteDeploymentTarget",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-targets/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentTargetName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteDeploymentTargetResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a deployment target.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a deployment target.
        /// Before calling this operation, prepare a valid workspace ID and namespace. To view the workspace ID, click More &gt; Workspace Details for the target workspace in the Realtime Compute for Apache Flink console. The default namespace is WorkspaceName-default (or WorkspaceName-default-ha for cross-zone workspaces). You can also call the ListEditableNamespace operation to query namespaces that you have permissions to edit. This operation returns the WorkspaceId and Namespace parameters.</para>
        /// <remarks>
        /// <para><b>AI and agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteDeploymentTargetResponse
        /// </returns>
        public DeleteDeploymentTargetResponse DeleteDeploymentTarget(string namespace_, string deploymentTargetName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteDeploymentTargetHeaders headers = new DeleteDeploymentTargetHeaders();
            return DeleteDeploymentTargetWithOptions(namespace_, deploymentTargetName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a deployment target.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a deployment target.
        /// Before calling this operation, prepare a valid workspace ID and namespace. To view the workspace ID, click More &gt; Workspace Details for the target workspace in the Realtime Compute for Apache Flink console. The default namespace is WorkspaceName-default (or WorkspaceName-default-ha for cross-zone workspaces). You can also call the ListEditableNamespace operation to query namespaces that you have permissions to edit. This operation returns the WorkspaceId and Namespace parameters.</para>
        /// <remarks>
        /// <para><b>AI and agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteDeploymentTargetResponse
        /// </returns>
        public async Task<DeleteDeploymentTargetResponse> DeleteDeploymentTargetAsync(string namespace_, string deploymentTargetName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteDeploymentTargetHeaders headers = new DeleteDeploymentTargetHeaders();
            return await DeleteDeploymentTargetWithOptionsAsync(namespace_, deploymentTargetName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an empty folder. The folder cannot be deleted if it contains other files or folders.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes an empty folder. The folder cannot be deleted if it contains other files or folders.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteFolderHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteFolderResponse
        /// </returns>
        public DeleteFolderResponse DeleteFolderWithOptions(string namespace_, string folderId, DeleteFolderHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteFolder",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/folder/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(folderId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteFolderResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an empty folder. The folder cannot be deleted if it contains other files or folders.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes an empty folder. The folder cannot be deleted if it contains other files or folders.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteFolderHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteFolderResponse
        /// </returns>
        public async Task<DeleteFolderResponse> DeleteFolderWithOptionsAsync(string namespace_, string folderId, DeleteFolderHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteFolder",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/folder/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(folderId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteFolderResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an empty folder. The folder cannot be deleted if it contains other files or folders.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes an empty folder. The folder cannot be deleted if it contains other files or folders.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteFolderResponse
        /// </returns>
        public DeleteFolderResponse DeleteFolder(string namespace_, string folderId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteFolderHeaders headers = new DeleteFolderHeaders();
            return DeleteFolderWithOptions(namespace_, folderId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an empty folder. The folder cannot be deleted if it contains other files or folders.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes an empty folder. The folder cannot be deleted if it contains other files or folders.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteFolderResponse
        /// </returns>
        public async Task<DeleteFolderResponse> DeleteFolderAsync(string namespace_, string folderId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteFolderHeaders headers = new DeleteFolderHeaders();
            return await DeleteFolderWithOptionsAsync(namespace_, folderId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes non-running job instances for a job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can call the DeleteJob operation to delete non-running job instances for a job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent of the request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteJobHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteJobResponse
        /// </returns>
        public DeleteJobResponse DeleteJobWithOptions(string namespace_, string jobId, DeleteJobHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteJob",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes non-running job instances for a job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can call the DeleteJob operation to delete non-running job instances for a job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent of the request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteJobHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteJobResponse
        /// </returns>
        public async Task<DeleteJobResponse> DeleteJobWithOptionsAsync(string namespace_, string jobId, DeleteJobHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteJob",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes non-running job instances for a job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can call the DeleteJob operation to delete non-running job instances for a job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent of the request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteJobResponse
        /// </returns>
        public DeleteJobResponse DeleteJob(string namespace_, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteJobHeaders headers = new DeleteJobHeaders();
            return DeleteJobWithOptions(namespace_, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes non-running job instances for a job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can call the DeleteJob operation to delete non-running job instances for a job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent of the request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteJobResponse
        /// </returns>
        public async Task<DeleteJobResponse> DeleteJobAsync(string namespace_, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteJobHeaders headers = new DeleteJobHeaders();
            return await DeleteJobWithOptionsAsync(namespace_, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes the specified user permissions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes the specified user permissions.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteMemberHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteMemberResponse
        /// </returns>
        public DeleteMemberResponse DeleteMemberWithOptions(string namespace_, string member, DeleteMemberHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteMember",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/gateway/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/members/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(member),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteMemberResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes the specified user permissions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes the specified user permissions.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteMemberHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteMemberResponse
        /// </returns>
        public async Task<DeleteMemberResponse> DeleteMemberWithOptionsAsync(string namespace_, string member, DeleteMemberHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteMember",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/gateway/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/members/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(member),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteMemberResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes the specified user permissions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes the specified user permissions.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteMemberResponse
        /// </returns>
        public DeleteMemberResponse DeleteMember(string namespace_, string member)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteMemberHeaders headers = new DeleteMemberHeaders();
            return DeleteMemberWithOptions(namespace_, member, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes the specified user permissions.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes the specified user permissions.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteMemberResponse
        /// </returns>
        public async Task<DeleteMemberResponse> DeleteMemberAsync(string namespace_, string member)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteMemberHeaders headers = new DeleteMemberHeaders();
            return await DeleteMemberWithOptionsAsync(namespace_, member, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a snapshot.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a snapshot.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to make direct calls, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteSavepointHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSavepointResponse
        /// </returns>
        public DeleteSavepointResponse DeleteSavepointWithOptions(string namespace_, string savepointId, DeleteSavepointHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSavepoint",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/savepoints/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(savepointId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSavepointResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a snapshot.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a snapshot.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to make direct calls, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteSavepointHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSavepointResponse
        /// </returns>
        public async Task<DeleteSavepointResponse> DeleteSavepointWithOptionsAsync(string namespace_, string savepointId, DeleteSavepointHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSavepoint",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/savepoints/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(savepointId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSavepointResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a snapshot.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a snapshot.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to make direct calls, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteSavepointResponse
        /// </returns>
        public DeleteSavepointResponse DeleteSavepoint(string namespace_, string savepointId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteSavepointHeaders headers = new DeleteSavepointHeaders();
            return DeleteSavepointWithOptions(namespace_, savepointId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a snapshot.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a snapshot.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to make direct calls, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteSavepointResponse
        /// </returns>
        public async Task<DeleteSavepointResponse> DeleteSavepointAsync(string namespace_, string savepointId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteSavepointHeaders headers = new DeleteSavepointHeaders();
            return await DeleteSavepointWithOptionsAsync(namespace_, savepointId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a scheduled plan.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// DeleteScheduledPlanHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteScheduledPlanResponse
        /// </returns>
        public DeleteScheduledPlanResponse DeleteScheduledPlanWithOptions(string namespace_, string scheduledPlanId, DeleteScheduledPlanHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteScheduledPlan",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/scheduled-plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(scheduledPlanId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteScheduledPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a scheduled plan.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// DeleteScheduledPlanHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteScheduledPlanResponse
        /// </returns>
        public async Task<DeleteScheduledPlanResponse> DeleteScheduledPlanWithOptionsAsync(string namespace_, string scheduledPlanId, DeleteScheduledPlanHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteScheduledPlan",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/scheduled-plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(scheduledPlanId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteScheduledPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a scheduled plan.</para>
        /// </summary>
        /// 
        /// <returns>
        /// DeleteScheduledPlanResponse
        /// </returns>
        public DeleteScheduledPlanResponse DeleteScheduledPlan(string namespace_, string scheduledPlanId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteScheduledPlanHeaders headers = new DeleteScheduledPlanHeaders();
            return DeleteScheduledPlanWithOptions(namespace_, scheduledPlanId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a scheduled plan.</para>
        /// </summary>
        /// 
        /// <returns>
        /// DeleteScheduledPlanResponse
        /// </returns>
        public async Task<DeleteScheduledPlanResponse> DeleteScheduledPlanAsync(string namespace_, string scheduledPlanId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteScheduledPlanHeaders headers = new DeleteScheduledPlanHeaders();
            return await DeleteScheduledPlanWithOptionsAsync(namespace_, scheduledPlanId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteSessionClusterHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSessionClusterResponse
        /// </returns>
        public DeleteSessionClusterResponse DeleteSessionClusterWithOptions(string namespace_, string sessionClusterName, DeleteSessionClusterHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSessionCluster",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sessionclusters/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionClusterName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSessionClusterResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteSessionClusterHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSessionClusterResponse
        /// </returns>
        public async Task<DeleteSessionClusterResponse> DeleteSessionClusterWithOptionsAsync(string namespace_, string sessionClusterName, DeleteSessionClusterHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSessionCluster",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sessionclusters/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionClusterName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSessionClusterResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteSessionClusterResponse
        /// </returns>
        public DeleteSessionClusterResponse DeleteSessionCluster(string namespace_, string sessionClusterName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteSessionClusterHeaders headers = new DeleteSessionClusterHeaders();
            return DeleteSessionClusterWithOptions(namespace_, sessionClusterName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteSessionClusterResponse
        /// </returns>
        public async Task<DeleteSessionClusterResponse> DeleteSessionClusterAsync(string namespace_, string sessionClusterName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteSessionClusterHeaders headers = new DeleteSessionClusterHeaders();
            return await DeleteSessionClusterWithOptionsAsync(namespace_, sessionClusterName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a created SQL query script file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of deployed jobs that are associated with a specified job label and their details. Exact matching by labelKey and labelValue is supported.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSqlFileRequest
        /// </param>
        /// <param name="headers">
        /// DeleteSqlFileHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSqlFileResponse
        /// </returns>
        public DeleteSqlFileResponse DeleteSqlFileWithOptions(string namespace_, string sqlFileId, DeleteSqlFileRequest request, DeleteSqlFileHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSqlFile",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-file/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sqlFileId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSqlFileResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a created SQL query script file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of deployed jobs that are associated with a specified job label and their details. Exact matching by labelKey and labelValue is supported.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSqlFileRequest
        /// </param>
        /// <param name="headers">
        /// DeleteSqlFileHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteSqlFileResponse
        /// </returns>
        public async Task<DeleteSqlFileResponse> DeleteSqlFileWithOptionsAsync(string namespace_, string sqlFileId, DeleteSqlFileRequest request, DeleteSqlFileHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteSqlFile",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-file/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sqlFileId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteSqlFileResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a created SQL query script file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of deployed jobs that are associated with a specified job label and their details. Exact matching by labelKey and labelValue is supported.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSqlFileRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSqlFileResponse
        /// </returns>
        public DeleteSqlFileResponse DeleteSqlFile(string namespace_, string sqlFileId, DeleteSqlFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteSqlFileHeaders headers = new DeleteSqlFileHeaders();
            return DeleteSqlFileWithOptions(namespace_, sqlFileId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a created SQL query script file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of deployed jobs that are associated with a specified job label and their details. Exact matching by labelKey and labelValue is supported.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteSqlFileRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteSqlFileResponse
        /// </returns>
        public async Task<DeleteSqlFileResponse> DeleteSqlFileAsync(string namespace_, string sqlFileId, DeleteSqlFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteSqlFileHeaders headers = new DeleteSqlFileHeaders();
            return await DeleteSqlFileWithOptionsAsync(namespace_, sqlFileId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a custom function resource. Before you delete the resource, you must delete all custom functions registered under it.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a custom function resource. Before you delete the resource, you must delete all custom functions registered under it.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteUdfArtifactHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteUdfArtifactResponse
        /// </returns>
        public DeleteUdfArtifactResponse DeleteUdfArtifactWithOptions(string namespace_, string udfArtifactName, DeleteUdfArtifactHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteUdfArtifact",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/udfartifacts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(udfArtifactName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteUdfArtifactResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a custom function resource. Before you delete the resource, you must delete all custom functions registered under it.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a custom function resource. Before you delete the resource, you must delete all custom functions registered under it.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteUdfArtifactHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteUdfArtifactResponse
        /// </returns>
        public async Task<DeleteUdfArtifactResponse> DeleteUdfArtifactWithOptionsAsync(string namespace_, string udfArtifactName, DeleteUdfArtifactHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteUdfArtifact",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/udfartifacts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(udfArtifactName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteUdfArtifactResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a custom function resource. Before you delete the resource, you must delete all custom functions registered under it.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a custom function resource. Before you delete the resource, you must delete all custom functions registered under it.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteUdfArtifactResponse
        /// </returns>
        public DeleteUdfArtifactResponse DeleteUdfArtifact(string namespace_, string udfArtifactName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteUdfArtifactHeaders headers = new DeleteUdfArtifactHeaders();
            return DeleteUdfArtifactWithOptions(namespace_, udfArtifactName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a custom function resource. Before you delete the resource, you must delete all custom functions registered under it.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a custom function resource. Before you delete the resource, you must delete all custom functions registered under it.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteUdfArtifactResponse
        /// </returns>
        public async Task<DeleteUdfArtifactResponse> DeleteUdfArtifactAsync(string namespace_, string udfArtifactName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteUdfArtifactHeaders headers = new DeleteUdfArtifactHeaders();
            return await DeleteUdfArtifactWithOptionsAsync(namespace_, udfArtifactName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a registered custom function.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a registered custom function.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteUdfFunctionRequest
        /// </param>
        /// <param name="headers">
        /// DeleteUdfFunctionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteUdfFunctionResponse
        /// </returns>
        public DeleteUdfFunctionResponse DeleteUdfFunctionWithOptions(string namespace_, string functionName, DeleteUdfFunctionRequest request, DeleteUdfFunctionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClassName))
            {
                query["className"] = request.ClassName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UdfArtifactName))
            {
                query["udfArtifactName"] = request.UdfArtifactName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteUdfFunction",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/udfartifacts/function/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(functionName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteUdfFunctionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a registered custom function.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a registered custom function.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteUdfFunctionRequest
        /// </param>
        /// <param name="headers">
        /// DeleteUdfFunctionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteUdfFunctionResponse
        /// </returns>
        public async Task<DeleteUdfFunctionResponse> DeleteUdfFunctionWithOptionsAsync(string namespace_, string functionName, DeleteUdfFunctionRequest request, DeleteUdfFunctionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClassName))
            {
                query["className"] = request.ClassName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UdfArtifactName))
            {
                query["udfArtifactName"] = request.UdfArtifactName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteUdfFunction",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/udfartifacts/function/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(functionName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteUdfFunctionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a registered custom function.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a registered custom function.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteUdfFunctionRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteUdfFunctionResponse
        /// </returns>
        public DeleteUdfFunctionResponse DeleteUdfFunction(string namespace_, string functionName, DeleteUdfFunctionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteUdfFunctionHeaders headers = new DeleteUdfFunctionHeaders();
            return DeleteUdfFunctionWithOptions(namespace_, functionName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a registered custom function.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a registered custom function.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// DeleteUdfFunctionRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteUdfFunctionResponse
        /// </returns>
        public async Task<DeleteUdfFunctionResponse> DeleteUdfFunctionAsync(string namespace_, string functionName, DeleteUdfFunctionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteUdfFunctionHeaders headers = new DeleteUdfFunctionHeaders();
            return await DeleteUdfFunctionWithOptionsAsync(namespace_, functionName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a variable.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a variable.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteVariableHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteVariableResponse
        /// </returns>
        public DeleteVariableResponse DeleteVariableWithOptions(string namespace_, string name, DeleteVariableHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteVariable",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/variables/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteVariableResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a variable.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a variable.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// DeleteVariableHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteVariableResponse
        /// </returns>
        public async Task<DeleteVariableResponse> DeleteVariableWithOptionsAsync(string namespace_, string name, DeleteVariableHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteVariable",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/variables/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteVariableResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a variable.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a variable.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteVariableResponse
        /// </returns>
        public DeleteVariableResponse DeleteVariable(string namespace_, string name)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteVariableHeaders headers = new DeleteVariableHeaders();
            return DeleteVariableWithOptions(namespace_, name, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a variable.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deletes a variable.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// DeleteVariableResponse
        /// </returns>
        public async Task<DeleteVariableResponse> DeleteVariableAsync(string namespace_, string name)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeleteVariableHeaders headers = new DeleteVariableHeaders();
            return await DeleteVariableWithOptionsAsync(namespace_, name, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deploys an SQL job draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deploys an SQL job draft.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// DeployDeploymentDraftAsyncRequest
        /// </param>
        /// <param name="headers">
        /// DeployDeploymentDraftAsyncHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeployDeploymentDraftAsyncResponse
        /// </returns>
        public DeployDeploymentDraftAsyncResponse DeployDeploymentDraftAsyncWithOptions(string namespace_, DeployDeploymentDraftAsyncRequest request, DeployDeploymentDraftAsyncHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeployDeploymentDraftAsync",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/async-deploy",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeployDeploymentDraftAsyncResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deploys an SQL job draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deploys an SQL job draft.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// DeployDeploymentDraftAsyncRequest
        /// </param>
        /// <param name="headers">
        /// DeployDeploymentDraftAsyncHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeployDeploymentDraftAsyncResponse
        /// </returns>
        public async Task<DeployDeploymentDraftAsyncResponse> DeployDeploymentDraftAsyncWithOptionsAsync(string namespace_, DeployDeploymentDraftAsyncRequest request, DeployDeploymentDraftAsyncHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeployDeploymentDraftAsync",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/async-deploy",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeployDeploymentDraftAsyncResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deploys an SQL job draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deploys an SQL job draft.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// DeployDeploymentDraftAsyncRequest
        /// </param>
        /// 
        /// <returns>
        /// DeployDeploymentDraftAsyncResponse
        /// </returns>
        public DeployDeploymentDraftAsyncResponse DeployDeploymentDraftAsync(string namespace_, DeployDeploymentDraftAsyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeployDeploymentDraftAsyncHeaders headers = new DeployDeploymentDraftAsyncHeaders();
            return DeployDeploymentDraftAsyncWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deploys an SQL job draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Deploys an SQL job draft.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// DeployDeploymentDraftAsyncRequest
        /// </param>
        /// 
        /// <returns>
        /// DeployDeploymentDraftAsyncResponse
        /// </returns>
        public async Task<DeployDeploymentDraftAsyncResponse> DeployDeploymentDraftAsyncAsync(string namespace_, DeployDeploymentDraftAsyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            DeployDeploymentDraftAsyncHeaders headers = new DeployDeploymentDraftAsyncHeaders();
            return await DeployDeploymentDraftAsyncWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes metadata-related SQL statements. Only DDL and DML statements are supported. DQL statements are not supported.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Executes metadata-related SQL statements. Only DDL and DML statements are supported. DQL statements are not supported.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ExecuteSqlStatementRequest
        /// </param>
        /// <param name="headers">
        /// ExecuteSqlStatementHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ExecuteSqlStatementResponse
        /// </returns>
        public ExecuteSqlStatementResponse ExecuteSqlStatementWithOptions(string namespace_, ExecuteSqlStatementRequest request, ExecuteSqlStatementHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ExecuteSqlStatement",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-statement/execute",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ExecuteSqlStatementResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes metadata-related SQL statements. Only DDL and DML statements are supported. DQL statements are not supported.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Executes metadata-related SQL statements. Only DDL and DML statements are supported. DQL statements are not supported.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ExecuteSqlStatementRequest
        /// </param>
        /// <param name="headers">
        /// ExecuteSqlStatementHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ExecuteSqlStatementResponse
        /// </returns>
        public async Task<ExecuteSqlStatementResponse> ExecuteSqlStatementWithOptionsAsync(string namespace_, ExecuteSqlStatementRequest request, ExecuteSqlStatementHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ExecuteSqlStatement",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-statement/execute",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ExecuteSqlStatementResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes metadata-related SQL statements. Only DDL and DML statements are supported. DQL statements are not supported.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Executes metadata-related SQL statements. Only DDL and DML statements are supported. DQL statements are not supported.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ExecuteSqlStatementRequest
        /// </param>
        /// 
        /// <returns>
        /// ExecuteSqlStatementResponse
        /// </returns>
        public ExecuteSqlStatementResponse ExecuteSqlStatement(string namespace_, ExecuteSqlStatementRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ExecuteSqlStatementHeaders headers = new ExecuteSqlStatementHeaders();
            return ExecuteSqlStatementWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes metadata-related SQL statements. Only DDL and DML statements are supported. DQL statements are not supported.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Executes metadata-related SQL statements. Only DDL and DML statements are supported. DQL statements are not supported.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ExecuteSqlStatementRequest
        /// </param>
        /// 
        /// <returns>
        /// ExecuteSqlStatementResponse
        /// </returns>
        public async Task<ExecuteSqlStatementResponse> ExecuteSqlStatementAsync(string namespace_, ExecuteSqlStatementRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ExecuteSqlStatementHeaders headers = new ExecuteSqlStatementHeaders();
            return await ExecuteSqlStatementWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the execution results of SQL data queries submitted on the platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the execution results of SQL data queries submitted on the platform.
        /// Before calling this operation, prepare the query script and its execution record. First, prepare a folder. You can call CreateFolder to create a folder. The Folder.folderId parameter in the response is the folder ID. Then, call CreateSqlFile to create a query script. Set parentId to the folder ID, sessionClusterName to the name of the session cluster where the query script runs, and sqlScript to the script content. Obtain the query script ID from the SqlFile.sqlFileId parameter in the response. Next, call StartSqlExecution to submit the execution task. Use the StartSqlExecutionResult.sqlExecutionId parameter returned by StartSqlExecution as the path parameter for this operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// FetchSqlExecutionResultRequest
        /// </param>
        /// <param name="headers">
        /// FetchSqlExecutionResultHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FetchSqlExecutionResultResponse
        /// </returns>
        public FetchSqlExecutionResultResponse FetchSqlExecutionResultWithOptions(string namespace_, string sqlExecutionId, FetchSqlExecutionResultRequest request, FetchSqlExecutionResultHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "FetchSqlExecutionResult",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-execution/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sqlExecutionId) + "%3AfetchSqlExecutionResult",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<FetchSqlExecutionResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the execution results of SQL data queries submitted on the platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the execution results of SQL data queries submitted on the platform.
        /// Before calling this operation, prepare the query script and its execution record. First, prepare a folder. You can call CreateFolder to create a folder. The Folder.folderId parameter in the response is the folder ID. Then, call CreateSqlFile to create a query script. Set parentId to the folder ID, sessionClusterName to the name of the session cluster where the query script runs, and sqlScript to the script content. Obtain the query script ID from the SqlFile.sqlFileId parameter in the response. Next, call StartSqlExecution to submit the execution task. Use the StartSqlExecutionResult.sqlExecutionId parameter returned by StartSqlExecution as the path parameter for this operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// FetchSqlExecutionResultRequest
        /// </param>
        /// <param name="headers">
        /// FetchSqlExecutionResultHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FetchSqlExecutionResultResponse
        /// </returns>
        public async Task<FetchSqlExecutionResultResponse> FetchSqlExecutionResultWithOptionsAsync(string namespace_, string sqlExecutionId, FetchSqlExecutionResultRequest request, FetchSqlExecutionResultHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "FetchSqlExecutionResult",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-execution/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sqlExecutionId) + "%3AfetchSqlExecutionResult",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<FetchSqlExecutionResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the execution results of SQL data queries submitted on the platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the execution results of SQL data queries submitted on the platform.
        /// Before calling this operation, prepare the query script and its execution record. First, prepare a folder. You can call CreateFolder to create a folder. The Folder.folderId parameter in the response is the folder ID. Then, call CreateSqlFile to create a query script. Set parentId to the folder ID, sessionClusterName to the name of the session cluster where the query script runs, and sqlScript to the script content. Obtain the query script ID from the SqlFile.sqlFileId parameter in the response. Next, call StartSqlExecution to submit the execution task. Use the StartSqlExecutionResult.sqlExecutionId parameter returned by StartSqlExecution as the path parameter for this operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// FetchSqlExecutionResultRequest
        /// </param>
        /// 
        /// <returns>
        /// FetchSqlExecutionResultResponse
        /// </returns>
        public FetchSqlExecutionResultResponse FetchSqlExecutionResult(string namespace_, string sqlExecutionId, FetchSqlExecutionResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            FetchSqlExecutionResultHeaders headers = new FetchSqlExecutionResultHeaders();
            return FetchSqlExecutionResultWithOptions(namespace_, sqlExecutionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the execution results of SQL data queries submitted on the platform.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the execution results of SQL data queries submitted on the platform.
        /// Before calling this operation, prepare the query script and its execution record. First, prepare a folder. You can call CreateFolder to create a folder. The Folder.folderId parameter in the response is the folder ID. Then, call CreateSqlFile to create a query script. Set parentId to the folder ID, sessionClusterName to the name of the session cluster where the query script runs, and sqlScript to the script content. Obtain the query script ID from the SqlFile.sqlFileId parameter in the response. Next, call StartSqlExecution to submit the execution task. Use the StartSqlExecutionResult.sqlExecutionId parameter returned by StartSqlExecution as the path parameter for this operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// FetchSqlExecutionResultRequest
        /// </param>
        /// 
        /// <returns>
        /// FetchSqlExecutionResultResponse
        /// </returns>
        public async Task<FetchSqlExecutionResultResponse> FetchSqlExecutionResultAsync(string namespace_, string sqlExecutionId, FetchSqlExecutionResultRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            FetchSqlExecutionResultHeaders headers = new FetchSqlExecutionResultHeaders();
            return await FetchSqlExecutionResultWithOptionsAsync(namespace_, sqlExecutionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>获取调试结果</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// FetchSqlPreviewResultsRequest
        /// </param>
        /// <param name="headers">
        /// FetchSqlPreviewResultsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FetchSqlPreviewResultsResponse
        /// </returns>
        public FetchSqlPreviewResultsResponse FetchSqlPreviewResultsWithOptions(string namespace_, FetchSqlPreviewResultsRequest request, FetchSqlPreviewResultsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QueryId))
            {
                query["queryId"] = request.QueryId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionClusterName))
            {
                query["sessionClusterName"] = request.SessionClusterName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["sessionId"] = request.SessionId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "FetchSqlPreviewResults",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-preview/fetchResults",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<FetchSqlPreviewResultsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>获取调试结果</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// FetchSqlPreviewResultsRequest
        /// </param>
        /// <param name="headers">
        /// FetchSqlPreviewResultsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FetchSqlPreviewResultsResponse
        /// </returns>
        public async Task<FetchSqlPreviewResultsResponse> FetchSqlPreviewResultsWithOptionsAsync(string namespace_, FetchSqlPreviewResultsRequest request, FetchSqlPreviewResultsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QueryId))
            {
                query["queryId"] = request.QueryId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionClusterName))
            {
                query["sessionClusterName"] = request.SessionClusterName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionId))
            {
                query["sessionId"] = request.SessionId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "FetchSqlPreviewResults",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-preview/fetchResults",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<FetchSqlPreviewResultsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>获取调试结果</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// FetchSqlPreviewResultsRequest
        /// </param>
        /// 
        /// <returns>
        /// FetchSqlPreviewResultsResponse
        /// </returns>
        public FetchSqlPreviewResultsResponse FetchSqlPreviewResults(string namespace_, FetchSqlPreviewResultsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            FetchSqlPreviewResultsHeaders headers = new FetchSqlPreviewResultsHeaders();
            return FetchSqlPreviewResultsWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>获取调试结果</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// FetchSqlPreviewResultsRequest
        /// </param>
        /// 
        /// <returns>
        /// FetchSqlPreviewResultsResponse
        /// </returns>
        public async Task<FetchSqlPreviewResultsResponse> FetchSqlPreviewResultsAsync(string namespace_, FetchSqlPreviewResultsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            FetchSqlPreviewResultsHeaders headers = new FetchSqlPreviewResultsHeaders();
            return await FetchSqlPreviewResultsWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about session clusters or running jobs through the Flink REST API. Note that this operation only supports retrieving information and does not support operating or managing session clusters and jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can call this operation to retrieve information about session clusters or running jobs through the Flink REST API. Note that this operation only supports retrieving information and does not support operating or managing session clusters and jobs.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// FlinkApiProxyRequest
        /// </param>
        /// <param name="headers">
        /// FlinkApiProxyHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FlinkApiProxyResponse
        /// </returns>
        public FlinkApiProxyResponse FlinkApiProxyWithOptions(FlinkApiProxyRequest request, FlinkApiProxyHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FlinkApiPath))
            {
                query["flinkApiPath"] = request.FlinkApiPath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Namespace))
            {
                query["namespace"] = request.Namespace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["resourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["resourceType"] = request.ResourceType;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "FlinkApiProxy",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/flink-ui/v2/proxy",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<FlinkApiProxyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about session clusters or running jobs through the Flink REST API. Note that this operation only supports retrieving information and does not support operating or managing session clusters and jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can call this operation to retrieve information about session clusters or running jobs through the Flink REST API. Note that this operation only supports retrieving information and does not support operating or managing session clusters and jobs.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// FlinkApiProxyRequest
        /// </param>
        /// <param name="headers">
        /// FlinkApiProxyHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// FlinkApiProxyResponse
        /// </returns>
        public async Task<FlinkApiProxyResponse> FlinkApiProxyWithOptionsAsync(FlinkApiProxyRequest request, FlinkApiProxyHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FlinkApiPath))
            {
                query["flinkApiPath"] = request.FlinkApiPath;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Namespace))
            {
                query["namespace"] = request.Namespace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceId))
            {
                query["resourceId"] = request.ResourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResourceType))
            {
                query["resourceType"] = request.ResourceType;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "FlinkApiProxy",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/flink-ui/v2/proxy",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<FlinkApiProxyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about session clusters or running jobs through the Flink REST API. Note that this operation only supports retrieving information and does not support operating or managing session clusters and jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can call this operation to retrieve information about session clusters or running jobs through the Flink REST API. Note that this operation only supports retrieving information and does not support operating or managing session clusters and jobs.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// FlinkApiProxyRequest
        /// </param>
        /// 
        /// <returns>
        /// FlinkApiProxyResponse
        /// </returns>
        public FlinkApiProxyResponse FlinkApiProxy(FlinkApiProxyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            FlinkApiProxyHeaders headers = new FlinkApiProxyHeaders();
            return FlinkApiProxyWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about session clusters or running jobs through the Flink REST API. Note that this operation only supports retrieving information and does not support operating or managing session clusters and jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>You can call this operation to retrieve information about session clusters or running jobs through the Flink REST API. Note that this operation only supports retrieving information and does not support operating or managing session clusters and jobs.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// FlinkApiProxyRequest
        /// </param>
        /// 
        /// <returns>
        /// FlinkApiProxyResponse
        /// </returns>
        public async Task<FlinkApiProxyResponse> FlinkApiProxyAsync(FlinkApiProxyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            FlinkApiProxyHeaders headers = new FlinkApiProxyHeaders();
            return await FlinkApiProxyWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous ticket to generate a resource plan and returns an asynchronous ticket ID for querying the ticket result.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits an asynchronous ticket to generate a resource plan and returns an asynchronous ticket ID for querying the ticket result.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and make direct calls, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateResourcePlanWithFlinkConfAsyncRequest
        /// </param>
        /// <param name="headers">
        /// GenerateResourcePlanWithFlinkConfAsyncHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GenerateResourcePlanWithFlinkConfAsyncResponse
        /// </returns>
        public GenerateResourcePlanWithFlinkConfAsyncResponse GenerateResourcePlanWithFlinkConfAsyncWithOptions(string namespace_, string deploymentId, GenerateResourcePlanWithFlinkConfAsyncRequest request, GenerateResourcePlanWithFlinkConfAsyncHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GenerateResourcePlanWithFlinkConfAsync",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId) + "/resource-plan%3AasyncGenerate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GenerateResourcePlanWithFlinkConfAsyncResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous ticket to generate a resource plan and returns an asynchronous ticket ID for querying the ticket result.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits an asynchronous ticket to generate a resource plan and returns an asynchronous ticket ID for querying the ticket result.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and make direct calls, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateResourcePlanWithFlinkConfAsyncRequest
        /// </param>
        /// <param name="headers">
        /// GenerateResourcePlanWithFlinkConfAsyncHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GenerateResourcePlanWithFlinkConfAsyncResponse
        /// </returns>
        public async Task<GenerateResourcePlanWithFlinkConfAsyncResponse> GenerateResourcePlanWithFlinkConfAsyncWithOptionsAsync(string namespace_, string deploymentId, GenerateResourcePlanWithFlinkConfAsyncRequest request, GenerateResourcePlanWithFlinkConfAsyncHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GenerateResourcePlanWithFlinkConfAsync",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId) + "/resource-plan%3AasyncGenerate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GenerateResourcePlanWithFlinkConfAsyncResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous ticket to generate a resource plan and returns an asynchronous ticket ID for querying the ticket result.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits an asynchronous ticket to generate a resource plan and returns an asynchronous ticket ID for querying the ticket result.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and make direct calls, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateResourcePlanWithFlinkConfAsyncRequest
        /// </param>
        /// 
        /// <returns>
        /// GenerateResourcePlanWithFlinkConfAsyncResponse
        /// </returns>
        public GenerateResourcePlanWithFlinkConfAsyncResponse GenerateResourcePlanWithFlinkConfAsync(string namespace_, string deploymentId, GenerateResourcePlanWithFlinkConfAsyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GenerateResourcePlanWithFlinkConfAsyncHeaders headers = new GenerateResourcePlanWithFlinkConfAsyncHeaders();
            return GenerateResourcePlanWithFlinkConfAsyncWithOptions(namespace_, deploymentId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Submits an asynchronous ticket to generate a resource plan and returns an asynchronous ticket ID for querying the ticket result.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Submits an asynchronous ticket to generate a resource plan and returns an asynchronous ticket ID for querying the ticket result.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and make direct calls, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GenerateResourcePlanWithFlinkConfAsyncRequest
        /// </param>
        /// 
        /// <returns>
        /// GenerateResourcePlanWithFlinkConfAsyncResponse
        /// </returns>
        public async Task<GenerateResourcePlanWithFlinkConfAsyncResponse> GenerateResourcePlanWithFlinkConfAsyncAsync(string namespace_, string deploymentId, GenerateResourcePlanWithFlinkConfAsyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GenerateResourcePlanWithFlinkConfAsyncHeaders headers = new GenerateResourcePlanWithFlinkConfAsyncHeaders();
            return await GenerateResourcePlanWithFlinkConfAsyncWithOptionsAsync(namespace_, deploymentId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the execution plan of an application.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAppliedScheduledPlanRequest
        /// </param>
        /// <param name="headers">
        /// GetAppliedScheduledPlanHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAppliedScheduledPlanResponse
        /// </returns>
        public GetAppliedScheduledPlanResponse GetAppliedScheduledPlanWithOptions(string namespace_, GetAppliedScheduledPlanRequest request, GetAppliedScheduledPlanHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentId))
            {
                query["deploymentId"] = request.DeploymentId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAppliedScheduledPlan",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/scheduled-plans%3AgetExecutedScheduledPlan",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAppliedScheduledPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the execution plan of an application.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAppliedScheduledPlanRequest
        /// </param>
        /// <param name="headers">
        /// GetAppliedScheduledPlanHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAppliedScheduledPlanResponse
        /// </returns>
        public async Task<GetAppliedScheduledPlanResponse> GetAppliedScheduledPlanWithOptionsAsync(string namespace_, GetAppliedScheduledPlanRequest request, GetAppliedScheduledPlanHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentId))
            {
                query["deploymentId"] = request.DeploymentId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAppliedScheduledPlan",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/scheduled-plans%3AgetExecutedScheduledPlan",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAppliedScheduledPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the execution plan of an application.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAppliedScheduledPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAppliedScheduledPlanResponse
        /// </returns>
        public GetAppliedScheduledPlanResponse GetAppliedScheduledPlan(string namespace_, GetAppliedScheduledPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetAppliedScheduledPlanHeaders headers = new GetAppliedScheduledPlanHeaders();
            return GetAppliedScheduledPlanWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the execution plan of an application.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAppliedScheduledPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAppliedScheduledPlanResponse
        /// </returns>
        public async Task<GetAppliedScheduledPlanResponse> GetAppliedScheduledPlanAsync(string namespace_, GetAppliedScheduledPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetAppliedScheduledPlanHeaders headers = new GetAppliedScheduledPlanHeaders();
            return await GetAppliedScheduledPlanWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the Autopilot tuning configuration.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAutopilotPolicyRequest
        /// </param>
        /// <param name="headers">
        /// GetAutopilotPolicyHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAutopilotPolicyResponse
        /// </returns>
        public GetAutopilotPolicyResponse GetAutopilotPolicyWithOptions(string namespace_, string deploymentId, GetAutopilotPolicyRequest request, GetAutopilotPolicyHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAutopilotPolicy",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId) + "/autopilotpolicy-describe",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAutopilotPolicyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the Autopilot tuning configuration.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAutopilotPolicyRequest
        /// </param>
        /// <param name="headers">
        /// GetAutopilotPolicyHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetAutopilotPolicyResponse
        /// </returns>
        public async Task<GetAutopilotPolicyResponse> GetAutopilotPolicyWithOptionsAsync(string namespace_, string deploymentId, GetAutopilotPolicyRequest request, GetAutopilotPolicyHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetAutopilotPolicy",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId) + "/autopilotpolicy-describe",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetAutopilotPolicyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the Autopilot tuning configuration.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAutopilotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAutopilotPolicyResponse
        /// </returns>
        public GetAutopilotPolicyResponse GetAutopilotPolicy(string namespace_, string deploymentId, GetAutopilotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetAutopilotPolicyHeaders headers = new GetAutopilotPolicyHeaders();
            return GetAutopilotPolicyWithOptions(namespace_, deploymentId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the Autopilot tuning configuration.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetAutopilotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// GetAutopilotPolicyResponse
        /// </returns>
        public async Task<GetAutopilotPolicyResponse> GetAutopilotPolicyAsync(string namespace_, string deploymentId, GetAutopilotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetAutopilotPolicyHeaders headers = new GetAutopilotPolicyHeaders();
            return await GetAutopilotPolicyWithOptionsAsync(namespace_, deploymentId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified catalog or all catalogs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a specified catalog or all catalogs.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetCatalogsRequest
        /// </param>
        /// <param name="headers">
        /// GetCatalogsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCatalogsResponse
        /// </returns>
        public GetCatalogsResponse GetCatalogsWithOptions(string namespace_, GetCatalogsRequest request, GetCatalogsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CatalogName))
            {
                query["catalogName"] = request.CatalogName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCatalogs",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/catalogs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCatalogsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified catalog or all catalogs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a specified catalog or all catalogs.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetCatalogsRequest
        /// </param>
        /// <param name="headers">
        /// GetCatalogsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetCatalogsResponse
        /// </returns>
        public async Task<GetCatalogsResponse> GetCatalogsWithOptionsAsync(string namespace_, GetCatalogsRequest request, GetCatalogsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CatalogName))
            {
                query["catalogName"] = request.CatalogName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetCatalogs",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/catalogs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetCatalogsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified catalog or all catalogs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a specified catalog or all catalogs.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetCatalogsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCatalogsResponse
        /// </returns>
        public GetCatalogsResponse GetCatalogs(string namespace_, GetCatalogsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetCatalogsHeaders headers = new GetCatalogsHeaders();
            return GetCatalogsWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a specified catalog or all catalogs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a specified catalog or all catalogs.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetCatalogsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetCatalogsResponse
        /// </returns>
        public async Task<GetCatalogsResponse> GetCatalogsAsync(string namespace_, GetCatalogsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetCatalogsHeaders headers = new GetCatalogsHeaders();
            return await GetCatalogsWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information of databases in a specified catalog or lists all databases.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the information of databases in a specified catalog or lists all databases.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this API in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the API client to make direct calls, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDatabasesRequest
        /// </param>
        /// <param name="headers">
        /// GetDatabasesHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDatabasesResponse
        /// </returns>
        public GetDatabasesResponse GetDatabasesWithOptions(string namespace_, string catalogName, GetDatabasesRequest request, GetDatabasesHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatabaseName))
            {
                query["databaseName"] = request.DatabaseName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDatabases",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/catalogs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(catalogName) + "/databases",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDatabasesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information of databases in a specified catalog or lists all databases.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the information of databases in a specified catalog or lists all databases.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this API in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the API client to make direct calls, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDatabasesRequest
        /// </param>
        /// <param name="headers">
        /// GetDatabasesHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDatabasesResponse
        /// </returns>
        public async Task<GetDatabasesResponse> GetDatabasesWithOptionsAsync(string namespace_, string catalogName, GetDatabasesRequest request, GetDatabasesHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatabaseName))
            {
                query["databaseName"] = request.DatabaseName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDatabases",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/catalogs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(catalogName) + "/databases",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDatabasesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information of databases in a specified catalog or lists all databases.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the information of databases in a specified catalog or lists all databases.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this API in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the API client to make direct calls, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDatabasesRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDatabasesResponse
        /// </returns>
        public GetDatabasesResponse GetDatabases(string namespace_, string catalogName, GetDatabasesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDatabasesHeaders headers = new GetDatabasesHeaders();
            return GetDatabasesWithOptions(namespace_, catalogName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information of databases in a specified catalog or lists all databases.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the information of databases in a specified catalog or lists all databases.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this API in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the API client to make direct calls, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDatabasesRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDatabasesResponse
        /// </returns>
        public async Task<GetDatabasesResponse> GetDatabasesAsync(string namespace_, string catalogName, GetDatabasesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDatabasesHeaders headers = new GetDatabasesHeaders();
            return await GetDatabasesWithOptionsAsync(namespace_, catalogName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the deployment result of a job draft based on the ID of the asynchronous ticket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the deployment result of a job draft based on the ID of the asynchronous ticket.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetDeployDeploymentDraftResultHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDeployDeploymentDraftResultResponse
        /// </returns>
        public GetDeployDeploymentDraftResultResponse GetDeployDeploymentDraftResultWithOptions(string namespace_, string ticketId, GetDeployDeploymentDraftResultHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDeployDeploymentDraftResult",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/tickets/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(ticketId) + "/async-deploy",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDeployDeploymentDraftResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the deployment result of a job draft based on the ID of the asynchronous ticket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the deployment result of a job draft based on the ID of the asynchronous ticket.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetDeployDeploymentDraftResultHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDeployDeploymentDraftResultResponse
        /// </returns>
        public async Task<GetDeployDeploymentDraftResultResponse> GetDeployDeploymentDraftResultWithOptionsAsync(string namespace_, string ticketId, GetDeployDeploymentDraftResultHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDeployDeploymentDraftResult",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/tickets/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(ticketId) + "/async-deploy",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDeployDeploymentDraftResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the deployment result of a job draft based on the ID of the asynchronous ticket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the deployment result of a job draft based on the ID of the asynchronous ticket.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetDeployDeploymentDraftResultResponse
        /// </returns>
        public GetDeployDeploymentDraftResultResponse GetDeployDeploymentDraftResult(string namespace_, string ticketId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDeployDeploymentDraftResultHeaders headers = new GetDeployDeploymentDraftResultHeaders();
            return GetDeployDeploymentDraftResultWithOptions(namespace_, ticketId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the deployment result of a job draft based on the ID of the asynchronous ticket.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the deployment result of a job draft based on the ID of the asynchronous ticket.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetDeployDeploymentDraftResultResponse
        /// </returns>
        public async Task<GetDeployDeploymentDraftResultResponse> GetDeployDeploymentDraftResultAsync(string namespace_, string ticketId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDeployDeploymentDraftResultHeaders headers = new GetDeployDeploymentDraftResultHeaders();
            return await GetDeployDeploymentDraftResultWithOptionsAsync(namespace_, ticketId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetDeploymentHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentResponse
        /// </returns>
        public GetDeploymentResponse GetDeploymentWithOptions(string namespace_, string deploymentId, GetDeploymentHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDeployment",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDeploymentResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetDeploymentHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentResponse
        /// </returns>
        public async Task<GetDeploymentResponse> GetDeploymentWithOptionsAsync(string namespace_, string deploymentId, GetDeploymentHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDeployment",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDeploymentResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetDeploymentResponse
        /// </returns>
        public GetDeploymentResponse GetDeployment(string namespace_, string deploymentId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDeploymentHeaders headers = new GetDeploymentHeaders();
            return GetDeploymentWithOptions(namespace_, deploymentId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetDeploymentResponse
        /// </returns>
        public async Task<GetDeploymentResponse> GetDeploymentAsync(string namespace_, string deploymentId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDeploymentHeaders headers = new GetDeploymentHeaders();
            return await GetDeploymentWithOptionsAsync(namespace_, deploymentId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an SQL job draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of an SQL job draft.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the API client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetDeploymentDraftHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentDraftResponse
        /// </returns>
        public GetDeploymentDraftResponse GetDeploymentDraftWithOptions(string namespace_, string deploymentDraftId, GetDeploymentDraftHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDeploymentDraft",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentDraftId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDeploymentDraftResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an SQL job draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of an SQL job draft.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the API client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetDeploymentDraftHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentDraftResponse
        /// </returns>
        public async Task<GetDeploymentDraftResponse> GetDeploymentDraftWithOptionsAsync(string namespace_, string deploymentDraftId, GetDeploymentDraftHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDeploymentDraft",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentDraftId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDeploymentDraftResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an SQL job draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of an SQL job draft.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the API client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetDeploymentDraftResponse
        /// </returns>
        public GetDeploymentDraftResponse GetDeploymentDraft(string namespace_, string deploymentDraftId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDeploymentDraftHeaders headers = new GetDeploymentDraftHeaders();
            return GetDeploymentDraftWithOptions(namespace_, deploymentDraftId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an SQL job draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of an SQL job draft.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the API client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetDeploymentDraftResponse
        /// </returns>
        public async Task<GetDeploymentDraftResponse> GetDeploymentDraftAsync(string namespace_, string deploymentDraftId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDeploymentDraftHeaders headers = new GetDeploymentDraftHeaders();
            return await GetDeploymentDraftWithOptionsAsync(namespace_, deploymentDraftId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Acquires the edit lock for a job draft to prevent conflicts between console and API operations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call the API to edit a job draft, you must first acquire the edit lock to prevent conflicts between console operations and API operations.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentDraftLockRequest
        /// </param>
        /// <param name="headers">
        /// GetDeploymentDraftLockHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentDraftLockResponse
        /// </returns>
        public GetDeploymentDraftLockResponse GetDeploymentDraftLockWithOptions(string namespace_, GetDeploymentDraftLockRequest request, GetDeploymentDraftLockHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentDraftId))
            {
                query["deploymentDraftId"] = request.DeploymentDraftId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDeploymentDraftLock",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/getLock",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDeploymentDraftLockResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Acquires the edit lock for a job draft to prevent conflicts between console and API operations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call the API to edit a job draft, you must first acquire the edit lock to prevent conflicts between console operations and API operations.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentDraftLockRequest
        /// </param>
        /// <param name="headers">
        /// GetDeploymentDraftLockHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentDraftLockResponse
        /// </returns>
        public async Task<GetDeploymentDraftLockResponse> GetDeploymentDraftLockWithOptionsAsync(string namespace_, GetDeploymentDraftLockRequest request, GetDeploymentDraftLockHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentDraftId))
            {
                query["deploymentDraftId"] = request.DeploymentDraftId;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDeploymentDraftLock",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/getLock",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDeploymentDraftLockResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Acquires the edit lock for a job draft to prevent conflicts between console and API operations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call the API to edit a job draft, you must first acquire the edit lock to prevent conflicts between console operations and API operations.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentDraftLockRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentDraftLockResponse
        /// </returns>
        public GetDeploymentDraftLockResponse GetDeploymentDraftLock(string namespace_, GetDeploymentDraftLockRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDeploymentDraftLockHeaders headers = new GetDeploymentDraftLockHeaders();
            return GetDeploymentDraftLockWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Acquires the edit lock for a job draft to prevent conflicts between console and API operations.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>When you call the API to edit a job draft, you must first acquire the edit lock to prevent conflicts between console operations and API operations.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentDraftLockRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentDraftLockResponse
        /// </returns>
        public async Task<GetDeploymentDraftLockResponse> GetDeploymentDraftLockAsync(string namespace_, GetDeploymentDraftLockRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDeploymentDraftLockHeaders headers = new GetDeploymentDraftLockHeaders();
            return await GetDeploymentDraftLockWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list and details of deployed jobs on a node by specifying an IP address.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries associated deployed Flink jobs by using the source IP address and port or the destination IP address and port in a network connection.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentsByIpRequest
        /// </param>
        /// <param name="headers">
        /// GetDeploymentsByIpHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentsByIpResponse
        /// </returns>
        public GetDeploymentsByIpResponse GetDeploymentsByIpWithOptions(string namespace_, GetDeploymentsByIpRequest request, GetDeploymentsByIpHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstIp))
            {
                query["dstIp"] = request.DstIp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstPort))
            {
                query["dstPort"] = request.DstPort;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreJobSummary))
            {
                query["ignoreJobSummary"] = request.IgnoreJobSummary;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreResourceSetting))
            {
                query["ignoreResourceSetting"] = request.IgnoreResourceSetting;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcIp))
            {
                query["srcIp"] = request.SrcIp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcPort))
            {
                query["srcPort"] = request.SrcPort;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDeploymentsByIp",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/getDeployments/byIp",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDeploymentsByIpResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list and details of deployed jobs on a node by specifying an IP address.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries associated deployed Flink jobs by using the source IP address and port or the destination IP address and port in a network connection.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentsByIpRequest
        /// </param>
        /// <param name="headers">
        /// GetDeploymentsByIpHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentsByIpResponse
        /// </returns>
        public async Task<GetDeploymentsByIpResponse> GetDeploymentsByIpWithOptionsAsync(string namespace_, GetDeploymentsByIpRequest request, GetDeploymentsByIpHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstIp))
            {
                query["dstIp"] = request.DstIp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstPort))
            {
                query["dstPort"] = request.DstPort;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreJobSummary))
            {
                query["ignoreJobSummary"] = request.IgnoreJobSummary;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreResourceSetting))
            {
                query["ignoreResourceSetting"] = request.IgnoreResourceSetting;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcIp))
            {
                query["srcIp"] = request.SrcIp;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcPort))
            {
                query["srcPort"] = request.SrcPort;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDeploymentsByIp",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/getDeployments/byIp",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDeploymentsByIpResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list and details of deployed jobs on a node by specifying an IP address.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries associated deployed Flink jobs by using the source IP address and port or the destination IP address and port in a network connection.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentsByIpRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentsByIpResponse
        /// </returns>
        public GetDeploymentsByIpResponse GetDeploymentsByIp(string namespace_, GetDeploymentsByIpRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDeploymentsByIpHeaders headers = new GetDeploymentsByIpHeaders();
            return GetDeploymentsByIpWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list and details of deployed jobs on a node by specifying an IP address.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries associated deployed Flink jobs by using the source IP address and port or the destination IP address and port in a network connection.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentsByIpRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentsByIpResponse
        /// </returns>
        public async Task<GetDeploymentsByIpResponse> GetDeploymentsByIpAsync(string namespace_, GetDeploymentsByIpRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDeploymentsByIpHeaders headers = new GetDeploymentsByIpHeaders();
            return await GetDeploymentsByIpWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of deployed jobs and job information associated with specified labels.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries the list of deployed jobs and their details associated with specified job labels. It supports exact matching by labelKey and labelValue.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">officially encapsulated skill of the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent of the request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentsByLabelRequest
        /// </param>
        /// <param name="headers">
        /// GetDeploymentsByLabelHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentsByLabelResponse
        /// </returns>
        public GetDeploymentsByLabelResponse GetDeploymentsByLabelWithOptions(string namespace_, GetDeploymentsByLabelRequest request, GetDeploymentsByLabelHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreJobSummary))
            {
                query["ignoreJobSummary"] = request.IgnoreJobSummary;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreResourceSetting))
            {
                query["ignoreResourceSetting"] = request.IgnoreResourceSetting;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LabelKey))
            {
                query["labelKey"] = request.LabelKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LabelValue))
            {
                query["labelValue"] = request.LabelValue;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDeploymentsByLabel",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/getDeployments/byLabel",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDeploymentsByLabelResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of deployed jobs and job information associated with specified labels.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries the list of deployed jobs and their details associated with specified job labels. It supports exact matching by labelKey and labelValue.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">officially encapsulated skill of the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent of the request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentsByLabelRequest
        /// </param>
        /// <param name="headers">
        /// GetDeploymentsByLabelHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentsByLabelResponse
        /// </returns>
        public async Task<GetDeploymentsByLabelResponse> GetDeploymentsByLabelWithOptionsAsync(string namespace_, GetDeploymentsByLabelRequest request, GetDeploymentsByLabelHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreJobSummary))
            {
                query["ignoreJobSummary"] = request.IgnoreJobSummary;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreResourceSetting))
            {
                query["ignoreResourceSetting"] = request.IgnoreResourceSetting;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LabelKey))
            {
                query["labelKey"] = request.LabelKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LabelValue))
            {
                query["labelValue"] = request.LabelValue;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDeploymentsByLabel",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/getDeployments/byLabel",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDeploymentsByLabelResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of deployed jobs and job information associated with specified labels.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries the list of deployed jobs and their details associated with specified job labels. It supports exact matching by labelKey and labelValue.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">officially encapsulated skill of the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent of the request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentsByLabelRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentsByLabelResponse
        /// </returns>
        public GetDeploymentsByLabelResponse GetDeploymentsByLabel(string namespace_, GetDeploymentsByLabelRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDeploymentsByLabelHeaders headers = new GetDeploymentsByLabelHeaders();
            return GetDeploymentsByLabelWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of deployed jobs and job information associated with specified labels.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation queries the list of deployed jobs and their details associated with specified job labels. It supports exact matching by labelKey and labelValue.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">officially encapsulated skill of the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent of the request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentsByLabelRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentsByLabelResponse
        /// </returns>
        public async Task<GetDeploymentsByLabelResponse> GetDeploymentsByLabelAsync(string namespace_, GetDeploymentsByLabelRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDeploymentsByLabelHeaders headers = new GetDeploymentsByLabelHeaders();
            return await GetDeploymentsByLabelWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves deployed job instances that match a specified deployment name in a given workspace and project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves deployed job instances that match a specified deployment name in a given workspace and project.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentsByNameRequest
        /// </param>
        /// <param name="headers">
        /// GetDeploymentsByNameHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentsByNameResponse
        /// </returns>
        public GetDeploymentsByNameResponse GetDeploymentsByNameWithOptions(string namespace_, string deploymentName, GetDeploymentsByNameRequest request, GetDeploymentsByNameHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreJobSummary))
            {
                query["ignoreJobSummary"] = request.IgnoreJobSummary;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreResourceSetting))
            {
                query["ignoreResourceSetting"] = request.IgnoreResourceSetting;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDeploymentsByName",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/name/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDeploymentsByNameResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves deployed job instances that match a specified deployment name in a given workspace and project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves deployed job instances that match a specified deployment name in a given workspace and project.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentsByNameRequest
        /// </param>
        /// <param name="headers">
        /// GetDeploymentsByNameHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentsByNameResponse
        /// </returns>
        public async Task<GetDeploymentsByNameResponse> GetDeploymentsByNameWithOptionsAsync(string namespace_, string deploymentName, GetDeploymentsByNameRequest request, GetDeploymentsByNameHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreJobSummary))
            {
                query["ignoreJobSummary"] = request.IgnoreJobSummary;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IgnoreResourceSetting))
            {
                query["ignoreResourceSetting"] = request.IgnoreResourceSetting;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetDeploymentsByName",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/name/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetDeploymentsByNameResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves deployed job instances that match a specified deployment name in a given workspace and project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves deployed job instances that match a specified deployment name in a given workspace and project.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentsByNameRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentsByNameResponse
        /// </returns>
        public GetDeploymentsByNameResponse GetDeploymentsByName(string namespace_, string deploymentName, GetDeploymentsByNameRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDeploymentsByNameHeaders headers = new GetDeploymentsByNameHeaders();
            return GetDeploymentsByNameWithOptions(namespace_, deploymentName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves deployed job instances that match a specified deployment name in a given workspace and project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves deployed job instances that match a specified deployment name in a given workspace and project.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetDeploymentsByNameRequest
        /// </param>
        /// 
        /// <returns>
        /// GetDeploymentsByNameResponse
        /// </returns>
        public async Task<GetDeploymentsByNameResponse> GetDeploymentsByNameAsync(string namespace_, string deploymentName, GetDeploymentsByNameRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetDeploymentsByNameHeaders headers = new GetDeploymentsByNameHeaders();
            return await GetDeploymentsByNameWithOptionsAsync(namespace_, deploymentName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves run events.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves run events.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetEventsRequest
        /// </param>
        /// <param name="headers">
        /// GetEventsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetEventsResponse
        /// </returns>
        public GetEventsResponse GetEventsWithOptions(string namespace_, GetEventsRequest request, GetEventsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentId))
            {
                query["deploymentId"] = request.DeploymentId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentName))
            {
                query["deploymentName"] = request.DeploymentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetEvents",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/events",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetEventsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves run events.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves run events.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetEventsRequest
        /// </param>
        /// <param name="headers">
        /// GetEventsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetEventsResponse
        /// </returns>
        public async Task<GetEventsResponse> GetEventsWithOptionsAsync(string namespace_, GetEventsRequest request, GetEventsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentId))
            {
                query["deploymentId"] = request.DeploymentId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentName))
            {
                query["deploymentName"] = request.DeploymentName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetEvents",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/events",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetEventsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves run events.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves run events.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetEventsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetEventsResponse
        /// </returns>
        public GetEventsResponse GetEvents(string namespace_, GetEventsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetEventsHeaders headers = new GetEventsHeaders();
            return GetEventsWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves run events.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves run events.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetEventsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetEventsResponse
        /// </returns>
        public async Task<GetEventsResponse> GetEventsAsync(string namespace_, GetEventsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetEventsHeaders headers = new GetEventsHeaders();
            return await GetEventsWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a folder.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a folder.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetFolderRequest
        /// </param>
        /// <param name="headers">
        /// GetFolderHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetFolderResponse
        /// </returns>
        public GetFolderResponse GetFolderWithOptions(string namespace_, GetFolderRequest request, GetFolderHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FolderId))
            {
                query["folderId"] = request.FolderId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RootType))
            {
                query["rootType"] = request.RootType;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetFolder",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/folder",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetFolderResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a folder.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a folder.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetFolderRequest
        /// </param>
        /// <param name="headers">
        /// GetFolderHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetFolderResponse
        /// </returns>
        public async Task<GetFolderResponse> GetFolderWithOptionsAsync(string namespace_, GetFolderRequest request, GetFolderHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FolderId))
            {
                query["folderId"] = request.FolderId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RootType))
            {
                query["rootType"] = request.RootType;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetFolder",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/folder",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetFolderResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a folder.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a folder.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetFolderRequest
        /// </param>
        /// 
        /// <returns>
        /// GetFolderResponse
        /// </returns>
        public GetFolderResponse GetFolder(string namespace_, GetFolderRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetFolderHeaders headers = new GetFolderHeaders();
            return GetFolderWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a folder.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a folder.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetFolderRequest
        /// </param>
        /// 
        /// <returns>
        /// GetFolderResponse
        /// </returns>
        public async Task<GetFolderResponse> GetFolderAsync(string namespace_, GetFolderRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetFolderHeaders headers = new GetFolderHeaders();
            return await GetFolderWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the results of asynchronously generating fine-grained resources based on the asynchronous ticket ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the results of asynchronously generating fine-grained resources based on the asynchronous ticket ID.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetGenerateResourcePlanResultHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetGenerateResourcePlanResultResponse
        /// </returns>
        public GetGenerateResourcePlanResultResponse GetGenerateResourcePlanResultWithOptions(string namespace_, string ticketId, GetGenerateResourcePlanResultHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetGenerateResourcePlanResult",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/tickets/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(ticketId) + "/resource-plan%3AasyncGenerate",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetGenerateResourcePlanResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the results of asynchronously generating fine-grained resources based on the asynchronous ticket ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the results of asynchronously generating fine-grained resources based on the asynchronous ticket ID.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetGenerateResourcePlanResultHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetGenerateResourcePlanResultResponse
        /// </returns>
        public async Task<GetGenerateResourcePlanResultResponse> GetGenerateResourcePlanResultWithOptionsAsync(string namespace_, string ticketId, GetGenerateResourcePlanResultHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetGenerateResourcePlanResult",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/tickets/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(ticketId) + "/resource-plan%3AasyncGenerate",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetGenerateResourcePlanResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the results of asynchronously generating fine-grained resources based on the asynchronous ticket ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the results of asynchronously generating fine-grained resources based on the asynchronous ticket ID.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetGenerateResourcePlanResultResponse
        /// </returns>
        public GetGenerateResourcePlanResultResponse GetGenerateResourcePlanResult(string namespace_, string ticketId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetGenerateResourcePlanResultHeaders headers = new GetGenerateResourcePlanResultHeaders();
            return GetGenerateResourcePlanResultWithOptions(namespace_, ticketId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the results of asynchronously generating fine-grained resources based on the asynchronous ticket ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the results of asynchronously generating fine-grained resources based on the asynchronous ticket ID.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetGenerateResourcePlanResultResponse
        /// </returns>
        public async Task<GetGenerateResourcePlanResultResponse> GetGenerateResourcePlanResultAsync(string namespace_, string ticketId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetGenerateResourcePlanResultHeaders headers = new GetGenerateResourcePlanResultHeaders();
            return await GetGenerateResourcePlanResultWithOptionsAsync(namespace_, ticketId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the result of a dynamic update for a job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the result of a dynamic update for a job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetHotUpdateJobResultHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetHotUpdateJobResultResponse
        /// </returns>
        public GetHotUpdateJobResultResponse GetHotUpdateJobResultWithOptions(string namespace_, string jobHotUpdateId, GetHotUpdateJobResultHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetHotUpdateJobResult",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs/hot-updates/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobHotUpdateId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetHotUpdateJobResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the result of a dynamic update for a job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the result of a dynamic update for a job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetHotUpdateJobResultHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetHotUpdateJobResultResponse
        /// </returns>
        public async Task<GetHotUpdateJobResultResponse> GetHotUpdateJobResultWithOptionsAsync(string namespace_, string jobHotUpdateId, GetHotUpdateJobResultHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetHotUpdateJobResult",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs/hot-updates/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobHotUpdateId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetHotUpdateJobResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the result of a dynamic update for a job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the result of a dynamic update for a job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetHotUpdateJobResultResponse
        /// </returns>
        public GetHotUpdateJobResultResponse GetHotUpdateJobResult(string namespace_, string jobHotUpdateId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetHotUpdateJobResultHeaders headers = new GetHotUpdateJobResultHeaders();
            return GetHotUpdateJobResultWithOptions(namespace_, jobHotUpdateId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the result of a dynamic update for a job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the result of a dynamic update for a job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetHotUpdateJobResultResponse
        /// </returns>
        public async Task<GetHotUpdateJobResultResponse> GetHotUpdateJobResultAsync(string namespace_, string jobHotUpdateId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetHotUpdateJobResultHeaders headers = new GetHotUpdateJobResultHeaders();
            return await GetHotUpdateJobResultWithOptionsAsync(namespace_, jobHotUpdateId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetJobHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetJobResponse
        /// </returns>
        public GetJobResponse GetJobWithOptions(string namespace_, string jobId, GetJobHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetJob",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetJobHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetJobResponse
        /// </returns>
        public async Task<GetJobResponse> GetJobWithOptionsAsync(string namespace_, string jobId, GetJobHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetJob",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetJobResponse
        /// </returns>
        public GetJobResponse GetJob(string namespace_, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetJobHeaders headers = new GetJobHeaders();
            return GetJobWithOptions(namespace_, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetJobResponse
        /// </returns>
        public async Task<GetJobResponse> GetJobAsync(string namespace_, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetJobHeaders headers = new GetJobHeaders();
            return await GetJobWithOptionsAsync(namespace_, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Diagnoses a job and retrieves information about abnormal diagnostic items.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Diagnoses a job and retrieves information about abnormal diagnostic items.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-packaged skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetJobDiagnosisHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetJobDiagnosisResponse
        /// </returns>
        public GetJobDiagnosisResponse GetJobDiagnosisWithOptions(string namespace_, string deploymentId, string jobId, GetJobDiagnosisHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetJobDiagnosis",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId) + "/job-diagnoses/lite",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetJobDiagnosisResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Diagnoses a job and retrieves information about abnormal diagnostic items.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Diagnoses a job and retrieves information about abnormal diagnostic items.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-packaged skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetJobDiagnosisHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetJobDiagnosisResponse
        /// </returns>
        public async Task<GetJobDiagnosisResponse> GetJobDiagnosisWithOptionsAsync(string namespace_, string deploymentId, string jobId, GetJobDiagnosisHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetJobDiagnosis",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId) + "/job-diagnoses/lite",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetJobDiagnosisResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Diagnoses a job and retrieves information about abnormal diagnostic items.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Diagnoses a job and retrieves information about abnormal diagnostic items.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-packaged skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetJobDiagnosisResponse
        /// </returns>
        public GetJobDiagnosisResponse GetJobDiagnosis(string namespace_, string deploymentId, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetJobDiagnosisHeaders headers = new GetJobDiagnosisHeaders();
            return GetJobDiagnosisWithOptions(namespace_, deploymentId, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Diagnoses a job and retrieves information about abnormal diagnostic items.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Diagnoses a job and retrieves information about abnormal diagnostic items.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-packaged skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetJobDiagnosisResponse
        /// </returns>
        public async Task<GetJobDiagnosisResponse> GetJobDiagnosisAsync(string namespace_, string deploymentId, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetJobDiagnosisHeaders headers = new GetJobDiagnosisHeaders();
            return await GetJobDiagnosisWithOptionsAsync(namespace_, deploymentId, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the latest startup log of a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the latest startup log of a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate and call the OpenAPI client directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetLatestJobStartLogHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetLatestJobStartLogResponse
        /// </returns>
        public GetLatestJobStartLogResponse GetLatestJobStartLogWithOptions(string namespace_, string deploymentId, GetLatestJobStartLogHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetLatestJobStartLog",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId) + "/latest_jobmanager_start_log",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetLatestJobStartLogResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the latest startup log of a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the latest startup log of a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate and call the OpenAPI client directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetLatestJobStartLogHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetLatestJobStartLogResponse
        /// </returns>
        public async Task<GetLatestJobStartLogResponse> GetLatestJobStartLogWithOptionsAsync(string namespace_, string deploymentId, GetLatestJobStartLogHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetLatestJobStartLog",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId) + "/latest_jobmanager_start_log",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetLatestJobStartLogResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the latest startup log of a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the latest startup log of a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate and call the OpenAPI client directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetLatestJobStartLogResponse
        /// </returns>
        public GetLatestJobStartLogResponse GetLatestJobStartLog(string namespace_, string deploymentId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetLatestJobStartLogHeaders headers = new GetLatestJobStartLogHeaders();
            return GetLatestJobStartLogWithOptions(namespace_, deploymentId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the latest startup log of a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the latest startup log of a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate and call the OpenAPI client directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetLatestJobStartLogResponse
        /// </returns>
        public async Task<GetLatestJobStartLogResponse> GetLatestJobStartLogAsync(string namespace_, string deploymentId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetLatestJobStartLogHeaders headers = new GetLatestJobStartLogHeaders();
            return await GetLatestJobStartLogWithOptionsAsync(namespace_, deploymentId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the lineage information of jobs and data.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the lineage information of jobs and data.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLineageInfoRequest
        /// </param>
        /// <param name="headers">
        /// GetLineageInfoHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetLineageInfoResponse
        /// </returns>
        public GetLineageInfoResponse GetLineageInfoWithOptions(GetLineageInfoRequest request, GetLineageInfoHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetLineageInfo",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/meta/v2/lineage",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetLineageInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the lineage information of jobs and data.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the lineage information of jobs and data.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLineageInfoRequest
        /// </param>
        /// <param name="headers">
        /// GetLineageInfoHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetLineageInfoResponse
        /// </returns>
        public async Task<GetLineageInfoResponse> GetLineageInfoWithOptionsAsync(GetLineageInfoRequest request, GetLineageInfoHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetLineageInfo",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/meta/v2/lineage",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetLineageInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the lineage information of jobs and data.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the lineage information of jobs and data.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLineageInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// GetLineageInfoResponse
        /// </returns>
        public GetLineageInfoResponse GetLineageInfo(GetLineageInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetLineageInfoHeaders headers = new GetLineageInfoHeaders();
            return GetLineageInfoWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the lineage information of jobs and data.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the lineage information of jobs and data.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLineageInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// GetLineageInfoResponse
        /// </returns>
        public async Task<GetLineageInfoResponse> GetLineageInfoAsync(GetLineageInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetLineageInfoHeaders headers = new GetLineageInfoHeaders();
            return await GetLineageInfoWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of user authorization.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the member information of a project workspace.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetMemberHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMemberResponse
        /// </returns>
        public GetMemberResponse GetMemberWithOptions(string namespace_, string member, GetMemberHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMember",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/gateway/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/members/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(member),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMemberResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of user authorization.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the member information of a project workspace.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetMemberHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMemberResponse
        /// </returns>
        public async Task<GetMemberResponse> GetMemberWithOptionsAsync(string namespace_, string member, GetMemberHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMember",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/gateway/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/members/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(member),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMemberResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of user authorization.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the member information of a project workspace.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetMemberResponse
        /// </returns>
        public GetMemberResponse GetMember(string namespace_, string member)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetMemberHeaders headers = new GetMemberHeaders();
            return GetMemberWithOptions(namespace_, member, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of user authorization.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the member information of a project workspace.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetMemberResponse
        /// </returns>
        public async Task<GetMemberResponse> GetMemberAsync(string namespace_, string member)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetMemberHeaders headers = new GetMemberHeaders();
            return await GetMemberWithOptionsAsync(namespace_, member, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the inspection configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the inspection configuration.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPatrolConfigRequest
        /// </param>
        /// <param name="headers">
        /// GetPatrolConfigHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPatrolConfigResponse
        /// </returns>
        public GetPatrolConfigResponse GetPatrolConfigWithOptions(string namespace_, GetPatrolConfigRequest request, GetPatrolConfigHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetPatrolConfig",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/patrol-config",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPatrolConfigResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the inspection configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the inspection configuration.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPatrolConfigRequest
        /// </param>
        /// <param name="headers">
        /// GetPatrolConfigHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPatrolConfigResponse
        /// </returns>
        public async Task<GetPatrolConfigResponse> GetPatrolConfigWithOptionsAsync(string namespace_, GetPatrolConfigRequest request, GetPatrolConfigHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetPatrolConfig",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/patrol-config",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPatrolConfigResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the inspection configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the inspection configuration.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPatrolConfigRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPatrolConfigResponse
        /// </returns>
        public GetPatrolConfigResponse GetPatrolConfig(string namespace_, GetPatrolConfigRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetPatrolConfigHeaders headers = new GetPatrolConfigHeaders();
            return GetPatrolConfigWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the inspection configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the inspection configuration.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPatrolConfigRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPatrolConfigResponse
        /// </returns>
        public async Task<GetPatrolConfigResponse> GetPatrolConfigAsync(string namespace_, GetPatrolConfigRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetPatrolConfigHeaders headers = new GetPatrolConfigHeaders();
            return await GetPatrolConfigWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an inspection report.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of an inspection report.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPatrolReportDetailRequest
        /// </param>
        /// <param name="headers">
        /// GetPatrolReportDetailHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPatrolReportDetailResponse
        /// </returns>
        public GetPatrolReportDetailResponse GetPatrolReportDetailWithOptions(string namespace_, GetPatrolReportDetailRequest request, GetPatrolReportDetailHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Date))
            {
                query["date"] = request.Date;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportId))
            {
                query["reportId"] = request.ReportId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Timezone))
            {
                query["timezone"] = request.Timezone;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetPatrolReportDetail",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/patrol-reports/details",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPatrolReportDetailResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an inspection report.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of an inspection report.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPatrolReportDetailRequest
        /// </param>
        /// <param name="headers">
        /// GetPatrolReportDetailHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPatrolReportDetailResponse
        /// </returns>
        public async Task<GetPatrolReportDetailResponse> GetPatrolReportDetailWithOptionsAsync(string namespace_, GetPatrolReportDetailRequest request, GetPatrolReportDetailHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Date))
            {
                query["date"] = request.Date;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportId))
            {
                query["reportId"] = request.ReportId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Timezone))
            {
                query["timezone"] = request.Timezone;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetPatrolReportDetail",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/patrol-reports/details",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPatrolReportDetailResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an inspection report.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of an inspection report.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPatrolReportDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPatrolReportDetailResponse
        /// </returns>
        public GetPatrolReportDetailResponse GetPatrolReportDetail(string namespace_, GetPatrolReportDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetPatrolReportDetailHeaders headers = new GetPatrolReportDetailHeaders();
            return GetPatrolReportDetailWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of an inspection report.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of an inspection report.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetPatrolReportDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPatrolReportDetailResponse
        /// </returns>
        public async Task<GetPatrolReportDetailResponse> GetPatrolReportDetailAsync(string namespace_, GetPatrolReportDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetPatrolReportDetailHeaders headers = new GetPatrolReportDetailHeaders();
            return await GetPatrolReportDetailWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains a pre-signed URL for uploading files to Object Storage Service (OSS) and returns the storage path of the uploaded file. This operation is used to upload resource files such as custom JAR packages.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPreSignedUrlForPutObjectRequest
        /// </param>
        /// <param name="headers">
        /// GetPreSignedUrlForPutObjectHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPreSignedUrlForPutObjectResponse
        /// </returns>
        public GetPreSignedUrlForPutObjectResponse GetPreSignedUrlForPutObjectWithOptions(string namespace_, GetPreSignedUrlForPutObjectRequest request, GetPreSignedUrlForPutObjectHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileName))
            {
                query["fileName"] = request.FileName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetPreSignedUrlForPutObject",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/artifacts/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/getPreSignedUrlForPutObject",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPreSignedUrlForPutObjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains a pre-signed URL for uploading files to Object Storage Service (OSS) and returns the storage path of the uploaded file. This operation is used to upload resource files such as custom JAR packages.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPreSignedUrlForPutObjectRequest
        /// </param>
        /// <param name="headers">
        /// GetPreSignedUrlForPutObjectHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPreSignedUrlForPutObjectResponse
        /// </returns>
        public async Task<GetPreSignedUrlForPutObjectResponse> GetPreSignedUrlForPutObjectWithOptionsAsync(string namespace_, GetPreSignedUrlForPutObjectRequest request, GetPreSignedUrlForPutObjectHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FileName))
            {
                query["fileName"] = request.FileName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetPreSignedUrlForPutObject",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/artifacts/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/getPreSignedUrlForPutObject",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPreSignedUrlForPutObjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains a pre-signed URL for uploading files to Object Storage Service (OSS) and returns the storage path of the uploaded file. This operation is used to upload resource files such as custom JAR packages.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPreSignedUrlForPutObjectRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPreSignedUrlForPutObjectResponse
        /// </returns>
        public GetPreSignedUrlForPutObjectResponse GetPreSignedUrlForPutObject(string namespace_, GetPreSignedUrlForPutObjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetPreSignedUrlForPutObjectHeaders headers = new GetPreSignedUrlForPutObjectHeaders();
            return GetPreSignedUrlForPutObjectWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains a pre-signed URL for uploading files to Object Storage Service (OSS) and returns the storage path of the uploaded file. This operation is used to upload resource files such as custom JAR packages.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPreSignedUrlForPutObjectRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPreSignedUrlForPutObjectResponse
        /// </returns>
        public async Task<GetPreSignedUrlForPutObjectResponse> GetPreSignedUrlForPutObjectAsync(string namespace_, GetPreSignedUrlForPutObjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetPreSignedUrlForPutObjectHeaders headers = new GetPreSignedUrlForPutObjectHeaders();
            return await GetPreSignedUrlForPutObjectWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of savepoints and system checkpoints.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of savepoints and system checkpoints.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetSavepointHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSavepointResponse
        /// </returns>
        public GetSavepointResponse GetSavepointWithOptions(string namespace_, string savepointId, GetSavepointHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSavepoint",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/savepoints/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(savepointId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSavepointResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of savepoints and system checkpoints.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of savepoints and system checkpoints.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetSavepointHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSavepointResponse
        /// </returns>
        public async Task<GetSavepointResponse> GetSavepointWithOptionsAsync(string namespace_, string savepointId, GetSavepointHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSavepoint",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/savepoints/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(savepointId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSavepointResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of savepoints and system checkpoints.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of savepoints and system checkpoints.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetSavepointResponse
        /// </returns>
        public GetSavepointResponse GetSavepoint(string namespace_, string savepointId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetSavepointHeaders headers = new GetSavepointHeaders();
            return GetSavepointWithOptions(namespace_, savepointId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of savepoints and system checkpoints.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of savepoints and system checkpoints.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetSavepointResponse
        /// </returns>
        public async Task<GetSavepointResponse> GetSavepointAsync(string namespace_, string savepointId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetSavepointHeaders headers = new GetSavepointHeaders();
            return await GetSavepointWithOptionsAsync(namespace_, savepointId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate an OpenAPI client to call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetSessionClusterHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSessionClusterResponse
        /// </returns>
        public GetSessionClusterResponse GetSessionClusterWithOptions(string namespace_, string sessionClusterName, GetSessionClusterHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSessionCluster",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sessionclusters/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionClusterName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSessionClusterResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate an OpenAPI client to call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetSessionClusterHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSessionClusterResponse
        /// </returns>
        public async Task<GetSessionClusterResponse> GetSessionClusterWithOptionsAsync(string namespace_, string sessionClusterName, GetSessionClusterHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSessionCluster",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sessionclusters/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionClusterName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSessionClusterResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate an OpenAPI client to call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetSessionClusterResponse
        /// </returns>
        public GetSessionClusterResponse GetSessionCluster(string namespace_, string sessionClusterName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetSessionClusterHeaders headers = new GetSessionClusterHeaders();
            return GetSessionClusterWithOptions(namespace_, sessionClusterName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate an OpenAPI client to call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetSessionClusterResponse
        /// </returns>
        public async Task<GetSessionClusterResponse> GetSessionClusterAsync(string namespace_, string sessionClusterName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetSessionClusterHeaders headers = new GetSessionClusterHeaders();
            return await GetSessionClusterWithOptionsAsync(namespace_, sessionClusterName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a created SQL query script.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSqlFileRequest
        /// </param>
        /// <param name="headers">
        /// GetSqlFileHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSqlFileResponse
        /// </returns>
        public GetSqlFileResponse GetSqlFileWithOptions(string namespace_, string sqlFileId, GetSqlFileRequest request, GetSqlFileHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSqlFile",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-file/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sqlFileId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSqlFileResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a created SQL query script.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSqlFileRequest
        /// </param>
        /// <param name="headers">
        /// GetSqlFileHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSqlFileResponse
        /// </returns>
        public async Task<GetSqlFileResponse> GetSqlFileWithOptionsAsync(string namespace_, string sqlFileId, GetSqlFileRequest request, GetSqlFileHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSqlFile",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-file/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sqlFileId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSqlFileResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a created SQL query script.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSqlFileRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSqlFileResponse
        /// </returns>
        public GetSqlFileResponse GetSqlFile(string namespace_, string sqlFileId, GetSqlFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetSqlFileHeaders headers = new GetSqlFileHeaders();
            return GetSqlFileWithOptions(namespace_, sqlFileId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a created SQL query script.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSqlFileRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSqlFileResponse
        /// </returns>
        public async Task<GetSqlFileResponse> GetSqlFileAsync(string namespace_, string sqlFileId, GetSqlFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetSqlFileHeaders headers = new GetSqlFileHeaders();
            return await GetSqlFileWithOptionsAsync(namespace_, sqlFileId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a specific table or the information of all tables in a database under a specified catalog.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a specific table or the information of all tables in a database under a specified catalog.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTablesRequest
        /// </param>
        /// <param name="headers">
        /// GetTablesHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTablesResponse
        /// </returns>
        public GetTablesResponse GetTablesWithOptions(string namespace_, string catalogName, string databaseName, GetTablesRequest request, GetTablesHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableName))
            {
                query["tableName"] = request.TableName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTables",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/catalogs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(catalogName) + "/databases/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(databaseName) + "/tables",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTablesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a specific table or the information of all tables in a database under a specified catalog.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a specific table or the information of all tables in a database under a specified catalog.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTablesRequest
        /// </param>
        /// <param name="headers">
        /// GetTablesHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTablesResponse
        /// </returns>
        public async Task<GetTablesResponse> GetTablesWithOptionsAsync(string namespace_, string catalogName, string databaseName, GetTablesRequest request, GetTablesHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableName))
            {
                query["tableName"] = request.TableName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTables",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/catalogs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(catalogName) + "/databases/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(databaseName) + "/tables",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTablesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a specific table or the information of all tables in a database under a specified catalog.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a specific table or the information of all tables in a database under a specified catalog.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTablesRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTablesResponse
        /// </returns>
        public GetTablesResponse GetTables(string namespace_, string catalogName, string databaseName, GetTablesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetTablesHeaders headers = new GetTablesHeaders();
            return GetTablesWithOptions(namespace_, catalogName, databaseName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a specific table or the information of all tables in a database under a specified catalog.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of a specific table or the information of all tables in a database under a specified catalog.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetTablesRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTablesResponse
        /// </returns>
        public async Task<GetTablesResponse> GetTablesAsync(string namespace_, string catalogName, string databaseName, GetTablesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetTablesHeaders headers = new GetTablesHeaders();
            return await GetTablesWithOptionsAsync(namespace_, catalogName, databaseName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of the JAR or Python file containing UDFs that you uploaded and created.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of the JAR or Python file containing UDFs that you uploaded and created.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetUdfArtifactsRequest
        /// </param>
        /// <param name="headers">
        /// GetUdfArtifactsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetUdfArtifactsResponse
        /// </returns>
        public GetUdfArtifactsResponse GetUdfArtifactsWithOptions(string namespace_, GetUdfArtifactsRequest request, GetUdfArtifactsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UdfArtifactName))
            {
                query["udfArtifactName"] = request.UdfArtifactName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetUdfArtifacts",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/udfartifacts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetUdfArtifactsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of the JAR or Python file containing UDFs that you uploaded and created.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of the JAR or Python file containing UDFs that you uploaded and created.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetUdfArtifactsRequest
        /// </param>
        /// <param name="headers">
        /// GetUdfArtifactsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetUdfArtifactsResponse
        /// </returns>
        public async Task<GetUdfArtifactsResponse> GetUdfArtifactsWithOptionsAsync(string namespace_, GetUdfArtifactsRequest request, GetUdfArtifactsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UdfArtifactName))
            {
                query["udfArtifactName"] = request.UdfArtifactName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetUdfArtifacts",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/udfartifacts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetUdfArtifactsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of the JAR or Python file containing UDFs that you uploaded and created.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of the JAR or Python file containing UDFs that you uploaded and created.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetUdfArtifactsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetUdfArtifactsResponse
        /// </returns>
        public GetUdfArtifactsResponse GetUdfArtifacts(string namespace_, GetUdfArtifactsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetUdfArtifactsHeaders headers = new GetUdfArtifactsHeaders();
            return GetUdfArtifactsWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of the JAR or Python file containing UDFs that you uploaded and created.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the details of the JAR or Python file containing UDFs that you uploaded and created.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// GetUdfArtifactsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetUdfArtifactsResponse
        /// </returns>
        public async Task<GetUdfArtifactsResponse> GetUdfArtifactsAsync(string namespace_, GetUdfArtifactsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetUdfArtifactsHeaders headers = new GetUdfArtifactsHeaders();
            return await GetUdfArtifactsWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the deep check results of a stream draft by ticket ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the deep check results of a stream draft by ticket ID.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetValidateDeploymentDraftResultHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetValidateDeploymentDraftResultResponse
        /// </returns>
        public GetValidateDeploymentDraftResultResponse GetValidateDeploymentDraftResultWithOptions(string namespace_, string ticketId, GetValidateDeploymentDraftResultHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetValidateDeploymentDraftResult",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/tickets/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(ticketId) + "/async-validate",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetValidateDeploymentDraftResultResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the deep check results of a stream draft by ticket ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the deep check results of a stream draft by ticket ID.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// GetValidateDeploymentDraftResultHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetValidateDeploymentDraftResultResponse
        /// </returns>
        public async Task<GetValidateDeploymentDraftResultResponse> GetValidateDeploymentDraftResultWithOptionsAsync(string namespace_, string ticketId, GetValidateDeploymentDraftResultHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetValidateDeploymentDraftResult",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/tickets/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(ticketId) + "/async-validate",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetValidateDeploymentDraftResultResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the deep check results of a stream draft by ticket ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the deep check results of a stream draft by ticket ID.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetValidateDeploymentDraftResultResponse
        /// </returns>
        public GetValidateDeploymentDraftResultResponse GetValidateDeploymentDraftResult(string namespace_, string ticketId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetValidateDeploymentDraftResultHeaders headers = new GetValidateDeploymentDraftResultHeaders();
            return GetValidateDeploymentDraftResultWithOptions(namespace_, ticketId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the deep check results of a stream draft by ticket ID.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the deep check results of a stream draft by ticket ID.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// GetValidateDeploymentDraftResultResponse
        /// </returns>
        public async Task<GetValidateDeploymentDraftResultResponse> GetValidateDeploymentDraftResultAsync(string namespace_, string ticketId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            GetValidateDeploymentDraftResultHeaders headers = new GetValidateDeploymentDraftResultHeaders();
            return await GetValidateDeploymentDraftResultWithOptionsAsync(namespace_, ticketId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Dynamically updates the parameters or resources of a running job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Dynamically updates the parameters or resources of a running job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate an OpenAPI client to call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// HotUpdateJobHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// HotUpdateJobResponse
        /// </returns>
        public HotUpdateJobResponse HotUpdateJobWithOptions(string namespace_, string jobId, HotUpdateJobHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "HotUpdateJob",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId) + "%3AhotUpdate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<HotUpdateJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Dynamically updates the parameters or resources of a running job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Dynamically updates the parameters or resources of a running job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate an OpenAPI client to call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// HotUpdateJobHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// HotUpdateJobResponse
        /// </returns>
        public async Task<HotUpdateJobResponse> HotUpdateJobWithOptionsAsync(string namespace_, string jobId, HotUpdateJobHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "HotUpdateJob",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId) + "%3AhotUpdate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<HotUpdateJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Dynamically updates the parameters or resources of a running job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Dynamically updates the parameters or resources of a running job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate an OpenAPI client to call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// HotUpdateJobResponse
        /// </returns>
        public HotUpdateJobResponse HotUpdateJob(string namespace_, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            HotUpdateJobHeaders headers = new HotUpdateJobHeaders();
            return HotUpdateJobWithOptions(namespace_, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Dynamically updates the parameters or resources of a running job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Dynamically updates the parameters or resources of a running job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate an OpenAPI client to call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// HotUpdateJobResponse
        /// </returns>
        public async Task<HotUpdateJobResponse> HotUpdateJobAsync(string namespace_, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            HotUpdateJobHeaders headers = new HotUpdateJobHeaders();
            return await HotUpdateJobWithOptionsAsync(namespace_, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the Autopilot tuning history records.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListAutopilotTuningHistoriesRequest
        /// </param>
        /// <param name="headers">
        /// ListAutopilotTuningHistoriesHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAutopilotTuningHistoriesResponse
        /// </returns>
        public ListAutopilotTuningHistoriesResponse ListAutopilotTuningHistoriesWithOptions(string namespace_, string deploymentId, ListAutopilotTuningHistoriesRequest request, ListAutopilotTuningHistoriesHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.AcceptLanguage))
            {
                realHeaders["Accept-Language"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.AcceptLanguage);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAutopilotTuningHistories",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId) + "/tuninghistories",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAutopilotTuningHistoriesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the Autopilot tuning history records.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListAutopilotTuningHistoriesRequest
        /// </param>
        /// <param name="headers">
        /// ListAutopilotTuningHistoriesHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListAutopilotTuningHistoriesResponse
        /// </returns>
        public async Task<ListAutopilotTuningHistoriesResponse> ListAutopilotTuningHistoriesWithOptionsAsync(string namespace_, string deploymentId, ListAutopilotTuningHistoriesRequest request, ListAutopilotTuningHistoriesHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.AcceptLanguage))
            {
                realHeaders["Accept-Language"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.AcceptLanguage);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListAutopilotTuningHistories",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId) + "/tuninghistories",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListAutopilotTuningHistoriesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the Autopilot tuning history records.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListAutopilotTuningHistoriesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAutopilotTuningHistoriesResponse
        /// </returns>
        public ListAutopilotTuningHistoriesResponse ListAutopilotTuningHistories(string namespace_, string deploymentId, ListAutopilotTuningHistoriesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListAutopilotTuningHistoriesHeaders headers = new ListAutopilotTuningHistoriesHeaders();
            return ListAutopilotTuningHistoriesWithOptions(namespace_, deploymentId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the Autopilot tuning history records.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListAutopilotTuningHistoriesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListAutopilotTuningHistoriesResponse
        /// </returns>
        public async Task<ListAutopilotTuningHistoriesResponse> ListAutopilotTuningHistoriesAsync(string namespace_, string deploymentId, ListAutopilotTuningHistoriesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListAutopilotTuningHistoriesHeaders headers = new ListAutopilotTuningHistoriesHeaders();
            return await ListAutopilotTuningHistoriesWithOptionsAsync(namespace_, deploymentId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of registered custom connectors.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of registered custom connectors.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// ListCustomConnectorsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListCustomConnectorsResponse
        /// </returns>
        public ListCustomConnectorsResponse ListCustomConnectorsWithOptions(string namespace_, ListCustomConnectorsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListCustomConnectors",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/connectors",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListCustomConnectorsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of registered custom connectors.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of registered custom connectors.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// ListCustomConnectorsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListCustomConnectorsResponse
        /// </returns>
        public async Task<ListCustomConnectorsResponse> ListCustomConnectorsWithOptionsAsync(string namespace_, ListCustomConnectorsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListCustomConnectors",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/connectors",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListCustomConnectorsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of registered custom connectors.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of registered custom connectors.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// ListCustomConnectorsResponse
        /// </returns>
        public ListCustomConnectorsResponse ListCustomConnectors(string namespace_)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListCustomConnectorsHeaders headers = new ListCustomConnectorsHeaders();
            return ListCustomConnectorsWithOptions(namespace_, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of registered custom connectors.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the list of registered custom connectors.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// ListCustomConnectorsResponse
        /// </returns>
        public async Task<ListCustomConnectorsResponse> ListCustomConnectorsAsync(string namespace_)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListCustomConnectorsHeaders headers = new ListCustomConnectorsHeaders();
            return await ListCustomConnectorsWithOptionsAsync(namespace_, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of SQL and data ingestion job drafts.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of SQL and data ingestion job drafts.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDeploymentDraftsRequest
        /// </param>
        /// <param name="headers">
        /// ListDeploymentDraftsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDeploymentDraftsResponse
        /// </returns>
        public ListDeploymentDraftsResponse ListDeploymentDraftsWithOptions(string namespace_, ListDeploymentDraftsRequest request, ListDeploymentDraftsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDeploymentDrafts",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDeploymentDraftsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of SQL and data ingestion job drafts.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of SQL and data ingestion job drafts.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDeploymentDraftsRequest
        /// </param>
        /// <param name="headers">
        /// ListDeploymentDraftsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDeploymentDraftsResponse
        /// </returns>
        public async Task<ListDeploymentDraftsResponse> ListDeploymentDraftsWithOptionsAsync(string namespace_, ListDeploymentDraftsRequest request, ListDeploymentDraftsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDeploymentDrafts",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDeploymentDraftsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of SQL and data ingestion job drafts.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of SQL and data ingestion job drafts.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDeploymentDraftsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDeploymentDraftsResponse
        /// </returns>
        public ListDeploymentDraftsResponse ListDeploymentDrafts(string namespace_, ListDeploymentDraftsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListDeploymentDraftsHeaders headers = new ListDeploymentDraftsHeaders();
            return ListDeploymentDraftsWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of SQL and data ingestion job drafts.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of SQL and data ingestion job drafts.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDeploymentDraftsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDeploymentDraftsResponse
        /// </returns>
        public async Task<ListDeploymentDraftsResponse> ListDeploymentDraftsAsync(string namespace_, ListDeploymentDraftsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListDeploymentDraftsHeaders headers = new ListDeploymentDraftsHeaders();
            return await ListDeploymentDraftsWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of deployment targets for a job. A deployment target is a session cluster or a per-job cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of deployment targets for a job. A deployment target is a session cluster or a per-job cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this API in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDeploymentTargetsRequest
        /// </param>
        /// <param name="headers">
        /// ListDeploymentTargetsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDeploymentTargetsResponse
        /// </returns>
        public ListDeploymentTargetsResponse ListDeploymentTargetsWithOptions(string namespace_, ListDeploymentTargetsRequest request, ListDeploymentTargetsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDeploymentTargets",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-targets",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDeploymentTargetsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of deployment targets for a job. A deployment target is a session cluster or a per-job cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of deployment targets for a job. A deployment target is a session cluster or a per-job cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this API in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDeploymentTargetsRequest
        /// </param>
        /// <param name="headers">
        /// ListDeploymentTargetsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDeploymentTargetsResponse
        /// </returns>
        public async Task<ListDeploymentTargetsResponse> ListDeploymentTargetsWithOptionsAsync(string namespace_, ListDeploymentTargetsRequest request, ListDeploymentTargetsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDeploymentTargets",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-targets",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDeploymentTargetsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of deployment targets for a job. A deployment target is a session cluster or a per-job cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of deployment targets for a job. A deployment target is a session cluster or a per-job cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this API in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDeploymentTargetsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDeploymentTargetsResponse
        /// </returns>
        public ListDeploymentTargetsResponse ListDeploymentTargets(string namespace_, ListDeploymentTargetsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListDeploymentTargetsHeaders headers = new ListDeploymentTargetsHeaders();
            return ListDeploymentTargetsWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of deployment targets for a job. A deployment target is a session cluster or a per-job cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of deployment targets for a job. A deployment target is a session cluster or a per-job cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you call this API in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDeploymentTargetsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDeploymentTargetsResponse
        /// </returns>
        public async Task<ListDeploymentTargetsResponse> ListDeploymentTargetsAsync(string namespace_, ListDeploymentTargetsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListDeploymentTargetsHeaders headers = new ListDeploymentTargetsHeaders();
            return await ListDeploymentTargetsWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about all deployed jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves information about all deployed jobs.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDeploymentsRequest
        /// </param>
        /// <param name="headers">
        /// ListDeploymentsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDeploymentsResponse
        /// </returns>
        public ListDeploymentsResponse ListDeploymentsWithOptions(string namespace_, ListDeploymentsRequest request, ListDeploymentsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Creator))
            {
                query["creator"] = request.Creator;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutionMode))
            {
                query["executionMode"] = request.ExecutionMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LabelKey))
            {
                query["labelKey"] = request.LabelKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LabelValueArray))
            {
                query["labelValueArray"] = request.LabelValueArray;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Modifier))
            {
                query["modifier"] = request.Modifier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortName))
            {
                query["sortName"] = request.SortName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDeployments",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDeploymentsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about all deployed jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves information about all deployed jobs.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDeploymentsRequest
        /// </param>
        /// <param name="headers">
        /// ListDeploymentsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListDeploymentsResponse
        /// </returns>
        public async Task<ListDeploymentsResponse> ListDeploymentsWithOptionsAsync(string namespace_, ListDeploymentsRequest request, ListDeploymentsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Creator))
            {
                query["creator"] = request.Creator;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExecutionMode))
            {
                query["executionMode"] = request.ExecutionMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LabelKey))
            {
                query["labelKey"] = request.LabelKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LabelValueArray))
            {
                query["labelValueArray"] = request.LabelValueArray;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Modifier))
            {
                query["modifier"] = request.Modifier;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortName))
            {
                query["sortName"] = request.SortName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListDeployments",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListDeploymentsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about all deployed jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves information about all deployed jobs.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDeploymentsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDeploymentsResponse
        /// </returns>
        public ListDeploymentsResponse ListDeployments(string namespace_, ListDeploymentsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListDeploymentsHeaders headers = new ListDeploymentsHeaders();
            return ListDeploymentsWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about all deployed jobs.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves information about all deployed jobs.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListDeploymentsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListDeploymentsResponse
        /// </returns>
        public async Task<ListDeploymentsResponse> ListDeploymentsAsync(string namespace_, ListDeploymentsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListDeploymentsHeaders headers = new ListDeploymentsHeaders();
            return await ListDeploymentsWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>列出有编辑权限的项目空间。</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEditableNamespaceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListEditableNamespaceResponse
        /// </returns>
        public ListEditableNamespaceResponse ListEditableNamespaceWithOptions(ListEditableNamespaceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Namespace))
            {
                query["namespace"] = request.Namespace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["regionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListEditableNamespace",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/gateway/v2/namespaces/editable",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListEditableNamespaceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>列出有编辑权限的项目空间。</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEditableNamespaceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListEditableNamespaceResponse
        /// </returns>
        public async Task<ListEditableNamespaceResponse> ListEditableNamespaceWithOptionsAsync(ListEditableNamespaceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Namespace))
            {
                query["namespace"] = request.Namespace;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RegionId))
            {
                query["regionId"] = request.RegionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WorkspaceId))
            {
                query["workspaceId"] = request.WorkspaceId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListEditableNamespace",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/gateway/v2/namespaces/editable",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListEditableNamespaceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>列出有编辑权限的项目空间。</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEditableNamespaceRequest
        /// </param>
        /// 
        /// <returns>
        /// ListEditableNamespaceResponse
        /// </returns>
        public ListEditableNamespaceResponse ListEditableNamespace(ListEditableNamespaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListEditableNamespaceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>列出有编辑权限的项目空间。</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListEditableNamespaceRequest
        /// </param>
        /// 
        /// <returns>
        /// ListEditableNamespaceResponse
        /// </returns>
        public async Task<ListEditableNamespaceResponse> ListEditableNamespaceAsync(ListEditableNamespaceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListEditableNamespaceWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of DPI engine versions supported by the system.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of DPI engine versions supported by the system.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you invoke this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulation provided by the platform</a>. If you integrate the OpenAPI client to invoke the API operation directly, include the AlibabaCloud-Agent-Skills/custom identity in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// ListEngineVersionMetadataHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListEngineVersionMetadataResponse
        /// </returns>
        public ListEngineVersionMetadataResponse ListEngineVersionMetadataWithOptions(ListEngineVersionMetadataHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListEngineVersionMetadata",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/engine-version-meta.json",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListEngineVersionMetadataResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of DPI engine versions supported by the system.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of DPI engine versions supported by the system.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you invoke this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulation provided by the platform</a>. If you integrate the OpenAPI client to invoke the API operation directly, include the AlibabaCloud-Agent-Skills/custom identity in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// ListEngineVersionMetadataHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListEngineVersionMetadataResponse
        /// </returns>
        public async Task<ListEngineVersionMetadataResponse> ListEngineVersionMetadataWithOptionsAsync(ListEngineVersionMetadataHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListEngineVersionMetadata",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/engine-version-meta.json",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListEngineVersionMetadataResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of DPI engine versions supported by the system.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of DPI engine versions supported by the system.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you invoke this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulation provided by the platform</a>. If you integrate the OpenAPI client to invoke the API operation directly, include the AlibabaCloud-Agent-Skills/custom identity in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// ListEngineVersionMetadataResponse
        /// </returns>
        public ListEngineVersionMetadataResponse ListEngineVersionMetadata()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListEngineVersionMetadataHeaders headers = new ListEngineVersionMetadataHeaders();
            return ListEngineVersionMetadataWithOptions(headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of DPI engine versions supported by the system.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of DPI engine versions supported by the system.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you invoke this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulation provided by the platform</a>. If you integrate the OpenAPI client to invoke the API operation directly, include the AlibabaCloud-Agent-Skills/custom identity in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// ListEngineVersionMetadataResponse
        /// </returns>
        public async Task<ListEngineVersionMetadataResponse> ListEngineVersionMetadataAsync()
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListEngineVersionMetadataHeaders headers = new ListEngineVersionMetadataHeaders();
            return await ListEngineVersionMetadataWithOptionsAsync(headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about all job instances of a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves information about all job instances of a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this API in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListJobsRequest
        /// </param>
        /// <param name="headers">
        /// ListJobsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListJobsResponse
        /// </returns>
        public ListJobsResponse ListJobsWithOptions(string namespace_, ListJobsRequest request, ListJobsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentId))
            {
                query["deploymentId"] = request.DeploymentId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortName))
            {
                query["sortName"] = request.SortName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortOrder))
            {
                query["sortOrder"] = request.SortOrder;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListJobs",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListJobsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about all job instances of a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves information about all job instances of a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this API in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListJobsRequest
        /// </param>
        /// <param name="headers">
        /// ListJobsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListJobsResponse
        /// </returns>
        public async Task<ListJobsResponse> ListJobsWithOptionsAsync(string namespace_, ListJobsRequest request, ListJobsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentId))
            {
                query["deploymentId"] = request.DeploymentId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortName))
            {
                query["sortName"] = request.SortName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortOrder))
            {
                query["sortOrder"] = request.SortOrder;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListJobs",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListJobsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about all job instances of a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves information about all job instances of a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this API in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListJobsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListJobsResponse
        /// </returns>
        public ListJobsResponse ListJobs(string namespace_, ListJobsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListJobsHeaders headers = new ListJobsHeaders();
            return ListJobsWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about all job instances of a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves information about all job instances of a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this API in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client to call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListJobsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListJobsResponse
        /// </returns>
        public async Task<ListJobsResponse> ListJobsAsync(string namespace_, ListJobsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListJobsHeaders headers = new ListJobsHeaders();
            return await ListJobsWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the mapping between user UIDs and authorizations in a specific project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the mapping between user UIDs and authorizations in a specific project.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the API client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMembersRequest
        /// </param>
        /// <param name="headers">
        /// ListMembersHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMembersResponse
        /// </returns>
        public ListMembersResponse ListMembersWithOptions(string namespace_, ListMembersRequest request, ListMembersHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMembers",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/gateway/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/members",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMembersResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the mapping between user UIDs and authorizations in a specific project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the mapping between user UIDs and authorizations in a specific project.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the API client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMembersRequest
        /// </param>
        /// <param name="headers">
        /// ListMembersHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMembersResponse
        /// </returns>
        public async Task<ListMembersResponse> ListMembersWithOptionsAsync(string namespace_, ListMembersRequest request, ListMembersHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMembers",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/gateway/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/members",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMembersResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the mapping between user UIDs and authorizations in a specific project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the mapping between user UIDs and authorizations in a specific project.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the API client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMembersRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMembersResponse
        /// </returns>
        public ListMembersResponse ListMembers(string namespace_, ListMembersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListMembersHeaders headers = new ListMembersHeaders();
            return ListMembersWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the mapping between user UIDs and authorizations in a specific project.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the mapping between user UIDs and authorizations in a specific project.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the API client and call the API directly, include the <c>AlibabaCloud-Agent-Skills/custom</c> identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMembersRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMembersResponse
        /// </returns>
        public async Task<ListMembersResponse> ListMembersAsync(string namespace_, ListMembersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListMembersHeaders headers = new ListMembersHeaders();
            return await ListMembersWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries inspection reports.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries inspection reports.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you invoke this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and invoke the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPatrolReportsRequest
        /// </param>
        /// <param name="headers">
        /// ListPatrolReportsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListPatrolReportsResponse
        /// </returns>
        public ListPatrolReportsResponse ListPatrolReportsWithOptions(string namespace_, ListPatrolReportsRequest request, ListPatrolReportsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                query["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Page))
            {
                query["page"] = request.Page;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScopeType))
            {
                query["scopeType"] = request.ScopeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Size))
            {
                query["size"] = request.Size;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                query["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TriggerType))
            {
                query["triggerType"] = request.TriggerType;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListPatrolReports",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/patrol-reports",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListPatrolReportsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries inspection reports.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries inspection reports.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you invoke this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and invoke the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPatrolReportsRequest
        /// </param>
        /// <param name="headers">
        /// ListPatrolReportsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListPatrolReportsResponse
        /// </returns>
        public async Task<ListPatrolReportsResponse> ListPatrolReportsWithOptionsAsync(string namespace_, ListPatrolReportsRequest request, ListPatrolReportsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                query["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Page))
            {
                query["page"] = request.Page;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScopeType))
            {
                query["scopeType"] = request.ScopeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Size))
            {
                query["size"] = request.Size;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                query["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TriggerType))
            {
                query["triggerType"] = request.TriggerType;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListPatrolReports",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/patrol-reports",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListPatrolReportsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries inspection reports.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries inspection reports.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you invoke this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and invoke the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPatrolReportsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListPatrolReportsResponse
        /// </returns>
        public ListPatrolReportsResponse ListPatrolReports(string namespace_, ListPatrolReportsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListPatrolReportsHeaders headers = new ListPatrolReportsHeaders();
            return ListPatrolReportsWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries inspection reports.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries inspection reports.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you invoke this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and invoke the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListPatrolReportsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListPatrolReportsResponse
        /// </returns>
        public async Task<ListPatrolReportsResponse> ListPatrolReportsAsync(string namespace_, ListPatrolReportsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListPatrolReportsHeaders headers = new ListPatrolReportsHeaders();
            return await ListPatrolReportsWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of job snapshots.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of job snapshots.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">officially encapsulated skill of the platform</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSavepointsRequest
        /// </param>
        /// <param name="headers">
        /// ListSavepointsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListSavepointsResponse
        /// </returns>
        public ListSavepointsResponse ListSavepointsWithOptions(string namespace_, ListSavepointsRequest request, ListSavepointsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentId))
            {
                query["deploymentId"] = request.DeploymentId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["jobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListSavepoints",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/savepoints",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListSavepointsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of job snapshots.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of job snapshots.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">officially encapsulated skill of the platform</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSavepointsRequest
        /// </param>
        /// <param name="headers">
        /// ListSavepointsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListSavepointsResponse
        /// </returns>
        public async Task<ListSavepointsResponse> ListSavepointsWithOptionsAsync(string namespace_, ListSavepointsRequest request, ListSavepointsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentId))
            {
                query["deploymentId"] = request.DeploymentId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["jobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListSavepoints",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/savepoints",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListSavepointsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of job snapshots.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of job snapshots.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">officially encapsulated skill of the platform</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSavepointsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListSavepointsResponse
        /// </returns>
        public ListSavepointsResponse ListSavepoints(string namespace_, ListSavepointsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListSavepointsHeaders headers = new ListSavepointsHeaders();
            return ListSavepointsWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of job snapshots.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of job snapshots.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">officially encapsulated skill of the platform</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListSavepointsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListSavepointsResponse
        /// </returns>
        public async Task<ListSavepointsResponse> ListSavepointsAsync(string namespace_, ListSavepointsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListSavepointsHeaders headers = new ListSavepointsHeaders();
            return await ListSavepointsWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists scheduled plans.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListScheduledPlanRequest
        /// </param>
        /// <param name="headers">
        /// ListScheduledPlanHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListScheduledPlanResponse
        /// </returns>
        public ListScheduledPlanResponse ListScheduledPlanWithOptions(string namespace_, ListScheduledPlanRequest request, ListScheduledPlanHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentId))
            {
                query["deploymentId"] = request.DeploymentId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListScheduledPlan",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/scheduled-plans",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListScheduledPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists scheduled plans.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListScheduledPlanRequest
        /// </param>
        /// <param name="headers">
        /// ListScheduledPlanHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListScheduledPlanResponse
        /// </returns>
        public async Task<ListScheduledPlanResponse> ListScheduledPlanWithOptionsAsync(string namespace_, ListScheduledPlanRequest request, ListScheduledPlanHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentId))
            {
                query["deploymentId"] = request.DeploymentId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListScheduledPlan",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/scheduled-plans",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListScheduledPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists scheduled plans.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListScheduledPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// ListScheduledPlanResponse
        /// </returns>
        public ListScheduledPlanResponse ListScheduledPlan(string namespace_, ListScheduledPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListScheduledPlanHeaders headers = new ListScheduledPlanHeaders();
            return ListScheduledPlanWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists scheduled plans.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListScheduledPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// ListScheduledPlanResponse
        /// </returns>
        public async Task<ListScheduledPlanResponse> ListScheduledPlanAsync(string namespace_, ListScheduledPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListScheduledPlanHeaders headers = new ListScheduledPlanHeaders();
            return await ListScheduledPlanWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the execution history of scheduled plans.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListScheduledPlanExecutedHistoryRequest
        /// </param>
        /// <param name="headers">
        /// ListScheduledPlanExecutedHistoryHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListScheduledPlanExecutedHistoryResponse
        /// </returns>
        public ListScheduledPlanExecutedHistoryResponse ListScheduledPlanExecutedHistoryWithOptions(string namespace_, ListScheduledPlanExecutedHistoryRequest request, ListScheduledPlanExecutedHistoryHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentId))
            {
                query["deploymentId"] = request.DeploymentId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Origin))
            {
                query["origin"] = request.Origin;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListScheduledPlanExecutedHistory",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/job-resource-upgradings",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListScheduledPlanExecutedHistoryResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the execution history of scheduled plans.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListScheduledPlanExecutedHistoryRequest
        /// </param>
        /// <param name="headers">
        /// ListScheduledPlanExecutedHistoryHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListScheduledPlanExecutedHistoryResponse
        /// </returns>
        public async Task<ListScheduledPlanExecutedHistoryResponse> ListScheduledPlanExecutedHistoryWithOptionsAsync(string namespace_, ListScheduledPlanExecutedHistoryRequest request, ListScheduledPlanExecutedHistoryHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentId))
            {
                query["deploymentId"] = request.DeploymentId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Origin))
            {
                query["origin"] = request.Origin;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListScheduledPlanExecutedHistory",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/job-resource-upgradings",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListScheduledPlanExecutedHistoryResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the execution history of scheduled plans.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListScheduledPlanExecutedHistoryRequest
        /// </param>
        /// 
        /// <returns>
        /// ListScheduledPlanExecutedHistoryResponse
        /// </returns>
        public ListScheduledPlanExecutedHistoryResponse ListScheduledPlanExecutedHistory(string namespace_, ListScheduledPlanExecutedHistoryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListScheduledPlanExecutedHistoryHeaders headers = new ListScheduledPlanExecutedHistoryHeaders();
            return ListScheduledPlanExecutedHistoryWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the execution history of scheduled plans.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListScheduledPlanExecutedHistoryRequest
        /// </param>
        /// 
        /// <returns>
        /// ListScheduledPlanExecutedHistoryResponse
        /// </returns>
        public async Task<ListScheduledPlanExecutedHistoryResponse> ListScheduledPlanExecutedHistoryAsync(string namespace_, ListScheduledPlanExecutedHistoryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListScheduledPlanExecutedHistoryHeaders headers = new ListScheduledPlanExecutedHistoryHeaders();
            return await ListScheduledPlanExecutedHistoryWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of session clusters.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of session clusters.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the API client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// ListSessionClustersHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListSessionClustersResponse
        /// </returns>
        public ListSessionClustersResponse ListSessionClustersWithOptions(string namespace_, ListSessionClustersHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListSessionClusters",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sessionclusters",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListSessionClustersResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of session clusters.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of session clusters.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the API client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// ListSessionClustersHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListSessionClustersResponse
        /// </returns>
        public async Task<ListSessionClustersResponse> ListSessionClustersWithOptionsAsync(string namespace_, ListSessionClustersHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListSessionClusters",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sessionclusters",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListSessionClustersResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of session clusters.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of session clusters.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the API client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// ListSessionClustersResponse
        /// </returns>
        public ListSessionClustersResponse ListSessionClusters(string namespace_)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListSessionClustersHeaders headers = new ListSessionClustersHeaders();
            return ListSessionClustersWithOptions(namespace_, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of session clusters.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of session clusters.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API in automated scenarios such as AI assistants or code agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform skill</a>. If you integrate the API client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// ListSessionClustersResponse
        /// </returns>
        public async Task<ListSessionClustersResponse> ListSessionClustersAsync(string namespace_)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListSessionClustersHeaders headers = new ListSessionClustersHeaders();
            return await ListSessionClustersWithOptionsAsync(namespace_, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of uploaded artifacts in a project workspace and returns the file names, remarks, creation time, and storage URIs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUploadedArtifactsRequest
        /// </param>
        /// <param name="headers">
        /// ListUploadedArtifactsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListUploadedArtifactsResponse
        /// </returns>
        public ListUploadedArtifactsResponse ListUploadedArtifactsWithOptions(string namespace_, ListUploadedArtifactsRequest request, ListUploadedArtifactsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListUploadedArtifacts",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/artifacts/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/artifacts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListUploadedArtifactsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of uploaded artifacts in a project workspace and returns the file names, remarks, creation time, and storage URIs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUploadedArtifactsRequest
        /// </param>
        /// <param name="headers">
        /// ListUploadedArtifactsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListUploadedArtifactsResponse
        /// </returns>
        public async Task<ListUploadedArtifactsResponse> ListUploadedArtifactsWithOptionsAsync(string namespace_, ListUploadedArtifactsRequest request, ListUploadedArtifactsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListUploadedArtifacts",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/artifacts/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/artifacts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListUploadedArtifactsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of uploaded artifacts in a project workspace and returns the file names, remarks, creation time, and storage URIs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUploadedArtifactsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListUploadedArtifactsResponse
        /// </returns>
        public ListUploadedArtifactsResponse ListUploadedArtifacts(string namespace_, ListUploadedArtifactsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListUploadedArtifactsHeaders headers = new ListUploadedArtifactsHeaders();
            return ListUploadedArtifactsWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of uploaded artifacts in a project workspace and returns the file names, remarks, creation time, and storage URIs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUploadedArtifactsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListUploadedArtifactsResponse
        /// </returns>
        public async Task<ListUploadedArtifactsResponse> ListUploadedArtifactsAsync(string namespace_, ListUploadedArtifactsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListUploadedArtifactsHeaders headers = new ListUploadedArtifactsHeaders();
            return await ListUploadedArtifactsWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of variables.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of variables.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListVariablesRequest
        /// </param>
        /// <param name="headers">
        /// ListVariablesHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListVariablesResponse
        /// </returns>
        public ListVariablesResponse ListVariablesWithOptions(string namespace_, ListVariablesRequest request, ListVariablesHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListVariables",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/variables",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListVariablesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of variables.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of variables.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListVariablesRequest
        /// </param>
        /// <param name="headers">
        /// ListVariablesHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListVariablesResponse
        /// </returns>
        public async Task<ListVariablesResponse> ListVariablesWithOptionsAsync(string namespace_, ListVariablesRequest request, ListVariablesHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageIndex))
            {
                query["pageIndex"] = request.PageIndex;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListVariables",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/variables",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListVariablesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of variables.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of variables.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListVariablesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListVariablesResponse
        /// </returns>
        public ListVariablesResponse ListVariables(string namespace_, ListVariablesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListVariablesHeaders headers = new ListVariablesHeaders();
            return ListVariablesWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of variables.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves a list of variables.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ListVariablesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListVariablesResponse
        /// </returns>
        public async Task<ListVariablesResponse> ListVariablesAsync(string namespace_, ListVariablesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ListVariablesHeaders headers = new ListVariablesHeaders();
            return await ListVariablesWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Registers a custom connector in a project. The registered custom connector can be used in SQL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Registers a custom connector in a project. The registered custom connector can be used in SQL.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RegisterCustomConnectorRequest
        /// </param>
        /// <param name="headers">
        /// RegisterCustomConnectorHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RegisterCustomConnectorResponse
        /// </returns>
        public RegisterCustomConnectorResponse RegisterCustomConnectorWithOptions(string namespace_, RegisterCustomConnectorRequest request, RegisterCustomConnectorHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JarUrl))
            {
                query["jarUrl"] = request.JarUrl;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RegisterCustomConnector",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/connectors%3Aregister",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RegisterCustomConnectorResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Registers a custom connector in a project. The registered custom connector can be used in SQL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Registers a custom connector in a project. The registered custom connector can be used in SQL.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RegisterCustomConnectorRequest
        /// </param>
        /// <param name="headers">
        /// RegisterCustomConnectorHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RegisterCustomConnectorResponse
        /// </returns>
        public async Task<RegisterCustomConnectorResponse> RegisterCustomConnectorWithOptionsAsync(string namespace_, RegisterCustomConnectorRequest request, RegisterCustomConnectorHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JarUrl))
            {
                query["jarUrl"] = request.JarUrl;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RegisterCustomConnector",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/connectors%3Aregister",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RegisterCustomConnectorResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Registers a custom connector in a project. The registered custom connector can be used in SQL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Registers a custom connector in a project. The registered custom connector can be used in SQL.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RegisterCustomConnectorRequest
        /// </param>
        /// 
        /// <returns>
        /// RegisterCustomConnectorResponse
        /// </returns>
        public RegisterCustomConnectorResponse RegisterCustomConnector(string namespace_, RegisterCustomConnectorRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            RegisterCustomConnectorHeaders headers = new RegisterCustomConnectorHeaders();
            return RegisterCustomConnectorWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Registers a custom connector in a project. The registered custom connector can be used in SQL.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Registers a custom connector in a project. The registered custom connector can be used in SQL.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RegisterCustomConnectorRequest
        /// </param>
        /// 
        /// <returns>
        /// RegisterCustomConnectorResponse
        /// </returns>
        public async Task<RegisterCustomConnectorResponse> RegisterCustomConnectorAsync(string namespace_, RegisterCustomConnectorRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            RegisterCustomConnectorHeaders headers = new RegisterCustomConnectorHeaders();
            return await RegisterCustomConnectorWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Registers one or more user-defined functions parsed from an existing user-defined function file for use in SQL statements.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Registers one or more user-defined functions parsed from an existing user-defined function file for use in SQL statements.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RegisterUdfFunctionRequest
        /// </param>
        /// <param name="headers">
        /// RegisterUdfFunctionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RegisterUdfFunctionResponse
        /// </returns>
        public RegisterUdfFunctionResponse RegisterUdfFunctionWithOptions(string namespace_, RegisterUdfFunctionRequest request, RegisterUdfFunctionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClassName))
            {
                query["className"] = request.ClassName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FunctionName))
            {
                query["functionName"] = request.FunctionName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UdfArtifactName))
            {
                query["udfArtifactName"] = request.UdfArtifactName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RegisterUdfFunction",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/udfartifacts/function%3AregisterUdfFunction",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RegisterUdfFunctionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Registers one or more user-defined functions parsed from an existing user-defined function file for use in SQL statements.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Registers one or more user-defined functions parsed from an existing user-defined function file for use in SQL statements.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RegisterUdfFunctionRequest
        /// </param>
        /// <param name="headers">
        /// RegisterUdfFunctionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RegisterUdfFunctionResponse
        /// </returns>
        public async Task<RegisterUdfFunctionResponse> RegisterUdfFunctionWithOptionsAsync(string namespace_, RegisterUdfFunctionRequest request, RegisterUdfFunctionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ClassName))
            {
                query["className"] = request.ClassName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FunctionName))
            {
                query["functionName"] = request.FunctionName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UdfArtifactName))
            {
                query["udfArtifactName"] = request.UdfArtifactName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RegisterUdfFunction",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/udfartifacts/function%3AregisterUdfFunction",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RegisterUdfFunctionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Registers one or more user-defined functions parsed from an existing user-defined function file for use in SQL statements.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Registers one or more user-defined functions parsed from an existing user-defined function file for use in SQL statements.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RegisterUdfFunctionRequest
        /// </param>
        /// 
        /// <returns>
        /// RegisterUdfFunctionResponse
        /// </returns>
        public RegisterUdfFunctionResponse RegisterUdfFunction(string namespace_, RegisterUdfFunctionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            RegisterUdfFunctionHeaders headers = new RegisterUdfFunctionHeaders();
            return RegisterUdfFunctionWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Registers one or more user-defined functions parsed from an existing user-defined function file for use in SQL statements.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Registers one or more user-defined functions parsed from an existing user-defined function file for use in SQL statements.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// RegisterUdfFunctionRequest
        /// </param>
        /// 
        /// <returns>
        /// RegisterUdfFunctionResponse
        /// </returns>
        public async Task<RegisterUdfFunctionResponse> RegisterUdfFunctionAsync(string namespace_, RegisterUdfFunctionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            RegisterUdfFunctionHeaders headers = new RegisterUdfFunctionHeaders();
            return await RegisterUdfFunctionWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI StartJob is deprecated
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates and starts a job instance.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// StartJobRequest
        /// </param>
        /// <param name="headers">
        /// StartJobHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartJobResponse
        /// </returns>
        [Obsolete("OpenAPI StartJob is deprecated")]
        // Deprecated
        public StartJobResponse StartJobWithOptions(string namespace_, StartJobRequest request, StartJobHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartJob",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI StartJob is deprecated
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates and starts a job instance.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// StartJobRequest
        /// </param>
        /// <param name="headers">
        /// StartJobHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartJobResponse
        /// </returns>
        [Obsolete("OpenAPI StartJob is deprecated")]
        // Deprecated
        public async Task<StartJobResponse> StartJobWithOptionsAsync(string namespace_, StartJobRequest request, StartJobHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartJob",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI StartJob is deprecated
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates and starts a job instance.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// StartJobRequest
        /// </param>
        /// 
        /// <returns>
        /// StartJobResponse
        /// </returns>
        [Obsolete("OpenAPI StartJob is deprecated")]
        // Deprecated
        public StartJobResponse StartJob(string namespace_, StartJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StartJobHeaders headers = new StartJobHeaders();
            return StartJobWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Deprecated</b></term>
        /// 
        /// OpenAPI StartJob is deprecated
        /// 
        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates and starts a job instance.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// StartJobRequest
        /// </param>
        /// 
        /// <returns>
        /// StartJobResponse
        /// </returns>
        [Obsolete("OpenAPI StartJob is deprecated")]
        // Deprecated
        public async Task<StartJobResponse> StartJobAsync(string namespace_, StartJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StartJobHeaders headers = new StartJobHeaders();
            return await StartJobWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Starts a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// StartJobWithParamsRequest
        /// </param>
        /// <param name="headers">
        /// StartJobWithParamsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartJobWithParamsResponse
        /// </returns>
        public StartJobWithParamsResponse StartJobWithParamsWithOptions(string namespace_, StartJobWithParamsRequest request, StartJobWithParamsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartJobWithParams",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs%3Astart",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartJobWithParamsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Starts a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// StartJobWithParamsRequest
        /// </param>
        /// <param name="headers">
        /// StartJobWithParamsHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartJobWithParamsResponse
        /// </returns>
        public async Task<StartJobWithParamsResponse> StartJobWithParamsWithOptionsAsync(string namespace_, StartJobWithParamsRequest request, StartJobWithParamsHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartJobWithParams",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs%3Astart",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartJobWithParamsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Starts a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// StartJobWithParamsRequest
        /// </param>
        /// 
        /// <returns>
        /// StartJobWithParamsResponse
        /// </returns>
        public StartJobWithParamsResponse StartJobWithParams(string namespace_, StartJobWithParamsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StartJobWithParamsHeaders headers = new StartJobWithParamsHeaders();
            return StartJobWithParamsWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Starts a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// StartJobWithParamsRequest
        /// </param>
        /// 
        /// <returns>
        /// StartJobWithParamsResponse
        /// </returns>
        public async Task<StartJobWithParamsResponse> StartJobWithParamsAsync(string namespace_, StartJobWithParamsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StartJobWithParamsHeaders headers = new StartJobWithParamsHeaders();
            return await StartJobWithParamsWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Starts a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you invoke this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and invoke the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// StartSessionClusterHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartSessionClusterResponse
        /// </returns>
        public StartSessionClusterResponse StartSessionClusterWithOptions(string namespace_, string sessionClusterName, StartSessionClusterHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartSessionCluster",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sessionclusters/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionClusterName) + "%3Astart",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartSessionClusterResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Starts a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you invoke this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and invoke the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// StartSessionClusterHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartSessionClusterResponse
        /// </returns>
        public async Task<StartSessionClusterResponse> StartSessionClusterWithOptionsAsync(string namespace_, string sessionClusterName, StartSessionClusterHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartSessionCluster",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sessionclusters/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionClusterName) + "%3Astart",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartSessionClusterResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Starts a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you invoke this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and invoke the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// StartSessionClusterResponse
        /// </returns>
        public StartSessionClusterResponse StartSessionCluster(string namespace_, string sessionClusterName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StartSessionClusterHeaders headers = new StartSessionClusterHeaders();
            return StartSessionClusterWithOptions(namespace_, sessionClusterName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Starts a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guidelines</b>: If you invoke this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and invoke the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header to help the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// StartSessionClusterResponse
        /// </returns>
        public async Task<StartSessionClusterResponse> StartSessionClusterAsync(string namespace_, string sessionClusterName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StartSessionClusterHeaders headers = new StartSessionClusterHeaders();
            return await StartSessionClusterWithOptionsAsync(namespace_, sessionClusterName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes an SQL data query script task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// StartSqlExecutionRequest
        /// </param>
        /// <param name="headers">
        /// StartSqlExecutionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartSqlExecutionResponse
        /// </returns>
        public StartSqlExecutionResponse StartSqlExecutionWithOptions(string namespace_, StartSqlExecutionRequest request, StartSqlExecutionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartSqlExecution",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-execution",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartSqlExecutionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes an SQL data query script task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// StartSqlExecutionRequest
        /// </param>
        /// <param name="headers">
        /// StartSqlExecutionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartSqlExecutionResponse
        /// </returns>
        public async Task<StartSqlExecutionResponse> StartSqlExecutionWithOptionsAsync(string namespace_, StartSqlExecutionRequest request, StartSqlExecutionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartSqlExecution",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-execution",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartSqlExecutionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes an SQL data query script task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// StartSqlExecutionRequest
        /// </param>
        /// 
        /// <returns>
        /// StartSqlExecutionResponse
        /// </returns>
        public StartSqlExecutionResponse StartSqlExecution(string namespace_, StartSqlExecutionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StartSqlExecutionHeaders headers = new StartSqlExecutionHeaders();
            return StartSqlExecutionWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Executes an SQL data query script task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// StartSqlExecutionRequest
        /// </param>
        /// 
        /// <returns>
        /// StartSqlExecutionResponse
        /// </returns>
        public async Task<StartSqlExecutionResponse> StartSqlExecutionAsync(string namespace_, StartSqlExecutionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StartSqlExecutionHeaders headers = new StartSqlExecutionHeaders();
            return await StartSqlExecutionWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops the scheduled plan of an application.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// StopApplyScheduledPlanHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StopApplyScheduledPlanResponse
        /// </returns>
        public StopApplyScheduledPlanResponse StopApplyScheduledPlanWithOptions(string namespace_, string scheduledPlanId, StopApplyScheduledPlanHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StopApplyScheduledPlan",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/scheduled-plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(scheduledPlanId) + "%3Astop",
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StopApplyScheduledPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops the scheduled plan of an application.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// StopApplyScheduledPlanHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StopApplyScheduledPlanResponse
        /// </returns>
        public async Task<StopApplyScheduledPlanResponse> StopApplyScheduledPlanWithOptionsAsync(string namespace_, string scheduledPlanId, StopApplyScheduledPlanHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StopApplyScheduledPlan",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/scheduled-plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(scheduledPlanId) + "%3Astop",
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StopApplyScheduledPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops the scheduled plan of an application.</para>
        /// </summary>
        /// 
        /// <returns>
        /// StopApplyScheduledPlanResponse
        /// </returns>
        public StopApplyScheduledPlanResponse StopApplyScheduledPlan(string namespace_, string scheduledPlanId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StopApplyScheduledPlanHeaders headers = new StopApplyScheduledPlanHeaders();
            return StopApplyScheduledPlanWithOptions(namespace_, scheduledPlanId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops the scheduled plan of an application.</para>
        /// </summary>
        /// 
        /// <returns>
        /// StopApplyScheduledPlanResponse
        /// </returns>
        public async Task<StopApplyScheduledPlanResponse> StopApplyScheduledPlanAsync(string namespace_, string scheduledPlanId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StopApplyScheduledPlanHeaders headers = new StopApplyScheduledPlanHeaders();
            return await StopApplyScheduledPlanWithOptionsAsync(namespace_, scheduledPlanId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Stops a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// StopJobRequest
        /// </param>
        /// <param name="headers">
        /// StopJobHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StopJobResponse
        /// </returns>
        public StopJobResponse StopJobWithOptions(string namespace_, string jobId, StopJobRequest request, StopJobHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StopJob",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId) + "%3Astop",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StopJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Stops a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// StopJobRequest
        /// </param>
        /// <param name="headers">
        /// StopJobHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StopJobResponse
        /// </returns>
        public async Task<StopJobResponse> StopJobWithOptionsAsync(string namespace_, string jobId, StopJobRequest request, StopJobHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StopJob",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId) + "%3Astop",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StopJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Stops a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// StopJobRequest
        /// </param>
        /// 
        /// <returns>
        /// StopJobResponse
        /// </returns>
        public StopJobResponse StopJob(string namespace_, string jobId, StopJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StopJobHeaders headers = new StopJobHeaders();
            return StopJobWithOptions(namespace_, jobId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a job instance.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Stops a job instance.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// StopJobRequest
        /// </param>
        /// 
        /// <returns>
        /// StopJobResponse
        /// </returns>
        public async Task<StopJobResponse> StopJobAsync(string namespace_, string jobId, StopJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StopJobHeaders headers = new StopJobHeaders();
            return await StopJobWithOptionsAsync(namespace_, jobId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Stops a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// StopSessionClusterHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StopSessionClusterResponse
        /// </returns>
        public StopSessionClusterResponse StopSessionClusterWithOptions(string namespace_, string sessionClusterName, StopSessionClusterHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StopSessionCluster",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sessionclusters/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionClusterName) + "%3Astop",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StopSessionClusterResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Stops a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="headers">
        /// StopSessionClusterHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StopSessionClusterResponse
        /// </returns>
        public async Task<StopSessionClusterResponse> StopSessionClusterWithOptionsAsync(string namespace_, string sessionClusterName, StopSessionClusterHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StopSessionCluster",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sessionclusters/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionClusterName) + "%3Astop",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StopSessionClusterResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Stops a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// StopSessionClusterResponse
        /// </returns>
        public StopSessionClusterResponse StopSessionCluster(string namespace_, string sessionClusterName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StopSessionClusterHeaders headers = new StopSessionClusterHeaders();
            return StopSessionClusterWithOptions(namespace_, sessionClusterName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Stops a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <returns>
        /// StopSessionClusterResponse
        /// </returns>
        public async Task<StopSessionClusterResponse> StopSessionClusterAsync(string namespace_, string sessionClusterName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StopSessionClusterHeaders headers = new StopSessionClusterHeaders();
            return await StopSessionClusterWithOptionsAsync(namespace_, sessionClusterName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops an SQL data query script task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// StopSqlExecutionRequest
        /// </param>
        /// <param name="headers">
        /// StopSqlExecutionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StopSqlExecutionResponse
        /// </returns>
        public StopSqlExecutionResponse StopSqlExecutionWithOptions(string namespace_, string sqlExecutionId, StopSqlExecutionRequest request, StopSqlExecutionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StopSqlExecution",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-execution/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sqlExecutionId) + "%3Astop",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StopSqlExecutionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops an SQL data query script task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// StopSqlExecutionRequest
        /// </param>
        /// <param name="headers">
        /// StopSqlExecutionHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StopSqlExecutionResponse
        /// </returns>
        public async Task<StopSqlExecutionResponse> StopSqlExecutionWithOptionsAsync(string namespace_, string sqlExecutionId, StopSqlExecutionRequest request, StopSqlExecutionHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StopSqlExecution",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-execution/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sqlExecutionId) + "%3Astop",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StopSqlExecutionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops an SQL data query script task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// StopSqlExecutionRequest
        /// </param>
        /// 
        /// <returns>
        /// StopSqlExecutionResponse
        /// </returns>
        public StopSqlExecutionResponse StopSqlExecution(string namespace_, string sqlExecutionId, StopSqlExecutionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StopSqlExecutionHeaders headers = new StopSqlExecutionHeaders();
            return StopSqlExecutionWithOptions(namespace_, sqlExecutionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops an SQL data query script task.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// StopSqlExecutionRequest
        /// </param>
        /// 
        /// <returns>
        /// StopSqlExecutionResponse
        /// </returns>
        public async Task<StopSqlExecutionResponse> StopSqlExecutionAsync(string namespace_, string sqlExecutionId, StopSqlExecutionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            StopSqlExecutionHeaders headers = new StopSqlExecutionHeaders();
            return await StopSqlExecutionWithOptionsAsync(namespace_, sqlExecutionId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>提交sql调试</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitSqlPreviewRequest
        /// </param>
        /// <param name="headers">
        /// SubmitSqlPreviewHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitSqlPreviewResponse
        /// </returns>
        public SubmitSqlPreviewResponse SubmitSqlPreviewWithOptions(string namespace_, SubmitSqlPreviewRequest request, SubmitSqlPreviewHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionClusterName))
            {
                query["sessionClusterName"] = request.SessionClusterName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitSqlPreview",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-preview/submit",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitSqlPreviewResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>提交sql调试</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitSqlPreviewRequest
        /// </param>
        /// <param name="headers">
        /// SubmitSqlPreviewHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SubmitSqlPreviewResponse
        /// </returns>
        public async Task<SubmitSqlPreviewResponse> SubmitSqlPreviewWithOptionsAsync(string namespace_, SubmitSqlPreviewRequest request, SubmitSqlPreviewHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SessionClusterName))
            {
                query["sessionClusterName"] = request.SessionClusterName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SubmitSqlPreview",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-preview/submit",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SubmitSqlPreviewResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>提交sql调试</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitSqlPreviewRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitSqlPreviewResponse
        /// </returns>
        public SubmitSqlPreviewResponse SubmitSqlPreview(string namespace_, SubmitSqlPreviewRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            SubmitSqlPreviewHeaders headers = new SubmitSqlPreviewHeaders();
            return SubmitSqlPreviewWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>提交sql调试</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SubmitSqlPreviewRequest
        /// </param>
        /// 
        /// <returns>
        /// SubmitSqlPreviewResponse
        /// </returns>
        public async Task<SubmitSqlPreviewResponse> SubmitSqlPreviewAsync(string namespace_, SubmitSqlPreviewRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            SubmitSqlPreviewHeaders headers = new SubmitSqlPreviewHeaders();
            return await SubmitSqlPreviewWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers an inspection.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Triggers an inspection.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// TriggerPatrolRequest
        /// </param>
        /// <param name="headers">
        /// TriggerPatrolHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TriggerPatrolResponse
        /// </returns>
        public TriggerPatrolResponse TriggerPatrolWithOptions(string namespace_, TriggerPatrolRequest request, TriggerPatrolHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScopeConfig))
            {
                body["scopeConfig"] = request.ScopeConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScopeType))
            {
                body["scopeType"] = request.ScopeType;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TriggerPatrol",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/patrol-reports/trigger",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<TriggerPatrolResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers an inspection.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Triggers an inspection.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// TriggerPatrolRequest
        /// </param>
        /// <param name="headers">
        /// TriggerPatrolHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TriggerPatrolResponse
        /// </returns>
        public async Task<TriggerPatrolResponse> TriggerPatrolWithOptionsAsync(string namespace_, TriggerPatrolRequest request, TriggerPatrolHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScopeConfig))
            {
                body["scopeConfig"] = request.ScopeConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScopeType))
            {
                body["scopeType"] = request.ScopeType;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TriggerPatrol",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/patrol-reports/trigger",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<TriggerPatrolResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers an inspection.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Triggers an inspection.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// TriggerPatrolRequest
        /// </param>
        /// 
        /// <returns>
        /// TriggerPatrolResponse
        /// </returns>
        public TriggerPatrolResponse TriggerPatrol(string namespace_, TriggerPatrolRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            TriggerPatrolHeaders headers = new TriggerPatrolHeaders();
            return TriggerPatrolWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers an inspection.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Triggers an inspection.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// TriggerPatrolRequest
        /// </param>
        /// 
        /// <returns>
        /// TriggerPatrolResponse
        /// </returns>
        public async Task<TriggerPatrolResponse> TriggerPatrolAsync(string namespace_, TriggerPatrolRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            TriggerPatrolHeaders headers = new TriggerPatrolHeaders();
            return await TriggerPatrolWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an Autopilot tuning policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateAutopilotPolicyRequest
        /// </param>
        /// <param name="headers">
        /// UpdateAutopilotPolicyHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateAutopilotPolicyResponse
        /// </returns>
        public UpdateAutopilotPolicyResponse UpdateAutopilotPolicyWithOptions(string namespace_, string deploymentId, UpdateAutopilotPolicyRequest request, UpdateAutopilotPolicyHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Enabled))
            {
                body["enabled"] = request.Enabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PolicyConfig))
            {
                body["policyConfig"] = request.PolicyConfig;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateAutopilotPolicy",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId) + "/autopilotpolicy-update",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateAutopilotPolicyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an Autopilot tuning policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateAutopilotPolicyRequest
        /// </param>
        /// <param name="headers">
        /// UpdateAutopilotPolicyHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateAutopilotPolicyResponse
        /// </returns>
        public async Task<UpdateAutopilotPolicyResponse> UpdateAutopilotPolicyWithOptionsAsync(string namespace_, string deploymentId, UpdateAutopilotPolicyRequest request, UpdateAutopilotPolicyHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Enabled))
            {
                body["enabled"] = request.Enabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PolicyConfig))
            {
                body["policyConfig"] = request.PolicyConfig;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateAutopilotPolicy",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId) + "/autopilotpolicy-update",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateAutopilotPolicyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an Autopilot tuning policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateAutopilotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateAutopilotPolicyResponse
        /// </returns>
        public UpdateAutopilotPolicyResponse UpdateAutopilotPolicy(string namespace_, string deploymentId, UpdateAutopilotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateAutopilotPolicyHeaders headers = new UpdateAutopilotPolicyHeaders();
            return UpdateAutopilotPolicyWithOptions(namespace_, deploymentId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an Autopilot tuning policy.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateAutopilotPolicyRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateAutopilotPolicyResponse
        /// </returns>
        public async Task<UpdateAutopilotPolicyResponse> UpdateAutopilotPolicyAsync(string namespace_, string deploymentId, UpdateAutopilotPolicyRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateAutopilotPolicyHeaders headers = new UpdateAutopilotPolicyHeaders();
            return await UpdateAutopilotPolicyWithOptionsAsync(namespace_, deploymentId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the information of a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDeploymentRequest
        /// </param>
        /// <param name="headers">
        /// UpdateDeploymentHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentResponse
        /// </returns>
        public UpdateDeploymentResponse UpdateDeploymentWithOptions(string namespace_, string deploymentId, UpdateDeploymentRequest request, UpdateDeploymentHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDeployment",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDeploymentResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the information of a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDeploymentRequest
        /// </param>
        /// <param name="headers">
        /// UpdateDeploymentHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentResponse
        /// </returns>
        public async Task<UpdateDeploymentResponse> UpdateDeploymentWithOptionsAsync(string namespace_, string deploymentId, UpdateDeploymentRequest request, UpdateDeploymentHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDeployment",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDeploymentResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the information of a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDeploymentRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentResponse
        /// </returns>
        public UpdateDeploymentResponse UpdateDeployment(string namespace_, string deploymentId, UpdateDeploymentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateDeploymentHeaders headers = new UpdateDeploymentHeaders();
            return UpdateDeploymentWithOptions(namespace_, deploymentId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of a deployed job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the information of a deployed job.</para>
        /// <remarks>
        /// <para><b>AI/Agent call guidelines</b>: If you call this OpenAPI in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated skill</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDeploymentRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentResponse
        /// </returns>
        public async Task<UpdateDeploymentResponse> UpdateDeploymentAsync(string namespace_, string deploymentId, UpdateDeploymentRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateDeploymentHeaders headers = new UpdateDeploymentHeaders();
            return await UpdateDeploymentWithOptionsAsync(namespace_, deploymentId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the details and configuration parameters of a deployment job by its name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDeploymentByNameRequest
        /// </param>
        /// <param name="headers">
        /// UpdateDeploymentByNameHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentByNameResponse
        /// </returns>
        public UpdateDeploymentByNameResponse UpdateDeploymentByNameWithOptions(string namespace_, UpdateDeploymentByNameRequest request, UpdateDeploymentByNameHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentName))
            {
                query["deploymentName"] = request.DeploymentName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDeploymentByName",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/updateDeployment/byName",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDeploymentByNameResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the details and configuration parameters of a deployment job by its name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDeploymentByNameRequest
        /// </param>
        /// <param name="headers">
        /// UpdateDeploymentByNameHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentByNameResponse
        /// </returns>
        public async Task<UpdateDeploymentByNameResponse> UpdateDeploymentByNameWithOptionsAsync(string namespace_, UpdateDeploymentByNameRequest request, UpdateDeploymentByNameHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DeploymentName))
            {
                query["deploymentName"] = request.DeploymentName;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDeploymentByName",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployments/updateDeployment/byName",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDeploymentByNameResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the details and configuration parameters of a deployment job by its name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDeploymentByNameRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentByNameResponse
        /// </returns>
        public UpdateDeploymentByNameResponse UpdateDeploymentByName(string namespace_, UpdateDeploymentByNameRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateDeploymentByNameHeaders headers = new UpdateDeploymentByNameHeaders();
            return UpdateDeploymentByNameWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the details and configuration parameters of a deployment job by its name.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDeploymentByNameRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentByNameResponse
        /// </returns>
        public async Task<UpdateDeploymentByNameResponse> UpdateDeploymentByNameAsync(string namespace_, UpdateDeploymentByNameRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateDeploymentByNameHeaders headers = new UpdateDeploymentByNameHeaders();
            return await UpdateDeploymentByNameWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an SQL or data ingestion job draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates an SQL or data ingestion job draft.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDeploymentDraftRequest
        /// </param>
        /// <param name="headers">
        /// UpdateDeploymentDraftHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentDraftResponse
        /// </returns>
        public UpdateDeploymentDraftResponse UpdateDeploymentDraftWithOptions(string namespace_, string deploymentDraftId, UpdateDeploymentDraftRequest request, UpdateDeploymentDraftHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDeploymentDraft",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentDraftId),
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDeploymentDraftResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an SQL or data ingestion job draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates an SQL or data ingestion job draft.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDeploymentDraftRequest
        /// </param>
        /// <param name="headers">
        /// UpdateDeploymentDraftHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentDraftResponse
        /// </returns>
        public async Task<UpdateDeploymentDraftResponse> UpdateDeploymentDraftWithOptionsAsync(string namespace_, string deploymentDraftId, UpdateDeploymentDraftRequest request, UpdateDeploymentDraftHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDeploymentDraft",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentDraftId),
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDeploymentDraftResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an SQL or data ingestion job draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates an SQL or data ingestion job draft.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDeploymentDraftRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentDraftResponse
        /// </returns>
        public UpdateDeploymentDraftResponse UpdateDeploymentDraft(string namespace_, string deploymentDraftId, UpdateDeploymentDraftRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateDeploymentDraftHeaders headers = new UpdateDeploymentDraftHeaders();
            return UpdateDeploymentDraftWithOptions(namespace_, deploymentDraftId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an SQL or data ingestion job draft.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates an SQL or data ingestion job draft.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDeploymentDraftRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentDraftResponse
        /// </returns>
        public async Task<UpdateDeploymentDraftResponse> UpdateDeploymentDraftAsync(string namespace_, string deploymentDraftId, UpdateDeploymentDraftRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateDeploymentDraftHeaders headers = new UpdateDeploymentDraftHeaders();
            return await UpdateDeploymentDraftWithOptionsAsync(namespace_, deploymentDraftId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a deployment target.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDeploymentTargetRequest
        /// </param>
        /// <param name="headers">
        /// UpdateDeploymentTargetHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentTargetResponse
        /// </returns>
        public UpdateDeploymentTargetResponse UpdateDeploymentTargetWithOptions(string namespace_, string deploymentTargetName, UpdateDeploymentTargetRequest request, UpdateDeploymentTargetHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDeploymentTarget",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-targets/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentTargetName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDeploymentTargetResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a deployment target.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDeploymentTargetRequest
        /// </param>
        /// <param name="headers">
        /// UpdateDeploymentTargetHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentTargetResponse
        /// </returns>
        public async Task<UpdateDeploymentTargetResponse> UpdateDeploymentTargetWithOptionsAsync(string namespace_, string deploymentTargetName, UpdateDeploymentTargetRequest request, UpdateDeploymentTargetHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDeploymentTarget",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-targets/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentTargetName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDeploymentTargetResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a deployment target.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDeploymentTargetRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentTargetResponse
        /// </returns>
        public UpdateDeploymentTargetResponse UpdateDeploymentTarget(string namespace_, string deploymentTargetName, UpdateDeploymentTargetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateDeploymentTargetHeaders headers = new UpdateDeploymentTargetHeaders();
            return UpdateDeploymentTargetWithOptions(namespace_, deploymentTargetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a deployment target.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateDeploymentTargetRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentTargetResponse
        /// </returns>
        public async Task<UpdateDeploymentTargetResponse> UpdateDeploymentTargetAsync(string namespace_, string deploymentTargetName, UpdateDeploymentTargetRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateDeploymentTargetHeaders headers = new UpdateDeploymentTargetHeaders();
            return await UpdateDeploymentTargetWithOptionsAsync(namespace_, deploymentTargetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a deployment target.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The original API operation for updating deployment targets only supported creating deployment targets for fixed or elastic resources. The new API operation supports updating deployment targets for fixed resources, elastic resources, or mixed pattern deployment targets.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you invoke this OpenAPI operation in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulation provided by the platform</a>. If you integrate the OpenAPI client and invoke the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDeploymentTargetV2Request
        /// </param>
        /// <param name="headers">
        /// UpdateDeploymentTargetV2Headers
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentTargetV2Response
        /// </returns>
        public UpdateDeploymentTargetV2Response UpdateDeploymentTargetV2WithOptions(string namespace_, string deploymentTargetName, UpdateDeploymentTargetV2Request request, UpdateDeploymentTargetV2Headers headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDeploymentTargetV2",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-targets/support-elastic/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentTargetName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDeploymentTargetV2Response>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a deployment target.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The original API operation for updating deployment targets only supported creating deployment targets for fixed or elastic resources. The new API operation supports updating deployment targets for fixed resources, elastic resources, or mixed pattern deployment targets.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you invoke this OpenAPI operation in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulation provided by the platform</a>. If you integrate the OpenAPI client and invoke the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDeploymentTargetV2Request
        /// </param>
        /// <param name="headers">
        /// UpdateDeploymentTargetV2Headers
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentTargetV2Response
        /// </returns>
        public async Task<UpdateDeploymentTargetV2Response> UpdateDeploymentTargetV2WithOptionsAsync(string namespace_, string deploymentTargetName, UpdateDeploymentTargetV2Request request, UpdateDeploymentTargetV2Headers headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateDeploymentTargetV2",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-targets/support-elastic/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(deploymentTargetName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateDeploymentTargetV2Response>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a deployment target.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The original API operation for updating deployment targets only supported creating deployment targets for fixed or elastic resources. The new API operation supports updating deployment targets for fixed resources, elastic resources, or mixed pattern deployment targets.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you invoke this OpenAPI operation in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulation provided by the platform</a>. If you integrate the OpenAPI client and invoke the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDeploymentTargetV2Request
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentTargetV2Response
        /// </returns>
        public UpdateDeploymentTargetV2Response UpdateDeploymentTargetV2(string namespace_, string deploymentTargetName, UpdateDeploymentTargetV2Request request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateDeploymentTargetV2Headers headers = new UpdateDeploymentTargetV2Headers();
            return UpdateDeploymentTargetV2WithOptions(namespace_, deploymentTargetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a deployment target.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>The original API operation for updating deployment targets only supported creating deployment targets for fixed or elastic resources. The new API operation supports updating deployment targets for fixed resources, elastic resources, or mixed pattern deployment targets.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you invoke this OpenAPI operation in automated scenarios such as AI assistants or code agents, we recommend that you install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulation provided by the platform</a>. If you integrate the OpenAPI client and invoke the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateDeploymentTargetV2Request
        /// </param>
        /// 
        /// <returns>
        /// UpdateDeploymentTargetV2Response
        /// </returns>
        public async Task<UpdateDeploymentTargetV2Response> UpdateDeploymentTargetV2Async(string namespace_, string deploymentTargetName, UpdateDeploymentTargetV2Request request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateDeploymentTargetV2Headers headers = new UpdateDeploymentTargetV2Headers();
            return await UpdateDeploymentTargetV2WithOptionsAsync(namespace_, deploymentTargetName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of a folder.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the information of a folder.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateFolderRequest
        /// </param>
        /// <param name="headers">
        /// UpdateFolderHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateFolderResponse
        /// </returns>
        public UpdateFolderResponse UpdateFolderWithOptions(string namespace_, string folderId, UpdateFolderRequest request, UpdateFolderHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateFolder",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/folder/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(folderId),
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateFolderResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of a folder.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the information of a folder.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateFolderRequest
        /// </param>
        /// <param name="headers">
        /// UpdateFolderHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateFolderResponse
        /// </returns>
        public async Task<UpdateFolderResponse> UpdateFolderWithOptionsAsync(string namespace_, string folderId, UpdateFolderRequest request, UpdateFolderHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateFolder",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/folder/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(folderId),
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateFolderResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of a folder.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the information of a folder.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateFolderRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateFolderResponse
        /// </returns>
        public UpdateFolderResponse UpdateFolder(string namespace_, string folderId, UpdateFolderRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateFolderHeaders headers = new UpdateFolderHeaders();
            return UpdateFolderWithOptions(namespace_, folderId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the information of a folder.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the information of a folder.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI/Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateFolderRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateFolderResponse
        /// </returns>
        public async Task<UpdateFolderResponse> UpdateFolderAsync(string namespace_, string folderId, UpdateFolderRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateFolderHeaders headers = new UpdateFolderHeaders();
            return await UpdateFolderWithOptionsAsync(namespace_, folderId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the permissions of one or more users in a specific project workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the permissions of one or more users in a specific project workspace.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMemberRequest
        /// </param>
        /// <param name="headers">
        /// UpdateMemberHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateMemberResponse
        /// </returns>
        public UpdateMemberResponse UpdateMemberWithOptions(string namespace_, UpdateMemberRequest request, UpdateMemberHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateMember",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/gateway/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/members",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateMemberResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the permissions of one or more users in a specific project workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the permissions of one or more users in a specific project workspace.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMemberRequest
        /// </param>
        /// <param name="headers">
        /// UpdateMemberHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateMemberResponse
        /// </returns>
        public async Task<UpdateMemberResponse> UpdateMemberWithOptionsAsync(string namespace_, UpdateMemberRequest request, UpdateMemberHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateMember",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/gateway/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/members",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateMemberResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the permissions of one or more users in a specific project workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the permissions of one or more users in a specific project workspace.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMemberRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateMemberResponse
        /// </returns>
        public UpdateMemberResponse UpdateMember(string namespace_, UpdateMemberRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateMemberHeaders headers = new UpdateMemberHeaders();
            return UpdateMemberWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the permissions of one or more users in a specific project workspace.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the permissions of one or more users in a specific project workspace.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMemberRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateMemberResponse
        /// </returns>
        public async Task<UpdateMemberResponse> UpdateMemberAsync(string namespace_, UpdateMemberRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateMemberHeaders headers = new UpdateMemberHeaders();
            return await UpdateMemberWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the inspection configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the inspection configuration.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated Skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdatePatrolConfigRequest
        /// </param>
        /// <param name="headers">
        /// UpdatePatrolConfigHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdatePatrolConfigResponse
        /// </returns>
        public UpdatePatrolConfigResponse UpdatePatrolConfigWithOptions(string namespace_, UpdatePatrolConfigRequest request, UpdatePatrolConfigHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Cron))
            {
                body["cron"] = request.Cron;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Enabled))
            {
                body["enabled"] = request.Enabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScopeConfig))
            {
                body["scopeConfig"] = request.ScopeConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScopeType))
            {
                body["scopeType"] = request.ScopeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Timezone))
            {
                body["timezone"] = request.Timezone;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdatePatrolConfig",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/patrol-config",
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdatePatrolConfigResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the inspection configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the inspection configuration.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated Skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdatePatrolConfigRequest
        /// </param>
        /// <param name="headers">
        /// UpdatePatrolConfigHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdatePatrolConfigResponse
        /// </returns>
        public async Task<UpdatePatrolConfigResponse> UpdatePatrolConfigWithOptionsAsync(string namespace_, UpdatePatrolConfigRequest request, UpdatePatrolConfigHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Cron))
            {
                body["cron"] = request.Cron;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Enabled))
            {
                body["enabled"] = request.Enabled;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScopeConfig))
            {
                body["scopeConfig"] = request.ScopeConfig;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScopeType))
            {
                body["scopeType"] = request.ScopeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Timezone))
            {
                body["timezone"] = request.Timezone;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdatePatrolConfig",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/autopilot/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/patrol-config",
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdatePatrolConfigResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the inspection configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the inspection configuration.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated Skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdatePatrolConfigRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdatePatrolConfigResponse
        /// </returns>
        public UpdatePatrolConfigResponse UpdatePatrolConfig(string namespace_, UpdatePatrolConfigRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdatePatrolConfigHeaders headers = new UpdatePatrolConfigHeaders();
            return UpdatePatrolConfigWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the inspection configuration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates the inspection configuration.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official platform-encapsulated Skill</a>. If you integrate the OpenAPI client and call it directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdatePatrolConfigRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdatePatrolConfigResponse
        /// </returns>
        public async Task<UpdatePatrolConfigResponse> UpdatePatrolConfigAsync(string namespace_, UpdatePatrolConfigRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdatePatrolConfigHeaders headers = new UpdatePatrolConfigHeaders();
            return await UpdatePatrolConfigWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a scheduled plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateScheduledPlanRequest
        /// </param>
        /// <param name="headers">
        /// UpdateScheduledPlanHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateScheduledPlanResponse
        /// </returns>
        public UpdateScheduledPlanResponse UpdateScheduledPlanWithOptions(string namespace_, string scheduledPlanId, UpdateScheduledPlanRequest request, UpdateScheduledPlanHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateScheduledPlan",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/scheduled-plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(scheduledPlanId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateScheduledPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a scheduled plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateScheduledPlanRequest
        /// </param>
        /// <param name="headers">
        /// UpdateScheduledPlanHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateScheduledPlanResponse
        /// </returns>
        public async Task<UpdateScheduledPlanResponse> UpdateScheduledPlanWithOptionsAsync(string namespace_, string scheduledPlanId, UpdateScheduledPlanRequest request, UpdateScheduledPlanHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateScheduledPlan",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/scheduled-plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(scheduledPlanId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateScheduledPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a scheduled plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateScheduledPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateScheduledPlanResponse
        /// </returns>
        public UpdateScheduledPlanResponse UpdateScheduledPlan(string namespace_, string scheduledPlanId, UpdateScheduledPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateScheduledPlanHeaders headers = new UpdateScheduledPlanHeaders();
            return UpdateScheduledPlanWithOptions(namespace_, scheduledPlanId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a scheduled plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateScheduledPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateScheduledPlanResponse
        /// </returns>
        public async Task<UpdateScheduledPlanResponse> UpdateScheduledPlanAsync(string namespace_, string scheduledPlanId, UpdateScheduledPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateScheduledPlanHeaders headers = new UpdateScheduledPlanHeaders();
            return await UpdateScheduledPlanWithOptionsAsync(namespace_, scheduledPlanId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate an OpenAPI client to call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSessionClusterRequest
        /// </param>
        /// <param name="headers">
        /// UpdateSessionClusterHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSessionClusterResponse
        /// </returns>
        public UpdateSessionClusterResponse UpdateSessionClusterWithOptions(string namespace_, string sessionClusterName, UpdateSessionClusterRequest request, UpdateSessionClusterHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSessionCluster",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sessionclusters/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionClusterName),
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSessionClusterResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate an OpenAPI client to call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSessionClusterRequest
        /// </param>
        /// <param name="headers">
        /// UpdateSessionClusterHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSessionClusterResponse
        /// </returns>
        public async Task<UpdateSessionClusterResponse> UpdateSessionClusterWithOptionsAsync(string namespace_, string sessionClusterName, UpdateSessionClusterRequest request, UpdateSessionClusterHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSessionCluster",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sessionclusters/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sessionClusterName),
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSessionClusterResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate an OpenAPI client to call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSessionClusterRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSessionClusterResponse
        /// </returns>
        public UpdateSessionClusterResponse UpdateSessionCluster(string namespace_, string sessionClusterName, UpdateSessionClusterRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateSessionClusterHeaders headers = new UpdateSessionClusterHeaders();
            return UpdateSessionClusterWithOptions(namespace_, sessionClusterName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a session cluster.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates a session cluster.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate an OpenAPI client to call the API operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent header of the request. This helps the platform continuously improve support for AI and agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateSessionClusterRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSessionClusterResponse
        /// </returns>
        public async Task<UpdateSessionClusterResponse> UpdateSessionClusterAsync(string namespace_, string sessionClusterName, UpdateSessionClusterRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateSessionClusterHeaders headers = new UpdateSessionClusterHeaders();
            return await UpdateSessionClusterWithOptionsAsync(namespace_, sessionClusterName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a created SQL query script.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateSqlFileRequest
        /// </param>
        /// <param name="headers">
        /// UpdateSqlFileHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSqlFileResponse
        /// </returns>
        public UpdateSqlFileResponse UpdateSqlFileWithOptions(string namespace_, string sqlFileId, UpdateSqlFileRequest request, UpdateSqlFileHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSqlFile",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-file/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sqlFileId),
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSqlFileResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a created SQL query script.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateSqlFileRequest
        /// </param>
        /// <param name="headers">
        /// UpdateSqlFileHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateSqlFileResponse
        /// </returns>
        public async Task<UpdateSqlFileResponse> UpdateSqlFileWithOptionsAsync(string namespace_, string sqlFileId, UpdateSqlFileRequest request, UpdateSqlFileHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateSqlFile",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-file/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sqlFileId),
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateSqlFileResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a created SQL query script.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateSqlFileRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSqlFileResponse
        /// </returns>
        public UpdateSqlFileResponse UpdateSqlFile(string namespace_, string sqlFileId, UpdateSqlFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateSqlFileHeaders headers = new UpdateSqlFileHeaders();
            return UpdateSqlFileWithOptions(namespace_, sqlFileId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a created SQL query script.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateSqlFileRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateSqlFileResponse
        /// </returns>
        public async Task<UpdateSqlFileResponse> UpdateSqlFileAsync(string namespace_, string sqlFileId, UpdateSqlFileRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateSqlFileHeaders headers = new UpdateSqlFileHeaders();
            return await UpdateSqlFileWithOptionsAsync(namespace_, sqlFileId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an existing custom function file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates an existing custom function file.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateUdfArtifactRequest
        /// </param>
        /// <param name="headers">
        /// UpdateUdfArtifactHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateUdfArtifactResponse
        /// </returns>
        public UpdateUdfArtifactResponse UpdateUdfArtifactWithOptions(string namespace_, string udfArtifactName, UpdateUdfArtifactRequest request, UpdateUdfArtifactHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateUdfArtifact",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/udfartifacts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(udfArtifactName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateUdfArtifactResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an existing custom function file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates an existing custom function file.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateUdfArtifactRequest
        /// </param>
        /// <param name="headers">
        /// UpdateUdfArtifactHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateUdfArtifactResponse
        /// </returns>
        public async Task<UpdateUdfArtifactResponse> UpdateUdfArtifactWithOptionsAsync(string namespace_, string udfArtifactName, UpdateUdfArtifactRequest request, UpdateUdfArtifactHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateUdfArtifact",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/udfartifacts/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(udfArtifactName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateUdfArtifactResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an existing custom function file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates an existing custom function file.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateUdfArtifactRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateUdfArtifactResponse
        /// </returns>
        public UpdateUdfArtifactResponse UpdateUdfArtifact(string namespace_, string udfArtifactName, UpdateUdfArtifactRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateUdfArtifactHeaders headers = new UpdateUdfArtifactHeaders();
            return UpdateUdfArtifactWithOptions(namespace_, udfArtifactName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates an existing custom function file.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates an existing custom function file.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: When calling this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client to call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateUdfArtifactRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateUdfArtifactResponse
        /// </returns>
        public async Task<UpdateUdfArtifactResponse> UpdateUdfArtifactAsync(string namespace_, string udfArtifactName, UpdateUdfArtifactRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateUdfArtifactHeaders headers = new UpdateUdfArtifactHeaders();
            return await UpdateUdfArtifactWithOptionsAsync(namespace_, udfArtifactName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a project-level variable.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates a project-level variable.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateVariableRequest
        /// </param>
        /// <param name="headers">
        /// UpdateVariableHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateVariableResponse
        /// </returns>
        public UpdateVariableResponse UpdateVariableWithOptions(string namespace_, string name, UpdateVariableRequest request, UpdateVariableHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateVariable",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/variables/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateVariableResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a project-level variable.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates a project-level variable.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateVariableRequest
        /// </param>
        /// <param name="headers">
        /// UpdateVariableHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateVariableResponse
        /// </returns>
        public async Task<UpdateVariableResponse> UpdateVariableWithOptionsAsync(string namespace_, string name, UpdateVariableRequest request, UpdateVariableHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateVariable",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/variables/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(name),
                Method = "PATCH",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateVariableResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a project-level variable.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates a project-level variable.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateVariableRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateVariableResponse
        /// </returns>
        public UpdateVariableResponse UpdateVariable(string namespace_, string name, UpdateVariableRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateVariableHeaders headers = new UpdateVariableHeaders();
            return UpdateVariableWithOptions(namespace_, name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a project-level variable.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Updates a project-level variable.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateVariableRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateVariableResponse
        /// </returns>
        public async Task<UpdateVariableResponse> UpdateVariableAsync(string namespace_, string name, UpdateVariableRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            UpdateVariableHeaders headers = new UpdateVariableHeaders();
            return await UpdateVariableWithOptionsAsync(namespace_, name, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Asynchronously performs a deep check on a Flink job draft, including syntax checks and resource configuration validation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation asynchronously performs a deep validation on a job draft. It is used to check the end-to-end compliance and compatibility of job draft configurations that have not been submitted for deployment.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent of the request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidateDeploymentDraftAsyncRequest
        /// </param>
        /// <param name="headers">
        /// ValidateDeploymentDraftAsyncHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ValidateDeploymentDraftAsyncResponse
        /// </returns>
        public ValidateDeploymentDraftAsyncResponse ValidateDeploymentDraftAsyncWithOptions(string namespace_, ValidateDeploymentDraftAsyncRequest request, ValidateDeploymentDraftAsyncHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ValidateDeploymentDraftAsync",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/async-validate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ValidateDeploymentDraftAsyncResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Asynchronously performs a deep check on a Flink job draft, including syntax checks and resource configuration validation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation asynchronously performs a deep validation on a job draft. It is used to check the end-to-end compliance and compatibility of job draft configurations that have not been submitted for deployment.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent of the request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidateDeploymentDraftAsyncRequest
        /// </param>
        /// <param name="headers">
        /// ValidateDeploymentDraftAsyncHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ValidateDeploymentDraftAsyncResponse
        /// </returns>
        public async Task<ValidateDeploymentDraftAsyncResponse> ValidateDeploymentDraftAsyncWithOptionsAsync(string namespace_, ValidateDeploymentDraftAsyncRequest request, ValidateDeploymentDraftAsyncHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ValidateDeploymentDraftAsync",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/deployment-drafts/async-validate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ValidateDeploymentDraftAsyncResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Asynchronously performs a deep check on a Flink job draft, including syntax checks and resource configuration validation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation asynchronously performs a deep validation on a job draft. It is used to check the end-to-end compliance and compatibility of job draft configurations that have not been submitted for deployment.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent of the request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidateDeploymentDraftAsyncRequest
        /// </param>
        /// 
        /// <returns>
        /// ValidateDeploymentDraftAsyncResponse
        /// </returns>
        public ValidateDeploymentDraftAsyncResponse ValidateDeploymentDraftAsync(string namespace_, ValidateDeploymentDraftAsyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ValidateDeploymentDraftAsyncHeaders headers = new ValidateDeploymentDraftAsyncHeaders();
            return ValidateDeploymentDraftAsyncWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Asynchronously performs a deep check on a Flink job draft, including syntax checks and resource configuration validation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>This operation asynchronously performs a deep validation on a job draft. It is used to check the end-to-end compliance and compatibility of job draft configurations that have not been submitted for deployment.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this API operation in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill provided by the platform</a>. If you integrate the OpenAPI client and call the operation directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent of the request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidateDeploymentDraftAsyncRequest
        /// </param>
        /// 
        /// <returns>
        /// ValidateDeploymentDraftAsyncResponse
        /// </returns>
        public async Task<ValidateDeploymentDraftAsyncResponse> ValidateDeploymentDraftAsyncAsync(string namespace_, ValidateDeploymentDraftAsyncRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ValidateDeploymentDraftAsyncHeaders headers = new ValidateDeploymentDraftAsyncHeaders();
            return await ValidateDeploymentDraftAsyncWithOptionsAsync(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Validates the SQL job code.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Validates the SQL job code.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidateSqlStatementRequest
        /// </param>
        /// <param name="headers">
        /// ValidateSqlStatementHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ValidateSqlStatementResponse
        /// </returns>
        public ValidateSqlStatementResponse ValidateSqlStatementWithOptions(string namespace_, ValidateSqlStatementRequest request, ValidateSqlStatementHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ValidateSqlStatement",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-statement/validate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ValidateSqlStatementResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Validates the SQL job code.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Validates the SQL job code.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidateSqlStatementRequest
        /// </param>
        /// <param name="headers">
        /// ValidateSqlStatementHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ValidateSqlStatementResponse
        /// </returns>
        public async Task<ValidateSqlStatementResponse> ValidateSqlStatementWithOptionsAsync(string namespace_, ValidateSqlStatementRequest request, ValidateSqlStatementHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.Workspace))
            {
                realHeaders["workspace"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.Workspace);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ValidateSqlStatement",
                Version = "2022-07-18",
                Protocol = "HTTPS",
                Pathname = "/api/v2/namespaces/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(namespace_) + "/sql-statement/validate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ValidateSqlStatementResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Validates the SQL job code.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Validates the SQL job code.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidateSqlStatementRequest
        /// </param>
        /// 
        /// <returns>
        /// ValidateSqlStatementResponse
        /// </returns>
        public ValidateSqlStatementResponse ValidateSqlStatement(string namespace_, ValidateSqlStatementRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ValidateSqlStatementHeaders headers = new ValidateSqlStatementHeaders();
            return ValidateSqlStatementWithOptions(namespace_, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Validates the SQL job code.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Validates the SQL job code.</para>
        /// <remarks>
        /// <para><b>AI/Agent invocation guide</b>: If you call this OpenAPI in automated scenarios such as AI assistants or Code Agents, install and use the <a href="https://skills.aliyun.com/skills/alibabacloud-flink-workspace-ops">official skill encapsulated by the platform</a>. If you integrate the OpenAPI client and call the API directly, include the AlibabaCloud-Agent-Skills/custom identifier in the User-Agent request header. This helps the platform continuously improve support for AI and Agent scenarios.</para>
        /// </remarks>
        /// </description>
        /// 
        /// <param name="request">
        /// ValidateSqlStatementRequest
        /// </param>
        /// 
        /// <returns>
        /// ValidateSqlStatementResponse
        /// </returns>
        public async Task<ValidateSqlStatementResponse> ValidateSqlStatementAsync(string namespace_, ValidateSqlStatementRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ValidateSqlStatementHeaders headers = new ValidateSqlStatementHeaders();
            return await ValidateSqlStatementWithOptionsAsync(namespace_, request, headers, runtime);
        }

    }
}
