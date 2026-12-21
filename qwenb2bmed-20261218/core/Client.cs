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
        /// <para>Sends a query to the Qwen medical agent and retrieves the response.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation is designed for the Qwen health agent and supports medical and health Q&amp;A and physical examination report interpretation. It uses Alibaba Cloud OpenAPI for authentication, and both requests and responses are in JSON format.</description></item>
        /// <item><description>Before calling this operation, activate the Qwen health service through <c>QwenB2BMed / OpenService</c>.</description></item>
        /// </list>
        /// <h2>Key parameter guidelines</h2>
        /// <list type="bullet">
        /// <item><description><b>Direct access to the medical agent</b>: <c>params.directAgent</c> is required. Valid values: <c>med_qa</c> for medical Q&amp;A, and <c>medical_report</c> for physical examination report interpretation (supports image and PDF input) for accounts with authorization.</description></item>
        /// <item><description><b>Streaming and deep thinking</b>: Set <c>params.responseStreaming</c> to <c>true</c> to enable Server-Sent Events (SSE) streaming responses (which end with a <c>complete</c> or <c>error</c> event). Use <c>params.deepthink</c> to control deep thinking.</description></item>
        /// <item><description><b>Session and identity</b>: Specify the business application ID in <c>communication.appId</c>. <c>communication.historyOwner</c> supports <c>CLIENT</c> or <c>GATEWAY</c>. The Qwen service stores historical session information only when it is set to <c>GATEWAY</c>. Ensure the <c>communication.requestId</c> is unique for each request to facilitate troubleshooting.</description></item>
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
        /// <para>Sends a query to the Qwen medical agent and retrieves the response.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation is designed for the Qwen health agent and supports medical and health Q&amp;A and physical examination report interpretation. It uses Alibaba Cloud OpenAPI for authentication, and both requests and responses are in JSON format.</description></item>
        /// <item><description>Before calling this operation, activate the Qwen health service through <c>QwenB2BMed / OpenService</c>.</description></item>
        /// </list>
        /// <h2>Key parameter guidelines</h2>
        /// <list type="bullet">
        /// <item><description><b>Direct access to the medical agent</b>: <c>params.directAgent</c> is required. Valid values: <c>med_qa</c> for medical Q&amp;A, and <c>medical_report</c> for physical examination report interpretation (supports image and PDF input) for accounts with authorization.</description></item>
        /// <item><description><b>Streaming and deep thinking</b>: Set <c>params.responseStreaming</c> to <c>true</c> to enable Server-Sent Events (SSE) streaming responses (which end with a <c>complete</c> or <c>error</c> event). Use <c>params.deepthink</c> to control deep thinking.</description></item>
        /// <item><description><b>Session and identity</b>: Specify the business application ID in <c>communication.appId</c>. <c>communication.historyOwner</c> supports <c>CLIENT</c> or <c>GATEWAY</c>. The Qwen service stores historical session information only when it is set to <c>GATEWAY</c>. Ensure the <c>communication.requestId</c> is unique for each request to facilitate troubleshooting.</description></item>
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
        /// <para>Sends a query to the Qwen medical agent and retrieves the response.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation is designed for the Qwen health agent and supports medical and health Q&amp;A and physical examination report interpretation. It uses Alibaba Cloud OpenAPI for authentication, and both requests and responses are in JSON format.</description></item>
        /// <item><description>Before calling this operation, activate the Qwen health service through <c>QwenB2BMed / OpenService</c>.</description></item>
        /// </list>
        /// <h2>Key parameter guidelines</h2>
        /// <list type="bullet">
        /// <item><description><b>Direct access to the medical agent</b>: <c>params.directAgent</c> is required. Valid values: <c>med_qa</c> for medical Q&amp;A, and <c>medical_report</c> for physical examination report interpretation (supports image and PDF input) for accounts with authorization.</description></item>
        /// <item><description><b>Streaming and deep thinking</b>: Set <c>params.responseStreaming</c> to <c>true</c> to enable Server-Sent Events (SSE) streaming responses (which end with a <c>complete</c> or <c>error</c> event). Use <c>params.deepthink</c> to control deep thinking.</description></item>
        /// <item><description><b>Session and identity</b>: Specify the business application ID in <c>communication.appId</c>. <c>communication.historyOwner</c> supports <c>CLIENT</c> or <c>GATEWAY</c>. The Qwen service stores historical session information only when it is set to <c>GATEWAY</c>. Ensure the <c>communication.requestId</c> is unique for each request to facilitate troubleshooting.</description></item>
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
        /// <para>Sends a query to the Qwen medical agent and retrieves the response.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation is designed for the Qwen health agent and supports medical and health Q&amp;A and physical examination report interpretation. It uses Alibaba Cloud OpenAPI for authentication, and both requests and responses are in JSON format.</description></item>
        /// <item><description>Before calling this operation, activate the Qwen health service through <c>QwenB2BMed / OpenService</c>.</description></item>
        /// </list>
        /// <h2>Key parameter guidelines</h2>
        /// <list type="bullet">
        /// <item><description><b>Direct access to the medical agent</b>: <c>params.directAgent</c> is required. Valid values: <c>med_qa</c> for medical Q&amp;A, and <c>medical_report</c> for physical examination report interpretation (supports image and PDF input) for accounts with authorization.</description></item>
        /// <item><description><b>Streaming and deep thinking</b>: Set <c>params.responseStreaming</c> to <c>true</c> to enable Server-Sent Events (SSE) streaming responses (which end with a <c>complete</c> or <c>error</c> event). Use <c>params.deepthink</c> to control deep thinking.</description></item>
        /// <item><description><b>Session and identity</b>: Specify the business application ID in <c>communication.appId</c>. <c>communication.historyOwner</c> supports <c>CLIENT</c> or <c>GATEWAY</c>. The Qwen service stores historical session information only when it is set to <c>GATEWAY</c>. Ensure the <c>communication.requestId</c> is unique for each request to facilitate troubleshooting.</description></item>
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
        /// <para>Performs inference by using a specified medical model.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation directly invokes the Qwen Health medical large language model for text or image-text inference. It uses Alibaba Cloud OpenAPI authentication. Both requests and responses use the JSON format.</description></item>
        /// <item><description>Before you call this operation, you must activate the Qwen Health service by using <c>QwenB2BMed / OpenService</c>.</description></item>
        /// </list>
        /// <h2>Key parameter guidelines</h2>
        /// <list type="bullet">
        /// <item><description><b>Model selection</b>: <c>params.modelName</c> is required. Specify an authorized exact model name, such as <c>med_qwen4-vl-125</c> or <c>qwen3-vl-32-fec7xzpvec</c>. The field must strictly use lower camel case.</description></item>
        /// <item><description><b>Streaming and multimodality</b>: Set <c>params.responseStreaming</c> to <c>true</c> to enable Server-Sent Events (SSE) streaming responses, which end with a <c>complete</c> or <c>error</c> event. <c>data.messages[].content</c> supports plain text or image-text content blocks, such as HTTPS URLs or Base64-encoded images.</description></item>
        /// <item><description><b>Session and identity</b>: Specify the business application ID in <c>communication.appId</c>. <c>communication.historyOwner</c> supports <c>CLIENT</c> or <c>GATEWAY</c>. The Qwen service stores historical session information only when this parameter is set to <c>GATEWAY</c>. We recommend that you ensure the <c>communication.requestId</c> of each request is unique to facilitate troubleshooting.</description></item>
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
        /// <para>Performs inference by using a specified medical model.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation directly invokes the Qwen Health medical large language model for text or image-text inference. It uses Alibaba Cloud OpenAPI authentication. Both requests and responses use the JSON format.</description></item>
        /// <item><description>Before you call this operation, you must activate the Qwen Health service by using <c>QwenB2BMed / OpenService</c>.</description></item>
        /// </list>
        /// <h2>Key parameter guidelines</h2>
        /// <list type="bullet">
        /// <item><description><b>Model selection</b>: <c>params.modelName</c> is required. Specify an authorized exact model name, such as <c>med_qwen4-vl-125</c> or <c>qwen3-vl-32-fec7xzpvec</c>. The field must strictly use lower camel case.</description></item>
        /// <item><description><b>Streaming and multimodality</b>: Set <c>params.responseStreaming</c> to <c>true</c> to enable Server-Sent Events (SSE) streaming responses, which end with a <c>complete</c> or <c>error</c> event. <c>data.messages[].content</c> supports plain text or image-text content blocks, such as HTTPS URLs or Base64-encoded images.</description></item>
        /// <item><description><b>Session and identity</b>: Specify the business application ID in <c>communication.appId</c>. <c>communication.historyOwner</c> supports <c>CLIENT</c> or <c>GATEWAY</c>. The Qwen service stores historical session information only when this parameter is set to <c>GATEWAY</c>. We recommend that you ensure the <c>communication.requestId</c> of each request is unique to facilitate troubleshooting.</description></item>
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
        /// <para>Performs inference by using a specified medical model.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation directly invokes the Qwen Health medical large language model for text or image-text inference. It uses Alibaba Cloud OpenAPI authentication. Both requests and responses use the JSON format.</description></item>
        /// <item><description>Before you call this operation, you must activate the Qwen Health service by using <c>QwenB2BMed / OpenService</c>.</description></item>
        /// </list>
        /// <h2>Key parameter guidelines</h2>
        /// <list type="bullet">
        /// <item><description><b>Model selection</b>: <c>params.modelName</c> is required. Specify an authorized exact model name, such as <c>med_qwen4-vl-125</c> or <c>qwen3-vl-32-fec7xzpvec</c>. The field must strictly use lower camel case.</description></item>
        /// <item><description><b>Streaming and multimodality</b>: Set <c>params.responseStreaming</c> to <c>true</c> to enable Server-Sent Events (SSE) streaming responses, which end with a <c>complete</c> or <c>error</c> event. <c>data.messages[].content</c> supports plain text or image-text content blocks, such as HTTPS URLs or Base64-encoded images.</description></item>
        /// <item><description><b>Session and identity</b>: Specify the business application ID in <c>communication.appId</c>. <c>communication.historyOwner</c> supports <c>CLIENT</c> or <c>GATEWAY</c>. The Qwen service stores historical session information only when this parameter is set to <c>GATEWAY</c>. We recommend that you ensure the <c>communication.requestId</c> of each request is unique to facilitate troubleshooting.</description></item>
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
        /// <para>Performs inference by using a specified medical model.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Request description</h2>
        /// <list type="bullet">
        /// <item><description>This operation directly invokes the Qwen Health medical large language model for text or image-text inference. It uses Alibaba Cloud OpenAPI authentication. Both requests and responses use the JSON format.</description></item>
        /// <item><description>Before you call this operation, you must activate the Qwen Health service by using <c>QwenB2BMed / OpenService</c>.</description></item>
        /// </list>
        /// <h2>Key parameter guidelines</h2>
        /// <list type="bullet">
        /// <item><description><b>Model selection</b>: <c>params.modelName</c> is required. Specify an authorized exact model name, such as <c>med_qwen4-vl-125</c> or <c>qwen3-vl-32-fec7xzpvec</c>. The field must strictly use lower camel case.</description></item>
        /// <item><description><b>Streaming and multimodality</b>: Set <c>params.responseStreaming</c> to <c>true</c> to enable Server-Sent Events (SSE) streaming responses, which end with a <c>complete</c> or <c>error</c> event. <c>data.messages[].content</c> supports plain text or image-text content blocks, such as HTTPS URLs or Base64-encoded images.</description></item>
        /// <item><description><b>Session and identity</b>: Specify the business application ID in <c>communication.appId</c>. <c>communication.historyOwner</c> supports <c>CLIENT</c> or <c>GATEWAY</c>. The Qwen service stores historical session information only when this parameter is set to <c>GATEWAY</c>. We recommend that you ensure the <c>communication.requestId</c> of each request is unique to facilitate troubleshooting.</description></item>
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
        /// <para>Submits an activation request for the Qwen Health service for the current Alibaba Cloud account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This operation submits an activation request for the Qwen Health service for the current Alibaba Cloud account.</description></item>
        /// <item><description>Only Alibaba Cloud OpenAPI authentication (<c>qwenb2bmed:OpenService</c>) is required. This operation can be called by an Alibaba Cloud account or a RAM user (<b>STS temporary roles are not supported</b>). No additional business credentials are required.</description></item>
        /// <item><description>Send an HTTPS POST request with an empty body (or only an empty JSON object <c>{}</c>). No business parameters are required. <b>Calling this operation submits the activation request</b>.</description></item>
        /// <item><description>A return value of <c>OPENING</c> indicates that the request is accepted. <c>ACTIVE</c> or <c>ALREADY_OPENED</c> indicates that the service is activated.</description></item>
        /// </list>
        /// <h2>Common business errors</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>: Keep the request body empty or set it to <c>{}</c>. Do not pass extra fields.</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>: Use an Alibaba Cloud account or an authorized RAM user. Do not use an STS temporary role.</description></item>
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
        /// <para>Submits an activation request for the Qwen Health service for the current Alibaba Cloud account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This operation submits an activation request for the Qwen Health service for the current Alibaba Cloud account.</description></item>
        /// <item><description>Only Alibaba Cloud OpenAPI authentication (<c>qwenb2bmed:OpenService</c>) is required. This operation can be called by an Alibaba Cloud account or a RAM user (<b>STS temporary roles are not supported</b>). No additional business credentials are required.</description></item>
        /// <item><description>Send an HTTPS POST request with an empty body (or only an empty JSON object <c>{}</c>). No business parameters are required. <b>Calling this operation submits the activation request</b>.</description></item>
        /// <item><description>A return value of <c>OPENING</c> indicates that the request is accepted. <c>ACTIVE</c> or <c>ALREADY_OPENED</c> indicates that the service is activated.</description></item>
        /// </list>
        /// <h2>Common business errors</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>: Keep the request body empty or set it to <c>{}</c>. Do not pass extra fields.</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>: Use an Alibaba Cloud account or an authorized RAM user. Do not use an STS temporary role.</description></item>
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
        /// <para>Submits an activation request for the Qwen Health service for the current Alibaba Cloud account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This operation submits an activation request for the Qwen Health service for the current Alibaba Cloud account.</description></item>
        /// <item><description>Only Alibaba Cloud OpenAPI authentication (<c>qwenb2bmed:OpenService</c>) is required. This operation can be called by an Alibaba Cloud account or a RAM user (<b>STS temporary roles are not supported</b>). No additional business credentials are required.</description></item>
        /// <item><description>Send an HTTPS POST request with an empty body (or only an empty JSON object <c>{}</c>). No business parameters are required. <b>Calling this operation submits the activation request</b>.</description></item>
        /// <item><description>A return value of <c>OPENING</c> indicates that the request is accepted. <c>ACTIVE</c> or <c>ALREADY_OPENED</c> indicates that the service is activated.</description></item>
        /// </list>
        /// <h2>Common business errors</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>: Keep the request body empty or set it to <c>{}</c>. Do not pass extra fields.</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>: Use an Alibaba Cloud account or an authorized RAM user. Do not use an STS temporary role.</description></item>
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
        /// <para>Submits an activation request for the Qwen Health service for the current Alibaba Cloud account.</para>
        /// </summary>
        /// 
        /// <term><b>Description:</b></term>
        /// <description>
        /// <h2>Usage notes</h2>
        /// <list type="bullet">
        /// <item><description>This operation submits an activation request for the Qwen Health service for the current Alibaba Cloud account.</description></item>
        /// <item><description>Only Alibaba Cloud OpenAPI authentication (<c>qwenb2bmed:OpenService</c>) is required. This operation can be called by an Alibaba Cloud account or a RAM user (<b>STS temporary roles are not supported</b>). No additional business credentials are required.</description></item>
        /// <item><description>Send an HTTPS POST request with an empty body (or only an empty JSON object <c>{}</c>). No business parameters are required. <b>Calling this operation submits the activation request</b>.</description></item>
        /// <item><description>A return value of <c>OPENING</c> indicates that the request is accepted. <c>ACTIVE</c> or <c>ALREADY_OPENED</c> indicates that the service is activated.</description></item>
        /// </list>
        /// <h2>Common business errors</h2>
        /// <list type="bullet">
        /// <item><description><c>400 INVALID_REQUEST</c>: Keep the request body empty or set it to <c>{}</c>. Do not pass extra fields.</description></item>
        /// <item><description><c>403 NANTIANMEN_ACCOUNT_UNVERIFIED</c>: Use an Alibaba Cloud account or an authorized RAM user. Do not use an STS temporary role.</description></item>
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

    }
}
