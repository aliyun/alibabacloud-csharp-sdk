// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

using Tea;
using Tea.Utils;

using AlibabaCloud.SDK.MaxCompute20220104.Models;

namespace AlibabaCloud.SDK.MaxCompute20220104
{
    public class Client : AlibabaCloud.OpenApiClient.Client
    {

        public Client(AlibabaCloud.OpenApiClient.Models.Config config): base(config)
        {
            this._productId = "MaxCompute";
            AlibabaCloud.GatewayPop.Client gatewayClient = new AlibabaCloud.GatewayPop.Client();
            this._spi = gatewayClient;
            this._endpointRule = "regional";
            this._endpointMap = new Dictionary<string, string>
            {
                {"ap-northeast-1", "maxcompute.aliyuncs.com"},
                {"ap-northeast-2-pop", "maxcompute.aliyuncs.com"},
                {"ap-south-1", "maxcompute.aliyuncs.com"},
                {"ap-southeast-1", "maxcompute.aliyuncs.com"},
                {"ap-southeast-2", "maxcompute.aliyuncs.com"},
                {"ap-southeast-3", "maxcompute.aliyuncs.com"},
                {"ap-southeast-5", "maxcompute.aliyuncs.com"},
                {"cn-beijing", "maxcompute.aliyuncs.com"},
                {"cn-beijing-finance-1", "maxcompute.aliyuncs.com"},
                {"cn-beijing-finance-pop", "maxcompute.aliyuncs.com"},
                {"cn-beijing-gov-1", "maxcompute.aliyuncs.com"},
                {"cn-beijing-nu16-b01", "maxcompute.aliyuncs.com"},
                {"cn-chengdu", "maxcompute.aliyuncs.com"},
                {"cn-edge-1", "maxcompute.aliyuncs.com"},
                {"cn-fujian", "maxcompute.aliyuncs.com"},
                {"cn-haidian-cm12-c01", "maxcompute.aliyuncs.com"},
                {"cn-hangzhou", "maxcompute.aliyuncs.com"},
                {"cn-hangzhou-bj-b01", "maxcompute.aliyuncs.com"},
                {"cn-hangzhou-finance", "maxcompute.aliyuncs.com"},
                {"cn-hangzhou-internal-prod-1", "maxcompute.aliyuncs.com"},
                {"cn-hangzhou-internal-test-1", "maxcompute.aliyuncs.com"},
                {"cn-hangzhou-internal-test-2", "maxcompute.aliyuncs.com"},
                {"cn-hangzhou-internal-test-3", "maxcompute.aliyuncs.com"},
                {"cn-hangzhou-test-306", "maxcompute.aliyuncs.com"},
                {"cn-hongkong", "maxcompute.aliyuncs.com"},
                {"cn-hongkong-finance-pop", "maxcompute.aliyuncs.com"},
                {"cn-huhehaote", "maxcompute.aliyuncs.com"},
                {"cn-north-2-gov-1", "maxcompute.aliyuncs.com"},
                {"cn-qingdao", "maxcompute.aliyuncs.com"},
                {"cn-qingdao-nebula", "maxcompute.aliyuncs.com"},
                {"cn-shanghai", "maxcompute.aliyuncs.com"},
                {"cn-shanghai-et15-b01", "maxcompute.aliyuncs.com"},
                {"cn-shanghai-et2-b01", "maxcompute.aliyuncs.com"},
                {"cn-shanghai-finance-1", "maxcompute.aliyuncs.com"},
                {"cn-shanghai-inner", "maxcompute.aliyuncs.com"},
                {"cn-shanghai-internal-test-1", "maxcompute.aliyuncs.com"},
                {"cn-shenzhen", "maxcompute.aliyuncs.com"},
                {"cn-shenzhen-finance-1", "maxcompute.aliyuncs.com"},
                {"cn-shenzhen-inner", "maxcompute.aliyuncs.com"},
                {"cn-shenzhen-st4-d01", "maxcompute.aliyuncs.com"},
                {"cn-shenzhen-su18-b01", "maxcompute.aliyuncs.com"},
                {"cn-wuhan", "maxcompute.aliyuncs.com"},
                {"cn-yushanfang", "maxcompute.aliyuncs.com"},
                {"cn-zhangbei-na61-b01", "maxcompute.aliyuncs.com"},
                {"cn-zhangjiakou", "maxcompute.aliyuncs.com"},
                {"cn-zhangjiakou-na62-a01", "maxcompute.aliyuncs.com"},
                {"cn-zhengzhou-nebula-1", "maxcompute.aliyuncs.com"},
                {"eu-central-1", "maxcompute.aliyuncs.com"},
                {"eu-west-1", "maxcompute.aliyuncs.com"},
                {"eu-west-1-oxs", "maxcompute.aliyuncs.com"},
                {"me-east-1", "maxcompute.aliyuncs.com"},
                {"rus-west-1-pop", "maxcompute.aliyuncs.com"},
                {"us-east-1", "maxcompute.aliyuncs.com"},
                {"us-west-1", "maxcompute.aliyuncs.com"},
            };
            CheckConfig(config);
            this._endpoint = GetEndpoint("maxcompute", _regionId, _endpointRule, _network, _suffix, _endpointMap, _endpoint);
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
        /// <para>Immediately activates a quota plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, ensure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs.</para>
        /// </description>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ApplyComputeQuotaPlanResponse
        /// </returns>
        public ApplyComputeQuotaPlanResponse ApplyComputeQuotaPlanWithOptions(string nickname, string planName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ApplyComputeQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaPlan/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planName) + "/apply",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ApplyComputeQuotaPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Immediately activates a quota plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, ensure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs.</para>
        /// </description>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ApplyComputeQuotaPlanResponse
        /// </returns>
        public async Task<ApplyComputeQuotaPlanResponse> ApplyComputeQuotaPlanWithOptionsAsync(string nickname, string planName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ApplyComputeQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaPlan/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planName) + "/apply",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ApplyComputeQuotaPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Immediately activates a quota plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, ensure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs.</para>
        /// </description>
        /// 
        /// <returns>
        /// ApplyComputeQuotaPlanResponse
        /// </returns>
        public ApplyComputeQuotaPlanResponse ApplyComputeQuotaPlan(string nickname, string planName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ApplyComputeQuotaPlanWithOptions(nickname, planName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Immediately activates a quota plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, ensure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs.</para>
        /// </description>
        /// 
        /// <returns>
        /// ApplyComputeQuotaPlanResponse
        /// </returns>
        public async Task<ApplyComputeQuotaPlanResponse> ApplyComputeQuotaPlanAsync(string nickname, string planName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ApplyComputeQuotaPlanWithOptionsAsync(nickname, planName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops the ongoing agent generation in a specified conversation and clears pending confirmation operations.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelAgentChatRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelAgentChatResponse
        /// </returns>
        public CancelAgentChatResponse CancelAgentChatWithOptions(CancelAgentChatRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentType))
            {
                body["agentType"] = request.AgentType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConversationId))
            {
                body["conversationId"] = request.ConversationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedTurnId))
            {
                body["expectedTurnId"] = request.ExpectedTurnId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelAgentChat",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/ai/chat/cancel",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelAgentChatResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops the ongoing agent generation in a specified conversation and clears pending confirmation operations.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelAgentChatRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CancelAgentChatResponse
        /// </returns>
        public async Task<CancelAgentChatResponse> CancelAgentChatWithOptionsAsync(CancelAgentChatRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentType))
            {
                body["agentType"] = request.AgentType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConversationId))
            {
                body["conversationId"] = request.ConversationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExpectedTurnId))
            {
                body["expectedTurnId"] = request.ExpectedTurnId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CancelAgentChat",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/ai/chat/cancel",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CancelAgentChatResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops the ongoing agent generation in a specified conversation and clears pending confirmation operations.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelAgentChatRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelAgentChatResponse
        /// </returns>
        public CancelAgentChatResponse CancelAgentChat(CancelAgentChatRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CancelAgentChatWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops the ongoing agent generation in a specified conversation and clears pending confirmation operations.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CancelAgentChatRequest
        /// </param>
        /// 
        /// <returns>
        /// CancelAgentChatResponse
        /// </returns>
        public async Task<CancelAgentChatResponse> CancelAgentChatAsync(CancelAgentChatRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CancelAgentChatWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Provides the public endpoint for the MaxAgent service.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls this API to use the MaxAgent intelligent service, which provides features such as product consultation, business data query, and job diagnostics for MaxCompute. The API streams the agent\&quot;s reasoning process, reply messages, and artifact events by using Server-Sent Events (SSE). Multiple calls with the same chatId share the same conversation context.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ChatSseRequest
        /// </param>
        /// <param name="headers">
        /// ChatSseHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ChatSseResponse
        /// </returns>
        public ChatSseResponse ChatSseWithOptions(ChatSseRequest request, ChatSseHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentType))
            {
                query["agentType"] = request.AgentType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AnalysisMode))
            {
                query["analysisMode"] = request.AnalysisMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AnalysisRunId))
            {
                query["analysisRunId"] = request.AnalysisRunId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChatId))
            {
                query["chatId"] = request.ChatId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CommandId))
            {
                query["commandId"] = request.CommandId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardContext))
            {
                query["dashboardContext"] = request.DashboardContext;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectName))
            {
                query["projectName"] = request.ProjectName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectSchemaModel))
            {
                query["projectSchemaModel"] = request.ProjectSchemaModel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                query["prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportOnCompletion))
            {
                query["reportOnCompletion"] = request.ReportOnCompletion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SchemaName))
            {
                query["schemaName"] = request.SchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SemanticPackId))
            {
                query["semanticPackId"] = request.SemanticPackId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                query["source"] = request.Source;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.AkProven))
            {
                realHeaders["AkProven"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.AkProven);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XAcsAcceptLanguage))
            {
                realHeaders["x-acs-accept-language"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XAcsAcceptLanguage);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ChatSse",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/ai/chat/sse",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "string",
            };
            return TeaModel.ToObject<ChatSseResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Provides the public endpoint for the MaxAgent service.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls this API to use the MaxAgent intelligent service, which provides features such as product consultation, business data query, and job diagnostics for MaxCompute. The API streams the agent\&quot;s reasoning process, reply messages, and artifact events by using Server-Sent Events (SSE). Multiple calls with the same chatId share the same conversation context.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ChatSseRequest
        /// </param>
        /// <param name="headers">
        /// ChatSseHeaders
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ChatSseResponse
        /// </returns>
        public async Task<ChatSseResponse> ChatSseWithOptionsAsync(ChatSseRequest request, ChatSseHeaders headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentType))
            {
                query["agentType"] = request.AgentType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AnalysisMode))
            {
                query["analysisMode"] = request.AnalysisMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AnalysisRunId))
            {
                query["analysisRunId"] = request.AnalysisRunId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChatId))
            {
                query["chatId"] = request.ChatId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CommandId))
            {
                query["commandId"] = request.CommandId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DashboardContext))
            {
                query["dashboardContext"] = request.DashboardContext;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectName))
            {
                query["projectName"] = request.ProjectName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectSchemaModel))
            {
                query["projectSchemaModel"] = request.ProjectSchemaModel;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prompt))
            {
                query["prompt"] = request.Prompt;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ReportOnCompletion))
            {
                query["reportOnCompletion"] = request.ReportOnCompletion;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SchemaName))
            {
                query["schemaName"] = request.SchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SemanticPackId))
            {
                query["semanticPackId"] = request.SemanticPackId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Source))
            {
                query["source"] = request.Source;
            }
            Dictionary<string, string> realHeaders = new Dictionary<string, string>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.CommonHeaders))
            {
                realHeaders = headers.CommonHeaders;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.AkProven))
            {
                realHeaders["AkProven"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.AkProven);
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(headers.XAcsAcceptLanguage))
            {
                realHeaders["x-acs-accept-language"] = AlibabaCloud.TeaUtil.Common.ToJSONString(headers.XAcsAcceptLanguage);
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = realHeaders,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ChatSse",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/ai/chat/sse",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "string",
            };
            return TeaModel.ToObject<ChatSseResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Provides the public endpoint for the MaxAgent service.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls this API to use the MaxAgent intelligent service, which provides features such as product consultation, business data query, and job diagnostics for MaxCompute. The API streams the agent\&quot;s reasoning process, reply messages, and artifact events by using Server-Sent Events (SSE). Multiple calls with the same chatId share the same conversation context.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ChatSseRequest
        /// </param>
        /// 
        /// <returns>
        /// ChatSseResponse
        /// </returns>
        public ChatSseResponse ChatSse(ChatSseRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ChatSseHeaders headers = new ChatSseHeaders();
            return ChatSseWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Provides the public endpoint for the MaxAgent service.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Calls this API to use the MaxAgent intelligent service, which provides features such as product consultation, business data query, and job diagnostics for MaxCompute. The API streams the agent\&quot;s reasoning process, reply messages, and artifact events by using Server-Sent Events (SSE). Multiple calls with the same chatId share the same conversation context.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ChatSseRequest
        /// </param>
        /// 
        /// <returns>
        /// ChatSseResponse
        /// </returns>
        public async Task<ChatSseResponse> ChatSseAsync(ChatSseRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            ChatSseHeaders headers = new ChatSseHeaders();
            return await ChatSseWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a named plan for an existing compute level-1 quota to save the compute unit (CU) allocation for the level-1 quota and all existing level-2 quotas. After the plan is created, you can use the associated scheduling operation to configure the execution time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of elastic reserved CUs in MaxCompute.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The level-2 quota CU configuration in the request failed validation.
        /// <b>Solution</b> The sum of <c>minCU</c> for all level-2 quotas must equal the <c>minCU</c> of the level-1 quota, and the <c>maxCU</c> of each level-2 quota must be greater than or equal to its <c>minCU</c>. Modify the request based on the specific values in the <c>Message</c> and try again.</para>
        /// <h3><c>QUOTA_PLAN_DUPLICATE</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The sub-quota configuration of the plan to be created duplicates an existing plan.
        /// <b>Solution</b> The <c>Message</c> provides the names of the existing plan and the plan to be created. Call <c>ListComputeQuotaPlan</c> to query the plans under the same quota and compare the corresponding sub-quota configurations. If an existing plan meets your requirements, you can reuse it. Changing only the plan name does not resolve the configuration duplication. After using <c>UpdateComputeSubQuota</c>, re-query the Default plan and compare again.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateComputeQuotaPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateComputeQuotaPlanResponse
        /// </returns>
        public CreateComputeQuotaPlanResponse CreateComputeQuotaPlanWithOptions(string nickname, CreateComputeQuotaPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Quota))
            {
                body["quota"] = request.Quota;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateComputeQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaPlan",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateComputeQuotaPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a named plan for an existing compute level-1 quota to save the compute unit (CU) allocation for the level-1 quota and all existing level-2 quotas. After the plan is created, you can use the associated scheduling operation to configure the execution time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of elastic reserved CUs in MaxCompute.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The level-2 quota CU configuration in the request failed validation.
        /// <b>Solution</b> The sum of <c>minCU</c> for all level-2 quotas must equal the <c>minCU</c> of the level-1 quota, and the <c>maxCU</c> of each level-2 quota must be greater than or equal to its <c>minCU</c>. Modify the request based on the specific values in the <c>Message</c> and try again.</para>
        /// <h3><c>QUOTA_PLAN_DUPLICATE</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The sub-quota configuration of the plan to be created duplicates an existing plan.
        /// <b>Solution</b> The <c>Message</c> provides the names of the existing plan and the plan to be created. Call <c>ListComputeQuotaPlan</c> to query the plans under the same quota and compare the corresponding sub-quota configurations. If an existing plan meets your requirements, you can reuse it. Changing only the plan name does not resolve the configuration duplication. After using <c>UpdateComputeSubQuota</c>, re-query the Default plan and compare again.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateComputeQuotaPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateComputeQuotaPlanResponse
        /// </returns>
        public async Task<CreateComputeQuotaPlanResponse> CreateComputeQuotaPlanWithOptionsAsync(string nickname, CreateComputeQuotaPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Quota))
            {
                body["quota"] = request.Quota;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateComputeQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaPlan",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateComputeQuotaPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a named plan for an existing compute level-1 quota to save the compute unit (CU) allocation for the level-1 quota and all existing level-2 quotas. After the plan is created, you can use the associated scheduling operation to configure the execution time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of elastic reserved CUs in MaxCompute.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The level-2 quota CU configuration in the request failed validation.
        /// <b>Solution</b> The sum of <c>minCU</c> for all level-2 quotas must equal the <c>minCU</c> of the level-1 quota, and the <c>maxCU</c> of each level-2 quota must be greater than or equal to its <c>minCU</c>. Modify the request based on the specific values in the <c>Message</c> and try again.</para>
        /// <h3><c>QUOTA_PLAN_DUPLICATE</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The sub-quota configuration of the plan to be created duplicates an existing plan.
        /// <b>Solution</b> The <c>Message</c> provides the names of the existing plan and the plan to be created. Call <c>ListComputeQuotaPlan</c> to query the plans under the same quota and compare the corresponding sub-quota configurations. If an existing plan meets your requirements, you can reuse it. Changing only the plan name does not resolve the configuration duplication. After using <c>UpdateComputeSubQuota</c>, re-query the Default plan and compare again.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateComputeQuotaPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateComputeQuotaPlanResponse
        /// </returns>
        public CreateComputeQuotaPlanResponse CreateComputeQuotaPlan(string nickname, CreateComputeQuotaPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateComputeQuotaPlanWithOptions(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a named plan for an existing compute level-1 quota to save the compute unit (CU) allocation for the level-1 quota and all existing level-2 quotas. After the plan is created, you can use the associated scheduling operation to configure the execution time.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of elastic reserved CUs in MaxCompute.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The level-2 quota CU configuration in the request failed validation.
        /// <b>Solution</b> The sum of <c>minCU</c> for all level-2 quotas must equal the <c>minCU</c> of the level-1 quota, and the <c>maxCU</c> of each level-2 quota must be greater than or equal to its <c>minCU</c>. Modify the request based on the specific values in the <c>Message</c> and try again.</para>
        /// <h3><c>QUOTA_PLAN_DUPLICATE</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The sub-quota configuration of the plan to be created duplicates an existing plan.
        /// <b>Solution</b> The <c>Message</c> provides the names of the existing plan and the plan to be created. Call <c>ListComputeQuotaPlan</c> to query the plans under the same quota and compare the corresponding sub-quota configurations. If an existing plan meets your requirements, you can reuse it. Changing only the plan name does not resolve the configuration duplication. After using <c>UpdateComputeSubQuota</c>, re-query the Default plan and compare again.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateComputeQuotaPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateComputeQuotaPlanResponse
        /// </returns>
        public async Task<CreateComputeQuotaPlanResponse> CreateComputeQuotaPlanAsync(string nickname, CreateComputeQuotaPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateComputeQuotaPlanWithOptionsAsync(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a data source for data migration from the data source to MaxCompute by using MMA.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateMmsDataSourceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsDataSourceResponse
        /// </returns>
        public CreateMmsDataSourceResponse CreateMmsDataSourceWithOptions(CreateMmsDataSourceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Networklink))
            {
                body["networklink"] = request.Networklink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                body["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateMmsDataSource",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateMmsDataSourceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a data source for data migration from the data source to MaxCompute by using MMA.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateMmsDataSourceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsDataSourceResponse
        /// </returns>
        public async Task<CreateMmsDataSourceResponse> CreateMmsDataSourceWithOptionsAsync(CreateMmsDataSourceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Networklink))
            {
                body["networklink"] = request.Networklink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                body["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateMmsDataSource",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateMmsDataSourceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a data source for data migration from the data source to MaxCompute by using MMA.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateMmsDataSourceRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsDataSourceResponse
        /// </returns>
        public CreateMmsDataSourceResponse CreateMmsDataSource(CreateMmsDataSourceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateMmsDataSourceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a data source for data migration from the data source to MaxCompute by using MMA.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateMmsDataSourceRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsDataSourceResponse
        /// </returns>
        public async Task<CreateMmsDataSourceResponse> CreateMmsDataSourceAsync(CreateMmsDataSourceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateMmsDataSourceWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pulls the metadata of a data source.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The JSON request body is missing or fails validation.
        /// <b>Solution</b> Send a JSON object. If you do not need to limit the scan scope, use an empty object <c>{}</c>. If you specify <c>dbName</c> or <c>tableNames</c>, make sure that the former is a string and the latter is an array of strings.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMmsFetchMetadataJobRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsFetchMetadataJobResponse
        /// </returns>
        public CreateMmsFetchMetadataJobResponse CreateMmsFetchMetadataJobWithOptions(string sourceId, CreateMmsFetchMetadataJobRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbName))
            {
                body["dbName"] = request.DbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableNames))
            {
                body["tableNames"] = request.TableNames;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateMmsFetchMetadataJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/scans",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateMmsFetchMetadataJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pulls the metadata of a data source.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The JSON request body is missing or fails validation.
        /// <b>Solution</b> Send a JSON object. If you do not need to limit the scan scope, use an empty object <c>{}</c>. If you specify <c>dbName</c> or <c>tableNames</c>, make sure that the former is a string and the latter is an array of strings.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMmsFetchMetadataJobRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsFetchMetadataJobResponse
        /// </returns>
        public async Task<CreateMmsFetchMetadataJobResponse> CreateMmsFetchMetadataJobWithOptionsAsync(string sourceId, CreateMmsFetchMetadataJobRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbName))
            {
                body["dbName"] = request.DbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableNames))
            {
                body["tableNames"] = request.TableNames;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateMmsFetchMetadataJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/scans",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateMmsFetchMetadataJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pulls the metadata of a data source.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The JSON request body is missing or fails validation.
        /// <b>Solution</b> Send a JSON object. If you do not need to limit the scan scope, use an empty object <c>{}</c>. If you specify <c>dbName</c> or <c>tableNames</c>, make sure that the former is a string and the latter is an array of strings.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMmsFetchMetadataJobRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsFetchMetadataJobResponse
        /// </returns>
        public CreateMmsFetchMetadataJobResponse CreateMmsFetchMetadataJob(string sourceId, CreateMmsFetchMetadataJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateMmsFetchMetadataJobWithOptions(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Pulls the metadata of a data source.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The JSON request body is missing or fails validation.
        /// <b>Solution</b> Send a JSON object. If you do not need to limit the scan scope, use an empty object <c>{}</c>. If you specify <c>dbName</c> or <c>tableNames</c>, make sure that the former is a string and the latter is an array of strings.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMmsFetchMetadataJobRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsFetchMetadataJobResponse
        /// </returns>
        public async Task<CreateMmsFetchMetadataJobResponse> CreateMmsFetchMetadataJobAsync(string sourceId, CreateMmsFetchMetadataJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateMmsFetchMetadataJobWithOptionsAsync(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a data migration task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The migration job parameters failed validation. For example, the source objects referenced in <c>srcDbName</c> or <c>tables</c> are not within the visible scope of the current data source.
        /// <b>Solution</b> If <c>Message</c> is a JSON string, parse the <c>errors</c> field to view the specific fields and causes. Verify the databases and tables based on <c>sourceId</c>. If necessary, use <c>ListMmsDbs</c> and <c>ListMmsTables</c> to query the currently visible objects, correct the parameters, and retry.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMmsJobRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsJobResponse
        /// </returns>
        public CreateMmsJobResponse CreateMmsJobWithOptions(string sourceId, CreateMmsJobRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ColumnMapping))
            {
                body["columnMapping"] = request.ColumnMapping;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstDbName))
            {
                body["dstDbName"] = request.DstDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstSchemaName))
            {
                body["dstSchemaName"] = request.DstSchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableDataMigration))
            {
                body["enableDataMigration"] = request.EnableDataMigration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableSchemaMigration))
            {
                body["enableSchemaMigration"] = request.EnableSchemaMigration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableVerification))
            {
                body["enableVerification"] = request.EnableVerification;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Eta))
            {
                body["eta"] = request.Eta;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Increment))
            {
                body["increment"] = request.Increment;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Others))
            {
                body["others"] = request.Others;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PartitionFilters))
            {
                body["partitionFilters"] = request.PartitionFilters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Partitions))
            {
                body["partitions"] = request.Partitions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SchemaOnly))
            {
                body["schemaOnly"] = request.SchemaOnly;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceId))
            {
                body["sourceId"] = request.SourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceName))
            {
                body["sourceName"] = request.SourceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcDbName))
            {
                body["srcDbName"] = request.SrcDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcSchemaName))
            {
                body["srcSchemaName"] = request.SrcSchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableBlackList))
            {
                body["tableBlackList"] = request.TableBlackList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableMapping))
            {
                body["tableMapping"] = request.TableMapping;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableWhiteList))
            {
                body["tableWhiteList"] = request.TableWhiteList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tables))
            {
                body["tables"] = request.Tables;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskType))
            {
                body["taskType"] = request.TaskType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateMmsJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/jobs",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateMmsJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a data migration task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The migration job parameters failed validation. For example, the source objects referenced in <c>srcDbName</c> or <c>tables</c> are not within the visible scope of the current data source.
        /// <b>Solution</b> If <c>Message</c> is a JSON string, parse the <c>errors</c> field to view the specific fields and causes. Verify the databases and tables based on <c>sourceId</c>. If necessary, use <c>ListMmsDbs</c> and <c>ListMmsTables</c> to query the currently visible objects, correct the parameters, and retry.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMmsJobRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsJobResponse
        /// </returns>
        public async Task<CreateMmsJobResponse> CreateMmsJobWithOptionsAsync(string sourceId, CreateMmsJobRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ColumnMapping))
            {
                body["columnMapping"] = request.ColumnMapping;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstDbName))
            {
                body["dstDbName"] = request.DstDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstSchemaName))
            {
                body["dstSchemaName"] = request.DstSchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableDataMigration))
            {
                body["enableDataMigration"] = request.EnableDataMigration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableSchemaMigration))
            {
                body["enableSchemaMigration"] = request.EnableSchemaMigration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableVerification))
            {
                body["enableVerification"] = request.EnableVerification;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Eta))
            {
                body["eta"] = request.Eta;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Increment))
            {
                body["increment"] = request.Increment;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Others))
            {
                body["others"] = request.Others;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PartitionFilters))
            {
                body["partitionFilters"] = request.PartitionFilters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Partitions))
            {
                body["partitions"] = request.Partitions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SchemaOnly))
            {
                body["schemaOnly"] = request.SchemaOnly;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceId))
            {
                body["sourceId"] = request.SourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceName))
            {
                body["sourceName"] = request.SourceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcDbName))
            {
                body["srcDbName"] = request.SrcDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcSchemaName))
            {
                body["srcSchemaName"] = request.SrcSchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableBlackList))
            {
                body["tableBlackList"] = request.TableBlackList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableMapping))
            {
                body["tableMapping"] = request.TableMapping;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableWhiteList))
            {
                body["tableWhiteList"] = request.TableWhiteList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tables))
            {
                body["tables"] = request.Tables;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskType))
            {
                body["taskType"] = request.TaskType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateMmsJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/jobs",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateMmsJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a data migration task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The migration job parameters failed validation. For example, the source objects referenced in <c>srcDbName</c> or <c>tables</c> are not within the visible scope of the current data source.
        /// <b>Solution</b> If <c>Message</c> is a JSON string, parse the <c>errors</c> field to view the specific fields and causes. Verify the databases and tables based on <c>sourceId</c>. If necessary, use <c>ListMmsDbs</c> and <c>ListMmsTables</c> to query the currently visible objects, correct the parameters, and retry.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMmsJobRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsJobResponse
        /// </returns>
        public CreateMmsJobResponse CreateMmsJob(string sourceId, CreateMmsJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateMmsJobWithOptions(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a data migration task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The migration job parameters failed validation. For example, the source objects referenced in <c>srcDbName</c> or <c>tables</c> are not within the visible scope of the current data source.
        /// <b>Solution</b> If <c>Message</c> is a JSON string, parse the <c>errors</c> field to view the specific fields and causes. Verify the databases and tables based on <c>sourceId</c>. If necessary, use <c>ListMmsDbs</c> and <c>ListMmsTables</c> to query the currently visible objects, correct the parameters, and retry.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMmsJobRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsJobResponse
        /// </returns>
        public async Task<CreateMmsJobResponse> CreateMmsJobAsync(string sourceId, CreateMmsJobRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateMmsJobWithOptionsAsync(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a scheduled task for data migration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission Service.</para>
        /// <h2>Prerequisites</h2>
        /// <para><c>srcDbName</c> must be the name of a database that has been imported under the data source <c>sourceId</c>. First, call UpdateMmsDataSource (<c>action=START</c>) to start the data source. Then, call CreateMmsFetchMetadataJob to trigger a metadata scan, and use GetMmsFetchMetadataJob to confirm that the scan is complete. After the scan results are imported, call ListMmsDbs to obtain the available <c>srcDbName</c>.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The parameters of the scheduled migration task failed validation. For example, <c>srcDbName</c> is missing, or the referenced database or table cannot be found in the specified data source.
        /// <b>Solution</b> If <c>Message</c> is a JSON string, parse the <c>errors</c> field to locate the specific field. Check whether the database and table referenced by <c>srcDbName</c> have completed metadata import based on the preceding prerequisites, and then retry.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMmsTimerRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsTimerResponse
        /// </returns>
        public CreateMmsTimerResponse CreateMmsTimerWithOptions(string sourceId, CreateMmsTimerRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ColumnMapping))
            {
                body["columnMapping"] = request.ColumnMapping;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableDataMigration))
            {
                body["enableDataMigration"] = request.EnableDataMigration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableSchemaMigration))
            {
                body["enableSchemaMigration"] = request.EnableSchemaMigration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableVerification))
            {
                body["enableVerification"] = request.EnableVerification;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Others))
            {
                body["others"] = request.Others;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PartitionFilters))
            {
                body["partitionFilters"] = request.PartitionFilters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Partitions))
            {
                body["partitions"] = request.Partitions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScheduleType))
            {
                body["scheduleType"] = request.ScheduleType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceId))
            {
                body["sourceId"] = request.SourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcDbName))
            {
                body["srcDbName"] = request.SrcDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableBlackList))
            {
                body["tableBlackList"] = request.TableBlackList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableMapping))
            {
                body["tableMapping"] = request.TableMapping;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableWhiteList))
            {
                body["tableWhiteList"] = request.TableWhiteList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tables))
            {
                body["tables"] = request.Tables;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Value))
            {
                body["value"] = request.Value;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateMmsTimer",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/timers",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateMmsTimerResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a scheduled task for data migration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission Service.</para>
        /// <h2>Prerequisites</h2>
        /// <para><c>srcDbName</c> must be the name of a database that has been imported under the data source <c>sourceId</c>. First, call UpdateMmsDataSource (<c>action=START</c>) to start the data source. Then, call CreateMmsFetchMetadataJob to trigger a metadata scan, and use GetMmsFetchMetadataJob to confirm that the scan is complete. After the scan results are imported, call ListMmsDbs to obtain the available <c>srcDbName</c>.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The parameters of the scheduled migration task failed validation. For example, <c>srcDbName</c> is missing, or the referenced database or table cannot be found in the specified data source.
        /// <b>Solution</b> If <c>Message</c> is a JSON string, parse the <c>errors</c> field to locate the specific field. Check whether the database and table referenced by <c>srcDbName</c> have completed metadata import based on the preceding prerequisites, and then retry.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMmsTimerRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsTimerResponse
        /// </returns>
        public async Task<CreateMmsTimerResponse> CreateMmsTimerWithOptionsAsync(string sourceId, CreateMmsTimerRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ColumnMapping))
            {
                body["columnMapping"] = request.ColumnMapping;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableDataMigration))
            {
                body["enableDataMigration"] = request.EnableDataMigration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableSchemaMigration))
            {
                body["enableSchemaMigration"] = request.EnableSchemaMigration;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EnableVerification))
            {
                body["enableVerification"] = request.EnableVerification;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Others))
            {
                body["others"] = request.Others;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PartitionFilters))
            {
                body["partitionFilters"] = request.PartitionFilters;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Partitions))
            {
                body["partitions"] = request.Partitions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScheduleType))
            {
                body["scheduleType"] = request.ScheduleType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceId))
            {
                body["sourceId"] = request.SourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcDbName))
            {
                body["srcDbName"] = request.SrcDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableBlackList))
            {
                body["tableBlackList"] = request.TableBlackList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableMapping))
            {
                body["tableMapping"] = request.TableMapping;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableWhiteList))
            {
                body["tableWhiteList"] = request.TableWhiteList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tables))
            {
                body["tables"] = request.Tables;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Value))
            {
                body["value"] = request.Value;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateMmsTimer",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/timers",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateMmsTimerResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a scheduled task for data migration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission Service.</para>
        /// <h2>Prerequisites</h2>
        /// <para><c>srcDbName</c> must be the name of a database that has been imported under the data source <c>sourceId</c>. First, call UpdateMmsDataSource (<c>action=START</c>) to start the data source. Then, call CreateMmsFetchMetadataJob to trigger a metadata scan, and use GetMmsFetchMetadataJob to confirm that the scan is complete. After the scan results are imported, call ListMmsDbs to obtain the available <c>srcDbName</c>.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The parameters of the scheduled migration task failed validation. For example, <c>srcDbName</c> is missing, or the referenced database or table cannot be found in the specified data source.
        /// <b>Solution</b> If <c>Message</c> is a JSON string, parse the <c>errors</c> field to locate the specific field. Check whether the database and table referenced by <c>srcDbName</c> have completed metadata import based on the preceding prerequisites, and then retry.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMmsTimerRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsTimerResponse
        /// </returns>
        public CreateMmsTimerResponse CreateMmsTimer(string sourceId, CreateMmsTimerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateMmsTimerWithOptions(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a scheduled task for data migration.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission Service.</para>
        /// <h2>Prerequisites</h2>
        /// <para><c>srcDbName</c> must be the name of a database that has been imported under the data source <c>sourceId</c>. First, call UpdateMmsDataSource (<c>action=START</c>) to start the data source. Then, call CreateMmsFetchMetadataJob to trigger a metadata scan, and use GetMmsFetchMetadataJob to confirm that the scan is complete. After the scan results are imported, call ListMmsDbs to obtain the available <c>srcDbName</c>.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The parameters of the scheduled migration task failed validation. For example, <c>srcDbName</c> is missing, or the referenced database or table cannot be found in the specified data source.
        /// <b>Solution</b> If <c>Message</c> is a JSON string, parse the <c>errors</c> field to locate the specific field. Check whether the database and table referenced by <c>srcDbName</c> have completed metadata import based on the preceding prerequisites, and then retry.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateMmsTimerRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateMmsTimerResponse
        /// </returns>
        public async Task<CreateMmsTimerResponse> CreateMmsTimerAsync(string sourceId, CreateMmsTimerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateMmsTimerWithOptionsAsync(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a package.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreatePackageRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreatePackageResponse
        /// </returns>
        public CreatePackageResponse CreatePackageWithOptions(string projectName, CreatePackageRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsInstall))
            {
                query["isInstall"] = request.IsInstall;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreatePackage",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/packages",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreatePackageResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a package.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreatePackageRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreatePackageResponse
        /// </returns>
        public async Task<CreatePackageResponse> CreatePackageWithOptionsAsync(string projectName, CreatePackageRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsInstall))
            {
                query["isInstall"] = request.IsInstall;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreatePackage",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/packages",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreatePackageResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a package.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreatePackageRequest
        /// </param>
        /// 
        /// <returns>
        /// CreatePackageResponse
        /// </returns>
        public CreatePackageResponse CreatePackage(string projectName, CreatePackageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreatePackageWithOptions(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a package.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreatePackageRequest
        /// </param>
        /// 
        /// <returns>
        /// CreatePackageResponse
        /// </returns>
        public async Task<CreatePackageResponse> CreatePackageAsync(string projectName, CreatePackageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreatePackageWithOptionsAsync(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateProjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateProjectResponse
        /// </returns>
        public CreateProjectResponse CreateProjectWithOptions(CreateProjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateProject",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateProjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateProjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateProjectResponse
        /// </returns>
        public async Task<CreateProjectResponse> CreateProjectWithOptionsAsync(CreateProjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateProject",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateProjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateProjectResponse
        /// </returns>
        public CreateProjectResponse CreateProject(CreateProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateProjectWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateProjectResponse
        /// </returns>
        public async Task<CreateProjectResponse> CreateProjectAsync(CreateProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateProjectWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a quota. When you activate MaxCompute for the first time, you must first create a pay-as-you-go quota. If you create a subscription quota, fees are automatically deducted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Before you call this operation, make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/product/maxcompute/pricing?spm=5176.30275541.J_ZGek9Blx07Hclc3Ddt9dg.2.19502f3dPPfezu&scm=20140722.S_card@@%E4%BA%A7%E5%93%81@@143540.S_new~UND~card.ID_card@@%E4%BA%A7%E5%93%81@@143540-RL_MaxCompute-LOC_2024SPSearchCard-OR_ser-PAR1_213c994b17738148516424527d0d07-V_4-RE_new9-P0_0-P1_0">pricing</a> of MaxCompute.</em>*</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateQuotaRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateQuotaResponse
        /// </returns>
        public CreateQuotaResponse CreateQuotaWithOptions(CreateQuotaRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChargeType))
            {
                query["chargeType"] = request.ChargeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CommodityCode))
            {
                query["commodityCode"] = request.CommodityCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CommodityData))
            {
                query["commodityData"] = request.CommodityData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PartNickName))
            {
                query["partNickName"] = request.PartNickName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateQuota",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateQuotaResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a quota. When you activate MaxCompute for the first time, you must first create a pay-as-you-go quota. If you create a subscription quota, fees are automatically deducted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Before you call this operation, make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/product/maxcompute/pricing?spm=5176.30275541.J_ZGek9Blx07Hclc3Ddt9dg.2.19502f3dPPfezu&scm=20140722.S_card@@%E4%BA%A7%E5%93%81@@143540.S_new~UND~card.ID_card@@%E4%BA%A7%E5%93%81@@143540-RL_MaxCompute-LOC_2024SPSearchCard-OR_ser-PAR1_213c994b17738148516424527d0d07-V_4-RE_new9-P0_0-P1_0">pricing</a> of MaxCompute.</em>*</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateQuotaRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateQuotaResponse
        /// </returns>
        public async Task<CreateQuotaResponse> CreateQuotaWithOptionsAsync(CreateQuotaRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ChargeType))
            {
                query["chargeType"] = request.ChargeType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CommodityCode))
            {
                query["commodityCode"] = request.CommodityCode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CommodityData))
            {
                query["commodityData"] = request.CommodityData;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PartNickName))
            {
                query["partNickName"] = request.PartNickName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateQuota",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateQuotaResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a quota. When you activate MaxCompute for the first time, you must first create a pay-as-you-go quota. If you create a subscription quota, fees are automatically deducted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Before you call this operation, make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/product/maxcompute/pricing?spm=5176.30275541.J_ZGek9Blx07Hclc3Ddt9dg.2.19502f3dPPfezu&scm=20140722.S_card@@%E4%BA%A7%E5%93%81@@143540.S_new~UND~card.ID_card@@%E4%BA%A7%E5%93%81@@143540-RL_MaxCompute-LOC_2024SPSearchCard-OR_ser-PAR1_213c994b17738148516424527d0d07-V_4-RE_new9-P0_0-P1_0">pricing</a> of MaxCompute.</em>*</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateQuotaRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateQuotaResponse
        /// </returns>
        public CreateQuotaResponse CreateQuota(CreateQuotaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateQuotaWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a quota. When you activate MaxCompute for the first time, you must first create a pay-as-you-go quota. If you create a subscription quota, fees are automatically deducted.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para><em>Before you call this operation, make sure that you fully understand the billing methods and <a href="https://www.aliyun.com/product/maxcompute/pricing?spm=5176.30275541.J_ZGek9Blx07Hclc3Ddt9dg.2.19502f3dPPfezu&scm=20140722.S_card@@%E4%BA%A7%E5%93%81@@143540.S_new~UND~card.ID_card@@%E4%BA%A7%E5%93%81@@143540-RL_MaxCompute-LOC_2024SPSearchCard-OR_ser-PAR1_213c994b17738148516424527d0d07-V_4-RE_new9-P0_0-P1_0">pricing</a> of MaxCompute.</em>*</para>
        /// </description>
        /// 
        /// <param name="request">
        /// CreateQuotaRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateQuotaResponse
        /// </returns>
        public async Task<CreateQuotaResponse> CreateQuotaAsync(CreateQuotaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateQuotaWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a quota plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateQuotaPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateQuotaPlanResponse
        /// </returns>
        public CreateQuotaPlanResponse CreateQuotaPlanWithOptions(string nickname, CreateQuotaPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/plans",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateQuotaPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a quota plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateQuotaPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateQuotaPlanResponse
        /// </returns>
        public async Task<CreateQuotaPlanResponse> CreateQuotaPlanWithOptionsAsync(string nickname, CreateQuotaPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/plans",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateQuotaPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a quota plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateQuotaPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateQuotaPlanResponse
        /// </returns>
        public CreateQuotaPlanResponse CreateQuotaPlan(string nickname, CreateQuotaPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateQuotaPlanWithOptions(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a quota plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateQuotaPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateQuotaPlanResponse
        /// </returns>
        public async Task<CreateQuotaPlanResponse> CreateQuotaPlanAsync(string nickname, CreateQuotaPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateQuotaPlanWithOptionsAsync(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a project-level role in MaxCompute.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateRoleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateRoleResponse
        /// </returns>
        public CreateRoleResponse CreateRoleWithOptions(string projectName, CreateRoleRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateRole",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateRoleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a project-level role in MaxCompute.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateRoleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// CreateRoleResponse
        /// </returns>
        public async Task<CreateRoleResponse> CreateRoleWithOptionsAsync(string projectName, CreateRoleRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "CreateRole",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<CreateRoleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a project-level role in MaxCompute.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateRoleRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateRoleResponse
        /// </returns>
        public CreateRoleResponse CreateRole(string projectName, CreateRoleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return CreateRoleWithOptions(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Creates a project-level role in MaxCompute.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// CreateRoleRequest
        /// </param>
        /// 
        /// <returns>
        /// CreateRoleResponse
        /// </returns>
        public async Task<CreateRoleResponse> CreateRoleAsync(string projectName, CreateRoleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await CreateRoleWithOptionsAsync(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a MaxCompute compute quota plan.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteComputeQuotaPlanResponse
        /// </returns>
        public DeleteComputeQuotaPlanResponse DeleteComputeQuotaPlanWithOptions(string nickname, string planName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteComputeQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaPlan/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteComputeQuotaPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a MaxCompute compute quota plan.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteComputeQuotaPlanResponse
        /// </returns>
        public async Task<DeleteComputeQuotaPlanResponse> DeleteComputeQuotaPlanWithOptionsAsync(string nickname, string planName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteComputeQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaPlan/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteComputeQuotaPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a MaxCompute compute quota plan.</para>
        /// </summary>
        /// 
        /// <returns>
        /// DeleteComputeQuotaPlanResponse
        /// </returns>
        public DeleteComputeQuotaPlanResponse DeleteComputeQuotaPlan(string nickname, string planName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteComputeQuotaPlanWithOptions(nickname, planName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a MaxCompute compute quota plan.</para>
        /// </summary>
        /// 
        /// <returns>
        /// DeleteComputeQuotaPlanResponse
        /// </returns>
        public async Task<DeleteComputeQuotaPlanResponse> DeleteComputeQuotaPlanAsync(string nickname, string planName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteComputeQuotaPlanWithOptionsAsync(nickname, planName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an MMA data source, including its migration plans and metadata.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteMmsDataSourceResponse
        /// </returns>
        public DeleteMmsDataSourceResponse DeleteMmsDataSourceWithOptions(string sourceId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteMmsDataSource",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteMmsDataSourceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an MMA data source, including its migration plans and metadata.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteMmsDataSourceResponse
        /// </returns>
        public async Task<DeleteMmsDataSourceResponse> DeleteMmsDataSourceWithOptionsAsync(string sourceId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteMmsDataSource",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteMmsDataSourceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an MMA data source, including its migration plans and metadata.</para>
        /// </summary>
        /// 
        /// <returns>
        /// DeleteMmsDataSourceResponse
        /// </returns>
        public DeleteMmsDataSourceResponse DeleteMmsDataSource(string sourceId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteMmsDataSourceWithOptions(sourceId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an MMA data source, including its migration plans and metadata.</para>
        /// </summary>
        /// 
        /// <returns>
        /// DeleteMmsDataSourceResponse
        /// </returns>
        public async Task<DeleteMmsDataSourceResponse> DeleteMmsDataSourceAsync(string sourceId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteMmsDataSourceWithOptionsAsync(sourceId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an MMA data migration plan.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteMmsJobResponse
        /// </returns>
        public DeleteMmsJobResponse DeleteMmsJobWithOptions(string sourceId, string jobId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteMmsJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId),
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteMmsJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an MMA data migration plan.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteMmsJobResponse
        /// </returns>
        public async Task<DeleteMmsJobResponse> DeleteMmsJobWithOptionsAsync(string sourceId, string jobId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteMmsJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId),
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteMmsJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an MMA data migration plan.</para>
        /// </summary>
        /// 
        /// <returns>
        /// DeleteMmsJobResponse
        /// </returns>
        public DeleteMmsJobResponse DeleteMmsJob(string sourceId, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteMmsJobWithOptions(sourceId, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes an MMA data migration plan.</para>
        /// </summary>
        /// 
        /// <returns>
        /// DeleteMmsJobResponse
        /// </returns>
        public async Task<DeleteMmsJobResponse> DeleteMmsJobAsync(string sourceId, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteMmsJobWithOptionsAsync(sourceId, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a scheduled task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission.</para>
        /// </description>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteMmsTimerResponse
        /// </returns>
        public DeleteMmsTimerResponse DeleteMmsTimerWithOptions(string sourceId, string timerId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteMmsTimer",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/timers/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(timerId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteMmsTimerResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a scheduled task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission.</para>
        /// </description>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteMmsTimerResponse
        /// </returns>
        public async Task<DeleteMmsTimerResponse> DeleteMmsTimerWithOptionsAsync(string sourceId, string timerId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteMmsTimer",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/timers/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(timerId),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteMmsTimerResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a scheduled task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission.</para>
        /// </description>
        /// 
        /// <returns>
        /// DeleteMmsTimerResponse
        /// </returns>
        public DeleteMmsTimerResponse DeleteMmsTimer(string sourceId, string timerId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteMmsTimerWithOptions(sourceId, timerId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a scheduled task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission.</para>
        /// </description>
        /// 
        /// <returns>
        /// DeleteMmsTimerResponse
        /// </returns>
        public async Task<DeleteMmsTimerResponse> DeleteMmsTimerAsync(string sourceId, string timerId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteMmsTimerWithOptionsAsync(sourceId, timerId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a MaxCompute project. This operation is irreversible. Use caution when calling this API.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteProjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteProjectResponse
        /// </returns>
        public DeleteProjectResponse DeleteProjectWithOptions(string projectName, DeleteProjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsLogical))
            {
                query["isLogical"] = request.IsLogical;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteProject",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteProjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a MaxCompute project. This operation is irreversible. Use caution when calling this API.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteProjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteProjectResponse
        /// </returns>
        public async Task<DeleteProjectResponse> DeleteProjectWithOptionsAsync(string projectName, DeleteProjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.IsLogical))
            {
                query["isLogical"] = request.IsLogical;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteProject",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteProjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a MaxCompute project. This operation is irreversible. Use caution when calling this API.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteProjectResponse
        /// </returns>
        public DeleteProjectResponse DeleteProject(string projectName, DeleteProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteProjectWithOptions(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a MaxCompute project. This operation is irreversible. Use caution when calling this API.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteProjectResponse
        /// </returns>
        public async Task<DeleteProjectResponse> DeleteProjectAsync(string projectName, DeleteProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteProjectWithOptionsAsync(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a quota plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteQuotaPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteQuotaPlanResponse
        /// </returns>
        public DeleteQuotaPlanResponse DeleteQuotaPlanWithOptions(string nickname, string planName, DeleteQuotaPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteQuotaPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a quota plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteQuotaPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteQuotaPlanResponse
        /// </returns>
        public async Task<DeleteQuotaPlanResponse> DeleteQuotaPlanWithOptionsAsync(string nickname, string planName, DeleteQuotaPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteQuotaPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a quota plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteQuotaPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteQuotaPlanResponse
        /// </returns>
        public DeleteQuotaPlanResponse DeleteQuotaPlan(string nickname, string planName, DeleteQuotaPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteQuotaPlanWithOptions(nickname, planName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a quota plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteQuotaPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteQuotaPlanResponse
        /// </returns>
        public async Task<DeleteQuotaPlanResponse> DeleteQuotaPlanAsync(string nickname, string planName, DeleteQuotaPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteQuotaPlanWithOptionsAsync(nickname, planName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a project-level role in MaxCompute.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteRoleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteRoleResponse
        /// </returns>
        public DeleteRoleResponse DeleteRoleWithOptions(string projectName, string roleName, DeleteRoleRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteRole",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(roleName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteRoleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a project-level role in MaxCompute.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteRoleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// DeleteRoleResponse
        /// </returns>
        public async Task<DeleteRoleResponse> DeleteRoleWithOptionsAsync(string projectName, string roleName, DeleteRoleRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "DeleteRole",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(roleName),
                Method = "DELETE",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<DeleteRoleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a project-level role in MaxCompute.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteRoleRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteRoleResponse
        /// </returns>
        public DeleteRoleResponse DeleteRole(string projectName, string roleName, DeleteRoleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return DeleteRoleWithOptions(projectName, roleName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Deletes a project-level role in MaxCompute.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// DeleteRoleRequest
        /// </param>
        /// 
        /// <returns>
        /// DeleteRoleResponse
        /// </returns>
        public async Task<DeleteRoleResponse> DeleteRoleAsync(string projectName, string roleName, DeleteRoleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await DeleteRoleWithOptionsAsync(projectName, roleName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the active compute quota plan.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetComputeEffectivePlanResponse
        /// </returns>
        public GetComputeEffectivePlanResponse GetComputeEffectivePlanWithOptions(string nickname, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetComputeEffectivePlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeEffectivePlan/",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetComputeEffectivePlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the active compute quota plan.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetComputeEffectivePlanResponse
        /// </returns>
        public async Task<GetComputeEffectivePlanResponse> GetComputeEffectivePlanWithOptionsAsync(string nickname, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetComputeEffectivePlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeEffectivePlan/",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetComputeEffectivePlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the active compute quota plan.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetComputeEffectivePlanResponse
        /// </returns>
        public GetComputeEffectivePlanResponse GetComputeEffectivePlan(string nickname)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetComputeEffectivePlanWithOptions(nickname, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the active compute quota plan.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetComputeEffectivePlanResponse
        /// </returns>
        public async Task<GetComputeEffectivePlanResponse> GetComputeEffectivePlanAsync(string nickname)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetComputeEffectivePlanWithOptionsAsync(nickname, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single compute quota plan.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetComputeQuotaPlanResponse
        /// </returns>
        public GetComputeQuotaPlanResponse GetComputeQuotaPlanWithOptions(string nickname, string planName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetComputeQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaPlan/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetComputeQuotaPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single compute quota plan.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetComputeQuotaPlanResponse
        /// </returns>
        public async Task<GetComputeQuotaPlanResponse> GetComputeQuotaPlanWithOptionsAsync(string nickname, string planName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetComputeQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaPlan/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetComputeQuotaPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single compute quota plan.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetComputeQuotaPlanResponse
        /// </returns>
        public GetComputeQuotaPlanResponse GetComputeQuotaPlan(string nickname, string planName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetComputeQuotaPlanWithOptions(nickname, planName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of a single compute quota plan.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetComputeQuotaPlanResponse
        /// </returns>
        public async Task<GetComputeQuotaPlanResponse> GetComputeQuotaPlanAsync(string nickname, string planName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetComputeQuotaPlanWithOptionsAsync(nickname, planName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Displays the time-specific configuration of compute quota.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetComputeQuotaScheduleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetComputeQuotaScheduleResponse
        /// </returns>
        public GetComputeQuotaScheduleResponse GetComputeQuotaScheduleWithOptions(string nickname, GetComputeQuotaScheduleRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayTimezone))
            {
                query["displayTimezone"] = request.DisplayTimezone;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetComputeQuotaSchedule",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaSchedule",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetComputeQuotaScheduleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Displays the time-specific configuration of compute quota.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetComputeQuotaScheduleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetComputeQuotaScheduleResponse
        /// </returns>
        public async Task<GetComputeQuotaScheduleResponse> GetComputeQuotaScheduleWithOptionsAsync(string nickname, GetComputeQuotaScheduleRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayTimezone))
            {
                query["displayTimezone"] = request.DisplayTimezone;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetComputeQuotaSchedule",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaSchedule",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetComputeQuotaScheduleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Displays the time-specific configuration of compute quota.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetComputeQuotaScheduleRequest
        /// </param>
        /// 
        /// <returns>
        /// GetComputeQuotaScheduleResponse
        /// </returns>
        public GetComputeQuotaScheduleResponse GetComputeQuotaSchedule(string nickname, GetComputeQuotaScheduleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetComputeQuotaScheduleWithOptions(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Displays the time-specific configuration of compute quota.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetComputeQuotaScheduleRequest
        /// </param>
        /// 
        /// <returns>
        /// GetComputeQuotaScheduleResponse
        /// </returns>
        public async Task<GetComputeQuotaScheduleResponse> GetComputeQuotaScheduleAsync(string nickname, GetComputeQuotaScheduleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetComputeQuotaScheduleWithOptionsAsync(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve the message history of a specified session, including reply content, execution process blocks, and timelines, and optionally refreshes the status of analysis runs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetConversationMessagesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetConversationMessagesResponse
        /// </returns>
        public GetConversationMessagesResponse GetConversationMessagesWithOptions(string conversationId, GetConversationMessagesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RefreshRuns))
            {
                query["refreshRuns"] = request.RefreshRuns;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetConversationMessages",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/ai/conversations/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(conversationId) + "/messages",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetConversationMessagesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve the message history of a specified session, including reply content, execution process blocks, and timelines, and optionally refreshes the status of analysis runs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetConversationMessagesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetConversationMessagesResponse
        /// </returns>
        public async Task<GetConversationMessagesResponse> GetConversationMessagesWithOptionsAsync(string conversationId, GetConversationMessagesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RefreshRuns))
            {
                query["refreshRuns"] = request.RefreshRuns;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetConversationMessages",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/ai/conversations/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(conversationId) + "/messages",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetConversationMessagesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve the message history of a specified session, including reply content, execution process blocks, and timelines, and optionally refreshes the status of analysis runs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetConversationMessagesRequest
        /// </param>
        /// 
        /// <returns>
        /// GetConversationMessagesResponse
        /// </returns>
        public GetConversationMessagesResponse GetConversationMessages(string conversationId, GetConversationMessagesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetConversationMessagesWithOptions(conversationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query to retrieve the message history of a specified session, including reply content, execution process blocks, and timelines, and optionally refreshes the status of analysis runs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetConversationMessagesRequest
        /// </param>
        /// 
        /// <returns>
        /// GetConversationMessagesResponse
        /// </returns>
        public async Task<GetConversationMessagesResponse> GetConversationMessagesAsync(string conversationId, GetConversationMessagesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetConversationMessagesWithOptionsAsync(conversationId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the basic information of a single job.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetJobInfoResponse
        /// </returns>
        public GetJobInfoResponse GetJobInfoWithOptions(string instanceId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetJobInfo",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/info",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetJobInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the basic information of a single job.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetJobInfoResponse
        /// </returns>
        public async Task<GetJobInfoResponse> GetJobInfoWithOptionsAsync(string instanceId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetJobInfo",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instanceId) + "/info",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetJobInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the basic information of a single job.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetJobInfoResponse
        /// </returns>
        public GetJobInfoResponse GetJobInfo(string instanceId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetJobInfoWithOptions(instanceId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the basic information of a single job.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetJobInfoResponse
        /// </returns>
        public async Task<GetJobInfoResponse> GetJobInfoAsync(string instanceId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetJobInfoWithOptionsAsync(instanceId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs statistics on all jobs that are complete on a specified day and obtains the total resource usage of each job executor on a daily basis.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetJobResourceUsageRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetJobResourceUsageResponse
        /// </returns>
        public GetJobResourceUsageResponse GetJobResourceUsageWithOptions(GetJobResourceUsageRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetJobResourceUsageShrinkRequest request = new GetJobResourceUsageShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.JobOwnerList))
            {
                request.JobOwnerListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.JobOwnerList, "jobOwnerList", "simple");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.QuotaNicknameList))
            {
                request.QuotaNicknameListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.QuotaNicknameList, "quotaNicknameList", "simple");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Date))
            {
                query["date"] = request.Date;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobOwnerListShrink))
            {
                query["jobOwnerList"] = request.JobOwnerListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaNicknameListShrink))
            {
                query["quotaNicknameList"] = request.QuotaNicknameListShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetJobResourceUsage",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/jobs/resourceUsage",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetJobResourceUsageResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs statistics on all jobs that are complete on a specified day and obtains the total resource usage of each job executor on a daily basis.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetJobResourceUsageRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetJobResourceUsageResponse
        /// </returns>
        public async Task<GetJobResourceUsageResponse> GetJobResourceUsageWithOptionsAsync(GetJobResourceUsageRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetJobResourceUsageShrinkRequest request = new GetJobResourceUsageShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.JobOwnerList))
            {
                request.JobOwnerListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.JobOwnerList, "jobOwnerList", "simple");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.QuotaNicknameList))
            {
                request.QuotaNicknameListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.QuotaNicknameList, "quotaNicknameList", "simple");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Date))
            {
                query["date"] = request.Date;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobOwnerListShrink))
            {
                query["jobOwnerList"] = request.JobOwnerListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaNicknameListShrink))
            {
                query["quotaNicknameList"] = request.QuotaNicknameListShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetJobResourceUsage",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/jobs/resourceUsage",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetJobResourceUsageResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs statistics on all jobs that are complete on a specified day and obtains the total resource usage of each job executor on a daily basis.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetJobResourceUsageRequest
        /// </param>
        /// 
        /// <returns>
        /// GetJobResourceUsageResponse
        /// </returns>
        public GetJobResourceUsageResponse GetJobResourceUsage(GetJobResourceUsageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetJobResourceUsageWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs statistics on all jobs that are complete on a specified day and obtains the total resource usage of each job executor on a daily basis.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetJobResourceUsageRequest
        /// </param>
        /// 
        /// <returns>
        /// GetJobResourceUsageResponse
        /// </returns>
        public async Task<GetJobResourceUsageResponse> GetJobResourceUsageAsync(GetJobResourceUsageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetJobResourceUsageWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download link for the offline Logview file of an instance in a specified MaxCompute project. The link is valid for 10 minutes from the time of generation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Generates an offline Logview file for a specified MaxCompute instance and returns a presigned Object Storage Service (OSS) download URL.</para>
        /// <h2>Procedure</h2>
        /// <ol>
        /// <item><description>Specify the project name by using the project path parameter, and specify the instance ID in the project by using the instance parameter.</description></item>
        /// <item><description>Set useVpcEndpoint based on the download environment. If this parameter is not specified or is set to false, the default OSS endpoint is used. If it is set to true, the OSS VPC endpoint configured on the server is used. The download client must have network access to the selected endpoint.</description></item>
        /// <item><description>Obtain the URL from the data field in the success response, and download the file within the validity period of the URL. The URL expires 10 minutes after it is generated. If the URL expires, call this operation again to obtain a new URL.</description></item>
        /// </ol>
        /// <h2>File and usage instructions</h2>
        /// <list type="bullet">
        /// <item><description>The downloaded file is named logview_detail_{project}_{instance}.txt, and the file content is offline Logview data in UTF-8 encoded JSON format. The specific data varies based on the instance task type and available information, and is not guaranteed to include execution results.</description></item>
        /// <item><description>Each call rebuilds and uploads the offline Logview data. The same file object path is used for the same project and instance, and a subsequent upload overwrites the previous content.</description></item>
        /// <item><description>This operation returns a download URL upon success and does not directly return a file stream. A success response identifies the request by using requestId and returns the download URL in data. httpCode, errorCode, and errorMsg are common response fields. These fields are not assigned values when this operation is successfully processed, but they are not guaranteed to be omitted from the response.</description></item>
        /// <item><description>If useVpcEndpoint is set to true and the server does not have an OSS VPC endpoint configured, URL generation fails and does not automatically fall back to the default endpoint.</description></item>
        /// <item><description>The sample URL in data is masked and is used only to illustrate the format. It cannot be used for actual downloads.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLogviewDownloadUrlRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetLogviewDownloadUrlResponse
        /// </returns>
        public GetLogviewDownloadUrlResponse GetLogviewDownloadUrlWithOptions(string project, string instance, GetLogviewDownloadUrlRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UseVpcEndpoint))
            {
                query["useVpcEndpoint"] = request.UseVpcEndpoint;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetLogviewDownloadUrl",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/logview/project/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(project) + "/instance/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instance) + "/downloadUrl",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetLogviewDownloadUrlResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download link for the offline Logview file of an instance in a specified MaxCompute project. The link is valid for 10 minutes from the time of generation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Generates an offline Logview file for a specified MaxCompute instance and returns a presigned Object Storage Service (OSS) download URL.</para>
        /// <h2>Procedure</h2>
        /// <ol>
        /// <item><description>Specify the project name by using the project path parameter, and specify the instance ID in the project by using the instance parameter.</description></item>
        /// <item><description>Set useVpcEndpoint based on the download environment. If this parameter is not specified or is set to false, the default OSS endpoint is used. If it is set to true, the OSS VPC endpoint configured on the server is used. The download client must have network access to the selected endpoint.</description></item>
        /// <item><description>Obtain the URL from the data field in the success response, and download the file within the validity period of the URL. The URL expires 10 minutes after it is generated. If the URL expires, call this operation again to obtain a new URL.</description></item>
        /// </ol>
        /// <h2>File and usage instructions</h2>
        /// <list type="bullet">
        /// <item><description>The downloaded file is named logview_detail_{project}_{instance}.txt, and the file content is offline Logview data in UTF-8 encoded JSON format. The specific data varies based on the instance task type and available information, and is not guaranteed to include execution results.</description></item>
        /// <item><description>Each call rebuilds and uploads the offline Logview data. The same file object path is used for the same project and instance, and a subsequent upload overwrites the previous content.</description></item>
        /// <item><description>This operation returns a download URL upon success and does not directly return a file stream. A success response identifies the request by using requestId and returns the download URL in data. httpCode, errorCode, and errorMsg are common response fields. These fields are not assigned values when this operation is successfully processed, but they are not guaranteed to be omitted from the response.</description></item>
        /// <item><description>If useVpcEndpoint is set to true and the server does not have an OSS VPC endpoint configured, URL generation fails and does not automatically fall back to the default endpoint.</description></item>
        /// <item><description>The sample URL in data is masked and is used only to illustrate the format. It cannot be used for actual downloads.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLogviewDownloadUrlRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetLogviewDownloadUrlResponse
        /// </returns>
        public async Task<GetLogviewDownloadUrlResponse> GetLogviewDownloadUrlWithOptionsAsync(string project, string instance, GetLogviewDownloadUrlRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UseVpcEndpoint))
            {
                query["useVpcEndpoint"] = request.UseVpcEndpoint;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetLogviewDownloadUrl",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/logview/project/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(project) + "/instance/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(instance) + "/downloadUrl",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetLogviewDownloadUrlResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download link for the offline Logview file of an instance in a specified MaxCompute project. The link is valid for 10 minutes from the time of generation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Generates an offline Logview file for a specified MaxCompute instance and returns a presigned Object Storage Service (OSS) download URL.</para>
        /// <h2>Procedure</h2>
        /// <ol>
        /// <item><description>Specify the project name by using the project path parameter, and specify the instance ID in the project by using the instance parameter.</description></item>
        /// <item><description>Set useVpcEndpoint based on the download environment. If this parameter is not specified or is set to false, the default OSS endpoint is used. If it is set to true, the OSS VPC endpoint configured on the server is used. The download client must have network access to the selected endpoint.</description></item>
        /// <item><description>Obtain the URL from the data field in the success response, and download the file within the validity period of the URL. The URL expires 10 minutes after it is generated. If the URL expires, call this operation again to obtain a new URL.</description></item>
        /// </ol>
        /// <h2>File and usage instructions</h2>
        /// <list type="bullet">
        /// <item><description>The downloaded file is named logview_detail_{project}_{instance}.txt, and the file content is offline Logview data in UTF-8 encoded JSON format. The specific data varies based on the instance task type and available information, and is not guaranteed to include execution results.</description></item>
        /// <item><description>Each call rebuilds and uploads the offline Logview data. The same file object path is used for the same project and instance, and a subsequent upload overwrites the previous content.</description></item>
        /// <item><description>This operation returns a download URL upon success and does not directly return a file stream. A success response identifies the request by using requestId and returns the download URL in data. httpCode, errorCode, and errorMsg are common response fields. These fields are not assigned values when this operation is successfully processed, but they are not guaranteed to be omitted from the response.</description></item>
        /// <item><description>If useVpcEndpoint is set to true and the server does not have an OSS VPC endpoint configured, URL generation fails and does not automatically fall back to the default endpoint.</description></item>
        /// <item><description>The sample URL in data is masked and is used only to illustrate the format. It cannot be used for actual downloads.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLogviewDownloadUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// GetLogviewDownloadUrlResponse
        /// </returns>
        public GetLogviewDownloadUrlResponse GetLogviewDownloadUrl(string project, string instance, GetLogviewDownloadUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetLogviewDownloadUrlWithOptions(project, instance, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the download link for the offline Logview file of an instance in a specified MaxCompute project. The link is valid for 10 minutes from the time of generation.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Generates an offline Logview file for a specified MaxCompute instance and returns a presigned Object Storage Service (OSS) download URL.</para>
        /// <h2>Procedure</h2>
        /// <ol>
        /// <item><description>Specify the project name by using the project path parameter, and specify the instance ID in the project by using the instance parameter.</description></item>
        /// <item><description>Set useVpcEndpoint based on the download environment. If this parameter is not specified or is set to false, the default OSS endpoint is used. If it is set to true, the OSS VPC endpoint configured on the server is used. The download client must have network access to the selected endpoint.</description></item>
        /// <item><description>Obtain the URL from the data field in the success response, and download the file within the validity period of the URL. The URL expires 10 minutes after it is generated. If the URL expires, call this operation again to obtain a new URL.</description></item>
        /// </ol>
        /// <h2>File and usage instructions</h2>
        /// <list type="bullet">
        /// <item><description>The downloaded file is named logview_detail_{project}_{instance}.txt, and the file content is offline Logview data in UTF-8 encoded JSON format. The specific data varies based on the instance task type and available information, and is not guaranteed to include execution results.</description></item>
        /// <item><description>Each call rebuilds and uploads the offline Logview data. The same file object path is used for the same project and instance, and a subsequent upload overwrites the previous content.</description></item>
        /// <item><description>This operation returns a download URL upon success and does not directly return a file stream. A success response identifies the request by using requestId and returns the download URL in data. httpCode, errorCode, and errorMsg are common response fields. These fields are not assigned values when this operation is successfully processed, but they are not guaranteed to be omitted from the response.</description></item>
        /// <item><description>If useVpcEndpoint is set to true and the server does not have an OSS VPC endpoint configured, URL generation fails and does not automatically fall back to the default endpoint.</description></item>
        /// <item><description>The sample URL in data is masked and is used only to illustrate the format. It cannot be used for actual downloads.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// GetLogviewDownloadUrlRequest
        /// </param>
        /// 
        /// <returns>
        /// GetLogviewDownloadUrlResponse
        /// </returns>
        public async Task<GetLogviewDownloadUrlResponse> GetLogviewDownloadUrlAsync(string project, string instance, GetLogviewDownloadUrlRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetLogviewDownloadUrlWithOptionsAsync(project, instance, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a single MMA asynchronous task.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsAsyncTaskResponse
        /// </returns>
        public GetMmsAsyncTaskResponse GetMmsAsyncTaskWithOptions(string sourceId, string asyncTaskId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsAsyncTask",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/asyncTasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(asyncTaskId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsAsyncTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a single MMA asynchronous task.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsAsyncTaskResponse
        /// </returns>
        public async Task<GetMmsAsyncTaskResponse> GetMmsAsyncTaskWithOptionsAsync(string sourceId, string asyncTaskId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsAsyncTask",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/asyncTasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(asyncTaskId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsAsyncTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a single MMA asynchronous task.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetMmsAsyncTaskResponse
        /// </returns>
        public GetMmsAsyncTaskResponse GetMmsAsyncTask(string sourceId, string asyncTaskId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetMmsAsyncTaskWithOptions(sourceId, asyncTaskId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a single MMA asynchronous task.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetMmsAsyncTaskResponse
        /// </returns>
        public async Task<GetMmsAsyncTaskResponse> GetMmsAsyncTaskAsync(string sourceId, string asyncTaskId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetMmsAsyncTaskWithOptionsAsync(sourceId, asyncTaskId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetMmsDataSourceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsDataSourceResponse
        /// </returns>
        public GetMmsDataSourceResponse GetMmsDataSourceWithOptions(string sourceId, GetMmsDataSourceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WithConfig))
            {
                query["withConfig"] = request.WithConfig;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsDataSource",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsDataSourceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetMmsDataSourceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsDataSourceResponse
        /// </returns>
        public async Task<GetMmsDataSourceResponse> GetMmsDataSourceWithOptionsAsync(string sourceId, GetMmsDataSourceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WithConfig))
            {
                query["withConfig"] = request.WithConfig;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsDataSource",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsDataSourceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetMmsDataSourceRequest
        /// </param>
        /// 
        /// <returns>
        /// GetMmsDataSourceResponse
        /// </returns>
        public GetMmsDataSourceResponse GetMmsDataSource(string sourceId, GetMmsDataSourceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetMmsDataSourceWithOptions(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetMmsDataSourceRequest
        /// </param>
        /// 
        /// <returns>
        /// GetMmsDataSourceResponse
        /// </returns>
        public async Task<GetMmsDataSourceResponse> GetMmsDataSourceAsync(string sourceId, GetMmsDataSourceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetMmsDataSourceWithOptionsAsync(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a database in an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsDbResponse
        /// </returns>
        public GetMmsDbResponse GetMmsDbWithOptions(string sourceId, string dbId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsDb",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/dbs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(dbId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsDbResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a database in an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsDbResponse
        /// </returns>
        public async Task<GetMmsDbResponse> GetMmsDbWithOptionsAsync(string sourceId, string dbId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsDb",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/dbs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(dbId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsDbResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a database in an MMA data source.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetMmsDbResponse
        /// </returns>
        public GetMmsDbResponse GetMmsDb(string sourceId, string dbId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetMmsDbWithOptions(sourceId, dbId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a database in an MMA data source.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetMmsDbResponse
        /// </returns>
        public async Task<GetMmsDbResponse> GetMmsDbAsync(string sourceId, string dbId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetMmsDbWithOptionsAsync(sourceId, dbId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single MMA metadata retrieval task.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsFetchMetadataJobResponse
        /// </returns>
        public GetMmsFetchMetadataJobResponse GetMmsFetchMetadataJobWithOptions(string sourceId, string scanId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsFetchMetadataJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/scans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(scanId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsFetchMetadataJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single MMA metadata retrieval task.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsFetchMetadataJobResponse
        /// </returns>
        public async Task<GetMmsFetchMetadataJobResponse> GetMmsFetchMetadataJobWithOptionsAsync(string sourceId, string scanId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsFetchMetadataJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/scans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(scanId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsFetchMetadataJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single MMA metadata retrieval task.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetMmsFetchMetadataJobResponse
        /// </returns>
        public GetMmsFetchMetadataJobResponse GetMmsFetchMetadataJob(string sourceId, string scanId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetMmsFetchMetadataJobWithOptions(sourceId, scanId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single MMA metadata retrieval task.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetMmsFetchMetadataJobResponse
        /// </returns>
        public async Task<GetMmsFetchMetadataJobResponse> GetMmsFetchMetadataJobAsync(string sourceId, string scanId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetMmsFetchMetadataJobWithOptionsAsync(sourceId, scanId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single MMA migration plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The requested migration job is not found under the specified data source, or the job is not visible to the current caller.
        /// <b>Solution</b> Verify the sourceId, and then call ListMmsJobs to query the visible jobs under the data source. Correct the jobId based on the job ID in the Message and retry.</para>
        /// </description>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsJobResponse
        /// </returns>
        public GetMmsJobResponse GetMmsJobWithOptions(string sourceId, string jobId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single MMA migration plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The requested migration job is not found under the specified data source, or the job is not visible to the current caller.
        /// <b>Solution</b> Verify the sourceId, and then call ListMmsJobs to query the visible jobs under the data source. Correct the jobId based on the job ID in the Message and retry.</para>
        /// </description>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsJobResponse
        /// </returns>
        public async Task<GetMmsJobResponse> GetMmsJobWithOptionsAsync(string sourceId, string jobId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single MMA migration plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The requested migration job is not found under the specified data source, or the job is not visible to the current caller.
        /// <b>Solution</b> Verify the sourceId, and then call ListMmsJobs to query the visible jobs under the data source. Correct the jobId based on the job ID in the Message and retry.</para>
        /// </description>
        /// 
        /// <returns>
        /// GetMmsJobResponse
        /// </returns>
        public GetMmsJobResponse GetMmsJob(string sourceId, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetMmsJobWithOptions(sourceId, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single MMA migration plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The requested migration job is not found under the specified data source, or the job is not visible to the current caller.
        /// <b>Solution</b> Verify the sourceId, and then call ListMmsJobs to query the visible jobs under the data source. Correct the jobId based on the job ID in the Message and retry.</para>
        /// </description>
        /// 
        /// <returns>
        /// GetMmsJobResponse
        /// </returns>
        public async Task<GetMmsJobResponse> GetMmsJobAsync(string sourceId, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetMmsJobWithOptionsAsync(sourceId, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the average bandwidth, per-minute bandwidth details, and effective maximum bandwidth of a specified NetworkLink for the current user within a given time range.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetMmsNetworkBandwidthRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsNetworkBandwidthResponse
        /// </returns>
        public GetMmsNetworkBandwidthResponse GetMmsNetworkBandwidthWithOptions(GetMmsNetworkBandwidthRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Networklink))
            {
                query["networklink"] = request.Networklink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsNetworkBandwidth",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/observation/networkBandwidth",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsNetworkBandwidthResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the average bandwidth, per-minute bandwidth details, and effective maximum bandwidth of a specified NetworkLink for the current user within a given time range.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetMmsNetworkBandwidthRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsNetworkBandwidthResponse
        /// </returns>
        public async Task<GetMmsNetworkBandwidthResponse> GetMmsNetworkBandwidthWithOptionsAsync(GetMmsNetworkBandwidthRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Networklink))
            {
                query["networklink"] = request.Networklink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsNetworkBandwidth",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/observation/networkBandwidth",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsNetworkBandwidthResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the average bandwidth, per-minute bandwidth details, and effective maximum bandwidth of a specified NetworkLink for the current user within a given time range.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetMmsNetworkBandwidthRequest
        /// </param>
        /// 
        /// <returns>
        /// GetMmsNetworkBandwidthResponse
        /// </returns>
        public GetMmsNetworkBandwidthResponse GetMmsNetworkBandwidth(GetMmsNetworkBandwidthRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetMmsNetworkBandwidthWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the average bandwidth, per-minute bandwidth details, and effective maximum bandwidth of a specified NetworkLink for the current user within a given time range.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetMmsNetworkBandwidthRequest
        /// </param>
        /// 
        /// <returns>
        /// GetMmsNetworkBandwidthResponse
        /// </returns>
        public async Task<GetMmsNetworkBandwidthResponse> GetMmsNetworkBandwidthAsync(GetMmsNetworkBandwidthRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetMmsNetworkBandwidthWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a partition in an MMA data source.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The requested partition is not found under the specified data source, or the partition is invisible to the current caller.
        /// <b>Solution</b> Verify the <c>sourceId</c> and <c>partitionId</c> values. Call <c>ListMmsPartitions</c> under the corresponding table to query visible partitions, and confirm the partition ID before querying.</para>
        /// </description>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsPartitionResponse
        /// </returns>
        public GetMmsPartitionResponse GetMmsPartitionWithOptions(string sourceId, string partitionId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsPartition",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/partitions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(partitionId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsPartitionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a partition in an MMA data source.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The requested partition is not found under the specified data source, or the partition is invisible to the current caller.
        /// <b>Solution</b> Verify the <c>sourceId</c> and <c>partitionId</c> values. Call <c>ListMmsPartitions</c> under the corresponding table to query visible partitions, and confirm the partition ID before querying.</para>
        /// </description>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsPartitionResponse
        /// </returns>
        public async Task<GetMmsPartitionResponse> GetMmsPartitionWithOptionsAsync(string sourceId, string partitionId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsPartition",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/partitions/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(partitionId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsPartitionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a partition in an MMA data source.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The requested partition is not found under the specified data source, or the partition is invisible to the current caller.
        /// <b>Solution</b> Verify the <c>sourceId</c> and <c>partitionId</c> values. Call <c>ListMmsPartitions</c> under the corresponding table to query visible partitions, and confirm the partition ID before querying.</para>
        /// </description>
        /// 
        /// <returns>
        /// GetMmsPartitionResponse
        /// </returns>
        public GetMmsPartitionResponse GetMmsPartition(string sourceId, string partitionId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetMmsPartitionWithOptions(sourceId, partitionId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a partition in an MMA data source.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The requested partition is not found under the specified data source, or the partition is invisible to the current caller.
        /// <b>Solution</b> Verify the <c>sourceId</c> and <c>partitionId</c> values. Call <c>ListMmsPartitions</c> under the corresponding table to query visible partitions, and confirm the partition ID before querying.</para>
        /// </description>
        /// 
        /// <returns>
        /// GetMmsPartitionResponse
        /// </returns>
        public async Task<GetMmsPartitionResponse> GetMmsPartitionAsync(string sourceId, string partitionId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetMmsPartitionWithOptionsAsync(sourceId, partitionId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a specific table in an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsTableResponse
        /// </returns>
        public GetMmsTableResponse GetMmsTableWithOptions(string sourceId, string tableId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsTable",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tables/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(tableId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsTableResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a specific table in an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsTableResponse
        /// </returns>
        public async Task<GetMmsTableResponse> GetMmsTableWithOptionsAsync(string sourceId, string tableId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsTable",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tables/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(tableId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsTableResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a specific table in an MMA data source.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetMmsTableResponse
        /// </returns>
        public GetMmsTableResponse GetMmsTable(string sourceId, string tableId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetMmsTableWithOptions(sourceId, tableId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a specific table in an MMA data source.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetMmsTableResponse
        /// </returns>
        public async Task<GetMmsTableResponse> GetMmsTableAsync(string sourceId, string tableId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetMmsTableWithOptionsAsync(sourceId, tableId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single migration task.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsTaskResponse
        /// </returns>
        public GetMmsTaskResponse GetMmsTaskWithOptions(string sourceId, string taskId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsTask",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single migration task.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsTaskResponse
        /// </returns>
        public async Task<GetMmsTaskResponse> GetMmsTaskWithOptionsAsync(string sourceId, string taskId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsTask",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single migration task.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetMmsTaskResponse
        /// </returns>
        public GetMmsTaskResponse GetMmsTask(string sourceId, string taskId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetMmsTaskWithOptions(sourceId, taskId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the details of a single migration task.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetMmsTaskResponse
        /// </returns>
        public async Task<GetMmsTaskResponse> GetMmsTaskAsync(string sourceId, string taskId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetMmsTaskWithOptionsAsync(sourceId, taskId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the configuration and status of a specified data migration scheduled task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission Service.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The specified data source or scheduled task cannot be found in the current call scope.
        /// <b>Solution</b> First, check Message to determine whether the missing item is a data source or a scheduled task. Use ListMmsDataSources to verify sourceId, and then use ListMmsTimers to verify timerId under the data source.</para>
        /// </description>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsTimerResponse
        /// </returns>
        public GetMmsTimerResponse GetMmsTimerWithOptions(string sourceId, string timerId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsTimer",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/timers/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(timerId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsTimerResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the configuration and status of a specified data migration scheduled task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission Service.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The specified data source or scheduled task cannot be found in the current call scope.
        /// <b>Solution</b> First, check Message to determine whether the missing item is a data source or a scheduled task. Use ListMmsDataSources to verify sourceId, and then use ListMmsTimers to verify timerId under the data source.</para>
        /// </description>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetMmsTimerResponse
        /// </returns>
        public async Task<GetMmsTimerResponse> GetMmsTimerWithOptionsAsync(string sourceId, string timerId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetMmsTimer",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/timers/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(timerId),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetMmsTimerResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the configuration and status of a specified data migration scheduled task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission Service.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The specified data source or scheduled task cannot be found in the current call scope.
        /// <b>Solution</b> First, check Message to determine whether the missing item is a data source or a scheduled task. Use ListMmsDataSources to verify sourceId, and then use ListMmsTimers to verify timerId under the data source.</para>
        /// </description>
        /// 
        /// <returns>
        /// GetMmsTimerResponse
        /// </returns>
        public GetMmsTimerResponse GetMmsTimer(string sourceId, string timerId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetMmsTimerWithOptions(sourceId, timerId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the configuration and status of a specified data migration scheduled task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission Service.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The specified data source or scheduled task cannot be found in the current call scope.
        /// <b>Solution</b> First, check Message to determine whether the missing item is a data source or a scheduled task. Use ListMmsDataSources to verify sourceId, and then use ListMmsTimers to verify timerId under the data source.</para>
        /// </description>
        /// 
        /// <returns>
        /// GetMmsTimerResponse
        /// </returns>
        public async Task<GetMmsTimerResponse> GetMmsTimerAsync(string sourceId, string timerId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetMmsTimerWithOptionsAsync(sourceId, timerId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the information about a package.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPackageRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPackageResponse
        /// </returns>
        public GetPackageResponse GetPackageWithOptions(string projectName, string packageName, GetPackageRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceProject))
            {
                query["sourceProject"] = request.SourceProject;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetPackage",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/packages/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(packageName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPackageResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the information about a package.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPackageRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetPackageResponse
        /// </returns>
        public async Task<GetPackageResponse> GetPackageWithOptionsAsync(string projectName, string packageName, GetPackageRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceProject))
            {
                query["sourceProject"] = request.SourceProject;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetPackage",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/packages/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(packageName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetPackageResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the information about a package.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPackageRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPackageResponse
        /// </returns>
        public GetPackageResponse GetPackage(string projectName, string packageName, GetPackageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetPackageWithOptions(projectName, packageName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the information about a package.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetPackageRequest
        /// </param>
        /// 
        /// <returns>
        /// GetPackageResponse
        /// </returns>
        public async Task<GetPackageResponse> GetPackageAsync(string projectName, string packageName, GetPackageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetPackageWithOptionsAsync(projectName, packageName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the migration partitions, data volume, and node progress for each data source of the current user in the current region by using paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetProgressRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetProgressResponse
        /// </returns>
        public GetProgressResponse GetProgressWithOptions(GetProgressRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetProgress",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/observation/progress",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetProgressResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the migration partitions, data volume, and node progress for each data source of the current user in the current region by using paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetProgressRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetProgressResponse
        /// </returns>
        public async Task<GetProgressResponse> GetProgressWithOptionsAsync(GetProgressRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetProgress",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/observation/progress",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetProgressResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the migration partitions, data volume, and node progress for each data source of the current user in the current region by using paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetProgressRequest
        /// </param>
        /// 
        /// <returns>
        /// GetProgressResponse
        /// </returns>
        public GetProgressResponse GetProgress(GetProgressRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetProgressWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the migration partitions, data volume, and node progress for each data source of the current user in the current region by using paging.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetProgressRequest
        /// </param>
        /// 
        /// <returns>
        /// GetProgressResponse
        /// </returns>
        public async Task<GetProgressResponse> GetProgressAsync(GetProgressRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetProgressWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic information of a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetProjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetProjectResponse
        /// </returns>
        public GetProjectResponse GetProjectWithOptions(string projectName, GetProjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Verbose))
            {
                query["verbose"] = request.Verbose;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WithQuotaProductType))
            {
                query["withQuotaProductType"] = request.WithQuotaProductType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WithStorageTierInfo))
            {
                query["withStorageTierInfo"] = request.WithStorageTierInfo;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetProject",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetProjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic information of a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetProjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetProjectResponse
        /// </returns>
        public async Task<GetProjectResponse> GetProjectWithOptionsAsync(string projectName, GetProjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Verbose))
            {
                query["verbose"] = request.Verbose;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WithQuotaProductType))
            {
                query["withQuotaProductType"] = request.WithQuotaProductType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.WithStorageTierInfo))
            {
                query["withStorageTierInfo"] = request.WithStorageTierInfo;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetProject",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetProjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic information of a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// GetProjectResponse
        /// </returns>
        public GetProjectResponse GetProject(string projectName, GetProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetProjectWithOptions(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the basic information of a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetProjectRequest
        /// </param>
        /// 
        /// <returns>
        /// GetProjectResponse
        /// </returns>
        public async Task<GetProjectResponse> GetProjectAsync(string projectName, GetProjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetProjectWithOptionsAsync(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information of a specified first-level quota group. Note: This API operation will be retired on July 31, 2024. The QueryQuota API operation will be provided as a replacement, with identical request parameters, response elements, and features.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetQuotaRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaResponse
        /// </returns>
        public GetQuotaResponse GetQuotaWithOptions(string nickname, GetQuotaRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AkProven))
            {
                query["AkProven"] = request.AkProven;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Mock))
            {
                query["mock"] = request.Mock;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetQuota",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetQuotaResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information of a specified first-level quota group. Note: This API operation will be retired on July 31, 2024. The QueryQuota API operation will be provided as a replacement, with identical request parameters, response elements, and features.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetQuotaRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaResponse
        /// </returns>
        public async Task<GetQuotaResponse> GetQuotaWithOptionsAsync(string nickname, GetQuotaRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AkProven))
            {
                query["AkProven"] = request.AkProven;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Mock))
            {
                query["mock"] = request.Mock;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetQuota",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetQuotaResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information of a specified first-level quota group. Note: This API operation will be retired on July 31, 2024. The QueryQuota API operation will be provided as a replacement, with identical request parameters, response elements, and features.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetQuotaRequest
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaResponse
        /// </returns>
        public GetQuotaResponse GetQuota(string nickname, GetQuotaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetQuotaWithOptions(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information of a specified first-level quota group. Note: This API operation will be retired on July 31, 2024. The QueryQuota API operation will be provided as a replacement, with identical request parameters, response elements, and features.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetQuotaRequest
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaResponse
        /// </returns>
        public async Task<GetQuotaResponse> GetQuotaAsync(string nickname, GetQuotaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetQuotaWithOptionsAsync(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves quota plan information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetQuotaPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaPlanResponse
        /// </returns>
        public GetQuotaPlanResponse GetQuotaPlanWithOptions(string nickname, string planName, GetQuotaPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetQuotaPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves quota plan information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetQuotaPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaPlanResponse
        /// </returns>
        public async Task<GetQuotaPlanResponse> GetQuotaPlanWithOptionsAsync(string nickname, string planName, GetQuotaPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetQuotaPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves quota plan information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetQuotaPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaPlanResponse
        /// </returns>
        public GetQuotaPlanResponse GetQuotaPlan(string nickname, string planName, GetQuotaPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetQuotaPlanWithOptions(nickname, planName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves quota plan information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetQuotaPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaPlanResponse
        /// </returns>
        public async Task<GetQuotaPlanResponse> GetQuotaPlanAsync(string nickname, string planName, GetQuotaPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetQuotaPlanWithOptionsAsync(nickname, planName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the scheduling plan for a quota plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetQuotaScheduleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaScheduleResponse
        /// </returns>
        public GetQuotaScheduleResponse GetQuotaScheduleWithOptions(string nickname, GetQuotaScheduleRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayTimezone))
            {
                query["displayTimezone"] = request.DisplayTimezone;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetQuotaSchedule",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/schedule",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetQuotaScheduleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the scheduling plan for a quota plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetQuotaScheduleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaScheduleResponse
        /// </returns>
        public async Task<GetQuotaScheduleResponse> GetQuotaScheduleWithOptionsAsync(string nickname, GetQuotaScheduleRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DisplayTimezone))
            {
                query["displayTimezone"] = request.DisplayTimezone;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetQuotaSchedule",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/schedule",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetQuotaScheduleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the scheduling plan for a quota plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetQuotaScheduleRequest
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaScheduleResponse
        /// </returns>
        public GetQuotaScheduleResponse GetQuotaSchedule(string nickname, GetQuotaScheduleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetQuotaScheduleWithOptions(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the scheduling plan for a quota plan.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetQuotaScheduleRequest
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaScheduleResponse
        /// </returns>
        public async Task<GetQuotaScheduleResponse> GetQuotaScheduleAsync(string nickname, GetQuotaScheduleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetQuotaScheduleWithOptionsAsync(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries quota resource consumption information.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetQuotaUsageRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaUsageResponse
        /// </returns>
        public GetQuotaUsageResponse GetQuotaUsageWithOptions(string nickname, GetQuotaUsageRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetQuotaUsageShrinkRequest request = new GetQuotaUsageShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.PlotTypes))
            {
                request.PlotTypesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.PlotTypes, "plotTypes", "simple");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.YAxisTypes))
            {
                request.YAxisTypesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.YAxisTypes, "yAxisTypes", "simple");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AggMethod))
            {
                query["aggMethod"] = request.AggMethod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                query["from"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlotTypesShrink))
            {
                query["plotTypes"] = request.PlotTypesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductId))
            {
                query["productId"] = request.ProductId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubQuotaNickname))
            {
                query["subQuotaNickname"] = request.SubQuotaNickname;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                query["to"] = request.To;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.YAxisTypesShrink))
            {
                query["yAxisTypes"] = request.YAxisTypesShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetQuotaUsage",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/usage",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetQuotaUsageResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries quota resource consumption information.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetQuotaUsageRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaUsageResponse
        /// </returns>
        public async Task<GetQuotaUsageResponse> GetQuotaUsageWithOptionsAsync(string nickname, GetQuotaUsageRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetQuotaUsageShrinkRequest request = new GetQuotaUsageShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.PlotTypes))
            {
                request.PlotTypesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.PlotTypes, "plotTypes", "simple");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.YAxisTypes))
            {
                request.YAxisTypesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.YAxisTypes, "yAxisTypes", "simple");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AggMethod))
            {
                query["aggMethod"] = request.AggMethod;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                query["from"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PlotTypesShrink))
            {
                query["plotTypes"] = request.PlotTypesShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductId))
            {
                query["productId"] = request.ProductId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubQuotaNickname))
            {
                query["subQuotaNickname"] = request.SubQuotaNickname;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                query["to"] = request.To;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.YAxisTypesShrink))
            {
                query["yAxisTypes"] = request.YAxisTypesShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetQuotaUsage",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/usage",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetQuotaUsageResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries quota resource consumption information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetQuotaUsageRequest
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaUsageResponse
        /// </returns>
        public GetQuotaUsageResponse GetQuotaUsage(string nickname, GetQuotaUsageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetQuotaUsageWithOptions(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries quota resource consumption information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetQuotaUsageRequest
        /// </param>
        /// 
        /// <returns>
        /// GetQuotaUsageResponse
        /// </returns>
        public async Task<GetQuotaUsageResponse> GetQuotaUsageAsync(string nickname, GetQuotaUsageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetQuotaUsageWithOptionsAsync(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the ACL-based permissions that is granted to a project-level role.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetRoleAclResponse
        /// </returns>
        public GetRoleAclResponse GetRoleAclWithOptions(string projectName, string roleName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetRoleAcl",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(roleName) + "/roleAcl",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetRoleAclResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the ACL-based permissions that is granted to a project-level role.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetRoleAclResponse
        /// </returns>
        public async Task<GetRoleAclResponse> GetRoleAclWithOptionsAsync(string projectName, string roleName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetRoleAcl",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(roleName) + "/roleAcl",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetRoleAclResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the ACL-based permissions that is granted to a project-level role.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetRoleAclResponse
        /// </returns>
        public GetRoleAclResponse GetRoleAcl(string projectName, string roleName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetRoleAclWithOptions(projectName, roleName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the ACL-based permissions that is granted to a project-level role.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetRoleAclResponse
        /// </returns>
        public async Task<GetRoleAclResponse> GetRoleAclAsync(string projectName, string roleName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetRoleAclWithOptionsAsync(projectName, roleName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains ACL-based permissions on an object that are granted to a project-level role.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetRoleAclOnObjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetRoleAclOnObjectResponse
        /// </returns>
        public GetRoleAclOnObjectResponse GetRoleAclOnObjectWithOptions(string projectName, string roleName, GetRoleAclOnObjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectName))
            {
                query["objectName"] = request.ObjectName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectType))
            {
                query["objectType"] = request.ObjectType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetRoleAclOnObject",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(roleName) + "/acl",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetRoleAclOnObjectResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains ACL-based permissions on an object that are granted to a project-level role.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetRoleAclOnObjectRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetRoleAclOnObjectResponse
        /// </returns>
        public async Task<GetRoleAclOnObjectResponse> GetRoleAclOnObjectWithOptionsAsync(string projectName, string roleName, GetRoleAclOnObjectRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectName))
            {
                query["objectName"] = request.ObjectName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ObjectType))
            {
                query["objectType"] = request.ObjectType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetRoleAclOnObject",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(roleName) + "/acl",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetRoleAclOnObjectResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains ACL-based permissions on an object that are granted to a project-level role.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetRoleAclOnObjectRequest
        /// </param>
        /// 
        /// <returns>
        /// GetRoleAclOnObjectResponse
        /// </returns>
        public GetRoleAclOnObjectResponse GetRoleAclOnObject(string projectName, string roleName, GetRoleAclOnObjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetRoleAclOnObjectWithOptions(projectName, roleName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains ACL-based permissions on an object that are granted to a project-level role.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetRoleAclOnObjectRequest
        /// </param>
        /// 
        /// <returns>
        /// GetRoleAclOnObjectResponse
        /// </returns>
        public async Task<GetRoleAclOnObjectResponse> GetRoleAclOnObjectAsync(string projectName, string roleName, GetRoleAclOnObjectRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetRoleAclOnObjectWithOptionsAsync(projectName, roleName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the policy authorization content of a project-level role.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetRolePolicyResponse
        /// </returns>
        public GetRolePolicyResponse GetRolePolicyWithOptions(string projectName, string roleName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetRolePolicy",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(roleName) + "/policy",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetRolePolicyResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the policy authorization content of a project-level role.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetRolePolicyResponse
        /// </returns>
        public async Task<GetRolePolicyResponse> GetRolePolicyWithOptionsAsync(string projectName, string roleName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetRolePolicy",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(roleName) + "/policy",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetRolePolicyResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the policy authorization content of a project-level role.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetRolePolicyResponse
        /// </returns>
        public GetRolePolicyResponse GetRolePolicy(string projectName, string roleName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetRolePolicyWithOptions(projectName, roleName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the policy authorization content of a project-level role.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetRolePolicyResponse
        /// </returns>
        public async Task<GetRolePolicyResponse> GetRolePolicyAsync(string projectName, string roleName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetRolePolicyWithOptionsAsync(projectName, roleName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the running state data of jobs that are in the running state in a specified period of time.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetRunningJobsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetRunningJobsResponse
        /// </returns>
        public GetRunningJobsResponse GetRunningJobsWithOptions(GetRunningJobsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetRunningJobsShrinkRequest request = new GetRunningJobsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.JobOwnerList))
            {
                request.JobOwnerListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.JobOwnerList, "jobOwnerList", "simple");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.QuotaNicknameList))
            {
                request.QuotaNicknameListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.QuotaNicknameList, "quotaNicknameList", "simple");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                query["from"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobOwnerListShrink))
            {
                query["jobOwnerList"] = request.JobOwnerListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaNicknameListShrink))
            {
                query["quotaNicknameList"] = request.QuotaNicknameListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                query["to"] = request.To;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetRunningJobs",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/jobs/runningJobs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetRunningJobsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the running state data of jobs that are in the running state in a specified period of time.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetRunningJobsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetRunningJobsResponse
        /// </returns>
        public async Task<GetRunningJobsResponse> GetRunningJobsWithOptionsAsync(GetRunningJobsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetRunningJobsShrinkRequest request = new GetRunningJobsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.JobOwnerList))
            {
                request.JobOwnerListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.JobOwnerList, "jobOwnerList", "simple");
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.QuotaNicknameList))
            {
                request.QuotaNicknameListShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.QuotaNicknameList, "quotaNicknameList", "simple");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                query["from"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobOwnerListShrink))
            {
                query["jobOwnerList"] = request.JobOwnerListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaNicknameListShrink))
            {
                query["quotaNicknameList"] = request.QuotaNicknameListShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                query["to"] = request.To;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetRunningJobs",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/jobs/runningJobs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetRunningJobsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the running state data of jobs that are in the running state in a specified period of time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetRunningJobsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetRunningJobsResponse
        /// </returns>
        public GetRunningJobsResponse GetRunningJobs(GetRunningJobsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetRunningJobsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the running state data of jobs that are in the running state in a specified period of time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetRunningJobsRequest
        /// </param>
        /// 
        /// <returns>
        /// GetRunningJobsResponse
        /// </returns>
        public async Task<GetRunningJobsResponse> GetRunningJobsAsync(GetRunningJobsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetRunningJobsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the statistics on the data volume of completed migration tasks for each data source in the current region by day or hour.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSpeedRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSpeedResponse
        /// </returns>
        public GetSpeedResponse GetSpeedWithOptions(GetSpeedRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.End))
            {
                query["end"] = request.End;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Interval))
            {
                query["interval"] = request.Interval;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Start))
            {
                query["start"] = request.Start;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSpeed",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/observation/speed",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSpeedResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the statistics on the data volume of completed migration tasks for each data source in the current region by day or hour.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSpeedRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetSpeedResponse
        /// </returns>
        public async Task<GetSpeedResponse> GetSpeedWithOptionsAsync(GetSpeedRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.End))
            {
                query["end"] = request.End;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Interval))
            {
                query["interval"] = request.Interval;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Start))
            {
                query["start"] = request.Start;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetSpeed",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/observation/speed",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetSpeedResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the statistics on the data volume of completed migration tasks for each data source in the current region by day or hour.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSpeedRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSpeedResponse
        /// </returns>
        public GetSpeedResponse GetSpeed(GetSpeedRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetSpeedWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the statistics on the data volume of completed migration tasks for each data source in the current region by day or hour.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetSpeedRequest
        /// </param>
        /// 
        /// <returns>
        /// GetSpeedResponse
        /// </returns>
        public async Task<GetSpeedResponse> GetSpeedAsync(GetSpeedRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetSpeedWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the total storage information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStorageAmountSummaryRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetStorageAmountSummaryResponse
        /// </returns>
        public GetStorageAmountSummaryResponse GetStorageAmountSummaryWithOptions(GetStorageAmountSummaryRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Date))
            {
                query["date"] = request.Date;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetStorageAmountSummary",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/analysis/storage/amount",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetStorageAmountSummaryResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the total storage information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStorageAmountSummaryRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetStorageAmountSummaryResponse
        /// </returns>
        public async Task<GetStorageAmountSummaryResponse> GetStorageAmountSummaryWithOptionsAsync(GetStorageAmountSummaryRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Date))
            {
                query["date"] = request.Date;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetStorageAmountSummary",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/analysis/storage/amount",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetStorageAmountSummaryResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the total storage information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStorageAmountSummaryRequest
        /// </param>
        /// 
        /// <returns>
        /// GetStorageAmountSummaryResponse
        /// </returns>
        public GetStorageAmountSummaryResponse GetStorageAmountSummary(GetStorageAmountSummaryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetStorageAmountSummaryWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the total storage information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStorageAmountSummaryRequest
        /// </param>
        /// 
        /// <returns>
        /// GetStorageAmountSummaryResponse
        /// </returns>
        public async Task<GetStorageAmountSummaryResponse> GetStorageAmountSummaryAsync(GetStorageAmountSummaryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetStorageAmountSummaryWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves storage usage information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStorageSizeSummaryRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetStorageSizeSummaryResponse
        /// </returns>
        public GetStorageSizeSummaryResponse GetStorageSizeSummaryWithOptions(GetStorageSizeSummaryRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Date))
            {
                query["date"] = request.Date;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetStorageSizeSummary",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/analysis/storage/size",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetStorageSizeSummaryResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves storage usage information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStorageSizeSummaryRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetStorageSizeSummaryResponse
        /// </returns>
        public async Task<GetStorageSizeSummaryResponse> GetStorageSizeSummaryWithOptionsAsync(GetStorageSizeSummaryRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Date))
            {
                query["date"] = request.Date;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetStorageSizeSummary",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/analysis/storage/size",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetStorageSizeSummaryResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves storage usage information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStorageSizeSummaryRequest
        /// </param>
        /// 
        /// <returns>
        /// GetStorageSizeSummaryResponse
        /// </returns>
        public GetStorageSizeSummaryResponse GetStorageSizeSummary(GetStorageSizeSummaryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetStorageSizeSummaryWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves storage usage information.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStorageSizeSummaryRequest
        /// </param>
        /// 
        /// <returns>
        /// GetStorageSizeSummaryResponse
        /// </returns>
        public async Task<GetStorageSizeSummaryResponse> GetStorageSizeSummaryAsync(GetStorageSizeSummaryRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetStorageSizeSummaryWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the year-over-year changes in storage trends.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetStorageSummaryComparedRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetStorageSummaryComparedResponse
        /// </returns>
        public GetStorageSummaryComparedResponse GetStorageSummaryComparedWithOptions(string type, GetStorageSummaryComparedRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetStorageSummaryComparedShrinkRequest request = new GetStorageSummaryComparedShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Projects))
            {
                request.ProjectsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Projects, "projects", "simple");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BeginDate))
            {
                query["beginDate"] = request.BeginDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                query["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectsShrink))
            {
                query["projects"] = request.ProjectsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetStorageSummaryCompared",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/analysis/storage/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(type) + "/compared",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetStorageSummaryComparedResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the year-over-year changes in storage trends.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// GetStorageSummaryComparedRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetStorageSummaryComparedResponse
        /// </returns>
        public async Task<GetStorageSummaryComparedResponse> GetStorageSummaryComparedWithOptionsAsync(string type, GetStorageSummaryComparedRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            GetStorageSummaryComparedShrinkRequest request = new GetStorageSummaryComparedShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Projects))
            {
                request.ProjectsShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Projects, "projects", "simple");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BeginDate))
            {
                query["beginDate"] = request.BeginDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                query["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectsShrink))
            {
                query["projects"] = request.ProjectsShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetStorageSummaryCompared",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/analysis/storage/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(type) + "/compared",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetStorageSummaryComparedResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the year-over-year changes in storage trends.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStorageSummaryComparedRequest
        /// </param>
        /// 
        /// <returns>
        /// GetStorageSummaryComparedResponse
        /// </returns>
        public GetStorageSummaryComparedResponse GetStorageSummaryCompared(string type, GetStorageSummaryComparedRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetStorageSummaryComparedWithOptions(type, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the year-over-year changes in storage trends.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetStorageSummaryComparedRequest
        /// </param>
        /// 
        /// <returns>
        /// GetStorageSummaryComparedResponse
        /// </returns>
        public async Task<GetStorageSummaryComparedResponse> GetStorageSummaryComparedAsync(string type, GetStorageSummaryComparedRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetStorageSummaryComparedWithOptionsAsync(type, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about MaxCompute internal tables, views, external tables, clustered tables, or transactional tables.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTableInfoRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTableInfoResponse
        /// </returns>
        public GetTableInfoResponse GetTableInfoWithOptions(string projectName, string tableName, GetTableInfoRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SchemaName))
            {
                query["schemaName"] = request.SchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTableInfo",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/tables/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(tableName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTableInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about MaxCompute internal tables, views, external tables, clustered tables, or transactional tables.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTableInfoRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTableInfoResponse
        /// </returns>
        public async Task<GetTableInfoResponse> GetTableInfoWithOptionsAsync(string projectName, string tableName, GetTableInfoRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SchemaName))
            {
                query["schemaName"] = request.SchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTableInfo",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/tables/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(tableName),
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTableInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about MaxCompute internal tables, views, external tables, clustered tables, or transactional tables.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTableInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTableInfoResponse
        /// </returns>
        public GetTableInfoResponse GetTableInfo(string projectName, string tableName, GetTableInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetTableInfoWithOptions(projectName, tableName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves information about MaxCompute internal tables, views, external tables, clustered tables, or transactional tables.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// GetTableInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// GetTableInfoResponse
        /// </returns>
        public async Task<GetTableInfoResponse> GetTableInfoAsync(string projectName, string tableName, GetTableInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetTableInfoWithOptionsAsync(projectName, tableName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the trusted projects of the current project.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTrustedProjectsResponse
        /// </returns>
        public GetTrustedProjectsResponse GetTrustedProjectsWithOptions(string projectName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTrustedProjects",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/trustedProjects",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTrustedProjectsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the trusted projects of the current project.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// GetTrustedProjectsResponse
        /// </returns>
        public async Task<GetTrustedProjectsResponse> GetTrustedProjectsWithOptionsAsync(string projectName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "GetTrustedProjects",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/trustedProjects",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<GetTrustedProjectsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the trusted projects of the current project.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetTrustedProjectsResponse
        /// </returns>
        public GetTrustedProjectsResponse GetTrustedProjects(string projectName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return GetTrustedProjectsWithOptions(projectName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains the trusted projects of the current project.</para>
        /// </summary>
        /// 
        /// <returns>
        /// GetTrustedProjectsResponse
        /// </returns>
        public async Task<GetTrustedProjectsResponse> GetTrustedProjectsAsync(string projectName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await GetTrustedProjectsWithOptionsAsync(projectName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops multiple specified MaxCompute job instances in batches. Each item requires both the instance ID and the project name. Multiple instances in a single request are processed independently. If one item fails, other instances may have already been stopped.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b>: The <c>instanceId</c> in the request did not pass the MaxQA job validation.
        /// <b>Solution</b>: If you receive <c>invalid MaxQA job</c>, use <c>ListJobInfos</c> to verify the <c>instanceId</c> and job status. Confirm that the job to be stopped is the target job and is still running before you retry.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// KillJobsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// KillJobsResponse
        /// </returns>
        public KillJobsResponse KillJobsWithOptions(KillJobsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "KillJobs",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/jobs/kill",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<KillJobsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops multiple specified MaxCompute job instances in batches. Each item requires both the instance ID and the project name. Multiple instances in a single request are processed independently. If one item fails, other instances may have already been stopped.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b>: The <c>instanceId</c> in the request did not pass the MaxQA job validation.
        /// <b>Solution</b>: If you receive <c>invalid MaxQA job</c>, use <c>ListJobInfos</c> to verify the <c>instanceId</c> and job status. Confirm that the job to be stopped is the target job and is still running before you retry.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// KillJobsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// KillJobsResponse
        /// </returns>
        public async Task<KillJobsResponse> KillJobsWithOptionsAsync(KillJobsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "KillJobs",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/jobs/kill",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<KillJobsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops multiple specified MaxCompute job instances in batches. Each item requires both the instance ID and the project name. Multiple instances in a single request are processed independently. If one item fails, other instances may have already been stopped.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b>: The <c>instanceId</c> in the request did not pass the MaxQA job validation.
        /// <b>Solution</b>: If you receive <c>invalid MaxQA job</c>, use <c>ListJobInfos</c> to verify the <c>instanceId</c> and job status. Confirm that the job to be stopped is the target job and is still running before you retry.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// KillJobsRequest
        /// </param>
        /// 
        /// <returns>
        /// KillJobsResponse
        /// </returns>
        public KillJobsResponse KillJobs(KillJobsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return KillJobsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops multiple specified MaxCompute job instances in batches. Each item requires both the instance ID and the project name. Multiple instances in a single request are processed independently. If one item fails, other instances may have already been stopped.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b>: The <c>instanceId</c> in the request did not pass the MaxQA job validation.
        /// <b>Solution</b>: If you receive <c>invalid MaxQA job</c>, use <c>ListJobInfos</c> to verify the <c>instanceId</c> and job status. Confirm that the job to be stopped is the target job and is still running before you retry.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// KillJobsRequest
        /// </param>
        /// 
        /// <returns>
        /// KillJobsResponse
        /// </returns>
        public async Task<KillJobsResponse> KillJobsAsync(KillJobsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await KillJobsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on the list of analysis artifacts for the current account. You can filter the results by session and artifact type.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListArtifactsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListArtifactsResponse
        /// </returns>
        public ListArtifactsResponse ListArtifactsWithOptions(ListArtifactsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Archived))
            {
                query["archived"] = request.Archived;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConversationId))
            {
                query["conversationId"] = request.ConversationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ManagedOnly))
            {
                query["managedOnly"] = request.ManagedOnly;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Search))
            {
                query["search"] = request.Search;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListArtifacts",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/ai/artifacts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListArtifactsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on the list of analysis artifacts for the current account. You can filter the results by session and artifact type.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListArtifactsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListArtifactsResponse
        /// </returns>
        public async Task<ListArtifactsResponse> ListArtifactsWithOptionsAsync(ListArtifactsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Archived))
            {
                query["archived"] = request.Archived;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConversationId))
            {
                query["conversationId"] = request.ConversationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ManagedOnly))
            {
                query["managedOnly"] = request.ManagedOnly;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Search))
            {
                query["search"] = request.Search;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListArtifacts",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/ai/artifacts",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListArtifactsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on the list of analysis artifacts for the current account. You can filter the results by session and artifact type.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListArtifactsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListArtifactsResponse
        /// </returns>
        public ListArtifactsResponse ListArtifacts(ListArtifactsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListArtifactsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on the list of analysis artifacts for the current account. You can filter the results by session and artifact type.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListArtifactsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListArtifactsResponse
        /// </returns>
        public async Task<ListArtifactsResponse> ListArtifactsAsync(ListArtifactsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListArtifactsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists job compute usage at the instance level.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListComputeMetricsByInstanceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListComputeMetricsByInstanceResponse
        /// </returns>
        public ListComputeMetricsByInstanceResponse ListComputeMetricsByInstanceWithOptions(ListComputeMetricsByInstanceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                body["instanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobOwner))
            {
                body["jobOwner"] = request.JobOwner;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                body["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Signature))
            {
                body["signature"] = request.Signature;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SpecCodes))
            {
                body["specCodes"] = request.SpecCodes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Types))
            {
                body["types"] = request.Types;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListComputeMetricsByInstance",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/computeMetrics/listByInstance",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListComputeMetricsByInstanceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists job compute usage at the instance level.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListComputeMetricsByInstanceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListComputeMetricsByInstanceResponse
        /// </returns>
        public async Task<ListComputeMetricsByInstanceResponse> ListComputeMetricsByInstanceWithOptionsAsync(ListComputeMetricsByInstanceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                body["instanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobOwner))
            {
                body["jobOwner"] = request.JobOwner;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                body["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Signature))
            {
                body["signature"] = request.Signature;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SpecCodes))
            {
                body["specCodes"] = request.SpecCodes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Types))
            {
                body["types"] = request.Types;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListComputeMetricsByInstance",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/computeMetrics/listByInstance",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListComputeMetricsByInstanceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists job compute usage at the instance level.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListComputeMetricsByInstanceRequest
        /// </param>
        /// 
        /// <returns>
        /// ListComputeMetricsByInstanceResponse
        /// </returns>
        public ListComputeMetricsByInstanceResponse ListComputeMetricsByInstance(ListComputeMetricsByInstanceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListComputeMetricsByInstanceWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists job compute usage at the instance level.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListComputeMetricsByInstanceRequest
        /// </param>
        /// 
        /// <returns>
        /// ListComputeMetricsByInstanceResponse
        /// </returns>
        public async Task<ListComputeMetricsByInstanceResponse> ListComputeMetricsByInstanceAsync(ListComputeMetricsByInstanceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListComputeMetricsByInstanceWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of job compute usage by signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the details of jobs by signature.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListComputeMetricsBySignatureRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListComputeMetricsBySignatureResponse
        /// </returns>
        public ListComputeMetricsBySignatureResponse ListComputeMetricsBySignatureWithOptions(ListComputeMetricsBySignatureRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                body["instanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobOwner))
            {
                body["jobOwner"] = request.JobOwner;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                body["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Signature))
            {
                body["signature"] = request.Signature;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Types))
            {
                body["types"] = request.Types;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListComputeMetricsBySignature",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/computeMetrics/listBySignature",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListComputeMetricsBySignatureResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of job compute usage by signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the details of jobs by signature.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListComputeMetricsBySignatureRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListComputeMetricsBySignatureResponse
        /// </returns>
        public async Task<ListComputeMetricsBySignatureResponse> ListComputeMetricsBySignatureWithOptionsAsync(ListComputeMetricsBySignatureRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceId))
            {
                body["instanceId"] = request.InstanceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobOwner))
            {
                body["jobOwner"] = request.JobOwner;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                body["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Signature))
            {
                body["signature"] = request.Signature;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Types))
            {
                body["types"] = request.Types;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListComputeMetricsBySignature",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/computeMetrics/listBySignature",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListComputeMetricsBySignatureResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of job compute usage by signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the details of jobs by signature.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListComputeMetricsBySignatureRequest
        /// </param>
        /// 
        /// <returns>
        /// ListComputeMetricsBySignatureResponse
        /// </returns>
        public ListComputeMetricsBySignatureResponse ListComputeMetricsBySignature(ListComputeMetricsBySignatureRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListComputeMetricsBySignatureWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the details of job compute usage by signature.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the details of jobs by signature.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListComputeMetricsBySignatureRequest
        /// </param>
        /// 
        /// <returns>
        /// ListComputeMetricsBySignatureResponse
        /// </returns>
        public async Task<ListComputeMetricsBySignatureResponse> ListComputeMetricsBySignatureAsync(ListComputeMetricsBySignatureRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListComputeMetricsBySignatureWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists compute quota plans.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListComputeQuotaPlanResponse
        /// </returns>
        public ListComputeQuotaPlanResponse ListComputeQuotaPlanWithOptions(string nickname, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListComputeQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaPlan",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListComputeQuotaPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists compute quota plans.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListComputeQuotaPlanResponse
        /// </returns>
        public async Task<ListComputeQuotaPlanResponse> ListComputeQuotaPlanWithOptionsAsync(string nickname, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListComputeQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaPlan",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListComputeQuotaPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists compute quota plans.</para>
        /// </summary>
        /// 
        /// <returns>
        /// ListComputeQuotaPlanResponse
        /// </returns>
        public ListComputeQuotaPlanResponse ListComputeQuotaPlan(string nickname)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListComputeQuotaPlanWithOptions(nickname, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists compute quota plans.</para>
        /// </summary>
        /// 
        /// <returns>
        /// ListComputeQuotaPlanResponse
        /// </returns>
        public async Task<ListComputeQuotaPlanResponse> ListComputeQuotaPlanAsync(string nickname)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListComputeQuotaPlanWithOptionsAsync(nickname, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on the agent session list for the current account. You can filter the results by status, agent type, keyword, and session ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListConversationsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListConversationsResponse
        /// </returns>
        public ListConversationsResponse ListConversationsWithOptions(ListConversationsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentType))
            {
                query["agentType"] = request.AgentType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConversationId))
            {
                query["conversationId"] = request.ConversationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListConversations",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/ai/conversations",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListConversationsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on the agent session list for the current account. You can filter the results by status, agent type, keyword, and session ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListConversationsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListConversationsResponse
        /// </returns>
        public async Task<ListConversationsResponse> ListConversationsWithOptionsAsync(ListConversationsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentType))
            {
                query["agentType"] = request.AgentType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConversationId))
            {
                query["conversationId"] = request.ConversationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Keyword))
            {
                query["keyword"] = request.Keyword;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxResults))
            {
                query["maxResults"] = request.MaxResults;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.NextToken))
            {
                query["nextToken"] = request.NextToken;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListConversations",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/ai/conversations",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListConversationsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on the agent session list for the current account. You can filter the results by status, agent type, keyword, and session ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListConversationsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListConversationsResponse
        /// </returns>
        public ListConversationsResponse ListConversations(ListConversationsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListConversationsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Performs a paging query on the agent session list for the current account. You can filter the results by status, agent type, keyword, and session ID.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListConversationsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListConversationsResponse
        /// </returns>
        public async Task<ListConversationsResponse> ListConversationsAsync(ListConversationsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListConversationsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains functions in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListFunctionsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListFunctionsResponse
        /// </returns>
        public ListFunctionsResponse ListFunctionsWithOptions(string projectName, ListFunctionsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Marker))
            {
                query["marker"] = request.Marker;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxItem))
            {
                query["maxItem"] = request.MaxItem;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prefix))
            {
                query["prefix"] = request.Prefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SchemaName))
            {
                query["schemaName"] = request.SchemaName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListFunctions",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/functions",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListFunctionsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains functions in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListFunctionsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListFunctionsResponse
        /// </returns>
        public async Task<ListFunctionsResponse> ListFunctionsWithOptionsAsync(string projectName, ListFunctionsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Marker))
            {
                query["marker"] = request.Marker;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxItem))
            {
                query["maxItem"] = request.MaxItem;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prefix))
            {
                query["prefix"] = request.Prefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SchemaName))
            {
                query["schemaName"] = request.SchemaName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListFunctions",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/functions",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListFunctionsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains functions in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListFunctionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListFunctionsResponse
        /// </returns>
        public ListFunctionsResponse ListFunctions(string projectName, ListFunctionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListFunctionsWithOptions(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Obtains functions in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListFunctionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListFunctionsResponse
        /// </returns>
        public async Task<ListFunctionsResponse> ListFunctionsAsync(string projectName, ListFunctionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListFunctionsWithOptionsAsync(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of instances that require cost analysis for a specific time period.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the projects that require cost analysis.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListInstancesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListInstancesResponse
        /// </returns>
        public ListInstancesResponse ListInstancesWithOptions(ListInstancesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                query["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                query["startDate"] = request.StartDate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListInstances",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/bills/instances",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListInstancesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of instances that require cost analysis for a specific time period.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the projects that require cost analysis.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListInstancesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListInstancesResponse
        /// </returns>
        public async Task<ListInstancesResponse> ListInstancesWithOptionsAsync(ListInstancesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                query["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                query["startDate"] = request.StartDate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListInstances",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/bills/instances",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListInstancesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of instances that require cost analysis for a specific time period.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the projects that require cost analysis.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListInstancesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListInstancesResponse
        /// </returns>
        public ListInstancesResponse ListInstances(ListInstancesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListInstancesWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of instances that require cost analysis for a specific time period.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Retrieves the projects that require cost analysis.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListInstancesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListInstancesResponse
        /// </returns>
        public async Task<ListInstancesResponse> ListInstancesAsync(ListInstancesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListInstancesWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of jobs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListJobInfosRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListJobInfosResponse
        /// </returns>
        public ListJobInfosResponse ListJobInfosWithOptions(ListJobInfosRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AscOrder))
            {
                query["ascOrder"] = request.AscOrder;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderColumn))
            {
                query["orderColumn"] = request.OrderColumn;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtNodeIdList))
            {
                body["extNodeIdList"] = request.ExtNodeIdList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtNodeNameList))
            {
                body["extNodeNameList"] = request.ExtNodeNameList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                body["from"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceIdList))
            {
                body["instanceIdList"] = request.InstanceIdList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobOwnerList))
            {
                body["jobOwnerList"] = request.JobOwnerList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PriorityList))
            {
                body["priorityList"] = request.PriorityList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectList))
            {
                body["projectList"] = request.ProjectList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaNickname))
            {
                body["quotaNickname"] = request.QuotaNickname;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SceneTagList))
            {
                body["sceneTagList"] = request.SceneTagList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignatureList))
            {
                body["signatureList"] = request.SignatureList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortByList))
            {
                body["sortByList"] = request.SortByList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortOrderList))
            {
                body["sortOrderList"] = request.SortOrderList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusList))
            {
                body["statusList"] = request.StatusList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskNameList))
            {
                body["taskNameList"] = request.TaskNameList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                body["to"] = request.To;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TypeList))
            {
                body["typeList"] = request.TypeList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListJobInfos",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/jobs",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListJobInfosResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of jobs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListJobInfosRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListJobInfosResponse
        /// </returns>
        public async Task<ListJobInfosResponse> ListJobInfosWithOptionsAsync(ListJobInfosRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AscOrder))
            {
                query["ascOrder"] = request.AscOrder;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderColumn))
            {
                query["orderColumn"] = request.OrderColumn;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtNodeIdList))
            {
                body["extNodeIdList"] = request.ExtNodeIdList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtNodeNameList))
            {
                body["extNodeNameList"] = request.ExtNodeNameList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                body["from"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceIdList))
            {
                body["instanceIdList"] = request.InstanceIdList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobOwnerList))
            {
                body["jobOwnerList"] = request.JobOwnerList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PriorityList))
            {
                body["priorityList"] = request.PriorityList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectList))
            {
                body["projectList"] = request.ProjectList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaNickname))
            {
                body["quotaNickname"] = request.QuotaNickname;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SceneTagList))
            {
                body["sceneTagList"] = request.SceneTagList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignatureList))
            {
                body["signatureList"] = request.SignatureList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortByList))
            {
                body["sortByList"] = request.SortByList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortOrderList))
            {
                body["sortOrderList"] = request.SortOrderList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusList))
            {
                body["statusList"] = request.StatusList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskNameList))
            {
                body["taskNameList"] = request.TaskNameList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                body["to"] = request.To;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TypeList))
            {
                body["typeList"] = request.TypeList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListJobInfos",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/jobs",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListJobInfosResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of jobs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListJobInfosRequest
        /// </param>
        /// 
        /// <returns>
        /// ListJobInfosResponse
        /// </returns>
        public ListJobInfosResponse ListJobInfos(ListJobInfosRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListJobInfosWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries a list of jobs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListJobInfosRequest
        /// </param>
        /// 
        /// <returns>
        /// ListJobInfosResponse
        /// </returns>
        public async Task<ListJobInfosResponse> ListJobInfosAsync(ListJobInfosRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListJobInfosWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the performance metrics of completed jobs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListJobMetricRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListJobMetricResponse
        /// </returns>
        public ListJobMetricResponse ListJobMetricWithOptions(ListJobMetricRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Group))
            {
                body["group"] = request.Group;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Metric))
            {
                body["metric"] = request.Metric;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                body["period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Project))
            {
                body["project"] = request.Project;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Quota))
            {
                body["quota"] = request.Quota;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                body["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListJobMetric",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/jobs/metric",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListJobMetricResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the performance metrics of completed jobs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListJobMetricRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListJobMetricResponse
        /// </returns>
        public async Task<ListJobMetricResponse> ListJobMetricWithOptionsAsync(ListJobMetricRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Group))
            {
                body["group"] = request.Group;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Metric))
            {
                body["metric"] = request.Metric;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Period))
            {
                body["period"] = request.Period;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Project))
            {
                body["project"] = request.Project;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Quota))
            {
                body["quota"] = request.Quota;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                body["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListJobMetric",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/jobs/metric",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListJobMetricResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the performance metrics of completed jobs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListJobMetricRequest
        /// </param>
        /// 
        /// <returns>
        /// ListJobMetricResponse
        /// </returns>
        public ListJobMetricResponse ListJobMetric(ListJobMetricRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListJobMetricWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the performance metrics of completed jobs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListJobMetricRequest
        /// </param>
        /// 
        /// <returns>
        /// ListJobMetricResponse
        /// </returns>
        public async Task<ListJobMetricResponse> ListJobMetricAsync(ListJobMetricRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListJobMetricWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves job snapshot data at a specific point in time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListJobSnapshotInfosRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListJobSnapshotInfosResponse
        /// </returns>
        public ListJobSnapshotInfosResponse ListJobSnapshotInfosWithOptions(ListJobSnapshotInfosRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AscOrder))
            {
                query["ascOrder"] = request.AscOrder;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderColumn))
            {
                query["orderColumn"] = request.OrderColumn;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtNodeIdList))
            {
                body["extNodeIdList"] = request.ExtNodeIdList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                body["from"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceIdList))
            {
                body["instanceIdList"] = request.InstanceIdList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobOwnerList))
            {
                body["jobOwnerList"] = request.JobOwnerList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PriorityList))
            {
                body["priorityList"] = request.PriorityList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectList))
            {
                body["projectList"] = request.ProjectList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaNickname))
            {
                body["quotaNickname"] = request.QuotaNickname;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignatureList))
            {
                body["signatureList"] = request.SignatureList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortByList))
            {
                body["sortByList"] = request.SortByList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortOrderList))
            {
                body["sortOrderList"] = request.SortOrderList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusList))
            {
                body["statusList"] = request.StatusList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                body["to"] = request.To;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TypeList))
            {
                body["typeList"] = request.TypeList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListJobSnapshotInfos",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/jobs/snapshot",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListJobSnapshotInfosResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves job snapshot data at a specific point in time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListJobSnapshotInfosRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListJobSnapshotInfosResponse
        /// </returns>
        public async Task<ListJobSnapshotInfosResponse> ListJobSnapshotInfosWithOptionsAsync(ListJobSnapshotInfosRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AscOrder))
            {
                query["ascOrder"] = request.AscOrder;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderColumn))
            {
                query["orderColumn"] = request.OrderColumn;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ExtNodeIdList))
            {
                body["extNodeIdList"] = request.ExtNodeIdList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.From))
            {
                body["from"] = request.From;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.InstanceIdList))
            {
                body["instanceIdList"] = request.InstanceIdList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobOwnerList))
            {
                body["jobOwnerList"] = request.JobOwnerList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PriorityList))
            {
                body["priorityList"] = request.PriorityList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectList))
            {
                body["projectList"] = request.ProjectList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaNickname))
            {
                body["quotaNickname"] = request.QuotaNickname;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SignatureList))
            {
                body["signatureList"] = request.SignatureList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortByList))
            {
                body["sortByList"] = request.SortByList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortOrderList))
            {
                body["sortOrderList"] = request.SortOrderList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusList))
            {
                body["statusList"] = request.StatusList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.To))
            {
                body["to"] = request.To;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TypeList))
            {
                body["typeList"] = request.TypeList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListJobSnapshotInfos",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/jobs/snapshot",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListJobSnapshotInfosResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves job snapshot data at a specific point in time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListJobSnapshotInfosRequest
        /// </param>
        /// 
        /// <returns>
        /// ListJobSnapshotInfosResponse
        /// </returns>
        public ListJobSnapshotInfosResponse ListJobSnapshotInfos(ListJobSnapshotInfosRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListJobSnapshotInfosWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves job snapshot data at a specific point in time.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListJobSnapshotInfosRequest
        /// </param>
        /// 
        /// <returns>
        /// ListJobSnapshotInfosResponse
        /// </returns>
        public async Task<ListJobSnapshotInfosResponse> ListJobSnapshotInfosAsync(ListJobSnapshotInfosRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListJobSnapshotInfosWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the configuration items for a specified data source type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this API operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMmsDataSourceConfigItemsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsDataSourceConfigItemsResponse
        /// </returns>
        public ListMmsDataSourceConfigItemsResponse ListMmsDataSourceConfigItemsWithOptions(ListMmsDataSourceConfigItemsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceType))
            {
                query["sourceType"] = request.SourceType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsDataSourceConfigItems",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/configItems",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsDataSourceConfigItemsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the configuration items for a specified data source type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this API operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMmsDataSourceConfigItemsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsDataSourceConfigItemsResponse
        /// </returns>
        public async Task<ListMmsDataSourceConfigItemsResponse> ListMmsDataSourceConfigItemsWithOptionsAsync(ListMmsDataSourceConfigItemsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Lang))
            {
                query["lang"] = request.Lang;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceType))
            {
                query["sourceType"] = request.SourceType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsDataSourceConfigItems",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/configItems",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsDataSourceConfigItemsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the configuration items for a specified data source type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this API operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMmsDataSourceConfigItemsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsDataSourceConfigItemsResponse
        /// </returns>
        public ListMmsDataSourceConfigItemsResponse ListMmsDataSourceConfigItems(ListMmsDataSourceConfigItemsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListMmsDataSourceConfigItemsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the configuration items for a specified data source type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this API operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMmsDataSourceConfigItemsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsDataSourceConfigItemsResponse
        /// </returns>
        public async Task<ListMmsDataSourceConfigItemsResponse> ListMmsDataSourceConfigItemsAsync(ListMmsDataSourceConfigItemsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListMmsDataSourceConfigItemsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists MMA data sources.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsDataSourcesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsDataSourcesResponse
        /// </returns>
        public ListMmsDataSourcesResponse ListMmsDataSourcesWithOptions(ListMmsDataSourcesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsDataSources",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsDataSourcesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists MMA data sources.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsDataSourcesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsDataSourcesResponse
        /// </returns>
        public async Task<ListMmsDataSourcesResponse> ListMmsDataSourcesWithOptionsAsync(ListMmsDataSourcesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsDataSources",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsDataSourcesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists MMA data sources.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsDataSourcesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsDataSourcesResponse
        /// </returns>
        public ListMmsDataSourcesResponse ListMmsDataSources(ListMmsDataSourcesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListMmsDataSourcesWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists MMA data sources.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsDataSourcesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsDataSourcesResponse
        /// </returns>
        public async Task<ListMmsDataSourcesResponse> ListMmsDataSourcesAsync(ListMmsDataSourcesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListMmsDataSourcesWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the databases in an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListMmsDbsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsDbsResponse
        /// </returns>
        public ListMmsDbsResponse ListMmsDbsWithOptions(string sourceId, ListMmsDbsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListMmsDbsShrinkRequest request = new ListMmsDbsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Sorter))
            {
                request.SorterShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Sorter, "sorter", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SorterShrink))
            {
                query["sorter"] = request.SorterShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsDbs",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/dbs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsDbsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the databases in an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListMmsDbsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsDbsResponse
        /// </returns>
        public async Task<ListMmsDbsResponse> ListMmsDbsWithOptionsAsync(string sourceId, ListMmsDbsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListMmsDbsShrinkRequest request = new ListMmsDbsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Sorter))
            {
                request.SorterShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Sorter, "sorter", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SorterShrink))
            {
                query["sorter"] = request.SorterShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsDbs",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/dbs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsDbsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the databases in an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsDbsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsDbsResponse
        /// </returns>
        public ListMmsDbsResponse ListMmsDbs(string sourceId, ListMmsDbsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListMmsDbsWithOptions(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the databases in an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsDbsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsDbsResponse
        /// </returns>
        public async Task<ListMmsDbsResponse> ListMmsDbsAsync(string sourceId, ListMmsDbsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListMmsDbsWithOptionsAsync(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of migration jobs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsJobsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsJobsResponse
        /// </returns>
        public ListMmsJobsResponse ListMmsJobsWithOptions(string sourceId, ListMmsJobsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstDbName))
            {
                query["dstDbName"] = request.DstDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstTableName))
            {
                query["dstTableName"] = request.DstTableName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcDbName))
            {
                query["srcDbName"] = request.SrcDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcTableName))
            {
                query["srcTableName"] = request.SrcTableName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Stopped))
            {
                query["stopped"] = request.Stopped;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TimerId))
            {
                query["timerId"] = request.TimerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Sorter))
            {
                query["sorter"] = request.Sorter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsJobs",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/jobs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsJobsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of migration jobs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsJobsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsJobsResponse
        /// </returns>
        public async Task<ListMmsJobsResponse> ListMmsJobsWithOptionsAsync(string sourceId, ListMmsJobsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstDbName))
            {
                query["dstDbName"] = request.DstDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstTableName))
            {
                query["dstTableName"] = request.DstTableName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcDbName))
            {
                query["srcDbName"] = request.SrcDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcTableName))
            {
                query["srcTableName"] = request.SrcTableName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Stopped))
            {
                query["stopped"] = request.Stopped;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TimerId))
            {
                query["timerId"] = request.TimerId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Sorter))
            {
                query["sorter"] = request.Sorter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsJobs",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/jobs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsJobsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of migration jobs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsJobsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsJobsResponse
        /// </returns>
        public ListMmsJobsResponse ListMmsJobs(string sourceId, ListMmsJobsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListMmsJobsWithOptions(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the list of migration jobs.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsJobsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsJobsResponse
        /// </returns>
        public async Task<ListMmsJobsResponse> ListMmsJobsAsync(string sourceId, ListMmsJobsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListMmsJobsWithOptionsAsync(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the partitions in an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListMmsPartitionsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsPartitionsResponse
        /// </returns>
        public ListMmsPartitionsResponse ListMmsPartitionsWithOptions(string sourceId, ListMmsPartitionsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListMmsPartitionsShrinkRequest request = new ListMmsPartitionsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Status))
            {
                request.StatusShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Status, "status", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbId))
            {
                query["dbId"] = request.DbId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbName))
            {
                query["dbName"] = request.DbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LastDdlTimeEnd))
            {
                query["lastDdlTimeEnd"] = request.LastDdlTimeEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LastDdlTimeStart))
            {
                query["lastDdlTimeStart"] = request.LastDdlTimeStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusShrink))
            {
                query["status"] = request.StatusShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableId))
            {
                query["tableId"] = request.TableId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableName))
            {
                query["tableName"] = request.TableName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Updated))
            {
                query["updated"] = request.Updated;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Value))
            {
                query["value"] = request.Value;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Sorter))
            {
                query["sorter"] = request.Sorter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsPartitions",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/partitions",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsPartitionsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the partitions in an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListMmsPartitionsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsPartitionsResponse
        /// </returns>
        public async Task<ListMmsPartitionsResponse> ListMmsPartitionsWithOptionsAsync(string sourceId, ListMmsPartitionsRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListMmsPartitionsShrinkRequest request = new ListMmsPartitionsShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Status))
            {
                request.StatusShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Status, "status", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbId))
            {
                query["dbId"] = request.DbId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbName))
            {
                query["dbName"] = request.DbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LastDdlTimeEnd))
            {
                query["lastDdlTimeEnd"] = request.LastDdlTimeEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LastDdlTimeStart))
            {
                query["lastDdlTimeStart"] = request.LastDdlTimeStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusShrink))
            {
                query["status"] = request.StatusShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableId))
            {
                query["tableId"] = request.TableId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableName))
            {
                query["tableName"] = request.TableName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Updated))
            {
                query["updated"] = request.Updated;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Value))
            {
                query["value"] = request.Value;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Sorter))
            {
                query["sorter"] = request.Sorter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsPartitions",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/partitions",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsPartitionsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the partitions in an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsPartitionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsPartitionsResponse
        /// </returns>
        public ListMmsPartitionsResponse ListMmsPartitions(string sourceId, ListMmsPartitionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListMmsPartitionsWithOptions(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the partitions in an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsPartitionsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsPartitionsResponse
        /// </returns>
        public async Task<ListMmsPartitionsResponse> ListMmsPartitionsAsync(string sourceId, ListMmsPartitionsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListMmsPartitionsWithOptionsAsync(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the tables in a MaxCompute Migration Assist (MMA) data source.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListMmsTablesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTablesResponse
        /// </returns>
        public ListMmsTablesResponse ListMmsTablesWithOptions(string sourceId, ListMmsTablesRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListMmsTablesShrinkRequest request = new ListMmsTablesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Status))
            {
                request.StatusShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Status, "status", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbId))
            {
                query["dbId"] = request.DbId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbName))
            {
                query["dbName"] = request.DbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstName))
            {
                query["dstName"] = request.DstName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstProjectName))
            {
                query["dstProjectName"] = request.DstProjectName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstSchemaName))
            {
                query["dstSchemaName"] = request.DstSchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.HasPartitions))
            {
                query["hasPartitions"] = request.HasPartitions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LastDdlTimeEnd))
            {
                query["lastDdlTimeEnd"] = request.LastDdlTimeEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LastDdlTimeStart))
            {
                query["lastDdlTimeStart"] = request.LastDdlTimeStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OnlyName))
            {
                query["onlyName"] = request.OnlyName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusShrink))
            {
                query["status"] = request.StatusShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["type"] = request.Type;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Sorter))
            {
                query["sorter"] = request.Sorter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsTables",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tables",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsTablesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the tables in a MaxCompute Migration Assist (MMA) data source.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListMmsTablesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTablesResponse
        /// </returns>
        public async Task<ListMmsTablesResponse> ListMmsTablesWithOptionsAsync(string sourceId, ListMmsTablesRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListMmsTablesShrinkRequest request = new ListMmsTablesShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Status))
            {
                request.StatusShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Status, "status", "json");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbId))
            {
                query["dbId"] = request.DbId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbName))
            {
                query["dbName"] = request.DbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstName))
            {
                query["dstName"] = request.DstName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstProjectName))
            {
                query["dstProjectName"] = request.DstProjectName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstSchemaName))
            {
                query["dstSchemaName"] = request.DstSchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.HasPartitions))
            {
                query["hasPartitions"] = request.HasPartitions;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LastDdlTimeEnd))
            {
                query["lastDdlTimeEnd"] = request.LastDdlTimeEnd;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.LastDdlTimeStart))
            {
                query["lastDdlTimeStart"] = request.LastDdlTimeStart;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OnlyName))
            {
                query["onlyName"] = request.OnlyName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatusShrink))
            {
                query["status"] = request.StatusShrink;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["type"] = request.Type;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Sorter))
            {
                query["sorter"] = request.Sorter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsTables",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tables",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsTablesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the tables in a MaxCompute Migration Assist (MMA) data source.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsTablesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTablesResponse
        /// </returns>
        public ListMmsTablesResponse ListMmsTables(string sourceId, ListMmsTablesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListMmsTablesWithOptions(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the tables in a MaxCompute Migration Assist (MMA) data source.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsTablesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTablesResponse
        /// </returns>
        public async Task<ListMmsTablesResponse> ListMmsTablesAsync(string sourceId, ListMmsTablesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListMmsTablesWithOptionsAsync(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the execution logs for a single migration task.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTaskLogsResponse
        /// </returns>
        public ListMmsTaskLogsResponse ListMmsTaskLogsWithOptions(string sourceId, string taskId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsTaskLogs",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId) + "/logs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsTaskLogsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the execution logs for a single migration task.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTaskLogsResponse
        /// </returns>
        public async Task<ListMmsTaskLogsResponse> ListMmsTaskLogsWithOptionsAsync(string sourceId, string taskId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsTaskLogs",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId) + "/logs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsTaskLogsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the execution logs for a single migration task.</para>
        /// </summary>
        /// 
        /// <returns>
        /// ListMmsTaskLogsResponse
        /// </returns>
        public ListMmsTaskLogsResponse ListMmsTaskLogs(string sourceId, string taskId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListMmsTaskLogsWithOptions(sourceId, taskId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Lists the execution logs for a single migration task.</para>
        /// </summary>
        /// 
        /// <returns>
        /// ListMmsTaskLogsResponse
        /// </returns>
        public async Task<ListMmsTaskLogsResponse> ListMmsTaskLogsAsync(string sourceId, string taskId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListMmsTaskLogsWithOptionsAsync(sourceId, taskId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of migration tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsTasksRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTasksResponse
        /// </returns>
        public ListMmsTasksResponse ListMmsTasksWithOptions(string sourceId, ListMmsTasksRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstDbName))
            {
                query["dstDbName"] = request.DstDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstTableName))
            {
                query["dstTableName"] = request.DstTableName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["jobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobName))
            {
                query["jobName"] = request.JobName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Partition))
            {
                query["partition"] = request.Partition;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcDbName))
            {
                query["srcDbName"] = request.SrcDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcTableName))
            {
                query["srcTableName"] = request.SrcTableName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Sorter))
            {
                query["sorter"] = request.Sorter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsTasks",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tasks",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsTasksResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of migration tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsTasksRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTasksResponse
        /// </returns>
        public async Task<ListMmsTasksResponse> ListMmsTasksWithOptionsAsync(string sourceId, ListMmsTasksRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstDbName))
            {
                query["dstDbName"] = request.DstDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstTableName))
            {
                query["dstTableName"] = request.DstTableName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobId))
            {
                query["jobId"] = request.JobId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.JobName))
            {
                query["jobName"] = request.JobName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Partition))
            {
                query["partition"] = request.Partition;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcDbName))
            {
                query["srcDbName"] = request.SrcDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcTableName))
            {
                query["srcTableName"] = request.SrcTableName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                query["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Sorter))
            {
                query["sorter"] = request.Sorter;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsTasks",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tasks",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsTasksResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of migration tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTasksResponse
        /// </returns>
        public ListMmsTasksResponse ListMmsTasks(string sourceId, ListMmsTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListMmsTasksWithOptions(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of migration tasks.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListMmsTasksRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTasksResponse
        /// </returns>
        public async Task<ListMmsTasksResponse> ListMmsTasksAsync(string sourceId, ListMmsTasksRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListMmsTasksWithOptionsAsync(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>ListMmsTimerLogs</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, ensure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for data transfer.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMmsTimerLogsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTimerLogsResponse
        /// </returns>
        public ListMmsTimerLogsResponse ListMmsTimerLogsWithOptions(string sourceId, string timerId, ListMmsTimerLogsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsTimerLogs",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/timers/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(timerId) + "/logs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsTimerLogsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>ListMmsTimerLogs</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, ensure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for data transfer.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMmsTimerLogsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTimerLogsResponse
        /// </returns>
        public async Task<ListMmsTimerLogsResponse> ListMmsTimerLogsWithOptionsAsync(string sourceId, string timerId, ListMmsTimerLogsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsTimerLogs",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/timers/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(timerId) + "/logs",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsTimerLogsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>ListMmsTimerLogs</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, ensure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for data transfer.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMmsTimerLogsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTimerLogsResponse
        /// </returns>
        public ListMmsTimerLogsResponse ListMmsTimerLogs(string sourceId, string timerId, ListMmsTimerLogsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListMmsTimerLogsWithOptions(sourceId, timerId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>ListMmsTimerLogs</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, ensure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for data transfer.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMmsTimerLogsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTimerLogsResponse
        /// </returns>
        public async Task<ListMmsTimerLogsResponse> ListMmsTimerLogsAsync(string sourceId, string timerId, ListMmsTimerLogsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListMmsTimerLogsWithOptionsAsync(sourceId, timerId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>ListMmsTimers</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for the data transmission service.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMmsTimersRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTimersResponse
        /// </returns>
        public ListMmsTimersResponse ListMmsTimersWithOptions(string sourceId, ListMmsTimersRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcDbName))
            {
                query["srcDbName"] = request.SrcDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcTableName))
            {
                query["srcTableName"] = request.SrcTableName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Stopped))
            {
                query["stopped"] = request.Stopped;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsTimers",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/timers",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsTimersResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>ListMmsTimers</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for the data transmission service.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMmsTimersRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTimersResponse
        /// </returns>
        public async Task<ListMmsTimersResponse> ListMmsTimersWithOptionsAsync(string sourceId, ListMmsTimersRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNum))
            {
                query["pageNum"] = request.PageNum;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcDbName))
            {
                query["srcDbName"] = request.SrcDbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SrcTableName))
            {
                query["srcTableName"] = request.SrcTableName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Stopped))
            {
                query["stopped"] = request.Stopped;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListMmsTimers",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/timers",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListMmsTimersResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>ListMmsTimers</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for the data transmission service.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMmsTimersRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTimersResponse
        /// </returns>
        public ListMmsTimersResponse ListMmsTimers(string sourceId, ListMmsTimersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListMmsTimersWithOptions(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>ListMmsTimers</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for the data transmission service.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// ListMmsTimersRequest
        /// </param>
        /// 
        /// <returns>
        /// ListMmsTimersResponse
        /// </returns>
        public async Task<ListMmsTimersResponse> ListMmsTimersAsync(string sourceId, ListMmsTimersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListMmsTimersWithOptionsAsync(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of packages in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListPackagesResponse
        /// </returns>
        public ListPackagesResponse ListPackagesWithOptions(string projectName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListPackages",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/packages",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListPackagesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of packages in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListPackagesResponse
        /// </returns>
        public async Task<ListPackagesResponse> ListPackagesWithOptionsAsync(string projectName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListPackages",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/packages",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListPackagesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of packages in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <returns>
        /// ListPackagesResponse
        /// </returns>
        public ListPackagesResponse ListPackages(string projectName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListPackagesWithOptions(projectName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of packages in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <returns>
        /// ListPackagesResponse
        /// </returns>
        public async Task<ListPackagesResponse> ListPackagesAsync(string projectName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListPackagesWithOptionsAsync(projectName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of users in a project.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListProjectUsersResponse
        /// </returns>
        public ListProjectUsersResponse ListProjectUsersWithOptions(string projectName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListProjectUsers",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/users",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListProjectUsersResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of users in a project.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListProjectUsersResponse
        /// </returns>
        public async Task<ListProjectUsersResponse> ListProjectUsersWithOptionsAsync(string projectName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListProjectUsers",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/users",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListProjectUsersResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of users in a project.</para>
        /// </summary>
        /// 
        /// <returns>
        /// ListProjectUsersResponse
        /// </returns>
        public ListProjectUsersResponse ListProjectUsers(string projectName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListProjectUsersWithOptions(projectName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of users in a project.</para>
        /// </summary>
        /// 
        /// <returns>
        /// ListProjectUsersResponse
        /// </returns>
        public async Task<ListProjectUsersResponse> ListProjectUsersAsync(string projectName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListProjectUsersWithOptionsAsync(projectName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of MaxCompute projects.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListProjectsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListProjectsResponse
        /// </returns>
        public ListProjectsResponse ListProjectsWithOptions(ListProjectsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ListSystemCatalog))
            {
                query["listSystemCatalog"] = request.ListSystemCatalog;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Marker))
            {
                query["marker"] = request.Marker;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxItem))
            {
                query["maxItem"] = request.MaxItem;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prefix))
            {
                query["prefix"] = request.Prefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaName))
            {
                query["quotaName"] = request.QuotaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaNickName))
            {
                query["quotaNickName"] = request.QuotaNickName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SaleTags))
            {
                query["saleTags"] = request.SaleTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortBy))
            {
                query["sortBy"] = request.SortBy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortOrder))
            {
                query["sortOrder"] = request.SortOrder;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListProjects",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListProjectsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of MaxCompute projects.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListProjectsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListProjectsResponse
        /// </returns>
        public async Task<ListProjectsResponse> ListProjectsWithOptionsAsync(ListProjectsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ListSystemCatalog))
            {
                query["listSystemCatalog"] = request.ListSystemCatalog;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Marker))
            {
                query["marker"] = request.Marker;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxItem))
            {
                query["maxItem"] = request.MaxItem;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prefix))
            {
                query["prefix"] = request.Prefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaName))
            {
                query["quotaName"] = request.QuotaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaNickName))
            {
                query["quotaNickName"] = request.QuotaNickName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SaleTags))
            {
                query["saleTags"] = request.SaleTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortBy))
            {
                query["sortBy"] = request.SortBy;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SortOrder))
            {
                query["sortOrder"] = request.SortOrder;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListProjects",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListProjectsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of MaxCompute projects.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListProjectsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListProjectsResponse
        /// </returns>
        public ListProjectsResponse ListProjects(ListProjectsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListProjectsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of MaxCompute projects.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListProjectsRequest
        /// </param>
        /// 
        /// <returns>
        /// ListProjectsResponse
        /// </returns>
        public async Task<ListProjectsResponse> ListProjectsAsync(ListProjectsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListProjectsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of quotas.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListQuotasRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListQuotasResponse
        /// </returns>
        public ListQuotasResponse ListQuotasWithOptions(ListQuotasRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BillingType))
            {
                query["billingType"] = request.BillingType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Marker))
            {
                query["marker"] = request.Marker;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxItem))
            {
                query["maxItem"] = request.MaxItem;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductId))
            {
                query["productId"] = request.ProductId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SaleTags))
            {
                query["saleTags"] = request.SaleTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListQuotas",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListQuotasResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of quotas.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListQuotasRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListQuotasResponse
        /// </returns>
        public async Task<ListQuotasResponse> ListQuotasWithOptionsAsync(ListQuotasRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.BillingType))
            {
                query["billingType"] = request.BillingType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Marker))
            {
                query["marker"] = request.Marker;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxItem))
            {
                query["maxItem"] = request.MaxItem;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProductId))
            {
                query["productId"] = request.ProductId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SaleTags))
            {
                query["saleTags"] = request.SaleTags;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListQuotas",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListQuotasResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of quotas.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListQuotasRequest
        /// </param>
        /// 
        /// <returns>
        /// ListQuotasResponse
        /// </returns>
        public ListQuotasResponse ListQuotas(ListQuotasRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListQuotasWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of quotas.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListQuotasRequest
        /// </param>
        /// 
        /// <returns>
        /// ListQuotasResponse
        /// </returns>
        public async Task<ListQuotasResponse> ListQuotasAsync(ListQuotasRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListQuotasWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries existing plans under a specified quota and returns the plan names, creation time, and quota configurations. You can use the returned plan names to update plans or configure scheduling.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListQuotasPlansRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListQuotasPlansResponse
        /// </returns>
        public ListQuotasPlansResponse ListQuotasPlansWithOptions(string nickname, ListQuotasPlansRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListQuotasPlans",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/plans",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListQuotasPlansResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries existing plans under a specified quota and returns the plan names, creation time, and quota configurations. You can use the returned plan names to update plans or configure scheduling.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListQuotasPlansRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListQuotasPlansResponse
        /// </returns>
        public async Task<ListQuotasPlansResponse> ListQuotasPlansWithOptionsAsync(string nickname, ListQuotasPlansRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListQuotasPlans",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/plans",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListQuotasPlansResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries existing plans under a specified quota and returns the plan names, creation time, and quota configurations. You can use the returned plan names to update plans or configure scheduling.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListQuotasPlansRequest
        /// </param>
        /// 
        /// <returns>
        /// ListQuotasPlansResponse
        /// </returns>
        public ListQuotasPlansResponse ListQuotasPlans(string nickname, ListQuotasPlansRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListQuotasPlansWithOptions(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries existing plans under a specified quota and returns the plan names, creation time, and quota configurations. You can use the returned plan names to update plans or configure scheduling.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListQuotasPlansRequest
        /// </param>
        /// 
        /// <returns>
        /// ListQuotasPlansResponse
        /// </returns>
        public async Task<ListQuotasPlansResponse> ListQuotasPlansAsync(string nickname, ListQuotasPlansRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListQuotasPlansWithOptionsAsync(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of resources in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListResourcesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListResourcesResponse
        /// </returns>
        public ListResourcesResponse ListResourcesWithOptions(string projectName, ListResourcesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Marker))
            {
                query["marker"] = request.Marker;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxItem))
            {
                query["maxItem"] = request.MaxItem;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SchemaName))
            {
                query["schemaName"] = request.SchemaName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListResources",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/resources",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListResourcesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of resources in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListResourcesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListResourcesResponse
        /// </returns>
        public async Task<ListResourcesResponse> ListResourcesWithOptionsAsync(string projectName, ListResourcesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Marker))
            {
                query["marker"] = request.Marker;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxItem))
            {
                query["maxItem"] = request.MaxItem;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                query["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SchemaName))
            {
                query["schemaName"] = request.SchemaName;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListResources",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/resources",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListResourcesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of resources in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListResourcesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListResourcesResponse
        /// </returns>
        public ListResourcesResponse ListResources(string projectName, ListResourcesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListResourcesWithOptions(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of resources in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListResourcesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListResourcesResponse
        /// </returns>
        public async Task<ListResourcesResponse> ListResourcesAsync(string projectName, ListResourcesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListResourcesWithOptionsAsync(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of project-level roles in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListRolesResponse
        /// </returns>
        public ListRolesResponse ListRolesWithOptions(string projectName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListRoles",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListRolesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of project-level roles in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListRolesResponse
        /// </returns>
        public async Task<ListRolesResponse> ListRolesWithOptionsAsync(string projectName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListRoles",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListRolesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of project-level roles in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <returns>
        /// ListRolesResponse
        /// </returns>
        public ListRolesResponse ListRoles(string projectName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListRolesWithOptions(projectName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of project-level roles in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <returns>
        /// ListRolesResponse
        /// </returns>
        public async Task<ListRolesResponse> ListRolesAsync(string projectName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListRolesWithOptionsAsync(projectName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the storage details of each partition in a partitioned table within a specified MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListStoragePartitionsInfoRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListStoragePartitionsInfoResponse
        /// </returns>
        public ListStoragePartitionsInfoResponse ListStoragePartitionsInfoWithOptions(string project, string table, ListStoragePartitionsInfoRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListStoragePartitionsInfoShrinkRequest request = new ListStoragePartitionsInfoShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Types))
            {
                request.TypesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Types, "types", "simple");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AscOrder))
            {
                query["ascOrder"] = request.AscOrder;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Date))
            {
                query["date"] = request.Date;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderColumn))
            {
                query["orderColumn"] = request.OrderColumn;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PartitionPrefix))
            {
                query["partitionPrefix"] = request.PartitionPrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Schema))
            {
                query["schema"] = request.Schema;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TypesShrink))
            {
                query["types"] = request.TypesShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListStoragePartitionsInfo",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/analysis/storage/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(project) + "/tables/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(table) + "/partitionsInfo",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListStoragePartitionsInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the storage details of each partition in a partitioned table within a specified MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListStoragePartitionsInfoRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListStoragePartitionsInfoResponse
        /// </returns>
        public async Task<ListStoragePartitionsInfoResponse> ListStoragePartitionsInfoWithOptionsAsync(string project, string table, ListStoragePartitionsInfoRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListStoragePartitionsInfoShrinkRequest request = new ListStoragePartitionsInfoShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Types))
            {
                request.TypesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Types, "types", "simple");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AscOrder))
            {
                query["ascOrder"] = request.AscOrder;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Date))
            {
                query["date"] = request.Date;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderColumn))
            {
                query["orderColumn"] = request.OrderColumn;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PartitionPrefix))
            {
                query["partitionPrefix"] = request.PartitionPrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Schema))
            {
                query["schema"] = request.Schema;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TypesShrink))
            {
                query["types"] = request.TypesShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListStoragePartitionsInfo",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/analysis/storage/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(project) + "/tables/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(table) + "/partitionsInfo",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListStoragePartitionsInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the storage details of each partition in a partitioned table within a specified MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListStoragePartitionsInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// ListStoragePartitionsInfoResponse
        /// </returns>
        public ListStoragePartitionsInfoResponse ListStoragePartitionsInfo(string project, string table, ListStoragePartitionsInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListStoragePartitionsInfoWithOptions(project, table, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the storage details of each partition in a partitioned table within a specified MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListStoragePartitionsInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// ListStoragePartitionsInfoResponse
        /// </returns>
        public async Task<ListStoragePartitionsInfoResponse> ListStoragePartitionsInfoAsync(string project, string table, ListStoragePartitionsInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListStoragePartitionsInfoWithOptionsAsync(project, table, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the storage details of a project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListStorageProjectsInfoRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListStorageProjectsInfoResponse
        /// </returns>
        public ListStorageProjectsInfoResponse ListStorageProjectsInfoWithOptions(ListStorageProjectsInfoRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AscOrder))
            {
                query["ascOrder"] = request.AscOrder;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Date))
            {
                query["date"] = request.Date;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderColumn))
            {
                query["orderColumn"] = request.OrderColumn;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectPrefix))
            {
                query["projectPrefix"] = request.ProjectPrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecentDays))
            {
                query["recentDays"] = request.RecentDays;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListStorageProjectsInfo",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/analysis/storage/projectsInfo",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListStorageProjectsInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the storage details of a project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListStorageProjectsInfoRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListStorageProjectsInfoResponse
        /// </returns>
        public async Task<ListStorageProjectsInfoResponse> ListStorageProjectsInfoWithOptionsAsync(ListStorageProjectsInfoRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AscOrder))
            {
                query["ascOrder"] = request.AscOrder;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Date))
            {
                query["date"] = request.Date;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderColumn))
            {
                query["orderColumn"] = request.OrderColumn;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectPrefix))
            {
                query["projectPrefix"] = request.ProjectPrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecentDays))
            {
                query["recentDays"] = request.RecentDays;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListStorageProjectsInfo",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/analysis/storage/projectsInfo",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListStorageProjectsInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the storage details of a project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListStorageProjectsInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// ListStorageProjectsInfoResponse
        /// </returns>
        public ListStorageProjectsInfoResponse ListStorageProjectsInfo(ListStorageProjectsInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListStorageProjectsInfoWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the storage details of a project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListStorageProjectsInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// ListStorageProjectsInfoResponse
        /// </returns>
        public async Task<ListStorageProjectsInfoResponse> ListStorageProjectsInfoAsync(ListStorageProjectsInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListStorageProjectsInfoWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the table storage details within a MaxCompute project and schema for a specified statistical date. Supports filtering by table name and storage type, and returns paginated results. The response includes storage usage, file count, access volume, and the storage change rate compared to historical snapshots.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListStorageTablesInfoRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListStorageTablesInfoResponse
        /// </returns>
        public ListStorageTablesInfoResponse ListStorageTablesInfoWithOptions(string project, ListStorageTablesInfoRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListStorageTablesInfoShrinkRequest request = new ListStorageTablesInfoShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Types))
            {
                request.TypesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Types, "types", "simple");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AscOrder))
            {
                query["ascOrder"] = request.AscOrder;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Date))
            {
                query["date"] = request.Date;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderColumn))
            {
                query["orderColumn"] = request.OrderColumn;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecentDays))
            {
                query["recentDays"] = request.RecentDays;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Schema))
            {
                query["schema"] = request.Schema;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TablePrefix))
            {
                query["tablePrefix"] = request.TablePrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TypesShrink))
            {
                query["types"] = request.TypesShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListStorageTablesInfo",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/analysis/storage/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(project) + "/tablesInfo",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListStorageTablesInfoResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the table storage details within a MaxCompute project and schema for a specified statistical date. Supports filtering by table name and storage type, and returns paginated results. The response includes storage usage, file count, access volume, and the storage change rate compared to historical snapshots.</para>
        /// </summary>
        /// 
        /// <param name="tmpReq">
        /// ListStorageTablesInfoRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListStorageTablesInfoResponse
        /// </returns>
        public async Task<ListStorageTablesInfoResponse> ListStorageTablesInfoWithOptionsAsync(string project, ListStorageTablesInfoRequest tmpReq, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(tmpReq);
            ListStorageTablesInfoShrinkRequest request = new ListStorageTablesInfoShrinkRequest();
            AlibabaCloud.OpenApiUtil.Client.Convert(tmpReq, request);
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(tmpReq.Types))
            {
                request.TypesShrink = AlibabaCloud.OpenApiUtil.Client.ArrayToStringWithSpecifiedStyle(tmpReq.Types, "types", "simple");
            }
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AscOrder))
            {
                query["ascOrder"] = request.AscOrder;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Date))
            {
                query["date"] = request.Date;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderColumn))
            {
                query["orderColumn"] = request.OrderColumn;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RecentDays))
            {
                query["recentDays"] = request.RecentDays;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Schema))
            {
                query["schema"] = request.Schema;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TablePrefix))
            {
                query["tablePrefix"] = request.TablePrefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TypesShrink))
            {
                query["types"] = request.TypesShrink;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListStorageTablesInfo",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/analysis/storage/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(project) + "/tablesInfo",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListStorageTablesInfoResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the table storage details within a MaxCompute project and schema for a specified statistical date. Supports filtering by table name and storage type, and returns paginated results. The response includes storage usage, file count, access volume, and the storage change rate compared to historical snapshots.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListStorageTablesInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// ListStorageTablesInfoResponse
        /// </returns>
        public ListStorageTablesInfoResponse ListStorageTablesInfo(string project, ListStorageTablesInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListStorageTablesInfoWithOptions(project, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the table storage details within a MaxCompute project and schema for a specified statistical date. Supports filtering by table name and storage type, and returns paginated results. The response includes storage usage, file count, access volume, and the storage change rate compared to historical snapshots.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListStorageTablesInfoRequest
        /// </param>
        /// 
        /// <returns>
        /// ListStorageTablesInfoResponse
        /// </returns>
        public async Task<ListStorageTablesInfoResponse> ListStorageTablesInfoAsync(string project, ListStorageTablesInfoRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListStorageTablesInfoWithOptionsAsync(project, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of tables in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListTablesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTablesResponse
        /// </returns>
        public ListTablesResponse ListTablesWithOptions(string projectName, ListTablesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Marker))
            {
                query["marker"] = request.Marker;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxItem))
            {
                query["maxItem"] = request.MaxItem;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prefix))
            {
                query["prefix"] = request.Prefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SchemaName))
            {
                query["schemaName"] = request.SchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTables",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/tables",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTablesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of tables in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListTablesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListTablesResponse
        /// </returns>
        public async Task<ListTablesResponse> ListTablesWithOptionsAsync(string projectName, ListTablesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Marker))
            {
                query["marker"] = request.Marker;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxItem))
            {
                query["maxItem"] = request.MaxItem;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Prefix))
            {
                query["prefix"] = request.Prefix;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SchemaName))
            {
                query["schemaName"] = request.SchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Type))
            {
                query["type"] = request.Type;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListTables",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/tables",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListTablesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of tables in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListTablesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTablesResponse
        /// </returns>
        public ListTablesResponse ListTables(string projectName, ListTablesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListTablesWithOptions(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves a list of tables in a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListTablesRequest
        /// </param>
        /// 
        /// <returns>
        /// ListTablesResponse
        /// </returns>
        public async Task<ListTablesResponse> ListTablesAsync(string projectName, ListTablesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListTablesWithOptionsAsync(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves all users under a tenant.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUsersRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListUsersResponse
        /// </returns>
        public ListUsersResponse ListUsersWithOptions(ListUsersRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListUsers",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/users",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListUsersResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves all users under a tenant.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUsersRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListUsersResponse
        /// </returns>
        public async Task<ListUsersResponse> ListUsersWithOptionsAsync(ListUsersRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                query["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                query["pageSize"] = request.PageSize;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListUsers",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/users",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListUsersResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves all users under a tenant.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUsersRequest
        /// </param>
        /// 
        /// <returns>
        /// ListUsersResponse
        /// </returns>
        public ListUsersResponse ListUsers(ListUsersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListUsersWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves all users under a tenant.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// ListUsersRequest
        /// </param>
        /// 
        /// <returns>
        /// ListUsersResponse
        /// </returns>
        public async Task<ListUsersResponse> ListUsersAsync(ListUsersRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListUsersWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of users bound to a project-level role.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListUsersByRoleResponse
        /// </returns>
        public ListUsersByRoleResponse ListUsersByRoleWithOptions(string projectName, string roleName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListUsersByRole",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(roleName) + "/users",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListUsersByRoleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of users bound to a project-level role.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// ListUsersByRoleResponse
        /// </returns>
        public async Task<ListUsersByRoleResponse> ListUsersByRoleWithOptionsAsync(string projectName, string roleName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "ListUsersByRole",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(roleName) + "/users",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<ListUsersByRoleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of users bound to a project-level role.</para>
        /// </summary>
        /// 
        /// <returns>
        /// ListUsersByRoleResponse
        /// </returns>
        public ListUsersByRoleResponse ListUsersByRole(string projectName, string roleName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return ListUsersByRoleWithOptions(projectName, roleName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the list of users bound to a project-level role.</para>
        /// </summary>
        /// 
        /// <returns>
        /// ListUsersByRoleResponse
        /// </returns>
        public async Task<ListUsersByRoleResponse> ListUsersByRoleAsync(string projectName, string roleName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await ListUsersByRoleWithOptionsAsync(projectName, roleName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the data analytics graph. If the operation parameter is not specified, the full graph is returned based on the data source. If the operation parameter is specified, the corresponding incremental graph operation is executed, such as business domain query, node expansion, search, and data source directory.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryDataAnalysisGraphRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryDataAnalysisGraphResponse
        /// </returns>
        public QueryDataAnalysisGraphResponse QueryDataAnalysisGraphWithOptions(QueryDataAnalysisGraphRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasourceId))
            {
                body["datasourceId"] = request.DatasourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasourceName))
            {
                body["datasourceName"] = request.DatasourceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasourceType))
            {
                body["datasourceType"] = request.DatasourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Direction))
            {
                body["direction"] = request.Direction;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Domain))
            {
                body["domain"] = request.Domain;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DomainRootsOnly))
            {
                body["domainRootsOnly"] = request.DomainRootsOnly;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Hops))
            {
                body["hops"] = request.Hops;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Key))
            {
                body["key"] = request.Key;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Label))
            {
                body["label"] = request.Label;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Limit))
            {
                body["limit"] = request.Limit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MatchMode))
            {
                body["matchMode"] = request.MatchMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxEdges))
            {
                body["maxEdges"] = request.MaxEdges;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxNodes))
            {
                body["maxNodes"] = request.MaxNodes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxTaskRoots))
            {
                body["maxTaskRoots"] = request.MaxTaskRoots;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Operation))
            {
                body["operation"] = request.Operation;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Page))
            {
                body["page"] = request.Page;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Query))
            {
                body["query"] = request.Query;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RelationType))
            {
                body["relationType"] = request.RelationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                body["scope"] = request.Scope;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Size))
            {
                body["size"] = request.Size;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Skeleton))
            {
                body["skeleton"] = request.Skeleton;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceKey))
            {
                body["sourceKey"] = request.SourceKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetKey))
            {
                body["targetKey"] = request.TargetKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskRoots))
            {
                body["taskRoots"] = request.TaskRoots;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UsageFilter))
            {
                body["usageFilter"] = request.UsageFilter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.View))
            {
                body["view"] = request.View;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Zone))
            {
                body["zone"] = request.Zone;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneMode))
            {
                body["zoneMode"] = request.ZoneMode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryDataAnalysisGraph",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/ai/data-graphs/global-graph",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryDataAnalysisGraphResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the data analytics graph. If the operation parameter is not specified, the full graph is returned based on the data source. If the operation parameter is specified, the corresponding incremental graph operation is executed, such as business domain query, node expansion, search, and data source directory.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryDataAnalysisGraphRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryDataAnalysisGraphResponse
        /// </returns>
        public async Task<QueryDataAnalysisGraphResponse> QueryDataAnalysisGraphWithOptionsAsync(QueryDataAnalysisGraphRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasourceId))
            {
                body["datasourceId"] = request.DatasourceId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasourceName))
            {
                body["datasourceName"] = request.DatasourceName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DatasourceType))
            {
                body["datasourceType"] = request.DatasourceType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Direction))
            {
                body["direction"] = request.Direction;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Domain))
            {
                body["domain"] = request.Domain;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DomainRootsOnly))
            {
                body["domainRootsOnly"] = request.DomainRootsOnly;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Hops))
            {
                body["hops"] = request.Hops;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Key))
            {
                body["key"] = request.Key;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Label))
            {
                body["label"] = request.Label;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Limit))
            {
                body["limit"] = request.Limit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MatchMode))
            {
                body["matchMode"] = request.MatchMode;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxEdges))
            {
                body["maxEdges"] = request.MaxEdges;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxNodes))
            {
                body["maxNodes"] = request.MaxNodes;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.MaxTaskRoots))
            {
                body["maxTaskRoots"] = request.MaxTaskRoots;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Operation))
            {
                body["operation"] = request.Operation;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Page))
            {
                body["page"] = request.Page;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Query))
            {
                body["query"] = request.Query;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.RelationType))
            {
                body["relationType"] = request.RelationType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Scope))
            {
                body["scope"] = request.Scope;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Size))
            {
                body["size"] = request.Size;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Skeleton))
            {
                body["skeleton"] = request.Skeleton;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SourceKey))
            {
                body["sourceKey"] = request.SourceKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TargetKey))
            {
                body["targetKey"] = request.TargetKey;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TaskRoots))
            {
                body["taskRoots"] = request.TaskRoots;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UsageFilter))
            {
                body["usageFilter"] = request.UsageFilter;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.View))
            {
                body["view"] = request.View;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Zone))
            {
                body["zone"] = request.Zone;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ZoneMode))
            {
                body["zoneMode"] = request.ZoneMode;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryDataAnalysisGraph",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/ai/data-graphs/global-graph",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryDataAnalysisGraphResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the data analytics graph. If the operation parameter is not specified, the full graph is returned based on the data source. If the operation parameter is specified, the corresponding incremental graph operation is executed, such as business domain query, node expansion, search, and data source directory.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryDataAnalysisGraphRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryDataAnalysisGraphResponse
        /// </returns>
        public QueryDataAnalysisGraphResponse QueryDataAnalysisGraph(QueryDataAnalysisGraphRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return QueryDataAnalysisGraphWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the data analytics graph. If the operation parameter is not specified, the full graph is returned based on the data source. If the operation parameter is specified, the corresponding incremental graph operation is executed, such as business domain query, node expansion, search, and data source directory.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryDataAnalysisGraphRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryDataAnalysisGraphResponse
        /// </returns>
        public async Task<QueryDataAnalysisGraphResponse> QueryDataAnalysisGraphAsync(QueryDataAnalysisGraphRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await QueryDataAnalysisGraphWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information about a specified level-1 quota group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryQuotaRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryQuotaResponse
        /// </returns>
        public QueryQuotaResponse QueryQuotaWithOptions(string nickname, QueryQuotaRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AkProven))
            {
                query["AkProven"] = request.AkProven;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Mock))
            {
                query["mock"] = request.Mock;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryQuota",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/query",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryQuotaResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information about a specified level-1 quota group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryQuotaRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryQuotaResponse
        /// </returns>
        public async Task<QueryQuotaResponse> QueryQuotaWithOptionsAsync(string nickname, QueryQuotaRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AkProven))
            {
                query["AkProven"] = request.AkProven;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Mock))
            {
                query["mock"] = request.Mock;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryQuota",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/query",
                Method = "GET",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryQuotaResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information about a specified level-1 quota group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryQuotaRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryQuotaResponse
        /// </returns>
        public QueryQuotaResponse QueryQuota(string nickname, QueryQuotaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return QueryQuotaWithOptions(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the information about a specified level-1 quota group.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryQuotaRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryQuotaResponse
        /// </returns>
        public async Task<QueryQuotaResponse> QueryQuotaAsync(string nickname, QueryQuotaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await QueryQuotaWithOptionsAsync(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the time series information of quota resource consumption.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryQuotaMetricRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryQuotaMetricResponse
        /// </returns>
        public QueryQuotaMetricResponse QueryQuotaMetricWithOptions(string metric, QueryQuotaMetricRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Strategy))
            {
                query["strategy"] = request.Strategy;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Interval))
            {
                body["interval"] = request.Interval;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Nickname))
            {
                body["nickname"] = request.Nickname;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubMetric))
            {
                body["subMetric"] = request.SubMetric;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubQuotaNickname))
            {
                body["subQuotaNickname"] = request.SubQuotaNickname;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryQuotaMetric",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/quota/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(metric),
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryQuotaMetricResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the time series information of quota resource consumption.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryQuotaMetricRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryQuotaMetricResponse
        /// </returns>
        public async Task<QueryQuotaMetricResponse> QueryQuotaMetricWithOptionsAsync(string metric, QueryQuotaMetricRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Strategy))
            {
                query["strategy"] = request.Strategy;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Interval))
            {
                body["interval"] = request.Interval;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Nickname))
            {
                body["nickname"] = request.Nickname;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubMetric))
            {
                body["subMetric"] = request.SubMetric;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubQuotaNickname))
            {
                body["subQuotaNickname"] = request.SubQuotaNickname;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryQuotaMetric",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/quota/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(metric),
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryQuotaMetricResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the time series information of quota resource consumption.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryQuotaMetricRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryQuotaMetricResponse
        /// </returns>
        public QueryQuotaMetricResponse QueryQuotaMetric(string metric, QueryQuotaMetricRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return QueryQuotaMetricWithOptions(metric, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the time series information of quota resource consumption.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryQuotaMetricRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryQuotaMetricResponse
        /// </returns>
        public async Task<QueryQuotaMetricResponse> QueryQuotaMetricAsync(string metric, QueryQuotaMetricRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await QueryQuotaMetricWithOptionsAsync(metric, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the time series metrics for storage data.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryStorageMetricRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryStorageMetricResponse
        /// </returns>
        public QueryStorageMetricResponse QueryStorageMetricWithOptions(string metric, QueryStorageMetricRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectList))
            {
                body["projectList"] = request.ProjectList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TypeList))
            {
                body["typeList"] = request.TypeList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryStorageMetric",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/storage/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(metric),
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryStorageMetricResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the time series metrics for storage data.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryStorageMetricRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryStorageMetricResponse
        /// </returns>
        public async Task<QueryStorageMetricResponse> QueryStorageMetricWithOptionsAsync(string metric, QueryStorageMetricRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectList))
            {
                body["projectList"] = request.ProjectList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TypeList))
            {
                body["typeList"] = request.TypeList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryStorageMetric",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/storage/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(metric),
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryStorageMetricResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the time series metrics for storage data.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryStorageMetricRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryStorageMetricResponse
        /// </returns>
        public QueryStorageMetricResponse QueryStorageMetric(string metric, QueryStorageMetricRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return QueryStorageMetricWithOptions(metric, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retrieves the time series metrics for storage data.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// QueryStorageMetricRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryStorageMetricResponse
        /// </returns>
        public async Task<QueryStorageMetricResponse> QueryStorageMetricAsync(string metric, QueryStorageMetricRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await QueryStorageMetricWithOptionsAsync(metric, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the metric data of the Tunnel data transfer service within a specified time range.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This API supports querying various Tunnel metrics, including slot usage (slot_usage), maximum slot limit (slot_max), throughput (throughput), throughput speed (throughput_speed), and request count (request).</description></item>
        /// <item><description>startTime and endTime are required parameters, representing the start and end timestamps (in seconds) of the query time range, respectively.</description></item>
        /// <item><description>The metric parameter is also required and is used to specify the exact metric type to query.</description></item>
        /// <item><description>Depending on the metric value, additional filter parameters such as quotaNickname, project, tableList, operationList, codeList, groupList, and topN may be required to further refine the query conditions.</description></item>
        /// <item><description>Note that for certain specific metric values (for example, when groupList includes table or ip), you must specify the related project (project) and other required parameters, and the system will forcibly return the Top N results.</description></item>
        /// <item><description>The strategy parameter defines the data aggregation logic when the adaptive step size exceeds 60 seconds over a long time range. The default value is max.</description></item>
        /// <item><description>Make sure all provided parameters meet the requirements listed in the documentation to avoid request failures.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryTunnelMetricRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryTunnelMetricResponse
        /// </returns>
        public QueryTunnelMetricResponse QueryTunnelMetricWithOptions(string metric, QueryTunnelMetricRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Strategy))
            {
                query["strategy"] = request.Strategy;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CodeList))
            {
                body["codeList"] = request.CodeList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupList))
            {
                body["groupList"] = request.GroupList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OperationList))
            {
                body["operationList"] = request.OperationList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Project))
            {
                body["project"] = request.Project;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaNickname))
            {
                body["quotaNickname"] = request.QuotaNickname;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableList))
            {
                body["tableList"] = request.TableList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TopN))
            {
                body["topN"] = request.TopN;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryTunnelMetric",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/tunnel/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(metric),
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryTunnelMetricResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the metric data of the Tunnel data transfer service within a specified time range.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This API supports querying various Tunnel metrics, including slot usage (slot_usage), maximum slot limit (slot_max), throughput (throughput), throughput speed (throughput_speed), and request count (request).</description></item>
        /// <item><description>startTime and endTime are required parameters, representing the start and end timestamps (in seconds) of the query time range, respectively.</description></item>
        /// <item><description>The metric parameter is also required and is used to specify the exact metric type to query.</description></item>
        /// <item><description>Depending on the metric value, additional filter parameters such as quotaNickname, project, tableList, operationList, codeList, groupList, and topN may be required to further refine the query conditions.</description></item>
        /// <item><description>Note that for certain specific metric values (for example, when groupList includes table or ip), you must specify the related project (project) and other required parameters, and the system will forcibly return the Top N results.</description></item>
        /// <item><description>The strategy parameter defines the data aggregation logic when the adaptive step size exceeds 60 seconds over a long time range. The default value is max.</description></item>
        /// <item><description>Make sure all provided parameters meet the requirements listed in the documentation to avoid request failures.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryTunnelMetricRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryTunnelMetricResponse
        /// </returns>
        public async Task<QueryTunnelMetricResponse> QueryTunnelMetricWithOptionsAsync(string metric, QueryTunnelMetricRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Strategy))
            {
                query["strategy"] = request.Strategy;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CodeList))
            {
                body["codeList"] = request.CodeList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupList))
            {
                body["groupList"] = request.GroupList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OperationList))
            {
                body["operationList"] = request.OperationList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Project))
            {
                body["project"] = request.Project;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaNickname))
            {
                body["quotaNickname"] = request.QuotaNickname;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableList))
            {
                body["tableList"] = request.TableList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TopN))
            {
                body["topN"] = request.TopN;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryTunnelMetric",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/tunnel/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(metric),
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryTunnelMetricResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the metric data of the Tunnel data transfer service within a specified time range.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This API supports querying various Tunnel metrics, including slot usage (slot_usage), maximum slot limit (slot_max), throughput (throughput), throughput speed (throughput_speed), and request count (request).</description></item>
        /// <item><description>startTime and endTime are required parameters, representing the start and end timestamps (in seconds) of the query time range, respectively.</description></item>
        /// <item><description>The metric parameter is also required and is used to specify the exact metric type to query.</description></item>
        /// <item><description>Depending on the metric value, additional filter parameters such as quotaNickname, project, tableList, operationList, codeList, groupList, and topN may be required to further refine the query conditions.</description></item>
        /// <item><description>Note that for certain specific metric values (for example, when groupList includes table or ip), you must specify the related project (project) and other required parameters, and the system will forcibly return the Top N results.</description></item>
        /// <item><description>The strategy parameter defines the data aggregation logic when the adaptive step size exceeds 60 seconds over a long time range. The default value is max.</description></item>
        /// <item><description>Make sure all provided parameters meet the requirements listed in the documentation to avoid request failures.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryTunnelMetricRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryTunnelMetricResponse
        /// </returns>
        public QueryTunnelMetricResponse QueryTunnelMetric(string metric, QueryTunnelMetricRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return QueryTunnelMetricWithOptions(metric, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the metric data of the Tunnel data transfer service within a specified time range.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This API supports querying various Tunnel metrics, including slot usage (slot_usage), maximum slot limit (slot_max), throughput (throughput), throughput speed (throughput_speed), and request count (request).</description></item>
        /// <item><description>startTime and endTime are required parameters, representing the start and end timestamps (in seconds) of the query time range, respectively.</description></item>
        /// <item><description>The metric parameter is also required and is used to specify the exact metric type to query.</description></item>
        /// <item><description>Depending on the metric value, additional filter parameters such as quotaNickname, project, tableList, operationList, codeList, groupList, and topN may be required to further refine the query conditions.</description></item>
        /// <item><description>Note that for certain specific metric values (for example, when groupList includes table or ip), you must specify the related project (project) and other required parameters, and the system will forcibly return the Top N results.</description></item>
        /// <item><description>The strategy parameter defines the data aggregation logic when the adaptive step size exceeds 60 seconds over a long time range. The default value is max.</description></item>
        /// <item><description>Make sure all provided parameters meet the requirements listed in the documentation to avoid request failures.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryTunnelMetricRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryTunnelMetricResponse
        /// </returns>
        public async Task<QueryTunnelMetricResponse> QueryTunnelMetricAsync(string metric, QueryTunnelMetricRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await QueryTunnelMetricWithOptionsAsync(metric, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the detailed data of the Tunnel data transfer service within a specified time range.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This API supports querying various Tunnel metrics, including slot usage details (<c>slot_usage_detail</c>), throughput details (<c>throughput_detail</c>), and throughput summary (<c>throughput_summary</c>).</description></item>
        /// <item><description>The <c>quotaNickname</c> and <c>project</c> parameters cannot be empty at the same time.</description></item>
        /// <item><description>When <c>groupList</c> contains <c>table</c> or <c>ip</c>, the <c>project</c> parameter must be specified. If it contains <c>ip</c>, the <c>tableList</c> parameter must also be specified.</description></item>
        /// <item><description><c>orderColumn</c> supports <c>maxValue</c>, <c>minValue</c>, <c>avgValue</c>, and <c>sumValue</c> (only applicable to <c>throughput_summary</c>). The default value is empty, which means no sorting is applied.</description></item>
        /// <item><description>The default value of <c>ascOrder</c> is <c>false</c>, which indicates descending order.</description></item>
        /// <item><description>The <c>limit</c> parameter defines the maximum number of returned results. The default value is 10, and the maximum value is 100.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryTunnelMetricDetailRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryTunnelMetricDetailResponse
        /// </returns>
        public QueryTunnelMetricDetailResponse QueryTunnelMetricDetailWithOptions(string metric, QueryTunnelMetricDetailRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AscOrder))
            {
                body["ascOrder"] = request.AscOrder;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CodeList))
            {
                body["codeList"] = request.CodeList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupList))
            {
                body["groupList"] = request.GroupList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Limit))
            {
                body["limit"] = request.Limit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OperationList))
            {
                body["operationList"] = request.OperationList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderColumn))
            {
                body["orderColumn"] = request.OrderColumn;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Project))
            {
                body["project"] = request.Project;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaNickname))
            {
                body["quotaNickname"] = request.QuotaNickname;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableList))
            {
                body["tableList"] = request.TableList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryTunnelMetricDetail",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/tunnel/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(metric) + "/detail",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryTunnelMetricDetailResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the detailed data of the Tunnel data transfer service within a specified time range.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This API supports querying various Tunnel metrics, including slot usage details (<c>slot_usage_detail</c>), throughput details (<c>throughput_detail</c>), and throughput summary (<c>throughput_summary</c>).</description></item>
        /// <item><description>The <c>quotaNickname</c> and <c>project</c> parameters cannot be empty at the same time.</description></item>
        /// <item><description>When <c>groupList</c> contains <c>table</c> or <c>ip</c>, the <c>project</c> parameter must be specified. If it contains <c>ip</c>, the <c>tableList</c> parameter must also be specified.</description></item>
        /// <item><description><c>orderColumn</c> supports <c>maxValue</c>, <c>minValue</c>, <c>avgValue</c>, and <c>sumValue</c> (only applicable to <c>throughput_summary</c>). The default value is empty, which means no sorting is applied.</description></item>
        /// <item><description>The default value of <c>ascOrder</c> is <c>false</c>, which indicates descending order.</description></item>
        /// <item><description>The <c>limit</c> parameter defines the maximum number of returned results. The default value is 10, and the maximum value is 100.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryTunnelMetricDetailRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// QueryTunnelMetricDetailResponse
        /// </returns>
        public async Task<QueryTunnelMetricDetailResponse> QueryTunnelMetricDetailWithOptionsAsync(string metric, QueryTunnelMetricDetailRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndTime))
            {
                query["endTime"] = request.EndTime;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartTime))
            {
                query["startTime"] = request.StartTime;
            }
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AscOrder))
            {
                body["ascOrder"] = request.AscOrder;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.CodeList))
            {
                body["codeList"] = request.CodeList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.GroupList))
            {
                body["groupList"] = request.GroupList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Limit))
            {
                body["limit"] = request.Limit;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OperationList))
            {
                body["operationList"] = request.OperationList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OrderColumn))
            {
                body["orderColumn"] = request.OrderColumn;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Project))
            {
                body["project"] = request.Project;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.QuotaNickname))
            {
                body["quotaNickname"] = request.QuotaNickname;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableList))
            {
                body["tableList"] = request.TableList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "QueryTunnelMetricDetail",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/observations/tunnel/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(metric) + "/detail",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<QueryTunnelMetricDetailResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the detailed data of the Tunnel data transfer service within a specified time range.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This API supports querying various Tunnel metrics, including slot usage details (<c>slot_usage_detail</c>), throughput details (<c>throughput_detail</c>), and throughput summary (<c>throughput_summary</c>).</description></item>
        /// <item><description>The <c>quotaNickname</c> and <c>project</c> parameters cannot be empty at the same time.</description></item>
        /// <item><description>When <c>groupList</c> contains <c>table</c> or <c>ip</c>, the <c>project</c> parameter must be specified. If it contains <c>ip</c>, the <c>tableList</c> parameter must also be specified.</description></item>
        /// <item><description><c>orderColumn</c> supports <c>maxValue</c>, <c>minValue</c>, <c>avgValue</c>, and <c>sumValue</c> (only applicable to <c>throughput_summary</c>). The default value is empty, which means no sorting is applied.</description></item>
        /// <item><description>The default value of <c>ascOrder</c> is <c>false</c>, which indicates descending order.</description></item>
        /// <item><description>The <c>limit</c> parameter defines the maximum number of returned results. The default value is 10, and the maximum value is 100.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryTunnelMetricDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryTunnelMetricDetailResponse
        /// </returns>
        public QueryTunnelMetricDetailResponse QueryTunnelMetricDetail(string metric, QueryTunnelMetricDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return QueryTunnelMetricDetailWithOptions(metric, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the detailed data of the Tunnel data transfer service within a specified time range.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This API supports querying various Tunnel metrics, including slot usage details (<c>slot_usage_detail</c>), throughput details (<c>throughput_detail</c>), and throughput summary (<c>throughput_summary</c>).</description></item>
        /// <item><description>The <c>quotaNickname</c> and <c>project</c> parameters cannot be empty at the same time.</description></item>
        /// <item><description>When <c>groupList</c> contains <c>table</c> or <c>ip</c>, the <c>project</c> parameter must be specified. If it contains <c>ip</c>, the <c>tableList</c> parameter must also be specified.</description></item>
        /// <item><description><c>orderColumn</c> supports <c>maxValue</c>, <c>minValue</c>, <c>avgValue</c>, and <c>sumValue</c> (only applicable to <c>throughput_summary</c>). The default value is empty, which means no sorting is applied.</description></item>
        /// <item><description>The default value of <c>ascOrder</c> is <c>false</c>, which indicates descending order.</description></item>
        /// <item><description>The <c>limit</c> parameter defines the maximum number of returned results. The default value is 10, and the maximum value is 100.</description></item>
        /// </list>
        /// </description>
        /// 
        /// <param name="request">
        /// QueryTunnelMetricDetailRequest
        /// </param>
        /// 
        /// <returns>
        /// QueryTunnelMetricDetailResponse
        /// </returns>
        public async Task<QueryTunnelMetricDetailResponse> QueryTunnelMetricDetailAsync(string metric, QueryTunnelMetricDetailRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await QueryTunnelMetricDetailWithOptionsAsync(metric, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Responds to pending confirmation actions (approvals) or clarification questions generated during an agent run to allow the agent to continue execution.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RespondAgentActionRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RespondAgentActionResponse
        /// </returns>
        public RespondAgentActionResponse RespondAgentActionWithOptions(RespondAgentActionRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ActionId))
            {
                body["actionId"] = request.ActionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ActionKind))
            {
                body["actionKind"] = request.ActionKind;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentType))
            {
                body["agentType"] = request.AgentType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConversationId))
            {
                body["conversationId"] = request.ConversationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Decision))
            {
                body["decision"] = request.Decision;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FreeText))
            {
                body["freeText"] = request.FreeText;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OptionIds))
            {
                body["optionIds"] = request.OptionIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResponseText))
            {
                body["responseText"] = request.ResponseText;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RespondAgentAction",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/ai/chat/respond",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RespondAgentActionResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Responds to pending confirmation actions (approvals) or clarification questions generated during an agent run to allow the agent to continue execution.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RespondAgentActionRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RespondAgentActionResponse
        /// </returns>
        public async Task<RespondAgentActionResponse> RespondAgentActionWithOptionsAsync(RespondAgentActionRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ActionId))
            {
                body["actionId"] = request.ActionId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ActionKind))
            {
                body["actionKind"] = request.ActionKind;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.AgentType))
            {
                body["agentType"] = request.AgentType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ConversationId))
            {
                body["conversationId"] = request.ConversationId;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Decision))
            {
                body["decision"] = request.Decision;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.FreeText))
            {
                body["freeText"] = request.FreeText;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.OptionIds))
            {
                body["optionIds"] = request.OptionIds;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ResponseText))
            {
                body["responseText"] = request.ResponseText;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RespondAgentAction",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/ai/chat/respond",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RespondAgentActionResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Responds to pending confirmation actions (approvals) or clarification questions generated during an agent run to allow the agent to continue execution.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RespondAgentActionRequest
        /// </param>
        /// 
        /// <returns>
        /// RespondAgentActionResponse
        /// </returns>
        public RespondAgentActionResponse RespondAgentAction(RespondAgentActionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return RespondAgentActionWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Responds to pending confirmation actions (approvals) or clarification questions generated during an agent run to allow the agent to continue execution.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// RespondAgentActionRequest
        /// </param>
        /// 
        /// <returns>
        /// RespondAgentActionResponse
        /// </returns>
        public async Task<RespondAgentActionResponse> RespondAgentActionAsync(RespondAgentActionRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await RespondAgentActionWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retries a data migration job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The migration job to be retried is not found under the specified data source, or the job is not visible to the current caller.
        /// <b>Solution</b> Use <c>ListMmsJobs</c> to verify that the <c>jobId</c> belongs to the current <c>sourceId</c>. Check the job status and destination before calling the retry operation.</para>
        /// </description>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RetryMmsJobResponse
        /// </returns>
        public RetryMmsJobResponse RetryMmsJobWithOptions(string sourceId, string jobId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RetryMmsJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId) + "/retry",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RetryMmsJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retries a data migration job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The migration job to be retried is not found under the specified data source, or the job is not visible to the current caller.
        /// <b>Solution</b> Use <c>ListMmsJobs</c> to verify that the <c>jobId</c> belongs to the current <c>sourceId</c>. Check the job status and destination before calling the retry operation.</para>
        /// </description>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RetryMmsJobResponse
        /// </returns>
        public async Task<RetryMmsJobResponse> RetryMmsJobWithOptionsAsync(string sourceId, string jobId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RetryMmsJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId) + "/retry",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RetryMmsJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retries a data migration job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The migration job to be retried is not found under the specified data source, or the job is not visible to the current caller.
        /// <b>Solution</b> Use <c>ListMmsJobs</c> to verify that the <c>jobId</c> belongs to the current <c>sourceId</c>. Check the job status and destination before calling the retry operation.</para>
        /// </description>
        /// 
        /// <returns>
        /// RetryMmsJobResponse
        /// </returns>
        public RetryMmsJobResponse RetryMmsJob(string sourceId, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return RetryMmsJobWithOptions(sourceId, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retries a data migration job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The migration job to be retried is not found under the specified data source, or the job is not visible to the current caller.
        /// <b>Solution</b> Use <c>ListMmsJobs</c> to verify that the <c>jobId</c> belongs to the current <c>sourceId</c>. Check the job status and destination before calling the retry operation.</para>
        /// </description>
        /// 
        /// <returns>
        /// RetryMmsJobResponse
        /// </returns>
        public async Task<RetryMmsJobResponse> RetryMmsJobAsync(string sourceId, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await RetryMmsJobWithOptionsAsync(sourceId, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retries a data migration task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, ensure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for the data transmission service.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// RetryMmsTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RetryMmsTaskResponse
        /// </returns>
        public RetryMmsTaskResponse RetryMmsTaskWithOptions(string sourceId, string taskId, RetryMmsTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RetryMmsTask",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId) + "/retry",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RetryMmsTaskResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retries a data migration task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, ensure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for the data transmission service.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// RetryMmsTaskRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// RetryMmsTaskResponse
        /// </returns>
        public async Task<RetryMmsTaskResponse> RetryMmsTaskWithOptionsAsync(string sourceId, string taskId, RetryMmsTaskRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "RetryMmsTask",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tasks/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(taskId) + "/retry",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<RetryMmsTaskResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retries a data migration task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, ensure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for the data transmission service.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// RetryMmsTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// RetryMmsTaskResponse
        /// </returns>
        public RetryMmsTaskResponse RetryMmsTask(string sourceId, string taskId, RetryMmsTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return RetryMmsTaskWithOptions(sourceId, taskId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Retries a data migration task.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, ensure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for the data transmission service.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// RetryMmsTaskRequest
        /// </param>
        /// 
        /// <returns>
        /// RetryMmsTaskResponse
        /// </returns>
        public async Task<RetryMmsTaskResponse> RetryMmsTaskAsync(string sourceId, string taskId, RetryMmsTaskRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await RetryMmsTaskWithOptionsAsync(sourceId, taskId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a data migration job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The specified data source or the migration job to be started cannot be found in the current call scope.
        /// <b>Solution</b> Identify the object to check based on the <c>Message</c>. First, verify the <c>sourceId</c>, and then use <c>ListMmsJobs</c> to confirm that the <c>jobId</c> belongs to the data source.</para>
        /// </description>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartMmsJobResponse
        /// </returns>
        public StartMmsJobResponse StartMmsJobWithOptions(string sourceId, string jobId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartMmsJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId) + "/start",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartMmsJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a data migration job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The specified data source or the migration job to be started cannot be found in the current call scope.
        /// <b>Solution</b> Identify the object to check based on the <c>Message</c>. First, verify the <c>sourceId</c>, and then use <c>ListMmsJobs</c> to confirm that the <c>jobId</c> belongs to the data source.</para>
        /// </description>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StartMmsJobResponse
        /// </returns>
        public async Task<StartMmsJobResponse> StartMmsJobWithOptionsAsync(string sourceId, string jobId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StartMmsJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId) + "/start",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StartMmsJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a data migration job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The specified data source or the migration job to be started cannot be found in the current call scope.
        /// <b>Solution</b> Identify the object to check based on the <c>Message</c>. First, verify the <c>sourceId</c>, and then use <c>ListMmsJobs</c> to confirm that the <c>jobId</c> belongs to the data source.</para>
        /// </description>
        /// 
        /// <returns>
        /// StartMmsJobResponse
        /// </returns>
        public StartMmsJobResponse StartMmsJob(string sourceId, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return StartMmsJobWithOptions(sourceId, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Starts a data migration job.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The specified data source or the migration job to be started cannot be found in the current call scope.
        /// <b>Solution</b> Identify the object to check based on the <c>Message</c>. First, verify the <c>sourceId</c>, and then use <c>ListMmsJobs</c> to confirm that the <c>jobId</c> belongs to the data source.</para>
        /// </description>
        /// 
        /// <returns>
        /// StartMmsJobResponse
        /// </returns>
        public async Task<StartMmsJobResponse> StartMmsJobAsync(string sourceId, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await StartMmsJobWithOptionsAsync(sourceId, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a data migration job.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StopMmsJobResponse
        /// </returns>
        public StopMmsJobResponse StopMmsJobWithOptions(string sourceId, string jobId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StopMmsJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId) + "/stop",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StopMmsJobResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a data migration job.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// StopMmsJobResponse
        /// </returns>
        public async Task<StopMmsJobResponse> StopMmsJobWithOptionsAsync(string sourceId, string jobId, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "StopMmsJob",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/jobs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(jobId) + "/stop",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<StopMmsJobResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a data migration job.</para>
        /// </summary>
        /// 
        /// <returns>
        /// StopMmsJobResponse
        /// </returns>
        public StopMmsJobResponse StopMmsJob(string sourceId, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return StopMmsJobWithOptions(sourceId, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Stops a data migration job.</para>
        /// </summary>
        /// 
        /// <returns>
        /// StopMmsJobResponse
        /// </returns>
        public async Task<StopMmsJobResponse> StopMmsJobAsync(string sourceId, string jobId)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await StopMmsJobWithOptionsAsync(sourceId, jobId, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries cost information by instance or billable item.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries cost information by instance or billable item.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumBillsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SumBillsResponse
        /// </returns>
        public SumBillsResponse SumBillsWithOptions(SumBillsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatsType))
            {
                body["statsType"] = request.StatsType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TopN))
            {
                body["topN"] = request.TopN;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SumBills",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/bills/sum",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SumBillsResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries cost information by instance or billable item.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries cost information by instance or billable item.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumBillsRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SumBillsResponse
        /// </returns>
        public async Task<SumBillsResponse> SumBillsWithOptionsAsync(SumBillsRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatsType))
            {
                body["statsType"] = request.StatsType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TopN))
            {
                body["topN"] = request.TopN;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SumBills",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/bills/sum",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SumBillsResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries cost information by instance or billable item.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries cost information by instance or billable item.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumBillsRequest
        /// </param>
        /// 
        /// <returns>
        /// SumBillsResponse
        /// </returns>
        public SumBillsResponse SumBills(SumBillsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return SumBillsWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries cost information by instance or billable item.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries cost information by instance or billable item.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumBillsRequest
        /// </param>
        /// 
        /// <returns>
        /// SumBillsResponse
        /// </returns>
        public async Task<SumBillsResponse> SumBillsAsync(SumBillsRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await SumBillsWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Aggregates daily costs by instance or billing item.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Aggregates daily costs by instance or billing item.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumBillsByDateRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SumBillsByDateResponse
        /// </returns>
        public SumBillsByDateResponse SumBillsByDateWithOptions(SumBillsByDateRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatsType))
            {
                body["statsType"] = request.StatsType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TopN))
            {
                body["topN"] = request.TopN;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SumBillsByDate",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/bills/sumByDate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SumBillsByDateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Aggregates daily costs by instance or billing item.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Aggregates daily costs by instance or billing item.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumBillsByDateRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SumBillsByDateResponse
        /// </returns>
        public async Task<SumBillsByDateResponse> SumBillsByDateWithOptionsAsync(SumBillsByDateRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatsType))
            {
                body["statsType"] = request.StatsType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TopN))
            {
                body["topN"] = request.TopN;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SumBillsByDate",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/bills/sumByDate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SumBillsByDateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Aggregates daily costs by instance or billing item.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Aggregates daily costs by instance or billing item.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumBillsByDateRequest
        /// </param>
        /// 
        /// <returns>
        /// SumBillsByDateResponse
        /// </returns>
        public SumBillsByDateResponse SumBillsByDate(SumBillsByDateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return SumBillsByDateWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Aggregates daily costs by instance or billing item.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Aggregates daily costs by instance or billing item.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumBillsByDateRequest
        /// </param>
        /// 
        /// <returns>
        /// SumBillsByDateResponse
        /// </returns>
        public async Task<SumBillsByDateResponse> SumBillsByDateAsync(SumBillsByDateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await SumBillsByDateWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Counts the number of usage records.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Counts the number of usage records.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumComputeMetricsByRecordRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SumComputeMetricsByRecordResponse
        /// </returns>
        public SumComputeMetricsByRecordResponse SumComputeMetricsByRecordWithOptions(SumComputeMetricsByRecordRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SumComputeMetricsByRecord",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/computeMetrics/sumByRecord",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SumComputeMetricsByRecordResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Counts the number of usage records.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Counts the number of usage records.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumComputeMetricsByRecordRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SumComputeMetricsByRecordResponse
        /// </returns>
        public async Task<SumComputeMetricsByRecordResponse> SumComputeMetricsByRecordWithOptionsAsync(SumComputeMetricsByRecordRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SumComputeMetricsByRecord",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/computeMetrics/sumByRecord",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SumComputeMetricsByRecordResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Counts the number of usage records.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Counts the number of usage records.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumComputeMetricsByRecordRequest
        /// </param>
        /// 
        /// <returns>
        /// SumComputeMetricsByRecordResponse
        /// </returns>
        public SumComputeMetricsByRecordResponse SumComputeMetricsByRecord(SumComputeMetricsByRecordRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return SumComputeMetricsByRecordWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Counts the number of usage records.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Counts the number of usage records.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumComputeMetricsByRecordRequest
        /// </param>
        /// 
        /// <returns>
        /// SumComputeMetricsByRecordResponse
        /// </returns>
        public async Task<SumComputeMetricsByRecordResponse> SumComputeMetricsByRecordAsync(SumComputeMetricsByRecordRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await SumComputeMetricsByRecordWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the usage statistics of scan-based computing or CU-hour computing.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the usage statistics of scan-based computing or CU-hour computing.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumComputeMetricsByUsageRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SumComputeMetricsByUsageResponse
        /// </returns>
        public SumComputeMetricsByUsageResponse SumComputeMetricsByUsageWithOptions(SumComputeMetricsByUsageRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UsageType))
            {
                body["usageType"] = request.UsageType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SumComputeMetricsByUsage",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/computeMetrics/sumByUsage",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SumComputeMetricsByUsageResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the usage statistics of scan-based computing or CU-hour computing.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the usage statistics of scan-based computing or CU-hour computing.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumComputeMetricsByUsageRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SumComputeMetricsByUsageResponse
        /// </returns>
        public async Task<SumComputeMetricsByUsageResponse> SumComputeMetricsByUsageWithOptionsAsync(SumComputeMetricsByUsageRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.UsageType))
            {
                body["usageType"] = request.UsageType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SumComputeMetricsByUsage",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/computeMetrics/sumByUsage",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SumComputeMetricsByUsageResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the usage statistics of scan-based computing or CU-hour computing.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the usage statistics of scan-based computing or CU-hour computing.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumComputeMetricsByUsageRequest
        /// </param>
        /// 
        /// <returns>
        /// SumComputeMetricsByUsageResponse
        /// </returns>
        public SumComputeMetricsByUsageResponse SumComputeMetricsByUsage(SumComputeMetricsByUsageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return SumComputeMetricsByUsageWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the usage statistics of scan-based computing or CU-hour computing.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the usage statistics of scan-based computing or CU-hour computing.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumComputeMetricsByUsageRequest
        /// </param>
        /// 
        /// <returns>
        /// SumComputeMetricsByUsageResponse
        /// </returns>
        public async Task<SumComputeMetricsByUsageResponse> SumComputeMetricsByUsageAsync(SumComputeMetricsByUsageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await SumComputeMetricsByUsageWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the daily billing details by instance or billable item.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the daily billing details by instance or billable item.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumDailyBillsByItemRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SumDailyBillsByItemResponse
        /// </returns>
        public SumDailyBillsByItemResponse SumDailyBillsByItemWithOptions(SumDailyBillsByItemRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                body["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatsType))
            {
                body["statsType"] = request.StatsType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Types))
            {
                body["types"] = request.Types;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SumDailyBillsByItem",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/dailyBills/sumByItem",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SumDailyBillsByItemResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the daily billing details by instance or billable item.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the daily billing details by instance or billable item.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumDailyBillsByItemRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SumDailyBillsByItemResponse
        /// </returns>
        public async Task<SumDailyBillsByItemResponse> SumDailyBillsByItemWithOptionsAsync(SumDailyBillsByItemRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageNumber))
            {
                body["pageNumber"] = request.PageNumber;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.PageSize))
            {
                body["pageSize"] = request.PageSize;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatsType))
            {
                body["statsType"] = request.StatsType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Types))
            {
                body["types"] = request.Types;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SumDailyBillsByItem",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/dailyBills/sumByItem",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SumDailyBillsByItemResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the daily billing details by instance or billable item.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the daily billing details by instance or billable item.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumDailyBillsByItemRequest
        /// </param>
        /// 
        /// <returns>
        /// SumDailyBillsByItemResponse
        /// </returns>
        public SumDailyBillsByItemResponse SumDailyBillsByItem(SumDailyBillsByItemRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return SumDailyBillsByItemWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the daily billing details by instance or billable item.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the daily billing details by instance or billable item.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumDailyBillsByItemRequest
        /// </param>
        /// 
        /// <returns>
        /// SumDailyBillsByItemResponse
        /// </returns>
        public async Task<SumDailyBillsByItemResponse> SumDailyBillsByItemAsync(SumDailyBillsByItemRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await SumDailyBillsByItemWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the storage information for each category or project on a specified date.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SumStorageMetricsByDateRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SumStorageMetricsByDateResponse
        /// </returns>
        public SumStorageMetricsByDateResponse SumStorageMetricsByDateWithOptions(SumStorageMetricsByDateRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatsType))
            {
                body["statsType"] = request.StatsType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SumStorageMetricsByDate",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/storageMetrics/sumByDate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SumStorageMetricsByDateResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the storage information for each category or project on a specified date.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SumStorageMetricsByDateRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SumStorageMetricsByDateResponse
        /// </returns>
        public async Task<SumStorageMetricsByDateResponse> SumStorageMetricsByDateWithOptionsAsync(SumStorageMetricsByDateRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatsType))
            {
                body["statsType"] = request.StatsType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SumStorageMetricsByDate",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/storageMetrics/sumByDate",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SumStorageMetricsByDateResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the storage information for each category or project on a specified date.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SumStorageMetricsByDateRequest
        /// </param>
        /// 
        /// <returns>
        /// SumStorageMetricsByDateResponse
        /// </returns>
        public SumStorageMetricsByDateResponse SumStorageMetricsByDate(SumStorageMetricsByDateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return SumStorageMetricsByDateWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the storage information for each category or project on a specified date.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// SumStorageMetricsByDateRequest
        /// </param>
        /// 
        /// <returns>
        /// SumStorageMetricsByDateResponse
        /// </returns>
        public async Task<SumStorageMetricsByDateResponse> SumStorageMetricsByDateAsync(SumStorageMetricsByDateRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await SumStorageMetricsByDateWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the storage usage by storage type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the storage usage by storage type.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumStorageMetricsByTypeRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SumStorageMetricsByTypeResponse
        /// </returns>
        public SumStorageMetricsByTypeResponse SumStorageMetricsByTypeWithOptions(SumStorageMetricsByTypeRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatsType))
            {
                body["statsType"] = request.StatsType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SumStorageMetricsByType",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/storageMetrics/sumByType",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SumStorageMetricsByTypeResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the storage usage by storage type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the storage usage by storage type.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumStorageMetricsByTypeRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// SumStorageMetricsByTypeResponse
        /// </returns>
        public async Task<SumStorageMetricsByTypeResponse> SumStorageMetricsByTypeWithOptionsAsync(SumStorageMetricsByTypeRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.EndDate))
            {
                body["endDate"] = request.EndDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ProjectNames))
            {
                body["projectNames"] = request.ProjectNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StartDate))
            {
                body["startDate"] = request.StartDate;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.StatsType))
            {
                body["statsType"] = request.StatsType;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "SumStorageMetricsByType",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/storageMetrics/sumByType",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<SumStorageMetricsByTypeResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the storage usage by storage type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the storage usage by storage type.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumStorageMetricsByTypeRequest
        /// </param>
        /// 
        /// <returns>
        /// SumStorageMetricsByTypeResponse
        /// </returns>
        public SumStorageMetricsByTypeResponse SumStorageMetricsByType(SumStorageMetricsByTypeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return SumStorageMetricsByTypeWithOptions(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Queries the storage usage by storage type.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Queries the storage usage by storage type.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// SumStorageMetricsByTypeRequest
        /// </param>
        /// 
        /// <returns>
        /// SumStorageMetricsByTypeResponse
        /// </returns>
        public async Task<SumStorageMetricsByTypeResponse> SumStorageMetricsByTypeAsync(SumStorageMetricsByTypeRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await SumStorageMetricsByTypeWithOptionsAsync(request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers a scheduled data migration task immediately.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The specified data source or the scheduled task to be triggered cannot be found in the current call scope.
        /// <b>Solution</b> Verify the <c>sourceId</c> based on the <c>Message</c>, and then call <c>ListMmsTimers</c> to query the visible <c>timerId</c> under the data source. Confirm the target task before triggering it.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// TriggerMmsTimerRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TriggerMmsTimerResponse
        /// </returns>
        public TriggerMmsTimerResponse TriggerMmsTimerWithOptions(string sourceId, string timerId, TriggerMmsTimerRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TriggerMmsTimer",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/timers/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(timerId) + "/trigger",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<TriggerMmsTimerResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers a scheduled data migration task immediately.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The specified data source or the scheduled task to be triggered cannot be found in the current call scope.
        /// <b>Solution</b> Verify the <c>sourceId</c> based on the <c>Message</c>, and then call <c>ListMmsTimers</c> to query the visible <c>timerId</c> under the data source. Confirm the target task before triggering it.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// TriggerMmsTimerRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// TriggerMmsTimerResponse
        /// </returns>
        public async Task<TriggerMmsTimerResponse> TriggerMmsTimerWithOptionsAsync(string sourceId, string timerId, TriggerMmsTimerRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "TriggerMmsTimer",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/timers/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(timerId) + "/trigger",
                Method = "POST",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<TriggerMmsTimerResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers a scheduled data migration task immediately.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The specified data source or the scheduled task to be triggered cannot be found in the current call scope.
        /// <b>Solution</b> Verify the <c>sourceId</c> based on the <c>Message</c>, and then call <c>ListMmsTimers</c> to query the visible <c>timerId</c> under the data source. Confirm the target task before triggering it.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// TriggerMmsTimerRequest
        /// </param>
        /// 
        /// <returns>
        /// TriggerMmsTimerResponse
        /// </returns>
        public TriggerMmsTimerResponse TriggerMmsTimer(string sourceId, string timerId, TriggerMmsTimerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return TriggerMmsTimerWithOptions(sourceId, timerId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Triggers a scheduled data migration task immediately.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Error codes and troubleshooting</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The specified data source or the scheduled task to be triggered cannot be found in the current call scope.
        /// <b>Solution</b> Verify the <c>sourceId</c> based on the <c>Message</c>, and then call <c>ListMmsTimers</c> to query the visible <c>timerId</c> under the data source. Confirm the target task before triggering it.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// TriggerMmsTimerRequest
        /// </param>
        /// 
        /// <returns>
        /// TriggerMmsTimerResponse
        /// </returns>
        public async Task<TriggerMmsTimerResponse> TriggerMmsTimerAsync(string sourceId, string timerId, TriggerMmsTimerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await TriggerMmsTimerWithOptionsAsync(sourceId, timerId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a quota plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs before you call this operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateComputeQuotaPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateComputeQuotaPlanResponse
        /// </returns>
        public UpdateComputeQuotaPlanResponse UpdateComputeQuotaPlanWithOptions(string nickname, UpdateComputeQuotaPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Quota))
            {
                body["quota"] = request.Quota;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateComputeQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaPlan",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateComputeQuotaPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a quota plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs before you call this operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateComputeQuotaPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateComputeQuotaPlanResponse
        /// </returns>
        public async Task<UpdateComputeQuotaPlanResponse> UpdateComputeQuotaPlanWithOptionsAsync(string nickname, UpdateComputeQuotaPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Quota))
            {
                body["quota"] = request.Quota;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateComputeQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaPlan",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateComputeQuotaPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a quota plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs before you call this operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateComputeQuotaPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateComputeQuotaPlanResponse
        /// </returns>
        public UpdateComputeQuotaPlanResponse UpdateComputeQuotaPlan(string nickname, UpdateComputeQuotaPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateComputeQuotaPlanWithOptions(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates a quota plan.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs before you call this operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateComputeQuotaPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateComputeQuotaPlanResponse
        /// </returns>
        public async Task<UpdateComputeQuotaPlanResponse> UpdateComputeQuotaPlanAsync(string nickname, UpdateComputeQuotaPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateComputeQuotaPlanWithOptionsAsync(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the time-based plan for a compute quota.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs before you call this operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateComputeQuotaScheduleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateComputeQuotaScheduleResponse
        /// </returns>
        public UpdateComputeQuotaScheduleResponse UpdateComputeQuotaScheduleWithOptions(string nickname, UpdateComputeQuotaScheduleRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScheduleTimezone))
            {
                query["scheduleTimezone"] = request.ScheduleTimezone;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.TeaUtil.Common.ToArray(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateComputeQuotaSchedule",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaSchedule",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateComputeQuotaScheduleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the time-based plan for a compute quota.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs before you call this operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateComputeQuotaScheduleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateComputeQuotaScheduleResponse
        /// </returns>
        public async Task<UpdateComputeQuotaScheduleResponse> UpdateComputeQuotaScheduleWithOptionsAsync(string nickname, UpdateComputeQuotaScheduleRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScheduleTimezone))
            {
                query["scheduleTimezone"] = request.ScheduleTimezone;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = AlibabaCloud.TeaUtil.Common.ToArray(request.Body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateComputeQuotaSchedule",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeQuotaSchedule",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateComputeQuotaScheduleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the time-based plan for a compute quota.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs before you call this operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateComputeQuotaScheduleRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateComputeQuotaScheduleResponse
        /// </returns>
        public UpdateComputeQuotaScheduleResponse UpdateComputeQuotaSchedule(string nickname, UpdateComputeQuotaScheduleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateComputeQuotaScheduleWithOptions(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the time-based plan for a compute quota.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs before you call this operation.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateComputeQuotaScheduleRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateComputeQuotaScheduleResponse
        /// </returns>
        public async Task<UpdateComputeQuotaScheduleResponse> UpdateComputeQuotaScheduleAsync(string nickname, UpdateComputeQuotaScheduleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateComputeQuotaScheduleWithOptionsAsync(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the complete secondary quota configuration under a compute primary quota. This operation supports adding, retaining, modifying, or deleting secondary quotas. Read the current configuration and retain all secondary quotas that are still in use before you submit the request.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateComputeSubQuotaRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateComputeSubQuotaResponse
        /// </returns>
        public UpdateComputeSubQuotaResponse UpdateComputeSubQuotaWithOptions(string nickname, UpdateComputeSubQuotaRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubQuotaInfoList))
            {
                body["subQuotaInfoList"] = request.SubQuotaInfoList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateComputeSubQuota",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeSubQuota",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateComputeSubQuotaResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the complete secondary quota configuration under a compute primary quota. This operation supports adding, retaining, modifying, or deleting secondary quotas. Read the current configuration and retain all secondary quotas that are still in use before you submit the request.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateComputeSubQuotaRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateComputeSubQuotaResponse
        /// </returns>
        public async Task<UpdateComputeSubQuotaResponse> UpdateComputeSubQuotaWithOptionsAsync(string nickname, UpdateComputeSubQuotaRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.SubQuotaInfoList))
            {
                body["subQuotaInfoList"] = request.SubQuotaInfoList;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateComputeSubQuota",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/computeSubQuota",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateComputeSubQuotaResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the complete secondary quota configuration under a compute primary quota. This operation supports adding, retaining, modifying, or deleting secondary quotas. Read the current configuration and retain all secondary quotas that are still in use before you submit the request.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateComputeSubQuotaRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateComputeSubQuotaResponse
        /// </returns>
        public UpdateComputeSubQuotaResponse UpdateComputeSubQuota(string nickname, UpdateComputeSubQuotaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateComputeSubQuotaWithOptions(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the complete secondary quota configuration under a compute primary quota. This operation supports adding, retaining, modifying, or deleting secondary quotas. Read the current configuration and retain all secondary quotas that are still in use before you submit the request.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/computing-pricing-1">billing methods and pricing</a> of MaxCompute elastic reserved CUs.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateComputeSubQuotaRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateComputeSubQuotaResponse
        /// </returns>
        public async Task<UpdateComputeSubQuotaResponse> UpdateComputeSubQuotaAsync(string nickname, UpdateComputeSubQuotaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateComputeSubQuotaWithOptionsAsync(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Refetches the metadata of an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateMmsDataSourceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsDataSourceResponse
        /// </returns>
        public UpdateMmsDataSourceResponse UpdateMmsDataSourceWithOptions(string sourceId, UpdateMmsDataSourceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Action))
            {
                body["action"] = request.Action;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Test))
            {
                body["test"] = request.Test;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateMmsDataSource",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateMmsDataSourceResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Refetches the metadata of an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateMmsDataSourceRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsDataSourceResponse
        /// </returns>
        public async Task<UpdateMmsDataSourceResponse> UpdateMmsDataSourceWithOptionsAsync(string sourceId, UpdateMmsDataSourceRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Action))
            {
                body["action"] = request.Action;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Config))
            {
                body["config"] = request.Config;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Name))
            {
                body["name"] = request.Name;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Test))
            {
                body["test"] = request.Test;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateMmsDataSource",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateMmsDataSourceResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Refetches the metadata of an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateMmsDataSourceRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsDataSourceResponse
        /// </returns>
        public UpdateMmsDataSourceResponse UpdateMmsDataSource(string sourceId, UpdateMmsDataSourceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateMmsDataSourceWithOptions(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Refetches the metadata of an MMA data source.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateMmsDataSourceRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsDataSourceResponse
        /// </returns>
        public async Task<UpdateMmsDataSourceResponse> UpdateMmsDataSourceAsync(string sourceId, UpdateMmsDataSourceRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateMmsDataSourceWithOptionsAsync(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the destination and status of an MMS database.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transfer.</para>
        /// <h2>Before you begin</h2>
        /// <ol>
        /// <item><description>Call CreateMmsDataSource to create a data source and obtain the <c>sourceId</c>.</description></item>
        /// <item><description>Make sure that the data source is in the <c>STARTED</c> state. You can call UpdateMmsDataSource and set <c>action=START</c> to start the data source. CreateMmsFetchMetadataJob also automatically starts data sources that are not running when automatic start and stop is enabled.</description></item>
        /// <item><description>Call CreateMmsFetchMetadataJob to initiate a metadata scan, and wait for the scan to complete by calling GetMmsFetchMetadataJob.</description></item>
        /// <item><description>Call ListMmsDbs to query the database records generated by the scan and obtain the <c>dbId</c>, and then call this operation.
        /// MMS does not provide the CreateMmsDb operation. Database records are automatically generated by metadata scans based on the databases in the actual data source.</description></item>
        /// </ol>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The database to be updated cannot be found under the specified data source, or the database is not visible to the current caller.
        /// <b>Solution</b> Verify the <c>sourceId</c>. Use <c>ListMmsDbs</c> to obtain the IDs of databases visible under this data source, and confirm the <c>dbId</c> before updating.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsDbRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsDbResponse
        /// </returns>
        public UpdateMmsDbResponse UpdateMmsDbWithOptions(string sourceId, string dbId, UpdateMmsDbRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstName))
            {
                body["dstName"] = request.DstName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstProjectName))
            {
                body["dstProjectName"] = request.DstProjectName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateMmsDb",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/dbs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(dbId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateMmsDbResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the destination and status of an MMS database.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transfer.</para>
        /// <h2>Before you begin</h2>
        /// <ol>
        /// <item><description>Call CreateMmsDataSource to create a data source and obtain the <c>sourceId</c>.</description></item>
        /// <item><description>Make sure that the data source is in the <c>STARTED</c> state. You can call UpdateMmsDataSource and set <c>action=START</c> to start the data source. CreateMmsFetchMetadataJob also automatically starts data sources that are not running when automatic start and stop is enabled.</description></item>
        /// <item><description>Call CreateMmsFetchMetadataJob to initiate a metadata scan, and wait for the scan to complete by calling GetMmsFetchMetadataJob.</description></item>
        /// <item><description>Call ListMmsDbs to query the database records generated by the scan and obtain the <c>dbId</c>, and then call this operation.
        /// MMS does not provide the CreateMmsDb operation. Database records are automatically generated by metadata scans based on the databases in the actual data source.</description></item>
        /// </ol>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The database to be updated cannot be found under the specified data source, or the database is not visible to the current caller.
        /// <b>Solution</b> Verify the <c>sourceId</c>. Use <c>ListMmsDbs</c> to obtain the IDs of databases visible under this data source, and confirm the <c>dbId</c> before updating.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsDbRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsDbResponse
        /// </returns>
        public async Task<UpdateMmsDbResponse> UpdateMmsDbWithOptionsAsync(string sourceId, string dbId, UpdateMmsDbRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstName))
            {
                body["dstName"] = request.DstName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstProjectName))
            {
                body["dstProjectName"] = request.DstProjectName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateMmsDb",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/dbs/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(dbId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateMmsDbResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the destination and status of an MMS database.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transfer.</para>
        /// <h2>Before you begin</h2>
        /// <ol>
        /// <item><description>Call CreateMmsDataSource to create a data source and obtain the <c>sourceId</c>.</description></item>
        /// <item><description>Make sure that the data source is in the <c>STARTED</c> state. You can call UpdateMmsDataSource and set <c>action=START</c> to start the data source. CreateMmsFetchMetadataJob also automatically starts data sources that are not running when automatic start and stop is enabled.</description></item>
        /// <item><description>Call CreateMmsFetchMetadataJob to initiate a metadata scan, and wait for the scan to complete by calling GetMmsFetchMetadataJob.</description></item>
        /// <item><description>Call ListMmsDbs to query the database records generated by the scan and obtain the <c>dbId</c>, and then call this operation.
        /// MMS does not provide the CreateMmsDb operation. Database records are automatically generated by metadata scans based on the databases in the actual data source.</description></item>
        /// </ol>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The database to be updated cannot be found under the specified data source, or the database is not visible to the current caller.
        /// <b>Solution</b> Verify the <c>sourceId</c>. Use <c>ListMmsDbs</c> to obtain the IDs of databases visible under this data source, and confirm the <c>dbId</c> before updating.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsDbRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsDbResponse
        /// </returns>
        public UpdateMmsDbResponse UpdateMmsDb(string sourceId, string dbId, UpdateMmsDbRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateMmsDbWithOptions(sourceId, dbId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the destination and status of an MMS database.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before calling this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transfer.</para>
        /// <h2>Before you begin</h2>
        /// <ol>
        /// <item><description>Call CreateMmsDataSource to create a data source and obtain the <c>sourceId</c>.</description></item>
        /// <item><description>Make sure that the data source is in the <c>STARTED</c> state. You can call UpdateMmsDataSource and set <c>action=START</c> to start the data source. CreateMmsFetchMetadataJob also automatically starts data sources that are not running when automatic start and stop is enabled.</description></item>
        /// <item><description>Call CreateMmsFetchMetadataJob to initiate a metadata scan, and wait for the scan to complete by calling GetMmsFetchMetadataJob.</description></item>
        /// <item><description>Call ListMmsDbs to query the database records generated by the scan and obtain the <c>dbId</c>, and then call this operation.
        /// MMS does not provide the CreateMmsDb operation. Database records are automatically generated by metadata scans based on the databases in the actual data source.</description></item>
        /// </ol>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The database to be updated cannot be found under the specified data source, or the database is not visible to the current caller.
        /// <b>Solution</b> Verify the <c>sourceId</c>. Use <c>ListMmsDbs</c> to obtain the IDs of databases visible under this data source, and confirm the <c>dbId</c> before updating.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsDbRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsDbResponse
        /// </returns>
        public async Task<UpdateMmsDbResponse> UpdateMmsDbAsync(string sourceId, string dbId, UpdateMmsDbRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateMmsDbWithOptionsAsync(sourceId, dbId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates table metadata.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups for data transmission and elastic reserved compute resources.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The table to be updated is not found in the specified data source, or the table is invisible to the current caller.
        /// <b>Solution</b> Check the <c>sourceId</c> and use <c>ListMmsTables</c> to obtain the visible <c>tableId</c>. If the table does not appear in the result, check whether the metadata scan of the corresponding database is complete, and then refresh the list.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsTableRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsTableResponse
        /// </returns>
        public UpdateMmsTableResponse UpdateMmsTableWithOptions(string sourceId, string tableId, UpdateMmsTableRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstName))
            {
                body["dstName"] = request.DstName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstProjectName))
            {
                body["dstProjectName"] = request.DstProjectName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstSchemaName))
            {
                body["dstSchemaName"] = request.DstSchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateMmsTable",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tables/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(tableId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateMmsTableResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates table metadata.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups for data transmission and elastic reserved compute resources.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The table to be updated is not found in the specified data source, or the table is invisible to the current caller.
        /// <b>Solution</b> Check the <c>sourceId</c> and use <c>ListMmsTables</c> to obtain the visible <c>tableId</c>. If the table does not appear in the result, check whether the metadata scan of the corresponding database is complete, and then refresh the list.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsTableRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsTableResponse
        /// </returns>
        public async Task<UpdateMmsTableResponse> UpdateMmsTableWithOptionsAsync(string sourceId, string tableId, UpdateMmsTableRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstName))
            {
                body["dstName"] = request.DstName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstProjectName))
            {
                body["dstProjectName"] = request.DstProjectName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstSchemaName))
            {
                body["dstSchemaName"] = request.DstSchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateMmsTable",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tables/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(tableId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateMmsTableResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates table metadata.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups for data transmission and elastic reserved compute resources.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The table to be updated is not found in the specified data source, or the table is invisible to the current caller.
        /// <b>Solution</b> Check the <c>sourceId</c> and use <c>ListMmsTables</c> to obtain the visible <c>tableId</c>. If the table does not appear in the result, check whether the metadata scan of the corresponding database is complete, and then refresh the list.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsTableRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsTableResponse
        /// </returns>
        public UpdateMmsTableResponse UpdateMmsTable(string sourceId, string tableId, UpdateMmsTableRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateMmsTableWithOptions(sourceId, tableId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates table metadata.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>
        /// &lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups for data transmission and elastic reserved compute resources.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>OBJECT_NOT_EXIST</c> (HTTP 404)</h3>
        /// <para><b>Cause</b> The table to be updated is not found in the specified data source, or the table is invisible to the current caller.
        /// <b>Solution</b> Check the <c>sourceId</c> and use <c>ListMmsTables</c> to obtain the visible <c>tableId</c>. If the table does not appear in the result, check whether the metadata scan of the corresponding database is complete, and then refresh the list.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsTableRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsTableResponse
        /// </returns>
        public async Task<UpdateMmsTableResponse> UpdateMmsTableAsync(string sourceId, string tableId, UpdateMmsTableRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateMmsTableWithOptionsAsync(sourceId, tableId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates table metadata.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission Service before you call this operation.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The structure or fields in the request body for updating tables failed validation.
        /// <b>Solution</b> Include <c>dbName</c>, <c>tableNames</c>, and the <c>status</c> to be updated in the JSON request body. Check whether <c>dbName</c> and <c>tableNames</c> are complete, correct the request, and try again.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsTablesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsTablesResponse
        /// </returns>
        public UpdateMmsTablesResponse UpdateMmsTablesWithOptions(string sourceId, UpdateMmsTablesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbName))
            {
                body["dbName"] = request.DbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstProjectName))
            {
                body["dstProjectName"] = request.DstProjectName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstSchemaName))
            {
                body["dstSchemaName"] = request.DstSchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableNames))
            {
                body["tableNames"] = request.TableNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tables))
            {
                body["tables"] = request.Tables;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateMmsTables",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tables",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateMmsTablesResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates table metadata.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission Service before you call this operation.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The structure or fields in the request body for updating tables failed validation.
        /// <b>Solution</b> Include <c>dbName</c>, <c>tableNames</c>, and the <c>status</c> to be updated in the JSON request body. Check whether <c>dbName</c> and <c>tableNames</c> are complete, correct the request, and try again.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsTablesRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsTablesResponse
        /// </returns>
        public async Task<UpdateMmsTablesResponse> UpdateMmsTablesWithOptionsAsync(string sourceId, UpdateMmsTablesRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DbName))
            {
                body["dbName"] = request.DbName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstProjectName))
            {
                body["dstProjectName"] = request.DstProjectName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.DstSchemaName))
            {
                body["dstSchemaName"] = request.DstSchemaName;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Status))
            {
                body["status"] = request.Status;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableNames))
            {
                body["tableNames"] = request.TableNames;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Tables))
            {
                body["tables"] = request.Tables;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateMmsTables",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/tables",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateMmsTablesResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates table metadata.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission Service before you call this operation.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The structure or fields in the request body for updating tables failed validation.
        /// <b>Solution</b> Include <c>dbName</c>, <c>tableNames</c>, and the <c>status</c> to be updated in the JSON request body. Check whether <c>dbName</c> and <c>tableNames</c> are complete, correct the request, and try again.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsTablesRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsTablesResponse
        /// </returns>
        public UpdateMmsTablesResponse UpdateMmsTables(string sourceId, UpdateMmsTablesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateMmsTablesWithOptions(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates table metadata.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of exclusive resource groups and elastic reserved compute resources for Data Transmission Service before you call this operation.</para>
        /// <h2>Error codes and troubleshooting.</h2>
        /// <h3><c>ILLEGAL_ARGUMENT</c> (HTTP 400)</h3>
        /// <para><b>Cause</b> The structure or fields in the request body for updating tables failed validation.
        /// <b>Solution</b> Include <c>dbName</c>, <c>tableNames</c>, and the <c>status</c> to be updated in the JSON request body. Check whether <c>dbName</c> and <c>tableNames</c> are complete, correct the request, and try again.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsTablesRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsTablesResponse
        /// </returns>
        public async Task<UpdateMmsTablesResponse> UpdateMmsTablesAsync(string sourceId, UpdateMmsTablesRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateMmsTablesWithOptionsAsync(sourceId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>UpdateMmsTimer</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of dedicated resource groups and elastic reserved compute resources for Data Transmission Service.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsTimerRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsTimerResponse
        /// </returns>
        public UpdateMmsTimerResponse UpdateMmsTimerWithOptions(string sourceId, string timerId, UpdateMmsTimerRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScheduleType))
            {
                body["scheduleType"] = request.ScheduleType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Stopped))
            {
                body["stopped"] = request.Stopped;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableBlackList))
            {
                body["tableBlackList"] = request.TableBlackList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableWhiteList))
            {
                body["tableWhiteList"] = request.TableWhiteList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Value))
            {
                body["value"] = request.Value;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateMmsTimer",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/timers/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(timerId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateMmsTimerResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>UpdateMmsTimer</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of dedicated resource groups and elastic reserved compute resources for Data Transmission Service.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsTimerRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsTimerResponse
        /// </returns>
        public async Task<UpdateMmsTimerResponse> UpdateMmsTimerWithOptionsAsync(string sourceId, string timerId, UpdateMmsTimerRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.ScheduleType))
            {
                body["scheduleType"] = request.ScheduleType;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Stopped))
            {
                body["stopped"] = request.Stopped;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableBlackList))
            {
                body["tableBlackList"] = request.TableBlackList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TableWhiteList))
            {
                body["tableWhiteList"] = request.TableWhiteList;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Value))
            {
                body["value"] = request.Value;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateMmsTimer",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/mms/datasources/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(sourceId) + "/timers/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(timerId),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateMmsTimerResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>UpdateMmsTimer</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of dedicated resource groups and elastic reserved compute resources for Data Transmission Service.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsTimerRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsTimerResponse
        /// </returns>
        public UpdateMmsTimerResponse UpdateMmsTimer(string sourceId, string timerId, UpdateMmsTimerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateMmsTimerWithOptions(sourceId, timerId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>UpdateMmsTimer</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <para>Before you call this operation, make sure that you fully understand the &lt;props=&quot;china&quot;&gt;<a href="https://www.alibabacloud.com/help/zh/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a>&lt;props=&quot;intl&quot;&gt;<a href="https://www.alibabacloud.com/help/en/maxcompute/product-overview/data-transfer-fees-hourly-billing">billing methods and pricing</a> of dedicated resource groups and elastic reserved compute resources for Data Transmission Service.</para>
        /// </description>
        /// 
        /// <param name="request">
        /// UpdateMmsTimerRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateMmsTimerResponse
        /// </returns>
        public async Task<UpdateMmsTimerResponse> UpdateMmsTimerAsync(string sourceId, string timerId, UpdateMmsTimerRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateMmsTimerWithOptionsAsync(sourceId, timerId, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the objects in a package and projects in which the package can be installed.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdatePackageRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdatePackageResponse
        /// </returns>
        public UpdatePackageResponse UpdatePackageWithOptions(string projectName, string packageName, UpdatePackageRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdatePackage",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/packages/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(packageName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdatePackageResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the objects in a package and projects in which the package can be installed.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdatePackageRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdatePackageResponse
        /// </returns>
        public async Task<UpdatePackageResponse> UpdatePackageWithOptionsAsync(string projectName, string packageName, UpdatePackageRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdatePackage",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/packages/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(packageName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdatePackageResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the objects in a package and projects in which the package can be installed.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdatePackageRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdatePackageResponse
        /// </returns>
        public UpdatePackageResponse UpdatePackage(string projectName, string packageName, UpdatePackageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdatePackageWithOptions(projectName, packageName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the objects in a package and projects in which the package can be installed.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdatePackageRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdatePackageResponse
        /// </returns>
        public async Task<UpdatePackageResponse> UpdatePackageAsync(string projectName, string packageName, UpdatePackageRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdatePackageWithOptionsAsync(projectName, packageName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the basic information of a project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProjectBasicMetaRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectBasicMetaResponse
        /// </returns>
        public UpdateProjectBasicMetaResponse UpdateProjectBasicMetaWithOptions(string projectName, UpdateProjectBasicMetaRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Comment))
            {
                body["comment"] = request.Comment;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Properties))
            {
                body["properties"] = request.Properties;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateProjectBasicMeta",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/meta",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateProjectBasicMetaResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the basic information of a project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProjectBasicMetaRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectBasicMetaResponse
        /// </returns>
        public async Task<UpdateProjectBasicMetaResponse> UpdateProjectBasicMetaWithOptionsAsync(string projectName, UpdateProjectBasicMetaRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Comment))
            {
                body["comment"] = request.Comment;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Properties))
            {
                body["properties"] = request.Properties;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateProjectBasicMeta",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/meta",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateProjectBasicMetaResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the basic information of a project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProjectBasicMetaRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectBasicMetaResponse
        /// </returns>
        public UpdateProjectBasicMetaResponse UpdateProjectBasicMeta(string projectName, UpdateProjectBasicMetaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateProjectBasicMetaWithOptions(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Modifies the basic information of a project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProjectBasicMetaRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectBasicMetaResponse
        /// </returns>
        public async Task<UpdateProjectBasicMetaResponse> UpdateProjectBasicMetaAsync(string projectName, UpdateProjectBasicMetaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateProjectBasicMetaWithOptionsAsync(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the default computing quota of a project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProjectDefaultQuotaRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectDefaultQuotaResponse
        /// </returns>
        public UpdateProjectDefaultQuotaResponse UpdateProjectDefaultQuotaWithOptions(string projectName, UpdateProjectDefaultQuotaRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Quota))
            {
                body["quota"] = request.Quota;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateProjectDefaultQuota",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/quota",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateProjectDefaultQuotaResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the default computing quota of a project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProjectDefaultQuotaRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectDefaultQuotaResponse
        /// </returns>
        public async Task<UpdateProjectDefaultQuotaResponse> UpdateProjectDefaultQuotaWithOptionsAsync(string projectName, UpdateProjectDefaultQuotaRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Quota))
            {
                body["quota"] = request.Quota;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateProjectDefaultQuota",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/quota",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateProjectDefaultQuotaResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the default computing quota of a project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProjectDefaultQuotaRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectDefaultQuotaResponse
        /// </returns>
        public UpdateProjectDefaultQuotaResponse UpdateProjectDefaultQuota(string projectName, UpdateProjectDefaultQuotaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateProjectDefaultQuotaWithOptions(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the default computing quota of a project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProjectDefaultQuotaRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectDefaultQuotaResponse
        /// </returns>
        public async Task<UpdateProjectDefaultQuotaResponse> UpdateProjectDefaultQuotaAsync(string projectName, UpdateProjectDefaultQuotaRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateProjectDefaultQuotaWithOptionsAsync(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the IP address whitelist for a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProjectIpWhiteListRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectIpWhiteListResponse
        /// </returns>
        public UpdateProjectIpWhiteListResponse UpdateProjectIpWhiteListWithOptions(string projectName, UpdateProjectIpWhiteListRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateProjectIpWhiteList",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/ipWhiteList",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateProjectIpWhiteListResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the IP address whitelist for a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProjectIpWhiteListRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectIpWhiteListResponse
        /// </returns>
        public async Task<UpdateProjectIpWhiteListResponse> UpdateProjectIpWhiteListWithOptionsAsync(string projectName, UpdateProjectIpWhiteListRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateProjectIpWhiteList",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/ipWhiteList",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateProjectIpWhiteListResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the IP address whitelist for a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProjectIpWhiteListRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectIpWhiteListResponse
        /// </returns>
        public UpdateProjectIpWhiteListResponse UpdateProjectIpWhiteList(string projectName, UpdateProjectIpWhiteListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateProjectIpWhiteListWithOptions(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the IP address whitelist for a MaxCompute project.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateProjectIpWhiteListRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectIpWhiteListResponse
        /// </returns>
        public async Task<UpdateProjectIpWhiteListResponse> UpdateProjectIpWhiteListAsync(string projectName, UpdateProjectIpWhiteListRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateProjectIpWhiteListWithOptionsAsync(projectName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades the two-level model of a project to a three-level model.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectModelTierResponse
        /// </returns>
        public UpdateProjectModelTierResponse UpdateProjectModelTierWithOptions(string projectName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateProjectModelTier",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/modelTier",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateProjectModelTierResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades the two-level model of a project to a three-level model.</para>
        /// </summary>
        /// 
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateProjectModelTierResponse
        /// </returns>
        public async Task<UpdateProjectModelTierResponse> UpdateProjectModelTierWithOptionsAsync(string projectName, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateProjectModelTier",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/modelTier",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateProjectModelTierResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades the two-level model of a project to a three-level model.</para>
        /// </summary>
        /// 
        /// <returns>
        /// UpdateProjectModelTierResponse
        /// </returns>
        public UpdateProjectModelTierResponse UpdateProjectModelTier(string projectName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateProjectModelTierWithOptions(projectName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Upgrades the two-level model of a project to a three-level model.</para>
        /// </summary>
        /// 
        /// <returns>
        /// UpdateProjectModelTierResponse
        /// </returns>
        public async Task<UpdateProjectModelTierResponse> UpdateProjectModelTierAsync(string projectName)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateProjectModelTierWithOptionsAsync(projectName, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the existing plan for a specified quota, including the compute unit (CU) configurations for the primary quota and secondary quotas. The plan name in the request must match the planName in the path.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateQuotaPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateQuotaPlanResponse
        /// </returns>
        public UpdateQuotaPlanResponse UpdateQuotaPlanWithOptions(string nickname, string planName, UpdateQuotaPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateQuotaPlanResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the existing plan for a specified quota, including the compute unit (CU) configurations for the primary quota and secondary quotas. The plan name in the request must match the planName in the path.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateQuotaPlanRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateQuotaPlanResponse
        /// </returns>
        public async Task<UpdateQuotaPlanResponse> UpdateQuotaPlanWithOptionsAsync(string nickname, string planName, UpdateQuotaPlanRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateQuotaPlan",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/plans/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(planName),
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateQuotaPlanResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the existing plan for a specified quota, including the compute unit (CU) configurations for the primary quota and secondary quotas. The plan name in the request must match the planName in the path.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateQuotaPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateQuotaPlanResponse
        /// </returns>
        public UpdateQuotaPlanResponse UpdateQuotaPlan(string nickname, string planName, UpdateQuotaPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateQuotaPlanWithOptions(nickname, planName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the existing plan for a specified quota, including the compute unit (CU) configurations for the primary quota and secondary quotas. The plan name in the request must match the planName in the path.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateQuotaPlanRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateQuotaPlanResponse
        /// </returns>
        public async Task<UpdateQuotaPlanResponse> UpdateQuotaPlanAsync(string nickname, string planName, UpdateQuotaPlanRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateQuotaPlanWithOptionsAsync(nickname, planName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the daily schedule of a quota or triggers a scheduled execution. Use daily for daily schedules and once for manual triggers. Submit the two operations in separate requests.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateQuotaScheduleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateQuotaScheduleResponse
        /// </returns>
        public UpdateQuotaScheduleResponse UpdateQuotaScheduleWithOptions(string nickname, UpdateQuotaScheduleRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateQuotaSchedule",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/schedule",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateQuotaScheduleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the daily schedule of a quota or triggers a scheduled execution. Use daily for daily schedules and once for manual triggers. Submit the two operations in separate requests.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateQuotaScheduleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateQuotaScheduleResponse
        /// </returns>
        public async Task<UpdateQuotaScheduleResponse> UpdateQuotaScheduleWithOptionsAsync(string nickname, UpdateQuotaScheduleRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> query = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Region))
            {
                query["region"] = request.Region;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.TenantId))
            {
                query["tenantId"] = request.TenantId;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Query = AlibabaCloud.OpenApiUtil.Client.Query(query),
                Body = request.Body,
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateQuotaSchedule",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/quotas/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(nickname) + "/schedule",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateQuotaScheduleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the daily schedule of a quota or triggers a scheduled execution. Use daily for daily schedules and once for manual triggers. Submit the two operations in separate requests.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateQuotaScheduleRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateQuotaScheduleResponse
        /// </returns>
        public UpdateQuotaScheduleResponse UpdateQuotaSchedule(string nickname, UpdateQuotaScheduleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateQuotaScheduleWithOptions(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Updates the daily schedule of a quota or triggers a scheduled execution. Use daily for daily schedules and once for manual triggers. Submit the two operations in separate requests.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateQuotaScheduleRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateQuotaScheduleResponse
        /// </returns>
        public async Task<UpdateQuotaScheduleResponse> UpdateQuotaScheduleAsync(string nickname, UpdateQuotaScheduleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateQuotaScheduleWithOptionsAsync(nickname, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds or removes users from a project role.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateUsersToRoleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateUsersToRoleResponse
        /// </returns>
        public UpdateUsersToRoleResponse UpdateUsersToRoleWithOptions(string projectName, string roleName, UpdateUsersToRoleRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Add))
            {
                body["add"] = request.Add;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remove))
            {
                body["remove"] = request.Remove;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateUsersToRole",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(roleName) + "/users",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateUsersToRoleResponse>(CallApi(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds or removes users from a project role.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateUsersToRoleRequest
        /// </param>
        /// <param name="headers">
        /// map
        /// </param>
        /// <param name="runtime">
        /// runtime options for this request RuntimeOptions
        /// </param>
        /// 
        /// <returns>
        /// UpdateUsersToRoleResponse
        /// </returns>
        public async Task<UpdateUsersToRoleResponse> UpdateUsersToRoleWithOptionsAsync(string projectName, string roleName, UpdateUsersToRoleRequest request, Dictionary<string, string> headers, AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime)
        {
            AlibabaCloud.TeaUtil.Common.ValidateModel(request);
            Dictionary<string, object> body = new Dictionary<string, object>(){};
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Add))
            {
                body["add"] = request.Add;
            }
            if (!AlibabaCloud.TeaUtil.Common.IsUnset(request.Remove))
            {
                body["remove"] = request.Remove;
            }
            AlibabaCloud.OpenApiClient.Models.OpenApiRequest req = new AlibabaCloud.OpenApiClient.Models.OpenApiRequest
            {
                Headers = headers,
                Body = AlibabaCloud.OpenApiUtil.Client.ParseToMap(body),
            };
            AlibabaCloud.OpenApiClient.Models.Params params_ = new AlibabaCloud.OpenApiClient.Models.Params
            {
                Action = "UpdateUsersToRole",
                Version = "2022-01-04",
                Protocol = "HTTPS",
                Pathname = "/api/v1/projects/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(projectName) + "/roles/" + AlibabaCloud.OpenApiUtil.Client.GetEncodeParam(roleName) + "/users",
                Method = "PUT",
                AuthType = "AK",
                Style = "ROA",
                ReqBodyType = "json",
                BodyType = "json",
            };
            return TeaModel.ToObject<UpdateUsersToRoleResponse>(await CallApiAsync(params_, req, runtime));
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds or removes users from a project role.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateUsersToRoleRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateUsersToRoleResponse
        /// </returns>
        public UpdateUsersToRoleResponse UpdateUsersToRole(string projectName, string roleName, UpdateUsersToRoleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return UpdateUsersToRoleWithOptions(projectName, roleName, request, headers, runtime);
        }

        /// <term><b>Summary:</b></term>
        /// <summary>
        /// <para>Adds or removes users from a project role.</para>
        /// </summary>
        /// 
        /// <param name="request">
        /// UpdateUsersToRoleRequest
        /// </param>
        /// 
        /// <returns>
        /// UpdateUsersToRoleResponse
        /// </returns>
        public async Task<UpdateUsersToRoleResponse> UpdateUsersToRoleAsync(string projectName, string roleName, UpdateUsersToRoleRequest request)
        {
            AlibabaCloud.TeaUtil.Models.RuntimeOptions runtime = new AlibabaCloud.TeaUtil.Models.RuntimeOptions();
            Dictionary<string, string> headers = new Dictionary<string, string>(){};
            return await UpdateUsersToRoleWithOptionsAsync(projectName, roleName, request, headers, runtime);
        }

    }
}
